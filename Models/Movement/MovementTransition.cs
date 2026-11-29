using AccessibilityIndicators.Models.Indicators;
using UnityEngine;

namespace AccessibilityIndicators.Models.Movement;

internal readonly struct MovementTransition(IndicatorMarker previous, float now)
{
    private const float TransitionTime = 0.14f;

    public readonly SoundCue Cue = previous.Cue;
    public readonly float WaveStart = previous.WaveStart;
    public readonly float Duration = previous.Duration;
    public readonly float Strength = previous.SourceVolume.HasValue ? Mathf.Clamp01(previous.SourceVolume.Value) : 0.48f;
    public readonly Color Colour = previous.DisplayColour(now);
    private readonly float _start = now;

    public float Weight(float now) => Duration > 0f
        ? 1f - Mathf.SmoothStep(0f, 1f, (now - _start) / TransitionTime)
        : 0f;
}
