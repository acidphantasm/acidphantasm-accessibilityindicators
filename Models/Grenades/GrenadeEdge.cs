using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal static class GrenadeEdge
{
    private const float EdgePaddingPixels = 12f;
    private const float ArrowExtent = 1.24f;
    private const float TurnResponse = 32f;

    public static float BadgeSize(float viewportWidth, float viewportHeight) =>
        Mathf.Min(viewportHeight * 0.032f, viewportWidth * 0.12f);

    public static float Inset(float width, float height) =>
        Mathf.Min(EdgePaddingPixels + BadgeSize(width, height) * ArrowExtent, Mathf.Min(width, height) * 0.49f);

    public static bool TryPlace(Vector3 projection, Vector2 viewOffset, float width, float height, float now,
        ref GrenadeEdgeState state, out Vector2 center, out Vector2 direction)
    {
        center = default;
        direction = default;
        if (width <= 0f || height <= 0f || (projection.z > 0f
            && projection.x is >= 0f and <= 1f && projection.y is >= 0f and <= 1f))
        {
            state = default;
            return false;
        }

        var target = float.IsFinite(viewOffset.x) && float.IsFinite(viewOffset.y) ? viewOffset.normalized : default;
        var rearTolerance = projection.z * 0.035f;
        var directlyBehind = projection.z < 0f
            && viewOffset.x * viewOffset.x + viewOffset.y * viewOffset.y <= rearTolerance * rearTolerance;
        if (directlyBehind || (target.x == 0f && target.y == 0f))
        {
            target = state.Active ? state.Direction : Vector2.down;
        }

        direction = target;
        if (state.Active && now > state.LastTime)
        {
            var previous = state.Direction;
            var cross = previous.x * target.y - previous.y * target.x;
            var dot = previous.x * target.x + previous.y * target.y;
            var turn = Mathf.Atan2(cross, dot);
            if (Mathf.Abs(turn) > 0.00025f)
            {
                turn *= 1f - Mathf.Exp(-TurnResponse * (now - state.LastTime));
                var sin = Mathf.Sin(turn);
                var cos = Mathf.Cos(turn);
                direction = new Vector2(previous.x * cos - previous.y * sin, previous.x * sin + previous.y * cos);
            }
        }

        state = new GrenadeEdgeState { Direction = direction, LastTime = now, Active = true };
        var margin = Inset(width, height);
        var x = (width * 0.5f - margin) / Mathf.Max(0.0001f, Mathf.Abs(direction.x));
        var y = (height * 0.5f - margin) / Mathf.Max(0.0001f, Mathf.Abs(direction.y));
        center = direction * Mathf.Min(x, y);
        return true;
    }
}
