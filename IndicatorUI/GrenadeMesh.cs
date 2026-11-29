using System.Collections.Generic;
using UnityEngine;
using AccessibilityIndicators.Models.Indicators;
using AccessibilityIndicators.Models.Grenades;

namespace AccessibilityIndicators.IndicatorUI;


internal sealed class GrenadeMesh
{
    private static readonly Color32 Outline = new Color32(23, 29, 40, 255);
    private static readonly IconContour BadgeCircle = IconContour.Circle(32);
    private static readonly IconContour PulseCircle = IconContour.Circle(24);
    private static readonly IconContour SourceCircle = IconContour.Circle(16);

    private static readonly Color32 White = new(255, 255, 255, 255);

    private readonly List<Vector3> _vertices = [];
    private readonly List<Color32> _colours = [];
    private readonly List<int> _indices = [];

    public List<Vector3> Vertices
    {
        get => _vertices;
    }
    public List<Color32> Colours
    {
        get => _colours;
    }
    public List<int> Indices
    {
        get => _indices;
    }

    public void Clear()
    {
        _vertices.Clear();
        _colours.Clear();
        _indices.Clear();
    }

    public void DrawPin(Vector3 position, Vector3 cameraPosition, Vector3 right, Vector3 up, float elapsed, bool disableAnimation)
    {
        var scale = Mathf.Clamp(Vector3.Distance(position, cameraPosition) * 0.10f, 1f, 3.5f);
        right = right * scale;
        up = up * scale;

        var sourceAlpha = 1f - Mathf.SmoothStep(0f, 1f, elapsed / GrenadePin.Duration);
        if (disableAnimation)
        {
            DrawContour(PulseCircle, position, right * 0.23f, up * 0.23f, WithAlpha(White, 0f), WithAlpha(White, sourceAlpha), 0.12f, 0.07f);
            return;
        }

        const int pulseCount = 3;
        const float spacing = GrenadePin.Duration * 0.19f;
        const float pulseDuration = GrenadePin.Duration - (pulseCount - 1) * spacing;
        for (var pulse = 0; pulse < pulseCount; pulse++)
        {
            var age = (elapsed - pulse * spacing) / pulseDuration;
            if (age < 0f || age >= 1f)
            {
                continue;
            }

            var radius = Mathf.Lerp(0.075f, 0.39f, age * (2f - age));
            var alpha = (1f - Mathf.SmoothStep(0f, 1f, age)) * 0.31f;
            DrawSoftDisc(PulseCircle, position, right * radius, up * radius, WithAlpha(White, alpha), 0.78f);
        }

        DrawSoftDisc(SourceCircle, position, right * 0.073f, up * 0.073f, WithAlpha(White, sourceAlpha), 0.86f);
    }

    private void DrawSoftDisc(IconContour contour, Vector3 center, Vector3 right, Vector3 up, Color32 colour, float core)
    {
        var start = _vertices.Count;
        var fade = WithAlpha(colour, 0f);
        Vertex(center, colour);
        foreach (var unit in contour.Points)
        {
            var radial = right * unit.x + up * unit.y;
            Vertex(center + radial * core, colour);
            Vertex(center + radial, fade);
        }

        for (var i = 0; i < contour.Points.Length; i++)
        {
            var current = start + 1 + i * 2;
            var next = start + 1 + (i + 1) % contour.Points.Length * 2;
            Triangle(start, current, next);
            Triangle(current, current + 1, next);
            Triangle(current + 1, next + 1, next);
        }
    }

