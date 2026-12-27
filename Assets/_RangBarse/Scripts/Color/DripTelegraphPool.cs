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

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Transparent");
            }

            runtimeMaterial = new Material(shader);
            runtimeMaterial.name = "Mat_DripTelegraph_Runtime";
            runtimeMaterial.SetTexture("_BaseMap", PigmentGrainTexture.GetSoftDiscTexture());
            runtimeMaterial.SetFloat("_Surface", 1f); // Transparent in URP
            runtimeMaterial.SetFloat("_Blend", 0f);   // Alpha
            runtimeMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            runtimeMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            runtimeMaterial.SetInt("_ZWrite", 0);
            runtimeMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            runtimeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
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
