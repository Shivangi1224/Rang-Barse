using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.AI;

namespace RangBarse.AI
{
    /// <summary>
    /// Shared NavMesh-driven state machine for all three courtyard bots (Cousin, Mira, Uncle).
    /// Drives the exact same tool components and cooldowns as the player.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class BotBrain : MonoBehaviour
    {
        [SerializeField] private BotPersonality personality;
        [SerializeField] private GameTuning tuning;
        [SerializeField] private MatchPhaseProvider phaseProvider;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform wellPoint;
        [SerializeField] private PigmentLayer[] cloths;
        [SerializeField] private Transform[] balconyVantagePoints;
        [SerializeField] private Transform[] potentialTargets;

        [Header("Shared Player Tool Components")]
        [SerializeField] private GulalPouchThrower pouchThrower;
        [SerializeField] private PichkariTool pichkariTool;
        [SerializeField] private WaterBalloonTool waterBalloonTool;
        [SerializeField] private BucketDumpTool bucketDumpTool;

        private NavMeshAgent agent;
        private BotState currentState = BotState.Roam;
        private Transform currentTarget;
        private PigmentLayer targetCloth;
        private Transform targetBalconyPoint;

        private float chaseElapsed;
        private float stuckTimer;
        private float telegraphDetectTimer;
        private float danceTimer;
        private float roamTimer;
        private float sprayBurstTimer;
        private Vector3 lastProgressPosition;
        private Vector3 evadeDestination;
        private Vector3 visualBaseLocalPos;
        private Quaternion visualBaseLocalRot;

        public BotState CurrentState => currentState;
        public BotPersonality Personality => personality;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (visualRoot != null)
            {
                visualBaseLocalPos = visualRoot.localPosition;
                visualBaseLocalRot = visualRoot.localRotation;
            }

            if (personality != null && agent != null)
            {
                agent.speed = personality.MoveSpeed;
            }

            lastProgressPosition = transform.position;

            // Bots drive tools directly via TryThrowAtPoint / SprayAtPoint / TryStartWindup.
            if (pouchThrower != null) pouchThrower.SetToolActive(false);
            if (pichkariTool != null) pichkariTool.SetToolActive(false);
            if (waterBalloonTool != null) waterBalloonTool.SetToolActive(false);
            if (bucketDumpTool != null) bucketDumpTool.SetToolActive(false);
        }

        /// <summary>
        /// Reconfigures this bot for Holi Battlegrounds so it targets active competitors only
        /// (never hanging cloths or environmental surfaces).
        /// </summary>
        public void ConfigureBattleTargets(Transform[] competitorTargets)
        {
            potentialTargets = competitorTargets;
            cloths = null;
            targetCloth = null;
            currentTarget = null;
            chaseElapsed = 0f;
        }

        /// <summary>
        /// Triggers a small hop-and-spin celebration dance after a good hit.
        /// </summary>
        public void NotifyGoodHit()
        {
            if (currentState == BotState.EvadeTelegraph || personality == null)
            {
                return;
            }

            EnterState(BotState.Dance);
            danceTimer = personality.DanceDuration;
        }

        /// <summary>
        /// Assigns scene references in code for setup scripts.
        /// </summary>
        public void ConfigureReferences(
            BotPersonality botPersonality,
            GameTuning gameTuning,
            MatchPhaseProvider matchPhase,
            Transform meshVisualRoot,
            Transform well,
            PigmentLayer[] clothLayers,
            Transform[] balconyPoints,
            Transform[] targets,
            GulalPouchThrower pouch,
            PichkariTool pichkari,
            WaterBalloonTool balloons,
            BucketDumpTool bucket)
        {
            personality = botPersonality;
            tuning = gameTuning;
            phaseProvider = matchPhase;
            visualRoot = meshVisualRoot;
            wellPoint = well;
            cloths = clothLayers;
            balconyVantagePoints = balconyPoints;
            potentialTargets = targets;
            pouchThrower = pouch;
            pichkariTool = pichkari;
            waterBalloonTool = balloons;
            bucketDumpTool = bucket;
        }

