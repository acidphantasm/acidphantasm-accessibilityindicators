using AccessibilityIndicators.Helpers;
using AccessibilityIndicators.IndicatorUI;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
// ReSharper disable InconsistentNaming

namespace AccessibilityIndicators.Patches;

internal class PlayerDeathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.OnDead), new[] { typeof(EDamageType) });
    }

    [PatchPrefix]
    static void PatchPrefix(Player __instance)
    {
        if (!Indicators.Enable || __instance == null || __instance.IsYourPlayer)
        {
            return;
        }

        var position = Utility.TryGetBodyPosition(__instance, out var bodyPosition)
            ? bodyPosition : (Vector3?)null;
        Indicators.PrepareDeath(position, __instance.ProfileId, __instance.IsGroupedWithMainPlayer());
    }
}
