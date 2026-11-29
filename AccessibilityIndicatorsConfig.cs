using AccessibilityIndicators.IndicatorUI;
using AccessibilityIndicators.Models.Grenades;
using AccessibilityIndicators.Models.Indicators;
using BepInEx.Configuration;
using UnityEngine;

namespace AccessibilityIndicators;

internal static class AccessibilityIndicatorsConfig
{
    private const string ConfigGeneral = "1. General";
    private static ConfigEntry<bool> enable;

    private const string ConfigLayout = "2. HUD Layout & Readability";
    private static ConfigEntry<float> indicatorOffset;
    private static ConfigEntry<int> maxVisibleIndicators;
    private static ConfigEntry<int> indicatorOpacity;
    private static ConfigEntry<int> iconScale;

    private const string ConfigDistanceElevation = "3. Distance & Elevation";
    private static ConfigEntry<bool> showMeters;
    private static ConfigEntry<bool> showGrenadeMeters;
    private static ConfigEntry<float> maxMeterDistance;
    private static ConfigEntry<int> labelScale;
    private static ConfigEntry<bool> showElevation;
    private static ConfigEntry<float> singleChevronHeight;
    private static ConfigEntry<float> doubleChevronHeight;
    private static ConfigEntry<float> tripleChevronHeight;

    private const string ConfigAnimation = "4. Animation";
    private static ConfigEntry<bool> disableAnimation;
    private static ConfigEntry<int> waveIntensity;
    private static ConfigEntry<int> pulseIntensity;

    private const string ConfigGunshots = "5. Gunshots";
    private static ConfigEntry<bool> gunshotEnabled;
    private static ConfigEntry<bool> gunshotTeammates;
    private static ConfigEntry<bool> gunshotIcon;
    private static ConfigEntry<float> gunshotRange;
    private static ConfigEntry<float> gunshotDuration;
    private static ConfigEntry<float> gunshotFade;
    private static ConfigEntry<Color> gunshotEnemyColour;
    private static ConfigEntry<Color> gunshotTeammateColour;

    private const string ConfigSprinting = "6. Sprinting";
    private static ConfigEntry<bool> sprintEnabled;
    private static ConfigEntry<bool> sprintTeammates;
    private static ConfigEntry<bool> sprintIcon;
    private static ConfigEntry<float> sprintRange;
    private static ConfigEntry<float> sprintDuration;
    private static ConfigEntry<float> sprintFade;
    private static ConfigEntry<Color> sprintEnemyColour;
    private static ConfigEntry<Color> sprintTeammateColour;

    private const string ConfigWalking = "7. Walking";
    private static ConfigEntry<bool> walkEnabled;
    private static ConfigEntry<bool> walkTeammates;
    private static ConfigEntry<bool> walkIcon;
    private static ConfigEntry<float> walkRange;
    private static ConfigEntry<float> walkDuration;
    private static ConfigEntry<float> walkFade;
    private static ConfigEntry<Color> walkEnemyColour;
    private static ConfigEntry<Color> walkTeammateColour;

    private const string ConfigSneaking = "8. Sneaking";
    private static ConfigEntry<bool> sneakEnabled;
    private static ConfigEntry<bool> sneakTeammates;
    private static ConfigEntry<bool> sneakIcon;
    private static ConfigEntry<float> sneakRange;
    private static ConfigEntry<float> sneakDuration;
    private static ConfigEntry<float> sneakFade;
    private static ConfigEntry<Color> sneakEnemyColour;
    private static ConfigEntry<Color> sneakTeammateColour;

    private const string ConfigVoices = "9. Voice Lines";
    private static ConfigEntry<bool> voiceEnabled;
    private static ConfigEntry<bool> voiceTeammates;
    private static ConfigEntry<bool> voiceIcon;
    private static ConfigEntry<float> voiceRange;
    private static ConfigEntry<float> voiceDuration;
    private static ConfigEntry<float> voiceFade;
    private static ConfigEntry<Color> voiceEnemyColour;
    private static ConfigEntry<Color> voiceTeammateColour;

