using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal struct IndicatorLayout
{
    public float ArcRadius;
    public float ArcAngle;
    public float ArcHalfWidth;
    public Vector2 Meters;
    public Vector2 Elevation;
    public Vector2 TextAxis;
    public float TextAngle;
    public float MeterHalfWidth;
    public float MeterHalfHeight;
    public float DetailOpacity;
    public float DetailEdge;
    public Vector2 Min;
    public Vector2 Max;
    public bool ShowIcon;
    public bool ShowMeters;
    public bool ShowElevation;
}
