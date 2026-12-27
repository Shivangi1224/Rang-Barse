using RangBarse.Audio;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Pause menu (<c>UIDesign.md §5.5</c>) triggered by <c>Escape</c>, <c>P</c>, or gamepad <c>Start</c>.
    /// Shows Hindi eyebrow sprite slot (<c>एक साँस</c>), "A breath", Resume / How to Play /
    /// Restart match (with confirmation after 20 s) / Home, plus Music and Effects sliders.
    /// </summary>
    public class PauseMenuView : MonoBehaviour
    {
        private const float ConfirmRestartAfterSeconds = 20f;

        [SerializeField] private GameManager gameManager;
        [SerializeField] private SongDirector songDirector;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private HomeMenuView homeMenu;
        [SerializeField] private SimpleOverlayPanel howToPlayPanel;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private CanvasGroup restartConfirmGroup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button howToPlayButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button keepPlayingButton;
        [SerializeField] private Button startAgainButton;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider effectsSlider;
        [SerializeField] private AudioManager audioManager;

        /// <summary>Assigns the AudioManager controlled by the Music and Effects sliders.</summary>
        public void SetAudioManager(AudioManager manager)
        {
            audioManager = manager;
            OnVolumeChanged(0f);
        }

        private bool isPaused;

        public bool IsPaused => isPaused;
        public float MusicVolume => musicSlider != null ? musicSlider.value : 1f;
        public float EffectsVolume => effectsSlider != null ? effectsSlider.value : 1f;

        private void Awake()
        {
            WireListeners();
            HideAll();
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.PauseRequested += HandlePauseToggle;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.PauseRequested -= HandlePauseToggle;
            }
        }

        public void Configure(
            GameManager gm,
            SongDirector song,
            PlayerInputReader reader,
            HomeMenuView home,
            SimpleOverlayPanel howToPlay,
            CanvasGroup group,
            CanvasGroup confirmGroup,
            Button resume,
            Button howTo,
            Button restart,
            Button homeBtn,
            Button keepPlaying,
            Button startAgain,
            Slider music,
            Slider sfx)
        {
            if (inputReader != null)
            {
                inputReader.PauseRequested -= HandlePauseToggle;
            }

            gameManager = gm;
            songDirector = song;
            inputReader = reader;
            homeMenu = home;
            howToPlayPanel = howToPlay;
            panelGroup = group;
            restartConfirmGroup = confirmGroup;
            resumeButton = resume;
            howToPlayButton = howTo;
            restartButton = restart;
            homeButton = homeBtn;
            keepPlayingButton = keepPlaying;
            startAgainButton = startAgain;
            musicSlider = music;
            effectsSlider = sfx;

            WireListeners();

            if (inputReader != null && isActiveAndEnabled)
            {
                inputReader.PauseRequested += HandlePauseToggle;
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

            SetGroupVisible(panelGroup, true);
            SetGroupVisible(restartConfirmGroup, false);
            FocusButton(resumeButton);
        }

        public void Resume()
        {
            isPaused = false;
            Time.timeScale = 1f;
            if (inputReader != null) inputReader.SetCursorLockAllowed(true);
            HideAll();
        }

        private void HandlePauseToggle()
        {
            if (howToPlayPanel != null && howToPlayPanel.IsOpen)
            {
                howToPlayPanel.Close();
                return;
            }

            if (restartConfirmGroup != null && restartConfirmGroup.alpha > 0.5f)
            {
                SetGroupVisible(restartConfirmGroup, false);
                FocusButton(resumeButton);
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

        private void OnHowToPlayClicked()
        {
            if (howToPlayPanel == null)
            {
                return;
            }

            SetGroupVisible(panelGroup, false);
            howToPlayPanel.Open(() =>
            {
                if (isPaused)
                {
                    SetGroupVisible(panelGroup, true);
                    FocusButton(howToPlayButton);
                }
            });
        }

        private void OnRestartClicked()
        {
            float elapsed = songDirector != null ? songDirector.MatchElapsedSeconds : 0f;
            if (elapsed < ConfirmRestartAfterSeconds)
            {
                ExecuteRestart();
                return;
            }

            SetGroupVisible(restartConfirmGroup, true);
            FocusButton(keepPlayingButton);
        }

        private void ExecuteRestart()
        {
            Resume();
            if (gameManager != null)
            {
                gameManager.RestartMatch();
            }
        }

        private void OnHomeClicked()
        {
            Resume();
            if (homeMenu != null)
            {
                homeMenu.ShowHome();
            }
            else if (gameManager != null)
            {
                gameManager.SetState(GameState.Menu);
            }
        }

        private void OnVolumeChanged(float value)
        {
            float m = musicSlider != null ? musicSlider.value : 1f;
            float e = effectsSlider != null ? effectsSlider.value : 1f;
            if (audioManager != null)
            {
                audioManager.SetMusicVolume(m);
                audioManager.SetEffectsVolume(e);
            }
            else
            {
                AudioListener.volume = Mathf.Clamp01(Mathf.Max(m, e));
            }
        }

        private void WireListeners()
        {
            if (resumeButton != null) { resumeButton.onClick.RemoveListener(Resume); resumeButton.onClick.AddListener(Resume); }
            if (howToPlayButton != null) { howToPlayButton.onClick.RemoveListener(OnHowToPlayClicked); howToPlayButton.onClick.AddListener(OnHowToPlayClicked); }
            if (restartButton != null) { restartButton.onClick.RemoveListener(OnRestartClicked); restartButton.onClick.AddListener(OnRestartClicked); }
            if (homeButton != null) { homeButton.onClick.RemoveListener(OnHomeClicked); homeButton.onClick.AddListener(OnHomeClicked); }
            if (keepPlayingButton != null) { keepPlayingButton.onClick.RemoveAllListeners(); keepPlayingButton.onClick.AddListener(() => { SetGroupVisible(restartConfirmGroup, false); FocusButton(resumeButton); }); }
            if (startAgainButton != null) { startAgainButton.onClick.RemoveListener(ExecuteRestart); startAgainButton.onClick.AddListener(ExecuteRestart); }
            if (musicSlider != null) { musicSlider.onValueChanged.RemoveListener(OnVolumeChanged); musicSlider.onValueChanged.AddListener(OnVolumeChanged); }
            if (effectsSlider != null) { effectsSlider.onValueChanged.RemoveListener(OnVolumeChanged); effectsSlider.onValueChanged.AddListener(OnVolumeChanged); }
        }

        private void HideAll()
        {
            SetGroupVisible(panelGroup, false);
            SetGroupVisible(restartConfirmGroup, false);
        }

        private static void SetGroupVisible(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.blocksRaycasts = visible;
            group.interactable = visible;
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