    private const string ConfigGrenades = "10. Grenades";
    private static ConfigEntry<float> pinPullDistance;
    private static ConfigEntry<float> grenadeTrailDistance;
    private static ConfigEntry<float> grenadeIconDistance;
    private static ConfigEntry<bool> showGrenadeIcon;
    private static ConfigEntry<bool> showGrenadeTrail;
    private static ConfigEntry<bool> showExplosiveGrenades;
    private static ConfigEntry<string> explosiveGrenadeIcon;
    private static ConfigEntry<bool> showSmokeGrenades;
    private static ConfigEntry<string> smokeGrenadeIcon;
    private static ConfigEntry<bool> showFlashbangs;
    private static ConfigEntry<string> flashbangIcon;
    private static ConfigEntry<int> grenadeIconFillOpacity;
    private static ConfigEntry<Color> grenadeIconFillColour;
    private static ConfigEntry<bool> showOffScreenGrenadeIndicators;
    private static ConfigEntry<bool> grenadeOcclusion;

    private const string ConfigDeaths = "11. Death";
    private static ConfigEntry<bool> deathEnabled;
    private static ConfigEntry<bool> deathTeammates;
    private static ConfigEntry<bool> deathIcon;
    private static ConfigEntry<float> deathRange;
    private static ConfigEntry<float> deathDuration;
    private static ConfigEntry<float> deathFade;
    private static ConfigEntry<Color> deathEnemyColour;
    private static ConfigEntry<Color> deathTeammateColour;

