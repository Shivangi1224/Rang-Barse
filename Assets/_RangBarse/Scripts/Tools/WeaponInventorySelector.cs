using System;
using System.Collections.Generic;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// 10-slot water-weapon inventory selector supporting hotbar index selection,
    /// mouse-wheel cycling, and quick-equipment switching with HUD notification events.
    /// </summary>
    public class WeaponInventorySelector : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private WaterWeaponBehavior weaponBehavior;
        [SerializeField] private WeaponManager weaponManager;
        [SerializeField] private List<WeaponDefinition> slots = new List<WeaponDefinition>(10);

        private int selectedIndex = -1;
        private int previousIndex = -1;
        private ColourWeaponController colourController;
        private CombatInputRouter combatRouter;

        /// <summary>Raised when the selected hotbar slot changes (index, definition).</summary>
        public event Action<int, WeaponDefinition> OnSlotSelected;

        public int SelectedIndex => selectedIndex;
        public int SlotCount => slots.Count;
        public IReadOnlyList<WeaponDefinition> Slots => slots;

        /// <summary>Wires player input and weapon system references directly in code.</summary>
        public void ConfigureReferences(PlayerInputReader reader, WaterWeaponBehavior behavior, WeaponManager manager)
        {
            inputReader = reader;
            weaponBehavior = behavior;
            weaponManager = manager;
        }

        private void Awake()
        {
            if (inputReader == null) inputReader = GetComponent<PlayerInputReader>();
            if (weaponBehavior == null) weaponBehavior = GetComponent<WaterWeaponBehavior>();
        }

        private void Start()
        {
            if (slots.Count > 0 && selectedIndex < 0)
            {
                SelectSlot(0);
            }
        }

        private void Update()
        {
            if (inputReader == null || slots.Count == 0)
            {
                return;
            }

            if (combatRouter == null)
            {
                combatRouter = GetComponent<CombatInputRouter>();
            }

            if (inputReader.ConsumeQuickEquipPressed())
            {
                Cycle(1);
                return;
            }

            if (combatRouter != null && !combatRouter.CanReadScrollCycle(ActiveWeaponLayer.WaterWeapon))
            {
                return;
            }

            int delta = inputReader.ConsumeToolCycleDelta();
            if (delta != 0)
            {
                Cycle(delta);
            }
        }

        /// <summary>Selects a weapon slot by 0-based index.</summary>
        public void SelectSlot(int index)
        {
            if (slots.Count == 0 || index < 0 || index >= slots.Count || slots[index] == null)
            {
                return;
            }

            if (index == selectedIndex)
            {
                return;
            }

            if (colourController == null)
            {
                colourController = GetComponent<ColourWeaponController>();
            }
            if (colourController != null && colourController.IsActive)
            {
                colourController.ClearActiveSlot();
            }

            if (combatRouter == null)
            {
                combatRouter = GetComponent<CombatInputRouter>();
            }
            if (combatRouter != null)
            {
                combatRouter.SetActiveLayer(ActiveWeaponLayer.WaterWeapon);
            }

            previousIndex = selectedIndex;
            selectedIndex = index;
            WeaponDefinition def = slots[selectedIndex];

            if (weaponBehavior != null)
            {
                weaponBehavior.Equip(def);
            }

            if (weaponManager != null)
            {
                weaponManager.EquipWeapon(def);
            }

            OnSlotSelected?.Invoke(selectedIndex, def);
        }

        /// <summary>Cycles forward or backward through available weapon slots.</summary>
        public void Cycle(int delta)
        {
            if (slots.Count == 0)
            {
                return;
            }

            int start = selectedIndex < 0 ? 0 : selectedIndex;
            int next = (start + delta) % slots.Count;
            if (next < 0) next += slots.Count;
            SelectSlot(next);
        }

        /// <summary>Replaces the slot list at runtime (useful for editor tools and tests).</summary>
        public void SetSlots(List<WeaponDefinition> definitions)
        {
            slots = definitions ?? new List<WeaponDefinition>();
            selectedIndex = -1;
            previousIndex = -1;
        }
    }
}
