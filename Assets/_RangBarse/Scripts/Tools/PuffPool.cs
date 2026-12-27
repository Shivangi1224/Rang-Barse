using System.Collections.Generic;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pre-allocated object pool for gulal puff burst visual effects.
    /// </summary>
    public class PuffPool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Material puffMaterial;

        private readonly Queue<PuffVfx> available = new Queue<PuffVfx>();
        private readonly List<PuffVfx> allInstances = new List<PuffVfx>();
        private Material runtimeMaterial;

        /// <summary>Deactivates every active puff VFX and returns all instances to the queue.</summary>
        public void ResetPool()
        {
            available.Clear();
            for (int i = 0; i < allInstances.Count; i++)
            {
                PuffVfx v = allInstances[i];
                if (v != null)
                {
                    v.gameObject.SetActive(false);
                    available.Enqueue(v);
                }
            }
        }

        private void Awake()
        {
            Material mat = puffMaterial;
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    shader = Shader.Find("Unlit/Color");
                }
                runtimeMaterial = new Material(shader);
                mat = runtimeMaterial;
            }

            int count = tuning != null ? Mathf.Max(4, tuning.PuffPoolSize) : 20;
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
        /// Spawns a pooled puff effect at the given world position.
        /// </summary>
        public void Spawn(Vector3 position, UnityEngine.Color color, float sizeScale = 1f)
        {
            PuffVfx vfx;
            if (available.Count > 0)
            {
                vfx = available.Dequeue();
            }
            else
            {
                vfx = CreateInstance(puffMaterial != null ? puffMaterial : runtimeMaterial);
            }

            float duration = tuning != null ? tuning.PuffDuration : 0.45f;
            vfx.Play(position, color, duration, sizeScale);
        }

        private PuffVfx CreateInstance(Material mat)
        {
            GameObject go = new GameObject("PuffVfx_Pooled");
            go.transform.SetParent(transform, false);
            PuffVfx vfx = go.AddComponent<PuffVfx>();
            vfx.Initialize(mat, ReturnInstance);
            allInstances.Add(vfx);
            available.Enqueue(vfx);
            return vfx;
        }

        private void ReturnInstance(PuffVfx vfx)
        {
            available.Enqueue(vfx);
        }
    }
}
