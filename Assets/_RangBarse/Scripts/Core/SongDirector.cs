using System;
using RangBarse.Color;
using RangBarse.Tools;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Drives the locked match phase timings from <c>Documentation/Rules.md</c>:
    /// Dust (0–45 s), Water (45–135 s), Festival (135–180 s, or early at full Joy meter
    /// never before 105 s), hard match end at 180 s -> Photo -> Results.
    /// Also locks/unlocks tools for player &amp; bots, starts colour rain, and scales drip speed.
    /// </summary>
    public class SongDirector : MonoBehaviour
    {
        public const float DustEndSeconds = 45f;
        public const float WaterEndSeconds = 135f;
        public const float EarlyFestivalMinSeconds = 105f;
        public const float MatchEndSeconds = 180f;
        public const float PhotoDurationSeconds = 3.5f;
        public const float FestivalDripSpeedMultiplier = 1.5f;

        [SerializeField] private GameManager gameManager;
        [SerializeField] private ToolController playerToolController;
        [SerializeField] private DripPool dripPool;
        [SerializeField] private ColourRainController colourRain;
        [SerializeField] private ScoreDebugHud scoreHud;

        private float matchElapsedSeconds;
        private float photoElapsedSeconds;
        private bool earlyFestivalTriggered;

        /// <summary>Raised when the song clock transitions to a new <see cref="GameState"/>.</summary>
        public event Action<GameState> OnSongStateTransition;

        public float MatchElapsedSeconds => matchElapsedSeconds;
        public bool EarlyFestivalTriggered => earlyFestivalTriggered;

        /// <summary>Resets the song timer and restores Dust-phase tool locks and normal drip speed.</summary>
        public void ResetSong()
        {
            matchElapsedSeconds = 0f;
            photoElapsedSeconds = 0f;
            earlyFestivalTriggered = false;

            if (dripPool != null)
            {
                dripPool.SetSpeedMultiplier(1.0f);
            }

            if (colourRain != null)
            {
                colourRain.StopRain(true);
            }

            ApplyLocksForState(GameState.Dust);
        }

        /// <summary>Applies the locked tool permissions, rain, and drip speed for the given state.</summary>
        public void ApplyLocksForState(GameState state)
        {
            switch (state)
            {
                case GameState.Dust:
                    if (playerToolController != null)
                    {
                        playerToolController.SetUnlockedTools(true, false, false, false);
                    }
                    if (dripPool != null)
                    {
                        dripPool.SetSpeedMultiplier(1.0f);
                    }
                    if (colourRain != null)
                    {
                        colourRain.StopRain(true);
                    }
                    break;

                case GameState.Water:
                    if (playerToolController != null)
                    {
                        playerToolController.SetUnlockedTools(true, true, true, false);
                    }
                    if (dripPool != null)
                    {
                        dripPool.SetSpeedMultiplier(1.0f);
                    }
                    if (colourRain != null)
                    {
                        colourRain.StopRain(true);
                    }
                    break;

                case GameState.Festival:
                    if (playerToolController != null)
                    {
                        playerToolController.SetUnlockedTools(true, true, true, true);
                    }
                    if (dripPool != null)
                    {
                        dripPool.SetSpeedMultiplier(FestivalDripSpeedMultiplier);
                    }
                    if (colourRain != null)
                    {
                        colourRain.StartRain();
                    }
                    break;

                default:
                    if (playerToolController != null)
                    {
                        playerToolController.SetUnlockedTools(false, false, false, false);
                    }
                    if (colourRain != null)
                    {
                        colourRain.StopRain(true);
                    }
                    break;
            }
        }

        /// <summary>Advances the song clock by <paramref name="dt"/> (useful for testing and Update).</summary>
        public void Advance(float dt, bool joyMeterIsFull)
        {
            if (gameManager == null)
            {
                return;
            }

            GameState current = gameManager.CurrentState;
            if (current == GameState.Menu || current == GameState.Results)
            {
                return;
            }

            if (current == GameState.Photo)
            {
                photoElapsedSeconds += dt;
                if (photoElapsedSeconds >= PhotoDurationSeconds)
                {
                    TransitionTo(GameState.Results);
                }
                return;
            }

            matchElapsedSeconds += dt;

            // Match always ends at 180 s regardless of early Festival.
            if (matchElapsedSeconds >= MatchEndSeconds)
            {
                photoElapsedSeconds = 0f;
                TransitionTo(GameState.Photo);
                return;
            }

            if (current == GameState.Dust && matchElapsedSeconds >= DustEndSeconds)
            {
                TransitionTo(GameState.Water);
                return;
            }

            if (current == GameState.Water)
            {
                if (matchElapsedSeconds >= WaterEndSeconds)
                {
                    TransitionTo(GameState.Festival);
                }
                else if (joyMeterIsFull && matchElapsedSeconds >= EarlyFestivalMinSeconds)
                {
                    earlyFestivalTriggered = true;
                    TransitionTo(GameState.Festival);
                }
            }
        }

        /// <summary>Wires scene references in code.</summary>
        public void ConfigureReferences(
            GameManager manager,
            ToolController playerTools,
            DripPool drips,
            ColourRainController rain,
            ScoreDebugHud hud)
        {
            gameManager = manager;
            playerToolController = playerTools;
            dripPool = drips;
            colourRain = rain;
            scoreHud = hud;
        }

        private void Update()
        {
            bool joyFull = scoreHud != null && scoreHud.Scoreboard.JoyMeter.IsFull;
            Advance(Time.deltaTime, joyFull);
        }

        private void TransitionTo(GameState nextState)
        {
            ApplyLocksForState(nextState);
            gameManager.SetState(nextState);
            OnSongStateTransition?.Invoke(nextState);
        }
    }
}
