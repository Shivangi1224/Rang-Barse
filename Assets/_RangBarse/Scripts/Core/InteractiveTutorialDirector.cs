using System;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RangBarse.Core
{
    /// <summary>
    /// Interactive 9-step onboarding tutorial teaching movement, aiming, shooting, refilling,
    /// weapon switching, mission cards, safe zones, target tagging, and defensive tagging.
    /// Every step also supports manual skip (<c>N</c>) so a player can never get stuck.
    /// </summary>
    public class InteractiveTutorialDirector : MonoBehaviour
    {
        public enum TutorialStep
        {
            Movement = 0,
            Aiming = 1,
            Shooting = 2,
            Refilling = 3,
            WeaponSwitching = 4,
            MissionCards = 5,
            SafeZones = 6,
            TargetTagging = 7,
            DefensiveTagging = 8,
            Complete = 9
        }

        private static readonly string[] StepTitles =
        {
            "1/9 Movement",
            "2/9 Aiming",
            "3/9 Shooting",
            "4/9 Refilling",
            "5/9 Weapon Switching",
            "6/9 Mission Cards",
            "7/9 Safe Zones",
            "8/9 Target Tagging",
            "9/9 Defensive Tagging",
            "Tutorial Complete!"
        };

        private static readonly string[] StepPrompts =
        {
            "Use WASD or Arrow keys to move around the Holi Battlegrounds arena.",
            "Move the mouse (or hold RMB) to aim at an AI rival competitor.",
            "Press Left Click to spray water or throw gulal at a rival's torso.",
            "Press R (or visit the Central Well) to refill your gear.",
            "Press Q, Scroll Wheel, or [ / ] to switch festival weapons.",
            "Press M or review your top-left Mission Card to check your active objective.",
            "Step near the Central Well ring - Safe Zones shield against tags.",
            "Hit a rival's torso/body until their saturation reaches 100 to eliminate them.",
            "Press F (Emote) or dodge water aimed at your torso.",
            "You are ready for Holi Battlegrounds! Press Play or Return to Menu."
        };

        private PlayerInputReader inputReader;
        private WaterWeaponBehavior waterWeapon;
        private WeaponInventorySelector waterSelector;
        private ToolController toolController;
        private MissionDirector missionDirector;
        private SafeZoneManager safeZoneManager;

        private TutorialStep currentStep = TutorialStep.Movement;
        private bool isActive;
        private float moveAccum;
        private float aimAccum;

        /// <summary>Raised whenever the tutorial advances to a new step.</summary>
        public event Action<TutorialStep, string, string> OnStepChanged;

        /// <summary>Raised when all 9 tutorial steps finish.</summary>
        public event Action OnTutorialCompleted;

        public TutorialStep CurrentStep => currentStep;
        public bool IsActive => isActive;
        public string CurrentTitle => StepTitles[(int)currentStep];
        public string CurrentPrompt => StepPrompts[(int)currentStep];

        /// <summary>Starts the interactive tutorial from step 1.</summary>
        public void StartTutorial(
            PlayerInputReader reader,
            WaterWeaponBehavior water,
            WeaponInventorySelector selector,
            ToolController tools,
            MissionDirector mission,
            SafeZoneManager safeZones)
        {
            Unsubscribe();
            inputReader = reader;
            waterWeapon = water;
            waterSelector = selector;
            toolController = tools;
            missionDirector = mission;
            safeZoneManager = safeZones;
            Subscribe();

            currentStep = TutorialStep.Movement;
            moveAccum = 0f;
            aimAccum = 0f;
            isActive = true;
            NotifyStep();
        }

        /// <summary>Manually advances past the current step (prevents soft locks).</summary>
        public void AdvanceStep()
        {
            if (!isActive || currentStep == TutorialStep.Complete)
            {
                return;
            }

            currentStep = (TutorialStep)((int)currentStep + 1);
            if (currentStep == TutorialStep.Complete)
            {
                isActive = false;
                ProgressionStore.MarkTutorialCompleted();
                NotifyStep();
                OnTutorialCompleted?.Invoke();
                return;
            }

            NotifyStep();
        }

        /// <summary>Ends the tutorial immediately without soft-locking gameplay.</summary>
        public void StopTutorial()
        {
            isActive = false;
            Unsubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Update()
        {
            if (!isActive || Time.timeScale <= 0f)
            {
                return;
            }

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.nKey.wasPressedThisFrame)
            {
                AdvanceStep();
                return;
            }

            if (inputReader == null)
            {
                return;
            }

            switch (currentStep)
            {
                case TutorialStep.Movement:
                    moveAccum += inputReader.MoveInput.magnitude * Time.deltaTime;
                    if (moveAccum >= 0.45f) AdvanceStep();
                    break;
                case TutorialStep.Aiming:
                    aimAccum += inputReader.LookInput.magnitude * 0.02f;
                    if (aimAccum >= 0.5f || inputReader.IsAimHeld) AdvanceStep();
                    break;
                case TutorialStep.Refilling:
                    if (kb != null && kb.rKey.wasPressedThisFrame) AdvanceStep();
                    break;
                case TutorialStep.MissionCards:
                    if (kb != null && (kb.mKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame)) AdvanceStep();
                    break;
                case TutorialStep.SafeZones:
                    if (safeZoneManager == null || kb != null && kb.eKey.wasPressedThisFrame) AdvanceStep();
                    break;
                case TutorialStep.DefensiveTagging:
                    if (kb != null && kb.fKey.wasPressedThisFrame) AdvanceStep();
                    break;
            }
        }

        private void Subscribe()
        {
            if (waterWeapon != null) waterWeapon.OnWeaponFired += HandleWeaponFired;
            if (waterSelector != null) waterSelector.OnSlotSelected += HandleSlotSelected;
            if (toolController != null) toolController.OnToolChanged += HandleToolChanged;
            if (missionDirector != null) missionDirector.OnTagEvaluated += HandleTagEvaluated;
        }

        private void Unsubscribe()
        {
            if (waterWeapon != null) waterWeapon.OnWeaponFired -= HandleWeaponFired;
            if (waterSelector != null) waterSelector.OnSlotSelected -= HandleSlotSelected;
            if (toolController != null) toolController.OnToolChanged -= HandleToolChanged;
            if (missionDirector != null) missionDirector.OnTagEvaluated -= HandleTagEvaluated;
        }

        private void HandleWeaponFired(WeaponDefinition def, bool secondary)
        {
            if (isActive && currentStep == TutorialStep.Shooting) AdvanceStep();
        }

        private void HandleSlotSelected(int idx, WeaponDefinition def)
        {
            if (isActive && currentStep == TutorialStep.WeaponSwitching) AdvanceStep();
        }

        private void HandleToolChanged(ToolType tool)
        {
            if (isActive && currentStep == TutorialStep.WeaponSwitching) AdvanceStep();
        }

        private void HandleTagEvaluated(string attacker, string target, TagOutcome outcome)
        {
            if (!isActive) return;
            if (currentStep == TutorialStep.TargetTagging &&
                (outcome == TagOutcome.ConfirmedTag || outcome == TagOutcome.ConfirmedBountyTag))
            {
                AdvanceStep();
            }
            else if (currentStep == TutorialStep.DefensiveTagging &&
                     (outcome == TagOutcome.SelfDefenseFreeze || outcome == TagOutcome.BlockedByShieldToken))
            {
                AdvanceStep();
            }
        }

        private void NotifyStep()
        {
            OnStepChanged?.Invoke(currentStep, CurrentTitle, CurrentPrompt);
        }
    }
}
