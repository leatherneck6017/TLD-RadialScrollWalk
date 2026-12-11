using HarmonyLib;
using Il2Cpp;

namespace RadialScrollWalk
{
    // The radial counts as a full-screen overlay (InterfaceManager.s_IsOverlayActive), and the move input and
    // freeze check bail out while it's set. Clear it for just those calls while the radial is the only overlay.
    // Mouse look lives in vp_FPSCamera.Update, which we leave alone, so the camera stays still for picking items.
    internal static class RadialWalk
    {
        private static Panel_ActionsRadial s_panel;
        private static int s_cacheFrame = -1;
        private static bool s_cacheAllowed;
        private static bool s_lockFromRadial;
        internal static bool InPlayerUpdate;

        internal static void OnRadialEnable(Panel_ActionsRadial panel, bool enable)
        {
            s_panel = panel;
            s_cacheFrame = -1;
        }

        // the game locks all controls for a moment after the radial closes, which stops you dead mid-walk
        internal static void AfterRadialClose()
        {
            s_cacheFrame = -1;
            if (Settings.s != null && Settings.s.walk && !Utils.IsGamepadActive() && GameManager.m_LockControlsTimer > 0f)
                s_lockFromRadial = true;
        }

        internal static void OnUpdate()
        {
            if (s_lockFromRadial && GameManager.m_LockControlsTimer <= 0f)
                s_lockFromRadial = false;
        }

        // true while the radial is open, walking is on, and nothing else is covering the screen
        internal static bool Allowed()
        {
            int frame = UnityEngine.Time.frameCount;
            if (frame == s_cacheFrame)
                return s_cacheAllowed;
            s_cacheFrame = frame;
            s_cacheAllowed = Compute();
            return s_cacheAllowed;
        }

        private static bool Compute()
        {
            if (Settings.s == null || !Settings.s.walk || s_panel == null || !s_panel.IsEnabled() || Utils.IsGamepadActive())
                return false;
            InterfaceManager im = InterfaceManager.GetInstance();
            if (im == null || im.m_PanelCache == null)
                return false;
            foreach (var panel in im.m_PanelCache.Values)
                if (panel != null && panel.IsEnabled() && panel.IsOverlayPanel() && panel.TryCast<Panel_ActionsRadial>() == null)
                    return false;
            return true;
        }

        internal struct State
        {
            internal bool overlay;
            internal float lockTimer;
            internal bool lockCleared;
        }

        internal static State Enter(bool clearLock)
        {
            var st = new State();
            try
            {
                if (InterfaceManager.s_IsOverlayActive && Allowed())
                {
                    InterfaceManager.s_IsOverlayActive = false;
                    st.overlay = true;
                }
                // only the movement code skips the short lock; firing and interacting still respect it
                if (clearLock && s_lockFromRadial && !InterfaceManager.s_IsOverlayActive && GameManager.m_LockControlsTimer > 0f)
                {
                    st.lockTimer = GameManager.m_LockControlsTimer;
                    st.lockCleared = true;
                    GameManager.m_LockControlsTimer = 0f;
                }
            }
            catch (System.Exception e) { RadialScrollWalkMod.WarnOnce("Walk", e); }
            return st;
        }

        internal static void Exit(State st)
        {
            if (st.overlay)
                InterfaceManager.s_IsOverlayActive = true;
            if (st.lockCleared && GameManager.m_LockControlsTimer == 0f)
                GameManager.m_LockControlsTimer = st.lockTimer;
        }
    }

    // reads the move input (InputWalk) and handles aiming (InputZoom)
    [HarmonyPatch(typeof(vp_FPSPlayer), "Update")]
    internal static class PlayerUpdatePatch
    {
        private static void Prefix(out RadialWalk.State __state)
        {
            __state = RadialWalk.Enter(true);
            RadialWalk.InPlayerUpdate = __state.overlay;
        }

        private static void Postfix(RadialWalk.State __state)
        {
            RadialWalk.InPlayerUpdate = false;
            RadialWalk.Exit(__state);
        }
    }

    // right click shouldn't start aiming a weapon behind the radial
    [HarmonyPatch(typeof(vp_FPSPlayer), "InputZoom")]
    internal static class InputZoomPatch
    {
        private static bool Prefix() => !RadialWalk.InPlayerUpdate;
    }

    // moves the character controller; checks the control lock
    [HarmonyPatch(typeof(vp_FPSController), "Update")]
    internal static class ControllerUpdatePatch
    {
        private static void Prefix(out RadialWalk.State __state) => __state = RadialWalk.Enter(true);
        private static void Postfix(RadialWalk.State __state) => RadialWalk.Exit(__state);
    }

    // zeroes the move vector; the other freeze conditions (shelter, fade, vehicle, m_FreezeMovement) stay intact
    [HarmonyPatch(typeof(vp_FPSController), "ShouldFreezeMovement")]
    internal static class FreezePatch
    {
        private static void Prefix(out RadialWalk.State __state) => __state = RadialWalk.Enter(false);
        private static void Postfix(RadialWalk.State __state) => RadialWalk.Exit(__state);
    }

    // head bob springs; no mouse input in here
    [HarmonyPatch(typeof(vp_FPSCamera), "FixedUpdateInternal")]
    internal static class CameraFixedUpdatePatch
    {
        private static void Prefix(out RadialWalk.State __state) => __state = RadialWalk.Enter(false);
        private static void Postfix(RadialWalk.State __state) => RadialWalk.Exit(__state);
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.PlayerCanSprint))]
    internal static class SprintPatch
    {
        private static void Postfix(ref bool __result)
        {
            if (__result && RadialWalk.Allowed())
                __result = false;
        }
    }
}
