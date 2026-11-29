using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal sealed class IconContour
{
    public readonly Vector2[] Points;
    public readonly Vector2[] Outward;

    public IconContour(params Vector2[] points)
    {
        Points = points;
        Outward = new Vector2[points.Length];
        var signedArea = 0f;
        for (var i = 0; i < points.Length; i++)
        {
            var a = points[i];
            var b = points[(i + 1) % points.Length];
            signedArea += a.x * b.y - a.y * b.x;
        }

        var winding = signedArea >= 0f ? 1f : -1f;
        for (var i = 0; i < points.Length; i++)
        {
            var current = points[i];
            var incoming = (current - points[(i + points.Length - 1) % points.Length]).normalized;
            var outgoing = (points[(i + 1) % points.Length] - current).normalized;
            var before = new Vector2(incoming.y, -incoming.x) * winding;
            var after = new Vector2(outgoing.y, -outgoing.x) * winding;
            var normal = (before + after).normalized;
            var miter = normal.x * before.x + normal.y * before.y;
            Outward[i] = normal * (1f / Mathf.Max(0.62f, miter));
        }
    }

    public static IconContour Circle(int segments, float width = 1f, float height = 1f)
    {
        var points = new Vector2[segments];
        for (var i = 0; i < segments; i++)
        {
            var angle = i * (2f * Mathf.PI / segments);
            points[i] = new Vector2(Mathf.Cos(angle) * width, Mathf.Sin(angle) * height);
        }

        return new IconContour(points);
    }
}
