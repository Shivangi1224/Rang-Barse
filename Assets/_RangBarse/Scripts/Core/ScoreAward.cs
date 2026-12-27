namespace RangBarse.Core
{
    /// <summary>
    /// Points awarded to a single character from one evaluated <see cref="HitEvent"/>.
    /// </summary>
    public readonly struct ScoreAward
    {
        public readonly string CharacterId;
        public readonly int Rang;
        public readonly int Splash;
        public readonly int Joy;
        public readonly int Style;

        public bool HasAny => Rang != 0 || Splash != 0 || Joy != 0 || Style != 0;

        public ScoreAward(string characterId, int rang, int splash, int joy, int style)
        {
            CharacterId = characterId ?? string.Empty;
            Rang = rang;
            Splash = splash;
            Joy = joy;
            Style = style;
        }
    }
}
