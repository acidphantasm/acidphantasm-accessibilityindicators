using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorExit(float start, float duration, float startOpacity)
{
    public bool IsComplete(float now) => now - start >= duration;

    public float Opacity(float now) => startOpacity * (1f - Mathf.SmoothStep(0f, 1f, (now - start) / duration));
}
