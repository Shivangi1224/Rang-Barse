using RangBarse.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Top-center 72 px song ring showing progress through Dust, Water, and Festival.
    /// Never displays a numeric clock (per Rules.md and UIDesign.md §4.6).
    /// </summary>
    public class SongRingView : MonoBehaviour
    {
        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SongDirector songDirector;
        [SerializeField] private Image fillImage;
        [SerializeField] private Image trackImage;
        [SerializeField] private Text phaseLabel;
        [SerializeField] private Image hindiSpriteImage;
        [SerializeField] private Sprite dustHindiSprite;
        [SerializeField] private Sprite waterHindiSprite;
        [SerializeField] private Sprite festivalHindiSprite;

        public void Configure(
            UITheme uiTheme,
            GameManager gm,
            SongDirector director,
            Image track,
            Image fill,
            Text label,
            Image hindiImg)
        {
            theme = uiTheme;
            gameManager = gm;
            songDirector = director;
            trackImage = track;
            fillImage = fill;
            phaseLabel = label;
            hindiSpriteImage = hindiImg;
        }

        private void Update()
        {
            if (theme == null || gameManager == null)
            {
                return;
            }

            GameState state = gameManager.CurrentState;
            float progress = 0f;
            UnityEngine.Color fillColor = theme.Marigold;
            string engName = "Dust";
            Sprite hindi = dustHindiSprite;

            float elapsed = songDirector != null ? songDirector.MatchElapsedSeconds : 0f;

            switch (state)
            {
                case GameState.Dust:
                    progress = Mathf.Clamp01(elapsed / SongDirector.DustEndSeconds);
                    fillColor = theme.Marigold;
                    engName = "Dust";
                    hindi = dustHindiSprite;
                    break;
                case GameState.Water:
                    progress = Mathf.Clamp01((elapsed - SongDirector.DustEndSeconds) / (SongDirector.WaterEndSeconds - SongDirector.DustEndSeconds));
                    fillColor = theme.Wet;
                    engName = "Water";
                    hindi = waterHindiSprite;
                    break;
                case GameState.Festival:
                    progress = Mathf.Clamp01((elapsed - SongDirector.WaterEndSeconds) / (SongDirector.MatchEndSeconds - SongDirector.WaterEndSeconds));
                    fillColor = theme.FestivalPink;
                    engName = "Festival";
                    hindi = festivalHindiSprite;
                    break;
                case GameState.Photo:
                case GameState.Results:
                    progress = 1f;
                    fillColor = theme.FestivalPink;
                    engName = "Festival";
                    hindi = festivalHindiSprite;
                    break;
            }

            if (trackImage != null) trackImage.color = theme.Dust;
            if (fillImage != null)
            {
                fillImage.color = fillColor;
                fillImage.fillAmount = progress;
            }
            if (phaseLabel != null)
            {
                phaseLabel.text = engName;
                phaseLabel.color = theme.Ink;
            }
            if (hindiSpriteImage != null)
            {
                hindiSpriteImage.sprite = hindi;
                hindiSpriteImage.enabled = hindi != null;
            }
        }
    }
}
