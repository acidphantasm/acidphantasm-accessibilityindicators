using AccessibilityIndicators.Helpers;
using AccessibilityIndicators.IndicatorUI;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace AccessibilityIndicators.Patches;

internal class PhraseSpeakerClassPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseSpeaker), nameof(BaseSpeaker.Play));
    }

    [PatchPostfix]
    static void PatchPostfix(BaseSpeaker __instance, EPhraseTrigger trigger)
    {
        if (!Indicators.Enable 
            || !Indicators.Voices.Enabled 
            || __instance == null
            || trigger is EPhraseTrigger.OnBeingHurtDissapoinment or EPhraseTrigger.OnBeingHurt
                or EPhraseTrigger.OnBreath or EPhraseTrigger.OnDeath)
        {
            return;
        }

        var player = Utility.GetProfileByID(__instance.Id);
        if (player == null || player.IsYourPlayer)
        {
            return;
        }

        if (Utility.TryGetSourcePosition(player, out var position))
        {
            Indicators.PrepareVoice(position, player.ProfileId, player.IsGroupedWithMainPlayer(), player);
        }

    }
}
