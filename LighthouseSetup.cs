using System;
using HarmonyLib;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace LighthouseFlashlight;

[HarmonyPatch(typeof(GameNetworkManager))]
internal static class LighthouseSetup
{
    private const string PrefabName = "LighthouseFlashlightPrefab";
    private static bool _registered;

    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    private static void OnGameNetworkManagerStart()
    {
        if (_registered)
        {
            return;
        }

        try
        {
            GameObject? proPrefab = FindProFlashlightPrefab();
            if (proPrefab == null)
            {
                Plugin.Log.LogError("Could not find the vanilla Pro-flashlight network prefab.");
                return;
            }

            RegisterLighthouseFlashlight(proPrefab);
            _registered = true;
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"Failed to register Lighthouse Flashlight: {ex}");
        }
    }

    private static GameObject? FindProFlashlightPrefab()
    {
        NetworkManager? manager = NetworkManager.Singleton;
        if (manager == null || manager.NetworkConfig?.Prefabs?.Prefabs == null)
        {
            return null;
        }

        GameObject? fallbackFlashlight = null;
        foreach (NetworkPrefab netPrefab in manager.NetworkConfig.Prefabs.Prefabs)
        {
            GameObject? prefab = netPrefab?.Prefab;
            if (prefab == null)
            {
                continue;
            }

            FlashlightItem? flashlight = prefab.GetComponent<FlashlightItem>();
            if (flashlight == null || flashlight.itemProperties == null)
            {
                continue;
            }

            if (flashlight.flashlightTypeID == 0 ||
                string.Equals(flashlight.itemProperties.itemName, "Pro-flashlight", StringComparison.OrdinalIgnoreCase))
            {
                return prefab;
            }

            fallbackFlashlight ??= prefab;
        }

        return fallbackFlashlight;
    }

    private static void RegisterLighthouseFlashlight(GameObject proPrefab)
    {
        ModConfig cfg = Plugin.ModConfig;

        GameObject clonedPrefab = LethalLib.Modules.NetworkPrefabs.CloneNetworkPrefab(proPrefab, PrefabName);
        if (NetworkManager.Singleton != null &&
            !NetworkManager.Singleton.NetworkConfig.Prefabs.Contains(clonedPrefab))
        {
            NetworkManager.Singleton.AddNetworkPrefab(clonedPrefab);
        }

        FlashlightItem flashlight = clonedPrefab.GetComponent<FlashlightItem>();
        Item proItem = flashlight.itemProperties;

        Item lighthouseItem = UnityEngine.Object.Instantiate(proItem);
        lighthouseItem.name = "LighthouseFlashlightItem";
        lighthouseItem.itemName = cfg.ItemName.Value;
        lighthouseItem.creditsWorth = Mathf.Max(0, cfg.Price.Value);
        lighthouseItem.weight = 1f + Mathf.Max(0f, cfg.WeightLbs.Value) / 105f;
        lighthouseItem.requiresBattery = true;
        lighthouseItem.batteryUsage = Mathf.Max(1f, cfg.BatteryDurationMinutes.Value * 60f);
        lighthouseItem.spawnPrefab = clonedPrefab;

        Color bodyColor = ParseHexColor(cfg.BodyColorHex.Value, new Color(1f, 0.72f, 0.84f, 1f));
        Color lightColor = ParseHexColor(cfg.LightColorHex.Value, Color.white);

        if (proItem.itemIcon != null)
        {
            lighthouseItem.itemIcon = CreateTintedSprite(proItem.itemIcon, bodyColor) ?? proItem.itemIcon;
        }

        flashlight.itemProperties = lighthouseItem;
        flashlight.flashlightTypeID = 0;

        if (clonedPrefab.GetComponent<LighthouseMarker>() == null)
        {
            clonedPrefab.AddComponent<LighthouseMarker>();
        }

        ConfigureLights(flashlight, lightColor, cfg);
        ApplyBodyTint(flashlight, bodyColor);

        TerminalNode infoNode = ScriptableObject.CreateInstance<TerminalNode>();
        infoNode.name = "LighthouseFlashlightInfo";
        infoNode.clearPreviousText = true;
        infoNode.displayText =
            $"{cfg.ItemName.Value}\n\n" +
            $"High-output white beam built for long-range visibility.\n" +
            $"Battery life: {cfg.BatteryDurationMinutes.Value:0.#} minutes.\n" +
            $"Weight: {cfg.WeightLbs.Value:0.#} lbs.\n\n";

        Items.RegisterShopItem(lighthouseItem, null!, null!, infoNode, lighthouseItem.creditsWorth);

        Plugin.Log.LogInfo(
            $"Registered '{lighthouseItem.itemName}' (Price: {lighthouseItem.creditsWorth}, " +
            $"Weight: {cfg.WeightLbs.Value:0.#} lbs, Battery: {cfg.BatteryDurationMinutes.Value:0.#} min, " +
            $"Intensity: {cfg.LightIntensity.Value}, Range: {cfg.LightRange.Value}m).");
    }

    internal static void ApplyBeamSettings(Light bulb, ModConfig cfg)
    {
        Color lightColor = ParseHexColor(cfg.LightColorHex.Value, new Color(1f, 0.894f, 0.925f, 1f));
        bulb.color = lightColor;
        bulb.intensity = Mathf.Max(1f, cfg.LightIntensity.Value);
        bulb.range = Mathf.Max(1f, cfg.LightRange.Value);
        bulb.spotAngle = Mathf.Clamp(cfg.LightSpotAngle.Value, 10f, 170f);
        bulb.innerSpotAngle = Mathf.Clamp(cfg.LightInnerSpotAngle.Value, 5f, bulb.spotAngle);

        HDAdditionalLightData? hdBulb = bulb.GetComponent<HDAdditionalLightData>();
        if (hdBulb != null)
        {
            hdBulb.intensity = bulb.intensity;
            hdBulb.volumetricDimmer = Mathf.Clamp(cfg.VolumetricDimmer.Value, 0f, 2f);
            hdBulb.affectsVolumetric = cfg.VolumetricDimmer.Value > 0.001f;
            hdBulb.innerSpotPercent = Mathf.Clamp((bulb.innerSpotAngle / bulb.spotAngle) * 100f, 0f, 100f);
        }
    }

    private static void ConfigureLights(FlashlightItem flashlight, Color lightColor, ModConfig cfg)
    {
        if (flashlight.flashlightBulb != null)
        {
            ApplyBeamSettings(flashlight.flashlightBulb, cfg);
        }

        if (flashlight.flashlightBulbGlow != null)
        {
            Light glow = flashlight.flashlightBulbGlow;
            glow.color = lightColor;
            glow.intensity = Mathf.Max(0f, cfg.GlowIntensity.Value);
            glow.range = Mathf.Max(0.5f, cfg.GlowRange.Value);

            HDAdditionalLightData? hdGlow = glow.GetComponent<HDAdditionalLightData>();
            if (hdGlow != null)
            {
                hdGlow.affectsVolumetric = false;
                hdGlow.volumetricDimmer = 0f;
            }
        }
    }

    private static void ApplyBodyTint(FlashlightItem flashlight, Color bodyColor)
    {
        MeshRenderer[] renderers = flashlight.GetComponentsInChildren<MeshRenderer>(true);
        foreach (MeshRenderer renderer in renderers)
        {
            Material[] shared = renderer.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < shared.Length; i++)
            {
                Material? mat = shared[i];
                if (mat == null || mat == flashlight.bulbLight || mat == flashlight.bulbDark)
                {
                    continue;
                }

                Material tinted = new Material(mat);
                tinted.name = $"{mat.name}_LighthousePink";

                // Convert the yellow Pro-flashlight albedo texture to grayscale first
                // so the pink _BaseColor tint produces a true light pink instead of orange.
                if (tinted.HasProperty("_BaseColorMap") && tinted.GetTexture("_BaseColorMap") is Texture2D baseMap)
                {
                    Texture2D? gray = CreateDesaturatedTexture(baseMap);
                    if (gray != null)
                    {
                        tinted.SetTexture("_BaseColorMap", gray);
                    }
                }
                else if (tinted.mainTexture is Texture2D mainTex)
                {
                    Texture2D? gray = CreateDesaturatedTexture(mainTex);
                    if (gray != null)
                    {
                        tinted.mainTexture = gray;
                    }
                }

                if (tinted.HasProperty("_BaseColor"))
                {
                    tinted.SetColor("_BaseColor", bodyColor);
                }

                if (tinted.HasProperty("_Color"))
                {
                    tinted.SetColor("_Color", bodyColor);
                }

                shared[i] = tinted;
                changed = true;
            }

            if (changed)
            {
                renderer.sharedMaterials = shared;
            }
        }
    }

    private static Texture2D? CreateDesaturatedTexture(Texture2D source)
    {
        try
        {
            Texture2D copy = CopyTextureReadable(source);
            Color[] pixels = copy.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color p = pixels[i];
                float lum = 0.299f * p.r + 0.587f * p.g + 0.114f * p.b;
                // Keep dark rubber/grip parts dark, brighten painted yellow areas cleanly
                float lifted = Mathf.Clamp01(lum * 1.15f);
                pixels[i] = new Color(lifted, lifted, lifted, p.a);
            }

            copy.SetPixels(pixels);
            copy.Apply();
            return copy;
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Could not desaturate flashlight texture: {ex.Message}");
            return null;
        }
    }

    private static Sprite? CreateTintedSprite(Sprite source, Color tint)
    {
        try
        {
            Texture2D srcTex = source.texture;
            if (srcTex == null)
            {
                return null;
            }

            Texture2D copy = CopyTextureReadable(srcTex);
            Color[] pixels = copy.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color p = pixels[i];
                float lum = Mathf.Clamp01((0.299f * p.r + 0.587f * p.g + 0.114f * p.b) * 1.15f);
                pixels[i] = new Color(
                    lum * tint.r,
                    lum * tint.g,
                    lum * tint.b,
                    p.a);
            }

            copy.SetPixels(pixels);
            copy.Apply();

            return Sprite.Create(copy, source.rect, new Vector2(0.5f, 0.5f), source.pixelsPerUnit);
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Could not tint item icon, using Pro-flashlight icon instead: {ex.Message}");
            return null;
        }
    }

    private static Texture2D CopyTextureReadable(Texture2D source)
    {
        RenderTexture rt = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.sRGB);

        RenderTexture prev = RenderTexture.active;
        Graphics.Blit(source, rt);
        RenderTexture.active = rt;

        Texture2D copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);

        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return copy;
    }

    private static Color ParseHexColor(string hex, Color fallback)
    {
        if (!string.IsNullOrWhiteSpace(hex) && ColorUtility.TryParseHtmlString(hex.Trim(), out Color parsed))
        {
            return parsed;
        }

        return fallback;
    }
}
