using System.Reflection;
using MelonLoader;
using HarmonyLib;
using GHPC.Weapons;

[assembly: MelonInfo(typeof(FastRestock.FastRestockMod), "Fast Restock", "1.1.0", "lucaspevidor")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace FastRestock
{
    public class FastRestockMod : MelonMod
    {
        // Define Preference Entries
        public static MelonPreferences_Category cfg;
        public static MelonPreferences_Entry<bool> modEnabled;
        public static MelonPreferences_Entry<float> restockSpeed;
        public static MelonPreferences_Entry<bool> logToConsole;

        public override void OnInitializeMelon()
        {
            // Create the config file entry
            cfg = MelonPreferences.CreateCategory("FastRestock");
            modEnabled = cfg.CreateEntry("Enabled", true);
            modEnabled.Comment = "Enable or disable the Fast Restock mod.";
            restockSpeed = cfg.CreateEntry("RestockSpeed", 0.05f);
            restockSpeed.Comment = "Time in seconds for restock. Default is 0.05 (50ms).";
            logToConsole = cfg.CreateEntry("LogToConsole", false);
            logToConsole.Comment = "Log restock events to console for debugging.";

            MelonLogger.Msg("Fast Restock initialized! Check UserData for config.");
        }
    }

    [HarmonyPatch(typeof(LoadoutManager), "SetUpNextRestockSegment")]
    public static class PlayerOnlyRestockPatch
    {
        private static readonly FieldInfo TimerField = typeof(LoadoutManager).GetField("_restockSegmentTimer", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo DurationField = typeof(LoadoutManager).GetField("_totalRestockDuration", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo UnitField = typeof(LoadoutManager).GetField("_unit", BindingFlags.NonPublic | BindingFlags.Instance);

        public static void Postfix(LoadoutManager __instance)
        {
            // 1. Check if the mod is enabled in config
            if (!FastRestockMod.modEnabled.Value) return;

            // 2. Get the unit owning this LoadoutManager
            var unit = (GHPC.IUnit)UnitField.GetValue(__instance);

            // 3. Get the current player unit
            var playerUnit = GHPC.Player.PlayerInput.Instance?.CurrentPlayerUnit;

            // 4. Verify if this LoadoutManager belongs to the player
            if (playerUnit != null && unit != null && unit == (GHPC.IUnit)playerUnit)
            {
                float fastTime = FastRestockMod.restockSpeed.Value;

                TimerField.SetValue(__instance, fastTime);
                DurationField.SetValue(__instance, fastTime);

                if (FastRestockMod.logToConsole.Value)
                {
                    MelonLogger.Msg($"Fast restock applied to player: {unit.InstanceId}");
                }
            }
        }
    }
}