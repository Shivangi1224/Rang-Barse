using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.Tools
{
    /// <summary>
    /// Lightweight runtime HUD banner displaying the active water weapon slot, name,
    /// resource readout (Water, Pressure, Battery, Batch, Charge), and quick key hints.
    /// Automatically pinned top-right above MatchHUD_Canvas and below Pause MenuUI_Canvas.
    /// </summary>
    public class WaterWeaponHud : MonoBehaviour
    {
        private WeaponInventorySelector selector;
        private WaterWeaponBehavior behavior;
        private Canvas hudCanvas;
        private Text titleText;
        private Text statsText;
        private Image accentBar;
        private float nextRefreshTime;

        /// <summary>Builds the compact HUD panel and binds it to the player's weapon components.</summary>
        public void Initialize(WeaponInventorySelector inventorySelector, WaterWeaponBehavior weaponBehavior)
        {
            selector = inventorySelector;
            behavior = weaponBehavior;

            if (selector != null)
            {
                selector.OnSlotSelected += HandleSlotSelected;
            }

            if (behavior != null)
            {
                behavior.OnWeaponStateChanged += HandleStateChanged;
            }

            BuildUi();
            RefreshDisplay();
        }

        private void OnDestroy()
        {
            if (selector != null)
            {
                selector.OnSlotSelected -= HandleSlotSelected;
            }

            if (behavior != null)
            {
                behavior.OnWeaponStateChanged -= HandleStateChanged;
            }
        }

        private void Update()
        {
            if (hudCanvas != null)
            {
                bool activeInPlay = Time.timeScale > 0f;
                if (hudCanvas.enabled != activeInPlay)
                {
                    hudCanvas.enabled = activeInPlay;
                }
            }

            if (Time.unscaledTime >= nextRefreshTime)
            {
                nextRefreshTime = Time.unscaledTime + 0.1f;
                RefreshDisplay();
            }
        }

        private void HandleSlotSelected(int index, WeaponDefinition def) => RefreshDisplay();
        private void HandleStateChanged(WeaponDefinition def, WeaponResourceState st) => RefreshDisplay();

        private void RefreshDisplay()
        {
            if (titleText == null || statsText == null || behavior == null || selector == null)
            {
                return;
            }

            WeaponDefinition def = behavior.ActiveDefinition;
            WeaponResourceState st = behavior.ActiveState;
            if (def == null || st == null)
            {
                return;
            }

            int slotNum = selector.SelectedIndex + 1;
            int total = selector.SlotCount;
            titleText.text = $"[{slotNum}/{total}] {def.DisplayName}";

            if (accentBar != null)
            {
                accentBar.color = def.AccentColor;
            }

            string readout = string.Empty;
            if (st.MaxWater > 0f)
            {
                readout += $"Water {Mathf.RoundToInt(st.Water)}/{Mathf.RoundToInt(st.MaxWater)}  ";
            }
            if (st.MaxPressure > 0f)
            {
                readout += $"Pressure {Mathf.RoundToInt(st.Pressure)}%  ";
            }
            if (st.MaxBattery > 0f)
            {
                readout += $"Battery {Mathf.RoundToInt(st.Battery)}%  ";
            }
            if (st.MaxBatchCount > 0)
            {
                readout += $"Balloons {st.BatchCount}/{st.MaxBatchCount}  ";
            }
            if (st.IsCharging)
            {
                readout += $"Charge {Mathf.RoundToInt(st.ChargeNormalized * 100f)}%  ";
            }
            if (def.RequiresPumpBeforeShot && !st.IsPumped)
            {
                readout += "[PUMP: R/RMB]  ";
            }
            if (st.IsHighOutputActive)
            {
                readout += "[TURBO]  ";
            }

            statsText.text = $"{readout.Trim()}\nQ: Next  |  Scroll: Cycle  |  R: Refill/Pump  |  RMB: Aim/Alt";
        }

        private void BuildUi()
        {
            hudCanvas = GetComponent<Canvas>();
            if (hudCanvas == null)
            {
                hudCanvas = gameObject.AddComponent<Canvas>();
            }
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.overrideSorting = true;
            hudCanvas.sortingOrder = 100;
            hudCanvas.pixelPerfect = false;
            hudCanvas.enabled = true;

            RectTransform canvasRect = hudCanvas.GetComponent<RectTransform>();
            if (canvasRect != null)
            {
                canvasRect.localScale = Vector3.one;
            }

            CanvasScaler scaler = GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = gameObject.AddComponent<CanvasScaler>();
            }
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Anchor compact cream card cleanly in the top-right corner at all aspect ratios.
            GameObject cardGo = new GameObject("WaterWeaponCard", typeof(RectTransform));
            cardGo.transform.SetParent(hudCanvas.transform, false);
            Image cardBg = cardGo.AddComponent<Image>();
            cardBg.color = new UnityEngine.Color(0.969f, 0.945f, 0.902f, 0.97f);
            cardBg.raycastTarget = false;

            Outline outline = cardGo.AddComponent<Outline>();
            outline.effectColor = new UnityEngine.Color(0.165f, 0.094f, 0.071f, 0.85f);
            outline.effectDistance = new Vector2(2f, -2f);

            RectTransform cardRect = cardBg.rectTransform;
            cardRect.anchorMin = new Vector2(1f, 1f);
            cardRect.anchorMax = new Vector2(1f, 1f);
            cardRect.pivot = new Vector2(1f, 1f);
            cardRect.anchoredPosition = new Vector2(-20f, -20f);
            cardRect.sizeDelta = new Vector2(360f, 84f);
            cardRect.localScale = Vector3.one;
            cardGo.SetActive(true);

            GameObject barGo = new GameObject("AccentBar", typeof(RectTransform));
            barGo.transform.SetParent(cardGo.transform, false);
            accentBar = barGo.AddComponent<Image>();
            accentBar.color = new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f);
            accentBar.raycastTarget = false;
            RectTransform barRect = accentBar.rectTransform;
            barRect.anchorMin = new Vector2(0f, 0f);
            barRect.anchorMax = new Vector2(0f, 1f);
            barRect.pivot = new Vector2(0f, 0.5f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(8f, 0f);
            barRect.localScale = Vector3.one;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            GameObject titleGo = new GameObject("WeaponTitle", typeof(RectTransform));
            titleGo.transform.SetParent(cardGo.transform, false);
            titleText = titleGo.AddComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 18;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new UnityEngine.Color(0.165f, 0.094f, 0.071f, 1f);
            titleText.alignment = TextAnchor.MiddleLeft;
            titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            titleText.verticalOverflow = VerticalWrapMode.Overflow;
            titleText.raycastTarget = false;
            RectTransform titleRect = titleText.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 0.52f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(18f, 0f);
            titleRect.offsetMax = new Vector2(-12f, -6f);
            titleRect.localScale = Vector3.one;

            GameObject statsGo = new GameObject("WeaponStats", typeof(RectTransform));
            statsGo.transform.SetParent(cardGo.transform, false);
            statsText = statsGo.AddComponent<Text>();
            statsText.font = font;
            statsText.fontSize = 12;
            statsText.color = new UnityEngine.Color(0.24f, 0.16f, 0.13f, 0.95f);
            statsText.alignment = TextAnchor.UpperLeft;
            statsText.horizontalOverflow = HorizontalWrapMode.Wrap;
            statsText.verticalOverflow = VerticalWrapMode.Overflow;
            statsText.raycastTarget = false;
            RectTransform statsRect = statsText.rectTransform;
            statsRect.anchorMin = new Vector2(0f, 0f);
            statsRect.anchorMax = new Vector2(1f, 0.54f);
            statsRect.offsetMin = new Vector2(18f, 6f);
            statsRect.offsetMax = new Vector2(-12f, 0f);
            statsRect.localScale = Vector3.one;

            Canvas.ForceUpdateCanvases();
        }
    }
}
