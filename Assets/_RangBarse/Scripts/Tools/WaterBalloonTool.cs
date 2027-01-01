using System;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Manages carried water balloons (4 max, 1.1 s cooldown) and launches pooled
    /// rigidbody arcs converged on the screen-centre aim point.
    /// </summary>
    public class WaterBalloonTool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private WaterBalloonPool balloonPool;
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor balloonColor = RangColor.Magenta;
        [SerializeField] private LayerMask aimMask = ~0;
        [SerializeField] private LayerMask burstMask = ~0;
        [SerializeField] private Vector3 throwOriginOffset = new Vector3(0.32f, 1.32f, 0.35f);
        [SerializeField] private float maxAimDistance = 40f;
        [SerializeField] private float maxFlightTime = 1.8f;

        private int balloonsCarried;
        private float cooldownRemaining;
        private bool isToolActive;

        /// <summary>Raised when carried balloon count changes (current, max).</summary>
        public event Action<int, int> OnBalloonCountChanged;

        public int BalloonsCarried => balloonsCarried;
        public int MaxBalloons => tuning != null ? tuning.BalloonMaxCarried : 4;
        public float CooldownRemaining => cooldownRemaining;
        public bool IsToolActive => isToolActive;

        private void Awake()
        {
            balloonsCarried = MaxBalloons;
        }

        /// <summary>Updates thrower identity and balloon colour (e.g. for cloned AI competitors).</summary>
        public void SetOwner(string id, RangColor color)
        {
            if (!string.IsNullOrEmpty(id)) ownerId = id;
            balloonColor = color != RangColor.None ? color : RangColor.Magenta;
        }

        /// <summary>Enables or disables throwing for this tool slot.</summary>
        public void SetToolActive(bool active)
        {
            isToolActive = active;
        }

        /// <summary>Refills carried balloons to maximum.</summary>
        public void RefillFull()
        {
            balloonsCarried = MaxBalloons;
            OnBalloonCountChanged?.Invoke(balloonsCarried, MaxBalloons);
        }

        /// <summary>Sets carried balloon count directly (used by progressive well refill).</summary>
        public void AddBalloons(int count)
        {
            if (count <= 0)
            {
                return;
            }

            int prev = balloonsCarried;
            balloonsCarried = Mathf.Min(MaxBalloons, balloonsCarried + count);
            if (balloonsCarried != prev)
            {
                OnBalloonCountChanged?.Invoke(balloonsCarried, MaxBalloons);
            }
        }

        private void Update()
        {
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
            }

            if (tuning == null || inputReader == null || balloonPool == null || !isToolActive)
            {
                return;
            }

            if (inputReader.ConsumeThrowPressed() && cooldownRemaining <= 0f && balloonsCarried > 0)
            {
                ThrowBalloon();
            }
        }

        /// <summary>Launches one pooled water balloon toward the screen-centre aim point.</summary>
        public void ThrowBalloon()
        {
            cooldownRemaining = tuning.BalloonCooldown;
            balloonsCarried = Mathf.Max(0, balloonsCarried - 1);
            OnBalloonCountChanged?.Invoke(balloonsCarried, MaxBalloons);

            Vector3 origin = transform.TransformPoint(throwOriginOffset);
            Vector3 velocity = ComputeVelocityToPoint(origin, ResolveCameraAimPoint());

            // Pass full burstMask (including Player layer) so the balloon can splash the thrower.
            balloonPool.Launch(origin, velocity, balloonColor, ownerId, transform, burstMask);
        }

        /// <summary>
        /// Attempts to throw one pooled water balloon at <paramref name="worldTargetPoint"/>
        /// using the exact same carried count and cooldown as the player.
        /// </summary>
        public bool TryThrowAtPoint(Vector3 worldTargetPoint)
        {
            if (tuning == null || balloonPool == null || cooldownRemaining > 0f || balloonsCarried <= 0)
            {
                return false;
            }

            cooldownRemaining = tuning.BalloonCooldown;
            balloonsCarried = Mathf.Max(0, balloonsCarried - 1);
            OnBalloonCountChanged?.Invoke(balloonsCarried, MaxBalloons);

            Vector3 origin = transform.TransformPoint(throwOriginOffset);
            Vector3 velocity = ComputeVelocityToPoint(origin, worldTargetPoint);
            balloonPool.Launch(origin, velocity, balloonColor, ownerId, transform, burstMask);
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

            if (Physics.Raycast(camOrigin, camForward, out RaycastHit hit, maxAimDistance, aimMask, QueryTriggerInteraction.Ignore))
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
            float speed = Mathf.Max(1f, tuning.BalloonSpeed);

            if (horizontalDist < 0.05f)
            {
                return toTarget.normalized * speed;
            }

            float flightTime = Mathf.Clamp(horizontalDist / speed, 0.10f, maxFlightTime);
            float gravityY = Physics.gravity.y;
            float vx = toTarget.x / flightTime;
            float vz = toTarget.z / flightTime;
            float vy = (toTarget.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

            return new Vector3(vx, vy, vz);
        }
    }
}
