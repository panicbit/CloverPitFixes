using BepInEx;
using BepInEx.Logging;
using CloverPitFixes.Fixes;
using HarmonyLib;

namespace CloverPitFixes;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        harmony.PatchAll(typeof(FixCameraMovingOutOfBounds));
        harmony.PatchAll(typeof(DisableUnsupportedGamepadWarning));
        harmony.PatchAll(typeof(StopModGearFromRotating));
    }
}
