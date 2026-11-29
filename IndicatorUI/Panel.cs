using EFT;
using AccessibilityIndicators.Models.Indicators;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal static class Panel
{
    public static GameObject IndicatorHUD { get; private set; }

    private static RingGraphic ring;

    public static void CreateHUD()
    {
        if (IndicatorHUD != null)
        {
            return;
        }

        IndicatorHUD = new GameObject("Accessibility Indicators", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        
        var canvas = IndicatorHUD.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        
        var scaler = IndicatorHUD.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = RingGraphic.ReferenceResolution;
        scaler.matchWidthOrHeight = RingGraphic.MatchWidthOrHeight;

        var overlay = new GameObject("Sound Ring", typeof(RectTransform));
        
        var rect = (RectTransform)overlay.transform;
        rect.SetParent(IndicatorHUD.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        
        ring = overlay.AddComponent<AtlasRingGraphic>();
        ring.raycastTarget = false;
        
        var grenades = IndicatorHUD.AddComponent<GrenadeGraphic>();
        grenades.SetLabelStyle(ring);
    }

    public static void Show(SoundCue cue, string id, bool isTeammate, Vector3 position, float distance, float duration, float fadeTime, Color colour, float? sourceVolume, Player source)
    {
        if (ring != null)
        {
            ring.Show(cue, id, isTeammate, position, distance, duration, fadeTime, colour, sourceVolume, source);
        }
    }

    public static void ShowDeath(string id, bool isTeammate, Vector3? position)
    {
        if (ring != null)
        {
            ring.ShowDeath(id, isTeammate, position);
        }
    }

    public static void Dispose()
    {
        if (IndicatorHUD != null)
        {
            Object.Destroy(IndicatorHUD);
        }
        
        ring = null;
        IndicatorHUD = null;
    }
}
