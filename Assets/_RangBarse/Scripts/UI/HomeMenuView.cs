using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Home screen overlay (<c>UIDesign.md §5.1</c>) over the living sunlit courtyard:
    /// HOLI eyebrow, Hindi title sprite slot (<c>रंग बरसे</c>), Latin title, tagline,
    /// Play (primary), How to Play, Credits, and desktop-only Quit.
    /// </summary>
    public class HomeMenuView : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Canvas matchHudCanvas;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private SimpleOverlayPanel howToPlayPanel;
        [SerializeField] private SimpleOverlayPanel creditsPanel;
        [SerializeField] private QuitConfirmView quitConfirmView;
        [SerializeField] private Button playButton;
        [SerializeField] private Button howToPlayButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        public bool IsVisible => panelGroup != null && panelGroup.alpha > 0.5f;

        private void Awake()
        {
            WireListeners();
            if (quitButton != null)
            {
                quitButton.gameObject.SetActive(QuitConfirmView.IsQuitSupported);
            }
        }

        public void Configure(
            GameManager gm,
            Canvas hudCanvas,
            CanvasGroup group,
            SimpleOverlayPanel howTo,
            SimpleOverlayPanel credits,
            QuitConfirmView quitConfirm,
            Button play,
            Button howToBtn,
            Button creditsBtn,
            Button quitBtn)
        {
            gameManager = gm;
            matchHudCanvas = hudCanvas;
            panelGroup = group;
            howToPlayPanel = howTo;
            creditsPanel = credits;
            quitConfirmView = quitConfirm;
            playButton = play;
            howToPlayButton = howToBtn;
            creditsButton = creditsBtn;
            quitButton = quitBtn;

            if (quitButton != null)
            {
                quitButton.gameObject.SetActive(QuitConfirmView.IsQuitSupported);
            }

            WireListeners();
        }

        public void ShowHome()
        {
            Time.timeScale = 1f;
            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (matchHudCanvas != null) matchHudCanvas.enabled = false;
            if (gameManager != null) gameManager.SetState(GameState.Menu);

            if (panelGroup != null)
            {
                panelGroup.alpha = 1f;
                panelGroup.blocksRaycasts = true;
                panelGroup.interactable = true;
            }

            FocusButton(playButton);
        }

        public void HideHome()
        {
            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(true);
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
                panelGroup.blocksRaycasts = false;
                panelGroup.interactable = false;
            }
            if (matchHudCanvas != null) matchHudCanvas.enabled = true;
        }

        private void OnPlayClicked()
        {
            HideHome();
            if (gameManager != null)
            {
                gameManager.StartMatch();
            }
        }

        private void OnHowToPlayClicked()
        {
            if (howToPlayPanel == null) return;
            SetPanelInteractable(false);
            howToPlayPanel.Open(() =>
            {
                SetPanelInteractable(true);
                FocusButton(howToPlayButton);
            });
        }

        private void OnCreditsClicked()
        {
            if (creditsPanel == null) return;
            SetPanelInteractable(false);
            creditsPanel.Open(() =>
            {
                SetPanelInteractable(true);
                FocusButton(creditsButton);
            });
        }

        private void OnQuitClicked()
        {
            if (quitConfirmView == null || !QuitConfirmView.IsQuitSupported) return;
            SetPanelInteractable(false);
            quitConfirmView.Open(() =>
            {
                SetPanelInteractable(true);
                FocusButton(quitButton);
            });
        }

        private void SetPanelInteractable(bool interactable)
        {
            if (panelGroup != null)
            {
                panelGroup.interactable = interactable;
                panelGroup.blocksRaycasts = interactable;
            }
        }

        private void WireListeners()
        {
            if (playButton != null) { playButton.onClick.RemoveListener(OnPlayClicked); playButton.onClick.AddListener(OnPlayClicked); }
            if (howToPlayButton != null) { howToPlayButton.onClick.RemoveListener(OnHowToPlayClicked); howToPlayButton.onClick.AddListener(OnHowToPlayClicked); }
            if (creditsButton != null) { creditsButton.onClick.RemoveListener(OnCreditsClicked); creditsButton.onClick.AddListener(OnCreditsClicked); }
            if (quitButton != null) { quitButton.onClick.RemoveListener(OnQuitClicked); quitButton.onClick.AddListener(OnQuitClicked); }
        }

        private static void FocusButton(Button btn)
        {
            if (btn != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(btn.gameObject);
            }
        }
    }
}
