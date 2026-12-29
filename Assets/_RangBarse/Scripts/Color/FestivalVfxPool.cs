using System.Collections.Generic;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Pooled, comfort-safe particle VFX system for Rang Barse.
    /// Caps particle counts to avoid transparent overdraw, respects <see cref="UISettingsStore.ReducedScreenEffects"/>,
    /// uses zero <c>Shader.Find</c> calls (borrowing real URP material assets), and resets cleanly between matches.
    /// </summary>
    public class FestivalVfxPool : MonoBehaviour
    {
        private sealed class PooledEmitter
        {
            public GameObject GameObject;
            public ParticleSystem Particles;
            public ParticleSystemRenderer Renderer;
            public float ReturnAtTime;
            public bool InUse;
        }

        [SerializeField] private int poolSize = 20;
        [SerializeField] private Material sharedParticleMaterial;

        private readonly List<PooledEmitter> pool = new List<PooledEmitter>(24);
        private readonly ParticleSystem.EmitParams emitScratch = new ParticleSystem.EmitParams();
        private bool initialized;

        public int PoolSize => pool.Count;

        /// <summary>Initializes the pooled particle emitters once using a real URP material.</summary>
        public void Initialize(Material fallbackMaterial)
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            if (sharedParticleMaterial == null)
            {
                sharedParticleMaterial = fallbackMaterial;
            }

            int count = Mathf.Clamp(poolSize, 8, 32);
            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject("FestivalVFX_" + i);
                go.transform.SetParent(transform, false);

                ParticleSystem ps = go.AddComponent<ParticleSystem>();
                ParticleSystem.MainModule main = ps.main;
                main.playOnAwake = false;
                main.loop = false;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.maxParticles = 40;
                main.gravityModifier = 0.6f;

                ParticleSystem.EmissionModule emission = ps.emission;
                emission.enabled = false;

                ParticleSystem.ShapeModule shape = ps.shape;
                shape.enabled = false;

                ParticleSystem.ColorOverLifetimeModule colLife = ps.colorOverLifetime;
                colLife.enabled = true;
                Gradient g = new Gradient();
                g.SetKeys(
                    new[] { new GradientColorKey(UnityEngine.Color.white, 0f), new GradientColorKey(UnityEngine.Color.white, 1f) },
                    new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0.45f, 0.6f), new GradientAlphaKey(0f, 1f) });
                colLife.color = g;

                ParticleSystem.SizeOverLifetimeModule sizeLife = ps.sizeOverLifetime;
                sizeLife.enabled = true;
                AnimationCurve curve = new AnimationCurve(
                    new Keyframe(0f, 0.5f),
                    new Keyframe(0.3f, 1.0f),
                    new Keyframe(1f, 0.25f));
                sizeLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

                ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
                psr.renderMode = ParticleSystemRenderMode.Billboard;
                psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                psr.receiveShadows = false;
                if (sharedParticleMaterial != null)
                {
                    psr.sharedMaterial = sharedParticleMaterial;
                }

                go.SetActive(false);
                pool.Add(new PooledEmitter
                {
                    GameObject = go,
                    Particles = ps,
                    Renderer = psr,
                    ReturnAtTime = 0f,
                    InUse = false
                });
            }
        }

        /// <summary>Spawns a pooled, capped, comfort-safe festival visual effect.</summary>
        public void Spawn(
            FestivalVfxType type,
            Vector3 worldPosition,
            Vector3 direction,
            UnityEngine.Color color,
            float scale = 1f)
        {
            if (!initialized || pool.Count == 0)
            {
                return;
            }

            PooledEmitter emitter = Acquire();
            if (emitter == null)
            {
                return;
            }

            bool reduced = UISettingsStore.ReducedScreenEffects;
            Vector3 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.up;

            int count = 12;
            float speed = 4.2f;
            float spread = 0.85f;
            float size = 0.22f * scale;
            float lifetime = 0.55f;
            float gravity = 0.85f;
            float maxAlpha = reduced ? 0.42f : 0.78f;

            switch (type)
            {
                case FestivalVfxType.WaterStream:
                    count = 10; speed = 9.5f; spread = 0.16f; size = 0.12f * scale; lifetime = 0.30f; gravity = 0.35f;
                    break;
                case FestivalVfxType.WaterDroplets:
                    count = 12; speed = 4.6f; spread = 0.90f; size = 0.10f * scale; lifetime = 0.45f; gravity = 1.35f;
                    break;
                case FestivalVfxType.BalloonExplosion:
                    count = 20; speed = 6.2f; spread = 1.40f; size = 0.20f * scale; lifetime = 0.52f; gravity = 1.15f;
                    break;
                case FestivalVfxType.PowderCloud:
                    count = 16; speed = 3.2f; spread = 1.25f; size = 0.42f * scale; lifetime = 0.95f; gravity = -0.05f;
                    maxAlpha = reduced ? 0.25f : 0.48f;
                    break;
                case FestivalVfxType.ColourSmoke:
                    count = 14; speed = 1.4f; spread = 1.10f; size = 0.62f * scale; lifetime = 1.65f; gravity = -0.14f;
                    maxAlpha = reduced ? 0.18f : 0.34f;
                    break;
                case FestivalVfxType.FoamParticles:
                    count = 14; speed = 3.6f; spread = 0.85f; size = 0.28f * scale; lifetime = 0.78f; gravity = 0.45f;
                    color = UnityEngine.Color.Lerp(color, UnityEngine.Color.white, 0.72f);
                    break;
                case FestivalVfxType.PaintSplash:
                    count = 16; speed = 5.0f; spread = 1.10f; size = 0.16f * scale; lifetime = 0.48f; gravity = 1.25f;
                    break;
                case FestivalVfxType.NeonGlow:
                    count = 10; speed = 2.0f; spread = 1.35f; size = 0.34f * scale; lifetime = 0.72f; gravity = -0.08f;
                    maxAlpha = reduced ? 0.24f : 0.52f; // Gentle luminous aura, never harsh flashing.
                    break;
                case FestivalVfxType.ConfettiBurst:
                    count = 22; speed = 5.4f; spread = 1.15f; size = 0.14f * scale; lifetime = 1.35f; gravity = 0.42f;
                    break;
                case FestivalVfxType.CelebrationParticles:
                    count = 24; speed = 4.8f; spread = 1.40f; size = 0.18f * scale; lifetime = 1.50f; gravity = 0.28f;
                    break;
            }

            if (reduced)
            {
                count = Mathf.Max(4, count / 2);
                lifetime *= 0.82f;
            }

            ParticleSystem.MainModule main = emitter.Particles.main;
            main.gravityModifier = gravity;

            emitter.GameObject.transform.position = worldPosition;
            emitter.GameObject.SetActive(true);
            emitter.Particles.Clear();

            UnityEngine.Color tinted = new UnityEngine.Color(color.r, color.g, color.b, maxAlpha);
            bool multiPalette = type == FestivalVfxType.ConfettiBurst || type == FestivalVfxType.CelebrationParticles;

            for (int i = 0; i < count; i++)
            {
                Vector3 jitter = new Vector3(
                    UnityEngine.Random.Range(-spread, spread),
                    UnityEngine.Random.Range(-spread * 0.4f, spread),
                    UnityEngine.Random.Range(-spread, spread));
                Vector3 vel = (dir + jitter).normalized * (speed * UnityEngine.Random.Range(0.55f, 1.2f));

                ParticleSystem.EmitParams p = emitScratch;
                p.position = worldPosition + jitter * 0.12f;
                p.velocity = vel;
                p.startSize = size * UnityEngine.Random.Range(0.7f, 1.3f);
                p.startLifetime = lifetime * UnityEngine.Random.Range(0.7f, 1.15f);
                p.startColor = multiPalette ? PickFestivalColor(i, maxAlpha) : tinted;
                emitter.Particles.Emit(p, 1);
            }

            emitter.InUse = true;
            emitter.ReturnAtTime = Time.unscaledTime + lifetime + 0.35f;
        }

        /// <summary>Stops and resets every pooled particle emitter (rematch reset).</summary>
        public void ResetAll()
        {
            for (int i = 0; i < pool.Count; i++)
            {
                PooledEmitter e = pool[i];
                if (e == null) continue;
                e.InUse = false;
                if (e.Particles != null)
                {
                    e.Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
                if (e.GameObject != null)
                {
                    e.GameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            for (int i = 0; i < pool.Count; i++)
            {
                PooledEmitter e = pool[i];
                if (e != null && e.InUse && now >= e.ReturnAtTime)
                {
                    e.InUse = false;
                    e.Particles.Clear();
                    e.GameObject.SetActive(false);
                }
            }
        }

        private PooledEmitter Acquire()
        {
            PooledEmitter oldest = null;
            for (int i = 0; i < pool.Count; i++)
            {
                PooledEmitter e = pool[i];
                if (!e.InUse)
                {
                    return e;
                }
                if (oldest == null || e.ReturnAtTime < oldest.ReturnAtTime)
                {
                    oldest = e;
                }
            }
            return oldest;
        }

        private static UnityEngine.Color PickFestivalColor(int index, float alpha)
        {
            switch (index % 5)
            {
                case 0: return FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, alpha);
                case 1: return FestivalUIPalette.WithAlpha(FestivalUIPalette.FestivalPink, alpha);
                case 2: return FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, alpha);
                case 3: return FestivalUIPalette.WithAlpha(FestivalUIPalette.RichViolet, alpha);
                default: return FestivalUIPalette.WithAlpha(FestivalUIPalette.WarmCream, alpha);
            }
        }
    }
}
