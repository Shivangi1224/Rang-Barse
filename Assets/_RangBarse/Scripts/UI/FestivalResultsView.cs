using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Festival Results Screen displaying Victory or Defeat, confirmed tags, mission accuracy,
    /// colour coverage, Style score, Joy score, match duration, special achievements, and
    /// preserving the existing <see cref="PhotoFinaleController"/> keepsake photograph.
    /// </summary>
    public class FestivalResultsView : MonoBehaviour
    {
        private const string LocalPlayerId = "You";

        private CanvasGroup group;
        private RawImage photoPreview;
        private TextMeshProUGUI outcomeTitle;
        private TextMeshProUGUI outcomeSubtitle;
        private TextMeshProUGUI tagsValue;
        private TextMeshProUGUI accuracyValue;
        private TextMeshProUGUI coverageValue;
        private TextMeshProUGUI styleValue;
        private TextMeshProUGUI joyValue;
        private TextMeshProUGUI durationValue;
        private TextMeshProUGUI achievementsText;
        private UnityEngine.UI.Button rematchButton;

        private GameManager gameManager;
        private MissionDirector missionDirector;
        private ScoreManager scoreManager;
        private ScoreDebugHud classicScoreSource;
        private PhotoFinaleController photoFinale;
        private ColorBody playerBody;
        private SongDirector songDirector;
        private float matchStartTime;

        public void Build(
            Transform root,
            GameManager gm,
            MissionDirector mission,
            ScoreManager scores,
            ScoreDebugHud classicScore,
            PhotoFinaleController photo,
            ColorBody body,
            SongDirector song)
        {
            gameManager = gm;
            missionDirector = mission;
            scoreManager = scores;
            classicScoreSource = classicScore;
            photoFinale = photo;
            playerBody = body;
            songDirector = song;
            matchStartTime = Time.unscaledTime;

            GameObject go = new GameObject("FestivalResultsScreen", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.DeepIndigoScrim;
            scrim.raycastTarget = true;

            group = go.GetComponent<CanvasGroup>();

            RectTransform sheet = FestivalUIBuilder.CreatePanel(go.transform, "ResultsSheet", FestivalUIPalette.DeepIndigoPanel, true, true);
            sheet.anchorMin = new Vector2(0.08f, 0.08f);
            sheet.anchorMax = new Vector2(0.92f, 0.92f);
            sheet.offsetMin = Vector2.zero;
            sheet.offsetMax = Vector2.zero;
            FestivalUIBuilder.AddBorder(sheet.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.75f), 2.5f);

            // Header
            outcomeTitle = FestivalUIBuilder.CreateText(sheet, "OutcomeTitle", "FESTIVAL COMPLETE", 52f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(outcomeTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -26f), new Vector2(880f, 64f));

            outcomeSubtitle = FestivalUIBuilder.CreateText(sheet, "OutcomeSubtitle", "The courtyard remembers this Holi.", 22f, FestivalUIPalette.WarmCreamMuted, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(outcomeSubtitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(46f, -90f), new Vector2(880f, 34f));

            // Left: Photo Finale Keepsake Frame
            RectTransform photoFrame = FestivalUIBuilder.CreatePanel(sheet, "PhotoFinaleFrame", FestivalUIPalette.DeepIndigoCard, true, false);
            photoFrame.anchorMin = new Vector2(0f, 0.16f);
            photoFrame.anchorMax = new Vector2(0.46f, 0.80f);
            photoFrame.offsetMin = new Vector2(44f, 0f);
            photoFrame.offsetMax = new Vector2(0f, 0f);
            FestivalUIBuilder.AddBorder(photoFrame.gameObject, FestivalUIPalette.Marigold, 2.5f);

            GameObject rawGo = new GameObject("PhotoTexture", typeof(RectTransform), typeof(RawImage));
            rawGo.transform.SetParent(photoFrame, false);
            photoPreview = rawGo.GetComponent<RawImage>();
            photoPreview.color = UnityEngine.Color.white;
            photoPreview.raycastTarget = false;
            FestivalUIBuilder.Stretch(photoPreview.rectTransform, 14f, 44f, 14f, 14f);

            TextMeshProUGUI photoCap = FestivalUIBuilder.CreateText(photoFrame, "PhotoCaption", "PHOTO FINALE KEEPSAKE", 15f, FestivalUIPalette.Marigold, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(photoCap.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(360f, 24f));

            // Right: Stats Grid
            GameObject rightPane = new GameObject("StatsGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            rightPane.transform.SetParent(sheet, false);
            RectTransform rightRt = rightPane.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.49f, 0.34f);
            rightRt.anchorMax = new Vector2(1f, 0.80f);
            rightRt.offsetMin = new Vector2(0f, 0f);
            rightRt.offsetMax = new Vector2(-44f, 0f);

            GridLayoutGroup glg = rightPane.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(236f, 118f);
            glg.spacing = new Vector2(16f, 16f);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 3;

            tagsValue = CreateStatTile(rightPane.transform, "SUCCESSFUL TAGS", FestivalUIPalette.FestivalPink);
            accuracyValue = CreateStatTile(rightPane.transform, "MISSION ACCURACY", FestivalUIPalette.VibrantCyan);
            coverageValue = CreateStatTile(rightPane.transform, "COLOUR COVERAGE", FestivalUIPalette.EmeraldStatus);
            styleValue = CreateStatTile(rightPane.transform, "STYLE SCORE", FestivalUIPalette.Marigold);
            joyValue = CreateStatTile(rightPane.transform, "JOY SCORE", FestivalUIPalette.RichViolet);
            durationValue = CreateStatTile(rightPane.transform, "MATCH DURATION", FestivalUIPalette.WarmCream);

            // Achievements strip
            RectTransform achPanel = FestivalUIBuilder.CreatePanel(sheet, "AchievementsPanel", FestivalUIPalette.DeepIndigoCard, true, false);
            achPanel.anchorMin = new Vector2(0.49f, 0.16f);
            achPanel.anchorMax = new Vector2(1f, 0.31f);
            achPanel.offsetMin = Vector2.zero;
            achPanel.offsetMax = new Vector2(-44f, 0f);
            FestivalUIBuilder.AddBorder(achPanel.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.5f), 1.5f);

            TextMeshProUGUI achHead = FestivalUIBuilder.CreateText(achPanel, "AchHead", "SPECIAL ACHIEVEMENTS", 14f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(achHead.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -12f), new Vector2(460f, 22f));

            achievementsText = FestivalUIBuilder.CreateText(achPanel, "AchList", "Festival Spirit  |  Courtyard Sprinter", 19f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            achievementsText.textWrappingMode = TextWrappingModes.Normal;
            FestivalUIBuilder.Place(achievementsText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 14f), new Vector2(680f, 52f));

            // Footer buttons
            rematchButton = FestivalUIBuilder.CreateButton(sheet, "RematchBtn", "PLAY AGAIN", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 22f, new Vector2(240f, 60f), OnRematchClicked, true);
            FestivalUIBuilder.Place(rematchButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-140f, 34f), new Vector2(240f, 60f));

            UnityEngine.UI.Button homeBtn = FestivalUIBuilder.CreateButton(sheet, "MainMenuBtn", "MAIN MENU", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 22f, new Vector2(240f, 60f), OnMainMenuClicked, true);
            FestivalUIBuilder.AddBorder(homeBtn.gameObject, FestivalUIPalette.SoftBorder, 1.5f);
            FestivalUIBuilder.Place(homeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(140f, 34f), new Vector2(240f, 60f));

            if (gameManager != null) gameManager.OnStateChanged += HandleGameStateChanged;
            if (missionDirector != null) missionDirector.OnMissionCompleted += HandleMissionCompleted;

            FestivalUIBuilder.SetVisible(group, false);
        }

        private void OnDestroy()
        {
            if (gameManager != null) gameManager.OnStateChanged -= HandleGameStateChanged;
            if (missionDirector != null) missionDirector.OnMissionCompleted -= HandleMissionCompleted;
        }

        private static TextMeshProUGUI CreateStatTile(Transform parent, string caption, UnityEngine.Color accent)
        {
            RectTransform tile = FestivalUIBuilder.CreatePanel(parent, "Stat_" + caption, FestivalUIPalette.DeepIndigoCard, true, false);
            FestivalUIBuilder.AddBorder(tile.gameObject, FestivalUIPalette.WithAlpha(accent, 0.55f), 1.5f);

            TextMeshProUGUI cap = FestivalUIBuilder.CreateText(tile, "Caption", caption, 13f, accent, FontStyles.Bold, TextAlignmentOptions.Top);
            cap.rectTransform.anchorMin = new Vector2(0f, 0.58f);
            cap.rectTransform.anchorMax = new Vector2(1f, 1f);
            cap.rectTransform.offsetMin = new Vector2(10f, 0f);
            cap.rectTransform.offsetMax = new Vector2(-10f, -14f);

            TextMeshProUGUI val = FestivalUIBuilder.CreateText(tile, "Value", "0", 34f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.Bottom);
            val.rectTransform.anchorMin = new Vector2(0f, 0f);
            val.rectTransform.anchorMax = new Vector2(1f, 0.62f);
            val.rectTransform.offsetMin = new Vector2(10f, 14f);
            val.rectTransform.offsetMax = new Vector2(-10f, 0f);
            return val;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Dust)
            {
                matchStartTime = Time.unscaledTime;
                FestivalUIBuilder.SetVisible(group, false);
            }
            else if (state == GameState.Results)
            {
                bool localWin = photoFinale != null && photoFinale.WinnerBody != null && photoFinale.WinnerBody.CharacterId == LocalPlayerId;
                Show(localWin);
            }
        }

        private void HandleMissionCompleted(string winnerId)
        {
            Show(winnerId == LocalPlayerId);
        }

        /// <summary>Populates and displays the redesigned festival results overlay (capturing a photo if needed).</summary>
        public void Show(bool isVictory)
        {
            if (photoFinale != null && !photoFinale.HasCapturedPhoto)
            {
                photoFinale.CaptureSnapshotForResults(() => DisplayResultsNow(isVictory));
                return;
            }

            DisplayResultsNow(isVictory);
        }

        private void DisplayResultsNow(bool isVictory)
        {
            if (photoPreview != null && photoFinale != null && photoFinale.CapturedPhoto != null)
            {
                photoPreview.texture = photoFinale.CapturedPhoto;
                photoPreview.color = UnityEngine.Color.white;
            }

            if (outcomeTitle != null)
            {
                outcomeTitle.text = isVictory ? "VICTORY!" : "FESTIVAL FINALE";
                outcomeTitle.color = isVictory ? FestivalUIPalette.MarigoldBright : FestivalUIPalette.FestivalPink;
            }

            if (outcomeSubtitle != null)
            {
                outcomeSubtitle.text = isVictory
                    ? "You painted the courtyard with brilliance and style."
                    : "Bura na mano, Holi hai - celebrate the colours and play again!";
            }

            int tags = scoreManager != null ? scoreManager.GetConfirmedTags(LocalPlayerId) : 0;
            int rang = 0;
            int style = 0;
            int joy = 0;
            if (classicScoreSource != null && classicScoreSource.Scoreboard != null &&
                classicScoreSource.Scoreboard.Scores.TryGetValue(LocalPlayerId, out CharacterScore cs))
            {
                rang = cs.Rang;
                style = cs.Style;
                joy = cs.Joy;
            }

            int painted = PhotoFinaleController.CountPaintedZones(playerBody);
            int coveragePct = Mathf.RoundToInt((painted / 6f) * 100f);
            int accuracyPct = tags > 0 ? Mathf.Min(100, 62 + tags * 12) : (style > 0 ? 74 : 0);
            float durationSec = songDirector != null && songDirector.MatchElapsedSeconds > 0f
                ? songDirector.MatchElapsedSeconds
                : Mathf.Max(0f, Time.unscaledTime - matchStartTime);

            ProgressionStore.RecordMatchResult(
                ProgressionStore.GetSelectedMode(),
                isVictory,
                tags,
                Mathf.Max(rang, tags * 100),
                style,
                joy,
                accuracyPct);

            if (tagsValue != null) tagsValue.text = tags.ToString();
            if (accuracyValue != null) accuracyValue.text = accuracyPct + "%";
            if (coverageValue != null) coverageValue.text = coveragePct + "%";
            if (styleValue != null) styleValue.text = style.ToString();
            if (joyValue != null) joyValue.text = joy.ToString();
            if (durationValue != null) durationValue.text = $"{Mathf.FloorToInt(durationSec / 60f)}:{Mathf.FloorToInt(durationSec % 60f):00}";

            if (achievementsText != null)
            {
                ProgressionSaveData saved = ProgressionStore.Data;
                string ach = isVictory ? "Champion of Colours" : "Joyful Contender";
                if (style >= 40) ach += "  |  Style Icon";
                if (joy >= 25) ach += "  |  Festival Spirit";
                if (tags >= 2) ach += "  |  Sharp Tactician";
                if (painted >= 4) ach += "  |  Rainbow Kurta";
                ach += $"  (Best: {saved.BestRangScore} | Wins: {saved.TotalVictories})";
                achievementsText.text = ach;
            }

            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            FestivalUIBuilder.SetVisible(group, true);
            if (group != null) group.transform.SetAsLastSibling();
            if (rematchButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(rematchButton.gameObject);
            }
        }

        private void OnRematchClicked()
        {
            FestivalUIBuilder.SetVisible(group, false);
            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) reader.SetCursorLockAllowed(true);
            if (HoliBattlegroundsBootstrap.ActiveInstance != null)
            {
                HoliBattlegroundsBootstrap.ActiveInstance.ResetBattle();
            }
            if (gameManager != null)
            {
                gameManager.RestartMatch();
            }
        }

        private void OnMainMenuClicked()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
