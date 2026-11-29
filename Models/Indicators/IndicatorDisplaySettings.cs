namespace AccessibilityIndicators.Models.Indicators;

internal struct IndicatorDisplaySettings
{
    public bool ShowMeters { get; set; }
    public bool ShowGrenadeMeters { get; set; }
    public float MaxMeterDistance { get; set; }
    public bool ShowElevation { get; set; }
    public float SingleChevronHeight { get; set; }
    public float DoubleChevronHeight { get; set; }
    public float TripleChevronHeight { get; set; }
    public bool ShowShotIcon { get; set; }
    public bool ShowStepIcon { get; set; }
    public bool ShowSprintIcon { get; set; }
    public bool ShowVoiceIcon { get; set; }
    public bool ShowDeathIcon { get; set; }
    public bool DisableAnimation { get; set; }
    public int MaxVisibleIndicators { get; set; }
    public bool ShowSneakIcon { get; set; }
    public float LabelScale { get; set; }
    public float IconScale { get; set; }
    public float IndicatorOpacity { get; set; }
    public float WaveIntensity { get; set; }
    public float PulseIntensity { get; set; }

    public bool ShowsDistance(float distance) =>
        ShowMeters && DistanceIsInRange(distance);

    public bool ShowsGrenadeDistance(float distance) =>
        ShowGrenadeMeters && DistanceIsInRange(distance);

    private bool DistanceIsInRange(float distance) => MaxMeterDistance <= 0f || distance <= MaxMeterDistance;

    public bool ShowIcon(SoundCue cue) => cue switch
    {
        SoundCue.Shot => ShowShotIcon,
        SoundCue.Step => ShowStepIcon,
        SoundCue.Sneak => ShowSneakIcon,
        SoundCue.Sprint => ShowSprintIcon,
        SoundCue.Voice => ShowVoiceIcon,
        SoundCue.Death => ShowDeathIcon,
        _ => false
    };
}
