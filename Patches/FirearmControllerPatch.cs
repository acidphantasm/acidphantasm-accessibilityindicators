using SPT.Reflection.Patching;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using EFT;
using AccessibilityIndicators.IndicatorUI;
using AccessibilityIndicators.Helpers;
// ReSharper disable InconsistentNaming

namespace AccessibilityIndicators.Patches;

internal class FirearmControllerPatch : ModulePatch
{
    private static readonly AccessTools.FieldRef<Player.FirearmController, Player> ShotPlayer = AccessTools.FieldRefAccess<Player.FirearmController, Player>("_player");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.InitiateShot));
    }

    [PatchPostfix]
    static void PatchPostfix(Player.FirearmController __instance, Vector3 shotPosition)
    {
        if (__instance == null || !Indicators.Enable || !Indicators.Gunshots.Enabled)
        {
            return;
        }

        var player = ShotPlayer(__instance);
        if (player == null || player.IsYourPlayer)
        {
            return;
        }

        var isTeammate = player.IsGroupedWithMainPlayer();

        Indicators.PrepareShot(shotPosition, player.ProfileId, isTeammate, player);
    }
}
