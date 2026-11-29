using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class AtlasRingIconGraphic : RingIconGraphic
{
    public override Texture mainTexture => IndicatorIconAtlas.Texture ?? base.mainTexture;

    protected override float CounterRotation(SoundCue cue, float angle) =>
        cue == SoundCue.Shot && IndicatorIconAtlas.Texture != null ? 0f : angle;

    protected override void DrawIcon(VertexHelper mesh, SoundCue cue, float size, Color colour)
    {
        if (IndicatorIconAtlas.Texture == null)
        {
            return;
        }

        var tile = cue switch
        {
            SoundCue.Shot => 1,
            SoundCue.Voice => 2,
            SoundCue.Death => 3,
            _ => 0
        };
        var tint = cue == SoundCue.Death ? colour : Color.Lerp(Color.white, colour, 0.13f);
        var extent = size * 0.88f;
        IndicatorIconAtlas.Draw(mesh, tile, Vector2.zero, Vector2.right * extent, Vector2.up * extent, tint);
    }
}
