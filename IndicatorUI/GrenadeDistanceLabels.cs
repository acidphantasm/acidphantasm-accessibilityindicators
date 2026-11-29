using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class GrenadeDistanceLabels(Canvas hud, RingGraphic ring)
{
    private readonly List<Label> _screen = new();

    public void BeginFrame()
    {
        foreach (var label in _screen)
        {
            label.Used = false;
        }

    }

    public void ShowOnHud(int id, int meters, Vector2 point, float scale, string icon, float size, Color fill, float opacity, Vector2 direction = default)
    {
        var label = FindLabel(_screen, hud.transform, id);
        label.Root.anchoredPosition = point;
        label.Badge.gameObject.SetActive(icon != null);
        if (icon != null)
        {
            label.Badge.Draw(new Models.Grenades.GrenadeEdgeBadge(icon, fill, opacity, Vector2.zero, direction, size));
        }
        Draw(label, meters, scale, IndicatorIconAtlas.Texture != null ? icon : null, size, direction);
    }

    public void EndFrame()
    {
        HideUnused(_screen);
    }

    private static void HideUnused(List<Label> labels)
    {
        foreach (var label in labels)
        {
            if (!label.Used && label.Root.gameObject.activeSelf)
            {
                label.Root.gameObject.SetActive(false);
            }
        }
    }

    private Label FindLabel(List<Label> labels, Transform parent, int id)
    {
        Label spare = null;
        foreach (var label in labels)
        {
            if (label.Id == id)
            {
                return label;
            }

            if (spare == null && !label.Root.gameObject.activeSelf)
            {
                spare = label;
            }
        }

        if (spare == null)
        {
            spare = new Label(parent, ring.LabelFont);
            labels.Add(spare);
        }

        spare.Id = id;
        return spare;
    }

    private void Draw(Label label, int meters, float scale, string icon, float size, Vector2 direction)
    {
        label.Used = true;
        label.Icon.Draw(icon, size, direction);
        var showText = meters >= 0 && ring.LabelFont != null;
        label.Text.gameObject.SetActive(showText);
        if (!label.Root.gameObject.activeSelf)
        {
            label.Root.gameObject.SetActive(true);
        }

        if (!showText)
        {
            label.Backing.Hide();
            return;
        }

        var point = label.Badge.gameObject.activeSelf
            ? Vector2.down * (size * RingGraphic.GrenadeLabelOffset) : Vector2.zero;
        label.Text.rectTransform.anchoredPosition = point;
        scale *= RingGraphic.GrenadeLabelScale;
        if (label.Meters != meters)
        {
            label.Meters = meters;
            label.Text.text = ring.GetMeterLabel(meters);
        }

        var textScale = RingGraphic.MeterTextBaseScale * scale;
        if (!Mathf.Approximately(label.Text.rectTransform.localScale.x, textScale))
        {
            label.Text.rectTransform.localScale = Vector3.one * textScale;
        }

        label.Backing.DrawBacking(point, 0f, ring.MeasureMeterHalfWidth(meters) * scale,
            RingGraphic.DistanceHalfHeight * scale, 1f);
    }

    private sealed class Label
    {
        public readonly RectTransform Root;
        public readonly RingDetailsGraphic Backing;
        public readonly GrenadeEdgeGraphic Badge;
        public readonly Text Text;
        public readonly AtlasGrenadeIconGraphic Icon;
        public int Id;
        public int Meters = -1;
        public bool Used;

        public Label(Transform parent, Font font)
        {
            var root = new GameObject("Grenade Distance Tag", typeof(RectTransform));
            root.SetActive(false);
            Root = (RectTransform)root.transform;
            Root.SetParent(parent, false);

            var background = new GameObject("Grenade Badge", typeof(RectTransform));
            background.transform.SetParent(Root, false);
            Badge = background.AddComponent<GrenadeEdgeGraphic>();
            Badge.raycastTarget = false;

            var glyph = new GameObject("Grenade Glyph", typeof(RectTransform));
            glyph.transform.SetParent(Root, false);
            Icon = glyph.AddComponent<AtlasGrenadeIconGraphic>();
            Icon.raycastTarget = false;

            var backing = new GameObject("Backing", typeof(RectTransform));
            backing.transform.SetParent(Root, false);
            Backing = backing.AddComponent<RingDetailsGraphic>();
            Backing.raycastTarget = false;

            var text = new GameObject("Distance", typeof(RectTransform));
            text.transform.SetParent(Root, false);
            Text = text.AddComponent<Text>();
            Text.font = font;
            Text.fontSize = RingGraphic.DistanceFontSize;
            Text.fontStyle = FontStyle.Bold;
            Text.alignment = TextAnchor.MiddleCenter;
            Text.raycastTarget = false;
            Text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Text.rectTransform.sizeDelta = new Vector2(160f, 58f);
        }
    }
}
