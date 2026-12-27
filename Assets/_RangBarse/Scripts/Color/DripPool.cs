using System.Collections.Generic;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Pre-allocated object pool for <see cref="Drip"/> instances travelling along
    /// <see cref="DripAnchor"/> chains.
    /// </summary>
    public class DripPool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private DripTelegraphPool telegraphPool;
        [SerializeField] private Material dripMaterial;
        [SerializeField] private Material trailMaterial;
        [SerializeField] private LayerMask bodyHitMask = ~0;

        private readonly Queue<Drip> available = new Queue<Drip>();
        private readonly List<Drip> allInstances = new List<Drip>();
        private Material runtimeDripMaterial;
        private Material runtimeTrailMaterial;
        private float globalSpeedMultiplier = 1.0f;

        /// <summary>Sets the active speed multiplier (1.0 normal, 1.5 during Festival).</summary>
        public void SetSpeedMultiplier(float multiplier)
        {
            globalSpeedMultiplier = Mathf.Max(0.1f, multiplier);
        }

        /// <summary>Deactivates every active drip and returns all instances to the queue.</summary>
        public void ResetPool()
        {
            available.Clear();
            for (int i = 0; i < allInstances.Count; i++)
            {
                Drip d = allInstances[i];
                if (d != null)
                {
                    d.gameObject.SetActive(false);
                    available.Enqueue(d);
                }
            }
        }

        private void Awake()
        {
            EnsureMaterials();

            int count = tuning != null ? Mathf.Max(4, tuning.DripPoolSize) : 12;
            for (int i = 0; i < count; i++)
            {
                CreateInstance();
            }
        }

        private void OnDestroy()
        {
            if (runtimeDripMaterial != null)
            {
                Destroy(runtimeDripMaterial);
            }

            if (runtimeTrailMaterial != null)
            {
                Destroy(runtimeTrailMaterial);
            }
        }

        /// <summary>
        /// Spawns and launches a pooled drip from <paramref name="sourceAnchor"/>.
        /// </summary>
        public Drip SpawnFromAnchor(
            DripAnchor sourceAnchor,
            RangColor color,
            string ownerId,
            float speedMultiplier = 1f)
        {
            if (sourceAnchor == null)
            {
                return null;
            }

            EnsureMaterials();

            Drip drip = available.Count > 0 ? available.Dequeue() : CreateInstance();

            float floorHeight = tuning != null ? tuning.FloorHeight : 4.0f;
            float secondsPerFloor = tuning != null ? tuning.SecondsPerFloor : 0.6f;
            float minLead = tuning != null ? tuning.MinTelegraphLeadTime : 0.4f;
            float hitRadius = tuning != null ? tuning.DripHitRadius : 0.45f;
            float telegraphRadius = tuning != null ? tuning.TelegraphDiscRadius : 0.65f;

            drip.Launch(
                sourceAnchor,
                color,
                ownerId,
                floorHeight,
                secondsPerFloor,
                speedMultiplier * globalSpeedMultiplier,
                minLead,
                hitRadius,
                telegraphRadius,
                bodyHitMask);

            return drip;
        }

        private void EnsureMaterials()
        {
            if (dripMaterial == null && runtimeDripMaterial == null)
            {
                Shader lit = Shader.Find("Universal Render Pipeline/Lit");
                if (lit == null)
                {
                    lit = Shader.Find("Standard");
                }
                runtimeDripMaterial = new Material(lit);
                runtimeDripMaterial.SetFloat("_Smoothness", 0.55f);
            }

            if (trailMaterial == null && runtimeTrailMaterial == null)
            {
                Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
                if (unlit == null)
                {
                    unlit = Shader.Find("Unlit/Color");
                }
                runtimeTrailMaterial = new Material(unlit);
            }
        }

        private Drip CreateInstance()
        {
            GameObject go = new GameObject("Drip_Pooled");
            go.transform.SetParent(transform, false);

            Drip drip = go.AddComponent<Drip>();
            float ribbonWidth = tuning != null ? tuning.DripRibbonWidth : 0.16f;
            drip.Initialize(
                dripMaterial != null ? dripMaterial : runtimeDripMaterial,
                trailMaterial != null ? trailMaterial : runtimeTrailMaterial,
                ribbonWidth,
                puffPool,
                telegraphPool,
                ReturnInstance);

            allInstances.Add(drip);
            available.Enqueue(drip);
            return drip;
        }

        private void ReturnInstance(Drip drip)
        {
            available.Enqueue(drip);
        }
    }
}
