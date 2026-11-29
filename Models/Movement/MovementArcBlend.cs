using AccessibilityIndicators.Models.Indicators;
using UnityEngine;

namespace AccessibilityIndicators.Models.Movement;

internal readonly struct MovementArcBlend(SoundCue cue, float age, float travel, float strength, float weight)
{
    public readonly SoundCue Cue = cue;
    public readonly float Age = age;
    public readonly float Travel = travel;
    public readonly float Strength = strength;
    public readonly float Weight = weight;

    public bool Matches(in MovementArcBlend other) => Cue == other.Cue
        && Mathf.Approximately(Age, other.Age) && Mathf.Approximately(Travel, other.Travel)
        && Mathf.Approximately(Strength, other.Strength) && Mathf.Approximately(Weight, other.Weight);
}
