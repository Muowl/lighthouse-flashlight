using BepInEx.Configuration;

namespace LighthouseFlashlight;

public sealed class ModConfig
{
    public ConfigEntry<string> ItemName { get; }
    public ConfigEntry<int> Price { get; }
    public ConfigEntry<string> TerminalColorHex { get; }
    public ConfigEntry<float> WeightLbs { get; }
    public ConfigEntry<float> BatteryDurationMinutes { get; }

    public ConfigEntry<float> LightIntensity { get; }
    public ConfigEntry<float> LightRange { get; }
    public ConfigEntry<float> LightSpotAngle { get; }
    public ConfigEntry<float> LightInnerSpotAngle { get; }
    public ConfigEntry<string> LightColorHex { get; }
    public ConfigEntry<float> VolumetricDimmer { get; }

    public ConfigEntry<float> GlowIntensity { get; }
    public ConfigEntry<float> GlowRange { get; }

    public ConfigEntry<string> BodyColorHex { get; }

    public ConfigEntry<int> ConfigVersion { get; }

    public ModConfig(ConfigFile config)
    {
        ItemName = config.Bind(
            "Shop",
            "ItemName",
            "Lighthouse Flashlight",
            "Display name of the flashlight in the store and inventory.");

        Price = config.Bind(
            "Shop",
            "Price",
            30,
            "Store price in credits.");

        TerminalColorHex = config.Bind(
            "Shop",
            "TerminalColorHex",
            "#FFB8D6",
            "Color of the item name in the terminal store (#RRGGBB). Default is the same light pink as the body. Leave empty to keep the terminal's green.");

        WeightLbs = config.Bind(
            "General",
            "WeightLbs",
            5f,
            "Weight in lbs (same as Pro-flashlight).");

        BatteryDurationMinutes = config.Bind(
            "General",
            "BatteryDurationMinutes",
            20f,
            "Battery duration in minutes. Pro-flashlight is 5 min, Elite is 8 min.");

        LightIntensity = config.Bind(
            "Lighting",
            "Intensity",
            3800f,
            "Main spotlight intensity in HDRP lumens (wide angles spread lumens over a much larger area, so higher values keep walls bright across the whole cone).");

        LightRange = config.Bind(
            "Lighting",
            "Range",
            220f,
            "Main spotlight range in meters (Pro-flashlight is ~52).");

        LightSpotAngle = config.Bind(
            "Lighting",
            "SpotAngle",
            155f,
            "Outer cone angle in degrees (Pro-flashlight is ~73). 155 covers almost the full field of view.");

        LightInnerSpotAngle = config.Bind(
            "Lighting",
            "InnerSpotAngle",
            115f,
            "Inner bright core angle in degrees. Higher values keep illumination strong all the way to the edges.");

        LightColorHex = config.Bind(
            "Lighting",
            "ColorHex",
            BeamLight.DefaultColorHex,
            "Light beam color in hex format (#RRGGBB). Default is a warm white with a soft peach-rose tint.");

        VolumetricDimmer = config.Bind(
            "Lighting",
            "VolumetricDimmer",
            0.08f,
            "Controls fog/air beam glare (0 = no fog glare, 1 = full HDRP fog glare). Kept low so high lumen output stays comfortable on the eyes.");

        GlowIntensity = config.Bind(
            "Lighting",
            "GlowIntensity",
            35f,
            "Near-lens ambient fill intensity (does not cause fog glare).");

        GlowRange = config.Bind(
            "Lighting",
            "GlowRange",
            12f,
            "Near-lens ambient fill range in meters.");

        BodyColorHex = config.Bind(
            "Appearance",
            "BodyColorHex",
            "#FFB8D6",
            "Tint color applied to the flashlight body and icon (#RRGGBB). Default is a light pink.");

        ConfigVersion = config.Bind(
            "Internal",
            "ConfigVersion",
            0,
            "Used by the mod to upgrade old default values once. Do not edit.");

        MigrateOldDefaults();
    }

    private const int CurrentConfigVersion = 3;

    // Previous default beam colors: 1.0.0–1.0.1, 1.0.2 and the 1.0.3 test build.
    private static readonly string[] LegacyColorHexes = { "#FFE4EC", "#FFDCC8", "#FFD4C4" };

    /// <summary>
    /// Runs once per config version: values still at an old default move to the new default, while values
    /// the player chose are kept. Bumping the version afterwards lets players pick an old value again.
    /// </summary>
    private void MigrateOldDefaults()
    {
        if (ConfigVersion.Value >= CurrentConfigVersion)
        {
            return;
        }

        string color = LightColorHex.Value.Trim();
        foreach (string legacy in LegacyColorHexes)
        {
            if (string.Equals(color, legacy, System.StringComparison.OrdinalIgnoreCase))
            {
                LightColorHex.Value = BeamLight.DefaultColorHex;
                break;
            }
        }

        ConfigVersion.Value = CurrentConfigVersion;
    }
}
