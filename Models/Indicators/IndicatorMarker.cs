using AccessibilityIndicators.Models.Movement;
using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal struct IndicatorMarker
{
    public SoundCue Cue;
    public string Id;
    public bool IsTeammate;
    public float WaveStart;
    public float Bearing;
    public VerticalityValues Elevation;
    public int Meters;
    public float Distance;
    public float Proximity;
    public float? SourceVolume;
    public float Start;
    public float Duration;
    public float FadeTime;
    public float RefreshAlpha;
    public float? ExitOpacity;
    public Color Colour;
    public int DeathLane;
    public float? DeathDetailEdge;
    public MovementTransition MovementTransition;

    public Color DisplayColour(float now)
    {
        var weight = MovementTransition.Weight(now);
        if (weight >= 1f)
        {
            return MovementTransition.Colour;
        }

        return weight > 0f ? Color.Lerp(Colour, MovementTransition.Colour, weight) : Colour;
    }

    public int Lane
    {
        get => Cue switch
        {
            SoundCue.Shot => 0,
            SoundCue.Death => DeathLane,
            SoundCue.Voice => 2,
            _ => 1
        };
    }
    public (string Id, int Lane, bool Death) Key => (Id, Lane, Cue == SoundCue.Death);

    public float Life(float now) => Mathf.Clamp01(1f - (now - Start) / (Duration + FadeTime));

    public readonly float Opacity(float now)
    {
        const float recoveryTime = 0.10f;
        var age = now - Start;
        if (age < Duration)
        {
            return Mathf.Approximately(RefreshAlpha, 1f) || age >= recoveryTime ? 1f : Mathf.SmoothStep(RefreshAlpha, 1f, age / recoveryTime);
        }

        return FadeTime > 0f ? 1f - Mathf.SmoothStep(0f, 1f, (age - Duration) / FadeTime) : 0f;
    }

    public float Priority(float now)
    {
        return 2f * Life(now) + Proximity + (Cue == SoundCue.Shot ? 0.6f : 0f) - (IsTeammate ? 0.35f : 0f);
    }
}
