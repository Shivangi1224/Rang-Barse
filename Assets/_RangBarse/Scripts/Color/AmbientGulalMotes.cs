using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Soft sunlit gulal dust motes drifting gently through the morning courtyard air.
    /// Zero per-frame allocations; never flashes the screen.
    /// </summary>
    public class AmbientGulalMotes : MonoBehaviour
    {
        [SerializeField] private float courtyardSpread = 24f;
        [SerializeField] private float maxParticles = 48;
        [SerializeField] private float emissionRate = 7f;
        [SerializeField] private Material particleMaterial;

        private ParticleSystem motes;

        private void Awake()
        {
            CreateMotes();
        }

        private void CreateMotes()
        {
            if (motes != null)
            {
                return;
            }

            GameObject go = new GameObject("AmbientGulalMotes_Particles");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 3.2f, 0f);

            motes = go.AddComponent<ParticleSystem>();
            var main = motes.main;
            main.playOnAwake = true;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            main.gravityModifier = -0.02f;
            main.maxParticles = Mathf.RoundToInt(maxParticles);

            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new UnityEngine.Color(0.95f, 0.63f, 0.03f), 0.0f),
                    new GradientColorKey(new UnityEngine.Color(0.91f, 0.28f, 0.54f), 0.35f),
                    new GradientColorKey(new UnityEngine.Color(0.98f, 0.85f, 0.40f), 0.7f),
                    new GradientColorKey(new UnityEngine.Color(0.49f, 0.78f, 0.89f), 1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(0.0f, 0.0f),
                    new GradientAlphaKey(0.38f, 0.25f),
                    new GradientAlphaKey(0.32f, 0.75f),
                    new GradientAlphaKey(0.0f, 1.0f)
                });
            main.startColor = new ParticleSystem.MinMaxGradient(gradient);

            var emission = motes.emission;
            emission.rateOverTime = emissionRate;

            var shape = motes.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(courtyardSpread, 4.5f, courtyardSpread);

            var rend = go.GetComponent<ParticleSystemRenderer>();
            if (particleMaterial != null)
            {
                rend.sharedMaterial = particleMaterial;
            }
            else
            {
                Debug.LogWarning("[AmbientGulalMotes] Missing particleMaterial asset; assign a URP Particles/Unlit material.", this);
                rend.enabled = false;
            }
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;
        }
    }
}
