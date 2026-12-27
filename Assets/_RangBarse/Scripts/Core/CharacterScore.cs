namespace RangBarse.Core
{
    /// <summary>
    /// Mutable per-character score bucket holding Rang, Splash, Joy, and Style totals.
    /// </summary>
    public sealed class CharacterScore
    {
        public int Rang { get; set; }
        public int Splash { get; set; }
        public int Joy { get; set; }
        public int Style { get; set; }
        public int Total => Rang + Splash + Joy + Style;

        public void Add(ScoreAward award)
        {
            Rang += award.Rang;
            Splash += award.Splash;
            Joy += award.Joy;
            Style += award.Style;
        }

        public void Reset()
        {
            Rang = 0;
            Splash = 0;
            Joy = 0;
            Style = 0;
        }
    }
}
