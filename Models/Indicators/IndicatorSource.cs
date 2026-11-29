using EFT;
using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal struct IndicatorSource
{
    public Player Player;
    public bool Dead;
    public Vector3 Position;
    public Vector3 TargetPosition;
    public Vector3 Velocity;
    public float MotionTime;
    public float TrackUntil;
    public int PoseFrame;
    public int UsedFrame;
    public float Distance;
    public float Proximity;
    public float Bearing;
    public int Meters;
    public VerticalityValues Elevation;

    public void ApplyPose(ref IndicatorMarker marker)
    {
        marker.Distance = Distance;
        marker.Proximity = Proximity;
        marker.Bearing = Bearing;
        marker.Meters = Meters;
        marker.Elevation = Elevation;
    }
}
