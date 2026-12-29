using System;
using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.AI
{
    /// <summary>
    /// Modular expanded AI state machine supporting all 13 festival states, 6 archetypes,
    /// Easy/Normal/Hard difficulty scaling, noise investigation, safe-zone lockdown response,
    /// and realistic sightline detection (never omniscient).
    /// </summary>
    public class AIStateController : MonoBehaviour
    {
        [SerializeField] private string participantId = "Bot";
        [SerializeField] private AIArchetype archetype = AIArchetype.AggressiveHunter;
        [SerializeField] private AIDifficulty difficulty = AIDifficulty.Normal;
        [SerializeField] private ColorStatusSystem statusSystem;
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private BountySystem bountySystem;
        [SerializeField] private AIStealthBrain stealthBrain;

        private ExpandedAIState currentState = ExpandedAIState.Wandering;
        private Vector3 lastHeardNoisePosition;
        private float noiseInterestTimer;
        private float recoverTimer;
        private float celebrateTimer;

        /// <summary>Raised whenever this AI transitions to a new <see cref="ExpandedAIState"/>.</summary>
        public event Action<ExpandedAIState> OnStateChanged;

        public ExpandedAIState CurrentState => currentState;
        public AIArchetype Archetype => archetype;
        public AIDifficulty Difficulty => difficulty;
        public AIDifficultyProfile Profile => AIDifficultyProfile.ForDifficulty(difficulty);
        public Vector3 LastHeardNoisePosition => lastHeardNoisePosition;

        /// <summary>Configures personality, difficulty, and supporting systems.</summary>
        public void Configure(
            string id,
            AIArchetype botArchetype,
            AIDifficulty botDifficulty,
            ColorStatusSystem statuses,
            SafeZoneManager safeZones,
            BountySystem bounty,
            AIStealthBrain stealth)
        {
            participantId = id;
            archetype = botArchetype;
            difficulty = botDifficulty;
            statusSystem = statuses;
            safeZoneManager = safeZones;
            bountySystem = bounty;
            stealthBrain = stealth;
        }

        /// <summary>Updates the AI difficulty tier at runtime.</summary>
        public void SetDifficulty(AIDifficulty newDifficulty)
        {
            difficulty = newDifficulty;
        }

        /// <summary>Notifies this AI of a heard noise (e.g. Party Blowout / Whistle).</summary>
        public void NotifyNoiseHeard(Vector3 noiseWorldPosition, float soundRadius)
        {
            if (currentState == ExpandedAIState.MarkedOut)
            {
                return;
            }

            float effectiveRadius = soundRadius * (0.85f + Profile.TacticalAggression * 0.35f);
            if ((noiseWorldPosition - transform.position).sqrMagnitude <= effectiveRadius * effectiveRadius)
            {
                lastHeardNoisePosition = noiseWorldPosition;
                noiseInterestTimer = 3.5f;
            }
        }

        /// <summary>Triggers a temporary celebration state.</summary>
        public void TriggerCelebrate(float durationSeconds = 1.6f)
        {
            if (currentState == ExpandedAIState.MarkedOut) return;
            celebrateTimer = Mathf.Max(0.2f, durationSeconds);
            TransitionTo(ExpandedAIState.Celebrating);
        }

        /// <summary>
        /// Deterministic state evaluation step driven by realistic local perceptions.
        /// Never queries hidden player positions beyond detection range or through smoke.
        /// </summary>
        public ExpandedAIState EvaluateNextState(
            float dt,
            bool needsRefill,
            bool isTargetVisible,
            float distanceToTarget,
            bool isThreatNearby,
            bool isFestivalEventActive,
            bool inSafeZone,
            bool shouldHide)
        {
            if (statusSystem != null && !statusSystem.IsActive(participantId))
            {
                return TransitionTo(ExpandedAIState.MarkedOut);
            }

            if (statusSystem != null && statusSystem.IsFrozen(participantId))
            {
                recoverTimer = 0.5f;
                return TransitionTo(ExpandedAIState.Recovering);
            }

            if (recoverTimer > 0f)
            {
                recoverTimer -= dt;
                if (recoverTimer > 0f)
                {
                    return TransitionTo(ExpandedAIState.Recovering);
                }
            }

            if (celebrateTimer > 0f)
            {
                celebrateTimer -= dt;
                if (celebrateTimer > 0f)
                {
                    return TransitionTo(ExpandedAIState.Celebrating);
                }
            }

            if (noiseInterestTimer > 0f)
            {
                noiseInterestTimer -= dt;
            }

            // Lockdown pushes defensive bots out of compromised safe zones to escape/hide.
            bool lockdownActive = safeZoneManager != null && safeZoneManager.IsLockdownActive;
            if (isThreatNearby && (!inSafeZone || lockdownActive))
            {
                return TransitionTo(archetype == AIArchetype.StealthChaser ? ExpandedAIState.Hiding : ExpandedAIState.Escaping);
            }

            if (needsRefill)
            {
                return TransitionTo(ExpandedAIState.Refilling);
            }

            if (shouldHide)
            {
                return TransitionTo(ExpandedAIState.Hiding);
            }

            if (noiseInterestTimer > 0f && !isTargetVisible)
            {
                return TransitionTo(ExpandedAIState.InvestigatingNoise);
            }

            AIDifficultyProfile profile = Profile;
            bool withinDetection = isTargetVisible && distanceToTarget <= profile.DetectionRange;
            if (withinDetection)
            {
                if (distanceToTarget <= 3.8f)
                {
                    return TransitionTo(ExpandedAIState.Attacking);
                }

                bool eventBoost = isFestivalEventActive && archetype == AIArchetype.Opportunist;
                if (distanceToTarget <= 7.5f || eventBoost || archetype == AIArchetype.AggressiveHunter)
                {
                    return TransitionTo(ExpandedAIState.PreparingAttack);
                }

                return TransitionTo(ExpandedAIState.TrackingTarget);
            }

            if (isFestivalEventActive && bountySystem != null && bountySystem.IsBountyActive && archetype == AIArchetype.Opportunist)
            {
                return TransitionTo(ExpandedAIState.Searching);
            }

            if (archetype == AIArchetype.DefensivePlayer && inSafeZone && !lockdownActive)
            {
                return TransitionTo(ExpandedAIState.Socializing);
            }

            return TransitionTo(isFestivalEventActive ? ExpandedAIState.Searching : ExpandedAIState.Wandering);
        }

        private ExpandedAIState TransitionTo(ExpandedAIState next)
        {
            if (currentState != next)
            {
                currentState = next;
                OnStateChanged?.Invoke(currentState);
            }

            return currentState;
        }
    }
}
