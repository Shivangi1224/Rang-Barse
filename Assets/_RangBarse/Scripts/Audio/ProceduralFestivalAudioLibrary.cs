using System;
using UnityEngine;

namespace RangBarse.Audio
{
    /// <summary>
    /// Synthesizes 100% original, royalty-free procedural festival music loops and sound effects
    /// at runtime using <see cref="AudioClip.Create"/>. Guarantees lively audio immediately with
    /// zero copyrighted assets or external downloads, while letting user-supplied clips override any slot.
    /// </summary>
    public sealed class ProceduralFestivalAudioLibrary
    {
        private const int SampleRate = 22050;
        private const float Bpm = 116f;
        private const float BeatSeconds = 60f / Bpm;

        // Five adaptive festival music layers (exact same loop length for seamless sync).
        public AudioClip DholLoop { get; private set; }
        public AudioClip PercussionLoop { get; private set; }
        public AudioClip MelodyLoop { get; private set; }
        public AudioClip CrowdAmbienceLoop { get; private set; }
        public AudioClip IntensityPulseLoop { get; private set; }

        // Gameplay and UI SFX clips.
        public AudioClip WaterShot { get; private set; }
        public AudioClip WaterSplash { get; private set; }
        public AudioClip BalloonBurst { get; private set; }
        public AudioClip GulalCloud { get; private set; }
        public AudioClip ColourBomb { get; private set; }
        public AudioClip SmokeDeploy { get; private set; }
        public AudioClip WeaponSwitch { get; private set; }
        public AudioClip Refill { get; private set; }
        public AudioClip Footstep { get; private set; }
        public AudioClip CrowdReaction { get; private set; }
        public AudioClip MissionComplete { get; private set; }
        public AudioClip MissionFailure { get; private set; }
        public AudioClip MenuClick { get; private set; }
        public AudioClip Victory { get; private set; }
        public AudioClip Defeat { get; private set; }
        public AudioClip StreamLoop { get; private set; }
        public AudioClip Shutter { get; private set; }

        private bool generated;

        /// <summary>Generates all procedural festival stems and SFX once (cached safely).</summary>
        public void EnsureGenerated()
        {
            if (generated)
            {
                return;
            }

            generated = true;
            System.Random rng = new System.Random(202603);

            int loopSamples = Mathf.RoundToInt(BeatSeconds * 16f * SampleRate); // 4 bars of 4/4 at 116 BPM
            DholLoop = BuildDholLoop(loopSamples, rng);
            PercussionLoop = BuildPercussionLoop(loopSamples, rng);
            MelodyLoop = BuildMelodyLoop(loopSamples);
            CrowdAmbienceLoop = BuildCrowdLoop(loopSamples, rng);
            IntensityPulseLoop = BuildIntensityLoop(loopSamples, rng);

            WaterShot = BuildWaterShot(rng);
            WaterSplash = BuildWaterSplash(rng);
            BalloonBurst = BuildBalloonBurst(rng);
            GulalCloud = BuildSoftWhoosh("SFX_GulalCloud", 0.36f, 0.22f, 650f, rng);
            ColourBomb = BuildColourBomb(rng);
            SmokeDeploy = BuildSoftWhoosh("SFX_SmokeDeploy", 0.72f, 0.16f, 420f, rng);
            WeaponSwitch = BuildClickTone("SFX_WeaponSwitch", 0.09f, 520f, 780f);
            Refill = BuildArpeggio("SFX_Refill", 0.42f, new[] { 392f, 493.88f, 587.33f, 783.99f });
            Footstep = BuildFootstep(rng);
            CrowdReaction = BuildCrowdReaction(rng);
            MissionComplete = BuildArpeggio("SFX_MissionComplete", 0.65f, new[] { 587.33f, 739.99f, 880f, 1174.66f });
            MissionFailure = BuildArpeggio("SFX_MissionFailure", 0.62f, new[] { 440f, 392f, 349.23f, 293.66f });
            MenuClick = BuildClickTone("SFX_MenuClick", 0.06f, 660f, 880f);
            Victory = BuildVictoryFanfare();
            Defeat = BuildArpeggio("SFX_Defeat", 0.85f, new[] { 392f, 349.23f, 329.63f, 261.63f });
            StreamLoop = BuildStreamLoop(rng);
            Shutter = BuildClickTone("SFX_Shutter", 0.08f, 1200f, 320f);
        }

