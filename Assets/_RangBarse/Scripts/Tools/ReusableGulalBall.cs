using System;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Throwable, bouncing, reusable gulal ball (Weapon 18).
    /// Applies colour on impact, falls naturally with physics, and remains collectible for reuse.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class ReusableGulalBall : MonoBehaviour
    {
        [SerializeField] private float dustAmount = 0.40f;
        [SerializeField] private float pickupRadius = 1.6f;

        private Rigidbody rb;
        private SphereCollider col;
        private Renderer ballRenderer;
        private MaterialPropertyBlock propBlock;
        private RangColor activeColor = RangColor.Magenta;
        private string ownerId = "You";
        private bool isThrown;
        private bool isCollectible;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>Raised when a player picks this ball back up for reuse.</summary>
        public event Action<ReusableGulalBall> OnCollected;

        public bool IsCollectible => isCollectible;
        public bool IsThrown => isThrown;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
            if (col == null) col = GetComponent<SphereCollider>();
            if (ballRenderer == null) ballRenderer = GetComponent<Renderer>();
            if (propBlock == null) propBlock = new MaterialPropertyBlock();
            if (col != null) col.radius = 0.14f;
            if (rb != null) rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        /// <summary>Launches the ball from <paramref name="origin"/> with <paramref name="velocity"/>.</summary>
        public void Throw(Vector3 origin, Vector3 velocity, RangColor color, string throwerId, Material sharedMat = null)
        {
            EnsureInitialized();
            activeColor = color;
            ownerId = throwerId;
            isThrown = true;
            isCollectible = false;

            transform.position = origin;
            gameObject.SetActive(true);

            if (sharedMat != null && ballRenderer != null)
            {
                ballRenderer.sharedMaterial = sharedMat;
            }

            if (ballRenderer != null)
            {
                ballRenderer.GetPropertyBlock(propBlock);
                propBlock.SetColor(BaseColorId, RangColorPalette.ToUnityColor(color));
                ballRenderer.SetPropertyBlock(propBlock);
            }

            if (rb != null)
            {
                rb.linearVelocity = velocity;
                rb.angularVelocity = UnityEngine.Random.insideUnitSphere * 6f;
            }
        }

        /// <summary>Checks whether a collector at <paramref name="collectorPos"/> can retrieve this ball.</summary>
        public bool TryCollect(Vector3 collectorPos)
        {
            if (!isCollectible)
            {
                return false;
            }

            EnsureInitialized();
            float distSq = (collectorPos - transform.position).sqrMagnitude;
            if (distSq > pickupRadius * pickupRadius)
            {
                return false;
            }

            isCollectible = false;
            isThrown = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            gameObject.SetActive(false);
            OnCollected?.Invoke(this);
            return true;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isThrown)
            {
                return;
            }

            ContactPoint cp = collision.GetContact(0);
            ColorBody body = collision.collider.GetComponentInParent<ColorBody>();
            if (body != null && ColorHitResolver.ActiveInstance != null)
            {
                ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                    ownerId,
                    activeColor,
                    body,
                    cp.point,
                    "reusable_gulal_ball",
                    WeaponSaturationTable.ForColourWeapon(ColourWeaponType.ReusableGulalBall)));
            }
            else if (body != null)
            {
                body.ApplyPigment(cp.point, dustAmount, activeColor, ownerId);
            }

            // Allow bounce & mark as collectible once it impacts!
            isCollectible = true;
        }
    }
}
