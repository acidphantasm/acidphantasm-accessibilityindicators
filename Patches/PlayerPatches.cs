using AccessibilityIndicators.IndicatorUI;
using CommonAssets.Scripts.Audio;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace AccessibilityIndicators.Patches;

internal static class MovementSound
{
    private static readonly AccessTools.FieldRef<Player, float> Distance = AccessTools.FieldRefAccess<Player, float>("_distance");

    public static void Show(Player player, EAudioMovementState state, float? volume = null)
    {
        Indicators.PrepareStep(state, player, Distance(player), volume);
    }
}

internal class DefaultPlayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.DefaultPlay));
    }

    [PatchPostfix]
    static void PatchPostfix(Player __instance, SoundBank bank, float volume, EAudioMovementState movementState)
    {
        if (bank == null || __instance == null 
            || __instance.IsYourPlayer 
            || !Indicators.Enable)
        {
            return;
        }

        MovementSound.Show(__instance, movementState, volume);
    }
}
internal class PlayStepSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.PlayStepSound));
    }

    [PatchPostfix]
    static void PatchPostfix(Player __instance)
    {
        if (__instance == null
            || __instance.IsYourPlayer
            || !Indicators.Enable)
        {
            return;
        }

        var eaudioMovementState = __instance.CurrentState?.Name == EPlayerState.Sprint
            ? EAudioMovementState.Sprint
            : __instance.Pose == EPlayerPose.Duck ? EAudioMovementState.Duck : EAudioMovementState.Run;
        MovementSound.Show(__instance, eaudioMovementState);
    }
}
internal class PlayGearSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {

        return AccessTools.Method(
        typeof(Player),
        nameof(Player.PlayGearSound),
        [typeof(SoundBank), typeof(float)]
        );
    }

    [PatchPostfix]
    static void PatchPostfix(Player __instance, float volume)
    {
        if (__instance == null 
            || __instance.IsYourPlayer 
            || !Indicators.Enable)
        {
            return;
        }

        if (__instance.CurrentState?.Name is not EPlayerState.Sprint)
        {
            return;
        }
        
        MovementSound.Show(__instance, EAudioMovementState.Sprint, volume);
    }
}
