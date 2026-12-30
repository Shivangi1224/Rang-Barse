using RangBarse.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Bottom-center hint plate displaying the locked teaching lines from
    /// <c>UIDesign.md §5.4</c>. Auto-hides after 6 s or on section change; never stacks.
    /// </summary>
    public class HintPlateView : MonoBehaviour
    {
        private const float AutoHideSeconds = 9.0f;

        private const string DustStartHint = "Tag rivals (1) with dry gulal — reach 100 saturation!";
        private const string DustFollowupHint = "Aim for torsos! Water Stream (2) & Balloon (3) unlock soon.";
        private const string WaterStartHint = "Use Stream (2) or Balloon (3) on rival players (no face spray)!";
        private const string WaterBalloonHint = "Build rival saturation to 100 to eliminate them!";
        private const string FestivalStartHint = "Bucket (4) unlocked! Soak rivals to win the Holi Battlegrounds!";

        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SongDirector songDirector;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text hintText;

        private float hideTimer;
        private bool dustFollowupShown;
        private bool waterBalloonShown;
        private GameState lastState = (GameState)(-1);

        public void Configure(UITheme uiTheme, GameManager gm, SongDirector director, CanvasGroup group, Text text)
        {
            theme = uiTheme;
            gameManager = gm;
            songDirector = director;
            canvasGroup = group;
            hintText = text;
        }

        /// <summary>Displays a single hint sentence for up to 6 seconds (replaces any existing hint).</summary>
        public void ShowHint(string message)
        {
            if (hintText == null || canvasGroup == null)
            {
                return;
            }

            hintText.text = message;
            if (theme != null)
            {
                hintText.color = theme.Ink;
            }
            hideTimer = AutoHideSeconds;
            canvasGroup.alpha = 1f;
        }

        /// <summary>Dismisses the current hint immediately.</summary>
        public void Dismiss()
        {
            hideTimer = 0f;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }

        private void Update()
        {
            if (gameManager != null)
            {
                GameState state = gameManager.CurrentState;
                if (state != lastState)
                {
                    lastState = state;
                    HandleStateEntered(state);
                }

                float elapsed = songDirector != null ? songDirector.MatchElapsedSeconds : 0f;
                if (state == GameState.Dust && !dustFollowupShown && elapsed >= 5.0f)
                {
                    dustFollowupShown = true;
                    ShowHint(DustFollowupHint);
                }
                else if (state == GameState.Water && !waterBalloonShown && elapsed >= 18.0f)
                {
                    waterBalloonShown = true;
                    ShowHint(WaterBalloonHint);
                }
            }

            if (hideTimer > 0f)
            {
                hideTimer = Mathf.Max(0f, hideTimer - Time.deltaTime);
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = hideTimer < 0.4f ? hideTimer / 0.4f : 1f;
                }
            }
            else if (canvasGroup != null && canvasGroup.alpha > 0f)
            {
                canvasGroup.alpha = 0f;
            }
        }

        private void HandleStateEntered(GameState state)
        {
            switch (state)
            {
                case GameState.Dust:
                    dustFollowupShown = false;
                    waterBalloonShown = false;
                    ShowHint(DustStartHint);
                    break;
                case GameState.Water:
                    waterBalloonShown = false;
                    ShowHint(WaterStartHint);
                    break;
                case GameState.Festival:
                    ShowHint(FestivalStartHint);
                    break;
                default:
                    Dismiss();
                    break;
            }
        }
    }
}
