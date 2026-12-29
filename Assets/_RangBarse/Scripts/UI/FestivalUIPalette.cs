using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Colour and typography tokens for the redesigned Rang Barse festival-tactical interface.
    /// Palette: Deep Indigo, Marigold Yellow, Festival Pink, Warm Cream, Vibrant Cyan, Rich Violet.
    /// </summary>
    public static class FestivalUIPalette
    {
        public static readonly UnityEngine.Color DeepIndigo = Hex(0x161436, 1.00f);
        public static readonly UnityEngine.Color DeepIndigoPanel = Hex(0x1D1A45, 0.92f);
        public static readonly UnityEngine.Color DeepIndigoCard = Hex(0x262258, 0.95f);
        public static readonly UnityEngine.Color DeepIndigoScrim = Hex(0x0D0B24, 0.72f);

        public static readonly UnityEngine.Color Marigold = Hex(0xF5A623, 1.00f);
        public static readonly UnityEngine.Color MarigoldBright = Hex(0xFFBE45, 1.00f);
        public static readonly UnityEngine.Color FestivalPink = Hex(0xEC408F, 1.00f);
        public static readonly UnityEngine.Color WarmCream = Hex(0xFDF5E6, 1.00f);
        public static readonly UnityEngine.Color WarmCreamMuted = Hex(0xD8CEE4, 0.90f);
        public static readonly UnityEngine.Color VibrantCyan = Hex(0x26D0E8, 1.00f);
        public static readonly UnityEngine.Color RichViolet = Hex(0x7C3AED, 1.00f);
        public static readonly UnityEngine.Color RichVioletSoft = Hex(0x5B21B6, 0.90f);
        public static readonly UnityEngine.Color EmeraldStatus = Hex(0x28C77F, 1.00f);
        public static readonly UnityEngine.Color SoftBorder = Hex(0xFDF5E6, 0.18f);
        public static readonly UnityEngine.Color DarkInk = Hex(0x18132B, 1.00f);

        public const float ReferenceWidth = 1920f;
        public const float ReferenceHeight = 1080f;

        /// <summary>Converts a 24-bit RGB hex value into a Unity Color with explicit alpha.</summary>
        public static UnityEngine.Color Hex(int rgb, float alpha = 1f)
        {
            float r = ((rgb >> 16) & 0xFF) / 255f;
            float g = ((rgb >> 8) & 0xFF) / 255f;
            float b = (rgb & 0xFF) / 255f;
            return new UnityEngine.Color(r, g, b, alpha);
        }

        /// <summary>Returns a slightly brightened version of the supplied colour for hover states.</summary>
        public static UnityEngine.Color Brighten(UnityEngine.Color color, float amount = 0.12f)
        {
            return new UnityEngine.Color(
                Mathf.Clamp01(color.r + amount),
                Mathf.Clamp01(color.g + amount),
                Mathf.Clamp01(color.b + amount),
                color.a);
        }

        /// <summary>Returns a slightly darkened version of the supplied colour for pressed states.</summary>
        public static UnityEngine.Color Darken(UnityEngine.Color color, float amount = 0.14f)
        {
            return new UnityEngine.Color(
                Mathf.Clamp01(color.r - amount),
                Mathf.Clamp01(color.g - amount),
                Mathf.Clamp01(color.b - amount),
                color.a);
        }

        /// <summary>Returns the same RGB colour with a new alpha channel.</summary>
        public static UnityEngine.Color WithAlpha(UnityEngine.Color color, float alpha)
        {
            return new UnityEngine.Color(color.r, color.g, color.b, Mathf.Clamp01(alpha));
        }
    }
}
