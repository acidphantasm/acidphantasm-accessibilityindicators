using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal readonly struct GrenadeEdgeBadge(string icon, Color fillColour, float fillOpacity,
    Vector2 center, Vector2 direction, float size)
{
    public readonly string Icon = icon;
    public readonly Color FillColour = fillColour;
    public readonly float FillOpacity = fillOpacity;
    public readonly Vector2 Center = center;
    public readonly Vector2 Direction = direction;
    public readonly float Size = size;

    public bool Matches(in GrenadeEdgeBadge other) => Icon == other.Icon
        && FillColour.Equals(other.FillColour) && Mathf.Approximately(FillOpacity, other.FillOpacity)
        && Center.Equals(other.Center) && Direction.Equals(other.Direction) && Mathf.Approximately(Size, other.Size);
}
