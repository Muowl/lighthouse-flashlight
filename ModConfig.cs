using BepInEx.Configuration;

namespace LighthouseFlashlight;

public sealed class ModConfig
{
    public ConfigEntry<string> ItemName { get; }
    public ConfigEntry<int> Price { get; }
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
            15,
            "Store price in credits. Default 15 matches the standard Flashlight for testing.");

        WeightLbs = config.Bind(
            "General",
            "WeightLbs",
            0f,
            "Weight in lbs. Default 0 matches the standard Flashlight for testing (Pro-flashlight is 5 lbs).");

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
            "#FFE4EC",
            "Light beam color in hex format (#RRGGBB). Default is a warm white with a subtle rosy-pink tint.");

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
    }
}
