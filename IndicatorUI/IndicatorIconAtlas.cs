using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal static class IndicatorIconAtlas
{
    public static Texture2D Texture { get; private set; }

    public static void Load(string pluginPath)
    {
        var directory = Path.GetDirectoryName(pluginPath);
        var path = Path.Combine(directory, "Resources", "Icons", "icon-atlas.png");
        byte[] png;
        try
        {
            png = File.ReadAllBytes(path);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Plugin.LogSource.LogWarning($"Could not read the indicator icon atlas. {error.Message}");
            return;
        }

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        if (!texture.LoadImage(png, true) || texture.width != 320 || texture.height != 240)
        {
            UnityEngine.Object.Destroy(texture);
            Plugin.LogSource.LogWarning("Could not load the indicator icon atlas.");
            return;
        }

        Texture = texture;
    }

    public static void Draw(VertexHelper mesh, int tile, Vector2 center, Vector2 right, Vector2 up, Color32 colour)
    {
        var x = tile % 4 * 80 + 8;
        var y = tile / 4 * 80 + 8;
        var left = x / 320f;
        var bottom = 1f - (y + 64) / 240f;
        var top = 1f - y / 240f;
        var end = (x + 64) / 320f;
        var start = mesh.currentVertCount;
        mesh.AddVert(center - right - up, colour, new Vector2(left, bottom));
        mesh.AddVert(center - right + up, colour, new Vector2(left, top));
        mesh.AddVert(center + right + up, colour, new Vector2(end, top));
        mesh.AddVert(center + right - up, colour, new Vector2(end, bottom));
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
