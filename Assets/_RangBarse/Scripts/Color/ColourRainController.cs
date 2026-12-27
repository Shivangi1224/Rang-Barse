using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Lightweight Festival colour rain effect covering the courtyard using a single
    /// world-space ParticleSystem. Starts during Festival and clears cleanly on reset.
    /// </summary>
    public class ColourRainController : MonoBehaviour
    {
        [SerializeField] private float courtyardWidth = 28f;
        [SerializeField] private float emitHeight = 10f;
        [SerializeField] private float emissionRate = 80f;
        [SerializeField] private Material rainMaterial;

        private ParticleSystem rainParticles;
        private bool isRaining;

        public bool IsRaining => isRaining;

        private void Awake()
        {
            EnsureParticleSystem();
        }

        /// <summary>Starts the colourful Festival rain over the courtyard.</summary>
        public void StartRain()
        {
            EnsureParticleSystem();
            if (isRaining)
            {
                return;
            }

            isRaining = true;
            rainParticles.Play();
        }

        /// <summary>Stops the colour rain and clears all active droplets.</summary>
        public void StopRain(bool clearExisting = true)
        {
            isRaining = false;
            if (rainParticles == null)
            {
                return;
            }

            rainParticles.Stop(
                true,
                clearExisting ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
        }

        private void EnsureParticleSystem()
        {
            if (rainParticles != null)
            {
                return;
            }

            GameObject go = new GameObject("ColourRain_Particles");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, emitHeight, 0f);

            rainParticles = go.AddComponent<ParticleSystem>();
            rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = rainParticles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 2.4f;
            main.startSpeed = 5.5f;
            main.gravityModifier = 0.65f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
            main.maxParticles = 260;

            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(RangColorPalette.ToUnityColor(RangColor.Magenta), 0.0f),
                    new GradientColorKey(RangColorPalette.ToUnityColor(RangColor.Yellow),  0.33f),
                    new GradientColorKey(RangColorPalette.ToUnityColor(RangColor.Blue),    0.66f),
                    new GradientColorKey(RangColorPalette.ToUnityColor(RangColor.Green),   1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(0.85f, 0f),
                    new GradientAlphaKey(0.85f, 1f)
                });
            main.startColor = new ParticleSystem.MinMaxGradient(gradient);

            var emission = rainParticles.emission;
            emission.rateOverTime = emissionRate;

            var shape = rainParticles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(courtyardWidth, 0.2f, courtyardWidth);
            shape.rotation = new Vector3(180f, 0f, 0f); // Emit downward

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (rainMaterial != null)
            {
                renderer.sharedMaterial = rainMaterial;
            }
            else
            {
                Debug.LogWarning("[ColourRainController] Missing rainMaterial asset; assign a URP Particles/Unlit material.", this);
                renderer.enabled = false;
            }
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
