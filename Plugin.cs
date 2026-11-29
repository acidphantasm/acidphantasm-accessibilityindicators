using BepInEx.Logging;
using BepInEx;
using System;
using AccessibilityIndicators.Patches;

namespace AccessibilityIndicators;

[BepInPlugin("com.acidphantasm.accessibilityindicators", "acidphantasm-AccessibilityIndicators", "2.2.0")]
public class Plugin : BaseUnityPlugin
{
    public static ManualLogSource LogSource;
    public static Plugin Instance;

    internal void Awake()
    {
        LogSource = Logger;
        if (!VersionChecker.CheckEftVersion(Logger, Info, Config))
        {
            throw new Exception($"Invalid EFT Version");
        }

        Instance = this;
        DontDestroyOnLoad(this);

        AccessibilityIndicatorsConfig.InitAAConfig(Config);
        IndicatorUI.IndicatorIconAtlas.Load(Info.Location);

        new GameWorldOnGameStartedPatch().Enable();
        new GameWorldUnregisterPlayerPatch().Enable();
        new FirearmControllerPatch().Enable();
        new PhraseSpeakerClassPatch().Enable();
        new PlayerDeathPatch().Enable();
        new DefaultPlayPatch().Enable();
        new PlayStepSoundPatch().Enable();
        new PlayGearSoundPatch().Enable();
        new GrenadePinPatch().Enable();
        new GrenadeDrawPatch().Enable();
    }
}
