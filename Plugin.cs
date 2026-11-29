using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace LighthouseFlashlight;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency(LethalLib.Plugin.ModGUID, BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "Muowl.LighthouseFlashlight";
    public const string PluginName = "Lighthouse Flashlight";
    public const string PluginVersion = "1.0.4";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static ModConfig ModConfig { get; private set; } = null!;

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        ModConfig = new ModConfig(Config);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(LighthouseSetup));
        _harmony.PatchAll(typeof(HelmetLightPatch));
        _harmony.PatchAll(typeof(ItemPersistencePatch));
        _harmony.PatchAll(typeof(TerminalStorePatch));

        Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
    }
}
