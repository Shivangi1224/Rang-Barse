using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Tracks active status conditions for every participant in Secret Colour War
    /// (active/marked-out, self-defense freeze timer, Shield Tokens, and Double Agent role).
    /// </summary>
    public class ColorStatusSystem : MonoBehaviour
    {
        /// <summary>Per-participant status snapshot.</summary>
        public struct StatusEntry
        {
            public string ParticipantId;
            public bool IsActive;
            public string TaggedOutById;
            public float FreezeRemainingSeconds;
            public int ShieldTokens;
            public bool IsCoatedPalmActive;
        }

        private readonly Dictionary<string, StatusEntry> statuses = new Dictionary<string, StatusEntry>();
        private readonly List<string> keysScratch = new List<string>(8);

        /// <summary>Raised whenever a participant's status changes.</summary>
        public event Action<StatusEntry> OnStatusChanged;

        /// <summary>Initializes all listed participants to active, unfrozen, with zero tokens.</summary>
        public void InitializeParticipants(IReadOnlyList<string> participantIds)
        {
            statuses.Clear();
            keysScratch.Clear();

            if (participantIds == null)
            {
                return;
            }

            for (int i = 0; i < participantIds.Count; i++)
            {
                string id = participantIds[i];
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                StatusEntry entry = new StatusEntry
                {
                    ParticipantId = id,
                    IsActive = true,
                    TaggedOutById = string.Empty,
                    FreezeRemainingSeconds = 0f,
                    ShieldTokens = 0,
                    IsCoatedPalmActive = false
                };
                statuses[id] = entry;
                keysScratch.Add(id);
                OnStatusChanged?.Invoke(entry);
            }
        }

        /// <summary>Returns whether the participant is still active in the match.</summary>
        public bool IsActive(string participantId)
        {
            return !string.IsNullOrEmpty(participantId) &&
                   statuses.TryGetValue(participantId, out StatusEntry entry) &&
                   entry.IsActive;
        }

        /// <summary>Returns whether the participant is temporarily frozen by self-defense.</summary>
        public bool IsFrozen(string participantId)
        {
            return !string.IsNullOrEmpty(participantId) &&
                   statuses.TryGetValue(participantId, out StatusEntry entry) &&
                   entry.FreezeRemainingSeconds > 0f;
        }

        /// <summary>Applies a temporary self-defense freeze duration to a hunter.</summary>
        public void ApplyFreeze(string participantId, float durationSeconds)
        {
            if (string.IsNullOrEmpty(participantId) || !statuses.TryGetValue(participantId, out StatusEntry entry))
            {
                return;
            }

            entry.FreezeRemainingSeconds = Mathf.Max(entry.FreezeRemainingSeconds, durationSeconds);
            statuses[participantId] = entry;
            OnStatusChanged?.Invoke(entry);
        }

        /// <summary>Marks a participant out after a confirmed Secret Colour War tag.</summary>
        public void MarkOut(string participantId, string hunterId)
        {
            if (string.IsNullOrEmpty(participantId) || !statuses.TryGetValue(participantId, out StatusEntry entry))
            {
                return;
            }

            entry.IsActive = false;
            entry.TaggedOutById = hunterId ?? string.Empty;
            entry.FreezeRemainingSeconds = 0f;
            statuses[participantId] = entry;
            OnStatusChanged?.Invoke(entry);
        }

        /// <summary>Grants Shield Tokens that block incoming confirmed tags.</summary>
        public void GrantShieldToken(string participantId, int count = 1)
        {
            if (count <= 0 || string.IsNullOrEmpty(participantId) || !statuses.TryGetValue(participantId, out StatusEntry entry))
            {
                return;
            }

            entry.ShieldTokens += count;
            statuses[participantId] = entry;
            OnStatusChanged?.Invoke(entry);
        }

        /// <summary>Attempts to spend one Shield Token to block a tag.</summary>
        public bool TryConsumeShieldToken(string participantId)
        {
            if (string.IsNullOrEmpty(participantId) || !statuses.TryGetValue(participantId, out StatusEntry entry))
            {
                return false;
            }

            if (entry.ShieldTokens <= 0)
            {
                return false;
            }

            entry.ShieldTokens--;
            statuses[participantId] = entry;
            OnStatusChanged?.Invoke(entry);
            return true;
        }

        /// <summary>Gets the current status entry for a participant.</summary>
        public bool TryGetStatus(string participantId, out StatusEntry entry)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                entry = default;
                return false;
            }

            return statuses.TryGetValue(participantId, out entry);
        }

        /// <summary>Ticks down active freeze timers (called from Update or unit tests).</summary>
        public void Advance(float dt)
        {
            if (dt <= 0f || keysScratch.Count == 0)
            {
                return;
            }

            for (int i = 0; i < keysScratch.Count; i++)
            {
                string id = keysScratch[i];
                if (!statuses.TryGetValue(id, out StatusEntry entry) || entry.FreezeRemainingSeconds <= 0f)
                {
                    continue;
                }

                entry.FreezeRemainingSeconds = Mathf.Max(0f, entry.FreezeRemainingSeconds - dt);
                statuses[id] = entry;
                if (entry.FreezeRemainingSeconds <= 0f)
                {
                    OnStatusChanged?.Invoke(entry);
                }
            }
        }

        /// <summary>Clears all status entries for a fresh match.</summary>
        public void ResetAll()
        {
            statuses.Clear();
            keysScratch.Clear();
        }

        private void Update()
        {
            Advance(Time.deltaTime);
        }
    }
}
