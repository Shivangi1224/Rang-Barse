using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Runs timed Bounty Alert events on a random active participant. During a bounty window,
    /// any active participant may tag the bounty target with any weapon rule to earn a Shield Token.
    /// </summary>
    public class BountySystem : MonoBehaviour
    {
        [SerializeField] private float defaultBountyDurationSeconds = 180f;

        private string currentBountyTargetId = string.Empty;
        private float remainingSeconds;
        private bool isBountyActive;

        /// <summary>Raised when a bounty begins (target id, duration seconds).</summary>
        public event Action<string, float> OnBountyStarted;

        /// <summary>Raised when a bounty is claimed (claimer id, target id).</summary>
        public event Action<string, string> OnBountyClaimed;

        /// <summary>Raised when a bounty ends (claimed or expired).</summary>
        public event Action OnBountyEnded;

        public bool IsBountyActive => isBountyActive;
        public string CurrentBountyTargetId => currentBountyTargetId;
        public float RemainingSeconds => remainingSeconds;

        /// <summary>Selects a random active participant as the bounty target.</summary>
        public bool StartRandomBounty(IReadOnlyList<string> activeParticipantIds, float durationSeconds = -1f)
        {
            if (activeParticipantIds == null || activeParticipantIds.Count < 2)
            {
                return false;
            }

            int index = UnityEngine.Random.Range(0, activeParticipantIds.Count);
            return StartBounty(activeParticipantIds[index], durationSeconds);
        }

        /// <summary>Starts a Bounty Alert targeting a specific participant id.</summary>
        public bool StartBounty(string targetId, float durationSeconds = -1f)
        {
            if (string.IsNullOrEmpty(targetId))
            {
                return false;
            }

            currentBountyTargetId = targetId;
            remainingSeconds = durationSeconds > 0f ? durationSeconds : defaultBountyDurationSeconds;
            isBountyActive = true;
            OnBountyStarted?.Invoke(currentBountyTargetId, remainingSeconds);
            return true;
        }

        /// <summary>Returns whether the given participant is currently the active bounty target.</summary>
        public bool IsBountyTarget(string participantId)
        {
            return isBountyActive &&
                   !string.IsNullOrEmpty(participantId) &&
                   string.Equals(currentBountyTargetId, participantId, StringComparison.Ordinal);
        }

        /// <summary>
        /// Attempts to claim the active bounty when <paramref name="claimerId"/> validly tags
        /// <paramref name="targetId"/>. Returns true when a Shield Token reward should be granted.
        /// </summary>
        public bool TryClaimBounty(string claimerId, string targetId)
        {
            if (!IsBountyTarget(targetId) || string.IsNullOrEmpty(claimerId) || claimerId == targetId)
            {
                return false;
            }

            string claimedTarget = currentBountyTargetId;
            ClearBounty();
            OnBountyClaimed?.Invoke(claimerId, claimedTarget);
            return true;
        }

        /// <summary>Resets any active bounty state for a new match.</summary>
        public void ResetState()
        {
            ClearBounty();
        }

        /// <summary>Advances the bounty timer (called from Update or unit tests).</summary>
        public void Advance(float dt)
        {
            if (!isBountyActive || dt <= 0f)
            {
                return;
            }

            remainingSeconds -= dt;
            if (remainingSeconds <= 0f)
            {
                ClearBounty();
            }
        }

        private void ClearBounty()
        {
            if (!isBountyActive && string.IsNullOrEmpty(currentBountyTargetId))
            {
                return;
            }

            isBountyActive = false;
            currentBountyTargetId = string.Empty;
            remainingSeconds = 0f;
            OnBountyEnded?.Invoke();
        }

        private void Update()
        {
            if (isBountyActive)
            {
                Advance(Time.deltaTime);
            }
        }
    }
}
