using System;
using RangBarse.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Mode Selection overlay offering all three game modes (Secret Colour War, Festival Chaos,
    /// Colour Challenges with challenge picker), Interactive Tutorial, Equipment Testing Range
    /// (all 33 items), and live saved Progression summary.
    /// </summary>
    public class ModeSelectionView : MonoBehaviour
    {
        private CanvasGroup group;
        private TextMeshProUGUI statsText;
        private TextMeshProUGUI challengeLabelText;
        private UnityEngine.UI.Button primaryLaunchButton;

        private ColourChallengeType selectedChallenge = ColourChallengeType.BalloonAccuracy;
        private Action<GameModeType> onModeChosen;
        private Action onClosed;
        private bool built;

        public bool IsOpen => group != null && group.alpha > 0.5f;

        /// <summary>Builds the Mode Selection overlay under the supplied canvas root.</summary>
        public void Build(Transform root, Action<GameModeType> onLaunchMode)
        {
            if (built)
            {
                return;
            }

            built = true;
            onModeChosen = onLaunchMode;
            selectedChallenge = (ColourChallengeType)(ProgressionStore.GetSelectedChallenge() % 5);

            GameObject go = new GameObject("Overlay_ModeSelection", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.DeepIndigoScrim;
            scrim.raycastTarget = true;
            group = go.GetComponent<CanvasGroup>();

            RectTransform window = FestivalUIBuilder.CreatePanel(go.transform, "ModeWindow", FestivalUIPalette.DeepIndigoPanel, true, true);
            window.anchorMin = new Vector2(0.06f, 0.08f);
            window.anchorMax = new Vector2(0.94f, 0.92f);
            window.offsetMin = Vector2.zero;
            window.offsetMax = Vector2.zero;
            FestivalUIBuilder.AddBorder(window.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.65f), 2f);

            TextMeshProUGUI title = FestivalUIBuilder.CreateText(window, "Title", "SELECT EXPERIENCE", 42f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -24f), new Vector2(720f, 54f));

            statsText = FestivalUIBuilder.CreateText(window, "ProgressionStats", string.Empty, 17f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            FestivalUIBuilder.Place(statsText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -34f), new Vector2(800f, 36f));

            // Main 3 Game Mode Cards
            GameObject rowGo = new GameObject("ModeCards", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            rowGo.transform.SetParent(window, false);
            RectTransform rowRt = rowGo.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 0.34f);
            rowRt.anchorMax = new Vector2(1f, 0.84f);
            rowRt.offsetMin = new Vector2(40f, 0f);
            rowRt.offsetMax = new Vector2(-40f, 0f);

            HorizontalLayoutGroup hlg = rowGo.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 24f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            primaryLaunchButton = CreateModeCard(
                rowGo.transform,
                "MODE 1: SECRET COLOUR WAR",
                "STEALTH TARGET HUNT\n• Track 1 secret rival.\n• Use ONLY your card's required weapon.\n• Avoid Safe Zones & self-defense freezes.\nWIN: Outlast rivals to Final Duel.\nLOSE: Eliminated at 100% saturation.",
                "PLAY SECRET WAR",
                FestivalUIPalette.FestivalPink,
                () => Choose(GameModeType.SecretColourWar));

            CreateModeCard(
                rowGo.transform,
                "MODE 2: HOLI BATTLEGROUNDS",
                "12-COMPETITOR ARENA (1 PLAYER + 11 AI)\n• Colour rival players to 100 saturation.\n• Distinct weapon saturation & coverage.\n• No cloth objectives — pure PvE arena.\nWIN: Last un-eliminated competitor!",
                "PLAY BATTLEGROUNDS",
                FestivalUIPalette.Marigold,
                () => Choose(GameModeType.ClassicFestival));

            RectTransform chalCard = CreateModeCardContainer(
                rowGo.transform,
                "MODE 3: COLOUR CHALLENGES",
                "SHORT SOLO SKILL TRIALS (45-75s)\n• Focused goal counter & countdown.\n• Balloon, Gulal Rivals, Tagging, Saturation, Stealth.\nWIN: Reach target before timer hits 0.",
                FestivalUIPalette.VibrantCyan);

            UnityEngine.UI.Button cycleChalBtn = FestivalUIBuilder.CreateButton(
                chalCard, "CycleChallenge", "CHALLENGE: Balloon Accuracy", FestivalUIPalette.DeepIndigo, FestivalUIPalette.VibrantCyan, 16f, new Vector2(0f, 44f), CycleChallenge, false);
            FestivalUIBuilder.AddBorder(cycleChalBtn.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.5f), 1.5f);
            cycleChalBtn.GetComponent<RectTransform>().anchorMin = new Vector2(0.08f, 0.24f);
            cycleChalBtn.GetComponent<RectTransform>().anchorMax = new Vector2(0.92f, 0.36f);
            cycleChalBtn.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            cycleChalBtn.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            challengeLabelText = cycleChalBtn.GetComponentInChildren<TextMeshProUGUI>();

            UnityEngine.UI.Button startChalBtn = FestivalUIBuilder.CreateButton(
                chalCard, "StartChallenge", "START CHALLENGE", FestivalUIPalette.VibrantCyan, FestivalUIPalette.DarkInk, 20f, new Vector2(0f, 52f), () => Choose(GameModeType.ColourChallenges), true);
            startChalBtn.GetComponent<RectTransform>().anchorMin = new Vector2(0.10f, 0.06f);
            startChalBtn.GetComponent<RectTransform>().anchorMax = new Vector2(0.90f, 0.20f);
            startChalBtn.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            startChalBtn.GetComponent<RectTransform>().offsetMax = Vector2.zero;

            // Bottom utility bar: Tutorial, Equipment Test Range, Back
            GameObject utilGo = new GameObject("UtilityModes", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            utilGo.transform.SetParent(window, false);
            RectTransform utilRt = utilGo.GetComponent<RectTransform>();
            utilRt.anchorMin = new Vector2(0f, 0.14f);
            utilRt.anchorMax = new Vector2(1f, 0.28f);
            utilRt.offsetMin = new Vector2(40f, 0f);
            utilRt.offsetMax = new Vector2(-40f, 0f);

            HorizontalLayoutGroup uhlg = utilGo.GetComponent<HorizontalLayoutGroup>();
            uhlg.spacing = 24f;
            uhlg.childControlWidth = true;
            uhlg.childControlHeight = true;
            uhlg.childForceExpandWidth = true;
            uhlg.childForceExpandHeight = true;

            FestivalUIBuilder.CreateButton(utilGo.transform, "TutorialBtn", "INTERACTIVE TUTORIAL (9 STEPS)", FestivalUIPalette.RichViolet, FestivalUIPalette.WarmCream, 20f, Vector2.zero, () => Choose(GameModeType.Tutorial), false);
            FestivalUIBuilder.CreateButton(utilGo.transform, "TestRangeBtn", "EQUIPMENT TEST RANGE (ALL 33 ITEMS)", FestivalUIPalette.EmeraldStatus, FestivalUIPalette.DarkInk, 20f, Vector2.zero, () => Choose(GameModeType.EquipmentTestRange), false);

            UnityEngine.UI.Button backBtn = FestivalUIBuilder.CreateButton(window, "BackBtn", "BACK", FestivalUIPalette.DeepIndigoCard, FestivalUIPalette.WarmCream, 20f, new Vector2(200f, 52f), Close, true);
            FestivalUIBuilder.AddBorder(backBtn.gameObject, FestivalUIPalette.SoftBorder, 1.5f);
            FestivalUIBuilder.Place(backBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(200f, 52f));

            UpdateChallengeLabel();
            FestivalUIBuilder.SetVisible(group, false);
        }

        public void Open(Action onCloseCallback = null)
        {
            onClosed = onCloseCallback;
            RefreshStats();
            UpdateChallengeLabel();
            FestivalUIBuilder.SetVisible(group, true);
            if (group != null) group.transform.SetAsLastSibling();
            if (primaryLaunchButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(primaryLaunchButton.gameObject);
            }
        }

        public void Close()
        {
            FestivalUIBuilder.SetVisible(group, false);
            Action cb = onClosed;
            onClosed = null;
            cb?.Invoke();
        }

        private UnityEngine.UI.Button CreateModeCard(
            Transform parent,
            string title,
            string desc,
            string cta,
            UnityEngine.Color accent,
            UnityEngine.Events.UnityAction onClick)
        {
            RectTransform card = CreateModeCardContainer(parent, title, desc, accent);
            UnityEngine.UI.Button btn = FestivalUIBuilder.CreateButton(card, "PlayBtn", cta, accent, FestivalUIPalette.DarkInk, 20f, Vector2.zero, onClick, true);
            btn.GetComponent<RectTransform>().anchorMin = new Vector2(0.10f, 0.06f);
            btn.GetComponent<RectTransform>().anchorMax = new Vector2(0.90f, 0.22f);
            btn.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            btn.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            return btn;
        }

        private static RectTransform CreateModeCardContainer(Transform parent, string title, string desc, UnityEngine.Color accent)
        {
            RectTransform card = FestivalUIBuilder.CreatePanel(parent, title, FestivalUIPalette.DeepIndigoCard, true, false);
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(accent, 0.72f), 2f);

            RectTransform bar = FestivalUIBuilder.CreatePanel(card, "TopBar", accent, false, false);
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 8f);

            TextMeshProUGUI t = FestivalUIBuilder.CreateText(card, "CardTitle", title, 24f, accent, FontStyles.Bold, TextAlignmentOptions.TopLeft);
            t.textWrappingMode = TextWrappingModes.Normal;
            t.rectTransform.anchorMin = new Vector2(0.08f, 0.66f);
            t.rectTransform.anchorMax = new Vector2(0.92f, 0.90f);
            t.rectTransform.offsetMin = Vector2.zero;
            t.rectTransform.offsetMax = Vector2.zero;

            TextMeshProUGUI d = FestivalUIBuilder.CreateText(card, "CardDesc", desc, 16f, FestivalUIPalette.WarmCream, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            d.textWrappingMode = TextWrappingModes.Normal;
            d.rectTransform.anchorMin = new Vector2(0.08f, 0.37f);
            d.rectTransform.anchorMax = new Vector2(0.92f, 0.72f);
            d.rectTransform.offsetMin = Vector2.zero;
            d.rectTransform.offsetMax = Vector2.zero;

            return card;
        }

        private void CycleChallenge()
        {
            selectedChallenge = (ColourChallengeType)(((int)selectedChallenge + 1) % 5);
            ProgressionStore.SetSelectedChallenge((int)selectedChallenge);
            UpdateChallengeLabel();
        }

        private void UpdateChallengeLabel()
        {
            if (challengeLabelText != null)
            {
                challengeLabelText.text = "TRIAL: " + ColourChallengeDirector.GetTitle(selectedChallenge);
            }
        }

        private void RefreshStats()
        {
            if (statsText == null) return;
            ProgressionSaveData d = ProgressionStore.Data;
            statsText.text = $"Matches: {d.TotalMatchesPlayed}  |  Wins: {d.TotalVictories}  |  Best: {d.BestRangScore}  |  Achievements: {d.UnlockedAchievements.Count}  |  Cosmetics: {d.UnlockedCosmetics.Count}";
        }

        private void Choose(GameModeType mode)
        {
            ProgressionStore.SetSelectedMode(mode);
            ProgressionStore.SetSelectedChallenge((int)selectedChallenge);
            FestivalUIBuilder.SetVisible(group, false);
            onModeChosen?.Invoke(mode);
        }
    }
}
