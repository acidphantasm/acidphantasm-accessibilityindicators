using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class AtlasGrenadeIconGraphic : Graphic
{
    private string _icon;
    private float _size;
    private Vector2 _direction;

    public override Texture mainTexture
    {
        get => IndicatorIconAtlas.Texture ?? base.mainTexture;
    }

    public void Draw(string icon, float size, Vector2 direction)
    {
        if (_icon == icon && Mathf.Approximately(_size, size) && _direction.Equals(direction))
        {
            return;
        }

        _icon = icon;
        _size = size;
        _direction = direction;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_icon == null || IndicatorIconAtlas.Texture == null)
        {
            return;
        }

        var tile = _icon switch
        {
            "Explosive" => 5,
            "Smoke" => 6,
            "Flash" => 7,
            "Grenade" => 10,
            _ => 4
        };
        IndicatorIconAtlas.Draw(mesh, tile, Vector2.zero, Vector2.right * (_size * 0.5f), Vector2.up * (_size * 0.5f), Color.white);
        if (_direction.sqrMagnitude > 0f)
        {
            var sideways = new Vector2(_direction.y, -_direction.x);
            IndicatorIconAtlas.Draw(mesh, 9, _direction * (_size * 0.84f), sideways * (_size * 0.30f), _direction * (_size * 0.30f), Color.white);
        }
    }
}
