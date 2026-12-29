using RangBarse.Core;
using RangBarse.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Redesigned Pause Menu bound to <c>Escape</c>, <c>P</c>, and gamepad <c>Start</c>.
    /// Includes Resume, Restart, Settings, How to Play, Loadout, and Main Menu.
    /// </summary>
    public class FestivalPauseMenuView : MonoBehaviour
    {
        private CanvasGroup group;
        private UnityEngine.UI.Button resumeButton;
        private GameManager gameManager;
        private PlayerInputReader inputReader;
        private FestivalOverlayViews overlays;
        private InventoryLoadoutView loadoutView;
        private bool isPaused;

        public bool IsPaused => isPaused;

        public void Build(
            Transform root,
            GameManager gm,
            PlayerInputReader reader,
            FestivalOverlayViews overlayViews,
            InventoryLoadoutView inventoryView)
        {
            gameManager = gm;
            inputReader = reader;
            overlays = overlayViews;
            loadoutView = inventoryView;

            GameObject go = new GameObject("FestivalPauseMenu", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.DeepIndigoScrim;
            scrim.raycastTarget = true;

            group = go.GetComponent<CanvasGroup>();

            RectTransform card = FestivalUIBuilder.CreatePanel(go.transform, "PauseCard", FestivalUIPalette.DeepIndigoPanel, true, true);
            FestivalUIBuilder.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 640f));
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.65f), 2f);

            TextMeshProUGUI eyebrow = FestivalUIBuilder.CreateText(card, "Eyebrow", "A BREATH  |  PAUSED", 16f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(eyebrow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(440f, 26f));

            TextMeshProUGUI title = FestivalUIBuilder.CreateText(card, "Title", "PAUSED", 48f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(440f, 60f));

            GameObject colGo = new GameObject("Buttons", typeof(RectTransform), typeof(VerticalLayoutGroup));
            colGo.transform.SetParent(card, false);
            RectTransform colRt = colGo.GetComponent<RectTransform>();
            FestivalUIBuilder.Stretch(colRt, 58f, 44f, 58f, 146f);

            VerticalLayoutGroup vlg = colGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            resumeButton = AddPauseBtn(colGo.transform, "ResumeBtn", "RESUME", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 62f, Resume, true);
            AddPauseBtn(colGo.transform, "RestartBtn", "RESTART MATCH", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 54f, RestartMatch, false);
            AddPauseBtn(colGo.transform, "LoadoutBtn", "LOADOUT (33 ITEMS)", FestivalUIPalette.FestivalPink, FestivalUIPalette.WarmCream, 54f, OpenLoadout, false);
            AddPauseBtn(colGo.transform, "SettingsBtn", "SETTINGS", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 54f, OpenSettings, false);
            AddPauseBtn(colGo.transform, "HowToBtn", "HOW TO PLAY", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 54f, OpenHowToPlay, false);
            AddPauseBtn(colGo.transform, "MainMenuBtn", "MAIN MENU", FestivalUIPalette.RichVioletSoft, FestivalUIPalette.WarmCreamMuted, 54f, ReturnToMainMenu, false);

            FestivalUIBuilder.SetVisible(group, false);
        }

        private static UnityEngine.UI.Button AddPauseBtn(Transform parent, string name, string label, UnityEngine.Color bg, UnityEngine.Color fg, float height, UnityEngine.Events.UnityAction action, bool pill)
        {
            UnityEngine.UI.Button btn = FestivalUIBuilder.CreateButton(parent, name, label, bg, fg, 21f, new Vector2(0f, height), action, pill);
            LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            if (!pill)
            {
                FestivalUIBuilder.AddBorder(btn.gameObject, FestivalUIPalette.SoftBorder, 1.5f);
            }
            return btn;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            bool pauseKey = (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)) ||
                            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

            if (kb != null && kb.tabKey.wasPressedThisFrame && !isPaused &&
                (overlays == null || !overlays.IsAnyOpen) &&
                (gameManager == null || (gameManager.CurrentState != GameState.Photo && gameManager.CurrentState != GameState.Results)))
            {
                if (loadoutView != null && loadoutView.IsOpen)
                {
                    loadoutView.Close();
                    RestorePlayCursor();
                }
                else
                {
                    OpenQuickLoadout();
                }
                return;
            }

            if (!pauseKey)
            {
                return;
            }

            if (loadoutView != null && loadoutView.IsOpen)
            {
                loadoutView.Close();
                if (isPaused)
                {
                    FestivalUIBuilder.SetVisible(group, true);
                }
                else
                {
                    RestorePlayCursor();
                }
                return;
            }

            if (overlays != null && overlays.IsAnyOpen)
            {
                overlays.CloseCurrent();
                return;
            }

            if (isPaused)
            {
                Resume();
            }
            else
            {
                OpenPause();
            }
        }

        public void OpenPause()
        {
            if (gameManager != null &&
                (gameManager.CurrentState == GameState.Menu ||
                 gameManager.CurrentState == GameState.Photo ||
                 gameManager.CurrentState == GameState.Results))
            {
                return;
            }

            isPaused = true;
            Time.timeScale = 0f;
            if (inputReader != null) inputReader.SetCursorLockAllowed(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            FestivalUIBuilder.SetVisible(group, true);
            if (group != null) group.transform.SetAsLastSibling();
            if (resumeButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
            }
        }

        public void Resume()
        {
            isPaused = false;
            FestivalUIBuilder.SetVisible(group, false);
            RestorePlayCursor();
        }

        private void RestorePlayCursor()
        {
            Time.timeScale = 1f;
            if (inputReader != null) inputReader.SetCursorLockAllowed(true);
        }

        private void OpenQuickLoadout()
        {
            if (loadoutView == null) return;
            Time.timeScale = 0f;
            if (inputReader != null) inputReader.SetCursorLockAllowed(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            loadoutView.Open(RestorePlayCursor);
        }

        private void OpenLoadout()
        {
            if (loadoutView == null) return;
            FestivalUIBuilder.SetVisible(group, false);
            loadoutView.Open(() =>
            {
                if (isPaused) FestivalUIBuilder.SetVisible(group, true);
            });
        }

        private void OpenSettings()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(group, false);
            overlays.OpenSettings(() =>
            {
                if (isPaused) FestivalUIBuilder.SetVisible(group, true);
            });
        }

        private void OpenHowToPlay()
        {
            if (overlays == null) return;
            FestivalUIBuilder.SetVisible(group, false);
            overlays.OpenHowToPlay(() =>
            {
                if (isPaused) FestivalUIBuilder.SetVisible(group, true);
            });
        }

        private void RestartMatch()
        {
            Resume();
            if (gameManager != null)
            {
                gameManager.RestartMatch();
            }
        }

        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