        private void Update()
        {
            if (personality == null || agent == null || !agent.isOnNavMesh)
            {
                return;
            }

            float dt = Time.deltaTime;

            // Priority 1: Dance animation finishes cleanly.
            if (currentState == BotState.Dance)
            {
                UpdateDance(dt);
                return;
            }

            // Priority 2: Check for incoming landing telegraph discs (0.3 s reaction delay).
            if (CheckTelegraphEvasion(dt))
            {
                UpdateEvadeTelegraph();
                return;
            }

            // Track stuck progress across all movement states (repath after 2 s without progress).
            CheckStuckAndRepath(dt);

            MatchPhase phase = phaseProvider != null ? phaseProvider.CurrentPhase : MatchPhase.Water;

            // Priority 3: Refill at the well when low on water or balloons (outside Dust phase).
            if (phase != MatchPhase.Dust && NeedsWellRefill())
            {
                EnterState(BotState.RefillAtWell);
                UpdateRefillAtWell();
                return;
            }

            // Dust phase: all bots dust targets and cloths with pouches only.
            if (phase == MatchPhase.Dust)
            {
                UpdateDustPhase(dt);
                return;
            }

            // Water & Festival phases: personality-driven behavior.
            switch (personality.Role)
            {
                case BotRole.BalloonKiter:
                    UpdateCousin(dt);
                    break;
                case BotRole.ClothWaker:
                    UpdateMira(dt);
                    break;
                case BotRole.BalconyBucket:
                    UpdateUncle(phase, dt);
                    break;
                default:
                    UpdateRoam(dt);
                    break;
            }
        }

        private void UpdateDustPhase(float dt)
        {
            StopPichkari();

            if (currentTarget == null || chaseElapsed >= personality.MaxChaseSeconds)
            {
                PickNewTarget();
            }

            if (currentTarget != null)
            {
                chaseElapsed += dt;
                EnterState(BotState.ChaseTarget);
                MoveToWithSpacing(currentTarget.position, personality.PreferredRange, personality.MinSafeRange);
                FaceTarget(currentTarget.position);

                Vector3 aim = ApplyAimError(currentTarget.position + Vector3.up * 1.15f);
                if (pouchThrower != null && pouchThrower.TryThrowAtPoint(aim))
                {
                    if (Random.value < 0.25f)
                    {
                        NotifyGoodHit();
                    }
                }
            }
            else
            {
                UpdateRoam(dt);
            }
        }

        private void UpdateCousin(float dt)
        {
            StopPichkari();

            if (currentTarget == null || chaseElapsed >= personality.MaxChaseSeconds)
            {
                PickNewTarget();
            }

            if (currentTarget == null)
            {
                UpdateRoam(dt);
                return;
            }

            chaseElapsed += dt;
            EnterState(BotState.ChaseTarget);

            float dist = Vector3.Distance(transform.position, currentTarget.position);
            MoveToWithSpacing(currentTarget.position, personality.PreferredRange, personality.MinSafeRange);
            FaceTarget(currentTarget.position);

            if (dist <= personality.PreferredRange + 4.5f)
            {
                Vector3 aim = ApplyAimError(currentTarget.position + Vector3.up * 1.0f);
                if (waterBalloonTool != null && waterBalloonTool.BalloonsCarried > 0)
                {
                    if (waterBalloonTool.TryThrowAtPoint(aim))
                    {
                        if (Random.value < 0.2f)
                        {
                            NotifyGoodHit();
                        }
                    }
                }
                else if (pouchThrower != null)
                {
                    pouchThrower.TryThrowAtPoint(aim);
                }
            }
        }

