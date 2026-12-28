using System;
using System.Collections.Generic;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Facade unifying the existing Classic <see cref="Scoreboard"/> with Secret Colour War
    /// confirmed tag tallies, bounty claims, and self-defense freeze awards.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        [SerializeField] private ScoreDebugHud scoreHud;

        private readonly Dictionary<string, int> confirmedTags = new Dictionary<string, int>();
        private readonly Dictionary<string, int> bountyClaims = new Dictionary<string, int>();
        private readonly Dictionary<string, int> selfDefenseFreezes = new Dictionary<string, int>();
        private Scoreboard fallbackScoreboard;

        /// <summary>Raised whenever confirmed tags or Secret Colour War stats update.</summary>
        public event Action<string, int> OnConfirmedTagChanged;

        /// <summary>Provides access to the active <see cref="Scoreboard"/> (reusing the HUD's instance when wired).</summary>
        public Scoreboard Scoreboard
        {
            get
            {
                if (scoreHud != null && scoreHud.Scoreboard != null)
                {
                    return scoreHud.Scoreboard;
                }

                if (fallbackScoreboard == null)
                {
                    fallbackScoreboard = new Scoreboard();
                }

                return fallbackScoreboard;
            }
        }

        /// <summary>Records a standard Rang Barse <see cref="HitEvent"/> into the shared scoreboard.</summary>
        public void RecordHitEvent(HitEvent evt)
        {
            Scoreboard.RecordEvent(evt);
        }

        /// <summary>Records a confirmed Secret Colour War tag for <paramref name="hunterId"/>.</summary>
        public void RecordConfirmedTag(string hunterId, bool wasBountyClaim = false)
        {
            if (string.IsNullOrEmpty(hunterId))
            {
                return;
            }

            confirmedTags.TryGetValue(hunterId, out int count);
            count++;
            confirmedTags[hunterId] = count;

            if (wasBountyClaim)
            {
                bountyClaims.TryGetValue(hunterId, out int claims);
                bountyClaims[hunterId] = claims + 1;
            }

            OnConfirmedTagChanged?.Invoke(hunterId, count);
        }

        /// <summary>Records a successful self-defense freeze splash.</summary>
        public void RecordSelfDefenseFreeze(string defenderId)
        {
            if (string.IsNullOrEmpty(defenderId))
            {
                return;
            }

            selfDefenseFreezes.TryGetValue(defenderId, out int count);
            selfDefenseFreezes[defenderId] = count + 1;
        }

        /// <summary>Returns the confirmed tag count for the specified participant.</summary>
        public int GetConfirmedTags(string participantId)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                return 0;
            }

            return confirmedTags.TryGetValue(participantId, out int count) ? count : 0;
        }

        /// <summary>Returns the bounty claim count for the specified participant.</summary>
        public int GetBountyClaims(string participantId)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                return 0;
            }

            return bountyClaims.TryGetValue(participantId, out int count) ? count : 0;
        }

        /// <summary>Returns the self-defense freeze count for the specified participant.</summary>
        public int GetSelfDefenseFreezes(string participantId)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                return 0;
            }

            return selfDefenseFreezes.TryGetValue(participantId, out int count) ? count : 0;
        }

        /// <summary>Returns the participant id with the highest confirmed tags (empty if none).</summary>
        public string GetTagLeaderId()
        {
            string leader = string.Empty;
            int best = -1;

            foreach (KeyValuePair<string, int> entry in confirmedTags)
            {
                if (entry.Value > best)
                {
                    best = entry.Value;
                    leader = entry.Key;
                }
            }

            return leader;
        }

        /// <summary>Resets Secret Colour War counters and the underlying Classic scoreboard.</summary>
        public void ResetAll()
        {
            confirmedTags.Clear();
            bountyClaims.Clear();
            selfDefenseFreezes.Clear();
            Scoreboard.Reset();
        }
    }
}
