using System;
using System.Collections.Generic;
using RangBarse.AI;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Player;
using RangBarse.Tools;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace RangBarse.Core
{
    /// <summary>
    /// Authoritative arena manager for Rang Barse: Holi Battlegrounds.
    /// Retires cloth-colouring/drip objects from active play, installs the single
    /// <see cref="ColorHitResolver"/> and <see cref="CombatInputRouter"/>, configures
    /// 12 active competitors (1 human player + 11 AI opponents) starting at 0/100 saturation,
    /// tracks eliminations and scoreboard updates, and determines match victory.
    /// </summary>
    public class HoliBattlegroundsBootstrap : MonoBehaviour
    {
        public const int TotalCompetitors = 12;

        private static readonly string[] ExtraBotNames =
        {
            "Rohan", "Ananya", "Vikram", "Priya",
            "Kabir", "Neha", "Arjun", "Diya"
        };

        private static readonly RangColor[] ExtraBotColors =
        {
            RangColor.Yellow, RangColor.Blue, RangColor.Green, RangColor.Magenta,
            RangColor.Blue, RangColor.Yellow, RangColor.Magenta, RangColor.Green
        };

        private static readonly Vector3[] ExtraSpawnOffsets =
        {
            new Vector3(-9.5f, 0f, -8.5f),
            new Vector3(9.5f, 0f, -8.5f),
            new Vector3(-9.5f, 0f, 8.5f),
            new Vector3(9.5f, 0f, 8.5f),
            new Vector3(-5.5f, 0f, -10.5f),
            new Vector3(5.5f, 0f, -10.5f),
            new Vector3(-11.0f, 0f, 0.5f),
            new Vector3(11.0f, 0f, 0.5f)
        };

        private readonly List<ColorSaturationController> competitors = new List<ColorSaturationController>(TotalCompetitors);
        private readonly Dictionary<string, int> eliminationsByAttacker = new Dictionary<string, int>(TotalCompetitors);
        private readonly List<Vector3> spawnPositions = new List<Vector3>(TotalCompetitors);
        private readonly List<Quaternion> spawnRotations = new List<Quaternion>(TotalCompetitors);

        private ColorHitResolver hitResolver;
        private FinalRangDuelController finalDuelController;
        private ScoreDebugHud classicScoreSource;
        private ScoreManager scoreManager;
        private ColorSaturationController playerSaturation;
        private bool matchEnded;
        private string winnerId = string.Empty;

        [SerializeField] private AIDifficulty aiDifficulty = AIDifficulty.Normal;

        private static readonly BattleAIPersonalityType[] ElevenPersonalities =
        {
            BattleAIPersonalityType.BalloonSniper,        // Cousin
            BattleAIPersonalityType.WaterGunSpecialist,   // Mira
            BattleAIPersonalityType.EliteFinalChallenger, // Uncle
            BattleAIPersonalityType.AggressiveSprayer,    // Rohan
            BattleAIPersonalityType.OpportunisticHunter,  // Ananya
            BattleAIPersonalityType.BalancedCompetitor,   // Vikram
            BattleAIPersonalityType.GulalSpecialist,      // Priya
            BattleAIPersonalityType.StealthHunter,        // Kabir
            BattleAIPersonalityType.FastFlanker,          // Neha
            BattleAIPersonalityType.DefensiveCompetitor,  // Arjun
            BattleAIPersonalityType.SmokeTactician        // Diya
        };

        private static readonly Vector3[] ArenaCoverPoints =
        {
            new Vector3(-7.5f, 0f, 10.5f),
            new Vector3(-2.5f, 0f, 10.5f),
            new Vector3(2.5f, 0f, 10.5f),
            new Vector3(7.5f, 0f, 10.5f),
            new Vector3(-10.5f, 0f, -5.0f),
            new Vector3(-10.5f, 0f, 0.0f),
            new Vector3(-10.5f, 0f, 5.0f),
            new Vector3(0.0f, 0f, 4.2f),
            new Vector3(0.0f, 0f, -4.2f),
            new Vector3(4.2f, 0f, 0.0f),
            new Vector3(-4.2f, 0f, 0.0f)
        };

        public FinalRangDuelController FinalDuel => finalDuelController;

        /// <summary>Raised when any competitor is eliminated (targetId, attackerId, remainingCount).</summary>
        public event Action<string, string, int> OnCompetitorEliminated;

        /// <summary>Raised when the battle concludes (winnerId, localPlayerWon).</summary>
        public event Action<string, bool> OnBattleEnded;

        /// <summary>
        /// Optional Editor-only rig swapper hook (registered by <c>HoliSyntyRigWiring</c>)
        /// so runtime code never references Synty paths or <c>UnityEditor</c>.
        /// </summary>
        public static Func<GameObject, string, bool> ExternalRigSwapHandler;

        public static HoliBattlegroundsBootstrap ActiveInstance { get; private set; }
        public IReadOnlyList<ColorSaturationController> Competitors => competitors;
        public ColorSaturationController PlayerSaturation => playerSaturation;
        public int ActiveCompetitorCount => CountActiveCompetitors();
        public int TotalCompetitorCount => competitors.Count;
        public bool IsMatchEnded => matchEnded;
        public string WinnerId => winnerId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryInstall(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryInstall(scene);
        }

        private static void TryInstall(Scene scene)
        {
            if (!scene.IsValid() || scene.name != "Courtyard")
            {
                return;
            }

            if (ActiveInstance != null || FindAnyObjectByType<HoliBattlegroundsBootstrap>() != null)
            {
                return;
            }

            GameObject root = new GameObject("HoliBattlegroundsManager");
            HoliBattlegroundsBootstrap manager = root.AddComponent<HoliBattlegroundsBootstrap>();
            manager.SetupArena();
        }

        private void OnDestroy()
        {
            if (hitResolver != null)
            {
                hitResolver.OnHitResolved -= HandleHitResolved;
            }

            for (int i = 0; i < competitors.Count; i++)
            {
                if (competitors[i] != null)
                {
                    competitors[i].OnEliminated -= HandleCompetitorEliminated;
                }
            }

            if (finalDuelController != null)
            {
                finalDuelController.OnFinalDuelEnded -= HandleFinalDuelEnded;
            }

            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }
        }

        /// <summary>Returns how many rivals the specified competitor has eliminated this match.</summary>
        public int GetEliminations(string competitorId)
        {
            if (string.IsNullOrEmpty(competitorId)) return 0;
            return eliminationsByAttacker.TryGetValue(competitorId, out int count) ? count : 0;
        }

        /// <summary>Counts competitors who are still active (not eliminated).</summary>
        public int CountActiveCompetitors()
        {
            int active = 0;
            for (int i = 0; i < competitors.Count; i++)
            {
                if (competitors[i] != null && !competitors[i].IsEliminated)
                {
                    active++;
                }
            }
            return active;
        }

        /// <summary>Cleanly resets all 12 competitors back to 0/100 saturation for a fresh match.</summary>
        public void ResetBattle()
        {
            matchEnded = false;
            winnerId = string.Empty;
            eliminationsByAttacker.Clear();

            for (int i = 0; i < competitors.Count; i++)
            {
                ColorSaturationController sat = competitors[i];
                if (sat == null) continue;

                sat.gameObject.SetActive(true);
                if (i < spawnPositions.Count)
                {
                    NavMeshAgent agent = sat.GetComponent<NavMeshAgent>();
                    if (agent != null && agent.enabled && agent.isOnNavMesh)
                    {
                        agent.Warp(spawnPositions[i]);
                    }
                    else
                    {
                        CharacterController cc = sat.GetComponent<CharacterController>();
                        if (cc != null) cc.enabled = false;
                        sat.transform.SetPositionAndRotation(spawnPositions[i], spawnRotations[i]);
                        if (cc != null) cc.enabled = true;
                    }
                }

                ColorCoverageRenderer coverage = sat.GetComponent<ColorCoverageRenderer>();
                if (coverage != null) coverage.ResetAllCoverage();

                sat.ResetSaturation();

                ColorEliminationController elim = sat.GetComponent<ColorEliminationController>();
                if (elim != null) elim.ResetForMatch();

                // Always keep Synty humanoid rig active & legacy white cylindrical RoundedFigure hidden on rematch!
                Transform synty = sat.transform.Find("SyntyHumanoidVisual");
                if (synty != null)
                {
                    synty.gameObject.SetActive(true);
                    if (elim != null) elim.SetVisualRoot(synty);
                    HideLegacyShellsRuntime(sat.gameObject);
                }

                // Re-warp NavMeshAgent cleanly after ResetForMatch() re-enables it.
                if (i < spawnPositions.Count)
                {
                    NavMeshAgent postAgent = sat.GetComponent<NavMeshAgent>();
                    if (postAgent != null && postAgent.enabled && postAgent.isOnNavMesh)
                    {
                        postAgent.Warp(spawnPositions[i]);
                    }
                }

                // Refill all tools & weapons so every competitor begins the rematch fresh.
                PichkariTool pichkari = sat.GetComponent<PichkariTool>();
                if (pichkari != null) pichkari.RefillFull();

                WaterBalloonTool balloons = sat.GetComponent<WaterBalloonTool>();
                if (balloons != null) balloons.RefillFull();

                WaterWeaponBehavior waterWeapons = sat.GetComponent<WaterWeaponBehavior>();
                if (waterWeapons != null) waterWeapons.ResetAllWeapons();

                ColourWeaponController colourWeapons = sat.GetComponent<ColourWeaponController>();
                if (colourWeapons != null) colourWeapons.ResetAll();

                HoliBattleAI battleAi = sat.GetComponent<HoliBattleAI>();
                if (battleAi != null) battleAi.ResetForMatch();
            }

            if (finalDuelController != null)
            {
                finalDuelController.ResetDuel();
            }

            if (classicScoreSource != null && classicScoreSource.Scoreboard != null)
            {
                classicScoreSource.Scoreboard.Reset();
            }

            if (scoreManager != null)
            {
                scoreManager.ResetAll();
            }
        }

        private void SetupArena()
        {
            ActiveInstance = this;
            RetireClothAndDripGameplay();

            hitResolver = gameObject.AddComponent<ColorHitResolver>();
            hitResolver.Configure(FindAnyObjectByType<FestivalVfxPool>());
            hitResolver.OnHitResolved += HandleHitResolved;

            classicScoreSource = FindAnyObjectByType<ScoreDebugHud>();
            scoreManager = FindAnyObjectByType<ScoreManager>();

            // Configure local human player.
            ThirdPersonMotor motor = FindAnyObjectByType<ThirdPersonMotor>();
            if (motor != null)
            {
                playerSaturation = EnsureCompetitorComponents(motor.gameObject, "You", RangColor.Magenta, true);
                RegisterCompetitor(playerSaturation);

                // Install single authoritative combat input router on player.
                CombatInputRouter router = motor.GetComponent<CombatInputRouter>();
                if (router == null)
                {
                    router = motor.gameObject.AddComponent<CombatInputRouter>();
                }
                router.Configure(
                    motor.GetComponent<PlayerInputReader>(),
                    motor.GetComponent<WaterWeaponBehavior>(),
                    motor.GetComponent<WeaponInventorySelector>(),
                    motor.GetComponent<ColourWeaponController>(),
                    motor.GetComponent<ToolController>(),
                    playerSaturation);
            }

            // Configure existing Courtyard AI bots.
            BotBrain[] existingBots = FindObjectsByType<BotBrain>();
            BotBrain templateBot = null;
            for (int i = 0; i < existingBots.Length; i++)
            {
                BotBrain bot = existingBots[i];
                if (bot == null) continue;
                if (templateBot == null) templateBot = bot;

                string id = bot.name.Replace("Bot_", string.Empty);
                RangColor col = bot.Personality != null ? bot.Personality.BotColor : RangColor.Yellow;
                ColorSaturationController sat = EnsureCompetitorComponents(bot.gameObject, id, col, false);
                RegisterCompetitor(sat);
            }

            // Spawn additional AI opponents so total active competitors = 12 (1 player + 11 AI).
            SpawnAdditionalBots(templateBot);

            // Retarget all 11 AI opponents with distinct personalities & install Final Rang Duel.
            UpdateAllBotTargets();

            finalDuelController = gameObject.AddComponent<FinalRangDuelController>();
            finalDuelController.Configure(competitors, FindAnyObjectByType<AudioManager>(), 90f);
            finalDuelController.OnFinalDuelEnded -= HandleFinalDuelEnded;
            finalDuelController.OnFinalDuelEnded += HandleFinalDuelEnded;
        }

        private void HandleFinalDuelEnded(string duelWinnerId, bool timedOut)
        {
            if (matchEnded) return;
            matchEnded = true;
            winnerId = duelWinnerId;
            OnBattleEnded?.Invoke(winnerId, playerSaturation != null && winnerId == playerSaturation.CompetitorId);
        }

        private void SpawnAdditionalBots(BotBrain templateBot)
        {
            if (templateBot == null)
            {
                return;
            }

            int needed = Mathf.Max(0, TotalCompetitors - competitors.Count);
            Transform botsParent = templateBot.transform.parent;

            bool isNewNeighbourhood = GameObject.Find(HoliArenaLayout.RootObjectName) != null;
            int spawnOffsetIndex = 0;

            for (int i = 0; i < needed && i < ExtraBotNames.Length; i++)
            {
                string botName = ExtraBotNames[i];
                RangColor color = ExtraBotColors[i];
                Vector3 desiredPos = isNewNeighbourhood
                    ? HoliArenaLayout.SpawnPoints[(4 + spawnOffsetIndex) % HoliArenaLayout.SpawnPoints.Length]
                    : ExtraSpawnOffsets[i % ExtraSpawnOffsets.Length];
                spawnOffsetIndex++;
                if (NavMesh.SamplePosition(desiredPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                {
                    desiredPos = hit.position;
                }

                GameObject clone = Instantiate(templateBot.gameObject, desiredPos, Quaternion.identity, botsParent);
                clone.name = "Bot_" + botName;

                // Strip any cloned Synty rig child so each opponent gets its own distinct prefab & atlas.
                Transform clonedSynty = clone.transform.Find("SyntyHumanoidVisual");
                if (clonedSynty != null)
                {
                    clonedSynty.SetParent(null);
                    Destroy(clonedSynty.gameObject);
                }
                Transform clonedRounded = clone.transform.Find("RoundedFigure");
                if (clonedRounded != null)
                {
                    clonedRounded.gameObject.SetActive(true);
                }
                Transform clonedVisor = clone.transform.Find("Visor_Visual");
                if (clonedVisor != null) clonedVisor.gameObject.SetActive(false);
                Transform clonedShells = clone.transform.Find("KurtaShells");
                if (clonedShells != null) clonedShells.gameObject.SetActive(false);

                NavMeshAgent agent = clone.GetComponent<NavMeshAgent>();
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.Warp(desiredPos);
                }

                ColorSaturationController sat = EnsureCompetitorComponents(clone, botName, color, false);
                ColorCoverageRenderer cov = clone.GetComponent<ColorCoverageRenderer>();
                if (cov != null) cov.ResetAllCoverage();
                sat.ResetSaturation();
                RegisterCompetitor(sat);
            }
        }

        private void UpdateAllBotTargets()
        {
            bool isNewNeighbourhood = GameObject.Find(HoliArenaLayout.RootObjectName) != null;
            GameObject wellObj = GameObject.Find("CentralWell");
            Transform wellTransform = wellObj != null ? wellObj.transform : null;

            Vector3[] activeCoverPoints = isNewNeighbourhood ? HoliArenaLayout.CoverPoints : ArenaCoverPoints;
            Vector3[] activeRefills = isNewNeighbourhood ? HoliArenaLayout.RefillStationPositions : null;
            float patrolRadius = isNewNeighbourhood ? 36f : 11.5f;

            // Reposition the three existing scene bots neatly on the 100m map if active.
            int existingSlot = 1;
            int personalityIndex = 0;
            for (int i = 0; i < competitors.Count; i++)
            {
                ColorSaturationController sat = competitors[i];
                if (sat == null || sat == playerSaturation) continue;

                if (isNewNeighbourhood && existingSlot <= 3)
                {
                    Vector3 spawn = HoliArenaLayout.SpawnPoints[existingSlot];
                    if (NavMesh.SamplePosition(spawn, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                    {
                        spawn = hit.position;
                    }
                    NavMeshAgent navAgent = sat.GetComponent<NavMeshAgent>();
                    if (navAgent != null && navAgent.isOnNavMesh) navAgent.Warp(spawn);
                    else sat.transform.position = spawn;
                    existingSlot++;
                }

                // Disable legacy cloth-era BotBrain so only the fair HoliBattleAI drives each opponent.
                BotBrain oldBrain = sat.GetComponent<BotBrain>();
                if (oldBrain != null)
                {
                    oldBrain.enabled = false;
                }

                HoliBattleAI battleAi = sat.GetComponent<HoliBattleAI>();
                if (battleAi == null)
                {
                    battleAi = sat.gameObject.AddComponent<HoliBattleAI>();
                }

                battleAi.enabled = true;
                BattleAIPersonalityType pType = ElevenPersonalities[personalityIndex % ElevenPersonalities.Length];
                personalityIndex++;
                battleAi.Configure(pType, aiDifficulty, competitors, wellTransform, activeCoverPoints);
                if (activeRefills != null)
                {
                    battleAi.ConfigureArenaNavigation(activeRefills, patrolRadius);
                }
            }

            int onNavCount = 0;
            for (int i = 0; i < competitors.Count; i++)
            {
                if (competitors[i] == null || competitors[i] == playerSaturation) continue;
                NavMeshAgent na = competitors[i].GetComponent<NavMeshAgent>();
                if (na != null && na.isOnNavMesh) onNavCount++;
            }
            Debug.Log($"[HoliBattlegrounds] Configured {personalityIndex} active AI opponents ({onNavCount} on NavMesh, 100mMap={isNewNeighbourhood}).");
        }

        private static ColorSaturationController EnsureCompetitorComponents(
            GameObject go,
            string id,
            RangColor color,
            bool isLocalPlayer)
        {
            ColorBody body = go.GetComponent<ColorBody>();
            if (body == null)
            {
                body = go.AddComponent<ColorBody>();
            }

            ColorCoverageRenderer coverage = go.GetComponent<ColorCoverageRenderer>();
            if (coverage == null)
            {
                coverage = go.AddComponent<ColorCoverageRenderer>();
            }

            ColorSaturationController sat = go.GetComponent<ColorSaturationController>();
            if (sat == null)
            {
                sat = go.AddComponent<ColorSaturationController>();
            }
            sat.Configure(id, color, -1, ColorSaturationController.DefaultMaxSaturation);

            // Ensure cloned AI weapons carry THIS competitor's unique ID and festival colour (prevents SelfHit/cooldown sharing!).
            PichkariTool pichkariTool = go.GetComponent<PichkariTool>();
            if (pichkariTool != null) pichkariTool.SetOwner(id, color);
            GulalPouchThrower pouchThrower = go.GetComponent<GulalPouchThrower>();
            if (pouchThrower != null) pouchThrower.SetOwner(id, color);
            WaterBalloonTool balloonTool = go.GetComponent<WaterBalloonTool>();
            if (balloonTool != null) balloonTool.SetOwner(id, color);

            ColorEliminationController elim = go.GetComponent<ColorEliminationController>();
            if (elim == null)
            {
                elim = go.AddComponent<ColorEliminationController>();
            }
            Transform syntyVis = go.transform.Find("SyntyHumanoidVisual");
            Transform rf = go.transform.Find("RoundedFigure");
            elim.Configure(
                isLocalPlayer,
                sat,
                go.GetComponent<ProceduralCharacterAnimator>(),
                syntyVis != null ? syntyVis : (rf != null ? rf : go.transform));

            // Attach 18-state HumanoidAnimationBridge & apply distinct CompetitorVisualRoster profile.
            HumanoidAnimationBridge animBridge = go.GetComponent<HumanoidAnimationBridge>();
            if (animBridge == null)
            {
                animBridge = go.AddComponent<HumanoidAnimationBridge>();
            }
            Animator anim = go.GetComponentInChildren<Animator>(true);
            Transform rightHand = go.transform.Find("RoundedFigure/RightArm/RightHand");
            animBridge.Configure(
                anim,
                go.GetComponent<ProceduralCharacterAnimator>(),
                go.GetComponent<ThirdPersonMotor>(),
                rightHand != null ? rightHand : (anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.RightHand) : null));

            CharacterVisualProfile profile = CompetitorVisualRoster.FindById(id);
            if (profile != null)
            {
                if (rf != null)
                {
                    rf.localScale = profile.SilhouetteScale;
                }

                NavMeshAgent agent = go.GetComponent<NavMeshAgent>();
                if (agent != null && !isLocalPlayer)
                {
                    agent.speed *= profile.MoveSpeedMultiplier;
                }

                Transform headband = go.transform.Find("RoundedFigure/Head/ID_Headband");
                if (headband != null)
                {
                    Renderer bandRenderer = headband.GetComponent<Renderer>();
                    if (bandRenderer != null)
                    {
                        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
                        bandRenderer.GetPropertyBlock(mpb);
                        mpb.SetColor("_BaseColor", profile.HeadbandTint);
                        mpb.SetColor("_Color", profile.HeadbandTint);
                        bandRenderer.SetPropertyBlock(mpb);
                    }
                }
            }

            if (ExternalRigSwapHandler != null)
            {
                ExternalRigSwapHandler.Invoke(go, id);
            }

            // Runtime safety pass: ensure legacy visor bar / pink waist shell never stay visible over a Synty rig.
            if (go.transform.Find("SyntyHumanoidVisual") != null)
            {
                HideLegacyShellsRuntime(go);
            }

            return sat;
        }

        private static void HideLegacyShellsRuntime(GameObject root)
        {
            Transform[] children = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                Transform t = children[i];
                if (t == null || t == root.transform) continue;
                string n = t.name;
                if (n == "Visor_Visual" || n == "KurtaShells" || n == "HeadBand" || n == "ID_Headband" || n == "RoundedFigure")
                {
                    t.gameObject.SetActive(false);
                }
            }
        }

        private void RegisterCompetitor(ColorSaturationController sat)
        {
            if (sat == null || competitors.Contains(sat))
            {
                return;
            }

            sat.OnEliminated -= HandleCompetitorEliminated;
            sat.OnEliminated += HandleCompetitorEliminated;
            competitors.Add(sat);
            spawnPositions.Add(sat.transform.position);
            spawnRotations.Add(sat.transform.rotation);
        }

        private void HandleHitResolved(ColorHitResult result)
        {
            if (!result.WasApplied || classicScoreSource == null || classicScoreSource.Scoreboard == null)
            {
                return;
            }

            classicScoreSource.Scoreboard.RecordEvent(new HitEvent(
                HitKind.DirectHit,
                result.AttackerId,
                string.Empty,
                result.TargetId,
                result.HitZone.ToString(),
                0,
                Mathf.Max(1f, result.AppliedSaturation * 0.25f),
                0,
                Time.time));
        }

        private void HandleCompetitorEliminated(ColorSaturationController eliminated, string attackerId)
        {
            if (eliminated == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(attackerId))
            {
                eliminationsByAttacker.TryGetValue(attackerId, out int count);
                eliminationsByAttacker[attackerId] = count + 1;
                if (scoreManager != null)
                {
                    scoreManager.RecordConfirmedTag(attackerId, false);
                }
            }

            int remaining = CountActiveCompetitors();
            OnCompetitorEliminated?.Invoke(eliminated.CompetitorId, attackerId ?? string.Empty, remaining);

            if (matchEnded)
            {
                return;
            }

            if (eliminated == playerSaturation)
            {
                matchEnded = true;
                winnerId = FindTopRemainingCompetitor(eliminated.CompetitorId);
                OnBattleEnded?.Invoke(winnerId, false);
                return;
            }

            if (remaining <= 1)
            {
                matchEnded = true;
                winnerId = FindTopRemainingCompetitor(string.Empty);
                OnBattleEnded?.Invoke(winnerId, playerSaturation != null && winnerId == playerSaturation.CompetitorId);
            }
        }

        private string FindTopRemainingCompetitor(string excludeId)
        {
            for (int i = 0; i < competitors.Count; i++)
            {
                ColorSaturationController sat = competitors[i];
                if (sat != null && !sat.IsEliminated && sat.CompetitorId != excludeId)
                {
                    return sat.CompetitorId;
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Disables all cloth-painting, balcony pigment, drip-chain, and guided-first-drip
        /// gameplay objects so the arena is purely about characters colouring characters.
        /// </summary>
        private static void RetireClothAndDripGameplay()
        {
            string[] retiredRoots =
            {
                "TestDummy",
                "QA_TestDummy_5m",
                "HangingCloths",
                "BalconyLipPigments",
                "DripSystem",
                "DripPool",
                "DripTelegraphPool",
                "DripGroundAnchors"
            };

            for (int i = 0; i < retiredRoots.Length; i++)
            {
                GameObject go = GameObject.Find(retiredRoots[i]);
                if (go != null)
                {
                    go.SetActive(false);
                }
            }

            GuidedFirstDrip[] guides = FindObjectsByType<GuidedFirstDrip>();
            for (int i = 0; i < guides.Length; i++)
            {
                if (guides[i] != null) guides[i].enabled = false;
            }

            DripToastBridge[] dripToasts = FindObjectsByType<DripToastBridge>();
            for (int i = 0; i < dripToasts.Length; i++)
            {
                if (dripToasts[i] != null) dripToasts[i].enabled = false;
            }

            PigmentLayer[] layers = FindObjectsByType<PigmentLayer>();
            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i] != null) layers[i].gameObject.SetActive(false);
            }
        }
    }
}
