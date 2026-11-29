using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal struct GrenadeDisplaySettings
{
    public float PinPullDistance { get; set; }
    public float TrailDistance { get; set; }
    public float IconDistance { get; set; }
    public bool ShowIcon { get; set; }
    public bool ShowTrail { get; set; }
    public bool ShowOffScreenIndicators { get; set; }
    public bool Occlusion { get; set; }
    public bool ShowExplosive { get; set; }
    public bool ShowSmoke { get; set; }
    public bool ShowFlashbang { get; set; }
    public string ExplosiveIcon { get; set; }
    public string SmokeIcon { get; set; }
    public string FlashbangIcon { get; set; }
    public float IconFillOpacity { get; set; }
    public Color IconFillColour { get; set; }

    public bool Shows(GrenadeKind kind) => kind switch
    {
        GrenadeKind.Explosive => ShowExplosive,
        GrenadeKind.Smoke => ShowSmoke,
        GrenadeKind.Flashbang => ShowFlashbang,
        _ => false
    };

    public string IconFor(GrenadeKind kind) => kind switch
    {
        GrenadeKind.Explosive => ExplosiveIcon,
        GrenadeKind.Smoke => SmokeIcon,
        GrenadeKind.Flashbang => FlashbangIcon,
        _ => "Danger"
    };
}
