using System.Collections.Generic;
using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal sealed class GrenadeTrail
{
    public const float Duration = 0.28f;
    private const float SampleInterval = 0.025f;
    private const float StopSpeedSquared = 0.25f * 0.25f;
    private const float StartSpeedSquared = 0.45f * 0.45f;
    private const float StopDelay = 0.12f;

    public readonly List<GrenadeTrailPoint> Points = new(16);
    public bool IsMoving { get; private set; }
    private float? _slowSince;

    public void Update(Vector3 position, float speedSquared, bool sleeping, float now)
    {
        while (Points.Count > 0 && now - Points[0].Time >= Duration)
        {
            Points.RemoveAt(0);
        }

        if (sleeping)
        {
            IsMoving = false;
            _slowSince = null;
            return;
        }

        if (!IsMoving)
        {
            if (speedSquared >= StartSpeedSquared)
            {
                IsMoving = true;
                Points.Add(new GrenadeTrailPoint(position, now, startsSegment: true));
            }

            return;
        }

        if (speedSquared <= StopSpeedSquared)
        {
            _slowSince ??= now;
            if (now - _slowSince.Value >= StopDelay)
            {
                IsMoving = false;
                _slowSince = null;
                return;
            }
        }
        else
        {
            _slowSince = null;
        }

        if (Points.Count == 0 || (now - Points[^1].Time >= SampleInterval
            && (position - Points[^1].Position).sqrMagnitude >= 0.000001f))
        {
            Points.Add(new GrenadeTrailPoint(position, now));
        }
    }

    public void Clear()
    {
        Points.Clear();
        IsMoving = false;
        _slowSince = null;
    }
}