        private void UpdateMira(float dt)
        {
            // Retired cloth-dusting behaviour: in Holi Battlegrounds all AI opponents
            // actively colour other competitors instead of hanging cloths.
            if (currentTarget == null || chaseElapsed >= personality.MaxChaseSeconds || !IsTargetActive(currentTarget))
            {
                PickNewTarget();
            }

            if (currentTarget == null)
            {
                StopPichkari();
                UpdateRoam(dt);
                return;
            }

            chaseElapsed += dt;
            EnterState(BotState.ChaseTarget);
            MoveToWithSpacing(currentTarget.position, personality.PreferredRange, personality.MinSafeRange);
            FaceTarget(currentTarget.position);

            float dist = Vector3.Distance(transform.position, currentTarget.position);
            if (dist <= 13.5f && pichkariTool != null && pichkariTool.TankRemaining > 0.2f)
            {
                pichkariTool.SprayAtPoint(ApplyAimError(currentTarget.position + Vector3.up * 1.1f), dt);
            }
            else
            {
                StopPichkari();
                if (pouchThrower != null)
                {
                    pouchThrower.TryThrowAtPoint(ApplyAimError(currentTarget.position + Vector3.up * 1.1f));
                }
            }
        }

        private void UpdateUncle(MatchPhase phase, float dt)
        {
            if (phase == MatchPhase.Festival && balconyVantagePoints != null && balconyVantagePoints.Length > 0 && bucketDumpTool != null)
            {
                StopPichkari();
                EnterState(BotState.BalconyBucket);
                bucketDumpTool.SetToolActive(true);

                if (targetBalconyPoint == null)
                {
                    targetBalconyPoint = balconyVantagePoints[Random.Range(0, balconyVantagePoints.Length)];
                }

                SetAgentDestination(targetBalconyPoint.position);
                float distToVantage = Vector3.Distance(transform.position, targetBalconyPoint.position);

                if (distToVantage <= 2.2f && bucketDumpTool.CooldownRemaining <= 0f && !bucketDumpTool.IsWindingUp)
                {
                    // Face outward over the courtyard before dumping.
                    Vector3 courtyardDir = new Vector3(-transform.position.x, 0f, -transform.position.z);
                    if (courtyardDir.sqrMagnitude > 0.1f)
                    {
                        transform.rotation = Quaternion.LookRotation(courtyardDir.normalized);
                    }

                    if (bucketDumpTool.TryStartWindup())
                    {
                        if (Random.value < 0.35f)
                        {
                            NotifyGoodHit();
                        }
                    }
                }
                return;
            }

            if (bucketDumpTool != null)
            {
                bucketDumpTool.SetToolActive(false);
            }

            // Outside Festival, Uncle roams and uses pichkari / pouch.
            if (currentTarget == null || chaseElapsed >= personality.MaxChaseSeconds)
            {
                PickNewTarget();
            }

            if (currentTarget != null)
            {
                chaseElapsed += dt;
                EnterState(BotState.ChaseTarget);
                MoveToWithSpacing(currentTarget.position, 8.0f, 4.5f);
                FaceTarget(currentTarget.position);

                float dist = Vector3.Distance(transform.position, currentTarget.position);
                if (dist <= 13f && pichkariTool != null && pichkariTool.TankRemaining > 0.2f)
                {
                    pichkariTool.SprayAtPoint(ApplyAimError(currentTarget.position + Vector3.up * 1.1f), dt);
                }
                else
                {
                    StopPichkari();
                    if (pouchThrower != null)
                    {
                        pouchThrower.TryThrowAtPoint(ApplyAimError(currentTarget.position + Vector3.up * 1.1f));
                    }
                }
            }
            else
            {
                StopPichkari();
                UpdateRoam(dt);
            }
        }

        private void UpdateRefillAtWell()
        {
            StopPichkari();
            if (wellPoint == null)
            {
                EnterState(BotState.Roam);
                return;
            }

            SetAgentDestination(wellPoint.position);
        }

