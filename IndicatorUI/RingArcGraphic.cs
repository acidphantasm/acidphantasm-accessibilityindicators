using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class RingArcGraphic : Graphic
{
    private IndicatorArcShape _shape;
    private bool _hasShape;
    private float _angle;
    private float _alpha = 1f;
    private IndicatorRibbon _ribbon;
    private Vector2[] _normals;
    private float _halfAngle;

    public string SourceId { get; set; }
    public int Lane { get; set; }
    public bool IsDeath { get; set; }
    public float ShownAt { get; set; }
    public RingIconGraphic Icon { get; set; }

    public void Present(in IndicatorArcShape shape, float angle, float alpha)
    {
        if (!_hasShape || !_shape.Matches(shape))
        {
            _shape = shape;
            _hasShape = true;
            SetVerticesDirty();
        }

        if (!Mathf.Approximately(_angle, angle))
        {
            _angle = angle;
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg);
        }

        if (!Mathf.Approximately(_alpha, alpha))
        {
            _alpha = alpha;
            canvasRenderer.SetAlpha(alpha);
        }

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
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

    internal Vector2[] GetRibbonNormals(IndicatorRibbon ribbon, float halfAngle)
    {
        if (_ribbon != ribbon || !Mathf.Approximately(_halfAngle, halfAngle))
        {
            _ribbon = ribbon;
            _halfAngle = halfAngle;
            if (_normals == null || _normals.Length < ribbon.Samples.Length)
            {
                _normals = new Vector2[ribbon.Samples.Length];
            }

            for (var i = 0; i < ribbon.Samples.Length; i++)
            {
                var angle = ribbon.Samples[i].SignedSide * halfAngle;
                _normals[i] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            }
        }

        return _normals;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_hasShape)
        {
            RingGraphic.DrawLocalArc(mesh, this, _shape);
        }
    }
}
