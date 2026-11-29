using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace LighthouseFlashlight;

/// <summary>
/// Applies and restores the Lighthouse beam on a spotlight.
/// HDRP keeps the authored intensity in <see cref="HDAdditionalLightData.intensity"/> (in the light's
/// unit, e.g. lumens) and derives <see cref="Light.intensity"/> (candela) from it. Its setters return
/// early when the value is unchanged, so writing lumens to <see cref="Light.intensity"/> and then
/// re-setting the same HDRP value leaves the light far brighter than intended. Both methods here are
/// idempotent: applying twice gives the same result as applying once.
/// </summary>
internal static class BeamLight
{
    internal const string DefaultColorHex = "#FFCEBE";
    internal static readonly Color DefaultColor = new(1f, 206f / 255f, 190f / 255f, 1f);

    internal sealed class Snapshot
    {
        public Color Color;
        public float Intensity;
        public float Range;
        public float SpotAngle;
        public float InnerSpotAngle;
        public bool HasHd;
        public float HdIntensity;
        public float VolumetricDimmer;
        public bool AffectsVolumetric;
        public float InnerSpotPercent;
    }

    internal static Snapshot Capture(Light light)
    {
        Snapshot snap = new()
        {
            Color = light.color,
            Intensity = light.intensity,
            Range = light.range,
            SpotAngle = light.spotAngle,
            InnerSpotAngle = light.innerSpotAngle
        };

        HDAdditionalLightData? hd = light.GetComponent<HDAdditionalLightData>();
        if (hd != null)
        {
            snap.HasHd = true;
            snap.HdIntensity = hd.intensity;
            snap.VolumetricDimmer = hd.volumetricDimmer;
            snap.AffectsVolumetric = hd.affectsVolumetric;
            snap.InnerSpotPercent = hd.innerSpotPercent;
        }

        return snap;
    }

    internal static void ApplyLighthouse(Light light, ModConfig cfg)
    {
        light.color = ParseHexColor(cfg.LightColorHex.Value, DefaultColor);
        light.range = Mathf.Max(1f, cfg.LightRange.Value);
        light.spotAngle = Mathf.Clamp(cfg.LightSpotAngle.Value, 10f, 170f);
        light.innerSpotAngle = Mathf.Clamp(cfg.LightInnerSpotAngle.Value, 5f, light.spotAngle);
        float intensity = Mathf.Max(1f, cfg.LightIntensity.Value);

        HDAdditionalLightData? hd = light.GetComponent<HDAdditionalLightData>();
        if (hd == null)
        {
            light.intensity = intensity;
            return;
        }

        float dimmer = Mathf.Clamp(cfg.VolumetricDimmer.Value, 0f, 2f);
        hd.volumetricDimmer = dimmer;
        hd.affectsVolumetric = dimmer > 0.001f;
        hd.innerSpotPercent = Mathf.Clamp(light.innerSpotAngle / light.spotAngle * 100f, 0f, 100f);
        hd.intensity = intensity;
        // Force the unit conversion even when the HDRP setters skipped it (unchanged values), so
        // Light.intensity always matches the configured intensity and the current spot angle.
        hd.UpdateAllLightValues();
    }

    internal static void Restore(Light light, Snapshot snap)
    {
        light.color = snap.Color;
        light.range = snap.Range;
        light.spotAngle = snap.SpotAngle;
        light.innerSpotAngle = snap.InnerSpotAngle;

        HDAdditionalLightData? hd = light.GetComponent<HDAdditionalLightData>();
        if (hd != null && snap.HasHd)
        {
            hd.volumetricDimmer = snap.VolumetricDimmer;
            hd.affectsVolumetric = snap.AffectsVolumetric;
            hd.innerSpotPercent = snap.InnerSpotPercent;
            hd.intensity = snap.HdIntensity;
            hd.UpdateAllLightValues();
        }

        // Put back the exact captured value rather than relying on HDRP's conversion.
        light.intensity = snap.Intensity;
    }

    internal static void LogDiagnostics(string label, Light light)
    {
        HDAdditionalLightData? hd = light.GetComponent<HDAdditionalLightData>();
        string hdInfo = hd == null
            ? "no HDAdditionalLightData"
            : $"unit={hd.lightUnit}, hdIntensity={hd.intensity:0.##}, spotReflector={hd.enableSpotReflector}, " +
              $"volumetricDimmer={hd.volumetricDimmer:0.###}, affectsVolumetric={hd.affectsVolumetric}";

        Plugin.Log.LogInfo(
            $"[Diag] {label}: type={light.type}, Light.intensity={light.intensity:0.##}, range={light.range:0.#}, " +
            $"spot={light.spotAngle:0.#}/{light.innerSpotAngle:0.#}, shadows={light.shadows}, {hdInfo}");
    }

    internal static Color ParseHexColor(string hex, Color fallback)
    {
        if (!string.IsNullOrWhiteSpace(hex) && ColorUtility.TryParseHtmlString(hex.Trim(), out Color parsed))
        {
            return parsed;
        }

        return fallback;
    }
}
