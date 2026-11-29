using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorSoundSettings(bool enabled, bool showTeammates, float maxDistance, float duration, float fadeTime, Color enemyColour, Color teammateColour)
{
    public bool Enabled { get; } = enabled;
    private bool ShowTeammates { get; } = showTeammates;
    public float MaxDistance { get; } = maxDistance;
    public float Duration { get; } = duration;
    public float FadeTime { get; } = fadeTime;

    public bool Allows(bool isTeammate) => Enabled && (!isTeammate || ShowTeammates);

    public bool IsInRange(float distance) => distance <= MaxDistance || Mathf.Approximately(distance, MaxDistance);

    public Color ColourFor(bool isTeammate) => isTeammate ? teammateColour : enemyColour;
}
