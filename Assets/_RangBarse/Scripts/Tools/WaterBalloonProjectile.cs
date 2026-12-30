using System;
using System.Collections.Generic;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pooled physics-driven water balloon projectile. Bursts on contact, wetting every
    /// <see cref="IPigmentTarget"/> within radius that has clear line of sight — including the thrower.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class WaterBalloonProjectile : MonoBehaviour
    {
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        private const int MaxOverlapColliders = 32;

        private readonly Collider[] overlapBuffer = new Collider[MaxOverlapColliders];
        private readonly HashSet<ColorBody> visitedBodies = new HashSet<ColorBody>();

        private Rigidbody body;
        private SphereCollider sphereCollider;
        private Renderer balloonRenderer;
        private MaterialPropertyBlock propertyBlock;
        private PuffPool puffPool;
        private Action<WaterBalloonProjectile> returnToPool;

        private RangColor balloonColor;
        private string ownerId;
        private Transform throwerRoot;
        private float burstRadius;
        private float wetAmount;
        private float maxLifetime;
        private float elapsed;
        private LayerMask burstMask;
        private bool isActive;

        /// <summary>
        /// Initializes pooled rigidbody, collider, and visual references once at allocation time.
        /// </summary>
        public void Initialize(Material sharedMaterial, PuffPool sharedPuffPool, Action<WaterBalloonProjectile> onComplete)
        {
            puffPool = sharedPuffPool;
            returnToPool = onComplete;
            propertyBlock = new MaterialPropertyBlock();

            body = GetComponent<Rigidbody>();
            body.useGravity = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            sphereCollider = GetComponent<SphereCollider>();
            sphereCollider.isTrigger = false;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "BalloonVisual";
            visual.transform.SetParent(transform, false);
            visual.transform.localScale = new Vector3(0.30f, 0.34f, 0.30f);

            Collider visualCol = visual.GetComponent<Collider>();
            if (visualCol != null)
            {
                Destroy(visualCol);
            }

            balloonRenderer = visual.GetComponent<Renderer>();
            balloonRenderer.sharedMaterial = sharedMaterial;

            isActive = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Launches the pooled rigidbody water balloon.
        /// </summary>
        public void Launch(
            Vector3 startPosition,
            Vector3 initialVelocity,
            float colliderRadius,
            float radiusOfBurst,
            float wetnessAmount,
            float lifetimeSeconds,
            RangColor color,
            string throwerId,
            Transform thrower,
            LayerMask hitMask)
        {
            transform.position = startPosition;
            sphereCollider.radius = Mathf.Max(0.08f, colliderRadius);
            burstRadius = Mathf.Max(0.5f, radiusOfBurst);
            wetAmount = wetnessAmount;
            maxLifetime = Mathf.Max(0.5f, lifetimeSeconds);
            elapsed = 0f;
            balloonColor = color;
            ownerId = throwerId ?? string.Empty;
            throwerRoot = thrower;
            burstMask = hitMask;

            UnityEngine.Color unityColor = UnityEngine.Color.Lerp(
                new UnityEngine.Color(0.30f, 0.80f, 0.98f, 1f),
                RangColorPalette.ToUnityColor(color),
                0.45f);
            propertyBlock.SetColor(BaseColorProperty, unityColor);
            propertyBlock.SetColor(LegacyColorProperty, unityColor);
            balloonRenderer.SetPropertyBlock(propertyBlock);

            isActive = true;
            gameObject.SetActive(true);

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.linearVelocity = initialVelocity;

            if (throwerRoot != null)
            {
                Collider throwerCol = throwerRoot.GetComponent<Collider>();
                if (throwerCol != null)
                {
                    Physics.IgnoreCollision(sphereCollider, throwerCol, true);
                }
            }
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            elapsed += Time.deltaTime;
            if (elapsed >= maxLifetime)
            {
                Burst(transform.position, Vector3.up);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isActive)
            {
                return;
            }

            Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
            Vector3 normal = collision.contactCount > 0 ? collision.GetContact(0).normal : Vector3.up;
            Burst(point, normal);
        }

        private void Burst(Vector3 hitPoint, Vector3 surfaceNormal)
        {
            if (!isActive)
            {
                return;
            }

            isActive = false;

            if (throwerRoot != null)
            {
                Collider throwerCol = throwerRoot.GetComponent<Collider>();
                if (throwerCol != null)
                {
                    Physics.IgnoreCollision(sphereCollider, throwerCol, false);
                }
            }

            // Offset slightly off the impacted surface so line-of-sight rays do not self-occlude.
            Vector3 burstOrigin = hitPoint + surfaceNormal * 0.12f;

            visitedBodies.Clear();
            int count = Physics.OverlapSphereNonAlloc(
                burstOrigin,
                burstRadius,
                overlapBuffer,
                burstMask,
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

                Vector3 samplePoint = col.bounds.center;
                if (!HasLineOfSight(burstOrigin, samplePoint, col))
                {
                    continue;
                }

                if (ColorHitResolver.ActiveInstance != null)
                {
                    ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                        ownerId,
                        balloonColor,
                        body,
                        samplePoint,
                        "water_balloon",
                        WeaponSaturationTable.ForTool(ToolType.WaterBalloon)));
                }
                else
                {
                    body.ApplyPigment(samplePoint, 0f, balloonColor, ownerId);
                }
            }

            if (puffPool != null)
            {
                UnityEngine.Color splashColor = UnityEngine.Color.Lerp(
                    new UnityEngine.Color(0.30f, 0.80f, 0.98f, 1f),
                    RangColorPalette.ToUnityColor(balloonColor),
                    0.4f);
                puffPool.Spawn(burstOrigin, splashColor, 1.9f);
            }

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            gameObject.SetActive(false);
            returnToPool?.Invoke(this);
        }

        private bool HasLineOfSight(Vector3 origin, Vector3 targetPoint, Collider targetCollider)
        {
            if (!Physics.Linecast(origin, targetPoint, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            // Clear line of sight if the first blocker is the target itself or a child/parent of it.
            return hit.collider == targetCollider
                || hit.collider.transform.IsChildOf(targetCollider.transform)
                || targetCollider.transform.IsChildOf(hit.collider.transform);
        }
    }
}
