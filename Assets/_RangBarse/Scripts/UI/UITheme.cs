using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Colour tokens from <c>Documentation/UIDesign.md §3.1</c>.
    /// Paper and wood chrome keep the pigments loud. Never use pure black bars or red danger UI.
    /// </summary>
    [CreateAssetMenu(fileName = "UITheme", menuName = "Rang Barse/UI Theme")]
    public class UITheme : ScriptableObject
    {
        [Header("Paper & Ink")]
        [SerializeField] private UnityEngine.Color cloth = new UnityEngine.Color(0.969f, 0.945f, 0.902f, 1f);        // #F7F1E6
        [SerializeField] private UnityEngine.Color paper = new UnityEngine.Color(1.000f, 0.973f, 0.933f, 1f);        // #FFF8EE
        [SerializeField] private UnityEngine.Color ink = new UnityEngine.Color(0.165f, 0.094f, 0.071f, 1f);          // #2A1812
        [SerializeField] private UnityEngine.Color inkSoft = new UnityEngine.Color(0.361f, 0.275f, 0.235f, 1f);      // #5C463C
        [SerializeField] private UnityEngine.Color wood = new UnityEngine.Color(0.420f, 0.176f, 0.235f, 1f);         // #6B2D3C

        [Header("Pigments & Accents")]
        [SerializeField] private UnityEngine.Color marigold = new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f);     // #F2A007
        [SerializeField] private UnityEngine.Color gulalRed = new UnityEngine.Color(0.886f, 0.231f, 0.231f, 1f);     // #E23B3B
        [SerializeField] private UnityEngine.Color festivalPink = new UnityEngine.Color(0.910f, 0.275f, 0.541f, 1f); // #E8468A
        [SerializeField] private UnityEngine.Color indigo = new UnityEngine.Color(0.180f, 0.298f, 0.604f, 1f);       // #2E4C9A
        [SerializeField] private UnityEngine.Color leaf = new UnityEngine.Color(0.122f, 0.541f, 0.298f, 1f);         // #1F8A4C
        [SerializeField] private UnityEngine.Color goldLine = new UnityEngine.Color(0.906f, 0.761f, 0.478f, 1f);     // #E7C27A
        [SerializeField] private UnityEngine.Color dust = new UnityEngine.Color(0.788f, 0.722f, 0.651f, 1f);         // #C9B8A6
        [SerializeField] private UnityEngine.Color wet = new UnityEngine.Color(0.494f, 0.784f, 0.890f, 1f);          // #7EC8E3

        public UnityEngine.Color Cloth => cloth;
        public UnityEngine.Color Paper => paper;
        public UnityEngine.Color Ink => ink;
        public UnityEngine.Color InkSoft => inkSoft;
        public UnityEngine.Color Wood => wood;
        public UnityEngine.Color Marigold => marigold;
        public UnityEngine.Color GulalRed => gulalRed;
        public UnityEngine.Color FestivalPink => festivalPink;
        public UnityEngine.Color Indigo => indigo;
        public UnityEngine.Color Leaf => leaf;
        public UnityEngine.Color GoldLine => goldLine;
        public UnityEngine.Color Dust => dust;
        public UnityEngine.Color Wet => wet;

        /// <summary>Returns Cloth at the specified opacity (e.g. 0.88 for HUD plates).</summary>
        public UnityEngine.Color ClothAlpha(float alpha) => new UnityEngine.Color(cloth.r, cloth.g, cloth.b, alpha);

        /// <summary>Returns GoldLine at the specified opacity (0.55 for standard hairlines).</summary>
        public UnityEngine.Color GoldHairline(float alpha = 0.55f) => new UnityEngine.Color(goldLine.r, goldLine.g, goldLine.b, alpha);
    }
}
