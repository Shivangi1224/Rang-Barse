using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pre-allocated object pool for <see cref="GulalPouchProjectile"/> instances.
    /// </summary>
    public class GulalPouchPool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private Material pouchMaterial;

        private readonly Queue<GulalPouchProjectile> available = new Queue<GulalPouchProjectile>();
        private readonly List<GulalPouchProjectile> allInstances = new List<GulalPouchProjectile>();
        private Material runtimeMaterial;

        /// <summary>Deactivates every active pooled pouch and returns all instances to the queue.</summary>
        public void ResetPool()
        {
            available.Clear();
            for (int i = 0; i < allInstances.Count; i++)
            {
                GulalPouchProjectile p = allInstances[i];
                if (p != null)
                {
                    p.gameObject.SetActive(false);
                    available.Enqueue(p);
                }
            }
        }

        private void Awake()
        {
            Material mat = pouchMaterial;
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }
                runtimeMaterial = new Material(shader);
                mat = runtimeMaterial;
            }

            int count = tuning != null ? Mathf.Max(4, tuning.PouchPoolSize) : 16;
            for (int i = 0; i < count; i++)
            {
                CreateInstance(mat);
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
        /// Acquires and launches a pooled gulal pouch projectile.
        /// </summary>
        public GulalPouchProjectile Launch(
            Vector3 startPosition,
            Vector3 initialVelocity,
            RangColor color,
            string ownerId,
            Transform throwerRoot,
            LayerMask hitMask)
        {
            GulalPouchProjectile projectile;
            if (available.Count > 0)
            {
                projectile = available.Dequeue();
            }
            else
            {
                projectile = CreateInstance(pouchMaterial != null ? pouchMaterial : runtimeMaterial);
            }

            float gravity = tuning != null ? tuning.PouchGravity : -18f;
            float radius = tuning != null ? tuning.PouchRadius : 0.14f;
            float lifetime = tuning != null ? tuning.PouchMaxLifetime : 3.5f;
            float dustAmount = tuning != null ? tuning.PouchDustAmount : 0.34f;

            projectile.Launch(startPosition, initialVelocity, gravity, radius, lifetime, dustAmount, color, ownerId, throwerRoot, hitMask);
            return projectile;
        }

        private GulalPouchProjectile CreateInstance(Material mat)
        {
            GameObject go = new GameObject("GulalPouch_Pooled");
            go.transform.SetParent(transform, false);
            GulalPouchProjectile projectile = go.AddComponent<GulalPouchProjectile>();
            projectile.Initialize(mat, puffPool, ReturnInstance);
            allInstances.Add(projectile);
            available.Enqueue(projectile);
            return projectile;
        }

        private void ReturnInstance(GulalPouchProjectile projectile)
        {
            available.Enqueue(projectile);
        }
    }
}
