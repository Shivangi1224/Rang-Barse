using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Soft ground disc shown at a drip's predicted landing point in the drip's own colour
    /// at least 0.4 s before arrival. Never uses a red warning flash.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class DripTelegraph : MonoBehaviour
    {
        private static readonly List<DripTelegraph> activeTelegraphs = new List<DripTelegraph>(16);

        /// <summary>Currently active landing telegraph discs (for AI evasion checks without FindObjectsByType).</summary>
        public static IReadOnlyList<DripTelegraph> ActiveTelegraphs => activeTelegraphs;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        private Renderer discRenderer;
        private MaterialPropertyBlock propertyBlock;
        private Action<DripTelegraph> returnToPool;

        private UnityEngine.Color baseColor;
        private float targetRadius;
        private float progress;
        private bool fadingOut;
        private float fadeElapsed;
        private const float FadeOutDuration = 0.25f;

        public float TargetRadius => targetRadius;
        public bool IsActiveWarning => gameObject.activeInHierarchy && !fadingOut;

        /// <summary>
        /// Initializes the horizontal soft disc quad once when pooled.
        /// </summary>
        public void Initialize(Material sharedMaterial, Action<DripTelegraph> onComplete)
        {
            returnToPool = onComplete;
            propertyBlock = new MaterialPropertyBlock();

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "TelegraphDisc";
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = Vector3.zero;
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            Collider col = quad.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            discRenderer = quad.GetComponent<Renderer>();
            discRenderer.sharedMaterial = sharedMaterial;
            discRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            discRenderer.receiveShadows = false;

            gameObject.SetActive(false);
        }

        /// <summary>
        /// Displays the soft disc immediately at the predicted landing position.
        /// </summary>
        public void Show(Vector3 landingPosition, RangColor color, float radius, float expectedDuration)
        {
            transform.position = landingPosition + Vector3.up * 0.03f;
            baseColor = RangColorPalette.ToUnityColor(color);
            targetRadius = Mathf.Max(0.25f, radius);
            progress = 0f;
            fadingOut = false;
            fadeElapsed = 0f;

            gameObject.SetActive(true);
            if (!activeTelegraphs.Contains(this))
            {
                activeTelegraphs.Add(this);
            }
            ApplyVisual(0f, 0.35f);
        }

        private void OnDisable()
        {
            activeTelegraphs.Remove(this);
        }

        /// <summary>
        /// Updates the soft disc size and gentle opacity as arrival approaches (0..1).
        /// </summary>
        public void SetProgress(float normalizedProgress)
        {
            if (fadingOut)
            {
                return;
            }

            progress = Mathf.Clamp01(normalizedProgress);
            float alpha = Mathf.Lerp(0.32f, 0.68f, progress);
            ApplyVisual(progress, alpha);
        }

        /// <summary>
        /// Smoothly fades out the disc after the drip splashes and returns it to the pool.
        /// </summary>
        public void TriggerArrivalFade()
        {
            fadingOut = true;
            fadeElapsed = 0f;
        }

        private void Update()
        {
            if (!fadingOut)
            {
                return;
            }

            fadeElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(fadeElapsed / FadeOutDuration);
            float alpha = Mathf.Lerp(0.55f, 0f, t);
            ApplyVisual(1f, alpha);

            if (t >= 1f)
            {
                fadingOut = false;
                gameObject.SetActive(false);
                returnToPool?.Invoke(this);
            }
        }

        private void ApplyVisual(float normalizedProgress, float alpha)
        {
            float diameter = Mathf.Lerp(targetRadius * 1.15f, targetRadius * 2.0f, normalizedProgress);
            transform.localScale = new Vector3(diameter, 1f, diameter);

            UnityEngine.Color tint = baseColor;
            tint.a = alpha;

            propertyBlock.SetColor(BaseColorProperty, tint);
            propertyBlock.SetColor(LegacyColorProperty, tint);
            discRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
