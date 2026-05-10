using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CrashoutKeybind
{
    [BepInAutoPlugin]
    public partial class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; } = null!;
        public static ConfigEntry<KeyboardShortcut> CrashoutKey { get; private set; }

        private Harmony harmony = null!;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"Plugin {Name} is loaded!");

            CrashoutKey = Config.Bind("General", "CrashoutKey", new KeyboardShortcut(KeyCode.F5), "Key to trigger crashout");

            harmony = new Harmony(Id);
            harmony.PatchAll();
        }
    }

    [HarmonyPatch]
    public class CrashoutPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerStress), nameof(PlayerStress.OnUpdateSimulation))]
        public static void Postfix_RequestCrashOut(PlayerStress __instance)
        {
            if (Plugin.CrashoutKey.Value.IsDown())
            {
                Plugin.Log.LogInfo("Crashing out because keybind was pressed.");
                __instance.RequestCrashOut();
            }
        }
    }
}
