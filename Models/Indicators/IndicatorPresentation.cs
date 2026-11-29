namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorPresentation(IndicatorMarker marker, IndicatorLayout layout, IndicatorExit? exit = null)
{
    public readonly IndicatorMarker Marker = marker;
    public readonly IndicatorLayout Layout = layout;
    public readonly IndicatorExit? Exit = exit;

}
