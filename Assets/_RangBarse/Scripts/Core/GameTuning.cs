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
        [SerializeField] private float sprintSpeedMultiplier = 1.42f;
        [SerializeField] private float crouchSpeedMultiplier = 0.56f;
        [SerializeField] private float aimSpeedMultiplier = 0.72f;
        [SerializeField] private float crouchHeight = 1.15f;
        [SerializeField] private float crouchTransitionSpeed = 12f;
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
        [SerializeField] private float cameraAimDistance = 2.45f;
        [SerializeField] private float cameraSprintDistanceBonus = 0.55f;
        [SerializeField] private float cameraMinDistance = 0.6f;
        [SerializeField] private float cameraShoulderOffset = 0.65f;
        [SerializeField] private float cameraAimShoulderOffset = 0.78f;
        [SerializeField] private float cameraHeightOffset = 1.55f;
        [SerializeField] private float cameraCrouchHeightDrop = 0.42f;
        [SerializeField] private float cameraBaseFov = 60f;
        [SerializeField] private float cameraAimFov = 46f;
        [SerializeField] private float cameraSprintFov = 67f;
        [SerializeField] private float cameraCollisionRadius = 0.25f;
        [SerializeField] private float cameraCollisionBuffer = 0.1f;
        [SerializeField] private float cameraFollowSharpness = 18f;
        [SerializeField] private float cameraTransitionSharpness = 11f;

        [Header("Gulal Pouch")]
        [SerializeField] private float pouchCooldown = 0.45f;
        [SerializeField] private float pouchSpeed = 16f;
        [SerializeField] private float pouchUpwardBoost = 3.2f;
        [SerializeField] private float pouchGravity = -18f;
        [SerializeField] private float pouchRadius = 0.14f;
        [SerializeField] private float pouchMaxLifetime = 3.5f;
        [SerializeField] private int pouchPoolSize = 16;
        [SerializeField] private int puffPoolSize = 20;
        [SerializeField] private float puffDuration = 0.45f;

        [Header("Dust & Wet")]
        [SerializeField] private float pouchDustAmount = 0.34f;
        [SerializeField] private float dustWakeThreshold = 0.5f;
        [SerializeField] private float pichkariWetRate = 2.0f;
        [SerializeField] private float balloonWetAmount = 1.0f;
        [SerializeField] private float bucketWetAmount = 1.0f;
        [SerializeField] private float debugWetAmount = 0.6f;

        [Header("Drip & Telegraph")]
        [SerializeField] private float floorHeight = 4.0f;
        [SerializeField] private float secondsPerFloor = 0.6f;
        [SerializeField] private float festivalDripSpeedMultiplier = 1.5f;
        [SerializeField] private float minTelegraphLeadTime = 0.4f;
        [SerializeField] private int dripPoolSize = 12;
        [SerializeField] private int dripTelegraphPoolSize = 12;
        [SerializeField] private float dripHitRadius = 0.45f;
        [SerializeField] private float dripRibbonWidth = 0.16f;
        [SerializeField] private float dripSplashDuration = 0.45f;
        [SerializeField] private float telegraphDiscRadius = 0.65f;

        [Header("Pichkari")]
        [SerializeField] private float pichkariTankSeconds = 4.0f;
        [SerializeField] private float pichkariRange = 16.0f;
        [SerializeField] private float pichkariStreamWidth = 0.08f;
        [SerializeField] private float pichkariHitRadius = 0.14f;
        [SerializeField] private float pichkariCharacterPaintInterval = 0.18f;

        [Header("Water Balloon")]
        [SerializeField] private float balloonCooldown = 1.1f;
        [SerializeField] private int balloonMaxCarried = 4;
        [SerializeField] private float balloonSpeed = 14.5f;
        [SerializeField] private float balloonRadius = 0.16f;
        [SerializeField] private float balloonBurstRadius = 3.2f;
        [SerializeField] private float balloonMaxLifetime = 4.0f;
        [SerializeField] private int balloonPoolSize = 10;

        [Header("Well")]
        [SerializeField] private float wellRefillDuration = 2.0f;

        [Header("Bucket Dump")]
        [SerializeField] private float bucketCooldown = 6.0f;
        [SerializeField] private float bucketWindup = 0.7f;
        [SerializeField] private float bucketVolumeForwardOffset = 2.0f;
        [SerializeField] private float bucketVolumeDownOffset = 1.6f;
        [SerializeField] private Vector3 bucketVolumeHalfExtents = new Vector3(2.2f, 2.2f, 2.2f);
        [SerializeField] private float bucketTiltDegrees = 4.5f;
        [SerializeField] private float bucketTiltDuration = 0.28f;

        public float MoveSpeed => moveSpeed;
        public float SprintSpeedMultiplier => sprintSpeedMultiplier;
        public float CrouchSpeedMultiplier => crouchSpeedMultiplier;
        public float AimSpeedMultiplier => aimSpeedMultiplier;
        public float CrouchHeight => crouchHeight;
        public float CrouchTransitionSpeed => crouchTransitionSpeed;
        public float TurnSpeed => turnSpeed;
        public float JumpHeight => jumpHeight;
        public float Gravity => gravity;
        public float GroundedStickForce => groundedStickForce;

        public float MouseLookSensitivity => mouseLookSensitivity;
        public float GamepadLookSensitivity => gamepadLookSensitivity;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float CameraDistance => cameraDistance;
        public float CameraAimDistance => cameraAimDistance;
        public float CameraSprintDistanceBonus => cameraSprintDistanceBonus;
        public float CameraMinDistance => cameraMinDistance;
        public float CameraShoulderOffset => cameraShoulderOffset;
        public float CameraAimShoulderOffset => cameraAimShoulderOffset;
        public float CameraHeightOffset => cameraHeightOffset;
        public float CameraCrouchHeightDrop => cameraCrouchHeightDrop;
        public float CameraBaseFov => cameraBaseFov;
        public float CameraAimFov => cameraAimFov;
        public float CameraSprintFov => cameraSprintFov;
        public float CameraCollisionRadius => cameraCollisionRadius;
        public float CameraCollisionBuffer => cameraCollisionBuffer;
        public float CameraFollowSharpness => cameraFollowSharpness;
        public float CameraTransitionSharpness => cameraTransitionSharpness;

        public float PouchCooldown => pouchCooldown;
        public float PouchSpeed => pouchSpeed;
        public float PouchUpwardBoost => pouchUpwardBoost;
        public float PouchGravity => pouchGravity;
        public float PouchRadius => pouchRadius;
        public float PouchMaxLifetime => pouchMaxLifetime;
        public int PouchPoolSize => pouchPoolSize;
        public int PuffPoolSize => puffPoolSize;
        public float PuffDuration => puffDuration;

        public float PouchDustAmount => pouchDustAmount;
        public float DustWakeThreshold => dustWakeThreshold;
        public float PichkariWetRate => pichkariWetRate;
        public float BalloonWetAmount => balloonWetAmount;
        public float BucketWetAmount => bucketWetAmount;
        public float DebugWetAmount => debugWetAmount;

        public float FloorHeight => floorHeight;
        public float SecondsPerFloor => secondsPerFloor;
        public float FestivalDripSpeedMultiplier => festivalDripSpeedMultiplier;
        public float MinTelegraphLeadTime => minTelegraphLeadTime;
        public int DripPoolSize => dripPoolSize;
        public int DripTelegraphPoolSize => dripTelegraphPoolSize;
        public float DripHitRadius => dripHitRadius;
        public float DripRibbonWidth => dripRibbonWidth;
        public float DripSplashDuration => dripSplashDuration;
        public float TelegraphDiscRadius => telegraphDiscRadius;

        public float PichkariTankSeconds => pichkariTankSeconds;
        public float PichkariRange => pichkariRange;
        public float PichkariStreamWidth => pichkariStreamWidth;
        public float PichkariHitRadius => pichkariHitRadius;
        public float PichkariCharacterPaintInterval => pichkariCharacterPaintInterval;

        public float BalloonCooldown => balloonCooldown;
        public int BalloonMaxCarried => balloonMaxCarried;
        public float BalloonSpeed => balloonSpeed;
        public float BalloonRadius => balloonRadius;
        public float BalloonBurstRadius => balloonBurstRadius;
        public float BalloonMaxLifetime => balloonMaxLifetime;
        public int BalloonPoolSize => balloonPoolSize;

        public float WellRefillDuration => wellRefillDuration;

        public float BucketCooldown => bucketCooldown;
        public float BucketWindup => bucketWindup;
        public float BucketVolumeForwardOffset => bucketVolumeForwardOffset;
        public float BucketVolumeDownOffset => bucketVolumeDownOffset;
        public Vector3 BucketVolumeHalfExtents => bucketVolumeHalfExtents;
        public float BucketTiltDegrees => bucketTiltDegrees;
        public float BucketTiltDuration => bucketTiltDuration;
    }
}
