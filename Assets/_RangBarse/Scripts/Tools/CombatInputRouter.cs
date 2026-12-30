using System;
using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Identifies which offensive equipment layer currently owns the player's fire input.
    /// </summary>
    public enum ActiveWeaponLayer
    {
        None = 0,
        WaterWeapon = 1,
        ColourWeapon = 2,
        ClassicTool = 3
    }

    /// <summary>
    /// Single authoritative combat input router for Rang Barse: Holi Battlegrounds.
    /// Guarantees that at most one equipped offensive item consumes fire input per frame,
    /// prevents duplicate shots/scroll conflicts across <see cref="ToolController"/>,
    /// <see cref="WaterWeaponBehavior"/>, and <see cref="ColourWeaponController"/>,
    /// and disables combat cleanly when the player is eliminated.
    /// </summary>
    public class CombatInputRouter : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private WaterWeaponBehavior waterWeapon;
        [SerializeField] private WeaponInventorySelector waterSelector;
        [SerializeField] private ColourWeaponController colourWeapon;
        [SerializeField] private ToolController classicToolController;
        [SerializeField] private ColorSaturationController saturationController;

        private ActiveWeaponLayer activeLayer = ActiveWeaponLayer.WaterWeapon;
        private int lastFireConsumedFrame = -1;

        /// <summary>Raised whenever the active offensive weapon layer changes.</summary>
        public event Action<ActiveWeaponLayer> OnActiveLayerChanged;

        public ActiveWeaponLayer ActiveLayer => activeLayer;
        public bool IsCombatEnabled =>
            enabled &&
            Time.timeScale > 0f &&
            (saturationController == null || !saturationController.IsEliminated);

        /// <summary>Wires all weapon controllers in code.</summary>
        public void Configure(
            PlayerInputReader reader,
            WaterWeaponBehavior water,
            WeaponInventorySelector selector,
            ColourWeaponController colour,
            ToolController classicTools,
            ColorSaturationController saturation)
        {
            inputReader = reader;
            waterWeapon = water;
            waterSelector = selector;
            colourWeapon = colour;
            classicToolController = classicTools;
            saturationController = saturation;
            SyncActiveLayerFromControllers();
        }

        private void Awake()
        {
            if (inputReader == null) inputReader = GetComponent<PlayerInputReader>();
            if (waterWeapon == null) waterWeapon = GetComponent<WaterWeaponBehavior>();
            if (waterSelector == null) waterSelector = GetComponent<WeaponInventorySelector>();
            if (colourWeapon == null) colourWeapon = GetComponent<ColourWeaponController>();
            if (classicToolController == null) classicToolController = GetComponent<ToolController>();
            if (saturationController == null) saturationController = GetComponent<ColorSaturationController>();
        }

        private void Start()
        {
            SyncActiveLayerFromControllers();
            SuppressInactiveClassicTools();
        }

        /// <summary>Explicitly grants fire-input ownership to one offensive weapon layer.</summary>
        public void SetActiveLayer(ActiveWeaponLayer layer)
        {
            if (activeLayer == layer)
            {
                return;
            }

            activeLayer = layer;

            // Clear queued clicks on switch so no stale press fires on the newly active item.
            if (inputReader != null)
            {
                inputReader.ConsumeThrowPressed();
            }

            if (activeLayer == ActiveWeaponLayer.WaterWeapon && colourWeapon != null && colourWeapon.IsActive)
            {
                colourWeapon.ClearActiveSlot();
            }

            SuppressInactiveClassicTools();
            OnActiveLayerChanged?.Invoke(activeLayer);
        }

        /// <summary>Returns true if the specified layer is currently authorized to read fire input.</summary>
        public bool CanReadFire(ActiveWeaponLayer layer)
        {
            if (!IsCombatEnabled || inputReader == null)
            {
                return false;
            }

            return activeLayer == layer;
        }

        /// <summary>
        /// Consumes a single-frame fire press for the authorized weapon layer.
        /// Guarantees at most one offensive weapon fires per frame.
        /// </summary>
        public bool ConsumeFirePressed(ActiveWeaponLayer layer)
        {
            if (!CanReadFire(layer) || lastFireConsumedFrame == Time.frameCount)
            {
                return false;
            }

            if (inputReader.ConsumeThrowPressed())
            {
                lastFireConsumedFrame = Time.frameCount;
                return true;
            }

            return false;
        }

        /// <summary>Returns true while fire is held for the authorized weapon layer.</summary>
        public bool IsFireHeld(ActiveWeaponLayer layer)
        {
            return CanReadFire(layer) && inputReader.IsThrowHeld;
        }

        /// <summary>Returns whether this router owns mouse-wheel cycling for the given layer.</summary>
        public bool CanReadScrollCycle(ActiveWeaponLayer layer)
        {
            return IsCombatEnabled && activeLayer == layer;
        }

        /// <summary>Synchronizes the active layer from currently selected Water/Colour slots.</summary>
        public void SyncActiveLayerFromControllers()
        {
            if (colourWeapon != null && colourWeapon.IsActive)
            {
                activeLayer = ActiveWeaponLayer.ColourWeapon;
            }
            else if (waterWeapon != null && waterWeapon.ActiveDefinition != null)
            {
                activeLayer = ActiveWeaponLayer.WaterWeapon;
            }
            else if (classicToolController != null)
            {
                activeLayer = ActiveWeaponLayer.ClassicTool;
            }
            else
            {
                activeLayer = ActiveWeaponLayer.None;
            }
        }

        private void SuppressInactiveClassicTools()
        {
            if (classicToolController == null)
            {
                return;
            }

            if (activeLayer != ActiveWeaponLayer.ClassicTool)
            {
                classicToolController.SetExternalRouterSuppressed(true);
            }
            else
            {
                classicToolController.SetExternalRouterSuppressed(false);
            }
        }
    }
}
