using UnityEngine;

namespace JoksterCube.AllyGroups.Domain;

internal static class ColorCodec
{
    internal static int ToRGBA32(this Color color)
    {
        int r = Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255);
        int g = Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255);
        int b = Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255);
        int a = Mathf.Clamp(Mathf.RoundToInt(color.a * 255f), 0, 255);
        return (a << 24) | (r << 16) | (g << 8) | b;
    }

    internal static Color FromRGBA32(this int value)
    {
        float r = ((value >> 16) & 0xFF) / 255f;
        float g = ((value >> 8) & 0xFF) / 255f;
        float b = (value & 0xFF) / 255f;
        float a = ((value >> 24) & 0xFF) / 255f;
        return new Color(r, g, b, a);
    }
}
