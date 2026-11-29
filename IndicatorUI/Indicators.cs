using AccessibilityIndicators.Helpers;
using AccessibilityIndicators.Models.Grenades;
using AccessibilityIndicators.Models.Indicators;
using CommonAssets.Scripts.Audio;
using EFT;
using UnityEngine;

namespace AccessibilityIndicators.IndicatorUI;

internal static class Indicators
{
    public static bool Enable;
    public static float IndicatorOffset;
    
    public static IndicatorDisplaySettings Display;
    public static GrenadeDisplaySettings Grenades;

    public static IndicatorSoundSettings Gunshots;
    public static IndicatorSoundSettings Sprinting;
    public static IndicatorSoundSettings Walking;
    public static IndicatorSoundSettings Sneaking;
    public static IndicatorSoundSettings Voices;
    public static IndicatorSoundSettings Deaths;

    public static IndicatorSoundSettings GetSoundSettings(SoundCue cue) => cue switch
    {
        SoundCue.Shot => Gunshots,
        SoundCue.Sprint => Sprinting,
        SoundCue.Step => Walking,
        SoundCue.Sneak => Sneaking,
        SoundCue.Voice => Voices,
        SoundCue.Death => Deaths,
        _ => default
    };

    public static void PrepareDeath(Vector3? position, string id, bool isTeammate)
    {
        Panel.ShowDeath(id, isTeammate, position);
    }

    public static void PrepareVoice(Vector3 position, string id, bool isTeammate, Player source = null)
    {
        Show(SoundCue.Voice, position, id, isTeammate, source: source);
    }

    public static void PrepareShot(Vector3 position, string id, bool isTeammate, Player source = null)
    {
        Show(SoundCue.Shot, position, id, isTeammate, source: source);
    }

    public static void PrepareStep(EAudioMovementState state, Player source, float distance, float? sourceVolume = null)
    {
        if (!Enable || source == null || sourceVolume is <= 0f || GetMovementCue(state) is not {} cue)
        {
            return;
        }

        var settings = GetSoundSettings(cue);
        if (!settings.Enabled || !settings.IsInRange(distance))
        {
            return;
        }

        var isTeammate = source.IsGroupedWithMainPlayer();
        if (settings.Allows(isTeammate) && Utility.TryGetSourcePosition(source, out var position))
        {
            Show(cue, position, source.ProfileId, isTeammate, distance, sourceVolume, source);
        }
    }

    private static SoundCue? GetMovementCue(EAudioMovementState state) => state switch
    {
        EAudioMovementState.Sprint => SoundCue.Sprint,
        EAudioMovementState.Run => SoundCue.Step,
        EAudioMovementState.Duck => SoundCue.Sneak,
        _ => null
    };

    private static void Show(SoundCue cue, Vector3 position, string id, bool isTeammate, float? knownDistance = null, float? sourceVolume = null, Player source = null)
    {
        var settings = GetSoundSettings(cue);
        if (!Enable || !settings.Allows(isTeammate) || sourceVolume is <= 0f)
        {
            return;
        }

        var camera = Utility.GetMainPlayer()?.CameraPosition;
        if (camera == null)
        {
            return;
        }

        var distance = (position - camera.position).magnitude;
        if (!settings.IsInRange(knownDistance ?? distance))
        {
            return;
        }

        Panel.Show(cue, id, isTeammate, position, distance, settings.Duration, settings.FadeTime, settings.ColourFor(isTeammate), sourceVolume, source);
    }
}
