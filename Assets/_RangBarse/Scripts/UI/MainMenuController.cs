using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Standalone controller for the MainMenu scene: festive Home screen with
    /// "RANG BARSE", tagline, one-sentence goal, PLAY, and HOW TO PLAY (4 picture cards + controls).
    /// Never auto-loads the match; only PLAY loads Courtyard.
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
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            WireButtons();
            ShowHome();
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
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGroup(homeGroup, true);
            SetGroup(howToPlayGroup, false);
            if (playButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
            }
        }

        public void ShowHowToPlay()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGroup(homeGroup, false);
            SetGroup(howToPlayGroup, true);
            if (backButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
            }
        }

        public void PlayGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(courtyardSceneName);
        }

        private void WireButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(PlayGame);
                playButton.onClick.AddListener(PlayGame);
            }
            if (howToPlayButton != null)
            {
                howToPlayButton.onClick.RemoveListener(ShowHowToPlay);
                howToPlayButton.onClick.AddListener(ShowHowToPlay);
            }
            if (backButton != null)
            {
                backButton.onClick.RemoveListener(ShowHome);
                backButton.onClick.AddListener(ShowHome);
            }
            if (howToPlayPlayButton != null)
            {
                howToPlayPlayButton.onClick.RemoveListener(PlayGame);
                howToPlayPlayButton.onClick.AddListener(PlayGame);
            }
        }

        private static void SetGroup(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
