using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal struct GrenadeEdgeState
{
    public Vector2 Direction;
    public float LastTime;
    public bool Active;
}
