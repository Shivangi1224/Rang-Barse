using System.Collections.Generic;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Temporary on-screen debug readout displaying per-character Rang, Splash, Joy, Style
    /// totals and the shared Joy meter (0–100).
    /// </summary>
    public class ScoreDebugHud : MonoBehaviour
    {
        [SerializeField] private bool showHud;

        private readonly Scoreboard scoreboard = new Scoreboard();
        private readonly List<string> characterOrder = new List<string>(4);
        private readonly System.Text.StringBuilder textBuilder = new System.Text.StringBuilder(160);
        private string cachedText = string.Empty;
        private bool isDirty = true;

        public Scoreboard Scoreboard => scoreboard;

        private void Awake()
        {
            scoreboard.GetOrCreate("You");
            scoreboard.OnScoreChanged += OnScoreChanged;
            RebuildText();
        }

        private void OnDestroy()
        {
            scoreboard.OnScoreChanged -= OnScoreChanged;
        }

        private void OnScoreChanged(Scoreboard board)
        {
            isDirty = true;
        }

        private void OnGUI()
        {
            if (!showHud || Event.current.type != EventType.Repaint)
            {
                return;
            }

            if (isDirty)
            {
                RebuildText();
            }

            Rect rect = new Rect(12f, 12f, 310f, 32f + Mathf.Max(1, characterOrder.Count) * 18f);
            GUI.Box(rect, GUIContent.none);
            GUI.Label(new Rect(rect.x + 8f, rect.y + 6f, rect.width - 16f, rect.height - 12f), cachedText);
        }

        private void RebuildText()
        {
            isDirty = false;
            characterOrder.Clear();
            foreach (string id in scoreboard.Scores.Keys)
            {
                characterOrder.Add(id);
            }

            textBuilder.Clear();
            textBuilder.AppendFormat("Joy Meter: {0:0.0} / 100\n", scoreboard.JoyMeter.Value);

            for (int i = 0; i < characterOrder.Count; i++)
            {
                string id = characterOrder[i];
                CharacterScore s = scoreboard.Scores[id];
                textBuilder.AppendFormat("{0}: R {1} | Sp {2} | J {3} | St {4}\n", id, s.Rang, s.Splash, s.Joy, s.Style);
            }

            cachedText = textBuilder.ToString();
        }
    }
}
