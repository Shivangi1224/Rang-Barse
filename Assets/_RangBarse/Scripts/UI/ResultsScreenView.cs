using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Displays the end-of-match album page (<c>UIDesign.md §5.7</c>): captured photo on the left
    /// (46%), four score rows on the right (Rang, Splash, Joy, Style) with staggered count-up,
    /// bot chips, marigold petal on row leaders, Rematch and Home buttons.
    /// </summary>
    public class ResultsScreenView : MonoBehaviour
    {
        [System.Serializable]
        public class ScoreRowWidgets
        {
            public Text PlayerValueText;
            public Text[] BotChipTexts = new Text[3];
            public Image[] BotLeaderPetals = new Image[3];
            public Image PlayerLeaderPetal;
            [HideInInspector] public int TargetPlayerValue;
        }

        private const string LocalPlayerId = "You";
        private static readonly string[] BotIds = { "Cousin", "Mira", "Uncle" };

        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private RawImage photoImage;
        [SerializeField] private Text captionText;
        [SerializeField] private Button rematchButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private ScoreRowWidgets[] rows = new ScoreRowWidgets[4]; // Rang, Splash, Joy, Style

        private float countUpElapsed;
        private bool isCountingUp;

        private void Awake()
        {
            if (rematchButton != null)
            {
                rematchButton.onClick.AddListener(OnRematchClicked);
            }
            if (homeButton != null)
            {
                homeButton.onClick.AddListener(OnHomeClicked);
            }
            Hide();
        }

        /// <summary>Wires scene references in code.</summary>
        public void Configure(
            UITheme uiTheme,
            GameManager gm,
            CanvasGroup group,
            RawImage photo,
            Text caption,
            Button rematch,
            Button home,
            ScoreRowWidgets[] scoreRows)
        {
            theme = uiTheme;
            gameManager = gm;
            panelGroup = group;
            photoImage = photo;
            captionText = caption;
            rematchButton = rematch;
            homeButton = home;
            rows = scoreRows;

            if (rematchButton != null)
            {
                rematchButton.onClick.RemoveListener(OnRematchClicked);
                rematchButton.onClick.AddListener(OnRematchClicked);
            }
            if (homeButton != null)
            {
                homeButton.onClick.RemoveListener(OnHomeClicked);
                homeButton.onClick.AddListener(OnHomeClicked);
            }
        }

        /// <summary>Populates and shows the Results album sheet with staggered count-up.</summary>
        public void ShowResults(RenderTexture photoTexture, Scoreboard scoreboard, bool localPlayerIsWinner)
        {
            if (photoImage != null)
            {
                photoImage.texture = photoTexture;
            }

            if (captionText != null)
            {
                captionText.text = localPlayerIsWinner ? "This is your cloth now." : "The courtyard kept this.";
                if (theme != null) captionText.color = theme.InkSoft;
            }

            if (rows != null && rows.Length == 4)
            {
                for (int r = 0; r < 4; r++)
                {
                    int playerVal = ReadCategory(scoreboard, LocalPlayerId, r);
                    rows[r].TargetPlayerValue = playerVal;
                    if (rows[r].PlayerValueText != null)
                    {
                        rows[r].PlayerValueText.text = "0";
                    }

                    int bestVal = playerVal;
                    int[] botVals = new int[3];
                    for (int b = 0; b < 3; b++)
                    {
                        botVals[b] = ReadCategory(scoreboard, BotIds[b], r);
                        if (botVals[b] > bestVal) bestVal = botVals[b];

                        if (rows[r].BotChipTexts != null && b < rows[r].BotChipTexts.Length && rows[r].BotChipTexts[b] != null)
                        {
                            rows[r].BotChipTexts[b].text = BotIds[b] + " " + botVals[b];
                        }
                    }

                    bool showLeader = bestVal > 0;
                    if (rows[r].PlayerLeaderPetal != null)
                    {
                        rows[r].PlayerLeaderPetal.enabled = showLeader && playerVal == bestVal;
                        if (theme != null) rows[r].PlayerLeaderPetal.color = theme.Marigold;
                    }

                    if (rows[r].BotLeaderPetals != null)
                    {
                        for (int b = 0; b < 3 && b < rows[r].BotLeaderPetals.Length; b++)
                        {
                            if (rows[r].BotLeaderPetals[b] != null)
                            {
                                rows[r].BotLeaderPetals[b].enabled = showLeader && botVals[b] == bestVal;
                                if (theme != null) rows[r].BotLeaderPetals[b].color = theme.Marigold;
                            }
                        }
                    }
                }
            }

            countUpElapsed = 0f;
            isCountingUp = true;

            if (panelGroup != null)
            {
                panelGroup.alpha = 1f;
                panelGroup.blocksRaycasts = true;
                panelGroup.interactable = true;
            }

            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>Hides the Results overlay.</summary>
        public void Hide()
        {
            isCountingUp = false;
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
                panelGroup.blocksRaycasts = false;
                panelGroup.interactable = false;
            }
        }

        private void Update()
        {
            if (!isCountingUp || rows == null)
            {
                return;
            }

            countUpElapsed += Time.unscaledDeltaTime;
            bool allDone = true;

            for (int r = 0; r < rows.Length; r++)
            {
                float start = r * 0.20f;
                float t = Mathf.Clamp01((countUpElapsed - start) / 0.40f);
                if (t < 1f) allDone = false;

                int shown = Mathf.RoundToInt(Mathf.Lerp(0f, rows[r].TargetPlayerValue, t));
                if (rows[r].PlayerValueText != null)
                {
                    rows[r].PlayerValueText.text = shown.ToString();
                }
            }

            if (allDone)
            {
                isCountingUp = false;
            }
        }

        private void OnRematchClicked()
        {
            Hide();
            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(true);
            if (gameManager != null)
            {
                gameManager.RestartMatch();
            }
        }

        private void OnHomeClicked()
        {
            Hide();
            if (gameManager != null)
            {
                gameManager.SetState(GameState.Menu);
            }
            SceneManager.LoadScene("MainMenu");
        }

        private static int ReadCategory(Scoreboard scoreboard, string id, int rowIndex)
        {
            if (scoreboard == null || !scoreboard.Scores.TryGetValue(id, out CharacterScore s))
            {
                return 0;
            }

            switch (rowIndex)
            {
                case 0: return s.Rang;
                case 1: return s.Splash;
                case 2: return s.Joy;
                case 3: return s.Style;
                default: return 0;
            }
        }
    }
}
