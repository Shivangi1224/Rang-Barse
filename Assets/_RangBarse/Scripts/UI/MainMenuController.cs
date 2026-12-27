using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Standalone controller for the MainMenu scene: festive Home screen with
    /// "RANG BARSE", tagline, one-sentence goal, PLAY, and HOW TO PLAY (4 picture cards + controls).
    /// Supports Enter = Play and Escape/Backspace = Back. Never auto-loads the match.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string courtyardSceneName = "Courtyard";
        [SerializeField] private CanvasGroup homeGroup;
        [SerializeField] private CanvasGroup howToPlayGroup;
        [SerializeField] private Button playButton;
        [SerializeField] private Button howToPlayButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button howToPlayPlayButton;

        public bool IsHomeVisible => homeGroup != null && homeGroup.alpha > 0.5f;
        public bool IsHowToPlayVisible => howToPlayGroup != null && howToPlayGroup.alpha > 0.5f;

        private void Awake()
        {
            Time.timeScale = 1f;
            UnlockCursor();
            WireButtons();
            ShowHome();
        }

        private void Start()
        {
            UnlockCursor();
            WireButtons();
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            {
                PlayGame();
                return;
            }

            if ((kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame) && IsHowToPlayVisible)
            {
                ShowHome();
            }
        }

        public void Configure(
            CanvasGroup home,
            CanvasGroup howTo,
            Button play,
            Button howToBtn,
            Button back,
            Button howToPlayStart)
        {
            homeGroup = home;
            howToPlayGroup = howTo;
            playButton = play;
            howToPlayButton = howToBtn;
            backButton = back;
            howToPlayPlayButton = howToPlayStart;
            WireButtons();
            ShowHome();
        }

        public void ShowHome()
        {
            UnlockCursor();
            SetGroup(homeGroup, true);
            SetGroup(howToPlayGroup, false);
            EnsureButtonOnTop(playButton);
            EnsureButtonOnTop(howToPlayButton);
            if (playButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
            }
        }

        public void ShowHowToPlay()
        {
            UnlockCursor();
            SetGroup(homeGroup, false);
            SetGroup(howToPlayGroup, true);
            EnsureButtonOnTop(backButton);
            EnsureButtonOnTop(howToPlayPlayButton);
            if (backButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
            }
        }

        public void PlayGame()
        {
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(courtyardSceneName))
            {
                SceneManager.LoadScene(courtyardSceneName);
            }
            else
            {
                Debug.LogError($"[MainMenuController] Scene '{courtyardSceneName}' is not in Build Settings.", this);
            }
        }

        private void WireButtons()
        {
            Bind(playButton, PlayGame);
            Bind(howToPlayButton, ShowHowToPlay);
            Bind(backButton, ShowHome);
            Bind(howToPlayPlayButton, PlayGame);
        }

        private static void Bind(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveListener(action);
            btn.onClick.AddListener(action);
        }

        private static void EnsureButtonOnTop(Button btn)
        {
            if (btn != null)
            {
                btn.transform.SetAsLastSibling();
                btn.interactable = true;
            }
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private static void SetGroup(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.gameObject.SetActive(true);
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