    public static void InitAAConfig(ConfigFile config)
    {
        var order = 500;

        // General
        enable = config.Bind(
            ConfigGeneral,
            "Enable Mod",
            true,
            new ConfigDescription(
                "Enable or disable the mod.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        
        // Layout
        indicatorOffset = config.Bind(
            ConfigLayout,
            "Ring Offset",
            20f,
            new ConfigDescription(
                "Move the indicator rings toward or away from the centre. Positive values move them outward.",
                new AcceptableValueRange<float>(-50f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        maxVisibleIndicators = config.Bind(
            ConfigLayout,
            "Max Visible indicators",
            12,
            new ConfigDescription(
                "Limit active sound indicators.",
                new AcceptableValueRange<int>(1, RingGraphic.VisibleIndicatorLimit),
                new ConfigurationManagerAttributes { Order = order-- }));
        indicatorOpacity = config.Bind(
            ConfigLayout,
            "Indicator Opacity",
            100,
            new ConfigDescription(
                "Set the overall opacity in percent.",
                new AcceptableValueRange<int>(35, 100),
                new ConfigurationManagerAttributes { Order = order-- }));
        iconScale = config.Bind(
            ConfigLayout,
            "Icon Scale",
            100,
            new ConfigDescription(
                "Set the size of source icons and elevation chevrons in percent.",
                new AcceptableValueRange<int>(75, 150),
                new ConfigurationManagerAttributes { Order = order-- }));

        // Distance
        showMeters = config.Bind(
            ConfigDistanceElevation,
            "Show Distance Text",
            true,
            new ConfigDescription(
                "Show the sound distance beside each indicator.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        showGrenadeMeters = config.Bind(
            ConfigDistanceElevation,
            "Show Grenade Distance Text",
            true,
            new ConfigDescription(
                "Show the distance on world-space and off-screen grenade icons.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        maxMeterDistance = config.Bind(
            ConfigDistanceElevation,
            "Distance Text Max Range",
            100f,
            new ConfigDescription(
                "Set the maximum distance in meters for distance labels. Use 0 to show labels at any detected range.",
                new AcceptableValueRange<float>(0f, 500f),
                new ConfigurationManagerAttributes { Order = order-- }));
        labelScale = config.Bind(
            ConfigDistanceElevation,
            "Label Scale",
            100,
            new ConfigDescription(
                "Set the size of the distance text and its backing in percent.",
                new AcceptableValueRange<int>(75, 150),
                new ConfigurationManagerAttributes { Order = order-- }));
        showElevation = config.Bind(
            ConfigDistanceElevation,
            "Show Elevation",
            true,
            new ConfigDescription(
                "Show chevrons when sound sources are above or below you.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        singleChevronHeight = config.Bind(
            ConfigDistanceElevation,
            "Single Chevron Height Threshold",
            4f,
            new ConfigDescription(
                "Show single chevrons when the vertical difference exceeds this many meters.",
                new AcceptableValueRange<float>(0f, 10f),
                new ConfigurationManagerAttributes { Order = order-- }));
        doubleChevronHeight = config.Bind(
            ConfigDistanceElevation,
            "Double Chevron Height Threshold",
            10f,
            new ConfigDescription(
                "Show double chevrons when the vertical difference exceeds this many meters.",
                new AcceptableValueRange<float>(10f, 20f),
                new ConfigurationManagerAttributes { Order = order-- }));
        tripleChevronHeight = config.Bind(
            ConfigDistanceElevation,
            "Triple Chevron Height Threshold",
            20f,
            new ConfigDescription(
                "Show triple chevrons when the vertical difference exceeds this many meters.",
                new AcceptableValueRange<float>(20f, 30f),
                new ConfigurationManagerAttributes { Order = order-- }));

        // Aniomation

        disableAnimation = config.Bind(
            ConfigAnimation,
            "Disable Animation",
            false,
            new ConfigDescription(
                "Does what it says, turns off the animations on indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        waveIntensity = config.Bind(
            ConfigAnimation,
            "Wave Intensity",
            100,
            new ConfigDescription(
                "Set wave strength. Use 0 to remove the wave effect.",
                new AcceptableValueRange<int>(0, 300),
                new ConfigurationManagerAttributes { Order = order-- }));

        pulseIntensity = config.Bind(
            ConfigAnimation,
            "Pulse Intensity",
            100,
            new ConfigDescription(
                "Set the strength of travelling brightness pulses, gunshot flashes, and the death skull pulse in percent. Use 0 to remove these effects.",
                new AcceptableValueRange<int>(0, 150),
                new ConfigurationManagerAttributes { Order = order-- }));

        // Gunshots
        gunshotEnabled = config.Bind(
            ConfigGunshots,
            "Enable Gunshots",
            true,
            new ConfigDescription(
                "Show indicators for gunshot sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotTeammates = config.Bind(
            ConfigGunshots,
            "Show Teammate Gunshots",
            false,
            new ConfigDescription(
                "Show indicators from teammates for gunshot sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotIcon = config.Bind(
            ConfigGunshots,
            "Show Gunshot Icon",
            true,
            new ConfigDescription(
                "Show the icon on gunshot indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotRange = config.Bind(
            ConfigGunshots,
            "Max Gunshot Distance",
            200f,
            new ConfigDescription(
                "Set the maximum distance in meters for gunshot indicators.",
                new AcceptableValueRange<float>(1f, 500f),
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotDuration = config.Bind(
            ConfigGunshots,
            "Gunshot Duration",
            0.7f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the last sound.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotFade = config.Bind(
            ConfigGunshots,
            "Gunshot Fade Time",
            0.2f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotEnemyColour = config.Bind(
            ConfigGunshots,
            "Enemy Gunshot Colour",
            new Color(1f, 0.34f, 0.10f),
            new ConfigDescription(
                "Set the colour of gunshot indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        gunshotTeammateColour = config.Bind(
            ConfigGunshots,
            "Teammate Gunshot Colour",
            new Color(1f, 0.71f, 0.29f),
            new ConfigDescription(
                "Set the colour of gunshot indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        
        // Sprint
        sprintEnabled = config.Bind(
            ConfigSprinting,
            "Enable Sprinting",
            true,
            new ConfigDescription(
                "Show indicators for sprint sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintTeammates = config.Bind(
            ConfigSprinting,
            "Show Teammate Sprint indicators",
            false,
            new ConfigDescription(
                "Show indicators from teammates for sprint sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintIcon = config.Bind(
            ConfigSprinting,
            "Show Sprint Icon",
            true,
            new ConfigDescription(
                "Show the icon on sprint indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintRange = config.Bind(
            ConfigSprinting,
            "Max Sprint Distance",
            50f,
            new ConfigDescription(
                "Set the maximum distance in meters for sprint indicators.",
                new AcceptableValueRange<float>(1f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintDuration = config.Bind(
            ConfigSprinting,
            "Sprint Duration",
            0.7f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the last sound.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintFade = config.Bind(
            ConfigSprinting,
            "Sprint Fade Time",
            0.2f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintEnemyColour = config.Bind(
            ConfigSprinting,
            "Enemy Sprint Colour",
            new Color(0.26f, 0.55f, 1f),
            new ConfigDescription(
                "Set the colour of sprint indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sprintTeammateColour = config.Bind(
            ConfigSprinting,
            "Teammate Sprint Colour",
            new Color(0.41f, 0.71f, 1f),
            new ConfigDescription(
                "Set the colour of sprint indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        // Walk
        walkEnabled = config.Bind(
            ConfigWalking,
            "Enable Walking",
            true,
            new ConfigDescription(
                "Show indicators for walk sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        walkTeammates = config.Bind(
            ConfigWalking,
            "Show Teammate Walk indicators",
            false,
            new ConfigDescription(
                "Show indicators from teammates for walk sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        walkIcon = config.Bind(
            ConfigWalking,
            "Show Walk Icon",
            true,
            new ConfigDescription(
                "Show the icon on walk indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        walkRange = config.Bind(
            ConfigWalking,
            "Max Walk Distance",
            30f,
            new ConfigDescription(
                "Set the maximum distance in meters for walk indicators.",
                new AcceptableValueRange<float>(1f, 60f),
                new ConfigurationManagerAttributes { Order = order-- }));
        walkDuration = config.Bind(
            ConfigWalking,
            "Walk Duration",
            0.7f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the last sound.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        walkFade = config.Bind(
            ConfigWalking,
            "Walk Fade Time",
            0.2f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        walkEnemyColour = config.Bind(
            ConfigWalking,
            "Enemy Walk Colour",
            new Color(0.10f, 0.72f, 0.62f),
            new ConfigDescription(
                "Set the colour of walk indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        walkTeammateColour = config.Bind(
            ConfigWalking,
            "Teammate Walk Colour",
            new Color(0.40f, 0.99f, 0.64f),
            new ConfigDescription(
                "Set the colour of walk indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        // Sneak
        sneakEnabled = config.Bind(
            ConfigSneaking,
            "Enable Sneaking",
            true,
            new ConfigDescription(
                "Show indicators for sneak sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakTeammates = config.Bind(
            ConfigSneaking,
            "Show Teammate Sneak indicators",
            false,
            new ConfigDescription(
                "Show indicators from teammates for sneak sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakIcon = config.Bind(
            ConfigSneaking,
            "Show Sneak Icon",
            true,
            new ConfigDescription(
                "Show the icon on sneak indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakRange = config.Bind(
            ConfigSneaking,
            "Max Sneak Distance",
            20f,
            new ConfigDescription(
                "Set the maximum distance in meters for sneak indicators.",
                new AcceptableValueRange<float>(1f, 25f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakDuration = config.Bind(
            ConfigSneaking,
            "Sneak Duration",
            0.7f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the last sound.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakFade = config.Bind(
            ConfigSneaking,
            "Sneak Fade Time",
            0.2f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakEnemyColour = config.Bind(
            ConfigSneaking,
            "Enemy Sneak Colour",
            new Color(0.74f, 0.58f, 0.86f),
            new ConfigDescription(
                "Set the colour of sneak indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        sneakTeammateColour = config.Bind(
            ConfigSneaking,
            "Teammate Sneak Colour",
            new Color(0.65f, 0.58f, 0.90f),
            new ConfigDescription(
                "Set the colour of sneak indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        // Voice
        voiceEnabled = config.Bind(
            ConfigVoices,
            "Enable Voice Lines",
            false,
            new ConfigDescription(
                "Show indicators for voice line sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceTeammates = config.Bind(
            ConfigVoices,
            "Show Teammate Voice Lines",
            false,
            new ConfigDescription(
                "Show indicators from teammates for voice line sounds.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceIcon = config.Bind(
            ConfigVoices,
            "Show Voice Icon",
            true,
            new ConfigDescription(
                "Show the icon on voice line indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceRange = config.Bind(
            ConfigVoices,
            "Max Voice Distance",
            50f,
            new ConfigDescription(
                "Set the maximum distance in meters for voice line indicators.",
                new AcceptableValueRange<float>(1f, 75f),
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceDuration = config.Bind(
            ConfigVoices,
            "Voice Duration",
            0.7f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the last sound.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceFade = config.Bind(
            ConfigVoices,
            "Voice Fade Time",
            0.2f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceEnemyColour = config.Bind(
            ConfigVoices,
            "Enemy Voice Colour",
            new Color(0.69f, 0.69f, 0.69f),
            new ConfigDescription(
                "Set the colour of voice indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        voiceTeammateColour = config.Bind(
            ConfigVoices,
            "Teammate Voice Colour",
            new Color(0.69f, 0.69f, 0.69f),
            new ConfigDescription(
                "Set the colour of voice indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        // grenades
        var grenadeIcons = new AcceptableValueList<string>("Danger", "Explosive", "Smoke", "Flash", "Grenade");
        showExplosiveGrenades = config.Bind(
            ConfigGrenades,
            "Show Explosive Grenades",
            true,
            new ConfigDescription(
                "Show the pin-pull pulse, trail, and icon for explosive grenades.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        explosiveGrenadeIcon = config.Bind(
            ConfigGrenades,
            "Explosive Grenade Icon",
            "Explosive",
            new ConfigDescription(
                "Choose the icon for explosive grenades.",
                grenadeIcons,
                new ConfigurationManagerAttributes { Order = order-- }));
        showSmokeGrenades = config.Bind(
            ConfigGrenades,
            "Show Smoke Grenades",
            false,
            new ConfigDescription(
                "Show the pin-pull pulse, trail, and icon for smoke grenades.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        smokeGrenadeIcon = config.Bind(
            ConfigGrenades,
            "Smoke Grenade Icon",
            "Smoke",
            new ConfigDescription(
                "Choose the icon for smoke grenades.",
                grenadeIcons,
                new ConfigurationManagerAttributes { Order = order-- }));
        showFlashbangs = config.Bind(
            ConfigGrenades,
            "Show Flashbangs",
            false,
            new ConfigDescription(
                "Show the pin-pull pulse, trail, and icon for flashbangs.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        flashbangIcon = config.Bind(
            ConfigGrenades,
            "Flashbang Icon",
            "Flash",
            new ConfigDescription(
                "Choose the icon for flashbangs.",
                grenadeIcons,
                new ConfigurationManagerAttributes { Order = order-- }));
        grenadeIconFillOpacity = config.Bind(
            ConfigGrenades,
            "Grenade Icon Fill Opacity",
            50,
            new ConfigDescription(
                "Set the opacity of the icon fill in percent. The outline and symbol stay fully visible.",
                new AcceptableValueRange<int>(0, 100),
                new ConfigurationManagerAttributes { Order = order-- }));
        grenadeIconFillColour = config.Bind(
            ConfigGrenades,
            "Grenade Icon Fill Colour",
            new Color(0.9f, 0.9f, 0.9f),
            new ConfigDescription(
                "Set the icon fill colour for all grenade types.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        pinPullDistance = config.Bind(
            ConfigGrenades,
            "Pin Pull Distance",
            40f,
            new ConfigDescription(
                "Set the maximum distance in meters for grenade draw and pin-pull pulses. Use 0 to hide them.",
                new AcceptableValueRange<float>(0f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        showGrenadeTrail = config.Bind(
            ConfigGrenades,
            "Show Grenade Trail",
            true,
            new ConfigDescription(
                "Show the trail behind moving grenades.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        grenadeTrailDistance = config.Bind(
            ConfigGrenades,
            "Trail Distance",
            40f,
            new ConfigDescription(
                "Set the maximum distance in meters for the airborne grenade trail. Use 0 to hide it.",
                new AcceptableValueRange<float>(0f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        showGrenadeIcon = config.Bind(
            ConfigGrenades,
            "Show Grenade Icon",
            true,
            new ConfigDescription(
                "Show the icon on grenades inside the viewport.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        showOffScreenGrenadeIndicators = config.Bind(
            ConfigGrenades,
            "Show Off-Screen Grenade Indicators",
            true,
            new ConfigDescription(
                "Show the edge icon and arrow for grenades outside the viewport.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        grenadeIconDistance = config.Bind(
            ConfigGrenades,
            "Grenade Icon Distance",
            40f,
            new ConfigDescription(
                "Set the maximum distance in meters for the grenade icon. Use 0 to hide it.",
                new AcceptableValueRange<float>(0f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        grenadeOcclusion = config.Bind(
            ConfigGrenades,
            "Occlusion",
            true,
            new ConfigDescription(
                "Allow walls to hide the world-space grenade trail and icon. Pin pulls and off-screen edge markers remain visible.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        // Death
        deathEnabled = config.Bind(
            ConfigDeaths,
            "Enable Death Indicators",
            true,
            new ConfigDescription(
                "Show death indicators for deaths.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        deathTeammates = config.Bind(
            ConfigDeaths,
            "Show Teammate Death Indicators",
            false,
            new ConfigDescription(
                "Show death indicators for teammate deaths.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        deathIcon = config.Bind(
            ConfigDeaths,
            "Show Death Icon",
            true,
            new ConfigDescription(
                "Show the skull icon on death indicators.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        deathRange = config.Bind(
            ConfigDeaths,
            "Max Death Distance",
            50f,
            new ConfigDescription(
                "Set the maximum distance in meters for death indicators.",
                new AcceptableValueRange<float>(1f, 100f),
                new ConfigurationManagerAttributes { Order = order-- }));
        deathDuration = config.Bind(
            ConfigDeaths,
            "Death Duration",
            1.25f,
            new ConfigDescription(
                "Set how many seconds the indicator holds at full opacity after the death.",
                new AcceptableValueRange<float>(0.25f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        deathFade = config.Bind(
            ConfigDeaths,
            "Death Fade Time",
            0.25f,
            new ConfigDescription(
                "Set how many seconds the indicator takes to fade out after the hold. Use 0 for an instant cutoff.",
                new AcceptableValueRange<float>(0f, 2f),
                new ConfigurationManagerAttributes { Order = order-- }));
        deathEnemyColour = config.Bind(
            ConfigDeaths,
            "Enemy Death Colour",
            new Color(0.9f, 0.9f, 0.9f),
            new ConfigDescription(
                "Set the colour of death indicators from enemies.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));
        deathTeammateColour = config.Bind(
            ConfigDeaths,
            "Teammate Death Colour",
            new Color(0.9f, 0.9f, 0.9f),
            new ConfigDescription(
                "Set the colour of death indicators from teammates.",
                null,
                new ConfigurationManagerAttributes { Order = order-- }));

        ApplySettings();
        config.SettingChanged += (_, _) => ApplySettings();
    }

    private static void ApplySettings()
    {
        Indicators.Enable = enable.Value;
        
        Indicators.Grenades = new GrenadeDisplaySettings
        {
            PinPullDistance = pinPullDistance.Value,
            TrailDistance = grenadeTrailDistance.Value,
            IconDistance = grenadeIconDistance.Value,
            ShowIcon = showGrenadeIcon.Value,
            ShowTrail = showGrenadeTrail.Value,
            ShowOffScreenIndicators = showOffScreenGrenadeIndicators.Value,
            Occlusion = grenadeOcclusion.Value,
            ShowExplosive = showExplosiveGrenades.Value,
            ShowSmoke = showSmokeGrenades.Value,
            ShowFlashbang = showFlashbangs.Value,
            ExplosiveIcon = explosiveGrenadeIcon.Value,
            SmokeIcon = smokeGrenadeIcon.Value,
            FlashbangIcon = flashbangIcon.Value,
            IconFillOpacity = grenadeIconFillOpacity.Value * 0.01f,
            IconFillColour = grenadeIconFillColour.Value
        };
        
        Indicators.IndicatorOffset = indicatorOffset.Value;
        
        Indicators.Display = new IndicatorDisplaySettings
        {
            MaxVisibleIndicators = maxVisibleIndicators.Value,
            IndicatorOpacity = indicatorOpacity.Value * 0.01f,
            IconScale = iconScale.Value * 0.01f,
            ShowMeters = showMeters.Value,
            ShowGrenadeMeters = showGrenadeMeters.Value,
            MaxMeterDistance = maxMeterDistance.Value,
            LabelScale = labelScale.Value * 0.01f,
            ShowElevation = showElevation.Value,
            SingleChevronHeight = singleChevronHeight.Value,
            DoubleChevronHeight = Mathf.Max(singleChevronHeight.Value, doubleChevronHeight.Value),
            TripleChevronHeight = Mathf.Max(Mathf.Max(singleChevronHeight.Value, doubleChevronHeight.Value), tripleChevronHeight.Value),
            DisableAnimation = disableAnimation.Value,
            WaveIntensity = waveIntensity.Value * (0.35f / 100f),
            PulseIntensity = pulseIntensity.Value * 0.01f,
            ShowShotIcon = gunshotIcon.Value,
            ShowSprintIcon = sprintIcon.Value,
            ShowStepIcon = walkIcon.Value,
            ShowSneakIcon = sneakIcon.Value,
            ShowVoiceIcon = voiceIcon.Value,
            ShowDeathIcon = deathIcon.Value
        };

        Indicators.Gunshots = new IndicatorSoundSettings(gunshotEnabled.Value, gunshotTeammates.Value, gunshotRange.Value, gunshotDuration.Value, gunshotFade.Value, gunshotEnemyColour.Value, gunshotTeammateColour.Value);
        Indicators.Sprinting = new IndicatorSoundSettings(sprintEnabled.Value, sprintTeammates.Value, sprintRange.Value, sprintDuration.Value, sprintFade.Value, sprintEnemyColour.Value, sprintTeammateColour.Value);
        Indicators.Walking = new IndicatorSoundSettings(walkEnabled.Value, walkTeammates.Value, walkRange.Value, walkDuration.Value, walkFade.Value, walkEnemyColour.Value, walkTeammateColour.Value);
        Indicators.Sneaking = new IndicatorSoundSettings(sneakEnabled.Value, sneakTeammates.Value, sneakRange.Value, sneakDuration.Value, sneakFade.Value, sneakEnemyColour.Value, sneakTeammateColour.Value);
        Indicators.Voices = new IndicatorSoundSettings(voiceEnabled.Value, voiceTeammates.Value, voiceRange.Value, voiceDuration.Value, voiceFade.Value, voiceEnemyColour.Value, voiceTeammateColour.Value);
        Indicators.Deaths = new IndicatorSoundSettings(deathEnabled.Value, deathTeammates.Value, deathRange.Value, deathDuration.Value, deathFade.Value, deathEnemyColour.Value, deathTeammateColour.Value);
    }
}
