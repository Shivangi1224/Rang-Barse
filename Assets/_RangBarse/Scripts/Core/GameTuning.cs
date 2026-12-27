using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Holds tunable gameplay parameters for movement, camera, and input.
    /// </summary>
    [CreateAssetMenu(fileName = "GameTuning", menuName = "Rang Barse/Game Tuning")]
    public class GameTuning : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float turnSpeed = 720f;
        [SerializeField] private float jumpHeight = 1.05f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float groundedStickForce = -2f;

        [Header("Camera")]
        [SerializeField] private float mouseLookSensitivity = 0.12f;
        [SerializeField] private float gamepadLookSensitivity = 160f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private float cameraDistance = 4.2f;
        [SerializeField] private float cameraMinDistance = 0.6f;
        [SerializeField] private float cameraShoulderOffset = 0.65f;
        [SerializeField] private float cameraHeightOffset = 1.55f;
        [SerializeField] private float cameraCollisionRadius = 0.25f;
        [SerializeField] private float cameraCollisionBuffer = 0.1f;
        [SerializeField] private float cameraFollowSharpness = 18f;

        public float MoveSpeed => moveSpeed;
        public float TurnSpeed => turnSpeed;
        public float JumpHeight => jumpHeight;
        public float Gravity => gravity;
        public float GroundedStickForce => groundedStickForce;

        public float MouseLookSensitivity => mouseLookSensitivity;
        public float GamepadLookSensitivity => gamepadLookSensitivity;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float CameraDistance => cameraDistance;
        public float CameraMinDistance => cameraMinDistance;
        public float CameraShoulderOffset => cameraShoulderOffset;
        public float CameraHeightOffset => cameraHeightOffset;
        public float CameraCollisionRadius => cameraCollisionRadius;
        public float CameraCollisionBuffer => cameraCollisionBuffer;
        public float CameraFollowSharpness => cameraFollowSharpness;
    }
}
