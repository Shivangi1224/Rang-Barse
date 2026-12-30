using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Redesigned Rang Barse Main Menu featuring an animated title, atmospheric 3D backdrop sway,
    /// subtle non-blocking festival particles placed strictly outside the button column, and
    /// Play, How to Play, Loadout, Settings, Credits, and Quit buttons.
    /// </summary>
    public class FestivalMainMenuView : MonoBehaviour
    {
        private sealed class FloatingParticle
        {
            public RectTransform Rect;
            public UnityEngine.UI.Image Image;
            public Vector2 BasePos;
            public float Speed;
            public float Drift;
            public float Phase;
            public float BaseAlpha;
        }

        private const string CourtyardSceneName = "Courtyard";

        private readonly List<FloatingParticle> particles = new List<FloatingParticle>(22);

        private CanvasGroup homeGroup;
        private TextMeshProUGUI titleText;
        private UnityEngine.UI.Button playButton;
        private FestivalOverlayViews overlays;
        private InventoryLoadoutView loadoutView;
        private ModeSelectionView modeSelectionView;
        private Camera backdropCamera;
        private Vector3 camBasePos;
        private Quaternion camBaseRot;
        private float animTime;

        /// <summary>Builds the Main Menu UI tree under the supplied root canvas transform.</summary>
        public void Build(
            Transform root,
            FestivalOverlayViews overlayViews,
            InventoryLoadoutView inventoryView,
            ModeSelectionView modeView = null)
        {
            overlays = overlayViews;
            loadoutView = inventoryView;
            modeSelectionView = modeView;
            UISettingsStore.EnsureLoaded();

            backdropCamera = Camera.main;
            if (backdropCamera != null)
            {
                camBasePos = backdropCamera.transform.position;
                camBaseRot = backdropCamera.transform.rotation;
                backdropCamera.backgroundColor = FestivalUIPalette.DeepIndigo;
            }

            if (overlays != null) overlays.CloseAll();
            if (loadoutView != null) loadoutView.Close();

            GameObject go = new GameObject("FestivalMainMenu", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            homeGroup = go.GetComponent<CanvasGroup>();

            // Soft left-side indigo gradient scrim so 3D courtyard shines through the right side
            RectTransform leftScrim = FestivalUIBuilder.CreatePanel(go.transform, "LeftBackdropPanel", FestivalUIPalette.WithAlpha(FestivalUIPalette.DeepIndigo, 0.84f), false, false);
            leftScrim.anchorMin = new Vector2(0f, 0f);
            leftScrim.anchorMax = new Vector2(0.50f, 1f);
            leftScrim.offsetMin = Vector2.zero;
            leftScrim.offsetMax = Vector2.zero;

            RectTransform accentEdge = FestivalUIBuilder.CreatePanel(leftScrim, "AccentDivider", FestivalUIPalette.Marigold, false, false);
            accentEdge.anchorMin = new Vector2(1f, 0f);
            accentEdge.anchorMax = new Vector2(1f, 1f);
            accentEdge.pivot = new Vector2(1f, 0.5f);
            accentEdge.anchoredPosition = Vector2.zero;
            accentEdge.sizeDelta = new Vector2(4f, 0f);

            // Subtle non-blocking festival particles & ambient colour blooms confined to the right decorative zone
            SpawnAmbientGlows(go.transform);
            SpawnParticles(go.transform);

            // Brand header
            TextMeshProUGUI eyebrow = FestivalUIBuilder.CreateText(go.transform, "Eyebrow", "HOLI TACTICAL ACTION  |  COMPETITION EDITION", 18f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(eyebrow.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(96f, -92f), new Vector2(720f, 32f));

            titleText = FestivalUIBuilder.CreateText(go.transform, "AnimatedTitle", "RANG BARSE", 92f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.TrySetOutline(titleText, 0.14f, FestivalUIPalette.RichViolet);
            FestivalUIBuilder.Place(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(92f, -132f), new Vector2(780f, 114f));

            TextMeshProUGUI tagline = FestivalUIBuilder.CreateText(go.transform, "Tagline", "Bura na mano, Holi hai - 12 Competitors. Colour your rivals to 100%!", 23f, FestivalUIPalette.MarigoldBright, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(tagline.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(96f, -248f), new Vector2(760f, 40f));

            // Vertical action menu
            GameObject btnCol = new GameObject("MenuButtons", typeof(RectTransform), typeof(VerticalLayoutGroup));
            btnCol.transform.SetParent(go.transform, false);
            RectTransform colRt = btnCol.GetComponent<RectTransform>();
            FestivalUIBuilder.Place(colRt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(96f, -120f), new Vector2(390f, 520f));

            VerticalLayoutGroup vlg = btnCol.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            playButton = AddMenuButton(btnCol.transform, "PlayButton", "PLAY", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 72f, 28f, OnPlayClicked, true);
            AddMenuButton(btnCol.transform, "LoadoutButton", "LOADOUT  (33 ITEMS)", FestivalUIPalette.FestivalPink, FestivalUIPalette.WarmCream, 58f, 21f, OnLoadoutClicked, false);
            AddMenuButton(btnCol.transform, "HowToPlayButton", "HOW TO PLAY", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 56f, 21f, OnHowToPlayClicked, false);
            AddMenuButton(btnCol.transform, "SettingsButton", "SETTINGS", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 56f, 21f, OnSettingsClicked, false);
            AddMenuButton(btnCol.transform, "CreditsButton", "CREDITS", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 54f, 20f, OnCreditsClicked, false);
            AddMenuButton(btnCol.transform, "QuitButton", "QUIT", FestivalUIPalette.RichVioletSoft, FestivalUIPalette.WarmCreamMuted, 52f, 20f, OnQuitClicked, false);

            // Right-bottom festival badge (subtle atmosphere)
            RectTransform badge = FestivalUIBuilder.CreatePanel(go.transform, "ModeBadge", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(badge, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-48f, 44f), new Vector2(360f, 84f));
            FestivalUIBuilder.AddBorder(badge.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.5f), 1.5f);
            TextMeshProUGUI badgeTitle = FestivalUIBuilder.CreateText(badge, "BadgeTitle", "SECRET COLOUR WAR + CLASSIC", 15f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.Center);
            badgeTitle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            badgeTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            badgeTitle.rectTransform.offsetMin = new Vector2(12f, 0f);
            badgeTitle.rectTransform.offsetMax = new Vector2(-12f, -8f);
            TextMeshProUGUI badgeSub = FestivalUIBuilder.CreateText(badge, "BadgeSub", "Press Enter to Play  |  Mouse & Keyboard", 15f, FestivalUIPalette.WarmCreamMuted, FontStyles.Normal, TextAlignmentOptions.Center);
            badgeSub.rectTransform.anchorMin = new Vector2(0f, 0f);
            badgeSub.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            badgeSub.rectTransform.offsetMin = new Vector2(12f, 8f);
            badgeSub.rectTransform.offsetMax = new Vector2(-12f, 0f);

            ShowHome();
        }

        private UnityEngine.UI.Button AddMenuButton(
            Transform parent,
            string name,
            string label,
            UnityEngine.Color bg,
            UnityEngine.Color fg,
            float height,
            float fontSize,
            UnityEngine.Events.UnityAction action,
            bool pill)
        {
            UnityEngine.UI.Button btn = FestivalUIBuilder.CreateButton(parent, name, label, bg, fg, fontSize, new Vector2(0f, height), action, pill);
            LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            if (!pill)
            {
                FestivalUIBuilder.AddBorder(btn.gameObject, FestivalUIPalette.SoftBorder, 1.5f);
            }
            return btn;
        }

        private void SpawnAmbientGlows(Transform parent)
        {
            Sprite dot = FestivalUIBuilder.GetSoftDotSprite();
            UnityEngine.Color[] glowColors =
            {
                FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.24f),
                FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.22f),
                FestivalUIPalette.WithAlpha(FestivalUIPalette.RichViolet, 0.28f),
                FestivalUIPalette.WithAlpha(FestivalUIPalette.FestivalPink, 0.14f)
            };
            Vector2[] offsets =
            {
                new Vector2(390f, 140f),
                new Vector2(610f, -160f),
                new Vector2(280f, -210f),
                new Vector2(490f, 20f)
            };
            float[] sizes = { 520f, 460f, 400f, 620f };

            for (int i = 0; i < glowColors.Length; i++)
            {
                GameObject gGo = new GameObject("FestivalGlow_" + i, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                gGo.transform.SetParent(parent, false);
                UnityEngine.UI.Image img = gGo.GetComponent<UnityEngine.UI.Image>();
                img.sprite = dot;
                img.color = glowColors[i];
                img.raycastTarget = false;
                FestivalUIBuilder.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), offsets[i], new Vector2(sizes[i], sizes[i]));
            }
        }

        private void SpawnParticles(Transform parent)
        {
            UnityEngine.Color[] colors =
            {
                FestivalUIPalette.Marigold,
                FestivalUIPalette.FestivalPink,
                FestivalUIPalette.VibrantCyan,
                FestivalUIPalette.RichViolet,
                FestivalUIPalette.WarmCream
            };

            Sprite dot = FestivalUIBuilder.GetSoftDotSprite();
            for (int i = 0; i < 20; i++)
            {
                GameObject pGo = new GameObject("FestivalParticle_" + i, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                pGo.transform.SetParent(parent, false);
                UnityEngine.UI.Image img = pGo.GetComponent<UnityEngine.UI.Image>();
                img.sprite = dot;
                img.raycastTarget = false;

                UnityEngine.Color col = colors[i % colors.Length];
                float baseAlpha = 0.20f + (i % 4) * 0.08f;
                img.color = FestivalUIPalette.WithAlpha(col, baseAlpha);

                RectTransform rt = img.rectTransform;
                float size = 14f + (i % 5) * 9f;
                Vector2 basePos = new Vector2(180f + (i * 83f) % 720f, -420f + (i * 127f) % 840f);
                FestivalUIBuilder.Place(rt, new Vector2(0.55f, 0.5f), new Vector2(0.5f, 0.5f), basePos, new Vector2(size, size));

                particles.Add(new FloatingParticle
                {
                    Rect = rt,
                    Image = img,
                    BasePos = basePos,
                    Speed = 0.35f + (i % 5) * 0.14f,
                    Drift = 18f + (i % 4) * 10f,
                    Phase = i * 0.9f,
                    BaseAlpha = baseAlpha
                });
            }
        }

        private void Update()
        {
            animTime += Time.unscaledDeltaTime;

            bool reduced = UISettingsStore.ReducedScreenEffects;

            // Gentle title breathing motion
            if (titleText != null)
            {
                float pulse = reduced ? 1f : (1f + Mathf.Sin(animTime * 2.1f) * 0.018f);
                titleText.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
            }

            // Atmospheric 3D background camera sway
            if (backdropCamera != null && !reduced)
            {
                float ox = Mathf.Sin(animTime * 0.25f) * 0.35f;
                float oy = Mathf.Cos(animTime * 0.18f) * 0.12f;
                backdropCamera.transform.position = camBasePos + new Vector3(ox, oy, 0f);
                backdropCamera.transform.rotation = camBaseRot * Quaternion.Euler(oy * 1.5f, ox * 2.4f, 0f);
            }

            // Subtle non-blocking festival particle drift
            float alphaFactor = reduced ? 0.25f : 1f;
            for (int i = 0; i < particles.Count; i++)
            {
                FloatingParticle p = particles[i];
                if (p.Rect == null) continue;
                float dx = Mathf.Sin(animTime * p.Speed + p.Phase) * p.Drift;
                float dy = Mathf.Cos(animTime * p.Speed * 0.8f + p.Phase) * p.Drift;
                p.Rect.anchoredPosition = p.BasePos + new Vector2(dx, dy);
                if (p.Image != null)
                {
                    UnityEngine.Color c = p.Image.color;
                    c.a = p.BaseAlpha * alphaFactor * (0.7f + 0.3f * Mathf.Sin(animTime * 1.4f + p.Phase));
                    p.Image.color = c;
                }
            }

            // Keyboard navigation
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)
            {
                if (modeSelectionView != null && modeSelectionView.IsOpen)
                {
                    modeSelectionView.Close();
                    return;
                }

                if (loadoutView != null && loadoutView.IsOpen)
                {
                    loadoutView.Close();
                    return;
                }

                if (overlays != null && overlays.IsAnyOpen)
                {
                    overlays.CloseCurrent();
                    return;
                }
            }

            if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) &&
                (overlays == null || !overlays.IsAnyOpen) &&
                (loadoutView == null || !loadoutView.IsOpen) &&
                (modeSelectionView == null || !modeSelectionView.IsOpen))
            {
                OnPlayClicked();
            }
        }

        private void ShowHome()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            FestivalUIBuilder.SetVisible(homeGroup, true);
            if (playButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
            }
        }

        private void OnPlayClicked()
        {
            if (modeSelectionView != null)
            {
                FestivalUIBuilder.SetVisible(homeGroup, false);
                modeSelectionView.Open(ShowHome);
                return;
            }

            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(CourtyardSceneName))
            {
                SceneManager.LoadScene(CourtyardSceneName);
            }
        }

        private void OnLoadoutClicked()
        {
            if (loadoutView == null) return;
            FestivalUIBuilder.SetVisible(homeGroup, false);
            loadoutView.Open(ShowHome);
        }

        private void OnHowToPlayClicked()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(homeGroup, false);
            overlays.OpenHowToPlay(ShowHome);
        }

        private void OnSettingsClicked()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(homeGroup, false);
            overlays.OpenSettings(ShowHome);
        }

        private void OnCreditsClicked()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(homeGroup, false);
            overlays.OpenCredits(ShowHome);
        }

        private void OnQuitClicked()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(homeGroup, false);
            overlays.OpenQuitConfirm(ShowHome);
        }
    }
}
