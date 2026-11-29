using AccessibilityIndicators.IndicatorUI;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace AccessibilityIndicators.Patches;

internal class GrenadePinPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.BaseGrenadeHandsController), nameof(Player.BaseGrenadeHandsController.IEventsConsumerOnAddAmmoInChamber));
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.BaseGrenadeHandsController __instance)
    {
        ShowPulse(__instance);
    }

    internal static void ShowPulse(Player.BaseGrenadeHandsController controller)
    {
        var player = controller._player;
        var grenade = controller._grenadeTransform;
        var item = controller.Item;
        if (player != null && !player.IsYourPlayer && grenade != null && item != null)
        {
            GrenadeGraphic.ShowPin(player.ProfileId, grenade.position, GrenadeGraphic.GetThrowType(item.ThrowType));
        }
    }
}

internal class GrenadeDrawPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.BaseGrenadeHandsController), nameof(Player.BaseGrenadeHandsController.IEventsConsumerOnWeapIn));
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.BaseGrenadeHandsController __instance)
    {
        GrenadePinPatch.ShowPulse(__instance);
    }
}
