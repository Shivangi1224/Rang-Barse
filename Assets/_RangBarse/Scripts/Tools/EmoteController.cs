using System;
using RangBarse.AI;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RangBarse.Tools
{
    /// <summary>
    /// Handles the "Bura na mano" forgiveness emote (<c>UIDesign.md §4.12</c>) bound to
    /// <c>F</c> / gamepad North (<c>buttonNorth</c>). If used within 3 s of painting someone,
    /// both characters earn +10 Joy via <see cref="HitKind.Forgiveness"/> and bots sometimes answer.
    /// </summary>
    public class EmoteController : MonoBehaviour
    {
        public const float ForgivenessWindowSeconds = 3.0f;

        [SerializeField] private string playerCharacterId = "You";
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private ScoreDebugHud scoreSource;
        [SerializeField] private ScoreToastPool toastPool;
        [SerializeField] private BotBrain[] bots;
        [SerializeField] private ColorBody[] otherBodies;
        [SerializeField] private float botAnswerChance = 0.55f;

        private string lastPaintedTargetId = string.Empty;
        private float lastPaintedTime = -999f;
        private float cooldownRemaining;
        private Action<ZonePaintEvent>[] paintHandlers;

        /// <summary>Raised whenever the player triggers the "Bura na mano" emote.</summary>
        public event Action<bool> OnEmotePerformed; // bool = forgivenessGranted

        private void Awake()
        {
            SubscribeBodies();
        }

        private void OnDestroy()
        {
            UnsubscribeBodies();
        }

        /// <summary>Wires scene references in code.</summary>
        public void Configure(
            ScoreDebugHud score,
            ScoreToastPool toasts,
            BotBrain[] allBots,
            ColorBody[] targets)
        {
            UnsubscribeBodies();
            scoreSource = score;
            toastPool = toasts;
            bots = allBots;
            otherBodies = targets;
            SubscribeBodies();
        }

        /// <summary>Records a paint event from this player for the 3-second forgiveness window.</summary>
        public void RecordPaintedSomeone(string targetCharacterId, float currentTime)
        {
            if (string.IsNullOrEmpty(targetCharacterId) || targetCharacterId == playerCharacterId)
            {
                return;
            }

            lastPaintedTargetId = targetCharacterId;
            lastPaintedTime = currentTime;
        }

        /// <summary>Triggers the "Bura na mano" emote immediately and checks forgiveness eligibility.</summary>
        public bool TriggerEmote()
        {
            if (cooldownRemaining > 0f)
            {
                return false;
            }

            cooldownRemaining = 0.6f;
            float now = Time.time;
            bool granted = !string.IsNullOrEmpty(lastPaintedTargetId) &&
                           (now - lastPaintedTime) <= ForgivenessWindowSeconds;

            if (granted)
            {
                string target = lastPaintedTargetId;
                lastPaintedTargetId = string.Empty;

                if (scoreSource != null)
                {
                    scoreSource.Scoreboard.RecordEvent(new HitEvent(
                        HitKind.Forgiveness,
                        playerCharacterId,
                        string.Empty,
                        target,
                        string.Empty,
                        0,
                        0f,
                        0,
                        now));
                }

                if (toastPool != null)
                {
                    toastPool.ShowToast("Bura na mano", RangColorPalette.ToUnityColor(RangColor.Yellow));
                }
            }
            else if (toastPool != null)
            {
                toastPool.ShowToast("Bura na mano, Holi hai", RangColorPalette.ToUnityColor(RangColor.Magenta));
            }

            // Bots sometimes answer the emote with a friendly dance!
            if (bots != null)
            {
                for (int i = 0; i < bots.Length; i++)
                {
                    if (bots[i] != null && UnityEngine.Random.value < botAnswerChance)
                    {
                        bots[i].NotifyGoodHit();
                    }
                }
            }

            OnEmotePerformed?.Invoke(granted);
            return granted;
        }

        private void Update()
        {
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
            }

            if (WasEmotePressed())
            {
                TriggerEmote();
            }
        }

        private bool WasEmotePressed()
        {
            if (inputReader != null)
            {
                return inputReader.ConsumeEmotePressed();
            }

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
            {
                return true;
            }

            Gamepad gp = Gamepad.current;
            if (gp != null && gp.buttonNorth.wasPressedThisFrame)
            {
                return true;
            }

            return false;
        }

        private void SubscribeBodies()
        {
            if (otherBodies == null || paintHandlers != null)
            {
                return;
            }

            paintHandlers = new Action<ZonePaintEvent>[otherBodies.Length];
            for (int i = 0; i < otherBodies.Length; i++)
            {
                ColorBody body = otherBodies[i];
                if (body == null)
                {
                    continue;
                }

                string targetId = body.CharacterId;
                Action<ZonePaintEvent> handler = evt =>
                {
                    if (evt.OwnerId == playerCharacterId)
                    {
                        RecordPaintedSomeone(targetId, Time.time);
                    }
                };
                paintHandlers[i] = handler;
                body.OnZonePainted += handler;
            }
        }

        private void UnsubscribeBodies()
        {
            if (otherBodies == null || paintHandlers == null)
            {
                return;
            }

            for (int i = 0; i < otherBodies.Length && i < paintHandlers.Length; i++)
            {
                if (otherBodies[i] != null && paintHandlers[i] != null)
                {
                    otherBodies[i].OnZonePainted -= paintHandlers[i];
                }
            }
            paintHandlers = null;
        }
    }
}