        private bool CheckTelegraphEvasion(float dt)
        {
            IReadOnlyList<DripTelegraph> telegraphs = DripTelegraph.ActiveTelegraphs;
            DripTelegraph threat = null;

            for (int i = 0; i < telegraphs.Count; i++)
            {
                DripTelegraph t = telegraphs[i];
                if (t == null || !t.IsActiveWarning)
                {
                    continue;
                }

                Vector3 diff = transform.position - t.transform.position;
                diff.y = 0f;
                float safeRadius = t.TargetRadius + 0.9f;
                if (diff.sqrMagnitude <= safeRadius * safeRadius)
                {
                    threat = t;
                    break;
                }
            }

            if (threat == null)
            {
                telegraphDetectTimer = 0f;
                if (currentState == BotState.EvadeTelegraph)
                {
                    EnterState(BotState.Roam);
                }
                return false;
            }

            telegraphDetectTimer += dt;
            if (telegraphDetectTimer < personality.TelegraphReactionDelay)
            {
                return false;
            }

            if (currentState != BotState.EvadeTelegraph)
            {
                EnterState(BotState.EvadeTelegraph);
                Vector3 away = transform.position - threat.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f)
                {
                    away = transform.right;
                }
                evadeDestination = threat.transform.position + away.normalized * (threat.TargetRadius + 2.4f);
            }

