using TMPro;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Reusable accessible tooltip banner for displaying short readable explanations on hover or focus.
    /// </summary>
    public class FestivalTooltipView : MonoBehaviour
    {
        private CanvasGroup group;
        private TextMeshProUGUI bodyText;

        public void Build(Transform root)
        {
            RectTransform bar = FestivalUIBuilder.CreatePanel(root, "FestivalTooltip", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(bar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(640f, 48f));
            FestivalUIBuilder.AddBorder(bar.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.7f), 1.5f);

            group = bar.gameObject.AddComponent<CanvasGroup>();
            bodyText = FestivalUIBuilder.CreateText(bar, "TooltipText", string.Empty, 18f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Stretch(bodyText.rectTransform, 18f, 4f, 18f, 4f);
            Hide();
        }

        public void Show(string message)
        {
            if (group == null || bodyText == null || string.IsNullOrEmpty(message))
            {
                return;
            }

            bodyText.text = message;
            group.alpha = 1f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        public void Hide()
        {
            if (group != null)
            {
                group.alpha = 0f;
                group.blocksRaycasts = false;
                group.interactable = false;
            }
        }
    }
}
