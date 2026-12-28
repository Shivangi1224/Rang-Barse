using System;
using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Outcome returned after evaluating a Secret Colour War tag attempt.
    /// </summary>
    public enum TagOutcome
    {
        Ignored = 0,
        BlockedBySafeZone = 1,
        BlockedByNoFaceSpray = 2,
        BlockedByWeaponRule = 3,
        BlockedByShieldToken = 4,
        SelfDefenseFreeze = 5,
        ConfirmedTag = 6,
        ConfirmedBountyTag = 7
    }

    /// <summary>
    /// Orchestrates the Secret Colour War ruleset (<c>newrules.md</c> and <c>specialrules.txt</c>):
    /// secret targets, weapon rule cards, safe zones, self-defense freeze, Bounty Alerts,
    /// Double Agents, Weapon Swaps, Safe Zone Lockdown, The Purge (Final 4), and victory detection.
    /// </summary>
    public class MissionDirector : MonoBehaviour
    {
        [Header("Core Systems")]
        [SerializeField] private TargetAssignmentSystem targetAssignmentSystem;
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private BountySystem bountySystem;
        [SerializeField] private ColorStatusSystem colorStatusSystem;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private WeaponManager weaponManager;

        [Header("Match Rules")]
        [SerializeField] private float matchDurationSeconds = 300f;
        [SerializeField] private float selfDefenseFreezeSeconds = 30f;
        [SerializeField] private float purgeDurationSeconds = 120f;
        [SerializeField] private int purgeParticipantThreshold = 4;
        [SerializeField] private int doubleAgentCount = 0;

        private readonly List<string> activeParticipants = new List<string>(8);
        private bool isMissionActive;
        private bool isPurgeActive;
        private float elapsedSeconds;
        private float purgeRemainingSeconds;
        private string winnerId = string.Empty;

        /// <summary>Raised when a Secret Colour War mission starts.</summary>
        public event Action OnMissionStarted;

        /// <summary>Raised whenever a tag attempt is evaluated (attacker, target, outcome).</summary>
        public event Action<string, string, TagOutcome> OnTagEvaluated;

        /// <summary>Raised when The Purge (free-for-all) begins.</summary>
        public event Action OnPurgeStarted;

        /// <summary>Raised when the mission concludes with a winner id (or empty for tie).</summary>
        public event Action<string> OnMissionCompleted;

        public bool IsMissionActive => isMissionActive;
        public bool IsPurgeActive => isPurgeActive;
        public float ElapsedSeconds => elapsedSeconds;
        public float MatchDurationSeconds => matchDurationSeconds;
        public string WinnerId => winnerId;
        public IReadOnlyList<string> ActiveParticipants => activeParticipants;

        /// <summary>Starts a fresh Secret Colour War mission for the supplied participants.</summary>
        public void StartMission(IReadOnlyList<string> participantIds, int seed = 0)
        {
            ResetMission();

            if (participantIds == null || participantIds.Count < 2)
            {
                return;
            }

            for (int i = 0; i < participantIds.Count; i++)
            {
                string id = participantIds[i];
                if (!string.IsNullOrEmpty(id))
                {
                    activeParticipants.Add(id);
                }
            }

            if (colorStatusSystem != null)
            {
                colorStatusSystem.InitializeParticipants(activeParticipants);
            }

            if (targetAssignmentSystem != null)
            {
                targetAssignmentSystem.AssignRing(activeParticipants, null, doubleAgentCount, seed);
            }

            isMissionActive = true;
            OnMissionStarted?.Invoke();
        }

        /// <summary>Resets mission state, timers, and linked Secret Colour War subsystems.</summary>
        public void ResetMission()
        {
            isMissionActive = false;
            isPurgeActive = false;
            elapsedSeconds = 0f;
            purgeRemainingSeconds = 0f;
            winnerId = string.Empty;
            activeParticipants.Clear();

            if (targetAssignmentSystem != null) targetAssignmentSystem.ClearAllAssignments();
            if (safeZoneManager != null) safeZoneManager.ResetState();
            if (bountySystem != null) bountySystem.ResetState();
            if (colorStatusSystem != null) colorStatusSystem.ResetAll();
        }

        /// <summary>
        /// Evaluates a validated colour impact against Secret Colour War rules.
        /// </summary>
        public TagOutcome ProcessTagAttempt(
            string attackerId,
            string targetId,
            Vector3 targetWorldPosition,
            BodyZone hitZone,
            ToolType usedTool,
            bool isFromBehind,
            float travelMetres,
            bool isTrapTriggered = false)
        {
            if (!isMissionActive || string.IsNullOrEmpty(attackerId) || string.IsNullOrEmpty(targetId) || attackerId == targetId)
            {
                return TagOutcome.Ignored;
            }

            if (colorStatusSystem != null && (!colorStatusSystem.IsActive(attackerId) || !colorStatusSystem.IsActive(targetId)))
            {
                return TagOutcome.Ignored;
            }

            if (colorStatusSystem != null && colorStatusSystem.IsFrozen(attackerId))
            {
                return TagOutcome.Ignored;
            }

            if (safeZoneManager != null && safeZoneManager.IsPositionInSafeZone(targetWorldPosition))
            {
                OnTagEvaluated?.Invoke(attackerId, targetId, TagOutcome.BlockedBySafeZone);
                return TagOutcome.BlockedBySafeZone;
            }

            // Strict No-Face-Spray Rule for water tools.
            bool isWaterTool = usedTool == ToolType.Pichkari || usedTool == ToolType.WaterBalloon || usedTool == ToolType.Bucket;
            if (isWaterTool && hitZone == BodyZone.Head)
            {
                OnTagEvaluated?.Invoke(attackerId, targetId, TagOutcome.BlockedByNoFaceSpray);
                return TagOutcome.BlockedByNoFaceSpray;
            }

            // Check Self-Defense Rule: target splashes their own assigned hunter first.
            bool isSelfDefense = !isPurgeActive &&
                                 targetAssignmentSystem != null &&
                                 targetAssignmentSystem.IsValidTarget(targetId, attackerId);
            if (isSelfDefense)
            {
                if (colorStatusSystem != null)
                {
                    colorStatusSystem.ApplyFreeze(targetId, selfDefenseFreezeSeconds);
                }

                if (scoreManager != null)
                {
                    scoreManager.RecordSelfDefenseFreeze(attackerId);
                }

                OnTagEvaluated?.Invoke(attackerId, targetId, TagOutcome.SelfDefenseFreeze);
                return TagOutcome.SelfDefenseFreeze;
            }

            bool isBountyTarget = bountySystem != null && bountySystem.IsBountyTarget(targetId);
            AssignmentRecord attackerRec = default;
            bool hasAttackerAssignment = targetAssignmentSystem != null &&
                                         targetAssignmentSystem.TryGetAssignment(attackerId, out attackerRec);
            bool isDoubleAgentCounter = !isPurgeActive && hasAttackerAssignment && attackerRec.IsDoubleAgent;

            if (!isPurgeActive && !isBountyTarget && !isDoubleAgentCounter)
            {
                if (!hasAttackerAssignment || !targetAssignmentSystem.IsValidTarget(attackerId, targetId))
                {
                    return TagOutcome.Ignored;
                }

                bool ruleMatches = EvaluateWeaponRule(attackerRec.WeaponRule, usedTool, hitZone, isFromBehind, travelMetres, isTrapTriggered);
                if (!ruleMatches)
                {
                    OnTagEvaluated?.Invoke(attackerId, targetId, TagOutcome.BlockedByWeaponRule);
                    return TagOutcome.BlockedByWeaponRule;
                }
            }

            // Shield Token blocks one incoming tag.
            if (colorStatusSystem != null && colorStatusSystem.TryConsumeShieldToken(targetId))
            {
                OnTagEvaluated?.Invoke(attackerId, targetId, TagOutcome.BlockedByShieldToken);
                return TagOutcome.BlockedByShieldToken;
            }

            // Confirm tag out.
            if (colorStatusSystem != null)
            {
                colorStatusSystem.MarkOut(targetId, attackerId);
            }

            activeParticipants.Remove(targetId);

            bool claimedBounty = false;
            if (isBountyTarget && bountySystem != null)
            {
                claimedBounty = bountySystem.TryClaimBounty(attackerId, targetId);
                if (claimedBounty && colorStatusSystem != null)
                {
                    colorStatusSystem.GrantShieldToken(attackerId, 1);
                }
            }

            if (!isPurgeActive && targetAssignmentSystem != null)
            {
                targetAssignmentSystem.HandleTargetTaggedOut(attackerId, targetId);
            }

            if (scoreManager != null)
            {
                scoreManager.RecordConfirmedTag(attackerId, claimedBounty);
            }

            TagOutcome outcome = claimedBounty ? TagOutcome.ConfirmedBountyTag : TagOutcome.ConfirmedTag;
            OnTagEvaluated?.Invoke(attackerId, targetId, outcome);

            CheckPurgeOrVictory();
            return outcome;
        }

        /// <summary>Starts a Bounty Alert for a random active participant.</summary>
        public bool TriggerRandomBounty(float durationSeconds = 180f)
        {
            return bountySystem != null && bountySystem.StartRandomBounty(activeParticipants, durationSeconds);
        }

        /// <summary>Starts a Safe Zone Lockdown disabling all safe zones temporarily.</summary>
        public void TriggerSafeZoneLockdown(float durationSeconds = 300f)
        {
            if (safeZoneManager != null)
            {
                safeZoneManager.StartLockdown(durationSeconds);
            }
        }

        /// <summary>Triggers a Weapon Swap between nearest active participants.</summary>
        public void TriggerWeaponSwap(IReadOnlyDictionary<string, Vector3> positions)
        {
            if (!isPurgeActive && targetAssignmentSystem != null)
            {
                targetAssignmentSystem.SwapWeaponsWithClosest(positions);
            }
        }

        /// <summary>Advances the mission timer and checks time-limit completion.</summary>
        public void Advance(float dt)
        {
            if (!isMissionActive || dt <= 0f)
            {
                return;
            }

            elapsedSeconds += dt;

            if (isPurgeActive)
            {
                purgeRemainingSeconds -= dt;
                if (purgeRemainingSeconds <= 0f)
                {
                    FinishByTimeLimit();
                    return;
                }
            }

            if (matchDurationSeconds > 0f && elapsedSeconds >= matchDurationSeconds)
            {
                FinishByTimeLimit();
            }
        }

        /// <summary>Evaluates whether an attack satisfies a specific Secret Colour War weapon rule.</summary>
        public static bool EvaluateWeaponRule(
            WeaponRuleType rule,
            ToolType usedTool,
            BodyZone hitZone,
            bool isFromBehind,
            float travelMetres,
            bool isTrapTriggered)
        {
            switch (rule)
            {
                case WeaponRuleType.Any:
                    return true;
                case WeaponRuleType.DryGulalCheek:
                    return usedTool == ToolType.Pouch && hitZone == BodyZone.Head;
                case WeaponRuleType.WaterSprayBack:
                    return usedTool == ToolType.Pichkari && hitZone == BodyZone.Torso;
                case WeaponRuleType.WaterBalloonSplash:
                case WeaponRuleType.TheSplashZoneChaos:
                    return usedTool == ToolType.WaterBalloon && hitZone != BodyZone.Head;
                case WeaponRuleType.TheWhisperStealth:
                    return usedTool == ToolType.Pouch && isFromBehind;
                case WeaponRuleType.TheHandshakeDeception:
                    return usedTool == ToolType.Pouch && travelMetres <= 2.2f;
                case WeaponRuleType.TheSniperRange:
                    return usedTool == ToolType.Pichkari && hitZone == BodyZone.Torso && travelMetres >= 3.05f;
                case WeaponRuleType.TheSaboteurTrap:
                    return isTrapTriggered;
                default:
                    return false;
            }
        }

        /// <summary>Wires dependent subsystems in code.</summary>
        public void ConfigureReferences(
            TargetAssignmentSystem assignments,
            SafeZoneManager safeZones,
            BountySystem bounty,
            ColorStatusSystem statuses,
            ScoreManager scores,
            WeaponManager weapons)
        {
            targetAssignmentSystem = assignments;
            safeZoneManager = safeZones;
            bountySystem = bounty;
            colorStatusSystem = statuses;
            scoreManager = scores;
            weaponManager = weapons;
        }

        private void CheckPurgeOrVictory()
        {
            if (activeParticipants.Count <= 1)
            {
                winnerId = activeParticipants.Count == 1 ? activeParticipants[0] : string.Empty;
                isMissionActive = false;
                OnMissionCompleted?.Invoke(winnerId);
                return;
            }

            if (!isPurgeActive && activeParticipants.Count == purgeParticipantThreshold)
            {
                isPurgeActive = true;
                purgeRemainingSeconds = purgeDurationSeconds;
                if (targetAssignmentSystem != null)
                {
                    targetAssignmentSystem.ClearAllAssignments();
                }
                OnPurgeStarted?.Invoke();
            }
        }

        private void FinishByTimeLimit()
        {
            if (!isMissionActive)
            {
                return;
            }

            isMissionActive = false;
            winnerId = scoreManager != null ? scoreManager.GetTagLeaderId() : string.Empty;
            if (string.IsNullOrEmpty(winnerId) && activeParticipants.Count == 1)
            {
                winnerId = activeParticipants[0];
            }

            OnMissionCompleted?.Invoke(winnerId);
        }

        private void Update()
        {
            if (isMissionActive)
            {
                Advance(Time.deltaTime);
            }
        }
    }
}
