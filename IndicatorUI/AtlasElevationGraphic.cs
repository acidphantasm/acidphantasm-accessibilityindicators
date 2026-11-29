using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class AtlasElevationGraphic : RingDetailsGraphic
{
    public override Texture mainTexture => IndicatorIconAtlas.Texture ?? base.mainTexture;

    protected override void DrawElevationGlyphs(VertexHelper mesh, VerticalityValues elevation, float scale)
    {
        if (IndicatorIconAtlas.Texture == null)
        {
            return;
        }

        var count = elevation switch
        {
            VerticalityValues.VeryFarAbove or VerticalityValues.VeryFarBelow => 3,
            VerticalityValues.FarAbove or VerticalityValues.FarBelow => 2,
            _ => 1
        };
        var above = elevation is VerticalityValues.Above or VerticalityValues.FarAbove or VerticalityValues.VeryFarAbove;
        var size = (count == 1 ? 5.8f : 5.2f) * scale;
        var tint = above ? new Color(0.51f, 1f, 0.55f) : new Color(1f, 0.4f, 0.43f);
        for (var i = 0; i < count; i++)
        {
            var offset = (i - (count - 1) * 0.5f) * 5f * scale;
            IndicatorIconAtlas.Draw(mesh, 8, Vector2.up * offset, Vector2.right * size, Vector2.up * (above ? size : -size), tint);
        }
    }
}
