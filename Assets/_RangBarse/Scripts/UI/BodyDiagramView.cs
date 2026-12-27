using RangBarse.Color;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Bottom-left 64×88 front body silhouette showing the player's six paintable zones.
    /// Freshly painted zones glow with a gold edge fading over 1 second.
    /// </summary>
    public class BodyDiagramView : MonoBehaviour
    {
        private const int ZoneCount = 6;
        private const float GoldFadeSeconds = 1.0f;

        [SerializeField] private UITheme theme;
        [SerializeField] private ColorBody targetBody;
        [SerializeField] private Image[] zoneFills = new Image[ZoneCount];
        [SerializeField] private Outline[] zoneOutlines = new Outline[ZoneCount];

        private readonly float[] goldTimers = new float[ZoneCount];

        public void Configure(UITheme uiTheme, ColorBody body, Image[] fills, Outline[] outlines)
        {
            if (targetBody != null)
            {
                targetBody.OnZonePainted -= OnZonePainted;
            }

            theme = uiTheme;
            targetBody = body;
            zoneFills = fills;
            zoneOutlines = outlines;

            if (targetBody != null && isActiveAndEnabled)
            {
                targetBody.OnZonePainted += OnZonePainted;
            }
        }

        private void OnEnable()
        {
            if (targetBody != null)
            {
                targetBody.OnZonePainted += OnZonePainted;
            }
        }

        private void OnDisable()
        {
            if (targetBody != null)
            {
                targetBody.OnZonePainted -= OnZonePainted;
            }
        }

        private void OnZonePainted(ZonePaintEvent evt)
        {
            int idx = (int)evt.Zone;
            if (idx >= 0 && idx < ZoneCount)
            {
                goldTimers[idx] = GoldFadeSeconds;
            }
        }

        private void Update()
        {
            if (theme == null || targetBody == null || zoneFills == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            for (int i = 0; i < ZoneCount && i < zoneFills.Length; i++)
            {
                Image fill = zoneFills[i];
                if (fill != null)
                {
                    RangColor c = targetBody.GetZoneColor((BodyZone)i);
                    fill.color = c == RangColor.None ? theme.Cloth : RangColorPalette.ToUnityColor(c);
                }

                if (zoneOutlines != null && i < zoneOutlines.Length && zoneOutlines[i] != null)
                {
                    if (goldTimers[i] > 0f)
                    {
                        goldTimers[i] = Mathf.Max(0f, goldTimers[i] - dt);
                    }
                    float a = Mathf.Clamp01(goldTimers[i] / GoldFadeSeconds);
                    zoneOutlines[i].effectColor = a > 0.01f
                        ? new UnityEngine.Color(theme.GoldLine.r, theme.GoldLine.g, theme.GoldLine.b, a)
                        : theme.GoldHairline(0.35f);
                }
            }
        }
    }
}
