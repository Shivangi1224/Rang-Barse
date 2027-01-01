using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.AI;

namespace RangBarse.AI
{
    /// <summary>
    /// Intelligent, fair single-player Holi Battlegrounds AI opponent.
    /// Supports all 11 personalities, Easy/Normal/Hard scaling, valid LOS + smoke-occluded
    /// detection, equal AI-vs-AI and AI-vs-player targeting, real weapon resources &amp; cooldowns,
    /// cover evaluation, dodging, well refilling, weapon switching, hit reactions, retreat,
    /// and complete halt upon elimination at 100 saturation. Never targets cloths.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class HoliBattleAI : MonoBehaviour
    {
        [SerializeField] private BattleAIPersonalityType personalityType = BattleAIPersonalityType.BalancedCompetitor;
        [SerializeField] private AIDifficulty difficulty = AIDifficulty.Normal;
        [SerializeField] private LayerMask lineOfSightMask = ~0;
        [SerializeField] private float baseMoveSpeed = 4.9f;
        [SerializeField] private float sprintBonus = 1.28f;
        [SerializeField] private float searchRadius = 11.5f;

        private NavMeshAgent agent;
        private ColorSaturationController saturation;
        private ProceduralCharacterAnimator charAnimator;
        private GulalPouchThrower pouchThrower;
        private PichkariTool pichkariTool;
        private WaterBalloonTool waterBalloonTool;

        private readonly List<ColorSaturationController> competitors = new List<ColorSaturationController>(12);
        private readonly List<Vector3> coverPoints = new List<Vector3>(24);
        private readonly List<Vector3> refillPositions = new List<Vector3>(4);
        private Transform wellPoint;

        private BattleAIPersonalityProfile profile;
        private BattleAIState currentState = BattleAIState.Search;
        private AIWeaponChoice activeWeapon = AIWeaponChoice.GulalPouch;
        private ColorSaturationController currentTarget;
        private Vector3 lastKnownTargetPos;
        private Vector3 dodgeDestination;
        private Vector3 coverDestination;

        private float reactionTimer;
        private float attackCooldown;
        private float hitReactTimer;
        private float dodgeTimer;
        private float searchTimer;
        private float stuckTimer;
        private float smokeCooldown;
        private float lastSaturationSeen;
        private float navRetryTimer;
        private Vector3 lastProgressPos;
        private bool finalDuelBoost;
        private bool isInitialized;

        public BattleAIPersonalityType PersonalityType => personalityType;
        public AIDifficulty Difficulty => difficulty;
        public BattleAIState CurrentState => currentState;
        public AIWeaponChoice ActiveWeapon => activeWeapon;
        public ColorSaturationController CurrentTarget => currentTarget;
        public bool IsFinalDuelBoostActive => finalDuelBoost;
        public BattleAIPersonalityProfile Profile => profile;

        /// <summary>Configures this AI's personality, difficulty, competitors, well, and cover points.</summary>
        public void Configure(
            BattleAIPersonalityType type,
            AIDifficulty diff,
            IReadOnlyList<ColorSaturationController> allCompetitors,
            Transform refillWell,
            IReadOnlyList<Vector3> arenaCoverPoints)
        {
            personalityType = type;
            difficulty = diff;
            profile = BattleAIPersonalityProfile.For(type, diff);
            wellPoint = refillWell;

            competitors.Clear();
            if (allCompetitors != null)
            {
                for (int i = 0; i < allCompetitors.Count; i++)
                {
                    if (allCompetitors[i] != null && allCompetitors[i].gameObject != gameObject)
                    {
                        competitors.Add(allCompetitors[i]);
                    }
                }
            }

            coverPoints.Clear();
            if (arenaCoverPoints != null)
            {
                for (int i = 0; i < arenaCoverPoints.Count; i++)
                {
                    coverPoints.Add(arenaCoverPoints[i]);
                }
            }

            refillPositions.Clear();
            if (wellPoint != null)
            {
                refillPositions.Add(wellPoint.position);
            }

            CacheComponents();
            activeWeapon = profile.PrimaryWeapon == AIWeaponChoice.SmokeDeploy
                ? AIWeaponChoice.GulalPouch
                : profile.PrimaryWeapon;

            if (agent != null)
            {
                agent.enabled = true;
                agent.speed = baseMoveSpeed * profile.MoveSpeedMultiplier;
                if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 16f, NavMesh.AllAreas))
                {
                    agent.Warp(hit.position);
                }
                if (agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                }
            }

