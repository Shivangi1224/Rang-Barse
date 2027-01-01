using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Handles gulal pouch throwing with cooldown from <see cref="GameTuning"/>
    /// and immediate puff VFX feedback within 100 ms of input.
    /// </summary>
    public class GulalPouchThrower : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private GulalPouchPool pouchPool;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor pouchColor = RangColor.Magenta;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Vector3 throwOriginOffset = new Vector3(0.32f, 1.32f, 0.35f);
        [SerializeField] private float maxAimDistance = 40f;
        [SerializeField] private float maxFlightTime = 1.6f;

        private float cooldownRemaining;
        private bool isToolActive = true;

        public float CooldownRemaining => cooldownRemaining;
        public bool IsToolActive => isToolActive;

        /// <summary>Updates thrower identity and gulal pouch colour (e.g. for cloned AI competitors).</summary>
        public void SetOwner(string id, RangColor color)
        {
            if (!string.IsNullOrEmpty(id)) ownerId = id;
            pouchColor = color != RangColor.None ? color : RangColor.Magenta;
        }

        /// <summary>Enables or disables throwing for this tool slot.</summary>
        public void SetToolActive(bool active)
        {
            isToolActive = active;
        }

        private void Update()
        {
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
            }

            if (tuning == null || inputReader == null || pouchPool == null || !isToolActive)
            {
                return;
            }

            if (inputReader.ConsumeThrowPressed() && cooldownRemaining <= 0f)
            {
                ThrowPouch();
            }
        }

        /// <summary>
        /// Immediately spawns a release puff VFX and launches one arcing pooled gulal pouch
        /// aimed to converge on the screen-centre target point.
        /// </summary>
        public void ThrowPouch()
        {
            cooldownRemaining = tuning.PouchCooldown;

            Vector3 origin = transform.TransformPoint(throwOriginOffset);
            Vector3 initialVelocity = ComputeVelocityToPoint(origin, ResolveCameraAimPoint());

            if (puffPool != null)
            {
                puffPool.Spawn(origin, RangColorPalette.ToUnityColor(pouchColor), 0.72f);
            }

            pouchPool.Launch(origin, initialVelocity, pouchColor, ownerId, transform, hitMask);
        }

        /// <summary>
        /// Attempts to throw one gulal pouch at <paramref name="worldTargetPoint"/> using the
        /// same cooldown and pool as the player.
        /// </summary>
        public bool TryThrowAtPoint(Vector3 worldTargetPoint)
        {
            if (tuning == null || pouchPool == null || cooldownRemaining > 0f)
            {
                return false;
            }

            cooldownRemaining = tuning.PouchCooldown;
            Vector3 origin = transform.TransformPoint(throwOriginOffset);
            Vector3 initialVelocity = ComputeVelocityToPoint(origin, worldTargetPoint);

            if (puffPool != null)
            {
                puffPool.Spawn(origin, RangColorPalette.ToUnityColor(pouchColor), 0.72f);
            }

            pouchPool.Launch(origin, initialVelocity, pouchColor, ownerId, transform, hitMask);
            return true;
        }

        private Vector3 ResolveCameraAimPoint()
        {
            if (cameraTransform == null)
            {
                return transform.TransformPoint(throwOriginOffset) + transform.forward.normalized * 12f;
            }

            Vector3 camOrigin = cameraTransform.position;
            Vector3 camForward = cameraTransform.forward;
            Vector3 aimPoint = camOrigin + camForward * maxAimDistance;

            if (Physics.Raycast(camOrigin, camForward, out RaycastHit hit, maxAimDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform))
                {
                    aimPoint = hit.point;
                }
            }

            return aimPoint;
        }

        private Vector3 ComputeVelocityToPoint(Vector3 origin, Vector3 aimPoint)
        {
            Vector3 toTarget = aimPoint - origin;
            Vector3 horizontal = new Vector3(toTarget.x, 0f, toTarget.z);
            float horizontalDist = horizontal.magnitude;

            if (horizontalDist < 0.05f)
            {
                return toTarget.normalized * tuning.PouchSpeed;
            }

            float speed = Mathf.Max(1f, tuning.PouchSpeed);
            float flightTime = Mathf.Clamp(horizontalDist / speed, 0.08f, maxFlightTime);
            float vx = toTarget.x / flightTime;
            float vz = toTarget.z / flightTime;
            float vy = (toTarget.y - 0.5f * tuning.PouchGravity * flightTime * flightTime) / flightTime;

            return new Vector3(vx, vy, vz);
        }
    }
}
