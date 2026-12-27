using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Over-the-shoulder third-person camera with spherecast collision against environment geometry.
    /// </summary>
    public class OverTheShoulderCamera : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform target;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float initialYaw;
        [SerializeField] private float initialPitch = 14f;

        private float yaw;
        private float pitch;
        private float currentDistance;
        private float tiltDegrees;
        private float tiltElapsed;
        private float tiltDuration;

        /// <summary>
        /// Triggers a subtle decaying pitch tilt (used by BucketDump).
        /// </summary>
        public void TriggerTilt(float degrees, float duration)
        {
            tiltDegrees = degrees;
            tiltDuration = Mathf.Max(0.05f, duration);
            tiltElapsed = 0f;
        }

        private void Start()
        {
            yaw = initialYaw;
            pitch = initialPitch;
            currentDistance = tuning != null ? tuning.CameraDistance : 4.2f;
            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (tuning == null || target == null)
            {
                return;
            }

            UpdateOrbitAngles();
            UpdateCameraTransform(Time.deltaTime);
        }

        private void UpdateOrbitAngles()
        {
            if (inputReader == null)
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
                yaw += look.x * tuning.GamepadLookSensitivity * Time.deltaTime;
                pitch -= look.y * tuning.GamepadLookSensitivity * Time.deltaTime;
            }
            else if (inputReader.IsCursorLocked)
            {
                yaw += look.x * tuning.MouseLookSensitivity;
                pitch -= look.y * tuning.MouseLookSensitivity;
            }

            pitch = Mathf.Clamp(pitch, tuning.MinPitch, tuning.MaxPitch);
        }

        private void UpdateCameraTransform(float dt)
        {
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

            Quaternion orbitRotation = Quaternion.Euler(pitch + tiltOffset, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * tuning.CameraHeightOffset;
            Vector3 shoulder = orbitRotation * (Vector3.right * tuning.CameraShoulderOffset);
            Vector3 desiredOffset = orbitRotation * (Vector3.back * tuning.CameraDistance);
            Vector3 rayOrigin = pivot + shoulder;

            float desiredDistance = tuning.CameraDistance;
            Vector3 castDirection = desiredOffset.normalized;

            if (Physics.SphereCast(
                rayOrigin,
                tuning.CameraCollisionRadius,
                castDirection,
                out RaycastHit hit,
                tuning.CameraDistance,
                collisionMask,
                QueryTriggerInteraction.Ignore))
            {
                desiredDistance = Mathf.Max(tuning.CameraMinDistance, hit.distance - tuning.CameraCollisionBuffer);
            }

            float t = 1f - Mathf.Exp(-tuning.CameraFollowSharpness * dt);
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, t);

            Vector3 finalPosition = rayOrigin + castDirection * currentDistance;
            transform.SetPositionAndRotation(finalPosition, orbitRotation);
        }

        private void SnapToTarget()
        {
            if (tuning == null || target == null)
            {
                return;
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * tuning.CameraHeightOffset;
            Vector3 shoulder = orbitRotation * (Vector3.right * tuning.CameraShoulderOffset);
            Vector3 desiredPosition = pivot + shoulder + orbitRotation * (Vector3.back * currentDistance);
            transform.SetPositionAndRotation(desiredPosition, orbitRotation);
        }
    }
}
