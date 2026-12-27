using RangBarse.Color;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Floating world-to-screen bot nameplates (appear within 12 m, fade by 18 m).
    /// Displays family name + 6-dot strip of zone colours with no status bar (UIDesign.md §5.4).
    /// </summary>
    public class BotNameplateManager : MonoBehaviour
    {
        private const float FullAlphaDistance = 12f;
        private const float FadeOutDistance = 18f;

        [System.Serializable]
        public class Entry
        {
            public ColorBody Body;
            public RectTransform PlateRect;
            public CanvasGroup Group;
            public Text NameLabel;
            public Image[] ZoneDots = new Image[6];
            public float[] DotPulseTimers = new float[6];
        }

        [SerializeField] private UITheme theme;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private Entry[] entries;

        private System.Action<ZonePaintEvent>[] paintHandlers;

        public void Configure(UITheme uiTheme, Camera cam, RectTransform rootCanvas, Entry[] plateEntries)
        {
            UnsubscribeAll();
            theme = uiTheme;
            targetCamera = cam;
            canvasRect = rootCanvas;
            entries = plateEntries;
            SubscribeAll();
        }

        private void OnEnable()
        {
            SubscribeAll();
        }

        private void OnDisable()
        {
            UnsubscribeAll();
        }

        private void SubscribeAll()
        {
            if (entries == null || paintHandlers != null)
            {
                return;
            }

            paintHandlers = new System.Action<ZonePaintEvent>[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                Entry e = entries[i];
                if (e != null && e.Body != null)
                {
                    int captured = i;
                    System.Action<ZonePaintEvent> handler = evt =>
                    {
                        if (entries != null && captured < entries.Length && entries[captured].DotPulseTimers != null)
                        {
                            entries[captured].DotPulseTimers[(int)evt.Zone] = 0.45f;
                        }
                    };
                    paintHandlers[i] = handler;
                    e.Body.OnZonePainted += handler;
                }
            }
        }

        private void UnsubscribeAll()
        {
            if (entries == null || paintHandlers == null)
            {
                return;
            }

            for (int i = 0; i < entries.Length && i < paintHandlers.Length; i++)
            {
                if (entries[i] != null && entries[i].Body != null && paintHandlers[i] != null)
                {
                    entries[i].Body.OnZonePainted -= paintHandlers[i];
                }
            }
            paintHandlers = null;
        }

        private void LateUpdate()
        {
            if (targetCamera == null || canvasRect == null || entries == null)
            {
                return;
            }

            Vector3 camPos = targetCamera.transform.position;
            float dt = Time.deltaTime;

            for (int i = 0; i < entries.Length; i++)
            {
                Entry e = entries[i];
                if (e == null || e.Body == null || e.PlateRect == null || e.Group == null)
                {
                    continue;
                }

                Vector3 worldPos = e.Body.transform.position + Vector3.up * 2.15f;
                float dist = Vector3.Distance(camPos, worldPos);
                Vector3 screenPos = targetCamera.WorldToScreenPoint(worldPos);

                if (screenPos.z <= 0f || dist >= FadeOutDistance)
                {
                    e.Group.alpha = 0f;
                    continue;
                }

                float alpha = dist <= FullAlphaDistance
                    ? 1f
                    : Mathf.Clamp01(1f - (dist - FullAlphaDistance) / (FadeOutDistance - FullAlphaDistance));

                e.Group.alpha = alpha;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out Vector2 localPoint))
                {
                    e.PlateRect.anchoredPosition = localPoint;
                }

                if (e.NameLabel != null)
                {
                    e.NameLabel.text = e.Body.CharacterId;
                    if (theme != null)
                    {
                        e.NameLabel.color = theme.Ink;
                    }
                }

                if (e.ZoneDots != null)
                {
                    for (int z = 0; z < 6 && z < e.ZoneDots.Length; z++)
                    {
                        Image dot = e.ZoneDots[z];
                        if (dot == null) continue;

                        RangColor c = e.Body.GetZoneColor((BodyZone)z);
                        dot.color = c == RangColor.None && theme != null ? theme.Dust : RangColorPalette.ToUnityColor(c);

                        if (e.DotPulseTimers != null && z < e.DotPulseTimers.Length && e.DotPulseTimers[z] > 0f)
                        {
                            e.DotPulseTimers[z] = Mathf.Max(0f, e.DotPulseTimers[z] - dt);
                            float s = 1f + (e.DotPulseTimers[z] / 0.45f) * 0.65f;
                            dot.rectTransform.localScale = Vector3.one * s;
                        }
                        else
                        {
                            dot.rectTransform.localScale = Vector3.one;
                        }
                    }
                }
            }
        }
    }
}
