using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Over-the-shoulder third-person camera with smooth follow, shoulder swapping (C),
    /// aim zoom (RMB), sprint FOV response, crouch height drop, weapon recoil/impulse,
    /// adjustable sensitivity, and spherecast wall-obstruction prevention.
    /// </summary>
    public class OverTheShoulderCamera : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private Transform target;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float initialYaw;
        [SerializeField] private float initialPitch = 14f;
        [SerializeField, Range(0.2f, 3f)] private float mouseSensitivityMultiplier = 1f;
        [SerializeField, Range(0.2f, 3f)] private float gamepadSensitivityMultiplier = 1f;

        private Camera cachedCamera;
        private float yaw;
        private float pitch;
        private float currentDistance;
        private float currentShoulderSign = 1f;
        private float targetShoulderSign = 1f;
        private float currentShoulderOffset;
        private float currentHeightOffset;
        private float currentFov;
        private float tiltDegrees;
        private float tiltElapsed;
        private float tiltDuration;
        private float impulsePitch;
        private float impulseYaw;
        private float impulseTimer;
        private float impulseDuration;

        public bool IsRightShoulder => targetShoulderSign > 0f;
        public float MouseSensitivityMultiplier => mouseSensitivityMultiplier;
        public float GamepadSensitivityMultiplier => gamepadSensitivityMultiplier;
        public float CurrentYaw => yaw;
        public float CurrentPitch => pitch;

        /// <summary>Triggers a subtle decaying pitch tilt (used by BucketDump).</summary>
        public void TriggerTilt(float degrees, float duration)
        {
            tiltDegrees = degrees;
            tiltDuration = Mathf.Max(0.05f, duration);
            tiltElapsed = 0f;
        }

        /// <summary>Triggers a snappy recoil or impact camera impulse.</summary>
        public void TriggerImpulse(float pitchKickDegrees, float yawKickDegrees, float duration = 0.14f)
        {
            impulsePitch = pitchKickDegrees;
            impulseYaw = yawKickDegrees;
            impulseDuration = Mathf.Max(0.05f, duration);
            impulseTimer = impulseDuration;
        }

        /// <summary>Swaps the camera between right and left shoulder smoothly.</summary>
        public void ToggleShoulder()
        {
            targetShoulderSign = -targetShoulderSign;
        }

        /// <summary>Adjusts mouse look sensitivity multiplier (clamped 0.2..3.0).</summary>
        public void SetMouseSensitivityMultiplier(float multiplier)
        {
            mouseSensitivityMultiplier = Mathf.Clamp(multiplier, 0.2f, 3f);
        }

        /// <summary>Adjusts gamepad look sensitivity multiplier (clamped 0.2..3.0).</summary>
        public void SetGamepadSensitivityMultiplier(float multiplier)
        {
            gamepadSensitivityMultiplier = Mathf.Clamp(multiplier, 0.2f, 3f);
        }

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            if (motor == null && target != null)
            {
                motor = target.GetComponent<ThirdPersonMotor>();
            }
        }

        private void Start()
        {
            yaw = initialYaw;
            pitch = initialPitch;
            currentDistance = tuning != null ? tuning.CameraDistance : 4.2f;
            currentShoulderOffset = tuning != null ? tuning.CameraShoulderOffset : 0.65f;
            currentHeightOffset = tuning != null ? tuning.CameraHeightOffset : 1.55f;
            currentFov = tuning != null ? tuning.CameraBaseFov : 60f;
            if (cachedCamera != null)
            {
                cachedCamera.fieldOfView = currentFov;
            }
            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (tuning == null || target == null)
            {
                return;
            }

            if (inputReader != null && inputReader.ConsumeShoulderSwapPressed())
            {
                ToggleShoulder();
            }

            UpdateOrbitAngles();
            UpdateCameraTransform(Time.deltaTime);
        }

        private void UpdateOrbitAngles()
        {
            if (inputReader == null || Time.timeScale <= 0f)
            {
                return;
            }

            Vector2 look = inputReader.LookInput;
            if (look.sqrMagnitude < 0.00001f)
            {
                return;
            }

            if (inputReader.IsUsingGamepadLook)
            {
                float sens = tuning.GamepadLookSensitivity * gamepadSensitivityMultiplier;
                yaw += look.x * sens * Time.deltaTime;
                pitch -= look.y * sens * Time.deltaTime;
            }
            else if (inputReader.IsCursorLocked)
            {
                float sens = tuning.MouseLookSensitivity * mouseSensitivityMultiplier;
                yaw += look.x * sens;
                pitch -= look.y * sens;
            }

            pitch = Mathf.Clamp(pitch, tuning.MinPitch, tuning.MaxPitch);
        }

        private void UpdateCameraTransform(float dt)
        {
            if (dt <= 0.0001f)
            {
                return;
            }

            bool isAiming = motor != null && motor.IsAiming;
            bool isSprinting = motor != null && motor.IsSprinting;
            bool isCrouching = motor != null && motor.IsCrouching;

            float transitionT = 1f - Mathf.Exp(-tuning.CameraTransitionSharpness * dt);
            currentShoulderSign = Mathf.Lerp(currentShoulderSign, targetShoulderSign, transitionT);

            float targetOffsetMag = isAiming ? tuning.CameraAimShoulderOffset : tuning.CameraShoulderOffset;
            currentShoulderOffset = Mathf.Lerp(currentShoulderOffset, targetOffsetMag, transitionT);

            float targetHeight = tuning.CameraHeightOffset - (isCrouching ? tuning.CameraCrouchHeightDrop : 0f);
            currentHeightOffset = Mathf.Lerp(currentHeightOffset, targetHeight, transitionT);

            float targetFov = tuning.CameraBaseFov;
            float baseDistance = tuning.CameraDistance;
            if (isAiming)
            {
                targetFov = tuning.CameraAimFov;
                baseDistance = tuning.CameraAimDistance;
            }
            else if (isSprinting)
            {
                targetFov = tuning.CameraSprintFov;
                baseDistance = tuning.CameraDistance + tuning.CameraSprintDistanceBonus;
            }

            currentFov = Mathf.Lerp(currentFov, targetFov, transitionT);
            if (cachedCamera != null)
            {
                cachedCamera.fieldOfView = currentFov;
            }

            float tiltOffset = 0f;
            if (tiltDuration > 0f)
            {
                tiltElapsed += dt;
                float u = Mathf.Clamp01(tiltElapsed / tiltDuration);
                tiltOffset = Mathf.Sin(u * Mathf.PI) * tiltDegrees;
                if (u >= 1f)
                {
                    tiltDuration = 0f;
                }
            }

            float recoilPitch = 0f;
            float recoilYaw = 0f;
            if (impulseTimer > 0f)
            {
                impulseTimer = Mathf.Max(0f, impulseTimer - dt);
                float u = impulseTimer / impulseDuration;
                recoilPitch = impulsePitch * u;
                recoilYaw = impulseYaw * u;
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch + tiltOffset - recoilPitch, yaw + recoilYaw, 0f);
            Vector3 pivot = target.position + Vector3.up * currentHeightOffset;
            Vector3 shoulder = orbitRotation * (Vector3.right * (currentShoulderOffset * currentShoulderSign));

            // First guard the lateral shoulder offset against clipping into nearby walls.
            Vector3 rayOrigin = pivot;
            Vector3 shoulderDir = shoulder.sqrMagnitude > 0.0001f ? shoulder.normalized : Vector3.right;
            float shoulderDist = shoulder.magnitude;
            if (shoulderDist > 0.01f && TrySphereCastExcludingTarget(
                pivot,
                tuning.CameraCollisionRadius,
                shoulderDir,
                shoulderDist,
                out RaycastHit shoulderHit))
            {
                rayOrigin = pivot + shoulderDir * Mathf.Max(0f, shoulderHit.distance - tuning.CameraCollisionBuffer);
            }
            else
            {
                rayOrigin = pivot + shoulder;
            }

            Vector3 desiredOffset = orbitRotation * (Vector3.back * baseDistance);
            float desiredDistance = baseDistance;
            Vector3 castDirection = desiredOffset.normalized;

            if (TrySphereCastExcludingTarget(
                rayOrigin,
                tuning.CameraCollisionRadius,
                castDirection,
                baseDistance,
                out RaycastHit hit))
            {
                desiredDistance = Mathf.Max(tuning.CameraMinDistance, hit.distance - tuning.CameraCollisionBuffer);
            }

            float t = 1f - Mathf.Exp(-tuning.CameraFollowSharpness * dt);
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, t);

            Vector3 finalPosition = rayOrigin + castDirection * currentDistance;
            transform.SetPositionAndRotation(finalPosition, orbitRotation);
        }

        private bool TrySphereCastExcludingTarget(
            Vector3 origin,
            float radius,
            Vector3 direction,
            float distance,
            out RaycastHit closestHit)
        {
            RaycastHit[] hits = Physics.SphereCastAll(origin, radius, direction, distance, collisionMask, QueryTriggerInteraction.Ignore);
            closestHit = default;
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i].collider;
                if (col == null || (target != null && (col.transform == target || col.transform.IsChildOf(target))))
                {
                    continue;
                }
                if (hits[i].distance < best)
                {
                    best = hits[i].distance;
                    closestHit = hits[i];
                    found = true;
                }
            }
            return found;
        }

        private void SnapToTarget()
        {
            if (tuning == null || target == null)
            {
                return;
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * currentHeightOffset;
            Vector3 shoulder = orbitRotation * (Vector3.right * (currentShoulderOffset * currentShoulderSign));
            Vector3 desiredPosition = pivot + shoulder + orbitRotation * (Vector3.back * currentDistance);
            transform.SetPositionAndRotation(desiredPosition, orbitRotation);
        }
    }
}
