using System.Runtime.CompilerServices;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace LighthouseFlashlight;

internal sealed class LighthouseMarker : MonoBehaviour
{
}

[HarmonyPatch(typeof(PlayerControllerB))]
internal static class HelmetLightPatch
{
    private sealed class LightSnapshot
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

    private static readonly ConditionalWeakTable<Light, LightSnapshot> VanillaSnapshots = new();

    [HarmonyPatch("ChangeHelmetLight")]
    [HarmonyPostfix]
    private static void OnChangeHelmetLight(PlayerControllerB __instance, int lightNumber, bool enable)
    {
        if (lightNumber != 0 || __instance == null || __instance.helmetLight == null)
        {
            return;
        }

        Light helmetLight = __instance.helmetLight;
        LightSnapshot vanilla = VanillaSnapshots.GetValue(helmetLight, CaptureSnapshot);

        bool isLighthouse = IsLighthouseFlashlight(__instance.pocketedFlashlight) ||
                            IsLighthouseFlashlight(__instance.currentlyHeldObjectServer);

        if (enable && isLighthouse)
        {
            LighthouseSetup.ApplyBeamSettings(helmetLight, Plugin.ModConfig);
        }
        else
        {
            RestoreSnapshot(helmetLight, vanilla);
        }
    }

    private static bool IsLighthouseFlashlight(GrabbableObject? item)
    {
        return item != null && item.GetComponent<LighthouseMarker>() != null;
    }

    private static LightSnapshot CaptureSnapshot(Light light)
    {
        LightSnapshot snap = new()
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

    private static void RestoreSnapshot(Light light, LightSnapshot snap)
    {
        light.color = snap.Color;
        light.intensity = snap.Intensity;
        light.range = snap.Range;
        light.spotAngle = snap.SpotAngle;
        light.innerSpotAngle = snap.InnerSpotAngle;

        HDAdditionalLightData? hd = light.GetComponent<HDAdditionalLightData>();
        if (hd != null && snap.HasHd)
        {
            hd.intensity = snap.HdIntensity;
            hd.volumetricDimmer = snap.VolumetricDimmer;
            hd.affectsVolumetric = snap.AffectsVolumetric;
            hd.innerSpotPercent = snap.InnerSpotPercent;
        }
    }
}
