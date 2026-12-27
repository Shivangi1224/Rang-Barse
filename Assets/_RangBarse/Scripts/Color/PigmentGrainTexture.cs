using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Generates and caches simple procedural textures for matte grainy dust
    /// and soft landing telegraph discs.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PigmentGrainTexture
    {
        private static Texture2D cachedGrain;
        private static Texture2D cachedSoftDisc;

        /// <summary>
        /// Returns a shared tileable grayscale noise texture simulating dry matte gulal grain.
        /// </summary>
        public static Texture2D GetGrainTexture()
        {
            if (cachedGrain != null)
            {
                return cachedGrain;
            }

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "Tex_PigmentGrain_Runtime";
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            Color32[] pixels = new Color32[size * size];
            uint state = 0x9E3779B9u;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    state ^= state << 13;
                    state ^= state >> 17;
                    state ^= state << 5;
                    float fine = (state & 0xFF) / 255f;

                    float coarseX = Mathf.Sin(x * 0.25f) * Mathf.Cos(y * 0.25f);
                    float coarse = coarseX * 0.5f + 0.5f;

                    float value = Mathf.Clamp01(0.58f + (fine - 0.5f) * 0.62f + (coarse - 0.5f) * 0.24f);
                    byte c = (byte)Mathf.RoundToInt(value * 255f);
                    pixels[y * size + x] = new Color32(c, c, c, 255);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(true, true);
            cachedGrain = tex;
            return cachedGrain;
        }

        /// <summary>
        /// Returns a shared soft radial disc texture used by <see cref="DripTelegraph"/>.
        /// </summary>
        public static Texture2D GetSoftDiscTexture()
        {
            if (cachedSoftDisc != null)
            {
                return cachedSoftDisc;
            }

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = "Tex_SoftDisc_Runtime";
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color32[] pixels = new Color32[size * size];
            float center = (size - 1) * 0.5f;
            float invRadius = 1f / center;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) * invRadius;
                    float dy = (y - center) * invRadius;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Soft inner disc with a gentle outer ring for clarity.
                    float core = Mathf.Clamp01(1f - Mathf.SmoothStep(0.25f, 0.96f, dist));
                    float ring = Mathf.Exp(-Mathf.Pow((dist - 0.72f) / 0.14f, 2f)) * 0.45f;
                    float alpha = Mathf.Clamp01(core * 0.72f + ring);

                    byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            cachedSoftDisc = tex;
            return cachedSoftDisc;
        }
    }
}
