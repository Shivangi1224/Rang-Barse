using System;
using RangBarse.AI;
using RangBarse.Audio;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.AI;

namespace RangBarse.Color
{
    /// <summary>
    /// Handles joyful, colourful elimination when a competitor reaches 100 saturation:
    /// disables combat controls and movement, plays a celebratory hop-and-spin animation,
    /// fires confetti VFX &amp; audio, and removes the competitor cleanly from the active arena.
    /// </summary>
    public class ColorEliminationController : MonoBehaviour
    {
        [SerializeField] private float celebrationDurationSeconds = 1.25f;
        [SerializeField] private bool hideAfterCelebration = true;
        [SerializeField] private bool isLocalPlayer;
        [SerializeField] private ColorSaturationController saturationController;
        [SerializeField] private ProceduralCharacterAnimator characterAnimator;
        [SerializeField] private Transform visualRoot;

        private FestivalVfxPool vfxPool;
        private AudioManager audioManager;
        private float celebrationTimer;
        private bool isCelebrating;
        private bool isRemovedFromMatch;
        private Vector3 baseVisualLocalPos;
        private Quaternion baseVisualLocalRot;
        private Vector3 baseVisualLocalScale = Vector3.one;

        /// <summary>Raised when the colourful elimination sequence starts (competitorId, eliminatedById).</summary>
        public event Action<string, string> OnEliminationStarted;

        /// <summary>Raised once the celebration ends and the competitor is removed from active play.</summary>
        public event Action<string> OnEliminationCompleted;

        public bool IsEliminated => isCelebrating || isRemovedFromMatch;
        public bool IsRemovedFromMatch => isRemovedFromMatch;
        public bool IsLocalPlayer => isLocalPlayer;

        /// <summary>Updates the visual root transform animated during colourful elimination (e.g., when swapping rigs).</summary>
        public void SetVisualRoot(Transform newVisualRoot)
        {
            if (newVisualRoot != null)
            {
                visualRoot = newVisualRoot;
                CaptureVisualBaseline();
            }
        }

        /// <summary>Wires optional scene references in code.</summary>
        public void Configure(
            bool localPlayer,
            ColorSaturationController saturation,
            ProceduralCharacterAnimator animator,
            Transform visual,
            FestivalVfxPool vfx = null,
            AudioManager audio = null)
        {
            if (saturationController != null)
            {
                saturationController.OnEliminated -= HandleSaturationEliminated;
            }

            isLocalPlayer = localPlayer;
            saturationController = saturation;
            characterAnimator = animator;
            visualRoot = visual != null ? visual : transform;
            vfxPool = vfx;
            audioManager = audio;

            CaptureVisualBaseline();

            if (saturationController != null && isActiveAndEnabled)
            {
                saturationController.OnEliminated += HandleSaturationEliminated;
            }
        }

        private void Awake()
        {
            if (saturationController == null) saturationController = GetComponent<ColorSaturationController>();
            if (characterAnimator == null) characterAnimator = GetComponent<ProceduralCharacterAnimator>();
            if (visualRoot == null)
            {
                Transform rf = transform.Find("RoundedFigure");
                visualRoot = rf != null ? rf : transform;
            }
            CaptureVisualBaseline();
        }

        private void OnEnable()
        {
            if (saturationController != null)
            {
                saturationController.OnEliminated -= HandleSaturationEliminated;
                saturationController.OnEliminated += HandleSaturationEliminated;
            }
        }

        private void OnDisable()
        {
            if (saturationController != null)
            {
                saturationController.OnEliminated -= HandleSaturationEliminated;
            }
        }

        /// <summary>Triggers the joyful colourful elimination sequence immediately.</summary>
        public void TriggerElimination(string eliminatedById)
        {
            if (isCelebrating || isRemovedFromMatch)
            {
                return;
            }

            SetCombatAndMovementEnabled(false);

            isCelebrating = true;
            celebrationTimer = Mathf.Max(0.15f, celebrationDurationSeconds);

            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(CharacterActionPose.Celebrate, celebrationDurationSeconds);
            }

            if (vfxPool == null) vfxPool = FindAnyObjectByType<FestivalVfxPool>();
            if (vfxPool != null)
            {
                UnityEngine.Color tint = saturationController != null
                    ? RangColorPalette.ToUnityColor(saturationController.CompetitorColor)
                    : UnityEngine.Color.magenta;
                vfxPool.Spawn(FestivalVfxType.CelebrationParticles, transform.position + Vector3.up * 1.3f, Vector3.up, tint, 1.35f);
                vfxPool.Spawn(FestivalVfxType.ConfettiBurst, transform.position + Vector3.up * 1.5f, Vector3.up, UnityEngine.Color.yellow, 1.25f);
            }

            if (audioManager == null) audioManager = FindAnyObjectByType<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlayCheer();
            }

