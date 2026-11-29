using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal readonly struct GrenadePin
{
    public const float Duration = 0.9f;
    public readonly Vector3 Position;
    public readonly float Time;
    public readonly GrenadeKind Kind;
    public float EndTime
    {
        get => Time + Duration;
    }

    public bool IsActive(float now) => now < EndTime;

    public bool InRange(Vector3 listener, GrenadeDisplaySettings settings) =>
        settings.Shows(Kind) && settings.PinPullDistance > 0f
        && (Position - listener).sqrMagnitude <= settings.PinPullDistance * settings.PinPullDistance;

    public GrenadePin(Vector3 position, float time, GrenadeKind kind)
    {
        Position = position;
        Time = time;
        Kind = kind;
    }
}
