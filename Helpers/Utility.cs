using EFT;
using Comfort.Common;
using UnityEngine;
using AccessibilityIndicators.Models.Indicators;
using AccessibilityIndicators.IndicatorUI;

namespace AccessibilityIndicators.Helpers;

public static class Utility
{
    public static Player GetMainPlayer()
    {
        var gameWorld = Singleton<GameWorld>.Instance;
        return gameWorld?.MainPlayer;
    }

    public static Player GetProfileByID(int id)
    {
        var gameWorld = Singleton<GameWorld>.Instance;

        if (gameWorld == null)
        {
            return null;
        }

        foreach (var player in gameWorld.allAlivePlayersByID.Values)
        {
            if (player != null && player.Id == id)
            {
                return player;
            }
        }
        
        return null;
    }
    public static bool IsGroupedWithMainPlayer(this Player player)
    {
        var mainPlayerGroupId = GetMainPlayer()?.GroupId;
        
        return !string.IsNullOrEmpty(mainPlayerGroupId) && player.GroupId == mainPlayerGroupId;
    }

    public static bool TryGetSourcePosition(Player source, out Vector3 position)
    {
        position = default;
        if (source == null || !source.isActiveAndEnabled || source.HealthController?.IsAlive != true)
        {
            return false;
        }

        return TryGetBodyPosition(source, out position);
    }

    public static bool TryGetBodyPosition(Player source, out Vector3 position)
    {
        position = default;
        var bones = source != null ? source.PlayerBones : null;
        var body = bones != null ? bones.BodyTransform?.Original : null;
        if (body == null)
        {
            return false;
        }

        position = body.position;
        return true;
    }

    public static VerticalityValues AboveOrBelowCheck(float playerPosition, float soundPosition)
    {
        var height = soundPosition - playerPosition;
        var display = Indicators.Display;
        if (height > display.TripleChevronHeight)
        {
            return VerticalityValues.VeryFarAbove;
        }

        if (height < -display.TripleChevronHeight)
        {
            return VerticalityValues.VeryFarBelow;
        }

        if (height > display.DoubleChevronHeight)
        {
            return VerticalityValues.FarAbove;
        }

        if (height < -display.DoubleChevronHeight)
        {
            return VerticalityValues.FarBelow;
        }

        if (height > display.SingleChevronHeight)
        {
            return VerticalityValues.Above;
        }

        return height < -display.SingleChevronHeight ? VerticalityValues.Below : VerticalityValues.Neither;
    }
}
