using System;
using System.Collections.Generic;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Tracks a competitor's Holi colour saturation (<c>0..100</c>), incoming hit cooldowns,
    /// friendly/self-hit filtering, and elimination state for Holi Battlegrounds.
    /// </summary>
    public class ColorSaturationController : MonoBehaviour
    {
        public const float DefaultMaxSaturation = 100f;

        [SerializeField] private string competitorId = "Competitor";
        [SerializeField] private RangColor competitorColor = RangColor.Magenta;
        [SerializeField] private int teamId = -1;
        [SerializeField] private float maxSaturation = DefaultMaxSaturation;
        [SerializeField] private bool allowSelfHits;
        [SerializeField] private bool allowFriendlyHits;

        private readonly Dictionary<string, float> lastHitTimeByKey = new Dictionary<string, float>(16);

        private float currentSaturation;
        private bool isEliminated;
        private string lastAttackerId = string.Empty;
        private string eliminatedById = string.Empty;
        private int incomingHitCount;

        /// <summary>Raised whenever saturation changes (controller, current, max).</summary>
        public event Action<ColorSaturationController, float, float> OnSaturationChanged;

        /// <summary>Raised once when saturation reaches maximum (controller, attackerId).</summary>
        public event Action<ColorSaturationController, string> OnEliminated;

        public string CompetitorId => competitorId;
        public RangColor CompetitorColor => competitorColor;
        public int TeamId => teamId;
        public float CurrentSaturation => currentSaturation;
        public float MaxSaturation => maxSaturation;
        public float NormalizedSaturation => maxSaturation > 0.001f ? Mathf.Clamp01(currentSaturation / maxSaturation) : 0f;
        public bool IsEliminated => isEliminated;
        public string LastAttackerId => lastAttackerId;
        public string EliminatedById => eliminatedById;
        public int IncomingHitCount => incomingHitCount;

        /// <summary>Configures competitor identity and team settings in code.</summary>
        public void Configure(string id, RangColor color, int team = -1, float maxSat = DefaultMaxSaturation)
        {
            competitorId = string.IsNullOrEmpty(id) ? name : id;
            competitorColor = color;
            teamId = team;
            maxSaturation = Mathf.Max(1f, maxSat);
        }

        /// <summary>Evaluates whether an incoming hit passes elimination, self-hit, friendly, and cooldown rules.</summary>
        public ColorHitRejectReason ValidateIncomingHit(
            string attackerId,
            int attackerTeamId,
            string weaponId,
            float cooldownSeconds,
            float nowTime)
        {
            if (isEliminated)
            {
                return ColorHitRejectReason.AlreadyEliminated;
            }

            if (!allowSelfHits && !string.IsNullOrEmpty(attackerId) && attackerId == competitorId)
            {
                return ColorHitRejectReason.SelfHitFiltered;
            }

            if (!allowFriendlyHits && teamId >= 0 && attackerTeamId >= 0 && teamId == attackerTeamId)
            {
                return ColorHitRejectReason.FriendlyFiltered;
            }

            if (cooldownSeconds > 0f && !string.IsNullOrEmpty(attackerId))
            {
                string key = string.IsNullOrEmpty(weaponId) ? attackerId : string.Concat(attackerId, "|", weaponId);
                if (lastHitTimeByKey.TryGetValue(key, out float lastTime) && nowTime - lastTime < cooldownSeconds - 0.0001f)
                {
                    return ColorHitRejectReason.CooldownActive;
                }
            }

            return ColorHitRejectReason.None;
        }

        /// <summary>
        /// Accumulates colour saturation and triggers elimination once maximum saturation is reached.
        /// Returns true if this hit caused elimination.
        /// </summary>
        public bool ApplySaturation(
            float amount,
            string attackerId,
            string weaponId,
            float nowTime)
        {
            if (isEliminated || amount <= 0f)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(attackerId))
            {
                string key = string.IsNullOrEmpty(weaponId) ? attackerId : string.Concat(attackerId, "|", weaponId);
                lastHitTimeByKey[key] = nowTime;
                lastAttackerId = attackerId;
            }

            incomingHitCount++;
            currentSaturation = Mathf.Min(maxSaturation, currentSaturation + amount);
            OnSaturationChanged?.Invoke(this, currentSaturation, maxSaturation);

            if (currentSaturation >= maxSaturation - 0.001f)
            {
                isEliminated = true;
                eliminatedById = attackerId ?? string.Empty;
                OnEliminated?.Invoke(this, eliminatedById);
                return true;
            }

            return false;
        }

        /// <summary>Resets saturation, hit history, cooldowns, and elimination state for a fresh match.</summary>
        public void ResetSaturation()
        {
            currentSaturation = 0f;
            isEliminated = false;
            lastAttackerId = string.Empty;
            eliminatedById = string.Empty;
            incomingHitCount = 0;
            lastHitTimeByKey.Clear();
            OnSaturationChanged?.Invoke(this, currentSaturation, maxSaturation);
        }
    }
}
