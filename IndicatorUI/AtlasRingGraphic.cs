using UnityEngine;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class AtlasRingGraphic : RingGraphic
{
    protected override RingDetailsGraphic CreateElevation(GameObject child) => child.AddComponent<AtlasElevationGraphic>();

    protected override RingIconGraphic CreateIcon(GameObject endpoint) => endpoint.AddComponent<AtlasRingIconGraphic>();
}