            if (saturation != null)
            {
                lastSaturationSeen = saturation.CurrentSaturation;
                saturation.OnSaturationChanged -= HandleSaturationChanged;
                saturation.OnSaturationChanged += HandleSaturationChanged;
                saturation.OnEliminated -= HandleEliminated;
                saturation.OnEliminated += HandleEliminated;
            }

            isInitialized = true;
            currentState = BattleAIState.Search;
            reactionTimer = 0f;
            attackCooldown = UnityEngine.Random.Range(0.4f, 1.1f); // Stagger initial shots fairly.
            lastProgressPos = transform.position;
        }

        /// <summary>Sets difficulty tier dynamically.</summary>
        public void SetDifficulty(AIDifficulty newDifficulty)
        {
            difficulty = newDifficulty;
            profile = BattleAIPersonalityProfile.For(personalityType, newDifficulty);
        }

        /// <summary>Increases AI tactical aggression during Final Rang Duel (no extra saturation resistance).</summary>
        public void SetFinalDuelAggression(bool active)
        {
            finalDuelBoost = active;
        }

        /// <summary>Resets runtime AI state cleanly for a rematch.</summary>
        public void ResetForMatch()
        {
            currentState = BattleAIState.Search;
            currentTarget = null;
            finalDuelBoost = false;
            reactionTimer = 0f;
            attackCooldown = UnityEngine.Random.Range(0.4f, 1.2f);
            hitReactTimer = 0f;
            dodgeTimer = 0f;
            smokeCooldown = 0f;
            stuckTimer = 0f;
            lastSaturationSeen = 0f;
            lastProgressPos = transform.position;
            activeWeapon = profile.PrimaryWeapon == AIWeaponChoice.SmokeDeploy
                ? AIWeaponChoice.GulalPouch
                : profile.PrimaryWeapon;
            StopPichkari();
        }

        /// <summary>
        /// Evaluates candidate targets equally (both human player and other AI opponents).
        /// Never biases specifically toward the human player.
        /// </summary>
        public ColorSaturationController SelectBestVisibleTarget()
        {
            ColorSaturationController best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < competitors.Count; i++)
            {
                ColorSaturationController candidate = competitors[i];
                if (candidate == null || candidate.IsEliminated || !candidate.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (!CanDetectTarget(candidate.transform))
                {
                    continue;
                }

                float dist = Vector3.Distance(transform.position, candidate.transform.position);
                float rangeScore = 1f - Mathf.Clamp01(dist / Mathf.Max(1f, profile.DetectionRange));
                float satScore = candidate.NormalizedSaturation * profile.OpportunistBias;
                float total = rangeScore * 1.15f + satScore;

                if (total > bestScore)
                {
                    bestScore = total;
                    best = candidate;
                }
            }

            return best;
        }

        /// <summary>Checks valid distance, vision cone, wall line-of-sight, and smoke occlusion.</summary>
        public bool CanDetectTarget(Transform targetTransform)
        {
            if (targetTransform == null) return false;

            Vector3 eyePos = transform.position + Vector3.up * 1.35f;
            Vector3 targetPos = targetTransform.position + Vector3.up * 1.15f;
            Vector3 flatDiff = targetTransform.position - transform.position;
            flatDiff.y = 0f;
            float dist = flatDiff.magnitude;

            float effectiveRange = profile.DetectionRange;
            WearableEquipmentController wearables = targetTransform.GetComponent<WearableEquipmentController>();
            if (wearables != null)
            {
                effectiveRange = wearables.GetEffectiveAiSightRange(effectiveRange);
            }

            if (dist > effectiveRange) return false;

            // Close proximity sense (hearing footsteps within 3.8m).
            if (dist > 3.8f)
            {
                float angle = Vector3.Angle(transform.forward, flatDiff.normalized);
                if (angle > profile.SightHalfAngleDegrees)
                {
                    return false;
                }
            }

            if (SmokeVisibilityVolume.IsLineOfSightObscured(eyePos, targetPos))
            {
                return false;
            }

            return HasClearLineOfSight(eyePos, targetPos, targetTransform);
        }

        /// <summary>Returns true when no solid wall blocks the ray between origin and target.</summary>
        public bool HasClearLineOfSight(Vector3 eyePos, Vector3 targetPos, Transform targetRoot)
        {
            if (!Physics.Linecast(eyePos, targetPos, out RaycastHit hit, lineOfSightMask, QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            if (hit.collider.transform.IsChildOf(transform)) return true;
            return targetRoot != null && hit.collider.transform.IsChildOf(targetRoot);
        }

        /// <summary>Chooses the best available weapon based on distance and real ammo/resources.</summary>
        public AIWeaponChoice ChooseWeaponForRange(float distance)
        {
            bool hasPichkari = pichkariTool != null && pichkariTool.TankRemaining > 0.2f;
            bool hasBalloon = waterBalloonTool != null && waterBalloonTool.BalloonsCarried > 0;

            if (profile.UsesSmokeTactics && smokeCooldown <= 0f && saturation != null && saturation.CurrentSaturation >= 35f)
            {
                return AIWeaponChoice.SmokeDeploy;
            }

            if (distance >= 11.0f && hasBalloon)
            {
                return AIWeaponChoice.WaterBalloon;
            }

            if (profile.PrimaryWeapon == AIWeaponChoice.WaterStream && hasPichkari)
            {
                return AIWeaponChoice.WaterStream;
            }

            if (profile.PrimaryWeapon == AIWeaponChoice.WaterBalloon && hasBalloon)
            {
                return AIWeaponChoice.WaterBalloon;
            }

            if (profile.SecondaryWeapon == AIWeaponChoice.WaterStream && hasPichkari && distance <= 15f)
            {
                return AIWeaponChoice.WaterStream;
            }

            if (profile.SecondaryWeapon == AIWeaponChoice.WaterBalloon && hasBalloon)
            {
                return AIWeaponChoice.WaterBalloon;
            }

            return AIWeaponChoice.GulalPouch;
        }

        private void Awake()
        {
            CacheComponents();
            profile = BattleAIPersonalityProfile.For(personalityType, difficulty);
        }

        private void OnDestroy()
        {
            if (saturation != null)
            {
                saturation.OnSaturationChanged -= HandleSaturationChanged;
                saturation.OnEliminated -= HandleEliminated;
            }
        }

        private void CacheComponents()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (saturation == null) saturation = GetComponent<ColorSaturationController>();
            if (charAnimator == null) charAnimator = GetComponent<ProceduralCharacterAnimator>();
            if (pouchThrower == null) pouchThrower = GetComponent<GulalPouchThrower>();
            if (pichkariTool == null) pichkariTool = GetComponent<PichkariTool>();
            if (waterBalloonTool == null) waterBalloonTool = GetComponent<WaterBalloonTool>();
        }

        private void Update()
        {
            if (!isInitialized || agent == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            if (!agent.enabled)
            {
                agent.enabled = true;
            }

            if (!agent.isOnNavMesh)
            {
                navRetryTimer -= dt;
                if (navRetryTimer <= 0f)
                {
                    navRetryTimer = 0.5f;
                    if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 20f, NavMesh.AllAreas))
                    {
                        agent.Warp(hit.position);
                    }
                }
                return;
            }

            if (saturation != null && saturation.IsEliminated)
            {
                EnterState(BattleAIState.Eliminated);
                StopPichkari();
                return;
            }

            if (attackCooldown > 0f) attackCooldown -= dt;
            if (smokeCooldown > 0f) smokeCooldown -= dt;

            // Hit reaction state.
            if (hitReactTimer > 0f)
            {
                hitReactTimer -= dt;
                EnterState(BattleAIState.ReactToHit);
                StopPichkari();
                if (dodgeTimer > 0f)
                {
                    SetDestination(dodgeDestination, true);
                }
                return;
            }

            // Dodge weave state.
            if (dodgeTimer > 0f)
            {
                dodgeTimer -= dt;
                EnterState(BattleAIState.Dodge);
                SetDestination(dodgeDestination, true);
                return;
            }

            // Refill when low on both water tank and balloons (routes to nearest station across the arena).
            if (NeedsWellRefill() && (refillPositions.Count > 0 || wellPoint != null))
            {
                EnterState(BattleAIState.Refill);
                StopPichkari();
                SetDestination(GetNearestRefillPosition(), false);
                return;
            }

            // Retreat to cover when saturation exceeds personality threshold.
            float effectiveRetreat = finalDuelBoost ? Mathf.Min(92f, profile.RetreatSaturationThreshold + 18f) : profile.RetreatSaturationThreshold;
            if (saturation != null && saturation.CurrentSaturation >= effectiveRetreat && coverPoints.Count > 0 && UnityEngine.Random.value < profile.CoverTendency)
            {
                EnterState(BattleAIState.TakeCover);
                StopPichkari();
                SetDestination(PickBestCoverPoint(), true);
                return;
            }

            // Fair target perception (AI vs AI and AI vs player equally).
            ColorSaturationController seen = SelectBestVisibleTarget();
            if (seen != null)
            {
                if (seen != currentTarget)
                {
                    currentTarget = seen;
                    reactionTimer = finalDuelBoost ? profile.ReactionTimeSeconds * 0.72f : profile.ReactionTimeSeconds;
                }
                lastKnownTargetPos = seen.transform.position;
            }
            else if (currentTarget != null && (currentTarget.IsEliminated || !currentTarget.gameObject.activeInHierarchy))
            {
                currentTarget = null;
            }

            CheckStuckRepath(dt);

            if (currentTarget == null)
            {
                StopPichkari();
                EnterState(BattleAIState.Search);
                UpdateSearch(dt);
                return;
            }

            bool hasLos = CanDetectTarget(currentTarget.transform);
            float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (!hasLos)
            {
                StopPichkari();
                EnterState(BattleAIState.Chase);
                SetDestination(lastKnownTargetPos, finalDuelBoost);
                if (Vector3.Distance(transform.position, lastKnownTargetPos) < 1.6f)
                {
                    currentTarget = null;
                }
                return;
            }

            // Combat engagement with valid LOS.
            EnterState(BattleAIState.Combat);
            MoveTactically(currentTarget.transform.position, dist);
            FaceTarget(currentTarget.transform.position);

            if (reactionTimer > 0f)
            {
                reactionTimer -= dt;
                return;
            }

            AIWeaponChoice chosen = ChooseWeaponForRange(dist);
            if (chosen != activeWeapon)
            {
                activeWeapon = chosen;
                if (charAnimator != null) charAnimator.TriggerPose(CharacterActionPose.Equip, 0.22f);
            }

            ExecuteAttack(currentTarget, dist, dt);
        }

        private void ExecuteAttack(ColorSaturationController target, float dist, float dt)
        {
            if (target == null) return;

            if (activeWeapon == AIWeaponChoice.SmokeDeploy)
            {
                smokeCooldown = 14f;
                ColourWeaponEffects fx = FindAnyObjectByType<ColourWeaponEffects>();
                if (fx != null)
                {
                    fx.SpawnSmokeVolume(transform.position + transform.forward * 2.5f, 3.8f, 6.0f, RangColorPalette.ToUnityColor(saturation != null ? saturation.CompetitorColor : RangColor.Blue));
                }
                activeWeapon = AIWeaponChoice.GulalPouch;
                return;
            }

            if (attackCooldown > 0f) return;

            // Aim for torso (respecting No-Water-on-Face rule!).
            Vector3 aimPoint = ApplyAimError(target.transform.position + Vector3.up * 1.12f, dist);
            float cdMult = finalDuelBoost ? profile.AttackCooldownMultiplier * 0.78f : profile.AttackCooldownMultiplier;

            switch (activeWeapon)
            {
                case AIWeaponChoice.WaterStream:
                    if (pichkariTool != null && pichkariTool.TankRemaining > 0.1f)
                    {
                        pichkariTool.SprayAtPoint(aimPoint, dt);
                        attackCooldown = 0.22f * cdMult;
                        if (charAnimator != null) charAnimator.TriggerPose(CharacterActionPose.Shoot, 0.18f);
                    }
                    else
                    {
                        StopPichkari();
                        activeWeapon = AIWeaponChoice.GulalPouch;
                    }
                    break;

                case AIWeaponChoice.WaterBalloon:
                    StopPichkari();
                    if (waterBalloonTool != null && waterBalloonTool.BalloonsCarried > 0)
                    {
                        if (waterBalloonTool.TryThrowAtPoint(aimPoint))
                        {
                            attackCooldown = 1.45f * cdMult;
                            if (charAnimator != null) charAnimator.TriggerPose(CharacterActionPose.Throw, 0.30f);
                        }
                    }
                    else
                    {
                        activeWeapon = AIWeaponChoice.GulalPouch;
                    }
                    break;

                default:
                    StopPichkari();
                    if (pouchThrower != null && pouchThrower.TryThrowAtPoint(aimPoint))
                    {
                        attackCooldown = 0.85f * cdMult;
                        if (charAnimator != null) charAnimator.TriggerPose(CharacterActionPose.Throw, 0.26f);
                    }
                    break;
            }
        }

        private void MoveTactically(Vector3 targetPos, float dist)
        {
            Vector3 away = transform.position - targetPos;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = transform.right;
            away.Normalize();

            if (dist < profile.MinSafeRange)
            {
                SetDestination(transform.position + away * 4.5f, true);
            }
            else if (dist > profile.PreferredRange + 2.0f)
            {
                SetDestination(targetPos, finalDuelBoost);
            }
            else
            {
                // Personality-driven flanking / strafing.
                Vector3 side = Vector3.Cross(Vector3.up, away) * (profile.FlankBias >= 0.5f ? 1f : -1f);
                SetDestination(transform.position + side * 3.2f, false);
            }
        }

        private void UpdateSearch(float dt)
        {
            searchTimer -= dt;
            if (searchTimer <= 0f || !agent.hasPath || agent.remainingDistance < 1.8f)
            {
                searchTimer = UnityEngine.Random.Range(2.0f, 3.8f);
                // Bias 60% of patrol points toward the lively central Festival Square/streets so all 11 AI keep meeting & fighting.
                float r = UnityEngine.Random.value < 0.6f ? Mathf.Min(18f, searchRadius) : searchRadius;
                Vector3 randomPt = new Vector3(
                    UnityEngine.Random.Range(-r, r),
                    0f,
                    UnityEngine.Random.Range(-r, r));
                SetDestination(randomPt, false);
            }
        }

        private Vector3 PickBestCoverPoint()
        {
            Vector3 threatPos = currentTarget != null ? currentTarget.transform.position : Vector3.zero;
            Vector3 best = coverPoints[0];
            float bestScore = float.MinValue;
            for (int i = 0; i < coverPoints.Count; i++)
            {
                Vector3 p = coverPoints[i];
                float distToThreat = Vector3.Distance(p, threatPos);
                float distToMe = Vector3.Distance(p, transform.position);
                float score = distToThreat - distToMe * 0.5f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = p;
                }
            }
            coverDestination = best;
            return best;
        }

        /// <summary>Registers multiple water refill stations and expands patrol radius for larger arenas.</summary>
        public void ConfigureArenaNavigation(IReadOnlyList<Vector3> waterRefillStations, float patrolRadius)
        {
            refillPositions.Clear();
            if (waterRefillStations != null)
            {
                for (int i = 0; i < waterRefillStations.Count; i++)
                {
                    refillPositions.Add(waterRefillStations[i]);
                }
            }

            if (patrolRadius > 5f)
            {
                searchRadius = patrolRadius;
            }
        }

        private Vector3 GetNearestRefillPosition()
        {
            if (refillPositions.Count > 0)
            {
                Vector3 best = refillPositions[0];
                float bestDistSq = (transform.position - best).sqrMagnitude;
                for (int i = 1; i < refillPositions.Count; i++)
                {
                    float dSq = (transform.position - refillPositions[i]).sqrMagnitude;
                    if (dSq < bestDistSq)
                    {
                        bestDistSq = dSq;
                        best = refillPositions[i];
                    }
                }
                return best;
            }
            return wellPoint != null ? wellPoint.position : transform.position;
        }

        private bool NeedsWellRefill()
        {
            bool lowWater = pichkariTool != null && pichkariTool.TankNormalized <= 0.18f;
            bool outBalloons = waterBalloonTool != null && waterBalloonTool.BalloonsCarried <= 0;
            return lowWater && outBalloons;
        }

        private void CheckStuckRepath(float dt)
        {
            if (agent.isStopped || !agent.hasPath)
            {
                stuckTimer = 0f;
                lastProgressPos = transform.position;
                return;
            }

            if (Vector3.Distance(transform.position, lastProgressPos) >= 0.3f)
            {
                lastProgressPos = transform.position;
                stuckTimer = 0f;
                return;
            }

            stuckTimer += dt;
            if (stuckTimer >= 2.0f)
            {
                stuckTimer = 0f;
                agent.ResetPath();
                searchTimer = 0f;
            }
        }

        private void SetDestination(Vector3 worldPos, bool sprint)
        {
            if (agent == null || !agent.isOnNavMesh) return;
            agent.isStopped = false;
            agent.speed = baseMoveSpeed * profile.MoveSpeedMultiplier * (sprint ? sprintBonus : 1f);
            if (NavMesh.SamplePosition(worldPos, out NavMeshHit hit, 12.0f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }

        private void FaceTarget(Vector3 worldPos)
        {
            Vector3 look = worldPos - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look.normalized), Time.deltaTime * 8.5f);
            }
        }

        private Vector3 ApplyAimError(Vector3 exactTarget, float dist)
        {
            float spread = Mathf.Tan(profile.AimErrorDegrees * Mathf.Deg2Rad) * dist;
            Vector2 jitter = UnityEngine.Random.insideUnitCircle * spread;
            return exactTarget + new Vector3(jitter.x, jitter.y * 0.45f, jitter.x * 0.35f);
        }

        private void StopPichkari()
        {
            if (pichkariTool != null && pichkariTool.IsSpraying)
            {
                pichkariTool.StopSpraying();
            }
        }

        private void EnterState(BattleAIState next)
        {
            currentState = next;
        }

        private void HandleSaturationChanged(ColorSaturationController ctrl, float current, float max)
        {
            if (current <= lastSaturationSeen + 0.01f || ctrl.IsEliminated)
            {
                lastSaturationSeen = current;
                return;
            }

            lastSaturationSeen = current;
            hitReactTimer = 0.22f;
            if (charAnimator != null)
            {
                charAnimator.TriggerPose(CharacterActionPose.Interact, 0.22f);
            }

            if (UnityEngine.Random.value < profile.DodgeChance)
            {
                float sign = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                dodgeDestination = transform.position + transform.right * (sign * 3.8f);
                dodgeTimer = 0.45f;
            }
        }

        private void HandleEliminated(ColorSaturationController ctrl, string attackerId)
        {
            EnterState(BattleAIState.Eliminated);
            StopPichkari();
            currentTarget = null;
            if (agent != null && agent.isOnNavMesh)
            {
                agent.ResetPath();
                agent.isStopped = true;
            }
        }
    }
}
