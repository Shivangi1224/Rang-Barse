using System;
using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Tools;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.AI;

namespace RangBarse.Core
{
    /// <summary>
    /// Owns the top-level <see cref="GameState"/> machine (Menu, Dust, Water, Festival, Photo, Results)
    /// and performs clean rematch resets of every pooled object, surface, body zone, tool, and score
    /// without reloading the scene.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private struct SpawnRecord
        {
            public Transform Target;
            public Vector3 Position;
            public Quaternion Rotation;
        }

        [SerializeField] private GameState startingState = GameState.Dust;
        [SerializeField] private GameModeType activeMode = GameModeType.ClassicFestival;
        [SerializeField] private MatchPhaseProvider phaseProvider;
        [SerializeField] private SongDirector songDirector;
        [SerializeField] private ColourRainController colourRain;
        [SerializeField] private ScoreDebugHud scoreHud;
        [SerializeField] private GulalPouchPool pouchPool;
        [SerializeField] private WaterBalloonPool balloonPool;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private DripPool dripPool;
        [SerializeField] private DripTelegraphPool telegraphPool;
        [SerializeField] private ScoreToastPool toastPool;

        private readonly List<SpawnRecord> spawnRecords = new List<SpawnRecord>(8);
        private PigmentLayer[] allSurfaces;
        private ColorBody[] allBodies;
        private PichkariTool[] allPichkaris;
        private WaterBalloonTool[] allBalloonTools;
        private BucketDumpTool[] allBuckets;
        private GameState currentState;

        /// <summary>Raised whenever the top-level game state changes.</summary>
        public event Action<GameState> OnStateChanged;

        /// <summary>Raised whenever the selected game mode changes.</summary>
        public event Action<GameModeType> OnModeChanged;

        public GameState CurrentState => currentState;
        public GameModeType ActiveMode => activeMode;

        /// <summary>Sets the active match mode without reloading the scene.</summary>
        public void SetActiveMode(GameModeType mode)
        {
            if (activeMode == mode)
            {
                return;
            }

            activeMode = mode;
            OnModeChanged?.Invoke(activeMode);
        }

        private void Awake()
        {
            CacheSceneObjects();
        }

        private void Start()
        {
            SetState(startingState, true);
            if (songDirector != null)
            {
                songDirector.ApplyLocksForState(startingState);
            }
        }

        /// <summary>Transitions directly to the given <see cref="GameState"/>.</summary>
        public void SetState(GameState newState, bool forceNotify = false)
        {
            if (!forceNotify && currentState == newState)
            {
                return;
            }

            currentState = newState;

            if (phaseProvider != null)
            {
                switch (currentState)
                {
                    case GameState.Dust:
                        phaseProvider.SetPhase(MatchPhase.Dust);
                        break;
                    case GameState.Water:
                        phaseProvider.SetPhase(MatchPhase.Water);
                        break;
                    case GameState.Festival:
                        phaseProvider.SetPhase(MatchPhase.Festival);
                        break;
                }
            }

            OnStateChanged?.Invoke(currentState);
        }

        /// <summary>Starts a fresh match from Menu or Results with a full clean reset.</summary>
        public void StartMatch()
        {
            RestartMatch();
        }

        /// <summary>
        /// Cleanly resets every pooled object, dusty surface, body zone, tool ammo/windup,
        /// scoreboard/Joy meter, colour rain, and starting spawn transform — no scene reload hacks.
        /// </summary>
        public void RestartMatch()
        {
            if (pouchPool != null) pouchPool.ResetPool();
            if (balloonPool != null) balloonPool.ResetPool();
            if (puffPool != null) puffPool.ResetPool();
            if (dripPool != null) dripPool.ResetPool();
            if (telegraphPool != null) telegraphPool.ResetPool();
            if (toastPool != null) toastPool.ClearAll();

            if (colourRain != null) colourRain.StopRain(true);

            if (allSurfaces != null)
            {
                for (int i = 0; i < allSurfaces.Length; i++)
                {
                    if (allSurfaces[i] != null)
                    {
                        allSurfaces[i].Clear();
                    }
                }
            }

            if (allBodies != null)
            {
                for (int i = 0; i < allBodies.Length; i++)
                {
                    if (allBodies[i] != null)
                    {
                        allBodies[i].ResetAllZones();
                    }
                }
            }

            if (allPichkaris != null)
            {
                for (int i = 0; i < allPichkaris.Length; i++)
                {
                    if (allPichkaris[i] != null)
                    {
                        allPichkaris[i].StopSpraying();
                        allPichkaris[i].RefillFull();
                    }
                }
            }

            if (allBalloonTools != null)
            {
                for (int i = 0; i < allBalloonTools.Length; i++)
                {
                    if (allBalloonTools[i] != null)
                    {
                        allBalloonTools[i].RefillFull();
                    }
                }
            }

            if (allBuckets != null)
            {
                for (int i = 0; i < allBuckets.Length; i++)
                {
                    if (allBuckets[i] != null)
                    {
                        allBuckets[i].CancelWindup();
                    }
                }
            }

            if (scoreHud != null && scoreHud.Scoreboard != null)
            {
                scoreHud.Scoreboard.Reset();
            }

            for (int i = 0; i < spawnRecords.Count; i++)
            {
                SpawnRecord rec = spawnRecords[i];
                if (rec.Target == null)
                {
                    continue;
                }

                NavMeshAgent agent = rec.Target.GetComponent<NavMeshAgent>();
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.ResetPath();
                    agent.Warp(rec.Position);
                    rec.Target.rotation = rec.Rotation;
                }
                else
                {
                    CharacterController cc = rec.Target.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    rec.Target.SetPositionAndRotation(rec.Position, rec.Rotation);
                    if (cc != null) cc.enabled = true;
                }
            }

            if (songDirector != null)
            {
                songDirector.ResetSong();
            }

            SetState(GameState.Dust, true);
        }

        /// <summary>Wires scene references in code.</summary>
        public void ConfigureReferences(
            MatchPhaseProvider phase,
            SongDirector director,
            ColourRainController rain,
            ScoreDebugHud hud,
            GulalPouchPool pouches,
            WaterBalloonPool balloons,
            PuffPool puffs,
            DripPool drips,
            DripTelegraphPool telegraphs)
        {
            phaseProvider = phase;
            songDirector = director;
            colourRain = rain;
            scoreHud = hud;
            pouchPool = pouches;
            balloonPool = balloons;
            puffPool = puffs;
            dripPool = drips;
            telegraphPool = telegraphs;
        }

        private void CacheSceneObjects()
        {
            allSurfaces = FindObjectsByType<PigmentLayer>();
            allBodies = FindObjectsByType<ColorBody>();
            allPichkaris = FindObjectsByType<PichkariTool>();
            allBalloonTools = FindObjectsByType<WaterBalloonTool>();
            allBuckets = FindObjectsByType<BucketDumpTool>();

            spawnRecords.Clear();
            if (allBodies != null)
            {
                for (int i = 0; i < allBodies.Length; i++)
                {
                    if (allBodies[i] != null)
                    {
                        Transform t = allBodies[i].transform;
                        spawnRecords.Add(new SpawnRecord
                        {
                            Target = t,
                            Position = t.position,
                            Rotation = t.rotation
                        });
                    }
                }
            }
        }
    }
}