            string id = saturationController != null ? saturationController.CompetitorId : name;
            OnEliminationStarted?.Invoke(id, eliminatedById ?? string.Empty);
        }

        /// <summary>Restores controls, collider, and visual transform for a fresh match.</summary>
        public void ResetForMatch()
        {
            isCelebrating = false;
            isRemovedFromMatch = false;
            celebrationTimer = 0f;

            // Never re-enable legacy RoundedFigure when a Synty humanoid rig is installed.
            Transform synty = transform.Find("SyntyHumanoidVisual");
            if (synty != null)
            {
                visualRoot = synty;
            }
            if (visualRoot != null)
            {
                visualRoot.gameObject.SetActive(true);
                visualRoot.localPosition = baseVisualLocalPos;
                visualRoot.localRotation = baseVisualLocalRot;
                visualRoot.localScale = baseVisualLocalScale;
            }
            if (synty != null)
            {
                Transform rounded = transform.Find("RoundedFigure");
                if (rounded != null) rounded.gameObject.SetActive(false);
            }

            SetCombatAndMovementEnabled(true);
        }

        private void Update()
        {
            if (!isCelebrating)
            {
                return;
            }

            celebrationTimer -= Time.deltaTime;
            float progress = 1f - Mathf.Clamp01(celebrationTimer / Mathf.Max(0.15f, celebrationDurationSeconds));

            // Joyful hop, spin, and festive shrink-pop celebration.
            if (visualRoot != null && visualRoot != transform)
            {
                float hop = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 2f)) * 0.55f;
                float spin = progress * 720f;
                float scale = progress > 0.75f ? Mathf.Lerp(1f, 0.05f, (progress - 0.75f) / 0.25f) : (1f + Mathf.Sin(progress * Mathf.PI) * 0.12f);
                visualRoot.localPosition = baseVisualLocalPos + Vector3.up * hop;
                visualRoot.localRotation = baseVisualLocalRot * Quaternion.Euler(0f, spin, 0f);
                visualRoot.localScale = baseVisualLocalScale * scale;
            }

            if (celebrationTimer <= 0f)
            {
                CompleteRemoval();
            }
        }

        private void CompleteRemoval()
        {
            isCelebrating = false;
            isRemovedFromMatch = true;

            if (hideAfterCelebration && !isLocalPlayer && visualRoot != null)
            {
                visualRoot.gameObject.SetActive(false);
            }

            string id = saturationController != null ? saturationController.CompetitorId : name;
            OnEliminationCompleted?.Invoke(id);
        }

        private void SetCombatAndMovementEnabled(bool enabledState)
        {
            CombatInputRouter router = GetComponent<CombatInputRouter>();
            if (router != null) router.enabled = enabledState;

            WaterWeaponBehavior water = GetComponent<WaterWeaponBehavior>();
            if (water != null) water.enabled = enabledState;

            ColourWeaponController colour = GetComponent<ColourWeaponController>();
            if (colour != null) colour.enabled = enabledState;

            WeaponInventorySelector selector = GetComponent<WeaponInventorySelector>();
            if (selector != null) selector.enabled = enabledState;

            ToolController tools = GetComponent<ToolController>();
            if (tools != null) tools.enabled = enabledState;

            GulalPouchThrower pouch = GetComponent<GulalPouchThrower>();
            if (pouch != null) pouch.SetToolActive(false);

            PichkariTool pichkari = GetComponent<PichkariTool>();
            if (pichkari != null) pichkari.StopSpraying();

            WaterBalloonTool balloons = GetComponent<WaterBalloonTool>();
            if (balloons != null) balloons.SetToolActive(false);

            BucketDumpTool bucket = GetComponent<BucketDumpTool>();
            if (bucket != null) bucket.CancelWindup();

            ThirdPersonMotor motor = GetComponent<ThirdPersonMotor>();
            if (motor != null) motor.enabled = enabledState;

            HoliBattleAI battleAi = GetComponent<HoliBattleAI>();
            if (battleAi != null) battleAi.enabled = enabledState;

            // Keep legacy cloth-era BotBrain disabled whenever the fair HoliBattleAI owns this opponent.
            BotBrain bot = GetComponent<BotBrain>();
            if (bot != null) bot.enabled = enabledState && battleAi == null;

            NavMeshAgent agent = GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                if (!enabledState && agent.isOnNavMesh)
                {
                    agent.ResetPath();
                    agent.isStopped = true;
                }
                agent.enabled = enabledState;
            }

            Collider col = GetComponent<Collider>();
            if (col != null && !isLocalPlayer)
            {
                col.enabled = enabledState;
            }
        }

        private void CaptureVisualBaseline()
        {
            if (visualRoot != null && visualRoot != transform)
            {
                baseVisualLocalPos = visualRoot.localPosition;
                baseVisualLocalRot = visualRoot.localRotation;
                baseVisualLocalScale = visualRoot.localScale;
            }
        }

        private void HandleSaturationEliminated(ColorSaturationController controller, string eliminatedById)
        {
            TriggerElimination(eliminatedById);
        }
    }
}
