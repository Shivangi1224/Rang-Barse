using System;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Moves the player character in third person using a CharacterController with
    /// walk, sprint, crouch (with ceiling clearance check), jump, landing detection,
    /// strafing, aim-facing movement, and smooth directional turning.
    /// Stairs are traversed by step offset; mantling is intentionally absent.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private LayerMask ceilingCheckMask = ~0;

        private CharacterController controller;
        private float verticalVelocity;
        private float standingHeight;
        private Vector3 standingCenter;
        private float currentHeight;
        private bool wasGrounded = true;
        private bool isSprinting;
        private bool isCrouching;
        private bool isAiming;
        private float currentSpeed;
        private Vector2 localMoveDirection;

        /// <summary>Raised when the player leaves the ground via Jump.</summary>
        public event Action OnJumped;

        /// <summary>Raised when the player lands back on the ground.</summary>
        public event Action OnLanded;

        /// <summary>Raised when crouching state changes.</summary>
        public event Action<bool> OnCrouchChanged;

        /// <summary>Raised when sprinting state changes.</summary>
        public event Action<bool> OnSprintChanged;

        /// <summary>Raised when aiming state changes.</summary>
        public event Action<bool> OnAimChanged;

        public bool IsGrounded => controller != null && controller.isGrounded;
        public bool IsSprinting => isSprinting;
        public bool IsCrouching => isCrouching;
        public bool IsAiming => isAiming;
        public float CurrentSpeed => currentSpeed;
        public float NormalizedSpeed => tuning != null && tuning.MoveSpeed > 0.01f ? currentSpeed / tuning.MoveSpeed : 0f;
        public Vector2 LocalMoveDirection => localMoveDirection;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = controller.height;
            standingCenter = controller.center;
            currentHeight = standingHeight;
            wasGrounded = controller.isGrounded;
        }

        /// <summary>Wires references in code when configuring characters dynamically.</summary>
        public void ConfigureReferences(GameTuning gameTuning, PlayerInputReader reader, Transform camTransform)
        {
            tuning = gameTuning;
            inputReader = reader;
            cameraTransform = camTransform;
        }

        private void Update()
        {
            if (tuning == null || inputReader == null || controller == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.0001f)
            {
                return;
            }

            bool grounded = controller.isGrounded;
            if (grounded && !wasGrounded)
            {
                OnLanded?.Invoke();
            }
            wasGrounded = grounded;

            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = tuning.GroundedStickForce;
            }

            Vector2 moveInput = inputReader.MoveInput;
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            localMoveDirection = moveInput;

            bool wantsCrouch = inputReader.IsCrouchHeld;
            bool nextCrouch = wantsCrouch || (isCrouching && !CanStandUp());
            if (nextCrouch != isCrouching)
            {
                isCrouching = nextCrouch;
                OnCrouchChanged?.Invoke(isCrouching);
            }

            bool nextAim = inputReader.IsAimHeld && !isSprinting;
            if (nextAim != isAiming)
            {
                isAiming = nextAim;
                OnAimChanged?.Invoke(isAiming);
            }

            bool wantsSprint = inputReader.IsSprintHeld && !isCrouching && !isAiming && moveInput.sqrMagnitude > 0.04f;
            if (wantsSprint != isSprinting)
            {
                isSprinting = wantsSprint;
                OnSprintChanged?.Invoke(isSprinting);
            }

            UpdateColliderHeight(dt);

            Vector3 moveDirection = ComputeCameraRelativeDirection(moveInput);
            UpdateFacing(moveDirection, dt);

            if (inputReader.ConsumeJumpPressed() && grounded && !isCrouching)
            {
                verticalVelocity = Mathf.Sqrt(tuning.JumpHeight * -2f * tuning.Gravity);
                OnJumped?.Invoke();
            }

            verticalVelocity += tuning.Gravity * dt;

            float speedMultiplier = 1f;
            if (isCrouching)
            {
                speedMultiplier = tuning.CrouchSpeedMultiplier;
            }
            else if (isAiming)
            {
                speedMultiplier = tuning.AimSpeedMultiplier;
            }
            else if (isSprinting)
            {
                speedMultiplier = tuning.SprintSpeedMultiplier;
            }

            float targetSpeed = tuning.MoveSpeed * speedMultiplier * moveDirection.magnitude;
            currentSpeed = targetSpeed;

            Vector3 velocity = moveDirection * (tuning.MoveSpeed * speedMultiplier);
            velocity.y = verticalVelocity;
            controller.Move(velocity * dt);
        }

        private void UpdateFacing(Vector3 moveDirection, float dt)
        {
            if (isAiming && cameraTransform != null)
            {
                Vector3 camForward = cameraTransform.forward;
                camForward.y = 0f;
                if (camForward.sqrMagnitude > 0.0001f)
                {
                    Quaternion aimRotation = Quaternion.LookRotation(camForward.normalized, Vector3.up);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, aimRotation, tuning.TurnSpeed * 1.4f * dt);
                }
                return;
            }

            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, tuning.TurnSpeed * dt);
            }
        }

        private void UpdateColliderHeight(float dt)
        {
            float targetHeight = isCrouching ? Mathf.Min(standingHeight, tuning.CrouchHeight) : standingHeight;
            if (Mathf.Approximately(currentHeight, targetHeight))
            {
                return;
            }

            currentHeight = Mathf.Lerp(currentHeight, targetHeight, 1f - Mathf.Exp(-tuning.CrouchTransitionSpeed * dt));
            float heightDelta = standingHeight - currentHeight;
            controller.height = currentHeight;
            controller.center = new Vector3(
                standingCenter.x,
                standingCenter.y - heightDelta * 0.5f,
                standingCenter.z);
        }

        private bool CanStandUp()
        {
            float clearance = standingHeight - currentHeight;
            if (clearance <= 0.05f)
            {
                return true;
            }

            Vector3 origin = transform.position + Vector3.up * (currentHeight * 0.85f);
            float radius = Mathf.Max(0.1f, controller.radius * 0.85f);
            return !Physics.SphereCast(
                origin,
                radius,
                Vector3.up,
                out _,
                clearance + 0.08f,
                ceilingCheckMask & ~(1 << gameObject.layer),
                QueryTriggerInteraction.Ignore);
        }

        private Vector3 ComputeCameraRelativeDirection(Vector2 moveInput)
        {
            if (moveInput.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;

            if (cameraTransform != null)
            {
                forward = cameraTransform.forward;
                forward.y = 0f;
                if (forward.sqrMagnitude > 0.0001f)
                {
                    forward.Normalize();
                }
                else
                {
                    forward = Vector3.forward;
                }

                right = cameraTransform.right;
                right.y = 0f;
                if (right.sqrMagnitude > 0.0001f)
                {
                    right.Normalize();
                }
                else
                {
                    right = Vector3.right;
                }
            }

            return forward * moveInput.y + right * moveInput.x;
        }
    }
}
