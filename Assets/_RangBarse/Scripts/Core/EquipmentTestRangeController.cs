using System.Collections.Generic;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RangBarse.Core
{
    /// <summary>
    /// Dedicated Equipment Testing Area controller ensuring all 33 festival items can be
    /// tried, refilled instantaneously, and tracked for mastery without progression locks.
    /// </summary>
    public class EquipmentTestRangeController : MonoBehaviour
    {
        private readonly HashSet<int> testedItemIds = new HashSet<int>();
        private WaterWeaponBehavior waterWeapon;
        private ColourWeaponController colourWeapon;
        private WearableEquipmentController wearables;
        private bool isActive;
        private int totalItems = 33;

        public bool IsActive => isActive;
        public int TestedCount => testedItemIds.Count;
        public int TotalItems => totalItems;

        /// <summary>Activates the unrestricted testing area with instant refills (press R).</summary>
        public void Activate(
            WaterWeaponBehavior water,
            ColourWeaponController colour,
            WearableEquipmentController wearableCtrl)
        {
            waterWeapon = water;
            colourWeapon = colour;
            wearables = wearableCtrl;
            isActive = true;
            testedItemIds.Clear();

            if (waterWeapon != null)
            {
                waterWeapon.OnWeaponFired += HandleWaterFired;
            }
        }

        public void Deactivate()
        {
            isActive = false;
            if (waterWeapon != null)
            {
                waterWeapon.OnWeaponFired -= HandleWaterFired;
            }
        }

        /// <summary>Marks a specific equipment item (1..33) as tested and updates mastery.</summary>
        public void RecordItemTested(int itemNumber)
        {
            if (itemNumber <= 0 || itemNumber > totalItems)
            {
                return;
            }

            testedItemIds.Add(itemNumber);
            ProgressionStore.RecordWeaponUse(itemNumber);
        }

        /// <summary>Refills water and colour weapons instantaneously inside the testing area.</summary>
        public void RefillEverything()
        {
            if (waterWeapon != null) waterWeapon.RefillCurrent(1f);
            if (colourWeapon != null) colourWeapon.RefillActive();
        }

        private void OnDestroy()
        {
            Deactivate();
        }

        private void Update()
        {
            if (!isActive || Time.timeScale <= 0f)
            {
                return;
            }

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                RefillEverything();
            }
        }

        private void HandleWaterFired(WeaponDefinition def, bool secondary)
        {
            if (!isActive || def == null)
            {
                return;
            }

            int num = (int)def.WaterWeaponType;
            if (num >= 1 && num <= 10)
            {
                RecordItemTested(num);
            }
        }
    }
}
