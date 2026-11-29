using UnityEngine;

namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorArcSample
{
    public readonly float SignedSide;
    public readonly float Side;
    public readonly float Roundness;
    public readonly float EndFade;
    public readonly float MovementTail;
    public readonly float Impact;
    public readonly float ShotTaper;
    public readonly float ShotRoughness;
    public readonly float ShotCoreFactor;
    public readonly float ShotPeak;
    public readonly float ShotRippleTaper;

    public IndicatorArcSample(float fraction, bool shot)
    {
        SignedSide = 2f * fraction - 1f;
        Side = Mathf.Abs(SignedSide);
        var tip = 1f - Side;
        var shotProfile = Mathf.Sqrt(Mathf.Clamp01(Mathf.Sin(fraction * Mathf.PI)));
        var roundedShotTip = 0.55f * RoundedCap(Side, 0.80f);
        var shotTipBlend = Mathf.SmoothStep(0f, 1f, (Side - 0.80f) / 0.12f);
        Roundness = shot ? Mathf.Lerp(shotProfile, roundedShotTip, shotTipBlend) : RoundedCap(Side, 0.57f);
        EndFade = Mathf.SmoothStep(0f, 1f, tip * (shot ? 3.15f : 3.0f));
        MovementTail = Mathf.SmoothStep(0f, 1f, (Side - 0.55f) / 0.34f) * Roundness;
        Impact = Mathf.SmoothStep(0f, 1f, 1f - Side * 3.4f);
        ShotTaper = Mathf.Lerp(0.37f, 1f, Mathf.SmoothStep(0f, 1f, 1f - Side));
        ShotRoughness = 0.48f * Mathf.SmoothStep(0f, 1f, 1f - Side / 0.60f);
        ShotCoreFactor = Mathf.Clamp01(Side * 15f);

        const float nearSection = 0.20f;
        var nearHeight = Mathf.Lerp(1f, 0.72f, Side / nearSection);
        var outer = Mathf.Max(0f, Side - nearSection);
        var fastDecay = outer * Mathf.SmoothStep(0f, 1f, outer / 0.055f);
        ShotPeak = nearHeight * Mathf.Exp(-9.8f * fastDecay);
        ShotRippleTaper = 1f - 0.35f * Mathf.SmoothStep(0f, 1f, (Side - 0.58f) / 0.42f);
    }

    private static float RoundedCap(float side, float start)
    {
        var progress = Mathf.Clamp01((side - start) / (1f - start));
        return Mathf.Sqrt(Mathf.Max(0f, 1f - progress * progress));
    }
}
