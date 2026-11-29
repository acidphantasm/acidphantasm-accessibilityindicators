using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal readonly struct GrenadeTrailPoint
{
    public readonly Vector3 Position;
    public readonly float Time;
    public readonly bool StartsSegment;

    public GrenadeTrailPoint(Vector3 position, float time, bool startsSegment = false)
    {
        Position = position;
        Time = time;
        StartsSegment = startsSegment;
    }
}
