using System.Runtime.CompilerServices;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace LighthouseFlashlight;

/// <summary>
/// The Lighthouse keeps flashlightTypeID 0, so it shares the Pro-flashlight's helmet light. That light
/// is switched on from several places that never call ChangeHelmetLight (vanilla PocketItem and its
/// ClientRpc, mods such as FlashlightToggle), and SwitchToItemSlot calls EquipItem before updating
/// currentlyHeldObjectServer. Instead of guessing at those call sites, the beam profile is reconciled
/// once per frame in LateUpdate, which runs for every player (local and remote) before rendering.
/// </summary>
[HarmonyPatch(typeof(PlayerControllerB))]
internal static class HelmetLightPatch
{
    private sealed class HelmetState
    {
        public HelmetState(BeamLight.Snapshot vanilla)
        {
            Vanilla = vanilla;
        }

        public BeamLight.Snapshot Vanilla { get; }
        public bool LighthouseApplied { get; set; }
    }

    private static readonly ConditionalWeakTable<Light, HelmetState> States = new();
    private static bool _loggedDiagnostics;

    [HarmonyPatch("LateUpdate")]
    [HarmonyPostfix]
    private static void SyncHelmetLight(PlayerControllerB __instance)
    {
        Light? helmet = __instance.helmetLight;

        // An unlit helmet light is invisible: it keeps its current profile until a flashlight lights it.
        if (helmet == null || !helmet.enabled)
        {
            return;
        }

        FlashlightItem? source = FindLitFlashlight(__instance);
        if (source == null)
        {
            return;
        }

        bool wantLighthouse = LighthouseSetup.IsLighthouse(source);
        if (!States.TryGetValue(helmet, out HelmetState state))
        {
            state = new HelmetState(BeamLight.Capture(helmet));
            States.Add(helmet, state);
        }

        if (state.LighthouseApplied == wantLighthouse)
        {
            return;
        }

        if (wantLighthouse)
        {
            BeamLight.ApplyLighthouse(helmet, Plugin.ModConfig);
            LogDiagnosticsOnce(helmet, state.Vanilla);
        }
        else
        {
            BeamLight.Restore(helmet, state.Vanilla);
        }

        state.LighthouseApplied = wantLighthouse;
    }

    /// <summary>
    /// The flashlight currently lighting this player's helmet light: the held one (other clients see a
    /// held flashlight through the helmet light), else the pocketed one, else any lit flashlight in the
    /// inventory (late joiners never receive pocketedFlashlight).
    /// </summary>
    private static FlashlightItem? FindLitFlashlight(PlayerControllerB player)
    {
        if (player.currentlyHeldObjectServer is FlashlightItem held && held.isBeingUsed)
        {
            return held;
        }

        if (player.pocketedFlashlight is FlashlightItem pocketed && pocketed.isBeingUsed && pocketed.playerHeldBy == player)
        {
            return pocketed;
        }

        GrabbableObject[]? slots = player.ItemSlots;
        if (slots == null)
        {
            return null;
        }

        foreach (GrabbableObject slot in slots)
        {
            if (slot is FlashlightItem flashlight && flashlight.isBeingUsed)
            {
                return flashlight;
            }
        }

        return null;
    }

    private static void LogDiagnosticsOnce(Light helmet, BeamLight.Snapshot vanilla)
    {
        if (_loggedDiagnostics)
        {
            return;
        }

        _loggedDiagnostics = true;
        Plugin.Log.LogInfo(
            $"[Diag] Helmet light vanilla snapshot: Light.intensity={vanilla.Intensity:0.##}, " +
            $"hdIntensity={vanilla.HdIntensity:0.##}, spot={vanilla.SpotAngle:0.#}/{vanilla.InnerSpotAngle:0.#}, " +
            $"range={vanilla.Range:0.#}");
        BeamLight.LogDiagnostics("Helmet light with Lighthouse beam", helmet);
    }
}
