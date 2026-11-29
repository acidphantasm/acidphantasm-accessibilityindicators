using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal class RingDetailsGraphic : Graphic
{
    private float _halfWidth;
    private float _halfHeight;
    private float _iconScale;
    private float _angle;
    private float _alpha;
    private VerticalityValues _elevation = VerticalityValues.Neither;

    public void DrawBacking(Vector2 point, float angle, float halfWidth, float halfHeight, float alpha)
    {
        if (!Mathf.Approximately(_halfWidth, halfWidth) || !Mathf.Approximately(_halfHeight, halfHeight))
        {
            _halfWidth = halfWidth;
            _halfHeight = halfHeight;
            SetVerticesDirty();
        }

        if (!Mathf.Approximately(_angle, angle))
        {
            _angle = angle;
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        Draw(point, alpha);
    }

    public void DrawElevation(Vector2 point, VerticalityValues elevation, float iconScale, float alpha)
    {
        if (_elevation != elevation || !Mathf.Approximately(_iconScale, iconScale))
        {
            _elevation = elevation;
            _iconScale = iconScale;
            SetVerticesDirty();
        }

        Draw(point, alpha);
    }

    private void Draw(Vector2 point, float alpha)
    {
        rectTransform.anchoredPosition = point;
        var wasVisible = gameObject.activeSelf;
        if (!wasVisible)
        {
            gameObject.SetActive(true);
        }

        if (!wasVisible || !Mathf.Approximately(_alpha, alpha))
        {
            _alpha = alpha;
            canvasRenderer.SetAlpha(alpha);
        }
    }

    public void Hide()
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    protected virtual void DrawElevationGlyphs(VertexHelper mesh, VerticalityValues elevation, float scale) { }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_elevation == VerticalityValues.Neither)
        {
            RingGraphic.DrawMeterBacking(mesh, _halfWidth, _halfHeight);
        }
        else
        {
            DrawElevationGlyphs(mesh, _elevation, _iconScale);
        }
    }
}
