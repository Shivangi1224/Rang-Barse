using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Lazily generates and caches crisp procedural UI sprites (rings, discs, rounded cards,
    /// cut-paper tool silhouettes, dhol, and lock knot) with zero per-frame allocations.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class UISpriteFactory
    {
        private static Sprite solidDisc;
        private static Sprite ringSprite;
        private static Sprite roundedPlate;
        private static Sprite pouchIcon;
        private static Sprite pichkariIcon;
        private static Sprite balloonIcon;
        private static Sprite bucketIcon;
        private static Sprite dholIcon;
        private static Sprite knotIcon;

        public static Sprite GetDisc()
        {
            if (solidDisc != null) return solidDisc;
            solidDisc = BuildDisc(64, 0f, 1f);
            return solidDisc;
        }

        public static Sprite GetRing()
        {
            if (ringSprite != null) return ringSprite;
            ringSprite = BuildDisc(96, 0.64f, 0.96f);
            return ringSprite;
        }

        public static Sprite GetRoundedPlate()
        {
            if (roundedPlate != null) return roundedPlate;
            const int size = 64;
            const float radius = 16f;
            Texture2D tex = NewTex(size, size);
            Color32[] px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - (size - 1) * 0.5f) - (size * 0.5f - radius));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - (size - 1) * 0.5f) - (size * 0.5f - radius));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - Mathf.SmoothStep(radius - 1.5f, radius, dist));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            roundedPlate = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
            return roundedPlate;
        }

        public static Sprite GetToolIcon(int toolIndex)
        {
            switch (toolIndex)
            {
                case 0: return pouchIcon != null ? pouchIcon : (pouchIcon = BuildPouchIcon());
                case 1: return pichkariIcon != null ? pichkariIcon : (pichkariIcon = BuildPichkariIcon());
                case 2: return balloonIcon != null ? balloonIcon : (balloonIcon = BuildBalloonIcon());
                case 3: return bucketIcon != null ? bucketIcon : (bucketIcon = BuildBucketIcon());
                default: return GetDisc();
            }
        }

        public static Sprite GetDholIcon()
        {
            if (dholIcon != null) return dholIcon;
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 22f;
                    float ny = (y - 31.5f) / 14f;
                    bool drum = Mathf.Abs(nx) < 0.92f && Mathf.Abs(ny) < (1.0f - 0.18f * nx * nx);
                    bool cap = Mathf.Abs(Mathf.Abs(nx) - 0.92f) < 0.12f && Mathf.Abs(ny) < 0.86f;
                    float a = (drum || cap) ? 1f : 0f;
                    px[y * s + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            dholIcon = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
            return dholIcon;
        }

        public static Sprite GetKnotIcon()
        {
            if (knotIcon != null) return knotIcon;
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 31.5f;
                    float ny = (y - 31.5f) / 31.5f;
                    // Padlock body (lower rounded rectangle)
                    float bx = Mathf.Max(0f, Mathf.Abs(nx) - 0.34f);
                    float by = Mathf.Max(0f, Mathf.Abs(ny + 0.24f) - 0.26f);
                    bool body = (bx * bx + by * by) <= 0.10f * 0.10f;
                    // Keyhole cutout
                    bool keyhole = (nx * nx + (ny + 0.18f) * (ny + 0.18f)) < 0.011f ||
                                   (Mathf.Abs(nx) < 0.055f && ny < -0.18f && ny > -0.38f);
                    // Padlock shackle (upper U arch)
                    float sx = nx;
                    float sy = ny - 0.12f;
                    float sDist = Mathf.Sqrt(sx * sx + sy * sy);
                    bool shackleArch = ny >= 0.12f && sDist >= 0.18f && sDist <= 0.30f;
                    bool shackleLegs = ny >= -0.02f && ny < 0.12f && Mathf.Abs(nx) >= 0.18f && Mathf.Abs(nx) <= 0.30f;
                    bool filled = (body && !keyhole) || shackleArch || shackleLegs;
                    px[y * s + x] = new Color32(255, 255, 255, filled ? (byte)255 : (byte)0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            knotIcon = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
            return knotIcon;
        }

        private static Sprite BuildDisc(int size, float innerRadius, float outerRadius)
        {
            Texture2D tex = NewTex(size, size);
            Color32[] px = new Color32[size * size];
            float c = (size - 1) * 0.5f;
            float inv = 1f / c;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) * inv;
                    float outer = 1f - Mathf.SmoothStep(outerRadius - 0.08f, outerRadius, dist);
                    float inner = innerRadius <= 0.001f ? 1f : Mathf.SmoothStep(innerRadius - 0.06f, innerRadius + 0.02f, dist);
                    float a = Mathf.Clamp01(outer * inner);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite BuildPouchIcon()
        {
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 18f;
                    float ny = (y - 28f) / 20f;
                    bool sack = (nx * nx + ny * ny) < 1.0f && ny < 0.7f;
                    bool neck = Mathf.Abs(nx) < 0.42f && ny >= 0.4f && ny < 1.05f;
                    bool puff = ((nx - 0.25f) * (nx - 0.25f) + (ny - 1.25f) * (ny - 1.25f)) < 0.14f;
                    px[y * s + x] = new Color32(255, 255, 255, (sack || neck || puff) ? (byte)255 : (byte)0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
        }

        private static Sprite BuildPichkariIcon()
        {
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 26f;
                    float ny = (y - 31.5f) / 26f;
                    float rx = nx * 0.707f + ny * 0.707f;
                    float ry = -nx * 0.707f + ny * 0.707f;
                    bool barrel = Mathf.Abs(ry) < 0.18f && rx > -0.65f && rx < 0.55f;
                    bool nozzle = Mathf.Abs(ry) < 0.08f && rx >= 0.55f && rx < 0.90f;
                    bool handle = Mathf.Abs(ry) < 0.34f && rx > -0.88f && rx < -0.65f;
                    px[y * s + x] = new Color32(255, 255, 255, (barrel || nozzle || handle) ? (byte)255 : (byte)0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
        }

        private static Sprite BuildBalloonIcon()
        {
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 16f;
                    float ny = (y - 29f) / 20f;
                    bool bulb = (nx * nx + ny * ny) < 1.0f;
                    bool knot = Mathf.Abs(nx) < 0.25f && ny >= 0.95f && ny < 1.28f;
                    px[y * s + x] = new Color32(255, 255, 255, (bulb || knot) ? (byte)255 : (byte)0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
        }

        private static Sprite BuildBucketIcon()
        {
            const int s = 64;
            Texture2D tex = NewTex(s, s);
            Color32[] px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 20f;
                    float ny = (y - 26f) / 20f;
                    float halfWidth = Mathf.Lerp(0.62f, 0.92f, Mathf.Clamp01((ny + 0.8f) / 1.6f));
                    bool pail = Mathf.Abs(nx) < halfWidth && ny > -0.8f && ny < 0.72f;
                    float archDist = Mathf.Sqrt(nx * nx + (ny - 0.55f) * (ny - 0.55f));
                    bool handle = ny >= 0.55f && archDist > 0.62f && archDist < 0.78f;
                    px[y * s + x] = new Color32(255, 255, 255, (pail || handle) ? (byte)255 : (byte)0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
        }

        private static Texture2D NewTex(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }
    }
}