    public void DrawTrail(GrenadeTrail trail, Vector3 position, Vector3 cameraPosition, float now, float speedSquared, bool sleeping)
    {
        trail.Update(position, speedSquared, sleeping, now);
        var points = trail.Points;
        var endpoint = new GrenadeTrailPoint(position, now);
        var appendEndpoint = trail.IsMoving && points.Count > 0 && (position - points[^1].Position).sqrMagnitude >= 0.000001f;
        var count = points.Count + (appendEndpoint ? 1 : 0);
        if (count < 2)
        {
            return;
        }

        var clear = WithAlpha(White, 0f);
        var previousSide = Vector3.zero;
        var first = _vertices.Count;
        for (var i = 0; i < count; i++)
        {
            var point = i == points.Count ? endpoint : points[i];
            var startsSegment = i == 0 || point.StartsSegment;
            if (startsSegment)
            {
                previousSide = Vector3.zero;
            }

            var before = startsSegment ? point.Position : points[i - 1].Position;
            var after = i + 1 < points.Count
                ? (points[i + 1].StartsSegment ? point.Position : points[i + 1].Position)
                : i + 1 < count ? endpoint.Position : point.Position;
            
            var direction = (after - point.Position).normalized + (point.Position - before).normalized;
            var side = Vector3.Cross(direction, cameraPosition - point.Position).normalized;
            if (side.sqrMagnitude < 0.000001f)
            {
                side = previousSide;
            }
            else if (Vector3.Dot(side, previousSide) < 0f)
            {
                side *= -1f;
            }

            previousSide = side;
            var life = Mathf.Clamp01(1f - (now - point.Time) / GrenadeTrail.Duration);
            var colour = new Color32(255, 255, 255, (byte)(110f * life));
            var width = side * (0.034f * life);
            Vertex(point.Position - width, clear);
            Vertex(point.Position - width * 0.62f, colour);
            Vertex(point.Position + width * 0.62f, colour);
            Vertex(point.Position + width, clear);
            if (startsSegment)
            {
                continue;
            }

            var row = first + (i - 1) * 4;
            for (var band = 0; band < 3; band++)
            {
                var a = row + band;
                Triangle(a, a + 1, a + 5);
                Triangle(a, a + 5, a + 4);
            }
        }
    }

    public static float BadgeSize(float distance) => Mathf.Clamp(distance * 0.022f, 0.16f, 0.8f);

    public void DrawBadgeBackground(Color fillColour, float fillOpacity, Vector3 center, Vector3 right, Vector3 up)
    {
        var fill = new Color(fillColour.r, fillColour.g, fillColour.b, fillOpacity);
        DrawContour(BadgeCircle, center, right * 0.52f, up * 0.52f, fill, Outline, 0.125f, 0.085f);
    }

    private void DrawContour(IconContour contour, Vector3 center, Vector3 right, Vector3 up,
        Color32 fill, Color32 outline, float stroke, float feather, Vector2 anchor = default)
    {
        const int columns = 4;
        var start = _vertices.Count;
        var fade = WithAlpha(outline, 0f);
        Vertex(center + right * anchor.x + up * anchor.y, fill);
        for (var i = 0; i < contour.Points.Length; i++)
        {
            var point = contour.Points[i];
            var normal = contour.Outward[i];
            var inner = center + right * point.x + up * point.y;
            var direction = right * normal.x + up * normal.y;
            Vertex(inner, fill);
            Vertex(inner, outline);
            Vertex(inner + direction * stroke, outline);
            Vertex(inner + direction * (stroke + feather), fade);
        }

        for (var i = 0; i < contour.Points.Length; i++)
        {
            var current = start + 1 + i * columns;
            var next = start + 1 + (i + 1) % contour.Points.Length * columns;
            Triangle(start, current, next);
            Triangle(current + 1, current + 2, next + 1);
            Triangle(current + 2, next + 2, next + 1);
            Triangle(current + 2, current + 3, next + 2);
            Triangle(current + 3, next + 3, next + 2);
        }
    }

    private static Color32 WithAlpha(Color32 colour, float alpha) =>
        new Color32(colour.r, colour.g, colour.b, (byte)Mathf.RoundToInt(255f * alpha));

    private void Vertex(Vector3 position, Color32 colour)
    {
        _vertices.Add(position);
        _colours.Add(colour);
    }

    private void Triangle(int a, int b, int c)
    {
        _indices.Add(a);
        _indices.Add(b);
        _indices.Add(c);
    }
}
