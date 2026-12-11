using System.Collections.Generic;
using MelonLoader;

namespace RadialScrollWalk
{
    public class RadialScrollWalkMod : MelonMod
    {
        private static readonly HashSet<string> warned = new HashSet<string>();

        // patches run every frame, so a repeating error is only reported once
        internal static void WarnOnce(string where, System.Exception e)
        {
            if (warned.Add(where)) MelonLogger.Warning(where + ": " + e.GetBaseException().Message);
        }

        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
            LoggerInstance.Msg("Radial Scroll & Walk loaded.");
        }

        public override void OnUpdate()
        {
            try { RadialWalk.OnUpdate(); }
            catch (System.Exception e) { WarnOnce("Walk update", e); }
        }
    }
}
