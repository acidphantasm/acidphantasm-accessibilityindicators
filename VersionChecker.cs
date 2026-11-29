using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace AccessibilityIndicators;

internal class VersionChecker
{
    private readonly int _version;
    public VersionChecker() : this(0) { }
    private VersionChecker(int version)
    {
        this._version = version;
    }

    private static int BuildVersion
    {
        get => Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(VersionChecker), false).Cast<VersionChecker>().FirstOrDefault()?._version ?? 40743;
    }
    
    public static bool CheckEftVersion(ManualLogSource logger, PluginInfo info, ConfigFile config = null)
    {
        var currentVersion = FileVersionInfo.GetVersionInfo(BepInEx.Paths.ExecutablePath).FilePrivatePart;
        var buildVersion = BuildVersion;
        
        if (currentVersion == buildVersion)
        {
            return true;
        }
        
        var errorMessage = $"ERROR: This version of {info.Metadata.Name} v{info.Metadata.Version} was built for Tarkov {buildVersion}, but you are running {currentVersion}. Please download the correct plugin version.";
        logger.LogError(errorMessage);
        Chainloader.DependencyErrors.Add(errorMessage);

        config?.Bind("", "TarkovVersion", "", new ConfigDescription(
            errorMessage, null, new ConfigurationManagerAttributes
            {
                CustomDrawer = ErrorLabelDrawer,
                ReadOnly = true,
                HideDefaultButton = true,
                HideSettingName = true,
                Category = null
            }
        ));

        return false;

    }

    static void ErrorLabelDrawer(ConfigEntryBase entry)
    {
        var styleNormal = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            stretchWidth = true
        };

        var styleError = new GUIStyle(GUI.skin.label)
        {
            stretchWidth = true,
            alignment = TextAnchor.MiddleCenter,
            normal =
            {
                textColor = Color.red
            },
            fontStyle = FontStyle.Bold
        };

        GUILayout.BeginVertical();
        GUILayout.Label(entry.Description.Description, styleNormal, GUILayout.ExpandWidth(true));

        GUILayout.Label("Plugin has been disabled!", styleError, GUILayout.ExpandWidth(true));
        GUILayout.EndVertical();
    }

}
