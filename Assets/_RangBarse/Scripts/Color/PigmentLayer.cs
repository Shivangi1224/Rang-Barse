using System;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Holds dry dust state on a surface (amount 0..1, one colour, one owner) and wakes
    /// into a single drip when wetness reaches the threshold defined in <see cref="GameTuning"/>.
    /// </summary>
    public class PigmentLayer : MonoBehaviour, IPigmentTarget
    {
        public const float DefaultWakeThreshold = 0.5f;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");
        private static readonly int SmoothnessProperty = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicProperty = Shader.PropertyToID("_Metallic");

        [SerializeField] private string surfaceId = "Surface";
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Renderer surfaceRenderer;
        [SerializeField] private Transform dustOverlayTransform;
        [SerializeField] private Renderer dustOverlayRenderer;
        [SerializeField] private DripAnchor sourceAnchor;
        [SerializeField] private DripPool dripPool;
        [SerializeField] private Vector3 dustFullLocalScale = Vector3.one;

        [Header("Debug / Readout")]
        [SerializeField, Range(0f, 1f)] private float dustAmount;
        [SerializeField] private RangColor dustColor = RangColor.None;
        [SerializeField] private string ownerId = string.Empty;
        [SerializeField] private float wetness;

        private MaterialPropertyBlock propertyBlock;
        private UnityEngine.Color baseSurfaceColor = new UnityEngine.Color(0.75f, 0.72f, 0.68f, 1f);
        private RangColor dripTintColor = RangColor.None;
        private string dripTintOwnerId = string.Empty;
        private bool initialized;

        /// <summary>Raised whenever dust amount, colour, or owner changes.</summary>
        public event Action<PigmentLayer> OnDustChanged;

        /// <summary>Raised once when wetness wakes a dusty surface and empties it.</summary>
        public event Action<PigmentWakeEvent> OnWoken;

        public string SurfaceId => surfaceId;
        public float DustAmount => dustAmount;
        public RangColor DustColor => dustColor;
        public string OwnerId => ownerId ?? string.Empty;
        public float Wetness => wetness;
        public float WakeThreshold => tuning != null ? tuning.DustWakeThreshold : DefaultWakeThreshold;
        public DripAnchor SourceAnchor => sourceAnchor;
        public RangColor DripTintColor => dripTintColor;
        public string DripTintOwnerId => dripTintOwnerId ?? string.Empty;

        private void Awake()
        {
            EnsureInitialized();
            RefreshVisuals();
        }

        /// <summary>
        /// Adds dry dust to this surface, clamping to 0..1. Latest thrower replaces colour and owner.
        /// </summary>
        public void AddDust(float amount, RangColor color, string throwerId)
        {
            if (amount <= 0f)
            {
                return;
            }

            EnsureInitialized();

            dustAmount = Mathf.Clamp01(dustAmount + amount);
            dustColor = color;
            ownerId = throwerId ?? string.Empty;

            RefreshVisuals();
            OnDustChanged?.Invoke(this);
        }

        /// <summary>
        /// Applies wetness to this surface. If dusty and wetness reaches the wake threshold,
        /// the surface empties and emits one wake event (releasing one pooled drip if wired).
        /// Returns true if the surface woke on this call.
        /// </summary>
        public bool Wet(float amount)
        {
            if (amount <= 0f)
            {
                return false;
            }

            EnsureInitialized();

            wetness += amount;

            if (dustAmount <= 0f || wetness < WakeThreshold)
            {
                return false;
            }

            RangColor wokeColor = dustColor;
            string wokeOwner = ownerId ?? string.Empty;
            float previousDust = dustAmount;
            Vector3 wakePos = sourceAnchor != null ? sourceAnchor.transform.position : transform.position;

            // Empty the surface before raising events so listeners observe clean post-wake state.
            dustAmount = 0f;
            wetness = 0f;
            dustColor = RangColor.None;
            ownerId = string.Empty;

            RefreshVisuals();
            OnDustChanged?.Invoke(this);

            PigmentWakeEvent wakeEvent = new PigmentWakeEvent(
                this,
                wokeColor,
                wokeOwner,
                previousDust,
                sourceAnchor,
                wakePos);

            OnWoken?.Invoke(wakeEvent);

            if (dripPool != null && sourceAnchor != null)
            {
                dripPool.SpawnFromAnchor(sourceAnchor, wokeColor, wokeOwner);
            }

            return true;
        }

        /// <inheritdoc />
        public void ApplyPigment(Vector3 worldHitPoint, float dustAmount, RangColor color, string ownerId)
        {
            AddDust(dustAmount, color, ownerId);
        }

        /// <inheritdoc />
        public bool ApplyWet(float amount)
        {
            return Wet(amount);
        }

        /// <summary>
        /// Repaints this surface with colour carried by a passing drip without adding dry dust.
        /// </summary>
        public void ApplyDripColor(RangColor color, string dripOwnerId)
        {
            EnsureInitialized();

            dripTintColor = color;
            dripTintOwnerId = dripOwnerId ?? string.Empty;
            RefreshVisuals();
        }

        /// <summary>
        /// Clears all dust, wetness, colour, and owner metadata.
        /// </summary>
        public void Clear()
        {
            EnsureInitialized();

            dustAmount = 0f;
            wetness = 0f;
            dustColor = RangColor.None;
            ownerId = string.Empty;
            dripTintColor = RangColor.None;
            dripTintOwnerId = string.Empty;
            RefreshVisuals();
            OnDustChanged?.Invoke(this);
        }

        /// <summary>
        /// Assigns scene references in code for setup scripts or tests.
        /// </summary>
        public void ConfigureReferences(
            string id,
            GameTuning gameTuning,
            Renderer targetSurfaceRenderer,
            Transform overlayTransform,
            Renderer overlayRenderer,
            DripAnchor anchor,
            DripPool pool,
            Vector3 fullOverlayScale)
        {
            surfaceId = id;
            tuning = gameTuning;
            surfaceRenderer = targetSurfaceRenderer;
            dustOverlayTransform = overlayTransform;
            dustOverlayRenderer = overlayRenderer;
            sourceAnchor = anchor;
            dripPool = pool;
            dustFullLocalScale = fullOverlayScale;
            initialized = false;
            EnsureInitialized();
            RefreshVisuals();
        }

        private void EnsureInitialized()
        {
            if (propertyBlock == null)
            {
                propertyBlock = new MaterialPropertyBlock();
            }

            if (initialized)
            {
                return;
            }

            initialized = true;

            if (surfaceRenderer == null)
            {
                surfaceRenderer = GetComponent<Renderer>();
            }

            if (surfaceRenderer != null && surfaceRenderer.sharedMaterial != null)
            {
                Material mat = surfaceRenderer.sharedMaterial;
                if (mat.HasProperty(BaseColorProperty))
                {
                    baseSurfaceColor = mat.GetColor(BaseColorProperty);
                }
                else if (mat.HasProperty(LegacyColorProperty))
                {
                    baseSurfaceColor = mat.GetColor(LegacyColorProperty);
                }
            }
        }

        private void RefreshVisuals()
        {
            if (propertyBlock == null)
            {
                return;
            }

            // Base surface shows faint drip tint or subtle dry-dust tint.
            if (surfaceRenderer != null)
            {
                UnityEngine.Color tint = baseSurfaceColor;
                if (dripTintColor != RangColor.None)
                {
                    tint = UnityEngine.Color.Lerp(baseSurfaceColor, RangColorPalette.ToUnityColor(dripTintColor), 0.72f);
                }

                if (dustAmount > 0f && dustColor != RangColor.None)
                {
                    tint = UnityEngine.Color.Lerp(tint, RangColorPalette.ToUnityColor(dustColor), dustAmount * 0.45f);
                }

                surfaceRenderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(BaseColorProperty, tint);
                propertyBlock.SetColor(LegacyColorProperty, tint);
                if (dustAmount > 0f)
                {
                    propertyBlock.SetFloat(SmoothnessProperty, 0.02f);
                    propertyBlock.SetFloat(MetallicProperty, 0f);
                }
                surfaceRenderer.SetPropertyBlock(propertyBlock);
            }

            // Grainy matte dust coat grows visibly with dustAmount.
            if (dustOverlayTransform != null && dustOverlayRenderer != null)
            {
                bool showOverlay = dustAmount > 0.001f && dustColor != RangColor.None;
                dustOverlayRenderer.enabled = showOverlay;

                if (showOverlay)
                {
                    float growth = Mathf.Lerp(0.32f, 1.0f, dustAmount);
                    float thickness = Mathf.Lerp(0.35f, 1.0f, dustAmount);
                    dustOverlayTransform.localScale = new Vector3(
                        dustFullLocalScale.x * growth,
                        dustFullLocalScale.y * growth,
                        dustFullLocalScale.z * thickness);

                    UnityEngine.Color dustyColor = UnityEngine.Color.Lerp(
                        RangColorPalette.ToUnityColor(dustColor),
                        new UnityEngine.Color(0.92f, 0.90f, 0.86f, 1f),
                        0.12f);

                    dustOverlayRenderer.GetPropertyBlock(propertyBlock);
                    propertyBlock.SetColor(BaseColorProperty, dustyColor);
                    propertyBlock.SetColor(LegacyColorProperty, dustyColor);
                    propertyBlock.SetFloat(SmoothnessProperty, 0.0f);
                    propertyBlock.SetFloat(MetallicProperty, 0f);
                    dustOverlayRenderer.SetPropertyBlock(propertyBlock);
                }
            }
        }
    }
}
