using System;
using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Rooftop bucket dump tool: 0.7 s windup (cancelled if switched away), releases a large
    /// water volume below and in front that wakes all dusty surfaces inside and direct-hits
    /// characters, 6 s cooldown, with a tiny camera tilt only.
    /// </summary>
    public class BucketDumpTool : MonoBehaviour
    {
        private const int MaxOverlapColliders = 32;

        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private OverTheShoulderCamera cameraController;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor bucketColor = RangColor.Magenta;
        [SerializeField] private LayerMask hitMask = ~0;

        private readonly Collider[] overlapBuffer = new Collider[MaxOverlapColliders];
        private readonly HashSet<ColorBody> visitedBodies = new HashSet<ColorBody>();

        private float windupRemaining;
        private float cooldownRemaining;
        private bool isWindingUp;
        private bool isToolActive;

        /// <summary>Raised while winding up with normalized progress (0..1).</summary>
        public event Action<float> OnWindupProgress;

        /// <summary>Raised when the bucket dump water volume releases.</summary>
        public event Action OnDumpReleased;

        public bool IsToolActive => isToolActive;
        public bool IsWindingUp => isWindingUp;
        public float WindupRemaining => windupRemaining;
        public float CooldownRemaining => cooldownRemaining;

        /// <summary>Enables or disables this tool slot. Switching away cancels any active windup.</summary>
        public void SetToolActive(bool active)
        {
            isToolActive = active;
            if (!active && isWindingUp)
            {
                CancelWindup();
            }
        }

        /// <summary>Cancels an in-progress windup without starting the cooldown.</summary>
        public void CancelWindup()
        {
            isWindingUp = false;
            windupRemaining = 0f;
            OnWindupProgress?.Invoke(0f);
        }

        /// <summary>Starts the bucket windup if ready and not already winding up.</summary>
        public bool TryStartWindup()
        {
            if (tuning == null || isWindingUp || cooldownRemaining > 0f)
            {
                return false;
            }

            isWindingUp = true;
            windupRemaining = tuning.BucketWindup;
            OnWindupProgress?.Invoke(0f);
            return true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - dt);
            }

            if (tuning == null)
            {
                return;
            }

            if (isWindingUp)
            {
                if (!isToolActive)
                {
                    CancelWindup();
                    return;
                }

                windupRemaining -= dt;
                float totalWindup = Mathf.Max(0.01f, tuning.BucketWindup);
                OnWindupProgress?.Invoke(Mathf.Clamp01(1f - windupRemaining / totalWindup));

                if (windupRemaining <= 0f)
                {
                    ReleaseDump();
                }

                return;
            }

            if (isToolActive && inputReader != null && inputReader.ConsumeThrowPressed())
            {
                TryStartWindup();
            }
        }

        private void ReleaseDump()
        {
            isWindingUp = false;
            windupRemaining = 0f;
            cooldownRemaining = tuning.BucketCooldown;

            Vector3 center = GetDumpVolumeCenter();
            Vector3 halfExtents = tuning.BucketVolumeHalfExtents;

            visitedBodies.Clear();
            int count = Physics.OverlapBoxNonAlloc(
                center,
                halfExtents,
                overlapBuffer,
                transform.rotation,
                hitMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider col = overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                ColorBody body = col.GetComponentInParent<ColorBody>();
                if (body == null || !visitedBodies.Add(body))
                {
                    continue;
                }

                if (ColorHitResolver.ActiveInstance != null)
                {
                    ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                        ownerId,
                        bucketColor,
                        body,
                        col.bounds.center,
                        "bucket_dump",
                        WeaponSaturationTable.ForTool(ToolType.Bucket)));
                }
                else
                {
                    body.ApplyPigment(col.bounds.center, 0f, bucketColor, ownerId);
                }
            }

            SpawnDumpVisual(center, halfExtents);

            if (cameraController != null)
            {
                cameraController.TriggerTilt(tuning.BucketTiltDegrees, tuning.BucketTiltDuration);
            }

            OnDumpReleased?.Invoke();
        }

        private void SpawnDumpVisual(Vector3 center, Vector3 halfExtents)
        {
            if (puffPool == null)
            {
                return;
            }

            UnityEngine.Color waterColor = UnityEngine.Color.Lerp(
                new UnityEngine.Color(0.28f, 0.80f, 0.98f, 1f),
                RangColorPalette.ToUnityColor(bucketColor),
                0.35f);

            puffPool.Spawn(center, waterColor, 2.6f);
            puffPool.Spawn(center + transform.right * (halfExtents.x * 0.45f) + Vector3.up * 0.4f, waterColor, 2.0f);
            puffPool.Spawn(center - transform.right * (halfExtents.x * 0.45f) + Vector3.up * 0.4f, waterColor, 2.0f);
        }

        private Vector3 GetDumpVolumeCenter()
        {
            float fwd = tuning != null ? tuning.BucketVolumeForwardOffset : 2.0f;
            float down = tuning != null ? tuning.BucketVolumeDownOffset : 1.6f;
            return transform.position + transform.forward * fwd + Vector3.down * down;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = GetDumpVolumeCenter();
            Vector3 size = (tuning != null ? tuning.BucketVolumeHalfExtents : new Vector3(2.2f, 2.2f, 2.2f)) * 2f;
            Matrix4x4 prev = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation, Vector3.one);
            Gizmos.color = new UnityEngine.Color(0.25f, 0.85f, 1f, 0.65f);
            Gizmos.DrawWireCube(Vector3.zero, size);
            Gizmos.matrix = prev;
        }
    }
}
