using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Soft 18 px cloth-coloured aim ring with a pigment dot at screen centre.
    /// Hidden during Menu, Photo, and Results (UIDesign.md §3.5, §5.4).
    /// </summary>
    public class AimRingView : MonoBehaviour
    {
        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Image ringImage;
        [SerializeField] private Image dotImage;
        [SerializeField] private RangColor equippedColor = RangColor.Magenta;

        public void Configure(UITheme uiTheme, GameManager gm, Image ring, Image dot)
        {
            theme = uiTheme;
            gameManager = gm;
            ringImage = ring;
            dotImage = dot;
        }

        private void Update()
        {
            bool visible = gameManager == null ||
                           gameManager.CurrentState == GameState.Dust ||
                           gameManager.CurrentState == GameState.Water ||
                           gameManager.CurrentState == GameState.Festival;

            if (ringImage != null)
            {
                ringImage.enabled = visible;
                if (visible && theme != null)
                {
                    ringImage.color = theme.ClothAlpha(0.88f);
                }
            }

            if (dotImage != null)
            {
                dotImage.enabled = visible;
                if (visible)
                {
                    dotImage.color = RangColorPalette.ToUnityColor(equippedColor);
                }
            }
        }
    }
}
