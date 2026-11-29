using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal class RingIconGraphic : Graphic
{
    private SoundCue _cue;
    private float _radius = -1f;
    private float _angle;
    private float _size;
    private Color _colour;
    private float _alpha = 1f;
    private float _scale = 1f;

    public void Draw(SoundCue cue, float radius, float angle, float size, Color colour, float alpha, float scale = 1f)
    {
        var cueChanged = _cue != cue;
        if (cueChanged || !Mathf.Approximately(_size, size) || !_colour.Equals(colour))
        {
            _cue = cue;
            _size = size;
            _colour = colour;
            SetVerticesDirty();
        }

        if (!Mathf.Approximately(_radius, radius))
        {
            _radius = radius;
            rectTransform.anchoredPosition = Vector2.up * radius;
        }

        if (cueChanged || !Mathf.Approximately(_angle, angle))
        {
            _angle = angle;
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, CounterRotation(cue, angle) * Mathf.Rad2Deg);
        }

        if (!Mathf.Approximately(_scale, scale))
        {
            _scale = scale;
            rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            canvasRenderer.SetAlpha(alpha);
        }
        else if (!Mathf.Approximately(_alpha, alpha))
        {
            canvasRenderer.SetAlpha(alpha);
        }

        _alpha = alpha;
    }

    public void Hide()
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    protected virtual float CounterRotation(SoundCue cue, float angle) => angle;

    protected virtual void DrawIcon(VertexHelper mesh, SoundCue cue, float size, Color colour) { }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        DrawIcon(mesh, _cue, _size, _colour);
    }
}
