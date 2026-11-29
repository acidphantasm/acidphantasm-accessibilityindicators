using AccessibilityIndicators.Models.Grenades;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class GrenadeEdgeGraphic : Graphic
{
    private readonly GrenadeMesh _geometry = new();
    private GrenadeEdgeBadge _badge;
    private bool _hasBadge;

    public void Draw(in GrenadeEdgeBadge badge)
    {
        if (_hasBadge && _badge.Matches(badge))
        {
            return;
        }

        _badge = badge;
        _hasBadge = true;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (!_hasBadge)
        {
            return;
        }

        _geometry.Clear();
        var right = Vector3.right * _badge.Size;
        var up = Vector3.up * _badge.Size;
        _geometry.DrawBadgeBackground(_badge.FillColour, _badge.FillOpacity, Vector3.zero, right, up);

        for (var i = 0; i < _geometry.Vertices.Count; i++)
        {
            mesh.AddVert(_geometry.Vertices[i], _geometry.Colours[i], Vector2.zero);
        }

        for (var i = 0; i < _geometry.Indices.Count; i += 3)
        {
            mesh.AddTriangle(_geometry.Indices[i], _geometry.Indices[i + 1], _geometry.Indices[i + 2]);
        }
    }
}