        private static AudioClip CreateClip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip BuildDholLoop(int totalSamples, System.Random rng)
        {
            float[] buf = new float[totalSamples];
            // 16-beat rhythmic Keherwa-inspired Holi dhol groove.
            float[] bassHits = { 0f, 1.5f, 2f, 4f, 5.5f, 6f, 8f, 9.5f, 10f, 12f, 13.5f, 14f, 15.5f };
            float[] slapHits = { 0.5f, 1f, 3f, 3.5f, 4.5f, 5f, 7f, 7.5f, 8.5f, 9f, 11f, 11.5f, 12.5f, 13f, 15f };

            for (int i = 0; i < bassHits.Length; i++)
            {
                AddDrumHit(buf, Mathf.RoundToInt(bassHits[i] * BeatSeconds * SampleRate), 0.24f, 118f, 62f, 0.34f, false, rng);
            }
            for (int i = 0; i < slapHits.Length; i++)
            {
                AddDrumHit(buf, Mathf.RoundToInt(slapHits[i] * BeatSeconds * SampleRate), 0.12f, 310f, 185f, 0.20f, true, rng);
            }

            SoftLimit(buf, 0.85f);
            return CreateClip("Music_Dhol_Loop", buf);
        }

        private static AudioClip BuildPercussionLoop(int totalSamples, System.Random rng)
        {
            float[] buf = new float[totalSamples];
            for (int step = 0; step < 32; step++)
            {
                int start = Mathf.RoundToInt((step * 0.5f) * BeatSeconds * SampleRate);
                bool accent = (step % 4 == 0) || (step % 8 == 6);
                float gain = accent ? 0.12f : 0.055f;
                int len = Mathf.RoundToInt(0.065f * SampleRate);
                for (int i = 0; i < len && start + i < totalSamples; i++)
                {
                    float t = i / (float)SampleRate;
                    float env = Mathf.Exp(-t * 48f);
                    float metallic = Mathf.Sin(t * 2f * Mathf.PI * 3140f) * 0.5f + Mathf.Sin(t * 2f * Mathf.PI * 4820f) * 0.3f;
                    float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.35f;
                    buf[start + i] += (metallic + noise) * env * gain;
                }
            }

            SoftLimit(buf, 0.72f);
            return CreateClip("Music_Percussion_Loop", buf);
        }

        private static AudioClip BuildMelodyLoop(int totalSamples)
        {
            float[] buf = new float[totalSamples];
            // Bright original D major pentatonic festival flute motif.
            float[] notes =
            {
                587.33f, 659.25f, 739.99f, 880.00f,
                739.99f, 659.25f, 587.33f, 493.88f,
                587.33f, 739.99f, 880.00f, 987.77f,
                880.00f, 739.99f, 659.25f, 587.33f
            };

            for (int n = 0; n < notes.Length; n++)
            {
                int start = Mathf.RoundToInt(n * BeatSeconds * SampleRate);
                int len = Mathf.RoundToInt(BeatSeconds * 0.88f * SampleRate);
                float freq = notes[n];
                for (int i = 0; i < len && start + i < totalSamples; i++)
                {
                    float t = i / (float)SampleRate;
                    float env = Mathf.Sin(Mathf.PI * (i / (float)len));
                    float vibrato = 1f + Mathf.Sin(t * 2f * Mathf.PI * 5.2f) * 0.004f;
                    float wave = Mathf.Sin(t * 2f * Mathf.PI * freq * vibrato) * 0.65f
                               + Mathf.Sin(t * 2f * Mathf.PI * freq * 2f * vibrato) * 0.18f;
                    buf[start + i] += wave * env * 0.14f;
                }
            }

            SoftLimit(buf, 0.75f);
            return CreateClip("Music_Melody_Loop", buf);
        }

