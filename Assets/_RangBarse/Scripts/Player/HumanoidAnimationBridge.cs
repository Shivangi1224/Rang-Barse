using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// The 18 standard humanoid animation states supported by <see cref="HumanoidAnimationBridge"/>.
    /// </summary>
    public enum HumanoidAnimState
    {
        Idle = 0,
        Walk = 1,
        Jog = 2,
        Sprint = 3,
        Strafe = 4,
        Crouch = 5,
        Jump = 6,
        Land = 7,
        Aim = 8,
        Shoot = 9,
        Throw = 10,
        Reload = 11,
        Refill = 12,
        Equip = 13,
        HitReaction = 14,
        Dodge = 15,
        Celebrate = 16,
        Elimination = 17
    }

    /// <summary>
    /// Smooth humanoid <see cref="Animator"/> bridge covering all 18 festival battleground states
    /// with damped locomotion parameters, foot-slide-safe playback speed matching, and RightHand
    /// weapon socket alignment. Automatically delegates to <see cref="ProceduralCharacterAnimator"/>
    /// when no Humanoid <see cref="RuntimeAnimatorController"/> is assigned yet.
    /// </summary>
    public class HumanoidAnimationBridge : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveZHash = Animator.StringToHash("MoveZ");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsCrouchingHash = Animator.StringToHash("IsCrouching");
        private static readonly int IsSprintingHash = Animator.StringToHash("IsSprinting");
        private static readonly int IsAimingHash = Animator.StringToHash("IsAiming");
        private static readonly int TriggerShootHash = Animator.StringToHash("Shoot");
        private static readonly int TriggerThrowHash = Animator.StringToHash("Throw");
        private static readonly int TriggerReloadHash = Animator.StringToHash("Reload");
        private static readonly int TriggerRefillHash = Animator.StringToHash("Refill");
        private static readonly int TriggerEquipHash = Animator.StringToHash("Equip");
        private static readonly int TriggerHitHash = Animator.StringToHash("HitReaction");
        private static readonly int TriggerDodgeHash = Animator.StringToHash("Dodge");
        private static readonly int TriggerCelebrateHash = Animator.StringToHash("Celebrate");
        private static readonly int TriggerElimHash = Animator.StringToHash("Elimination");

        [SerializeField] private Animator humanoidAnimator;
        [SerializeField] private ProceduralCharacterAnimator fallbackProcedural;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private Transform weaponSocket;
        [SerializeField] private float parameterDampTime = 0.12f;
        [SerializeField] private float referenceWalkSpeed = 5.5f;

        private HumanoidAnimState currentState = HumanoidAnimState.Idle;
        private Vector3 lastWorldPos;
        private bool wasGrounded = true;

        public bool HasValidHumanoidAnimator =>
            humanoidAnimator != null &&
            humanoidAnimator.runtimeAnimatorController != null &&
            humanoidAnimator.isHuman;

        public HumanoidAnimState CurrentState => currentState;
        public Transform WeaponSocket => weaponSocket;

        /// <summary>Wires animator, fallback rig, motor, and RightHand weapon socket.</summary>
        public void Configure(
            Animator animator,
            ProceduralCharacterAnimator fallback,
            ThirdPersonMotor playerMotor,
            Transform rightHandSocket)
        {
            humanoidAnimator = animator;
            fallbackProcedural = fallback;
            motor = playerMotor;
            weaponSocket = rightHandSocket;
            lastWorldPos = transform.position;
        }

        /// <summary>Aligns an equipped weapon root cleanly onto the character's RightHand socket.</summary>
        public void AlignWeaponToSocket(Transform weaponRoot, Vector3 localOffset, Vector3 localEuler)
        {
            if (weaponRoot == null) return;
            Transform socket = weaponSocket;
            if (socket == null && HasValidHumanoidAnimator)
            {
                socket = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightHand);
                weaponSocket = socket;
            }
            if (socket == null) return;

            weaponRoot.SetParent(socket, false);
            weaponRoot.localPosition = localOffset;
            weaponRoot.localRotation = Quaternion.Euler(localEuler);
        }

        /// <summary>Triggers any of the 18 humanoid states smoothly with fallback support.</summary>
        public void TriggerState(HumanoidAnimState state, float fallbackDuration = 0.35f)
        {
            currentState = state;

            if (HasValidHumanoidAnimator)
            {
                switch (state)
                {
                    case HumanoidAnimState.Shoot: humanoidAnimator.SetTrigger(TriggerShootHash); break;
                    case HumanoidAnimState.Throw: humanoidAnimator.SetTrigger(TriggerThrowHash); break;
                    case HumanoidAnimState.Reload: humanoidAnimator.SetTrigger(TriggerReloadHash); break;
                    case HumanoidAnimState.Refill: humanoidAnimator.SetTrigger(TriggerRefillHash); break;
                    case HumanoidAnimState.Equip: humanoidAnimator.SetTrigger(TriggerEquipHash); break;
                    case HumanoidAnimState.HitReaction: humanoidAnimator.SetTrigger(TriggerHitHash); break;
                    case HumanoidAnimState.Dodge: humanoidAnimator.SetTrigger(TriggerDodgeHash); break;
                    case HumanoidAnimState.Celebrate: humanoidAnimator.SetTrigger(TriggerCelebrateHash); break;
                    case HumanoidAnimState.Elimination: humanoidAnimator.SetTrigger(TriggerElimHash); break;
                }
                return;
            }

            if (fallbackProcedural == null) return;
            switch (state)
            {
                case HumanoidAnimState.Shoot: fallbackProcedural.TriggerPose(CharacterActionPose.Shoot, fallbackDuration); break;
                case HumanoidAnimState.Throw: fallbackProcedural.TriggerPose(CharacterActionPose.Throw, fallbackDuration); break;
                case HumanoidAnimState.Reload: fallbackProcedural.TriggerPose(CharacterActionPose.Reload, fallbackDuration); break;
                case HumanoidAnimState.Refill: fallbackProcedural.TriggerPose(CharacterActionPose.Refill, fallbackDuration); break;
                case HumanoidAnimState.Equip: fallbackProcedural.TriggerPose(CharacterActionPose.Equip, fallbackDuration); break;
                case HumanoidAnimState.HitReaction: fallbackProcedural.TriggerPose(CharacterActionPose.Interact, 0.22f); break;
                case HumanoidAnimState.Celebrate:
                case HumanoidAnimState.Elimination:
                    fallbackProcedural.TriggerPose(CharacterActionPose.Celebrate, Mathf.Max(0.8f, fallbackDuration));
                    break;
            }
        }

        private void Awake()
        {
            if (humanoidAnimator == null) humanoidAnimator = GetComponentInChildren<Animator>();
            if (fallbackProcedural == null) fallbackProcedural = GetComponent<ProceduralCharacterAnimator>();
            if (motor == null) motor = GetComponent<ThirdPersonMotor>();
            lastWorldPos = transform.position;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            Vector3 delta = transform.position - lastWorldPos;
            delta.y = 0f;
            float speed = delta.magnitude / dt;
            lastWorldPos = transform.position;

            bool grounded = motor == null || motor.IsGrounded;
            bool crouching = motor != null && motor.IsCrouching;
            bool sprinting = motor != null && motor.IsSprinting;
            bool aiming = motor != null && motor.IsAiming;
            Vector2 moveDir = motor != null ? motor.LocalMoveDirection : new Vector2(0f, speed > 0.2f ? 1f : 0f);

            if (grounded && !wasGrounded)
            {
                currentState = HumanoidAnimState.Land;
            }
            else if (!grounded)
            {
                currentState = HumanoidAnimState.Jump;
            }
            else if (aiming)
            {
                currentState = HumanoidAnimState.Aim;
            }
            else if (crouching)
            {
                currentState = HumanoidAnimState.Crouch;
            }
            else if (sprinting && speed > 4.5f)
            {
                currentState = HumanoidAnimState.Sprint;
            }
            else if (Mathf.Abs(moveDir.x) > 0.5f && Mathf.Abs(moveDir.y) < 0.3f)
            {
                currentState = HumanoidAnimState.Strafe;
            }
            else if (speed > 3.6f)
            {
                currentState = HumanoidAnimState.Jog;
            }
            else if (speed > 0.25f)
            {
                currentState = HumanoidAnimState.Walk;
            }
            else
            {
                currentState = HumanoidAnimState.Idle;
            }

            wasGrounded = grounded;

            if (HasValidHumanoidAnimator)
            {
                float normSpeed = referenceWalkSpeed > 0.01f ? speed / referenceWalkSpeed : 0f;
                humanoidAnimator.SetFloat(SpeedHash, normSpeed, parameterDampTime, dt);
                humanoidAnimator.SetFloat(MoveXHash, moveDir.x, parameterDampTime, dt);
                humanoidAnimator.SetFloat(MoveZHash, moveDir.y, parameterDampTime, dt);
                humanoidAnimator.SetBool(IsGroundedHash, grounded);
                humanoidAnimator.SetBool(IsCrouchingHash, crouching);
                humanoidAnimator.SetBool(IsSprintingHash, sprinting);
                humanoidAnimator.SetBool(IsAimingHash, aiming);

                // Match locomotion clip rate to actual displacement to avoid visible foot sliding.
                humanoidAnimator.speed = speed > 0.3f && grounded
                    ? Mathf.Clamp(normSpeed, 0.72f, 1.38f)
                    : 1.0f;
            }
        }
    }
}
