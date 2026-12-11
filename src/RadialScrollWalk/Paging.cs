using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using GearList = Il2CppSystem.Collections.Generic.List<Il2Cpp.GearItem>;

namespace RadialScrollWalk
{
    // ShowGearRadial (FOOD, DRINK and FIRST AID) only shows as many items as there are arms and drops the rest.
    // We keep the full list, hand the game one page of it, and re-show the same sub-radial on a page change.
    // Other radials (and other mods' radials) never go through ShowGearRadial, so they're left alone.
    internal static class Paging
    {
        private static readonly List<GearItem> s_items = new List<GearItem>();
        private static Il2CppSystem.Action s_noItemsAction;
        private static int s_page, s_pageCount;
        private static bool s_active, s_reshowing, s_inShowGear;
        private static IntPtr s_firstItem;
        private static string s_counter, s_lastBase, s_lastText, s_lastCounter;

        internal static void BeforeShow(Panel_ActionsRadial panel, GearList gearItems, Il2CppSystem.Action noItemsAction)
        {
            s_inShowGear = true;
            if (!s_reshowing)
            {
                s_active = false;
                s_page = 0;
            }
            if (Settings.s == null || !Settings.s.paging || gearItems == null || gearItems.Count == 0 || panel.m_RadialArms == null)
            {
                s_active = false;
                return;
            }

            if (!s_reshowing)
            {
                s_items.Clear();
                for (int i = 0; i < gearItems.Count; i++)
                    if (gearItems[i] != null) s_items.Add(gearItems[i]);
                s_noItemsAction = noItemsAction;
            }

            // same math as the game: the last arm is the back button inside a sub-radial
            int perPage = panel.m_RadialArms.Length - (panel.m_Queue != null && panel.m_Queue.Count != 1 ? 1 : 0);
            if (perPage <= 0 || s_items.Count <= perPage)
            {
                s_active = false;
                return;
            }

            s_pageCount = (s_items.Count + perPage - 1) / perPage;
            s_page = ((s_page % s_pageCount) + s_pageCount) % s_pageCount;

            // the list is a temp list the game rebuilds every time, so it's safe to trim in place
            gearItems.Clear();
            int start = s_page * perPage;
            for (int i = start; i < s_items.Count && i < start + perPage; i++)
                gearItems.Add(s_items[i]);
            s_firstItem = gearItems[0].Pointer;
            s_counter = "(" + (s_page + 1) + "/" + s_pageCount + ")";
            s_active = true;
        }

        internal static void AfterShow() => s_inShowGear = false;

        internal static void OnEnable(bool enable)
        {
            // closing, or any other radial being built, ends paging
            if (!enable || !s_inShowGear)
            {
                s_active = false;
                if (!enable) s_items.Clear();
            }
        }

        internal static void OnRadialUpdate(Panel_ActionsRadial panel)
        {
            if (!s_active || Settings.s == null || !Settings.s.paging || !panel.IsEnabled() || Utils.IsGamepadActive())
                return;

            int step = 0;
            float scroll = InputManager.GetScroll(panel);
            if (scroll < 0f) step = 1;
            else if (scroll > 0f) step = -1;
            else if (KeyDown(panel, Settings.s.nextPageKey)) step = 1;
            else if (KeyDown(panel, Settings.s.prevPageKey)) step = -1;
            if (step == 0)
                return;

            // make sure the arms still show our page and not something another mod put there
            RadialMenuArm first = panel.m_RadialArms != null && panel.m_RadialArms.Length > 0 ? panel.m_RadialArms[0] : null;
            GearItem shown = first != null ? first.GetGearItem() : null;
            if (shown == null || shown.Pointer != s_firstItem)
            {
                s_active = false;
                return;
            }

            // items used or dropped since the radial opened are gone; drop them from the pages too
            s_items.RemoveAll(gi => gi == null);

            var list = new GearList();
            foreach (GearItem gi in s_items) list.Add(gi);
            s_page += step;
            s_reshowing = true;
            try
            {
                panel.ShowGearRadial(list, s_noItemsAction);
            }
            finally
            {
                s_reshowing = false;
            }
            GameAudioManager.PlayGUIButtonClick();
        }

        private static bool KeyDown(Panel_ActionsRadial panel, KeyCode key)
            => key != KeyCode.None && InputManager.GetKeyDown(panel, key);

        // the game rewrites the hovered item's name every frame, so we add the page counter after it
        internal static void AfterDisplayText(Panel_ActionsRadial panel)
        {
            if (!s_active || panel.m_SegmentLabel == null)
                return;
            string text = panel.m_SegmentLabel.text ?? "";
            if (text == s_lastText)
                return;
            if (text != s_lastBase || s_lastCounter != s_counter)
            {
                s_lastBase = text;
                s_lastCounter = s_counter;
                s_lastText = text.Length == 0 ? s_counter : text + "  " + s_counter;
            }
            panel.m_SegmentLabel.text = s_lastText;
        }

    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), "ShowGearRadial")]
    internal static class ShowGearRadialPatch
    {
        private static void Prefix(Panel_ActionsRadial __instance, GearList gearItems, Il2CppSystem.Action noItemsAction)
        {
            try { Paging.BeforeShow(__instance, gearItems, noItemsAction); }
            catch (Exception e) { RadialScrollWalkMod.WarnOnce("Paging", e); }
        }

        private static void Postfix() => Paging.AfterShow();
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.Enable), new Type[] { typeof(bool), typeof(bool) })]
    internal static class RadialEnablePatch
    {
        private static void Prefix(Panel_ActionsRadial __instance, bool enable)
        {
            Paging.OnEnable(enable);
            RadialWalk.OnRadialEnable(__instance, enable);
        }

        private static void Postfix(bool enable)
        {
            if (!enable) RadialWalk.AfterRadialClose();
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), "Update")]
    internal static class RadialUpdatePatch
    {
        private static void Postfix(Panel_ActionsRadial __instance)
        {
            try { Paging.OnRadialUpdate(__instance); }
            catch (Exception e) { RadialScrollWalkMod.WarnOnce("Page change", e); }
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), "UpdateDisplayText")]
    internal static class DisplayTextPatch
    {
        private static void Postfix(Panel_ActionsRadial __instance)
        {
            try { Paging.AfterDisplayText(__instance); }
            catch (Exception e) { RadialScrollWalkMod.WarnOnce("Page counter", e); }
        }
    }
}
