using System;
using System.Collections.Generic;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Current social awareness state of a Secret Colour War participant.
    /// </summary>
    public enum AwarenessState
    {
        Unaware = 0,
        Suspicious = 1,
        Alert = 2
    }

    /// <summary>
    /// Profile describing a single participant in the Secret Colour War roster.
    /// </summary>
    [Serializable]
    public sealed class FestivalParticipant
    {
        public string Id;
        public string DisplayName;
        public RangColor OutfitColor;
        public string PersonalityLabel;
        public AwarenessState Awareness;
        public bool IsPlayer;
        public Transform TransformRef;
    }

    /// <summary>
    /// Maintains the roster of AI and player festival participants for Secret Colour War,
    /// including identity, outfit colour, personality label, and live awareness state.
    /// </summary>
    public class FestivalParticipantRoster : MonoBehaviour
    {
        private readonly List<FestivalParticipant> participants = new List<FestivalParticipant>(8);
        private readonly List<string> idListCache = new List<string>(8);

        public IReadOnlyList<FestivalParticipant> Participants => participants;

        /// <summary>Clears and registers a fresh roster of participants.</summary>
        public void Clear()
        {
            participants.Clear();
            idListCache.Clear();
        }

        /// <summary>Adds a participant to the roster.</summary>
        public void Register(
            string id,
            string displayName,
            RangColor outfitColor,
            string personalityLabel,
            bool isPlayer,
            Transform transformRef)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            participants.Add(new FestivalParticipant
            {
                Id = id,
                DisplayName = string.IsNullOrEmpty(displayName) ? id : displayName,
                OutfitColor = outfitColor,
                PersonalityLabel = personalityLabel ?? "Mingle",
                Awareness = AwarenessState.Unaware,
                IsPlayer = isPlayer,
                TransformRef = transformRef
            });
            idListCache.Add(id);
        }

        /// <summary>Returns the cached list of participant ids with zero allocations.</summary>
        public IReadOnlyList<string> GetAllIds()
        {
            return idListCache;
        }

        /// <summary>Looks up a participant profile by id.</summary>
        public FestivalParticipant FindById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            for (int i = 0; i < participants.Count; i++)
            {
                if (participants[i].Id == id)
                {
                    return participants[i];
                }
            }

            return null;
        }

        /// <summary>Updates the awareness state for a participant.</summary>
        public void SetAwareness(string id, AwarenessState state)
        {
            FestivalParticipant p = FindById(id);
            if (p != null)
            {
                p.Awareness = state;
            }
        }

        /// <summary>Resets all participants back to Unaware (rematch reset).</summary>
        public void ResetAwareness()
        {
            for (int i = 0; i < participants.Count; i++)
            {
                participants[i].Awareness = AwarenessState.Unaware;
            }
        }
    }
}
