using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pre-allocated object pool for rigidbody <see cref="WaterBalloonProjectile"/> instances.
    /// </summary>
    public class WaterBalloonPool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private Material balloonMaterial;

        private readonly Queue<WaterBalloonProjectile> available = new Queue<WaterBalloonProjectile>();
        private readonly List<WaterBalloonProjectile> allInstances = new List<WaterBalloonProjectile>();
        private Material runtimeMaterial;

        /// <summary>Deactivates every active pooled balloon and returns all instances to the queue.</summary>
        public void ResetPool()
        {
            available.Clear();
            for (int i = 0; i < allInstances.Count; i++)
            {
                WaterBalloonProjectile b = allInstances[i];
                if (b != null)
                {
                    Rigidbody rb = b.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.linearVelocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                    }
                    b.gameObject.SetActive(false);
                    available.Enqueue(b);
                }
            }
        }

        private void Awake()
        {
            EnsureMaterial();

            int count = tuning != null ? Mathf.Max(4, tuning.BalloonPoolSize) : 10;
            for (int i = 0; i < count; i++)
            {
                CreateInstance();
            }
        }

        private void OnDestroy()
        {
            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
            }
        }

        /// <summary>
        /// Acquires and launches a pooled water balloon projectile.
        /// </summary>
        public WaterBalloonProjectile Launch(
            Vector3 startPosition,
            Vector3 initialVelocity,
            RangColor color,
            string ownerId,
            Transform throwerRoot,
            LayerMask burstMask)
        {
            EnsureMaterial();

            WaterBalloonProjectile balloon = available.Count > 0 ? available.Dequeue() : CreateInstance();

            float radius = tuning != null ? tuning.BalloonRadius : 0.16f;
            float burstRadius = tuning != null ? tuning.BalloonBurstRadius : 3.2f;
            float wetAmount = tuning != null ? tuning.BalloonWetAmount : 1.0f;
            float maxLifetime = tuning != null ? tuning.BalloonMaxLifetime : 4.0f;

            balloon.Launch(
                startPosition,
                initialVelocity,
                radius,
                burstRadius,
                wetAmount,
                maxLifetime,
                color,
                ownerId,
                throwerRoot,
                burstMask);

            return balloon;
        }

        private void EnsureMaterial()
        {
            if (balloonMaterial != null || runtimeMaterial != null)
            {
                return;
            }

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null)
            {
                lit = Shader.Find("Standard");
            }
            runtimeMaterial = new Material(lit);
            runtimeMaterial.SetFloat("_Smoothness", 0.7f);
        }

        private WaterBalloonProjectile CreateInstance()
        {
            GameObject go = new GameObject("WaterBalloon_Pooled");
            go.transform.SetParent(transform, false);
            WaterBalloonProjectile balloon = go.AddComponent<WaterBalloonProjectile>();
            balloon.Initialize(balloonMaterial != null ? balloonMaterial : runtimeMaterial, puffPool, ReturnInstance);
            allInstances.Add(balloon);
            available.Enqueue(balloon);
            return balloon;
        }

        private void ReturnInstance(WaterBalloonProjectile balloon)
        {
            available.Enqueue(balloon);
        }
    }
}
