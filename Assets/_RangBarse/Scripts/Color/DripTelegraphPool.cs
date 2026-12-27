using System.Collections.Generic;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Pre-allocated object pool for <see cref="DripTelegraph"/> soft landing discs.
    /// </summary>
    public class DripTelegraphPool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Material telegraphMaterial;

        private readonly Queue<DripTelegraph> available = new Queue<DripTelegraph>();
        private readonly List<DripTelegraph> allInstances = new List<DripTelegraph>();
        private Material runtimeMaterial;

        /// <summary>Hides every active landing telegraph disc and returns all instances to the queue.</summary>
        public void ResetPool()
        {
            available.Clear();
            for (int i = 0; i < allInstances.Count; i++)
            {
                DripTelegraph t = allInstances[i];
                if (t != null)
                {
                    t.gameObject.SetActive(false);
                    available.Enqueue(t);
                }
            }
        }

        private void Awake()
        {
            EnsureMaterial();

            int count = tuning != null ? Mathf.Max(4, tuning.DripTelegraphPoolSize) : 12;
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
        /// Shows a pooled soft landing disc at <paramref name="landingPosition"/> in the drip's colour.
        /// </summary>
        public DripTelegraph Show(Vector3 landingPosition, RangColor color, float radius, float expectedDuration)
        {
            EnsureMaterial();
            DripTelegraph telegraph = available.Count > 0 ? available.Dequeue() : CreateInstance();
            telegraph.Show(landingPosition, color, radius, expectedDuration);
            return telegraph;
        }

        private void EnsureMaterial()
        {
            if (telegraphMaterial != null || runtimeMaterial != null)
            {
                return;
            }

            Debug.LogWarning("[DripTelegraphPool] Missing telegraphMaterial asset; assign a transparent URP Unlit material.", this);
        }

        private DripTelegraph CreateInstance()
        {
            GameObject go = new GameObject("DripTelegraph_Pooled");
            go.transform.SetParent(transform, false);
            DripTelegraph telegraph = go.AddComponent<DripTelegraph>();
            telegraph.Initialize(telegraphMaterial != null ? telegraphMaterial : runtimeMaterial, ReturnInstance);
            allInstances.Add(telegraph);
            available.Enqueue(telegraph);
            return telegraph;
        }

        private void ReturnInstance(DripTelegraph telegraph)
        {
            available.Enqueue(telegraph);
        }
    }
}
