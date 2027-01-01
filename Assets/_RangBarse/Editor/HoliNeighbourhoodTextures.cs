using System.IO;
using UnityEditor;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Generates crisp, seamless decorative PNG textures for the 100m x 100m Holi neighbourhood:
    /// lotus mandala rangoli, warm Indian sandstone plaza pavers, basalt/sandstone street cobble,
    /// sunlit garden grass, clay terracotta roof tiles, and festive marigold/toran garland banner.
    /// Writes only new files inside <c>Assets/_RangBarse/Materials/</c>.
    /// </summary>
    public static class HoliNeighbourhoodTextures
    {
        public const string SandstonePlazaPath = "Assets/_RangBarse/Materials/Tex_HoliSandstonePlaza.png";
        public const string SandstonePlazaNormalPath = "Assets/_RangBarse/Materials/Tex_HoliSandstonePlaza_N.png";
        public const string StreetCobblePath = "Assets/_RangBarse/Materials/Tex_HoliStreetCobble.png";
        public const string StreetCobbleNormalPath = "Assets/_RangBarse/Materials/Tex_HoliStreetCobble_N.png";
        public const string GardenGrassPath = "Assets/_RangBarse/Materials/Tex_HoliGardenGrass.png";
        public const string GardenGrassNormalPath = "Assets/_RangBarse/Materials/Tex_HoliGardenGrass_N.png";
        public const string TerracottaRoofPath = "Assets/_RangBarse/Materials/Tex_HoliTerracottaRoof.png";
        public const string TerracottaRoofNormalPath = "Assets/_RangBarse/Materials/Tex_HoliTerracottaRoof_N.png";
        public const string RangoliPath = "Assets/_RangBarse/Materials/Tex_HoliRangoli.png";
        public const string ToranBannerPath = "Assets/_RangBarse/Materials/Tex_HoliToranBanner.png";

        /// <summary>Ensures all decorative albedo and PBR normal textures exist and are configured cleanly for URP.</summary>
        public static void EnsureAllTextures()
        {
            GenerateSandstonePlaza(SandstonePlazaPath, 512);
            GenerateNormalMapFromAlbedo(SandstonePlazaPath, SandstonePlazaNormalPath, 3.2f);
            GenerateStreetCobble(StreetCobblePath, 512);
            GenerateNormalMapFromAlbedo(StreetCobblePath, StreetCobbleNormalPath, 4.0f);
            GenerateGardenGrass(GardenGrassPath, 512);
            GenerateNormalMapFromAlbedo(GardenGrassPath, GardenGrassNormalPath, 2.0f);
            GenerateTerracottaRoof(TerracottaRoofPath, 512);
            GenerateNormalMapFromAlbedo(TerracottaRoofPath, TerracottaRoofNormalPath, 3.6f);
            GenerateRangoli(RangoliPath, 1024);
            GenerateToranBanner(ToranBannerPath, 512, 128);
            AssetDatabase.Refresh();
        }

        /// <summary>Generates a seamless tangent-space normal map from an albedo texture's luminance heightfield.</summary>
        public static void GenerateNormalMapFromAlbedo(string albedoPath, string normalPath, float strength)
        {
            if (!File.Exists(albedoPath))
            {
                return;
            }

            byte[] bytes = File.ReadAllBytes(albedoPath);
            Texture2D src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!src.LoadImage(bytes))
            {
                Object.DestroyImmediate(src);
                return;
            }

            int w = src.width;
            int h = src.height;
            Color32[] srcPixels = src.GetPixels32();
            float[] heights = new float[w * h];
            for (int i = 0; i < srcPixels.Length; i++)
            {
                Color32 p = srcPixels[i];
                heights[i] = (0.299f * p.r + 0.587f * p.g + 0.114f * p.b) / 255f;
            }
            Object.DestroyImmediate(src);

            Texture2D normalTex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color32[] outPixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                int ym = (y - 1 + h) % h;
                int yp = (y + 1) % h;
                for (int x = 0; x < w; x++)
                {
                    int xm = (x - 1 + w) % w;
                    int xp = (x + 1) % w;

                    float hL = heights[y * w + xm];
                    float hR = heights[y * w + xp];
                    float hD = heights[ym * w + x];
                    float hU = heights[yp * w + x];

                    float dx = (hL - hR) * strength;
                    float dy = (hD - hU) * strength;
                    Vector3 n = new Vector3(dx, dy, 1f).normalized;

                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f), 0, 255);
                    outPixels[y * w + x] = new Color32(r, g, b, 255);
                }
            }

            normalTex.SetPixels32(outPixels);
            normalTex.Apply();
            byte[] png = normalTex.EncodeToPNG();
            Object.DestroyImmediate(normalTex);

            File.WriteAllBytes(normalPath, png);
            AssetDatabase.ImportAsset(normalPath, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(normalPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 4;
                importer.maxTextureSize = 512;
                importer.SaveAndReimport();
            }
        }

        private static void GenerateSandstonePlaza(string path, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[size * size];

            int cols = 4;
            int rows = 4;
            float cellW = size / (float)cols;
            float cellH = size / (float)rows;

            UnityEngine.Color baseWarm = new UnityEngine.Color(0.84f, 0.72f, 0.56f);
            UnityEngine.Color grout = new UnityEngine.Color(0.49f, 0.40f, 0.31f);

            UnityEngine.Color[] holiDust =
            {
                new UnityEngine.Color(0.95f, 0.25f, 0.58f), // Gulal magenta
                new UnityEngine.Color(0.98f, 0.78f, 0.14f), // Turmeric yellow
                new UnityEngine.Color(0.18f, 0.68f, 0.90f), // Peacock blue
                new UnityEngine.Color(0.96f, 0.46f, 0.10f)  // Saffron
            };

            for (int y = 0; y < size; y++)
            {
                int row = Mathf.FloorToInt(y / cellH);
                float stagger = (row % 2 == 1) ? cellW * 0.5f : 0f;
                for (int x = 0; x < size; x++)
                {
                    float sx = (x + stagger) % size;
                    int col = Mathf.FloorToInt(sx / cellW);

                    float lx = (sx % cellW) / cellW;
                    float ly = (y % cellH) / cellH;

                    bool isGrout = lx < 0.032f || lx > 0.968f || ly < 0.032f || ly > 0.968f;
                    float tileHash = Hash01(col * 17 + row * 31);
                    float grain = (Hash01(x * 73 + y * 139) - 0.5f) * 0.07f;

                    UnityEngine.Color c;
                    if (isGrout)
                    {
                        c = grout * (0.92f + grain * 0.5f);
                    }
                    else
                    {
                        float bevel = Mathf.Clamp01(Mathf.Min(Mathf.Min(lx, 1f - lx), Mathf.Min(ly, 1f - ly)) * 12f);
                        c = UnityEngine.Color.Lerp(baseWarm * 0.88f, baseWarm * (0.92f + tileHash * 0.16f + grain), bevel);

                        // Subtle festive Holi powder dust flecks scattered naturally along joints.
                        float dustN = Mathf.PerlinNoise(x * 0.018f + 5.1f, y * 0.018f + 2.7f);
                        if (dustN > 0.72f)
                        {
                            int pick = Mathf.Abs(Mathf.FloorToInt(Mathf.PerlinNoise(x * 0.008f, y * 0.008f) * 4f)) % holiDust.Length;
                            float alpha = Mathf.InverseLerp(0.72f, 0.90f, dustN) * 0.28f;
                            c = UnityEngine.Color.Lerp(c, holiDust[pick], alpha);
                        }
                    }
                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            WritePng(tex, pixels, path, true, false);
        }

        private static void GenerateStreetCobble(string path, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[size * size];

            int cols = 8;
            int rows = 12;
            float cellW = size / (float)cols;
            float cellH = size / (float)rows;

            UnityEngine.Color baseStone = new UnityEngine.Color(0.56f, 0.51f, 0.45f);
            UnityEngine.Color joint = new UnityEngine.Color(0.32f, 0.28f, 0.24f);

            for (int y = 0; y < size; y++)
            {
                int row = Mathf.FloorToInt(y / cellH);
                float stagger = (row % 2 == 1) ? cellW * 0.5f : 0f;
                for (int x = 0; x < size; x++)
                {
                    float sx = (x + stagger) % size;
                    int col = Mathf.FloorToInt(sx / cellW);
                    float lx = (sx % cellW) / cellW;
                    float ly = (y % cellH) / cellH;

                    float edgeDist = Mathf.Min(Mathf.Min(lx, 1f - lx), Mathf.Min(ly, 1f - ly));
                    float noise = (Hash01(x * 19 + y * 97) - 0.5f) * 0.09f;
                    float tone = 0.85f + Hash01(col * 53 + row * 19) * 0.28f;

                    UnityEngine.Color c = edgeDist < 0.06f
                        ? joint * (0.95f + noise * 0.4f)
                        : UnityEngine.Color.Lerp(joint, baseStone * tone + new UnityEngine.Color(noise, noise, noise), Mathf.Clamp01((edgeDist - 0.06f) * 14f));
                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            WritePng(tex, pixels, path, true, false);
        }

        private static void GenerateGardenGrass(string path, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[size * size];

            UnityEngine.Color lush = new UnityEngine.Color(0.28f, 0.52f, 0.22f);
            UnityEngine.Color warm = new UnityEngine.Color(0.45f, 0.60f, 0.25f);
            UnityEngine.Color soil = new UnityEngine.Color(0.44f, 0.34f, 0.22f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float v = y / (float)size;
                    // Seamless periodic blend approximation.
                    float patch = Mathf.PerlinNoise(Mathf.Sin(u * Mathf.PI * 2f) * 1.4f + 3f, Mathf.Sin(v * Mathf.PI * 2f) * 1.4f + 3f);
                    float fine = (Hash01(x * 41 + y * 83) - 0.5f) * 0.12f;

                    UnityEngine.Color c = UnityEngine.Color.Lerp(lush, warm, patch);
                    if (patch < 0.26f)
                    {
                        c = UnityEngine.Color.Lerp(soil, c, Mathf.InverseLerp(0.10f, 0.26f, patch));
                    }
                    c += new UnityEngine.Color(fine * 0.6f, fine, fine * 0.4f);
                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            WritePng(tex, pixels, path, true, false);
        }

        private static void GenerateTerracottaRoof(string path, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[size * size];

            int cols = 8;
            int rows = 10;
            float cellW = size / (float)cols;
            float cellH = size / (float)rows;

            UnityEngine.Color clay = new UnityEngine.Color(0.76f, 0.34f, 0.21f);
            UnityEngine.Color dark = new UnityEngine.Color(0.42f, 0.17f, 0.10f);

            for (int y = 0; y < size; y++)
            {
                int row = Mathf.FloorToInt(y / cellH);
                for (int x = 0; x < size; x++)
                {
                    int col = Mathf.FloorToInt(x / cellW);
                    float lx = (x % cellW) / cellW;
                    float ly = (y % cellH) / cellH;

                    float ridge = Mathf.Sin(lx * Mathf.PI);
                    float lip = ly < 0.14f ? ly / 0.14f : 1f;
                    float tileVar = 0.88f + Hash01(col * 29 + row * 71) * 0.22f;
                    UnityEngine.Color c = UnityEngine.Color.Lerp(dark, clay * tileVar, ridge * 0.65f + lip * 0.35f);
                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            WritePng(tex, pixels, path, true, false);
        }

        private static void GenerateRangoli(string path, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[size * size];

            UnityEngine.Color whiteRice = new UnityEngine.Color(0.97f, 0.95f, 0.90f, 1f);
            UnityEngine.Color magenta = new UnityEngine.Color(0.92f, 0.13f, 0.50f, 1f);
            UnityEngine.Color saffron = new UnityEngine.Color(0.99f, 0.50f, 0.08f, 1f);
            UnityEngine.Color yellow = new UnityEngine.Color(1.00f, 0.82f, 0.12f, 1f);
            UnityEngine.Color teal = new UnityEngine.Color(0.08f, 0.66f, 0.72f, 1f);
            UnityEngine.Color emerald = new UnityEngine.Color(0.14f, 0.66f, 0.30f, 1f);
            UnityEngine.Color deepMaroon = new UnityEngine.Color(0.55f, 0.08f, 0.24f, 1f);

            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Atan2(dy, dx);

                    if (r > 0.97f)
                    {
                        pixels[y * size + x] = new UnityEngine.Color(0f, 0f, 0f, 0f);
                        continue;
                    }

                    UnityEngine.Color c = deepMaroon;

                    // Outer marigold scalloped border
                    float outerPetal = 0.82f + 0.11f * Mathf.Cos(a * 16f);
                    if (r > outerPetal)
                    {
                        c = new UnityEngine.Color(0f, 0f, 0f, 0f);
                    }
                    else if (r > outerPetal - 0.055f)
                    {
                        c = (Mathf.Cos(a * 32f) > 0f) ? yellow : saffron;
                    }
                    else if (r > 0.70f)
                    {
                        c = deepMaroon;
                        float dotWave = Mathf.Abs(Mathf.Sin(a * 16f));
                        if (Mathf.Abs(r - 0.755f) < 0.025f && dotWave < 0.45f) c = whiteRice;
                    }
                    else if (r > 0.48f)
                    {
                        float lotusOuter = 0.48f + 0.21f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 6f)), 0.75f);
                        if (r <= lotusOuter)
                        {
                            c = (r > lotusOuter - 0.022f) ? whiteRice : magenta;
                            if (r > 0.52f && r < 0.58f && Mathf.Abs(Mathf.Cos(a * 6f)) > 0.78f) c = yellow;
                        }
                        else
                        {
                            c = teal;
                        }
                    }
                    else if (r > 0.27f)
                    {
                        float innerPetal = 0.27f + 0.20f * Mathf.Pow(Mathf.Abs(Mathf.Sin(a * 6f)), 0.85f);
                        if (r <= innerPetal)
                        {
                            c = (r > innerPetal - 0.02f) ? whiteRice : saffron;
                        }
                        else
                        {
                            c = emerald;
                        }
                    }
                    else if (r > 0.12f)
                    {
                        float star = 0.12f + 0.14f * Mathf.Abs(Mathf.Cos(a * 4f));
                        c = (r <= star) ? yellow : magenta;
                    }
                    else
                    {
                        c = r < 0.055f ? whiteRice : saffron;
                    }

                    // Slight powder grain so it feels drawn in chalk & gulal.
                    if (c.a > 0.1f)
                    {
                        float grain = (Hash01(x * 31 + y * 57) - 0.5f) * 0.08f;
                        c.r = Mathf.Clamp01(c.r + grain);
                        c.g = Mathf.Clamp01(c.g + grain);
                        c.b = Mathf.Clamp01(c.b + grain);
                    }
                    pixels[y * size + x] = c;
                }
            }

            WritePng(tex, pixels, path, false, true);
        }

        private static void GenerateToranBanner(string path, int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color32[] pixels = new Color32[w * h];

            UnityEngine.Color[] flags =
            {
                new UnityEngine.Color(0.99f, 0.45f, 0.08f, 1f), // Marigold orange
                new UnityEngine.Color(0.95f, 0.16f, 0.52f, 1f), // Festive pink
                new UnityEngine.Color(1.00f, 0.82f, 0.12f, 1f), // Turmeric yellow
                new UnityEngine.Color(0.10f, 0.68f, 0.72f, 1f), // Turquoise
                new UnityEngine.Color(0.16f, 0.68f, 0.30f, 1f)  // Mango leaf green
            };
            UnityEngine.Color goldCord = new UnityEngine.Color(0.92f, 0.72f, 0.18f, 1f);

            int flagCount = 8;
            float flagW = w / (float)flagCount;

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)h; // 1 = top, 0 = bottom
                for (int x = 0; x < w; x++)
                {
                    int idx = Mathf.FloorToInt(x / flagW);
                    float lx = (x % flagW) / flagW; // 0..1 inside one pennant

                    if (ny > 0.90f)
                    {
                        pixels[y * w + x] = goldCord;
                        continue;
                    }

                    // Inverted triangular festive pennant hanging down.
                    float halfWidthAtY = Mathf.Clamp01((ny - 0.08f) / 0.82f) * 0.48f;
                    float distCenter = Mathf.Abs(lx - 0.5f);
                    if (ny >= 0.08f && distCenter <= halfWidthAtY)
                    {
                        UnityEngine.Color c = flags[idx % flags.Length];
                        if (distCenter > halfWidthAtY - 0.04f || ny < 0.13f)
                        {
                            c = goldCord;
                        }
                        pixels[y * w + x] = c;
                    }
                    else
                    {
                        pixels[y * w + x] = new UnityEngine.Color(0f, 0f, 0f, 0f);
                    }
                }
            }

            WritePng(tex, pixels, path, true, true);
        }

        private static void WritePng(Texture2D tex, Color32[] pixels, string path, bool repeat, bool alphaIsTransparency)
        {
            tex.SetPixels32(pixels);
            tex.Apply();

            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            string fullDir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(fullDir) && !Directory.Exists(fullDir))
            {
                Directory.CreateDirectory(fullDir);
            }

            File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.alphaIsTransparency = alphaIsTransparency;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 4;
                importer.maxTextureSize = 1024;
                importer.SaveAndReimport();
            }
        }

        private static float Hash01(int seed)
        {
            unchecked
            {
                int n = seed;
                n = (n << 13) ^ n;
                int m = (n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff;
                return m / 2147483647f;
            }
        }
    }
}
