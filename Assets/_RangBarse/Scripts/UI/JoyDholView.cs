using RangBarse.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Top-left Joy dhol (56 px icon with clockwise gold arc) and running Rang counter.
    /// Never turns red and never empties on being hit (UIDesign.md §4.9, §5.4).
    /// </summary>
    public class JoyDholView : MonoBehaviour
    {
        [SerializeField] private UITheme theme;
        [SerializeField] private ScoreDebugHud scoreSource;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private RectTransform dholTransform;
        [SerializeField] private Image arcFill;
        [SerializeField] private Image arcTrack;
        [SerializeField] private Image dholIcon;
        [SerializeField] private Text rangNumberText;
        [SerializeField] private Text rangCaptionText;
        [SerializeField] private string playerCharacterId = "You";

        private float displayedRang;
        private float pulseTimer;
        private GameState lastState;

        public void Configure(
            UITheme uiTheme,
            ScoreDebugHud score,
            GameManager gm,
            RectTransform dholRect,
            Image track,
            Image fill,
            Image icon,
            Text numberText,
            Text captionText)
        {
            theme = uiTheme;
            scoreSource = score;
            gameManager = gm;
            dholTransform = dholRect;
            arcTrack = track;
            arcFill = fill;
            dholIcon = icon;
            rangNumberText = numberText;
            rangCaptionText = captionText;
        }

        private void Update()
        {
            if (theme == null)
            {
                return;
            }

            float joyNormalized = 0f;
            int targetRang = 0;

            if (scoreSource != null)
            {
                joyNormalized = Mathf.Clamp01(scoreSource.Scoreboard.JoyMeter.Value / JoyMeter.MaxValue);
                if (scoreSource.Scoreboard.Scores.TryGetValue(playerCharacterId, out CharacterScore s))
                {
                    targetRang = s.Rang;
                }
            }

            if (arcTrack != null) arcTrack.color = theme.Dust;
            if (arcFill != null)
            {
                arcFill.color = theme.GoldLine;
                arcFill.fillAmount = joyNormalized;
            }
            if (dholIcon != null) dholIcon.color = theme.GoldLine;

            displayedRang = Mathf.MoveTowards(displayedRang, targetRang, Mathf.Max(20f, Mathf.Abs(targetRang - displayedRang) * 6f) * Time.deltaTime);
            if (rangNumberText != null)
            {
                rangNumberText.text = Mathf.RoundToInt(displayedRang).ToString();
                rangNumberText.color = theme.Ink;
            }
            if (rangCaptionText != null)
            {
                rangCaptionText.text = "Rang";
                rangCaptionText.color = theme.InkSoft;
            }

            if (gameManager != null && gameManager.CurrentState != lastState)
            {
                lastState = gameManager.CurrentState;
                if (lastState == GameState.Festival)
                {
                    pulseTimer = 0.65f;
                }
            }

            if (dholTransform != null)
            {
                if (pulseTimer > 0f)
                {
                    pulseTimer = Mathf.Max(0f, pulseTimer - Time.deltaTime);
                    float scale = 1f + Mathf.Abs(Mathf.Sin(pulseTimer * Mathf.PI * 3.1f)) * 0.16f;
                    dholTransform.localScale = Vector3.one * scale;
                }
                else
                {
                    dholTransform.localScale = Vector3.one;
                }
            }
        }
    }
}
