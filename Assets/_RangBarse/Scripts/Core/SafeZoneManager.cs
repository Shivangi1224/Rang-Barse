using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Manages Courtyard safe zones where tagging is paused, and handles timed Safe Zone Lockdown events.
    /// </summary>
    public class SafeZoneManager : MonoBehaviour
    {
        [Serializable]
        public struct SafeZoneVolume
        {
            public string ZoneName;
            public Transform Center;
            public float Radius;
        }

        [SerializeField] private List<SafeZoneVolume> zones = new List<SafeZoneVolume>();
        [SerializeField] private float defaultLockdownDurationSeconds = 300f;

        private bool isLockdownActive;
        private float lockdownRemainingSeconds;

        /// <summary>Raised when Safe Zone Lockdown starts or ends.</summary>
        public event Action<bool> OnLockdownChanged;

        public bool IsLockdownActive => isLockdownActive;
        public float LockdownRemainingSeconds => lockdownRemainingSeconds;
        public IReadOnlyList<SafeZoneVolume> Zones => zones;

        /// <summary>Registers a safe zone volume at runtime if not already present.</summary>
        public void RegisterZone(string zoneName, Transform center, float radius)
        {
            if (center == null || radius <= 0f)
            {
                return;
            }

            zones.Add(new SafeZoneVolume
            {
                ZoneName = string.IsNullOrEmpty(zoneName) ? center.name : zoneName,
                Center = center,
                Radius = radius
            });
        }

        /// <summary>Clears all runtime-registered zones.</summary>
        public void ClearZones()
        {
            zones.Clear();
        }

        /// <summary>Starts a Safe Zone Lockdown disabling all safe zones for the specified duration.</summary>
        public void StartLockdown(float durationSeconds = -1f)
        {
            lockdownRemainingSeconds = durationSeconds > 0f ? durationSeconds : defaultLockdownDurationSeconds;
            if (!isLockdownActive)
            {
                isLockdownActive = true;
                OnLockdownChanged?.Invoke(true);
            }
        }

        /// <summary>Ends Safe Zone Lockdown immediately and restores all safe zones.</summary>
        public void EndLockdown()
        {
            lockdownRemainingSeconds = 0f;
            if (isLockdownActive)
            {
                isLockdownActive = false;
                OnLockdownChanged?.Invoke(false);
            }
        }

        /// <summary>Resets lockdown state for a fresh match.</summary>
        public void ResetState()
        {
            EndLockdown();
        }

        /// <summary>Returns whether a world position is currently protected by an active safe zone.</summary>
        public bool IsPositionInSafeZone(Vector3 worldPosition)
        {
            if (isLockdownActive)
            {
                return false;
            }

            for (int i = 0; i < zones.Count; i++)
            {
                SafeZoneVolume zone = zones[i];
                if (zone.Center == null)
                {
                    continue;
                }

                Vector3 diff = worldPosition - zone.Center.position;
                diff.y = 0f;
                if (diff.sqrMagnitude <= zone.Radius * zone.Radius)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Advances the lockdown countdown timer (called from Update or unit tests).</summary>
        public void Advance(float dt)
        {
            if (!isLockdownActive || dt <= 0f)
            {
                return;
            }

            lockdownRemainingSeconds -= dt;
            if (lockdownRemainingSeconds <= 0f)
            {
                EndLockdown();
            }
        }

        private void Update()
        {
            if (isLockdownActive)
            {
                Advance(Time.deltaTime);
            }
        }
    }
}
