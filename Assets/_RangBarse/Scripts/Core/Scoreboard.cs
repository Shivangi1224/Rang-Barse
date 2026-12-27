using System;
using System.Collections.Generic;

namespace RangBarse.Core
{
    /// <summary>
    /// Holds per-character <see cref="CharacterScore"/> buckets and the shared <see cref="JoyMeter"/>,
    /// fed by <see cref="HitEvent"/> values evaluated through <see cref="ScoreRules"/>.
    /// </summary>
    public sealed class Scoreboard
    {
        private readonly ScoreRules rules = new ScoreRules();
        private readonly JoyMeter joyMeter = new JoyMeter();
        private readonly Dictionary<string, CharacterScore> scores = new Dictionary<string, CharacterScore>();
        private readonly List<ScoreAward> scratchAwards = new List<ScoreAward>(4);

        /// <summary>Raised after an event updates one or more character scores.</summary>
        public event Action<Scoreboard> OnScoreChanged;

        public JoyMeter JoyMeter => joyMeter;
        public IReadOnlyDictionary<string, CharacterScore> Scores => scores;

        /// <summary>
        /// Returns the score bucket for <paramref name="characterId"/>, creating one if absent.
        /// </summary>
        public CharacterScore GetOrCreate(string characterId)
        {
            if (!scores.TryGetValue(characterId, out CharacterScore bucket))
            {
                bucket = new CharacterScore();
                scores[characterId] = bucket;
            }

            return bucket;
        }

        /// <summary>
        /// Evaluates <paramref name="evt"/> with <see cref="ScoreRules"/>, updates character totals,
        /// advances the shared <see cref="JoyMeter"/> by half of every Joy award, and notifies listeners.
        /// </summary>
        public void RecordEvent(HitEvent evt)
        {
            rules.Evaluate(evt, scratchAwards);
            if (scratchAwards.Count == 0)
            {
                return;
            }

            for (int i = 0; i < scratchAwards.Count; i++)
            {
                ScoreAward award = scratchAwards[i];
                if (string.IsNullOrEmpty(award.CharacterId) || !award.HasAny)
                {
                    continue;
                }

                GetOrCreate(award.CharacterId).Add(award);
                if (award.Joy > 0)
                {
                    joyMeter.AddPersonalJoy(award.Joy);
                }
            }

            OnScoreChanged?.Invoke(this);
        }

        /// <summary>Clears all scores, rule cooldowns, and the shared Joy meter.</summary>
        public void Reset()
        {
            rules.Reset();
            joyMeter.Reset();
            foreach (CharacterScore bucket in scores.Values)
            {
                bucket.Reset();
            }
            OnScoreChanged?.Invoke(this);
        }
    }
}
