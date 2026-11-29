using System.Collections.Generic;

namespace AccessibilityIndicators.Models.Indicators;

internal sealed class IndicatorRibbon
{
    public const int Columns = 7;
    private static readonly IndicatorRibbon CloseShot = new(128, true);
    private static readonly IndicatorRibbon MidShot = new(96, true);
    private static readonly IndicatorRibbon FarShot = new(64, true);
    private static readonly IndicatorRibbon CloseMovement = new(64, false);
    private static readonly IndicatorRibbon MidMovement = new(48, false);
    private static readonly IndicatorRibbon FarMovement = new(32, false);

    public readonly IndicatorArcSample[] Samples;
    public readonly List<int> Indices;

    private IndicatorRibbon(int segments, bool shot)
    {
        Samples = new IndicatorArcSample[segments + 1];
        Indices = new List<int>(segments * (Columns - 1) * 6);
        for (var i = 0; i < Samples.Length; i++)
        {
            Samples[i] = new IndicatorArcSample((float)i / segments, shot);
        }

        for (var i = 0; i < segments; i++)
        {
            var first = i * Columns;
            for (var column = 0; column < Columns - 1; column++)
            {
                var a = first + column;
                var b = a + Columns;
                Indices.Add(a);
                Indices.Add(b);
                Indices.Add(a + 1);
                Indices.Add(a + 1);
                Indices.Add(b);
                Indices.Add(b + 1);
            }
        }
    }

    public static IndicatorRibbon For(bool shot, float halfLength)
    {
        if (shot)
        {
            return halfLength >= 126f ? CloseShot : halfLength >= 78f ? MidShot : FarShot;
        }

        return halfLength >= 95f ? CloseMovement : halfLength >= 60f ? MidMovement : FarMovement;
    }
}
