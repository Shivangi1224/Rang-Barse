using System;
using System.Collections.Generic;
using RangBarse.AI;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Manages all 7 wearable &amp; interactive Holi festival items (27–33):
    /// Face Paint/Glitter Gel, Color Magic Water Tablet, Holi Wig, Holi Mask, Holi Hat/Cap,
    /// Party Blowout/Whistle, and Protective Goggles/Sunglasses.
    /// Disguises realistically shorten AI detection range without granting permanent invisibility.
    /// </summary>
    public class WearableEquipmentController : MonoBehaviour
    {
        private const string PrefsPrefix = "RangBarse_Wearable_";

        [SerializeField] private WearableAttachmentRig attachmentRig;
        [SerializeField] private ProceduralCharacterAnimator characterAnimator;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private BotBrain[] nearbyBots;
        [SerializeField] private RangColor defaultWaterColor = RangColor.Magenta;

        private readonly List<WearableItemDefinition> catalog = new List<WearableItemDefinition>(7);
        private readonly Dictionary<WearableSlot, WearableItemDefinition> equipped = new Dictionary<WearableSlot, WearableItemDefinition>();

        private int browseIndex = -1;
        private RangColor activeWaterColor = RangColor.Magenta;
        private float soundCooldown;

        /// <summary>Raised when an item is equipped (slot, definition).</summary>
        public event Action<WearableSlot, WearableItemDefinition> OnItemEquipped;

        /// <summary>Raised when an item is unequipped (slot).</summary>
        public event Action<WearableSlot> OnItemUnequipped;

        /// <summary>Raised when the Party Blowout/Whistle emits a sound pulse (origin, radius).</summary>
        public event Action<Vector3, float> OnWhistleSoundEmitted;

        /// <summary>Raised when the Magic Water Tablet modifies the active water colour.</summary>
        public event Action<RangColor> OnWaterColorChanged;

        public IReadOnlyList<WearableItemDefinition> Catalog => catalog;
        public RangColor ActiveWaterColor => activeWaterColor;
        public WearableItemDefinition CurrentBrowsedItem =>
            browseIndex >= 0 && browseIndex < catalog.Count ? catalog[browseIndex] : null;

        /// <summary>Total cosmetic style bonus across all equipped items (+10 for a complete 3+ item festival look).</summary>
        public int TotalStyleBonus
        {
            get
            {
                int total = 0;
                int cosmeticCount = 0;
                foreach (WearableItemDefinition def in equipped.Values)
                {
                    if (def == null) continue;
                    total += def.StyleBonus;
                    if (def.Slot == WearableSlot.Face || def.Slot == WearableSlot.Head || def.Slot == WearableSlot.Eyes)
                    {
                        cosmeticCount++;
                    }
                }
                if (cosmeticCount >= 3)
                {
                    total += 10; // Completed themed festival look bonus.
                }
                return total;
            }
        }

        /// <summary>Combined screen-splatter reduction (0..0.8) from Protective Goggles.</summary>
        public float ScreenSplatterReduction
        {
            get
            {
                float reduction = 0f;
                foreach (WearableItemDefinition def in equipped.Values)
                {
                    if (def != null) reduction = Mathf.Max(reduction, def.ScreenSplatterReduction);
                }
                return Mathf.Clamp(reduction, 0f, 0.8f);
            }
        }

        /// <summary>Combined fog visibility advantage (0..0.6) from Protective Goggles.</summary>
        public float FogVisibilityBonus
        {
            get
            {
                float bonus = 0f;
                foreach (WearableItemDefinition def in equipped.Values)
                {
                    if (def != null) bonus = Mathf.Max(bonus, def.FogVisibilityBonus);
                }
                return Mathf.Clamp(bonus, 0f, 0.6f);
            }
        }

        /// <summary>Wires scene references directly in code.</summary>
        public void ConfigureReferences(
            WearableAttachmentRig rig,
            ProceduralCharacterAnimator anim,
            AudioManager audio,
            BotBrain[] bots)
        {
            attachmentRig = rig;
            characterAnimator = anim;
            audioManager = audio;
            nearbyBots = bots;
        }

        /// <summary>Registers the 7 wearable definitions.</summary>
        public void SetCatalog(List<WearableItemDefinition> items)
        {
            catalog.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null) catalog.Add(items[i]);
                }
            }
        }

        /// <summary>Equips an item into its slot, updates attachment visuals, plays animation, and persists if enabled.</summary>
        public void Equip(WearableItemDefinition def, bool saveToPrefs = true)
        {
            if (def == null) return;
            equipped[def.Slot] = def;

            if (attachmentRig != null)
            {
                attachmentRig.Attach(def);
            }

            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(CharacterActionPose.Equip, 0.28f);
            }

            if (def.ItemType == WearableItemType.ColorMagicWaterTablet)
            {
                MixWaterColor(def.WaterTintColor);
            }

            if (saveToPrefs && def.PersistsBetweenMatches)
            {
                PlayerPrefs.SetString(PrefsPrefix + def.Slot, def.ItemId);
                PlayerPrefs.Save();
            }

            OnItemEquipped?.Invoke(def.Slot, def);
        }

        /// <summary>Unequips whatever item currently occupies <paramref name="slot"/>.</summary>
        public void Unequip(WearableSlot slot, bool saveToPrefs = true)
        {
            if (!equipped.Remove(slot)) return;

            if (attachmentRig != null)
            {
                attachmentRig.Detach(slot);
            }

            if (slot == WearableSlot.WaterAdditive)
            {
                activeWaterColor = defaultWaterColor;
                OnWaterColorChanged?.Invoke(activeWaterColor);
            }

            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(CharacterActionPose.Equip, 0.20f);
            }

            if (saveToPrefs)
            {
                PlayerPrefs.DeleteKey(PrefsPrefix + slot);
                PlayerPrefs.Save();
            }

            OnItemUnequipped?.Invoke(slot);
        }

        /// <summary>Gets the item currently equipped in <paramref name="slot"/> (or null).</summary>
        public WearableItemDefinition GetEquipped(WearableSlot slot)
        {
            return equipped.TryGetValue(slot, out WearableItemDefinition def) ? def : null;
        }

        /// <summary>Cycles to the next item in the catalog and equips it.</summary>
        public WearableItemDefinition CycleAndEquipNext()
        {
            if (catalog.Count == 0) return null;
            browseIndex = (browseIndex + 1) % catalog.Count;
            WearableItemDefinition def = catalog[browseIndex];
            Equip(def);
            return def;
        }

        /// <summary>Changes the active water supply colour (Item 28: Color Magic Water Tablet).</summary>
        public void MixWaterColor(RangColor newColor)
        {
            activeWaterColor = newColor;
            OnWaterColorChanged?.Invoke(activeWaterColor);
        }

        /// <summary>
        /// Triggers the Party Blowout/Whistle (Item 32), emitting a sound radius that attracts
        /// attention and prompts nearby bots to react with a celebration dance.
        /// </summary>
        public bool TriggerWhistle(float overrideRadius = -1f)
        {
            if (soundCooldown > 0f) return false;

            WearableItemDefinition soundItem = GetEquipped(WearableSlot.SoundTool);
            float radius = overrideRadius > 0f
                ? overrideRadius
                : (soundItem != null ? soundItem.SoundPropagationRadius : 12f);

            soundCooldown = 0.8f;
            if (audioManager != null) audioManager.PlayCheer();
            if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Celebrate, 0.45f);

            if (nearbyBots != null)
            {
                float rSq = radius * radius;
                for (int i = 0; i < nearbyBots.Length; i++)
                {
                    BotBrain bot = nearbyBots[i];
                    if (bot != null && (bot.transform.position - transform.position).sqrMagnitude <= rSq)
                    {
                        bot.NotifyGoodHit();
                    }
                }
            }

            OnWhistleSoundEmitted?.Invoke(transform.position, radius);
            return true;
        }

        /// <summary>
        /// Returns the AI's effective recognition distance after applying Wig/Mask/Hat disguises.
        /// Never drops below the item's close-range recognition floor (no permanent invisibility).
        /// </summary>
        public float GetEffectiveAiSightRange(float baseSightRange)
        {
            float maxReduction = 0f;
            float closeFloor = 2.0f;

            foreach (WearableItemDefinition def in equipped.Values)
            {
                if (def == null || def.DisguiseSightReduction <= 0f) continue;
                maxReduction = Mathf.Max(maxReduction, def.DisguiseSightReduction);
                closeFloor = Mathf.Max(closeFloor, def.MinAiRecognitionDistance);
            }

            float reduced = baseSightRange * (1f - Mathf.Clamp(maxReduction, 0f, 0.7f));
            return Mathf.Max(closeFloor, reduced);
        }

        /// <summary>Resets temporary match state while keeping persistent cosmetics if flagged.</summary>
        public void ResetForRematch(bool clearAllCosmetics = false)
        {
            soundCooldown = 0f;
            activeWaterColor = defaultWaterColor;

            if (clearAllCosmetics)
            {
                equipped.Clear();
                if (attachmentRig != null) attachmentRig.ClearAll();
                return;
            }

            List<WearableSlot> toRemove = null;
            foreach (KeyValuePair<WearableSlot, WearableItemDefinition> kvp in equipped)
            {
                if (kvp.Value == null || !kvp.Value.PersistsBetweenMatches)
                {
                    if (toRemove == null) toRemove = new List<WearableSlot>(2);
                    toRemove.Add(kvp.Key);
                }
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    Unequip(toRemove[i], false);
                }
            }
        }

        /// <summary>Restores any persisted wearable selections from PlayerPrefs.</summary>
        public void LoadPersistedEquipment()
        {
            for (int i = 0; i < catalog.Count; i++)
            {
                WearableItemDefinition def = catalog[i];
                if (def == null || !def.PersistsBetweenMatches) continue;
                string savedId = PlayerPrefs.GetString(PrefsPrefix + def.Slot, string.Empty);
                if (!string.IsNullOrEmpty(savedId) && savedId == def.ItemId)
                {
                    Equip(def, false);
                }
            }
        }

        private void Update()
        {
            if (soundCooldown > 0f)
            {
                soundCooldown = Mathf.Max(0f, soundCooldown - Time.deltaTime);
            }

            UnityEngine.InputSystem.Keyboard kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null || Time.timeScale <= 0f)
            {
                return;
            }

            if (kb.gKey.wasPressedThisFrame)
            {
                CycleAndEquipNext();
            }
            else if (kb.hKey.wasPressedThisFrame && CurrentBrowsedItem != null)
            {
                Unequip(CurrentBrowsedItem.Slot);
            }
            else if (kb.vKey.wasPressedThisFrame)
            {
                TriggerWhistle();
            }
        }
    }
}
