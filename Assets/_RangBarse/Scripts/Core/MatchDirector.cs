using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Top-level match orchestrator that delegates Classic Festival matches to
    /// <see cref="SongDirector"/> and Secret Colour War matches to <see cref="MissionDirector"/>.
    /// Preserves all existing Classic flow when <see cref="GameModeType.ClassicFestival"/> is selected.
    /// </summary>
    public class MatchDirector : MonoBehaviour
    {
        [SerializeField] private GameModeType activeMode = GameModeType.ClassicFestival;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SongDirector songDirector;
        [SerializeField] private MissionDirector missionDirector;
        [SerializeField] private SaveSystem saveSystem;

        private readonly List<string> defaultParticipantIds = new List<string> { "You", "Cousin", "Mira", "Uncle" };

        /// <summary>Raised whenever the active game mode changes.</summary>
        public event Action<GameModeType> OnModeChanged;

        /// <summary>Raised when a match begins in either mode.</summary>
        public event Action<GameModeType> OnMatchStarted;

        /// <summary>Raised when a match ends in either mode.</summary>
        public event Action<GameModeType, string> OnMatchEnded;

        public GameModeType ActiveMode => activeMode;

        private void Awake()
        {
            if (missionDirector != null)
            {
                missionDirector.OnMissionCompleted += HandleMissionCompleted;
            }
        }

        private void OnDestroy()
        {
            if (missionDirector != null)
            {
                missionDirector.OnMissionCompleted -= HandleMissionCompleted;
            }
        }

        /// <summary>Switches the active mode without affecting ongoing Classic scene references.</summary>
        public void SetMode(GameModeType mode)
        {
            if (activeMode == mode)
            {
                return;
            }

            activeMode = mode;
            if (saveSystem != null)
            {
                saveSystem.SavePreferredMode(mode);
            }

            OnModeChanged?.Invoke(activeMode);
        }

        /// <summary>Starts or restarts a match using the currently selected <see cref="GameModeType"/>.</summary>
        public void StartMatch(IReadOnlyList<string> participantIds = null)
        {
            if (gameManager != null)
            {
                gameManager.SetActiveMode(activeMode);
                gameManager.RestartMatch();
            }

            if (activeMode == GameModeType.SecretColourWar)
            {
                if (songDirector != null)
                {
                    songDirector.enabled = false;
                }

                if (missionDirector != null)
                {
                    missionDirector.StartMission(participantIds ?? defaultParticipantIds);
                }
            }
            else
            {
                if (missionDirector != null)
                {
                    missionDirector.ResetMission();
                }

                if (songDirector != null)
                {
                    songDirector.enabled = true;
                }
            }

            OnMatchStarted?.Invoke(activeMode);
        }

        /// <summary>Wires scene references in code.</summary>
        public void ConfigureReferences(
            GameManager manager,
            SongDirector song,
            MissionDirector mission,
            SaveSystem save)
        {
            if (missionDirector != null)
            {
                missionDirector.OnMissionCompleted -= HandleMissionCompleted;
            }

            gameManager = manager;
            songDirector = song;
            missionDirector = mission;
            saveSystem = save;

            if (missionDirector != null)
            {
                missionDirector.OnMissionCompleted += HandleMissionCompleted;
            }
        }

        private void HandleMissionCompleted(string winnerId)
        {
            if (gameManager != null)
            {
                gameManager.SetState(GameState.Photo);
            }

            OnMatchEnded?.Invoke(activeMode, winnerId);
        }
    }
}
