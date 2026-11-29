using EFT;
using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal sealed class GrenadeTrack
{
    public readonly Grenade Grenade;
    public readonly Rigidbody Body;
    public readonly GrenadeTrail Trail = new();
    public int SeenFrame;
    public GrenadeEdgeState Edge;
    public float VisibilityExpires;
    public Vector3 VisibilityOrigin;
    public Vector3 VisibilityCenter;
    public Vector3 VisibilityRight;
    public Vector3 VisibilityUp;
    public bool BadgeVisible;

    public GrenadeTrack(Grenade grenade)
    {
        Grenade = grenade;
        Body = grenade.GetComponent<Rigidbody>();
    }
}
