using System;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LighthouseFlashlight;

/// <summary>
/// LethalLib's CloneNetworkPrefab marks the cloned prefab HideAndDontSave so the template stays out of
/// the scene. Spawned copies inherit those flags, and Unity's FindObjectsByType skips DontSave objects,
/// which is how the game finds items to save, despawn and sync. Without this patch a Lighthouse is never
/// written to the save file and vanishes when the lobby is reloaded.
/// </summary>
internal static class ItemPersistencePatch
{
    private static bool _loggedSpawnDiagnostics;

    [HarmonyPatch(typeof(GrabbableObject), "Start")]
    [HarmonyPostfix]
    private static void OnItemStart(GrabbableObject __instance)
    {
        if (!LighthouseSetup.IsLighthouse(__instance))
        {
            return;
        }

        GameObject root = __instance.gameObject;
        HideFlags rootFlagsBefore = root.hideFlags;
        HideFlags componentFlagsBefore = __instance.hideFlags;
        bool foundBefore = !_loggedSpawnDiagnostics && IsFoundBySceneQueries(__instance);

        int cleared = ClearHideFlags(root);

        if (!_loggedSpawnDiagnostics)
        {
            _loggedSpawnDiagnostics = true;
            Plugin.Log.LogInfo(
                $"[Diag] Lighthouse spawned: GameObject.hideFlags={rootFlagsBefore}, component.hideFlags={componentFlagsBefore}, " +
                $"cleared on {cleared} objects, found by FindObjectsByType before={foundBefore}, after={IsFoundBySceneQueries(__instance)}");
        }
    }

    [HarmonyPatch(typeof(GameNetworkManager), "SaveItemsInShip")]
    [HarmonyPrefix]
    private static void BeforeSaveItemsInShip()
    {
        try
        {
            GrabbableObject[] found = Object.FindObjectsByType<GrabbableObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            int lighthousesFound = 0;
            foreach (GrabbableObject item in found)
            {
                if (LighthouseSetup.IsLighthouse(item))
                {
                    lighthousesFound++;
                }
            }

            int lighthousesInScene = 0;
            foreach (FlashlightItem flashlight in Resources.FindObjectsOfTypeAll<FlashlightItem>())
            {
                if (LighthouseSetup.IsLighthouse(flashlight) && flashlight.gameObject != LighthouseSetup.LighthouseItem?.spawnPrefab)
                {
                    lighthousesInScene++;
                }
            }

            StartOfRound? round = StartOfRound.Instance;
            bool inItemList = round != null && LighthouseSetup.LighthouseItem != null &&
                              round.allItemsList.itemsList.Contains(LighthouseSetup.LighthouseItem);

            Plugin.Log.LogInfo(
                $"[Diag] Saving ship items: {found.Length} items visible to the save, Lighthouse visible {lighthousesFound}/{lighthousesInScene}, " +
                $"in allItemsList={inItemList}, maxShipItemCapacity={(round != null ? round.maxShipItemCapacity : -1)}");
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Save diagnostics failed: {ex.Message}");
        }
    }

    private static int ClearHideFlags(GameObject root)
    {
        int cleared = 0;
        foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
        {
            GameObject go = transform.gameObject;
            if (go.hideFlags != HideFlags.None)
            {
                go.hideFlags = HideFlags.None;
                cleared++;
            }

            foreach (Component component in go.GetComponents<Component>())
            {
                if (component != null && component.hideFlags != HideFlags.None)
                {
                    component.hideFlags = HideFlags.None;
                    cleared++;
                }
            }
        }

        return cleared;
    }

    private static bool IsFoundBySceneQueries(GrabbableObject item)
    {
        foreach (GrabbableObject found in Object.FindObjectsByType<GrabbableObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (ReferenceEquals(found, item))
            {
                return true;
            }
        }

        return false;
    }
}
