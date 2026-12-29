using RangBarse.Core;
using RangBarse.Tools;
using TMPro;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Dramatic animated secret target card reveal presented at the start of a Secret Colour War mission.
    /// Displays target identity, required weapon, completion condition, and mission difficulty.
    /// </summary>
    public class MissionIntroCardView : MonoBehaviour
    {
        private const float TotalDuration = 3.8f;

        private CanvasGroup group;
        private RectTransform cardRect;
        private TextMeshProUGUI targetText;
        private TextMeshProUGUI weaponText;
        private TextMeshProUGUI conditionText;
        private TextMeshProUGUI difficultyText;

        private float elapsed;
        private bool animating;

        public void Build(Transform root)
        {
            GameObject go = new GameObject("MissionIntroCardOverlay", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.WithAlpha(FestivalUIPalette.DeepIndigo, 0.72f);
            scrim.raycastTarget = false;

            group = go.GetComponent<CanvasGroup>();

            cardRect = FestivalUIBuilder.CreatePanel(go.transform, "SecretCard", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(cardRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 430f));
            FestivalUIBuilder.AddBorder(cardRect.gameObject, FestivalUIPalette.Marigold, 3f);

            RectTransform topRibbon = FestivalUIBuilder.CreatePanel(cardRect, "TopRibbon", FestivalUIPalette.FestivalPink, false, false);
            topRibbon.anchorMin = new Vector2(0f, 1f);
            topRibbon.anchorMax = new Vector2(1f, 1f);
            topRibbon.pivot = new Vector2(0.5f, 1f);
            topRibbon.anchoredPosition = Vector2.zero;
            topRibbon.sizeDelta = new Vector2(0f, 52f);

            TextMeshProUGUI ribbonLabel = FestivalUIBuilder.CreateText(topRibbon, "RibbonText", "SECRET TARGET ASSIGNMENT", 22f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Stretch(ribbonLabel.rectTransform);

            targetText = FestivalUIBuilder.CreateText(cardRect, "TargetName", "COUSIN", 52f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(targetText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -84f), new Vector2(600f, 76f));

            weaponText = CreateDetailLine(cardRect, "Weapon", "REQUIRED WEAPON: Any Valid Tool", -186f, FestivalUIPalette.VibrantCyan);
            conditionText = CreateDetailLine(cardRect, "Condition", "CONDITION: Tag cleanly outside Safe Zones", -246f, FestivalUIPalette.WarmCream);
            difficultyText = CreateDetailLine(cardRect, "Difficulty", "DIFFICULTY: Festival Standard", -306f, FestivalUIPalette.FestivalPink);

            TextMeshProUGUI foot = FestivalUIBuilder.CreateText(cardRect, "Footer", "Bura na mano, Holi hai - keep your identity hidden.", 18f, FestivalUIPalette.WarmCreamMuted, FontStyles.Italic, TextAlignmentOptions.Center);
            FestivalUIBuilder.Place(foot.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(600f, 36f));

            FestivalUIBuilder.SetVisible(group, false);
        }

        /// <summary>Reveals the secret target card with a smooth flip/scale animation.</summary>
        public void ShowReveal(string targetIdentity, WeaponRuleType rule, string difficultyLabel = "Standard")
        {
            if (group == null)
            {
                return;
            }

            if (targetText != null) targetText.text = string.IsNullOrEmpty(targetIdentity) ? "MYSTERY GUEST" : targetIdentity.ToUpperInvariant();
            if (weaponText != null) weaponText.text = "REQUIRED WEAPON: " + DescribeRule(rule);
            if (conditionText != null) conditionText.text = "CONDITION: Mark target cleanly outside Safe Zones";
            if (difficultyText != null) difficultyText.text = "DIFFICULTY: " + difficultyLabel;

            elapsed = 0f;
            animating = true;
            FestivalUIBuilder.SetVisible(group, true);
            group.transform.SetAsLastSibling();
        }

        private void Update()
        {
            if (!animating || group == null || cardRect == null)
            {
                return;
            }

            elapsed += Time.unscaledDeltaTime;

            // Card flip-in (0..0.45s), hold, fade-out (last 0.55s)
            float revealT = Mathf.Clamp01(elapsed / 0.45f);
            float easeOut = 1f - Mathf.Pow(1f - revealT, 3f);
            float scaleX = Mathf.Lerp(0.15f, 1.0f, easeOut);
            float scaleY = Mathf.Lerp(0.86f, 1.0f, easeOut);
            cardRect.localScale = new Vector3(scaleX, scaleY, 1f);

            float fadeIn = Mathf.Clamp01(elapsed / 0.25f);
            float fadeOut = elapsed > TotalDuration - 0.55f ? Mathf.Clamp01((TotalDuration - elapsed) / 0.55f) : 1f;
            group.alpha = Mathf.Min(fadeIn, fadeOut);

            if (elapsed >= TotalDuration)
            {
                animating = false;
                FestivalUIBuilder.SetVisible(group, false);
            }
        }

        private static TextMeshProUGUI CreateDetailLine(Transform parent, string name, string text, float y, UnityEngine.Color color)
        {
            RectTransform pill = FestivalUIBuilder.CreatePanel(parent, name + "Pill", FestivalUIPalette.DeepIndigoCard, true, false);
            FestivalUIBuilder.Place(pill, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(580f, 48f));
            TextMeshProUGUI tmp = FestivalUIBuilder.CreateText(pill, "Text", text, 20f, color, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Stretch(tmp.rectTransform, 16f, 4f, 16f, 4f);
            return tmp;
        }

        private static string DescribeRule(WeaponRuleType rule)
        {
            switch (rule)
            {
                case WeaponRuleType.TheWhisperStealth: return "Rear Gulal Pouch (The Whisper)";
                case WeaponRuleType.TheHandshakeDeception: return "Close Gulal (The Handshake)";
                case WeaponRuleType.TheSniperRange: return "Long-Range Pichkari (The Sniper)";
                case WeaponRuleType.TheSplashZoneChaos:
                case WeaponRuleType.WaterBalloonSplash: return "Water Balloon Splash";
                case WeaponRuleType.TheSaboteurTrap: return "Saboteur Prop Trap";
                case WeaponRuleType.DryGulalCheek: return "Dry Gulal on Cheek";
                case WeaponRuleType.WaterSprayBack: return "Water Spray on Back";
                default: return "Any Valid Festival Tool";
            }
        }
    }
}
