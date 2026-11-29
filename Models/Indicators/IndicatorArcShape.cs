using AccessibilityIndicators.Models.Movement;
using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorArcShape(SoundCue cue,
    float radius,
    float halfAngle,
    float width,
    float strength,
    Color tint,
    float waveIntensity,
    float pulseIntensity,
    float age,
    float waveTravel,
    float shotTravel,
    float attack,
    float distanceProfile,
    MovementArcBlend movementBlend)
{
    public readonly SoundCue Cue = cue;
    public readonly float Radius = radius;
    public readonly float HalfAngle = halfAngle;
    public readonly float Width = width;
    public readonly float Strength = strength;
    public readonly Color Tint = tint;
    public readonly float WaveIntensity = waveIntensity;
    public readonly float PulseIntensity = pulseIntensity;
    public readonly float Age = age;
    public readonly float WaveTravel = waveTravel;
    public readonly float ShotTravel = shotTravel;
    public readonly float Attack = attack;
    public readonly float DistanceProfile = distanceProfile;
    public readonly MovementArcBlend MovementBlend = movementBlend;

    public bool Matches(in IndicatorArcShape other) =>
        Cue == other.Cue 
        && Tint.Equals(other.Tint)
        && Mathf.Approximately(Radius, other.Radius)
        && Mathf.Approximately(HalfAngle, other.HalfAngle)
        && Mathf.Approximately(Width, other.Width) 
        && Mathf.Approximately(Strength, other.Strength) 
        && Mathf.Approximately(WaveIntensity, other.WaveIntensity) 
        && Mathf.Approximately(PulseIntensity, other.PulseIntensity)
        && Mathf.Approximately(Age, other.Age) 
        && Mathf.Approximately(WaveTravel, other.WaveTravel) 
        && Mathf.Approximately(ShotTravel, other.ShotTravel)
        && Mathf.Approximately(Attack, other.Attack)
        && Mathf.Approximately(DistanceProfile, other.DistanceProfile)
        && MovementBlend.Matches(other.MovementBlend);
}
