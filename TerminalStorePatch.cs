using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace LighthouseFlashlight;

/// <summary>
/// Shows the Lighthouse right below the Pro-flashlight in the terminal store, with its name in pink.
/// Only the rendered text changes: <c>Terminal.buyableItemsList</c> keeps its order, because buy nodes,
/// sales and the purchase RPC all address items by their index in that list.
/// </summary>
[HarmonyPatch(typeof(Terminal))]
internal static class TerminalStorePatch
{
    private const string ProFlashlightName = "Pro-flashlight";
    private static bool _warned;

    [HarmonyPatch("TextPostProcess")]
    [HarmonyPostfix]
    private static void AfterTextPostProcess(ref string __result)
    {
        string? name = LighthouseSetup.LighthouseItem?.itemName;
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(__result) ||
            __result.IndexOf(name, StringComparison.OrdinalIgnoreCase) < 0)
        {
            return;
        }

        try
        {
            __result = Rearrange(__result, name!, TerminalColorTag());
        }
        catch (Exception ex)
        {
            if (!_warned)
            {
                _warned = true;
                Plugin.Log.LogWarning($"Could not reorder the terminal store list: {ex.Message}");
            }
        }
    }

    /// <summary>The opening rich-text tag for the configured terminal color, or null to keep the default green.</summary>
    internal static string? TerminalColorTag()
    {
        string hex = Plugin.ModConfig.TerminalColorHex.Value;
        if (string.IsNullOrWhiteSpace(hex) || !ColorUtility.TryParseHtmlString(hex.Trim(), out Color color))
        {
            return null;
        }

        return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>";
    }

    private static string Rearrange(string text, string name, string? colorTag)
    {
        List<string> lines = new List<string>(text.Split('\n'));

        int lighthouse = FindStoreLine(lines, name);
        if (lighthouse < 0)
        {
            return text;
        }

        string line = lines[lighthouse];
        if (colorTag != null)
        {
            int start = line.IndexOf(name, StringComparison.OrdinalIgnoreCase);
            line = line.Substring(0, start) + colorTag + line.Substring(start, name.Length) + "</color>" +
                   line.Substring(start + name.Length);
        }

        lines.RemoveAt(lighthouse);
        int pro = FindStoreLine(lines, ProFlashlightName);
        lines.Insert(pro >= 0 ? pro + 1 : lighthouse, line);
        return string.Join("\n", lines);
    }

    /// <summary>Finds a store entry such as "* Pro-flashlight  //  Price: $25" by its exact item name.</summary>
    private static int FindStoreLine(List<string> lines, string name)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            string trimmed = lines[i].TrimStart();
            if (!trimmed.StartsWith("*"))
            {
                continue;
            }

            string entry = trimmed.Substring(1).TrimStart();
            if (entry.StartsWith(name, StringComparison.OrdinalIgnoreCase) &&
                (entry.Length == name.Length || char.IsWhiteSpace(entry[name.Length])))
            {
                return i;
            }
        }

        return -1;
    }
}
