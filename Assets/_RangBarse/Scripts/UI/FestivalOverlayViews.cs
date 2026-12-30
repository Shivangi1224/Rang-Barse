using System;
using System.Collections.Generic;
using RangBarse.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Shared modal overlays used by both the Main Menu and Pause Menu:
    /// How to Play, Settings (audio, sensitivity, graphics, fullscreen, UI scale, reduced FX),
    /// Credits, and Quit Confirmation.
    /// </summary>
    public class FestivalOverlayViews : MonoBehaviour
    {
        public enum ActiveOverlay
        {
            None = 0,
            HowToPlay = 1,
            Settings = 2,
            Credits = 3,
            QuitConfirm = 4
        }

        private CanvasGroup howToPlayGroup;
        private CanvasGroup settingsGroup;
        private CanvasGroup creditsGroup;
        private CanvasGroup quitGroup;

        private UnityEngine.UI.Button howToBackButton;
        private UnityEngine.UI.Button settingsBackButton;
        private UnityEngine.UI.Button creditsBackButton;
        private UnityEngine.UI.Button quitCancelButton;
        private UnityEngine.UI.Button quitConfirmButton;

        private UnityEngine.UI.Slider masterSlider;
        private UnityEngine.UI.Slider musicSlider;
        private UnityEngine.UI.Slider sfxSlider;
        private UnityEngine.UI.Slider sensSlider;
        private UnityEngine.UI.Slider uiScaleSlider;
        private TextMeshProUGUI masterValText;
        private TextMeshProUGUI musicValText;
        private TextMeshProUGUI sfxValText;
        private TextMeshProUGUI sensValText;
        private TextMeshProUGUI uiScaleValText;
        private TextMeshProUGUI qualityLabelText;
        private TextMeshProUGUI fullscreenLabelText;
        private TextMeshProUGUI reducedFxLabelText;

        private AudioManager audioManager;
        private Action onOverlayClosed;
        private ActiveOverlay currentOverlay;
        private bool built;

        public ActiveOverlay CurrentOverlay => currentOverlay;
        public bool IsAnyOpen => currentOverlay != ActiveOverlay.None;

        /// <summary>Builds all overlay panels under the provided root canvas transform.</summary>
        public void Build(Transform root, AudioManager audio)
        {
            if (built)
            {
                return;
            }

            built = true;
            audioManager = audio;
            UISettingsStore.EnsureLoaded();

            BuildHowToPlay(root);
            BuildSettings(root);
            BuildCredits(root);
            BuildQuitConfirm(root);
            SyncControlsFromStore();
            CloseAll();
        }

        public void OpenHowToPlay(Action onClose = null) => Open(ActiveOverlay.HowToPlay, howToPlayGroup, howToBackButton, onClose);
        public void OpenSettings(Action onClose = null)
        {
            SyncControlsFromStore();
            Open(ActiveOverlay.Settings, settingsGroup, settingsBackButton, onClose);
        }
        public void OpenCredits(Action onClose = null) => Open(ActiveOverlay.Credits, creditsGroup, creditsBackButton, onClose);
        public void OpenQuitConfirm(Action onClose = null) => Open(ActiveOverlay.QuitConfirm, quitGroup, quitCancelButton, onClose);

        /// <summary>Closes whichever overlay is currently open and fires the return callback.</summary>
        public void CloseCurrent()
        {
            if (currentOverlay == ActiveOverlay.None)
            {
                return;
            }

            CloseAll();
            Action cb = onOverlayClosed;
            onOverlayClosed = null;
            cb?.Invoke();
        }

        public void CloseAll()
        {
            currentOverlay = ActiveOverlay.None;
            FestivalUIBuilder.SetVisible(howToPlayGroup, false);
            FestivalUIBuilder.SetVisible(settingsGroup, false);
            FestivalUIBuilder.SetVisible(creditsGroup, false);
            FestivalUIBuilder.SetVisible(quitGroup, false);
        }

        private void Open(ActiveOverlay target, CanvasGroup group, UnityEngine.UI.Button focusButton, Action onClose)
        {
            CloseAll();
            currentOverlay = target;
            onOverlayClosed = onClose;
            FestivalUIBuilder.SetVisible(group, true);
            if (group != null)
            {
                group.transform.SetAsLastSibling();
            }

            if (focusButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(focusButton.gameObject);
            }
        }

        private CanvasGroup CreateModalFrame(Transform root, string name, string title, string subtitle, Vector2 size, out RectTransform body)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(root, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            FestivalUIBuilder.Stretch(rt);

            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.DeepIndigoScrim;
            scrim.raycastTarget = true;

            RectTransform card = FestivalUIBuilder.CreatePanel(go.transform, "Card", FestivalUIPalette.DeepIndigoPanel, true, true);
            card.sizeDelta = size;
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = Vector2.zero;
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.55f), 2f);

            RectTransform accentBar = FestivalUIBuilder.CreatePanel(card, "AccentStrip", FestivalUIPalette.FestivalPink, false, false);
            accentBar.anchorMin = new Vector2(0f, 1f);
            accentBar.anchorMax = new Vector2(1f, 1f);
            accentBar.pivot = new Vector2(0.5f, 1f);
            accentBar.anchoredPosition = Vector2.zero;
            accentBar.sizeDelta = new Vector2(0f, 6f);

            TextMeshProUGUI titleTmp = FestivalUIBuilder.CreateText(
                card, "Title", title, 40f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            titleTmp.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTmp.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTmp.rectTransform.pivot = new Vector2(0.5f, 1f);
            titleTmp.rectTransform.anchoredPosition = new Vector2(0f, -24f);
            titleTmp.rectTransform.sizeDelta = new Vector2(-88f, 52f);

            TextMeshProUGUI subTmp = FestivalUIBuilder.CreateText(
                card, "Subtitle", subtitle, 20f, FestivalUIPalette.Marigold, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            subTmp.rectTransform.anchorMin = new Vector2(0f, 1f);
            subTmp.rectTransform.anchorMax = new Vector2(1f, 1f);
            subTmp.rectTransform.pivot = new Vector2(0.5f, 1f);
            subTmp.rectTransform.anchoredPosition = new Vector2(0f, -72f);
            subTmp.rectTransform.sizeDelta = new Vector2(-88f, 30f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card, false);
            body = bodyGo.GetComponent<RectTransform>();
            FestivalUIBuilder.Stretch(body, 44f, 96f, 44f, 118f);

            return go.GetComponent<CanvasGroup>();
        }

        private void BuildHowToPlay(Transform root)
        {
            howToPlayGroup = CreateModalFrame(
                root,
                "Overlay_HowToPlay",
                "HOW TO PLAY",
                "12 Competitors enter the Holi Battlegrounds — colour rivals to 100 saturation!",
                new Vector2(1380f, 760f),
                out RectTransform body);

            string[] titles = { "1. AIM & HIT", "2. SATURATE", "3. ELIMINATE", "4. SECRET WAR" };
            string[] descs =
            {
                "Target rival competitors with water streams, balloons, gulal, foam, or colour bombs.",
                "Every hit paints body regions and raises rival ColorSaturation (0 to 100). Avoid face water!",
                "At 100 saturation, rivals celebrate and exit the arena. Last competitor standing wins!",
                "Use smoke screens to hide, wearables for disguise, and respect Safe Zones."
            };
            UnityEngine.Color[] accents =
            {
                FestivalUIPalette.FestivalPink,
                FestivalUIPalette.VibrantCyan,
                FestivalUIPalette.Marigold,
                FestivalUIPalette.RichViolet
            };

            GameObject rowGo = new GameObject("StepCards", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            rowGo.transform.SetParent(body, false);
            RectTransform rowRt = rowGo.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 0.24f);
            rowRt.anchorMax = new Vector2(1f, 0.98f);
            rowRt.offsetMin = Vector2.zero;
            rowRt.offsetMax = Vector2.zero;

            HorizontalLayoutGroup hlg = rowGo.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 22f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            for (int i = 0; i < 4; i++)
            {
                RectTransform card = FestivalUIBuilder.CreatePanel(rowGo.transform, "StepCard_" + i, FestivalUIPalette.DeepIndigoCard, true, false);
                FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(accents[i], 0.7f), 2f);

                RectTransform bar = FestivalUIBuilder.CreatePanel(card, "TopAccent", accents[i], false, false);
                bar.anchorMin = new Vector2(0f, 1f);
                bar.anchorMax = new Vector2(1f, 1f);
                bar.pivot = new Vector2(0.5f, 1f);
                bar.anchoredPosition = Vector2.zero;
                bar.sizeDelta = new Vector2(0f, 8f);

                TextMeshProUGUI ct = FestivalUIBuilder.CreateText(card, "Heading", titles[i], 28f, accents[i], FontStyles.Bold, TextAlignmentOptions.TopLeft);
                ct.rectTransform.anchorMin = new Vector2(0f, 0.62f);
                ct.rectTransform.anchorMax = new Vector2(1f, 1f);
                ct.rectTransform.offsetMin = new Vector2(22f, 0f);
                ct.rectTransform.offsetMax = new Vector2(-22f, -26f);

                TextMeshProUGUI cd = FestivalUIBuilder.CreateText(card, "Body", descs[i], 21f, FestivalUIPalette.WarmCream, FontStyles.Normal, TextAlignmentOptions.TopLeft);
                cd.textWrappingMode = TextWrappingModes.Normal;
                cd.rectTransform.anchorMin = new Vector2(0f, 0.08f);
                cd.rectTransform.anchorMax = new Vector2(1f, 0.62f);
                cd.rectTransform.offsetMin = new Vector2(22f, 16f);
                cd.rectTransform.offsetMax = new Vector2(-22f, -6f);
            }

            RectTransform controlsStrip = FestivalUIBuilder.CreatePanel(body, "ControlsStrip", FestivalUIPalette.WithAlpha(FestivalUIPalette.RichVioletSoft, 0.55f), true, false);
            controlsStrip.anchorMin = new Vector2(0f, 0.0f);
            controlsStrip.anchorMax = new Vector2(1f, 0.19f);
            controlsStrip.offsetMin = Vector2.zero;
            controlsStrip.offsetMax = Vector2.zero;

            TextMeshProUGUI ctrlText = FestivalUIBuilder.CreateText(
                controlsStrip,
                "ControlsText",
                "WASD Move  |  Shift Sprint  |  Ctrl Crouch  |  Space Jump  |  LMB Use  |  RMB Aim  |  R Reload  |  1-4 / Scroll Switch  |  Tab Loadout  |  F Emote  |  Esc / P Pause",
                20f,
                FestivalUIPalette.WarmCream,
                FontStyles.Bold,
                TextAlignmentOptions.Center);
            ctrlText.textWrappingMode = TextWrappingModes.Normal;
            FestivalUIBuilder.Stretch(ctrlText.rectTransform, 24f, 8f, 24f, 8f);

            howToBackButton = FestivalUIBuilder.CreateButton(
                howToPlayGroup.transform.Find("Card"),
                "BackButton",
                "BACK",
                FestivalUIPalette.Marigold,
                FestivalUIPalette.DarkInk,
                22f,
                new Vector2(220f, 58f),
                CloseCurrent,
                true);
            FestivalUIBuilder.Place(howToBackButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(220f, 58f));
        }

        private void BuildSettings(Transform root)
        {
            settingsGroup = CreateModalFrame(
                root,
                "Overlay_Settings",
                "SETTINGS",
                "Tune audio, camera sensitivity, visuals, and accessibility.",
                new Vector2(1180f, 800f),
                out RectTransform body);

            float y = 0f;
            masterSlider = AddSliderRow(body, "Master Volume", 0f, 1f, UISettingsStore.MasterVolume, FestivalUIPalette.Marigold, ref y, out masterValText, v =>
            {
                UISettingsStore.SetMasterVolume(v);
                ApplyAudioVolumes();
                masterValText.text = Mathf.RoundToInt(v * 100f) + "%";
            });
            musicSlider = AddSliderRow(body, "Music Volume", 0f, 1f, UISettingsStore.MusicVolume, FestivalUIPalette.FestivalPink, ref y, out musicValText, v =>
            {
                UISettingsStore.SetMusicVolume(v);
                ApplyAudioVolumes();
                musicValText.text = Mathf.RoundToInt(v * 100f) + "%";
            });
            sfxSlider = AddSliderRow(body, "Effects Volume", 0f, 1f, UISettingsStore.EffectsVolume, FestivalUIPalette.VibrantCyan, ref y, out sfxValText, v =>
            {
                UISettingsStore.SetEffectsVolume(v);
                ApplyAudioVolumes();
                sfxValText.text = Mathf.RoundToInt(v * 100f) + "%";
            });
            sensSlider = AddSliderRow(body, "Mouse Sensitivity", 0.35f, 2.5f, UISettingsStore.MouseSensitivity, FestivalUIPalette.RichViolet, ref y, out sensValText, v =>
            {
                UISettingsStore.SetMouseSensitivity(v);
                sensValText.text = v.ToString("0.00") + "x";
            });
            uiScaleSlider = AddSliderRow(body, "UI Scale (Accessibility)", 0.85f, 1.25f, UISettingsStore.UiScale, FestivalUIPalette.EmeraldStatus, ref y, out uiScaleValText, v =>
            {
                UISettingsStore.SetUiScale(v);
                uiScaleValText.text = Mathf.RoundToInt(v * 100f) + "%";
            });

            // Toggle / Cycle row for Graphics Quality, Fullscreen, Reduced Effects
            GameObject togglesGo = new GameObject("OptionButtons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            togglesGo.transform.SetParent(body, false);
            RectTransform tRt = togglesGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0f);
            tRt.anchorMax = new Vector2(1f, 0f);
            tRt.pivot = new Vector2(0.5f, 0f);
            tRt.anchoredPosition = new Vector2(0f, 16f);
            tRt.sizeDelta = new Vector2(0f, 92f);

            HorizontalLayoutGroup thlg = togglesGo.GetComponent<HorizontalLayoutGroup>();
            thlg.spacing = 20f;
            thlg.childControlWidth = true;
            thlg.childControlHeight = true;
            thlg.childForceExpandWidth = true;
            thlg.childForceExpandHeight = true;

            qualityLabelText = CreateCycleButton(togglesGo.transform, "QualityBtn", "Graphics Quality", CycleQuality);
            fullscreenLabelText = CreateCycleButton(togglesGo.transform, "FullscreenBtn", "Display Mode", ToggleFullscreen);
            reducedFxLabelText = CreateCycleButton(togglesGo.transform, "ReducedFxBtn", "Reduced Screen FX", ToggleReducedFx);

            Transform card = settingsGroup.transform.Find("Card");
            UnityEngine.UI.Button resetBtn = FestivalUIBuilder.CreateButton(
                card, "ResetDefaultsBtn", "RESET DEFAULTS", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCreamMuted, 19f, new Vector2(220f, 56f), () =>
                {
                    UISettingsStore.ResetDefaults();
                    SyncControlsFromStore();
                    ApplyAudioVolumes();
                }, true);
            FestivalUIBuilder.AddBorder(resetBtn.gameObject, FestivalUIPalette.SoftBorder, 1.5f);
            FestivalUIBuilder.Place(resetBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-140f, 22f), new Vector2(230f, 56f));

            settingsBackButton = FestivalUIBuilder.CreateButton(
                card, "BackButton", "DONE", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 22f, new Vector2(220f, 56f), CloseCurrent, true);
            FestivalUIBuilder.Place(settingsBackButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(140f, 22f), new Vector2(220f, 56f));
        }

        private UnityEngine.UI.Slider AddSliderRow(
            Transform parent,
            string label,
            float min,
            float max,
            float initial,
            UnityEngine.Color fill,
            ref float yOffset,
            out TextMeshProUGUI valueText,
            Action<float> onChanged)
        {
            RectTransform row = FestivalUIBuilder.CreatePanel(parent, "Row_" + label, FestivalUIPalette.DeepIndigoCard, true, false);
            row.anchorMin = new Vector2(0f, 1f);
            row.anchorMax = new Vector2(1f, 1f);
            row.pivot = new Vector2(0.5f, 1f);
            row.anchoredPosition = new Vector2(0f, -yOffset);
            row.sizeDelta = new Vector2(0f, 76f);
            yOffset += 90f;

            TextMeshProUGUI lbl = FestivalUIBuilder.CreateText(row, "Label", label, 23f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            lbl.rectTransform.anchorMax = new Vector2(0.42f, 1f);
            lbl.rectTransform.offsetMin = new Vector2(28f, 0f);
            lbl.rectTransform.offsetMax = Vector2.zero;

            UnityEngine.UI.Slider slider = FestivalUIBuilder.CreateSlider(row, "Slider", min, max, initial, fill);
            RectTransform sRt = slider.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.44f, 0.5f);
            sRt.anchorMax = new Vector2(0.84f, 0.5f);
            sRt.pivot = new Vector2(0.5f, 0.5f);
            sRt.offsetMin = new Vector2(0f, -18f);
            sRt.offsetMax = new Vector2(0f, 18f);

            valueText = FestivalUIBuilder.CreateText(row, "Value", "100%", 23f, fill, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            valueText.rectTransform.anchorMin = new Vector2(0.85f, 0f);
            valueText.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueText.rectTransform.offsetMin = Vector2.zero;
            valueText.rectTransform.offsetMax = new Vector2(-28f, 0f);

            slider.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            return slider;
        }

        private TextMeshProUGUI CreateCycleButton(Transform parent, string name, string caption, UnityEngine.Events.UnityAction onClick)
        {
            UnityEngine.UI.Button btn = FestivalUIBuilder.CreateButton(parent, name, string.Empty, FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 20f, Vector2.zero, onClick, false);
            FestivalUIBuilder.AddBorder(btn.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.45f), 1.5f);

            TextMeshProUGUI cap = FestivalUIBuilder.CreateText(btn.transform, "Caption", caption.ToUpperInvariant(), 14f, FestivalUIPalette.WarmCreamMuted, FontStyles.Bold, TextAlignmentOptions.Top);
            cap.rectTransform.anchorMin = new Vector2(0f, 0.52f);
            cap.rectTransform.anchorMax = new Vector2(1f, 1f);
            cap.rectTransform.offsetMin = new Vector2(12f, 0f);
            cap.rectTransform.offsetMax = new Vector2(-12f, -14f);

            TextMeshProUGUI val = FestivalUIBuilder.CreateText(btn.transform, "Value", "-", 22f, FestivalUIPalette.Marigold, FontStyles.Bold, TextAlignmentOptions.Bottom);
            val.rectTransform.anchorMin = new Vector2(0f, 0f);
            val.rectTransform.anchorMax = new Vector2(1f, 0.56f);
            val.rectTransform.offsetMin = new Vector2(12f, 14f);
            val.rectTransform.offsetMax = new Vector2(-12f, 0f);

            return val;
        }

        private void BuildCredits(Transform root)
        {
            creditsGroup = CreateModalFrame(
                root,
                "Overlay_Credits",
                "CREDITS",
                "Rang Barse - A festival-inspired third-person colour action game.",
                new Vector2(980f, 640f),
                out RectTransform body);

            string creditsCopy =
                "<b>DESIGN, ENGINEERING & DIRECTION</b>\n" +
                "Shivangi Gupta - Rang Barse Competition Build\n\n" +
                "<b>THEME & FESTIVAL INSPIRATION</b>\n" +
                "Bura na mano, Holi hai - Celebrating colour, joy, and playful stealth.\n\n" +
                "<b>TECHNOLOGY</b>\n" +
                "Unity 6.7 LTS  |  Universal Render Pipeline  |  TextMeshPro  |  New Input System\n\n" +
                "<b>SPECIAL THANKS</b>\n" +
                "Competition judges, playtesters, and friends who helped shape the courtyard.";

            TextMeshProUGUI txt = FestivalUIBuilder.CreateText(
                body, "CreditsBody", creditsCopy, 22f, FestivalUIPalette.WarmCream, FontStyles.Normal, TextAlignmentOptions.Center);
            txt.textWrappingMode = TextWrappingModes.Normal;
            FestivalUIBuilder.Stretch(txt.rectTransform, 18f, 12f, 18f, 12f);

            creditsBackButton = FestivalUIBuilder.CreateButton(
                creditsGroup.transform.Find("Card"),
                "BackButton",
                "BACK",
                FestivalUIPalette.Marigold,
                FestivalUIPalette.DarkInk,
                22f,
                new Vector2(220f, 58f),
                CloseCurrent,
                true);
            FestivalUIBuilder.Place(creditsBackButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(220f, 58f));
        }

        private void BuildQuitConfirm(Transform root)
        {
            quitGroup = CreateModalFrame(
                root,
                "Overlay_QuitConfirm",
                "LEAVE FESTIVAL?",
                "Return to desktop now?",
                new Vector2(680f, 340f),
                out _);

            Transform card = quitGroup.transform.Find("Card");
            quitCancelButton = FestivalUIBuilder.CreateButton(
                card, "StayButton", "KEEP PLAYING", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 22f, new Vector2(230f, 60f), CloseCurrent, true);
            FestivalUIBuilder.Place(quitCancelButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-132f, 48f), new Vector2(230f, 60f));

            quitConfirmButton = FestivalUIBuilder.CreateButton(
                card, "QuitButton", "QUIT", FestivalUIPalette.FestivalPink, FestivalUIPalette.WarmCream, 22f, new Vector2(200f, 60f), ExecuteQuit, true);
            FestivalUIBuilder.Place(quitConfirmButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(132f, 48f), new Vector2(200f, 60f));
        }

        private void SyncControlsFromStore()
        {
            if (masterSlider != null) masterSlider.SetValueWithoutNotify(UISettingsStore.MasterVolume);
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(UISettingsStore.MusicVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(UISettingsStore.EffectsVolume);
            if (sensSlider != null) sensSlider.SetValueWithoutNotify(UISettingsStore.MouseSensitivity);
            if (uiScaleSlider != null) uiScaleSlider.SetValueWithoutNotify(UISettingsStore.UiScale);

            if (masterValText != null) masterValText.text = Mathf.RoundToInt(UISettingsStore.MasterVolume * 100f) + "%";
            if (musicValText != null) musicValText.text = Mathf.RoundToInt(UISettingsStore.MusicVolume * 100f) + "%";
            if (sfxValText != null) sfxValText.text = Mathf.RoundToInt(UISettingsStore.EffectsVolume * 100f) + "%";
            if (sensValText != null) sensValText.text = UISettingsStore.MouseSensitivity.ToString("0.00") + "x";
            if (uiScaleValText != null) uiScaleValText.text = Mathf.RoundToInt(UISettingsStore.UiScale * 100f) + "%";

            if (qualityLabelText != null)
            {
                string[] names = QualitySettings.names;
                qualityLabelText.text = names != null && names.Length > 0
                    ? names[Mathf.Clamp(UISettingsStore.GraphicsQuality, 0, names.Length - 1)]
                    : "Medium";
            }

            if (fullscreenLabelText != null)
            {
                fullscreenLabelText.text = UISettingsStore.IsFullscreen ? "Fullscreen" : "Windowed";
            }

            if (reducedFxLabelText != null)
            {
                reducedFxLabelText.text = UISettingsStore.ReducedScreenEffects ? "On (Gentle)" : "Standard";
            }
        }

        private void CycleQuality()
        {
            int count = Mathf.Max(1, QualitySettings.names.Length);
            UISettingsStore.SetGraphicsQuality((UISettingsStore.GraphicsQuality + 1) % count);
            SyncControlsFromStore();
        }

        private void ToggleFullscreen()
        {
            UISettingsStore.SetFullscreen(!UISettingsStore.IsFullscreen);
            SyncControlsFromStore();
        }

        private void ToggleReducedFx()
        {
            UISettingsStore.SetReducedScreenEffects(!UISettingsStore.ReducedScreenEffects);
            SyncControlsFromStore();
        }

        private void ApplyAudioVolumes()
        {
            if (audioManager != null)
            {
                audioManager.SetMusicVolume(UISettingsStore.MusicVolume);
                audioManager.SetEffectsVolume(UISettingsStore.EffectsVolume);
            }
        }

        private static void ExecuteQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
