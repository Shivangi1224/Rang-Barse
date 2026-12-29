using System;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Tracks the complete launch-to-exit game experience lifecycle:
    /// Main Menu -> Mode Selection -> Loadout -> Mission Briefing -> Match -> Dynamic Events
    /// -> Final Duel -> Results -> Rematch or Main Menu. Enforces non-soft-lock transitions.
    /// </summary>
    public class GameExperienceFlowController : MonoBehaviour
    {
        public enum FlowStage
        {
            MainMenu = 0,
            ModeSelection = 1,
            Loadout = 2,
            MissionBriefing = 3,
            Match = 4,
            DynamicEvents = 5,
            FinalDuel = 6,
            Results = 7
        }

        [SerializeField] private float matchHardSafetyTimeoutSeconds = 360f;

        private FlowStage currentStage = FlowStage.MainMenu;
        private GameModeType activeMode = GameModeType.SecretColourWar;
        private float stageElapsed;
        private bool matchTimerRunning;

        /// <summary>Raised whenever the top-level experience flow stage changes.</summary>
        public event Action<FlowStage> OnStageChanged;

        public FlowStage CurrentStage => currentStage;
        public GameModeType ActiveMode => activeMode;

        /// <summary>Sets the active game mode and persists it safely.</summary>
        public void SelectMode(GameModeType mode)
        {
            activeMode = mode;
            ProgressionStore.SetSelectedMode(mode);
        }

        /// <summary>Transitions explicitly to a target lifecycle stage.</summary>
        public void EnterStage(FlowStage next)
        {
            currentStage = next;
            stageElapsed = 0f;
            matchTimerRunning = next == FlowStage.Match || next == FlowStage.DynamicEvents || next == FlowStage.FinalDuel;
            OnStageChanged?.Invoke(currentStage);
        }

        /// <summary>Advances cleanly through match exit into Results (no soft locks).</summary>
        public void CompleteMatchToResults()
        {
            if (currentStage == FlowStage.Results)
            {
                return;
            }

            EnterStage(FlowStage.Results);
        }

        private void Update()
        {
            if (!matchTimerRunning || Time.timeScale <= 0f)
            {
                return;
            }

            stageElapsed += Time.deltaTime;
            // Anti-soft-lock guard: guarantee every unfinished match exits gracefully to Results.
            if (stageElapsed >= matchHardSafetyTimeoutSeconds)
            {
                CompleteMatchToResults();
            }
        }
    }
}
