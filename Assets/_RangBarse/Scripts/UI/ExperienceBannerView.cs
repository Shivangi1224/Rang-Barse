using RangBarse.Core;
using TMPro;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Compact non-blocking top-center guidance banner for Colour Challenges,
    /// the 9-step Interactive Tutorial, and the 33-item Equipment Testing Range.
    /// </summary>
    public class ExperienceBannerView : MonoBehaviour
    {
        private CanvasGroup group;
        private TextMeshProUGUI headingText;
        private TextMeshProUGUI bodyText;

        private ColourChallengeDirector challengeDirector;
        private InteractiveTutorialDirector tutorialDirector;
        private EquipmentTestRangeController testRange;
        private float nextRefresh;

        public void Build(
            Transform root,
            ColourChallengeDirector challenge,
            InteractiveTutorialDirector tutorial,
            EquipmentTestRangeController range)
        {
            challengeDirector = challenge;
            tutorialDirector = tutorial;
            testRange = range;

            RectTransform bar = FestivalUIBuilder.CreatePanel(root, "ExperienceBanner", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(bar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(680f, 76f));
            FestivalUIBuilder.AddBorder(bar.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.72f), 2f);
            group = bar.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            headingText = FestivalUIBuilder.CreateText(bar, "Heading", string.Empty, 17f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(headingText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(640f, 24f));

            bodyText = FestivalUIBuilder.CreateText(bar, "Body", string.Empty, 15f, FestivalUIPalette.WarmCream, FontStyles.Normal, TextAlignmentOptions.Center);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            FestivalUIBuilder.Place(bodyText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(640f, 34f));

            group.alpha = 0f;
        }

        private void Update()
        {
            if (group == null || Time.unscaledTime < nextRefresh)
            {
                return;
            }

            nextRefresh = Time.unscaledTime + 0.15f;

            if (tutorialDirector != null && tutorialDirector.IsActive)
            {
                group.alpha = Time.timeScale > 0f ? 1f : 0f;
                headingText.text = "TUTORIAL  |  " + tutorialDirector.CurrentTitle + "  (N: Next Step)";
                bodyText.text = tutorialDirector.CurrentPrompt;
                return;
            }

            if (challengeDirector != null && challengeDirector.IsRunning)
            {
                group.alpha = Time.timeScale > 0f ? 1f : 0f;
                int secs = Mathf.CeilToInt(challengeDirector.RemainingSeconds);
                headingText.text = $"{ColourChallengeDirector.GetTitle(challengeDirector.ActiveChallenge).ToUpperInvariant()}  |  {challengeDirector.CurrentProgress}/{challengeDirector.TargetGoal}  |  {secs}s";
                bodyText.text = ColourChallengeDirector.GetObjectiveText(challengeDirector.ActiveChallenge);
                return;
            }

            if (testRange != null && testRange.IsActive)
            {
                group.alpha = Time.timeScale > 0f ? 1f : 0f;
                headingText.text = $"EQUIPMENT TEST RANGE  |  TESTED {testRange.TestedCount}/{testRange.TotalItems}";
                bodyText.text = "Tab: Open All 33 Items  |  Q / Scroll / [ ]: Switch  |  R: Instant Refill";
                return;
            }

            group.alpha = 0f;
        }
    }
}
