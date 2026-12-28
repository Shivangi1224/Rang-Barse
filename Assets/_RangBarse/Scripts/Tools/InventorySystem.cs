using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Tracks carried charges for Secret Colour War items (balloons, traps, shield tokens,
    /// and coated palm uses) per participant without per-frame allocations.
    /// </summary>
    public class InventorySystem : MonoBehaviour
    {
        private readonly Dictionary<string, Dictionary<string, int>> inventories =
            new Dictionary<string, Dictionary<string, int>>();

        /// <summary>Raised when a participant's item count changes (participant, itemId, newCount).</summary>
        public event Action<string, string, int> OnItemCountChanged;

        /// <summary>Returns the current count of <paramref name="itemId"/> held by <paramref name="participantId"/>.</summary>
        public int GetCount(string participantId, string itemId)
        {
            if (string.IsNullOrEmpty(participantId) || string.IsNullOrEmpty(itemId))
            {
                return 0;
            }

            if (inventories.TryGetValue(participantId, out Dictionary<string, int> bag) &&
                bag.TryGetValue(itemId, out int count))
            {
                return count;
            }

            return 0;
        }

        /// <summary>Sets the exact count for an item held by a participant.</summary>
        public void SetCount(string participantId, string itemId, int count)
        {
            if (string.IsNullOrEmpty(participantId) || string.IsNullOrEmpty(itemId))
            {
                return;
            }

            int clamped = count < 0 ? 0 : count;
            Dictionary<string, int> bag = GetOrCreateBag(participantId);
            bag[itemId] = clamped;
            OnItemCountChanged?.Invoke(participantId, itemId, clamped);
        }

        /// <summary>Adds <paramref name="amount"/> charges of an item.</summary>
        public void AddItem(string participantId, string itemId, int amount = 1)
        {
            if (amount <= 0)
            {
                return;
            }

            SetCount(participantId, itemId, GetCount(participantId, itemId) + amount);
        }

        /// <summary>Attempts to consume <paramref name="amount"/> charges. Returns true on success.</summary>
        public bool TryConsumeItem(string participantId, string itemId, int amount = 1)
        {
            if (amount <= 0)
            {
                return false;
            }

            int current = GetCount(participantId, itemId);
            if (current < amount)
            {
                return false;
            }

            SetCount(participantId, itemId, current - amount);
            return true;
        }

        /// <summary>Clears all inventories for a fresh match.</summary>
        public void ResetAll()
        {
            inventories.Clear();
        }

        private Dictionary<string, int> GetOrCreateBag(string participantId)
        {
            if (!inventories.TryGetValue(participantId, out Dictionary<string, int> bag))
            {
                bag = new Dictionary<string, int>();
                inventories[participantId] = bag;
            }

            return bag;
        }
    }
}
