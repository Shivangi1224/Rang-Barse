using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Logical colour identifiers for players, bots, and painted body zones.
    /// Colour carries no stat effects.
    /// </summary>
    public enum RangColor
    {
        None = 0,
        Magenta = 1,
        Yellow = 2,
        Blue = 3,
        Green = 4
    }

    /// <summary>
    /// Maps <see cref="RangColor"/> values to display RGB colours.
    /// </summary>
    public static class RangColorPalette
    {
        private static readonly UnityEngine.Color WhiteCloth = new UnityEngine.Color(0.95f, 0.94f, 0.91f, 1f);
        private static readonly UnityEngine.Color Magenta = new UnityEngine.Color(0.90f, 0.16f, 0.56f, 1f);
        private static readonly UnityEngine.Color Yellow = new UnityEngine.Color(0.97f, 0.80f, 0.14f, 1f);
        private static readonly UnityEngine.Color Blue = new UnityEngine.Color(0.18f, 0.56f, 0.95f, 1f);
        private static readonly UnityEngine.Color Green = new UnityEngine.Color(0.20f, 0.78f, 0.36f, 1f);

        public static UnityEngine.Color ToUnityColor(RangColor rangColor)
        {
            switch (rangColor)
            {
                case RangColor.Magenta: return Magenta;
                case RangColor.Yellow: return Yellow;
                case RangColor.Blue: return Blue;
                case RangColor.Green: return Green;
                default: return WhiteCloth;
            }
        }
    }
}
