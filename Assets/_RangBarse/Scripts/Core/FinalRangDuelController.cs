using System;
using System.Collections.Generic;
using RangBarse.AI;
using RangBarse.Audio;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Orchestrates the dramatic FINAL RANG DUEL when exactly 2 active competitors remain:
    /// escalates music intensity, notifies the HUD, raises AI aggression (without granting
    /// extra saturation resistance), and ends when one competitor is eliminated or time expires.
    /// </summary>
    public class FinalRangDuelController : MonoBehaviour
    {
        [SerializeField] private float duelDurationSeconds = 90f;

        private readonly List<ColorSaturationController> trackedCompetitors = new List<ColorSaturationController>(12);
        private AudioManager audioManager;
        private bool duelActive;
        private bool duelCompleted;
        private float remainingSeconds;
        private ColorSaturationController fighterA;
        private ColorSaturationController fighterB;

        /// <summary>Raised when Final Rang Duel begins (fighterAId, fighterBId, durationSeconds).</summary>
        public event Action<string, string, float> OnFinalDuelStarted;

        /// <summary>Raised when Final Rang Duel concludes (winnerId, endedByTimeout).</summary>
        public event Action<string, bool> OnFinalDuelEnded;

        public bool IsDuelActive => duelActive;
        public bool IsDuelCompleted => duelCompleted;
        public float RemainingSeconds => remainingSeconds;
        public string FighterAId => fighterA != null ? fighterA.CompetitorId : string.Empty;
        public string FighterBId => fighterB != null ? fighterB.CompetitorId : string.Empty;

        /// <summary>Configures competitors and optional audio manager reference.</summary>
        public void Configure(IReadOnlyList<ColorSaturationController> competitors, AudioManager audio = null, float duration = 90f)
        {
            duelDurationSeconds = Mathf.Max(10f, duration);
            audioManager = audio;
            trackedCompetitors.Clear();
            if (competitors != null)
            {
                for (int i = 0; i < competitors.Count; i++)
                {
                    if (competitors[i] != null) trackedCompetitors.Add(competitors[i]);
                }
            }
            ResetDuel();
        }

        /// <summary>Resets duel state for a fresh match.</summary>
        public void ResetDuel()
        {
            duelActive = false;
            duelCompleted = false;
            remainingSeconds = 0f;
            fighterA = null;
            fighterB = null;
            SetCompetitorAggression(false);
        }

        /// <summary>Checks active competitor count and starts the duel once exactly 2 remain.</summary>
        public bool EvaluateDuelTrigger()
        {
            if (duelActive || duelCompleted)
            {
                return false;
            }

            ColorSaturationController first = null;
            ColorSaturationController second = null;
            int activeCount = 0;

            for (int i = 0; i < trackedCompetitors.Count; i++)
            {
                ColorSaturationController sat = trackedCompetitors[i];
                if (sat == null || sat.IsEliminated) continue;
                activeCount++;
                if (first == null) first = sat;
                else if (second == null) second = sat;
            }

            if (activeCount != 2 || first == null || second == null)
            {
                return false;
            }

            fighterA = first;
            fighterB = second;
            duelActive = true;
            remainingSeconds = duelDurationSeconds;

            // Escalate music & AI aggression ONLY — zero extra saturation resistance!
            if (audioManager != null)
            {
                audioManager.SetIntensityState(MusicIntensityState.FinalDuel);
                audioManager.PlayPurgeStart();
            }

            SetCompetitorAggression(true);
            OnFinalDuelStarted?.Invoke(fighterA.CompetitorId, fighterB.CompetitorId, remainingSeconds);
            return true;
        }

        /// <summary>Advances the duel countdown and checks elimination or timeout victory.</summary>
        public void Tick(float dt)
        {
            if (!duelActive || duelCompleted || dt <= 0f)
            {
                return;
            }

            bool aElim = fighterA == null || fighterA.IsEliminated;
            bool bElim = fighterB == null || fighterB.IsEliminated;
            if (aElim || bElim)
            {
                string winner = aElim && !bElim ? fighterB.CompetitorId : (!aElim && bElim ? fighterA.CompetitorId : string.Empty);
                CompleteDuel(winner, false);
                return;
            }

            remainingSeconds = Mathf.Max(0f, remainingSeconds - dt);
            if (remainingSeconds <= 0f)
            {
                // On timeout, the cleaner competitor (lower saturation) wins.
                string winner = fighterA.CurrentSaturation <= fighterB.CurrentSaturation
                    ? fighterA.CompetitorId
                    : fighterB.CompetitorId;
                CompleteDuel(winner, true);
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            if (!duelActive)
            {
                EvaluateDuelTrigger();
            }
            else
            {
                Tick(Time.deltaTime);
            }
        }

        private void CompleteDuel(string winnerId, bool timedOut)
        {
            duelActive = false;
            duelCompleted = true;
            SetCompetitorAggression(false);
            OnFinalDuelEnded?.Invoke(winnerId, timedOut);
        }

        private void SetCompetitorAggression(bool boost)
        {
            for (int i = 0; i < trackedCompetitors.Count; i++)
            {
                ColorSaturationController sat = trackedCompetitors[i];
                if (sat == null) continue;
                HoliBattleAI ai = sat.GetComponent<HoliBattleAI>();
                if (ai != null)
                {
                    ai.SetFinalDuelAggression(boost);
                }
            }
        }
    }
}
