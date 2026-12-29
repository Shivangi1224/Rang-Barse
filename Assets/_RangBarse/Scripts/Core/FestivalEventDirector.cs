using System;
using System.Collections.Generic;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Deterministically schedules and coordinates the 5 dynamic Secret Colour War events:
    /// Bounty Alert (3 min), Double Agent (win at final 3), Safe Zone Lockdown (5 min),
    /// Weapon Swap, and The Purge (final 4 free-for-all, 5 min).
    /// Prevents contradictory simultaneous events and clamps every duration to remaining match time.
    /// </summary>
    public class FestivalEventDirector : MonoBehaviour
    {
        public const float DefaultBountyDurationSeconds = 180f;
        public const float DefaultLockdownDurationSeconds = 300f;
        public const float DefaultPurgeDurationSeconds = 300f;
        public const int DoubleAgentVictoryThreshold = 3;
        public const int PurgeThreshold = 4;

        [SerializeField] private MissionDirector missionDirector;
        [SerializeField] private BountySystem bountySystem;
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private TargetAssignmentSystem assignmentSystem;
        [SerializeField] private ColorStatusSystem statusSystem;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private UIManager uiManager;

        private FestivalEventType activeEvent = FestivalEventType.None;
        private float activeEventRemainingSeconds;
        private string doubleAgentWinnerId = string.Empty;

        /// <summary>Raised when a festival event starts (eventType, clampedDurationSeconds).</summary>
        public event Action<FestivalEventType, float> OnEventStarted;

        /// <summary>Raised when the active festival event ends.</summary>
        public event Action<FestivalEventType> OnEventEnded;

        /// <summary>Raised when a Double Agent wins by surviving into the final 3.</summary>
        public event Action<string> OnDoubleAgentVictory;

        public FestivalEventType ActiveEvent => activeEvent;
        public float ActiveEventRemainingSeconds => activeEventRemainingSeconds;
        public string DoubleAgentWinnerId => doubleAgentWinnerId;

        /// <summary>Wires scene references directly in code.</summary>
        public void ConfigureReferences(
            MissionDirector mission,
            BountySystem bounty,
            SafeZoneManager safeZones,
            TargetAssignmentSystem assignments,
            ColorStatusSystem statuses,
            AudioManager audio = null,
            UIManager ui = null)
        {
            missionDirector = mission;
            bountySystem = bounty;
            safeZoneManager = safeZones;
            assignmentSystem = assignments;
            statusSystem = statuses;
            audioManager = audio;
            uiManager = ui;
        }

        /// <summary>Clamps any requested event duration against remaining match time.</summary>
        public static float ClampToRemainingMatchTime(float requestedDuration, float remainingMatchTime)
        {
            if (remainingMatchTime <= 0f)
            {
                return 0f;
            }

            return Mathf.Min(Mathf.Max(0f, requestedDuration), remainingMatchTime);
        }

        /// <summary>
        /// Testable cleanliness threshold for The Purge finale:
        /// returns true when the participant still has a clean forehead (<see cref="BodyZone.Head"/>)
        /// or clean back/torso (<see cref="BodyZone.Torso"/>).
        /// </summary>
        public static bool HasCleanForeheadOrBack(ColorBody body)
        {
            if (body == null)
            {
                return false;
            }

            return body.GetZoneColor(BodyZone.Head) == RangColor.None ||
                   body.GetZoneColor(BodyZone.Torso) == RangColor.None;
        }

        /// <summary>Starts a Bounty Alert clamped to remaining match time (blocked if another timed event is active).</summary>
        public bool TryStartBountyAlert(IReadOnlyList<string> activeIds, float remainingMatchTime, float requestedDuration = DefaultBountyDurationSeconds)
        {
            if (activeEvent != FestivalEventType.None || activeIds == null || activeIds.Count < 2)
            {
                return false;
            }

            float duration = ClampToRemainingMatchTime(requestedDuration, remainingMatchTime);
            if (duration <= 0f)
            {
                return false;
            }

            if (bountySystem != null && !bountySystem.StartRandomBounty(activeIds, duration))
            {
                return false;
            }

            BeginTimedEvent(FestivalEventType.BountyAlert, duration, "Bounty Alert!");
            if (audioManager != null) audioManager.PlayBountyAlert();
            return true;
        }

        /// <summary>Starts a Safe Zone Lockdown clamped to remaining match time (blocked if another timed event is active).</summary>
        public bool TryStartSafeZoneLockdown(float remainingMatchTime, float requestedDuration = DefaultLockdownDurationSeconds)
        {
            if (activeEvent != FestivalEventType.None)
            {
                return false;
            }

            float duration = ClampToRemainingMatchTime(requestedDuration, remainingMatchTime);
            if (duration <= 0f)
            {
                return false;
            }

            if (safeZoneManager != null)
            {
                safeZoneManager.StartLockdown(duration);
            }

            BeginTimedEvent(FestivalEventType.SafeZoneLockdown, duration, "Safe Zone Lockdown!");
            if (audioManager != null) audioManager.PlayDhol();
            return true;
        }

        /// <summary>Immediately swaps weapon cards between nearest active participants (instantaneous; skipped during The Purge).</summary>
        public bool TryTriggerWeaponSwap(IReadOnlyDictionary<string, Vector3> activePositions)
        {
            if (activeEvent == FestivalEventType.ThePurge || activePositions == null || activePositions.Count < 2)
            {
                return false;
            }

            if (assignmentSystem != null)
            {
                assignmentSystem.SwapWeaponsWithClosest(activePositions);
            }

            if (uiManager != null)
            {
                uiManager.ShowToast("Weapon Swap!", new UnityEngine.Color(0.95f, 0.63f, 0.03f, 1f));
            }
            if (audioManager != null) audioManager.PlayBurst();
            OnEventStarted?.Invoke(FestivalEventType.WeaponSwap, 0f);
            OnEventEnded?.Invoke(FestivalEventType.WeaponSwap);
            return true;
        }

        /// <summary>Overrides any active event with The Purge when 4 participants remain.</summary>
        public bool TryStartPurge(int activeCount, float remainingMatchTime, float requestedDuration = DefaultPurgeDurationSeconds)
        {
            if (activeCount != PurgeThreshold || activeEvent == FestivalEventType.ThePurge)
            {
                return false;
            }

            // Deterministically close any conflicting timed event first.
            if (activeEvent != FestivalEventType.None)
            {
                EndActiveEvent();
            }

            float duration = ClampToRemainingMatchTime(requestedDuration, remainingMatchTime);
            if (duration <= 0f)
            {
                return false;
            }

            if (bountySystem != null) bountySystem.ResetState();
            if (assignmentSystem != null) assignmentSystem.ClearAllAssignments();

            BeginTimedEvent(FestivalEventType.ThePurge, duration, "The Purge! Final 4 Free-For-All!");
            if (audioManager != null) audioManager.PlayPurgeStart();
            return true;
        }

        /// <summary>
        /// Checks whether an active Double Agent has survived into the final 3 participants.
        /// Returns true and records the winning Double Agent id if triggered.
        /// </summary>
        public bool CheckDoubleAgentVictory(IReadOnlyList<string> activeIds)
        {
            if (!string.IsNullOrEmpty(doubleAgentWinnerId) || activeIds == null || activeIds.Count > DoubleAgentVictoryThreshold || activeIds.Count == 0)
            {
                return false;
            }

            if (assignmentSystem == null)
            {
                return false;
            }

            for (int i = 0; i < activeIds.Count; i++)
            {
                string id = activeIds[i];
                if (assignmentSystem.TryGetAssignment(id, out AssignmentRecord rec) && rec.IsDoubleAgent)
                {
                    if (statusSystem == null || statusSystem.IsActive(id))
                    {
                        doubleAgentWinnerId = id;
                        OnDoubleAgentVictory?.Invoke(id);
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>Advances the active timed event countdown (called from Update or unit tests).</summary>
        public void Advance(float dt)
        {
            if (activeEvent == FestivalEventType.None || dt <= 0f)
            {
                return;
            }

            activeEventRemainingSeconds -= dt;
            if (activeEventRemainingSeconds <= 0f)
            {
                EndActiveEvent();
            }
        }

        /// <summary>Resets all event timers and states for a fresh match.</summary>
        public void ResetAll()
        {
            activeEvent = FestivalEventType.None;
            activeEventRemainingSeconds = 0f;
            doubleAgentWinnerId = string.Empty;
        }

        private void BeginTimedEvent(FestivalEventType type, float duration, string toastMessage)
        {
            activeEvent = type;
            activeEventRemainingSeconds = duration;
            if (uiManager != null && !string.IsNullOrEmpty(toastMessage))
            {
                uiManager.ShowToast(toastMessage, new UnityEngine.Color(0.91f, 0.27f, 0.54f, 1f));
            }
            OnEventStarted?.Invoke(type, duration);
        }

        private void EndActiveEvent()
        {
            FestivalEventType ended = activeEvent;
            activeEvent = FestivalEventType.None;
            activeEventRemainingSeconds = 0f;

            if (ended == FestivalEventType.SafeZoneLockdown && safeZoneManager != null)
            {
                safeZoneManager.EndLockdown();
            }
            else if (ended == FestivalEventType.BountyAlert && bountySystem != null)
            {
                bountySystem.ResetState();
            }

            OnEventEnded?.Invoke(ended);
        }

        private void Update()
        {
            if (activeEvent != FestivalEventType.None)
            {
                Advance(Time.deltaTime);
            }
        }
    }
}
