using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Moves the player character in third person using a CharacterController.
    /// Stairs are traversed by step offset; mantling is intentionally absent.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private float verticalVelocity;

        public bool IsGrounded => controller != null && controller.isGrounded;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (tuning == null || inputReader == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            bool grounded = controller.isGrounded;

            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = tuning.GroundedStickForce;
            }

            Vector2 moveInput = inputReader.MoveInput;
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            Vector3 moveDirection = ComputeCameraRelativeDirection(moveInput);
            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, tuning.TurnSpeed * dt);
            }

            if (inputReader.ConsumeJumpPressed() && grounded)
            {
                verticalVelocity = Mathf.Sqrt(tuning.JumpHeight * -2f * tuning.Gravity);
            }

            verticalVelocity += tuning.Gravity * dt;

            Vector3 velocity = moveDirection * tuning.MoveSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * dt);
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
