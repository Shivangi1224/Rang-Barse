using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Tracks active <see cref="EquipmentDefinition"/> loadouts per participant and
    /// coordinates charges through <see cref="InventorySystem"/>.
    /// </summary>
    public class EquipmentSystem : MonoBehaviour
    {
        [SerializeField] private InventorySystem inventorySystem;
        [SerializeField] private List<EquipmentDefinition> catalog = new List<EquipmentDefinition>();

        private readonly Dictionary<string, EquipmentDefinition> equippedByParticipant =
            new Dictionary<string, EquipmentDefinition>();

        /// <summary>Raised when a participant equips or unequips an item.</summary>
        public event Action<string, EquipmentDefinition> OnEquipmentChanged;

        public IReadOnlyList<EquipmentDefinition> Catalog => catalog;

        /// <summary>Equips an <see cref="EquipmentDefinition"/> for the specified participant.</summary>
        public void Equip(string participantId, EquipmentDefinition definition)
        {
            if (string.IsNullOrEmpty(participantId) || definition == null)
            {
                return;
            }

            equippedByParticipant[participantId] = definition;
            if (inventorySystem != null && definition.StartingCharges > 0)
            {
                inventorySystem.AddItem(participantId, definition.EquipmentId, definition.StartingCharges);
            }

            OnEquipmentChanged?.Invoke(participantId, definition);
        }

        /// <summary>Gets the currently equipped item for a participant (or null).</summary>
        public EquipmentDefinition GetEquipped(string participantId)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                return null;
            }

            return equippedByParticipant.TryGetValue(participantId, out EquipmentDefinition def) ? def : null;
        }

        /// <summary>Attempts to trigger and consume the equipped item for a participant.</summary>
        public bool TryTriggerEquipped(string participantId)
        {
            EquipmentDefinition def = GetEquipped(participantId);
            if (def == null)
            {
                return false;
            }

            if (def.ConsumedOnTrigger && inventorySystem != null)
            {
                return inventorySystem.TryConsumeItem(participantId, def.EquipmentId, 1);
            }

            return true;
        }

        /// <summary>Clears all equipped items for a fresh match.</summary>
        public void ResetAll()
        {
            equippedByParticipant.Clear();
        }
    }
}
