using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Temporary coloured smoke or fog volume that softens visually over its lifetime
    /// and blocks AI visual tracking via zero-alloc segment-sphere checks.
    /// </summary>
    public class SmokeVisibilityVolume : MonoBehaviour
    {
        private static readonly List<SmokeVisibilityVolume> ActiveVolumes = new List<SmokeVisibilityVolume>(16);

        private float radius = 3.0f;
        private float density = 1.0f;
        private float remainingSeconds;
        private float totalDuration = 1.0f;
        private Renderer visualRenderer;
        private MaterialPropertyBlock propBlock;
        private UnityEngine.Color baseColor;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>Read-only list of all currently active smoke/fog volumes.</summary>
        public static IReadOnlyList<SmokeVisibilityVolume> AllActive => ActiveVolumes;

        public float Radius => radius;
        public float Density => density;
        public float RemainingSeconds => remainingSeconds;

        /// <summary>
        /// Returns true if the line segment from <paramref name="observer"/> to <paramref name="target"/>
        /// passes through any sufficiently dense active smoke/fog volume.
        /// </summary>
        public static bool IsLineOfSightObscured(Vector3 observer, Vector3 target, float densityThreshold = 0.25f)
        {
            for (int i = 0; i < ActiveVolumes.Count; i++)
            {
                SmokeVisibilityVolume vol = ActiveVolumes[i];
                if (vol == null || vol.density < densityThreshold)
                {
                    continue;
                }

                if (SegmentIntersectsSphere(observer, target, vol.transform.position, vol.radius))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Activates this pooled smoke/fog volume at the given world position.</summary>
        public void Activate(Vector3 worldPos, float volumeRadius, float durationSeconds, UnityEngine.Color color, Material sharedMat)
        {
            transform.position = worldPos;
            radius = Mathf.Max(0.6f, volumeRadius);
            totalDuration = Mathf.Max(0.2f, durationSeconds);
            remainingSeconds = totalDuration;
            density = 1.0f;
            baseColor = color;

            if (visualRenderer == null)
            {
                visualRenderer = GetComponent<Renderer>();
                if (visualRenderer == null)
                {
                    MeshFilter mf = gameObject.AddComponent<MeshFilter>();
                    GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    mf.sharedMesh = temp.GetComponent<MeshFilter>().sharedMesh;
                    if (Application.isPlaying)
                    {
                        Destroy(temp);
                    }
                    else
                    {
                        DestroyImmediate(temp);
                    }
                    visualRenderer = gameObject.AddComponent<MeshRenderer>();
                }
                visualRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                visualRenderer.receiveShadows = false;
            }

            if (sharedMat != null)
            {
                visualRenderer.sharedMaterial = sharedMat;
            }

            if (propBlock == null)
            {
                propBlock = new MaterialPropertyBlock();
            }

            transform.localScale = Vector3.one * (radius * 1.4f);
            gameObject.SetActive(true);
            if (!ActiveVolumes.Contains(this))
            {
                ActiveVolumes.Add(this);
            }

            ApplyVisual();
        }

        /// <summary>Immediately clears this smoke volume (used on rematch reset).</summary>
        public void Deactivate()
        {
            ActiveVolumes.Remove(this);
            remainingSeconds = 0f;
            density = 0f;
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            ActiveVolumes.Remove(this);
        }

        private void Update()
        {
            if (remainingSeconds <= 0f)
            {
                return;
            }

            remainingSeconds -= Time.deltaTime;
            if (remainingSeconds <= 0f)
            {
                Deactivate();
                return;
            }

            density = Mathf.Clamp01(remainingSeconds / totalDuration);
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (visualRenderer == null || propBlock == null)
            {
                return;
            }

            UnityEngine.Color c = baseColor;
            c.a = Mathf.Lerp(0.08f, 0.55f, density);
            visualRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorId, c);
            visualRenderer.SetPropertyBlock(propBlock);
        }

        private static bool SegmentIntersectsSphere(Vector3 a, Vector3 b, Vector3 center, float r)
        {
            Vector3 ab = b - a;
            float abLenSq = ab.sqrMagnitude;
            if (abLenSq < 0.0001f)
            {
                return (a - center).sqrMagnitude <= r * r;
            }

            float t = Mathf.Clamp01(Vector3.Dot(center - a, ab) / abLenSq);
            Vector3 closest = a + ab * t;
            return (closest - center).sqrMagnitude <= r * r;
        }
    }
}
