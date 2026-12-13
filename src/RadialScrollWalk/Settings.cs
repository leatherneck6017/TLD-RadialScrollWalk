using System;
using System.IO;
using ModSettings;
using UnityEngine;

namespace RadialScrollWalk
{
    internal class RadialScrollWalkSettings : JsonModSettings
    {
        // keep the json in Mods/RadialScrollWalk instead of the Mods root
        public RadialScrollWalkSettings() : base(Path.Combine("RadialScrollWalk", "RadialScrollWalk")) { }

        [Section("Paging")]
        [Name("Enable paging")]
        [Description("When a radial category like FOOD, DRINK or FIRST AID has more items than fit, the mouse wheel flips through pages so every item is reachable. A page counter like (1/3) shows next to the item name.")]
        public bool paging = true;

        [Name("Previous page key")]
        [Description("Optional key for the previous page, on top of the mouse wheel. None by default.")]
        public KeyCode prevPageKey = KeyCode.None;

        [Name("Next page key")]
        [Description("Optional key for the next page, on top of the mouse wheel. None by default.")]
        public KeyCode nextPageKey = KeyCode.None;

        [Section("Walking")]
        [Name("Walk while radial is open")]
        [Description("Lets you keep walking with the movement keys while the radial menu is open. The camera stays still so the mouse can pick items, and you can't sprint. Keyboard and mouse only, since the left stick picks items on a controller.")]
        public bool walk = true;
    }

    internal static class Settings
    {
        internal static RadialScrollWalkSettings s;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "RadialScrollWalk");
            Directory.CreateDirectory(dir);
            try
            {
                s = new RadialScrollWalkSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read RadialScrollWalk.json, resetting to defaults: " + e.GetBaseException().Message);
                if (File.Exists(Path.Combine(dir, "RadialScrollWalk.json")))
                    File.Delete(Path.Combine(dir, "RadialScrollWalk.json"));
                s = new RadialScrollWalkSettings();
            }
            s.AddToModSettings("RADIAL SCROLL & WALK");
            // write the file now so the options exist even if the game gets killed
            s.Save();
        }
    }
}
