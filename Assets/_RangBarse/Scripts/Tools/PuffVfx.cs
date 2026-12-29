using System;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pooled colour puff burst visual that expands and fades quickly with zero per-frame allocations.
    /// </summary>
    public class PuffVfx : MonoBehaviour
    {
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        private static readonly Vector3[] PuffDirections =
        {
            new Vector3(0.0f, 0.25f, 0.0f),
            new Vector3(0.75f, 0.35f, 0.25f),
            new Vector3(-0.70f, 0.20f, 0.35f),
            new Vector3(0.20f, 0.65f, -0.55f),
            new Vector3(-0.35f, -0.15f, -0.70f),
            new Vector3(0.35f, 0.15f, 0.72f)
        };

        private Transform[] puffs;
        private Renderer[] puffRenderers;
        private MaterialPropertyBlock propertyBlock;
        private UnityEngine.Color activeColor;
        private float elapsed;
        private float duration;
        private float scaleMultiplier;
        private Action<PuffVfx> returnToPool;
        private bool isActive;

        /// <summary>
        /// Initializes the child puff primitives once when created in the pool.
        /// </summary>
        public void Initialize(Material sharedMaterial, Action<PuffVfx> onComplete)
        {
            returnToPool = onComplete;
            propertyBlock = new MaterialPropertyBlock();

            int count = PuffDirections.Length;
            puffs = new Transform[count];
            puffRenderers = new Renderer[count];

            for (int i = 0; i < count; i++)
            {
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = "PuffNode_" + i;
                sphere.transform.SetParent(transform, false);
                sphere.transform.localPosition = Vector3.zero;
                sphere.transform.localScale = Vector3.one * 0.2f;

                Collider col = sphere.GetComponent<Collider>();
                if (col != null)
                {
                    Destroy(col);
                }

                Renderer r = sphere.GetComponent<Renderer>();
                r.sharedMaterial = sharedMaterial;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;

                puffs[i] = sphere.transform;
                puffRenderers[i] = r;
            }

            isActive = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Plays the puff burst immediately at the given world position and colour.
        /// </summary>
        public void Play(Vector3 position, UnityEngine.Color color, float effectDuration, float sizeScale)
        {
            transform.position = position;
            activeColor = color;
            duration = Mathf.Max(0.05f, effectDuration);
            scaleMultiplier = Mathf.Max(0.25f, sizeScale);
            elapsed = 0f;
            isActive = true;
            gameObject.SetActive(true);
            ApplyFrame(0f);
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            if (t >= 1f)
            {
                isActive = false;
                gameObject.SetActive(false);
                returnToPool?.Invoke(this);
                return;
            }

            ApplyFrame(t);
        }

        private void ApplyFrame(float normalizedTime)
        {
            if (puffs == null || puffRenderers == null)
            {
                isActive = false;
                gameObject.SetActive(false);
                return;
            }

            if (propertyBlock == null)
            {
                propertyBlock = new MaterialPropertyBlock();
            }

            float easeOut = 1f - (1f - normalizedTime) * (1f - normalizedTime);
            float radius = easeOut * 0.65f * scaleMultiplier;
            float nodeScale = Mathf.Lerp(0.18f, 0.42f, easeOut) * (1f - normalizedTime * 0.65f) * scaleMultiplier;
            float alpha = Mathf.Clamp01(1f - normalizedTime);

            UnityEngine.Color tint = activeColor;
            tint.a = alpha;

            propertyBlock.SetColor(BaseColorProperty, tint);
            propertyBlock.SetColor(LegacyColorProperty, tint);

            for (int i = 0; i < puffs.Length; i++)
            {
                if (puffs[i] == null || i >= puffRenderers.Length || puffRenderers[i] == null)
                {
                    continue;
                }

                puffs[i].localPosition = PuffDirections[i] * radius + Vector3.up * (easeOut * 0.25f * scaleMultiplier);
                puffs[i].localScale = Vector3.one * Mathf.Max(0.01f, nodeScale);
                puffRenderers[i].SetPropertyBlock(propertyBlock);
            }
        }
    }
}