        private static AudioClip BuildCrowdLoop(int totalSamples, System.Random rng)
        {
            float[] buf = new float[totalSamples];
            float lp = 0f;
            float lp2 = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.045f;
                lp2 += (lp - lp2) * 0.09f;
                float swell = 0.78f + 0.22f * Mathf.Sin(2f * Mathf.PI * i / totalSamples);
                buf[i] = lp2 * swell * 0.26f;
            }
            return CreateClip("Music_Crowd_Loop", buf);
        }

        private static AudioClip BuildIntensityLoop(int totalSamples, System.Random rng)
        {
            float[] buf = new float[totalSamples];
            for (int beat = 0; beat < 32; beat++)
            {
                int start = Mathf.RoundToInt((beat * 0.5f) * BeatSeconds * SampleRate);
                float freq = (beat % 8 < 4) ? 73.42f : 82.41f; // D2 / E2 pulse
                AddDrumHit(buf, start, 0.16f, freq * 1.4f, freq, 0.22f, false, rng);
            }
            SoftLimit(buf, 0.80f);
            return CreateClip("Music_Intensity_Loop", buf);
        }

        private static AudioClip BuildWaterShot(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.18f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 20f);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * Mathf.Lerp(0.45f, 0.08f, i / (float)len);
                float chirp = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(540f, 180f, i / (float)len)) * 0.3f;
                buf[i] = (lp * 0.7f + chirp) * env * 0.55f;
            }
            return CreateClip("SFX_WaterShot", buf);
        }

        private static AudioClip BuildWaterSplash(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.32f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Sin(Mathf.Clamp01(t / 0.03f) * Mathf.PI * 0.5f) * Mathf.Exp(-t * 9.5f);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.24f;
                buf[i] = lp * env * 0.70f;
            }
            return CreateClip("SFX_WaterSplash", buf);
        }

        private static AudioClip BuildBalloonBurst(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.38f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float pop = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(260f, 68f, t / 0.12f)) * Mathf.Exp(-t * 24f) * 0.55f;
                float splash = 0f;
                if (t > 0.015f)
                {
                    float n = (float)rng.NextDouble() * 2f - 1f;
                    lp += (n - lp) * 0.26f;
                    splash = lp * Mathf.Exp(-(t - 0.015f) * 8.5f) * 0.65f;
                }
                buf[i] = Mathf.Clamp(pop + splash, -0.95f, 0.95f);
            }
            return CreateClip("SFX_BalloonBurst", buf);
        }

        private static AudioClip BuildColourBomb(System.Random rng)
        {
            // Soft celebratory festival powder poof-pop (no harsh pyrotechnic simulation).
            int len = Mathf.RoundToInt(0.45f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float thump = Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(160f, 58f, Mathf.Clamp01(t / 0.18f))) * Mathf.Exp(-t * 14f) * 0.48f;
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.14f;
                float puff = lp * Mathf.Exp(-t * 5.2f) * 0.55f;
                buf[i] = Mathf.Clamp(thump + puff, -0.9f, 0.9f);
            }
            return CreateClip("SFX_ColourBomb", buf);
        }

        private static AudioClip BuildSoftWhoosh(string name, float dur, float alpha, float toneHz, System.Random rng)
        {
            int len = Mathf.RoundToInt(dur * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float u = i / (float)len;
                float env = Mathf.Sin(Mathf.PI * u);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * alpha;
                float airy = Mathf.Sin(2f * Mathf.PI * toneHz * (i / (float)SampleRate)) * 0.04f;
                buf[i] = (lp * 0.55f + airy) * env;
            }
            return CreateClip(name, buf);
        }

        private static AudioClip BuildFootstep(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.08f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 44f);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.18f;
                float tap = Mathf.Sin(t * 2f * Mathf.PI * 130f) * 0.25f;
                buf[i] = (lp * 0.45f + tap) * env * 0.35f;
            }
            return CreateClip("SFX_Footstep", buf);
        }

        private static AudioClip BuildCrowdReaction(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.90f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float u = i / (float)len;
                float t = i / (float)SampleRate;
                float env = Mathf.Sin(Mathf.PI * u);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.09f;
                float chord = (Mathf.Sin(2f * Mathf.PI * 293.66f * t) + Mathf.Sin(2f * Mathf.PI * 369.99f * t) + Mathf.Sin(2f * Mathf.PI * 440f * t)) * 0.08f;
                buf[i] = (lp * 0.40f + chord) * env;
            }
            return CreateClip("SFX_CrowdReaction", buf);
        }

        private static AudioClip BuildClickTone(string name, float dur, float startHz, float endHz)
        {
            int len = Mathf.RoundToInt(dur * SampleRate);
            float[] buf = new float[len];
            for (int i = 0; i < len; i++)
            {
                float u = i / (float)len;
                float t = i / (float)SampleRate;
                float freq = Mathf.Lerp(startHz, endHz, u);
                float env = Mathf.Exp(-u * 6.5f);
                buf[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.32f;
            }
            return CreateClip(name, buf);
        }

        private static AudioClip BuildArpeggio(string name, float dur, float[] freqs)
        {
            int len = Mathf.RoundToInt(dur * SampleRate);
            float[] buf = new float[len];
            int stepLen = Mathf.Max(1, len / freqs.Length);
            for (int idx = 0; idx < freqs.Length; idx++)
            {
                int start = idx * stepLen;
                float f = freqs[idx];
                for (int i = 0; i < stepLen * 1.4f && start + i < len; i++)
                {
                    float u = i / (stepLen * 1.4f);
                    float t = i / (float)SampleRate;
                    float env = Mathf.Sin(Mathf.Min(1f, u * 6f) * Mathf.PI * 0.5f) * Mathf.Exp(-u * 3.2f);
                    buf[start + i] += (Mathf.Sin(2f * Mathf.PI * f * t) * 0.7f + Mathf.Sin(4f * Mathf.PI * f * t) * 0.16f) * env * 0.24f;
                }
            }
            return CreateClip(name, buf);
        }

        private static AudioClip BuildVictoryFanfare()
        {
            return BuildArpeggio("SFX_Victory", 1.15f, new[] { 587.33f, 739.99f, 880f, 987.77f, 1174.66f });
        }

        private static AudioClip BuildStreamLoop(System.Random rng)
        {
            int len = Mathf.RoundToInt(0.6f * SampleRate);
            float[] buf = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * 0.22f;
                buf[i] = lp * 0.28f;
            }
            return CreateClip("SFX_StreamLoop", buf);
        }

        private static void AddDrumHit(float[] buf, int start, float dur, float startHz, float endHz, float gain, bool noisy, System.Random rng)
        {
            int len = Mathf.RoundToInt(dur * SampleRate);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float u = i / (float)len;
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-u * (noisy ? 7.5f : 5.2f));
                float freq = Mathf.Lerp(startHz, endHz, Mathf.Pow(u, 0.55f));
                float sample = Mathf.Sin(2f * Mathf.PI * freq * t);
                if (noisy)
                {
                    sample = sample * 0.55f + ((float)rng.NextDouble() * 2f - 1f) * 0.45f;
                }
                buf[start + i] += sample * env * gain;
            }
        }

        private static void SoftLimit(float[] buf, float ceiling)
        {
            float max = 0.0001f;
            for (int i = 0; i < buf.Length; i++)
            {
                float a = Mathf.Abs(buf[i]);
                if (a > max) max = a;
            }
            float scale = max > ceiling ? ceiling / max : 1f;
            for (int i = 0; i < buf.Length; i++)
            {
                buf[i] *= scale;
            }
        }
    }
}
