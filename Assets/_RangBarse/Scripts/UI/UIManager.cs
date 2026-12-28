using RangBarse.Core;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Coordinates high-level UI feedback across Classic Festival and Secret Colour War modes
    /// by routing events from <see cref="GameManager"/> and <see cref="MissionDirector"/>
    /// into existing pooled toast and screen views.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private MatchDirector matchDirector;
        [SerializeField] private MissionDirector missionDirector;
        [SerializeField] private BountySystem bountySystem;
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private ScoreToastPool toastPool;

        private void Awake()
        {
            SubscribeEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        /// <summary>Displays a short pooled UI toast message when a toast pool is wired.</summary>
        public void ShowToast(string message, UnityEngine.Color accentColor)
        {
            if (toastPool != null && !string.IsNullOrEmpty(message))
            {
                toastPool.ShowToast(message, accentColor);
            }
        }

        /// <summary>Wires scene references in code and refreshes event subscriptions.</summary>
        public void ConfigureReferences(
            GameManager gm,
            MatchDirector match,
            MissionDirector mission,
            BountySystem bounty,
            SafeZoneManager safeZones,
            ScoreToastPool toasts)
        {
            UnsubscribeEvents();
            gameManager = gm;
            matchDirector = match;
            missionDirector = mission;
            bountySystem = bounty;
            safeZoneManager = safeZones;
            toastPool = toasts;
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            if (missionDirector != null)
            {
                missionDirector.OnPurgeStarted += HandlePurgeStarted;
                missionDirector.OnTagEvaluated += HandleTagEvaluated;
            }

            if (bountySystem != null)
            {
                bountySystem.OnBountyStarted += HandleBountyStarted;
            }

            if (safeZoneManager != null)
            {
                safeZoneManager.OnLockdownChanged += HandleLockdownChanged;
            }
        }

        private void UnsubscribeEvents()
        {
            if (missionDirector != null)
            {
                missionDirector.OnPurgeStarted -= HandlePurgeStarted;
                missionDirector.OnTagEvaluated -= HandleTagEvaluated;
            }

            if (bountySystem != null)
            {
                bountySystem.OnBountyStarted -= HandleBountyStarted;
            }

            if (safeZoneManager != null)
            {
                safeZoneManager.OnLockdownChanged -= HandleLockdownChanged;
            }
        }

        private void HandlePurgeStarted()
        {
            ShowToast("Final 4! Free-for-all!", new UnityEngine.Color(0.91f, 0.27f, 0.54f, 1f));
        }

        private void HandleBountyStarted(string targetId, float durationSeconds)
        {
            ShowToast("Bounty Alert: " + targetId, new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f));
        }

        private void HandleLockdownChanged(bool active)
        {
            ShowToast(
                active ? "Safe Zones Closed!" : "Safe Zones Open",
                new UnityEngine.Color(0.18f, 0.30f, 0.60f, 1f));
        }

        private void HandleTagEvaluated(string attackerId, string targetId, TagOutcome outcome)
        {
            switch (outcome)
            {
                case TagOutcome.SelfDefenseFreeze:
                    ShowToast("Self-defense! Frozen!", new UnityEngine.Color(0.18f, 0.60f, 0.85f, 1f));
                    break;
                case TagOutcome.BlockedByShieldToken:
                    ShowToast("Blocked by Shield!", new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f));
                    break;
                case TagOutcome.BlockedBySafeZone:
                    ShowToast("Safe Zone!", new UnityEngine.Color(0.25f, 0.68f, 0.42f, 1f));
                    break;
                case TagOutcome.BlockedByNoFaceSpray:
                    ShowToast("No face spray!", new UnityEngine.Color(0.91f, 0.27f, 0.54f, 1f));
                    break;
            }
        }
    }
}
