using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Low-allocation factory helpers for constructing consistent uGUI + TextMeshPro hierarchies
    /// with proper raycast hygiene, accessible contrast, and shared rounded/pill styling.
    /// </summary>
    public static class FestivalUIBuilder
    {
        private static Sprite roundedSprite;
        private static Sprite pillSprite;
        private static Sprite softDotSprite;
        private static TMP_FontAsset runtimeFallbackFont;

        /// <summary>Returns the TextMeshPro default SDF font asset when available.</summary>
        public static TMP_FontAsset GetFont()
        {
            if (runtimeFallbackFont != null)
            {
                return runtimeFallbackFont;
            }

            try
            {
                TMP_Settings settings = Resources.Load<TMP_Settings>("TMP Settings");
                if (settings != null && TMP_Settings.defaultFontAsset != null)
                {
                    runtimeFallbackFont = TMP_Settings.defaultFontAsset;
                    return runtimeFallbackFont;
                }
            }
            catch
            {
                // Fallback handled below when TMP Settings are unavailable.
            }

            TMP_FontAsset loaded = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (loaded != null)
            {
                runtimeFallbackFont = loaded;
                return runtimeFallbackFont;
            }

            return null;
        }

        /// <summary>Safely applies TMP outline styling only when the font and shared material exist.</summary>
        public static void TrySetOutline(TextMeshProUGUI tmp, float width, UnityEngine.Color color)
        {
            if (tmp == null || tmp.font == null || tmp.fontSharedMaterial == null)
            {
                return;
            }

            tmp.outlineWidth = width;
            tmp.outlineColor = color;
        }

        /// <summary>Creates a small geometric status icon (dot, diamond, or square) for colour-independent clarity.</summary>
        public static RectTransform CreateStatusIcon(
            Transform parent,
            string name,
            UnityEngine.Color color,
            Vector2 size,
            bool circular = false,
            float rotationDegrees = 0f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(parent, false);
            UnityEngine.UI.Image img = go.GetComponent<UnityEngine.UI.Image>();
            img.color = color;
            img.raycastTarget = false;
            if (circular)
            {
                img.sprite = GetSoftDotSprite();
            }

            RectTransform rt = img.rectTransform;
            rt.sizeDelta = size;
            rt.localRotation = Quaternion.Euler(0f, 0f, rotationDegrees);
            return rt;
        }

        /// <summary>Creates a sliced rounded rectangle sprite for cards and panels.</summary>
        public static Sprite GetRoundedSprite()
        {
            if (roundedSprite != null)
            {
                return roundedSprite;
            }

            const int size = 64;
            const int radius = 14;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Tex_FestivalRounded",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            UnityEngine.Color[] pixels = new UnityEngine.Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius)));
                    float dy = Mathf.Max(0f, Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    pixels[y * size + x] = new UnityEngine.Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            roundedSprite = Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(radius + 2, radius + 2, radius + 2, radius + 2));
            return roundedSprite;
        }

        /// <summary>Creates a pill sprite used for badges and primary action buttons.</summary>
        public static Sprite GetPillSprite()
        {
            if (pillSprite != null)
            {
                return pillSprite;
            }

            const int w = 64;
            const int h = 32;
            const float r = 15.5f;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = "Tex_FestivalPill",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            UnityEngine.Color[] pixels = new UnityEngine.Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = (y + 0.5f) - h * 0.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(r - dist + 0.5f);
                    pixels[y * w + x] = new UnityEngine.Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            pillSprite = Sprite.Create(
                tex,
                new Rect(0, 0, w, h),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(16, 0, 16, 0));
            return pillSprite;
        }

        /// <summary>Creates a soft radial dot sprite for subtle festival particles.</summary>
        public static Sprite GetSoftDotSprite()
        {
            if (softDotSprite != null)
            {
                return softDotSprite;
            }

            const int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Tex_FestivalSoftDot",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            UnityEngine.Color[] pixels = new UnityEngine.Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                    float a = Mathf.Clamp01(1f - d);
                    pixels[y * size + x] = new UnityEngine.Color(1f, 1f, 1f, a * a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            softDotSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            return softDotSprite;
        }

        /// <summary>Creates a stretched UI panel container with optional non-blocking background.</summary>
        public static RectTransform CreatePanel(
            Transform parent,
            string name,
            UnityEngine.Color color,
            bool rounded = true,
            bool blocksRaycasts = false)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(parent, false);
            UnityEngine.UI.Image img = go.GetComponent<UnityEngine.UI.Image>();
            img.color = color;
            img.raycastTarget = blocksRaycasts;
            if (rounded)
            {
                img.sprite = GetRoundedSprite();
                img.type = UnityEngine.UI.Image.Type.Sliced;
            }

            return img.rectTransform;
        }

        /// <summary>Adds a subtle festival hairline border to a UI object.</summary>
        public static void AddBorder(GameObject target, UnityEngine.Color color, float thickness = 2f)
        {
            Outline outline = target.GetComponent<Outline>() ?? target.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(thickness, -thickness);
        }

        /// <summary>Creates a TextMeshProUGUI label with raycastTarget disabled by default.</summary>
        public static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string text,
            float fontSize,
            UnityEngine.Color color,
            FontStyles style = FontStyles.Normal,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft,
            bool raycastTarget = false)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset font = GetFont();
            if (font != null)
            {
                tmp.font = font;
            }

            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = raycastTarget;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        /// <summary>Creates an accessible pill/rounded button with distinct normal, hover, pressed, selected, and disabled states.</summary>
        public static UnityEngine.UI.Button CreateButton(
            Transform parent,
            string name,
            string label,
            UnityEngine.Color bgColor,
            UnityEngine.Color textColor,
            float fontSize,
            Vector2 size,
            UnityAction onClick = null,
            bool usePill = false)
        {
            GameObject go = new GameObject(
                name,
                typeof(RectTransform),
                typeof(UnityEngine.UI.Image),
                typeof(UnityEngine.UI.Button));
            go.transform.SetParent(parent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            UnityEngine.UI.Image img = go.GetComponent<UnityEngine.UI.Image>();
            img.sprite = usePill ? GetPillSprite() : GetRoundedSprite();
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.color = bgColor;
            img.raycastTarget = true;

            UnityEngine.UI.Button btn = go.GetComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = UnityEngine.Color.white;
            cb.highlightedColor = new UnityEngine.Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new UnityEngine.Color(0.84f, 0.84f, 0.84f, 1f);
            cb.selectedColor = FestivalUIPalette.MarigoldBright;
            cb.disabledColor = new UnityEngine.Color(0.6f, 0.6f, 0.6f, 0.55f);
            cb.fadeDuration = 0.12f;
            btn.colors = cb;

            TextMeshProUGUI tmp = CreateText(
                go.transform,
                "Label",
                label,
                fontSize,
                textColor,
                FontStyles.Bold,
                TextAlignmentOptions.Center,
                false);
            Stretch(tmp.rectTransform, 14f, 4f, 14f, 4f);

            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            if (go.GetComponent<UIButtonSquash>() == null)
            {
                go.AddComponent<UIButtonSquash>();
            }

            return btn;
        }

        /// <summary>Creates a styled horizontal slider (0..1 or custom range) with accessible handle contrast.</summary>
        public static UnityEngine.UI.Slider CreateSlider(
            Transform parent,
            string name,
            float min,
            float max,
            float initialValue,
            UnityEngine.Color fillColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Slider));
            go.transform.SetParent(parent, false);
            RectTransform root = go.GetComponent<RectTransform>();
            root.sizeDelta = new Vector2(360f, 34f);

            RectTransform bg = CreatePanel(go.transform, "Background", FestivalUIPalette.WithAlpha(FestivalUIPalette.WarmCream, 0.18f), true, false);
            bg.anchorMin = new Vector2(0f, 0.30f);
            bg.anchorMax = new Vector2(1f, 0.70f);
            bg.offsetMin = Vector2.zero;
            bg.offsetMax = Vector2.zero;

            GameObject fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            RectTransform faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.30f);
            faRt.anchorMax = new Vector2(1f, 0.70f);
            faRt.offsetMin = new Vector2(4f, 0f);
            faRt.offsetMax = new Vector2(-4f, 0f);

            RectTransform fill = CreatePanel(fillArea.transform, "Fill", fillColor, true, false);
            Stretch(fill, 0f, 0f, 0f, 0f);

            GameObject handleArea = new GameObject("HandleSlideArea", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(12f, 0f);
            haRt.offsetMax = new Vector2(-12f, 0f);

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            handleGo.transform.SetParent(handleArea.transform, false);
            UnityEngine.UI.Image handleImg = handleGo.GetComponent<UnityEngine.UI.Image>();
            handleImg.sprite = GetPillSprite();
            handleImg.color = FestivalUIPalette.WarmCream;
            handleImg.raycastTarget = true;
            handleImg.rectTransform.sizeDelta = new Vector2(24f, 28f);

            UnityEngine.UI.Slider slider = go.GetComponent<UnityEngine.UI.Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = Mathf.Clamp(initialValue, min, max);
            slider.fillRect = fill;
            slider.handleRect = handleImg.rectTransform;
            slider.targetGraphic = handleImg;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;

            return slider;
        }

        /// <summary>Creates a horizontal progress bar with fill image.</summary>
        public static UnityEngine.UI.Image CreateBar(
            Transform parent,
            string name,
            UnityEngine.Color bgColor,
            UnityEngine.Color fillColor,
            out RectTransform rootRect)
        {
            rootRect = CreatePanel(parent, name, bgColor, true, false);
            RectTransform fillRect = CreatePanel(rootRect, "Fill", fillColor, true, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = new Vector2(2f, 2f);
            fillRect.offsetMax = new Vector2(-2f, -2f);
            UnityEngine.UI.Image img = fillRect.GetComponent<UnityEngine.UI.Image>();
            img.type = UnityEngine.UI.Image.Type.Filled;
            img.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            img.fillOrigin = 0;
            img.fillAmount = 1f;
            return img;
        }

        /// <summary>Stretches a RectTransform to fill its parent with optional padding.</summary>
        public static void Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>Sets anchor, pivot, anchored position, and size delta in one call.</summary>
        public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        /// <summary>Configures a CanvasGroup's visibility and raycast blocking together.</summary>
        public static void SetVisible(CanvasGroup group, bool visible)
        {
            if (group == null)
            {
                return;
            }

            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
