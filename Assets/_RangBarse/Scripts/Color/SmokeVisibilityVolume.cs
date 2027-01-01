using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Temporary coloured smoke or fog volume rendered as soft, drifting translucent particles
    /// (never a giant solid opaque sphere) that softens over its lifetime and blocks AI visual
    /// tracking via zero-alloc segment-sphere checks.
    /// </summary>
    public class SmokeVisibilityVolume : MonoBehaviour
    {
        private static readonly List<SmokeVisibilityVolume> ActiveVolumes = new List<SmokeVisibilityVolume>(16);

        private float radius = 3.0f;
        private float density = 1.0f;
        private float remainingSeconds;
        private float totalDuration = 1.0f;
        private ParticleSystem smokeParticles;
        private Material particleMaterial;
        private UnityEngine.Color baseColor;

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

        /// <summary>Activates this pooled soft particle smoke cloud at the given world position.</summary>
        public void Activate(Vector3 worldPos, float volumeRadius, float durationSeconds, UnityEngine.Color color, Material sharedMat)
        {
            transform.position = worldPos;
            transform.localScale = Vector3.one;
            radius = Mathf.Max(0.6f, volumeRadius);
            totalDuration = Mathf.Max(0.2f, durationSeconds);
            remainingSeconds = totalDuration;
            density = 1.0f;
            baseColor = color;

            // Hide any legacy opaque sphere MeshRenderer so zero giant solid coloured balls ever appear.
            MeshRenderer legacyMr = GetComponent<MeshRenderer>();
            if (legacyMr != null)
            {
                legacyMr.enabled = false;
            }

            EnsureParticleCloud(sharedMat);
            ConfigureParticleEmission(color);

            gameObject.SetActive(true);
            if (!ActiveVolumes.Contains(this))
            {
                ActiveVolumes.Add(this);
            }

            if (smokeParticles != null)
            {
                smokeParticles.Clear();
                smokeParticles.Play();
            }
        }

        /// <summary>Immediately clears this smoke volume (used on rematch reset).</summary>
        public void Deactivate()
        {
            ActiveVolumes.Remove(this);
            remainingSeconds = 0f;
            density = 0f;
            if (smokeParticles != null)
            {
                smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            ActiveVolumes.Remove(this);
        }

        private void OnDestroy()
        {
            if (particleMaterial != null)
            {
                Destroy(particleMaterial);
            }
        }

        private void EnsureParticleCloud(Material sharedMat)
        {
            if (smokeParticles != null)
            {
                return;
            }

            smokeParticles = GetComponent<ParticleSystem>();
            if (smokeParticles == null)
            {
                smokeParticles = gameObject.AddComponent<ParticleSystem>();
            }

            var main = smokeParticles.main;
            main.loop = true;
            main.playOnAwake = false;
            main.maxParticles = 28;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.75f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.55f, 1.15f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.05f;

            var emission = smokeParticles.emission;
            emission.rateOverTime = 12f;

            var shape = smokeParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = Mathf.Clamp(radius * 0.48f, 0.4f, 1.6f);

            var colorOverLifetime = smokeParticles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(UnityEngine.Color.white, 0f), new GradientColorKey(UnityEngine.Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.28f, 0.25f), new GradientAlphaKey(0.16f, 0.7f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = g;

            ParticleSystemRenderer psr = GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                psr.receiveShadows = false;
                if (particleMaterial == null)
                {
                    Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                    if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
                    if (sh == null) sh = Shader.Find("Universal Render Pipeline/Unlit");
                    if (sh != null)
                    {
                        particleMaterial = new Material(sh);
                        particleMaterial.name = "Mat_HoliSmokePuff_Runtime";
                        particleMaterial.SetFloat("_Surface", 1f);
                        particleMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                        particleMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                        particleMaterial.SetInt("_ZWrite", 0);
                        particleMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                        particleMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    }
                }
                psr.sharedMaterial = particleMaterial != null ? particleMaterial : sharedMat;
            }
        }

        private void ConfigureParticleEmission(UnityEngine.Color color)
        {
            if (smokeParticles == null)
            {
                return;
            }

            UnityEngine.Color soft = new UnityEngine.Color(color.r, color.g, color.b, 0.30f);
            var main = smokeParticles.main;
            main.startColor = soft;

            var shape = smokeParticles.shape;
            shape.radius = Mathf.Clamp(radius * 0.45f, 0.4f, 1.5f);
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
            if (smokeParticles != null)
            {
                var emission = smokeParticles.emission;
                emission.rateOverTime = 12f * density;
            }
        }

        private static bool SegmentIntersectsSphere(Vector3 a, Vector3 b, Vector3 center, float sphereRadius)
        {
            Vector3 ab = b - a;
            float abLenSq = ab.sqrMagnitude;
            if (abLenSq < 0.0001f)
            {
                return (a - center).sqrMagnitude <= sphereRadius * sphereRadius;
            }

            float t = Mathf.Clamp01(Vector3.Dot(center - a, ab) / abLenSq);
            Vector3 closest = a + ab * t;
            return (closest - center).sqrMagnitude <= sphereRadius * sphereRadius;
        }
    }
}