            return true;
        }

        private void UpdateEvadeTelegraph()
        {
            StopPichkari();
            SetAgentDestination(evadeDestination);
        }

        private void UpdateDance(float dt)
        {
            StopPichkari();
            agent.isStopped = true;
            danceTimer -= dt;

            if (visualRoot != null)
            {
                float progress = 1f - Mathf.Clamp01(danceTimer / Mathf.Max(0.05f, personality.DanceDuration));
                float hop = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 2f)) * 0.28f;
                float spin = progress * 360f;
                visualRoot.localPosition = visualBaseLocalPos + Vector3.up * hop;
                visualRoot.localRotation = visualBaseLocalRot * Quaternion.Euler(0f, spin, 0f);
            }

            if (danceTimer <= 0f)
            {
                if (visualRoot != null)
                {
                    visualRoot.localPosition = visualBaseLocalPos;
                    visualRoot.localRotation = visualBaseLocalRot;
                }
                agent.isStopped = false;
                EnterState(BotState.Roam);
            }
        }

        private void UpdateRoam(float dt)
        {
            EnterState(BotState.Roam);
            roamTimer -= dt;
            if (roamTimer <= 0f || agent.remainingDistance < 1.0f)
            {
                roamTimer = Random.Range(2.5f, 4.5f);
                PickRandomCourtyardDestination();
            }
        }

        private void CheckStuckAndRepath(float dt)
        {
            if (agent.isStopped || !agent.hasPath)
            {
                stuckTimer = 0f;
                lastProgressPosition = transform.position;
                return;
            }

            float moved = Vector3.Distance(transform.position, lastProgressPosition);
            if (moved >= personality.StuckDistanceThreshold)
            {
                lastProgressPosition = transform.position;
                stuckTimer = 0f;
                return;
            }

            stuckTimer += dt;
            if (stuckTimer >= personality.StuckRepathSeconds)
            {
                stuckTimer = 0f;
                lastProgressPosition = transform.position;
                agent.ResetPath();
                PickNewTarget();
                PickRandomCourtyardDestination();
            }
        }

        private bool NeedsWellRefill()
        {
            if (wellPoint == null)
            {
                return false;
            }

            bool lowTank = pichkariTool != null && pichkariTool.TankNormalized <= personality.WellRefillTankThreshold;
            bool outOfBalloons = personality.Role == BotRole.BalloonKiter &&
                                 waterBalloonTool != null &&
                                 waterBalloonTool.BalloonsCarried <= 0;

            return lowTank || outOfBalloons;
        }

        private void MoveToWithSpacing(Vector3 targetPos, float preferredRange, float minSafeRange)
        {
            Vector3 toMe = transform.position - targetPos;
            toMe.y = 0f;
            float dist = toMe.magnitude;

            if (dist < minSafeRange)
            {
                Vector3 backDir = dist > 0.1f ? toMe / dist : -transform.forward;
                SetAgentDestination(transform.position + backDir * 4.5f);
            }
            else if (dist > preferredRange + 1.5f)
            {
                SetAgentDestination(targetPos);
            }
            else
            {
                // Strafe gently around preferred range.
                Vector3 side = Vector3.Cross(Vector3.up, toMe.normalized);
                SetAgentDestination(transform.position + side * 2.5f);
            }
        }

        private void SetAgentDestination(Vector3 worldPos)
        {
            agent.isStopped = false;
            if (NavMesh.SamplePosition(worldPos, out NavMeshHit hit, 3.5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }

        private void PickRandomCourtyardDestination()
        {
            float r = personality != null ? personality.RoamRadius : 11f;
            Vector3 randomPoint = new Vector3(Random.Range(-r, r), 0f, Random.Range(-r, r));
            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 4.0f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }

        private void PickNewTarget()
        {
            chaseElapsed = 0f;
            currentTarget = null;

            if (potentialTargets == null || potentialTargets.Length == 0)
            {
                return;
            }

            int start = Random.Range(0, potentialTargets.Length);
            for (int i = 0; i < potentialTargets.Length; i++)
            {
                Transform candidate = potentialTargets[(start + i) % potentialTargets.Length];
                if (candidate != null && candidate != transform && IsTargetActive(candidate))
                {
                    currentTarget = candidate;
                    return;
                }
            }
        }

        private static bool IsTargetActive(Transform candidate)
        {
            if (candidate == null || !candidate.gameObject.activeInHierarchy)
            {
                return false;
            }

            ColorSaturationController sat = candidate.GetComponent<ColorSaturationController>();
            return sat == null || !sat.IsEliminated;
        }

        private PigmentLayer PickCloth()
        {
            if (cloths == null || cloths.Length == 0)
            {
                return null;
            }

            return cloths[Random.Range(0, cloths.Length)];
        }

        private bool IsAnyoneNear(Vector3 groundPoint, float radius)
        {
            if (potentialTargets == null)
            {
                return false;
            }

            float rSq = radius * radius;
            for (int i = 0; i < potentialTargets.Length; i++)
            {
                Transform t = potentialTargets[i];
                if (t == null || t == transform)
                {
                    continue;
                }

                Vector3 diff = t.position - groundPoint;
                diff.y = 0f;
                if (diff.sqrMagnitude <= rSq)
                {
                    return true;
                }
            }

            return false;
        }

        private Vector3 GetStandOffsetFromCloth(PigmentLayer cloth)
        {
            Vector3 toCenter = new Vector3(0f, 0f, 0f) - cloth.transform.position;
            toCenter.y = 0f;
            if (toCenter.sqrMagnitude < 0.01f)
            {
                return Vector3.back * 5.0f;
            }
            return toCenter.normalized * 6.0f;
        }

        private Vector3 ApplyAimError(Vector3 exactWorldTarget)
        {
            float dist = Vector3.Distance(transform.position, exactWorldTarget);
            float spread = Mathf.Tan(personality.AimErrorDegrees * Mathf.Deg2Rad) * dist;
            Vector2 offset = Random.insideUnitCircle * spread;
            return exactWorldTarget + new Vector3(offset.x, offset.y * 0.6f, offset.x * 0.4f);
        }

        private void FaceTarget(Vector3 worldPos)
        {
            Vector3 look = worldPos - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
            {
                Quaternion desired = Quaternion.LookRotation(look.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * 8f);
            }
        }

        private void StopPichkari()
        {
            if (pichkariTool != null && pichkariTool.IsSpraying)
            {
                pichkariTool.StopSpraying();
            }
        }

        private void EnterState(BotState next)
        {
            if (currentState == next)
            {
                return;
            }

            currentState = next;
            if (next != BotState.BalconyBucket && bucketDumpTool != null)
            {
                bucketDumpTool.SetToolActive(false);
            }
        }
    }
}
