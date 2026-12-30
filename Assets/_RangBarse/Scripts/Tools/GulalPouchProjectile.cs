using System;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pooled arcing gulal pouch projectile that paints <see cref="ColorBody"/> zones on contact.
    /// </summary>
    public class GulalPouchProjectile : MonoBehaviour
    {
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        private Renderer pouchRenderer;
        private MaterialPropertyBlock propertyBlock;
        private PuffPool puffPool;
        private Action<GulalPouchProjectile> returnToPool;

        private Vector3 velocity;
        private float gravity;
        private float radius;
        private float lifetime;
        private float elapsed;
        private float dustAmount;
        private RangColor rangColor;
        private string ownerId;
        private Transform ignoredRoot;
        private LayerMask hitMask;
        private bool isActive;

        /// <summary>
        /// Initializes the projectile visual once when allocated in the pool.
        /// </summary>
        public void Initialize(Material sharedMaterial, PuffPool pool, Action<GulalPouchProjectile> onComplete)
        {
            puffPool = pool;
            returnToPool = onComplete;
            propertyBlock = new MaterialPropertyBlock();

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "PouchVisual";
            visual.transform.SetParent(transform, false);
            visual.transform.localScale = Vector3.one * 0.24f;

            Collider col = visual.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            pouchRenderer = visual.GetComponent<Renderer>();
            pouchRenderer.sharedMaterial = sharedMaterial;

            isActive = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Launches the pooled pouch with ballistic velocity and colour metadata.
        /// </summary>
        public void Launch(
            Vector3 startPosition,
            Vector3 initialVelocity,
            float gravityAcceleration,
            float castRadius,
            float maxLifetime,
            float pouchDustAmount,
            RangColor color,
            string throwerId,
            Transform throwerRoot,
            LayerMask collisionMask)
        {
            transform.position = startPosition;
            velocity = initialVelocity;
            gravity = gravityAcceleration;
            radius = castRadius;
            lifetime = maxLifetime;
            dustAmount = pouchDustAmount;
            elapsed = 0f;
            rangColor = color;
            ownerId = throwerId;
            ignoredRoot = throwerRoot;
            hitMask = collisionMask;

            UnityEngine.Color unityColor = RangColorPalette.ToUnityColor(color);
            propertyBlock.SetColor(BaseColorProperty, unityColor);
            propertyBlock.SetColor(LegacyColorProperty, unityColor);
            pouchRenderer.SetPropertyBlock(propertyBlock);

            isActive = true;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            float dt = Time.deltaTime;
            elapsed += dt;
            if (elapsed >= lifetime)
            {
                Release(transform.position, false);
                return;
            }

            Vector3 currentPos = transform.position;
            velocity.y += gravity * dt;
            Vector3 step = velocity * dt;
            float distance = step.magnitude;

            if (distance > 0.0001f)
            {
                Vector3 direction = step / distance;
                if (Physics.SphereCast(
                    currentPos,
                    radius,
                    direction,
                    out RaycastHit hit,
                    distance,
                    hitMask,
                    QueryTriggerInteraction.Ignore))
                {
                    if (ignoredRoot == null || !hit.collider.transform.IsChildOf(ignoredRoot))
                    {
                        ColorBody body = hit.collider.GetComponentInParent<ColorBody>();
                        if (body != null && ColorHitResolver.ActiveInstance != null)
                        {
                            ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                                ownerId,
                                rangColor,
                                body,
                                hit.point,
                                "gulal_pouch",
                                WeaponSaturationTable.ForTool(ToolType.Pouch)));
                        }
                        else if (body != null)
                        {
                            body.ApplyPigment(hit.point, dustAmount, rangColor, ownerId);
                        }

                        Release(hit.point, true);
                        return;
                    }
                }
            }

            transform.position = currentPos + step;
        }

        private void Release(Vector3 position, bool spawnImpactPuff)
        {
            if (spawnImpactPuff && puffPool != null)
            {
                puffPool.Spawn(position, RangColorPalette.ToUnityColor(rangColor), 1.15f);
            }

            isActive = false;
            gameObject.SetActive(false);
            returnToPool?.Invoke(this);
        }
    }
}
