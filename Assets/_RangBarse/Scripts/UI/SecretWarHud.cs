using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Compact top-left cream/ink/marigold Mission Card HUD for Secret Colour War.
    /// Displays the player's secret target, weapon condition card, confirmed tags,
    /// safe-zone status, invalid-hit feedback, and Victory/Defeat rematch banner.
    /// </summary>
    public class SecretWarHud : MonoBehaviour
    {
        private const string PlayerId = "You";

        private MissionDirector missionDirector;
        private TargetAssignmentSystem assignmentSystem;
        private SafeZoneManager safeZoneManager;
        private ScoreManager scoreManager;
        private Canvas hudCanvas;
        private Text titleText;
        private Text bodyText;
        private string lastFeedback = string.Empty;
        private float feedbackTimer;
        private string matchOutcomeText = string.Empty;
        private float nextRefreshTime;

        /// <summary>Binds HUD listeners to Secret Colour War core systems and constructs the UI.</summary>
        public void Initialize(
            MissionDirector mission,
            TargetAssignmentSystem assignments,
            SafeZoneManager safeZones,
            ScoreManager scores)
        {
            missionDirector = mission;
            assignmentSystem = assignments;
            safeZoneManager = safeZones;
            scoreManager = scores;

            if (missionDirector != null)
            {
                missionDirector.OnTagEvaluated += HandleTagEvaluated;
                missionDirector.OnMissionCompleted += HandleMissionCompleted;
                missionDirector.OnMissionStarted += HandleMissionStarted;
            }

            BuildUi();
            RefreshDisplay();
        }

        private void OnDestroy()
        {
            if (missionDirector != null)
            {
                missionDirector.OnTagEvaluated -= HandleTagEvaluated;
                missionDirector.OnMissionCompleted -= HandleMissionCompleted;
                missionDirector.OnMissionStarted -= HandleMissionStarted;
            }
        }

        private void Update()
        {
            if (feedbackTimer > 0f)
            {
                feedbackTimer = Mathf.Max(0f, feedbackTimer - Time.unscaledDeltaTime);
                if (feedbackTimer <= 0f) lastFeedback = string.Empty;
            }

            if (Time.unscaledTime >= nextRefreshTime)
            {
                nextRefreshTime = Time.unscaledTime + 0.15f;
                RefreshDisplay();
            }
        }

        private void HandleMissionStarted()
        {
            matchOutcomeText = string.Empty;
            lastFeedback = "Mission started!";
            feedbackTimer = 2.0f;
            RefreshDisplay();
        }

        private void HandleTagEvaluated(string attackerId, string targetId, TagOutcome outcome)
        {
            switch (outcome)
            {
                case TagOutcome.BlockedBySafeZone:
                    lastFeedback = "Invalid: Inside Safe Zone";
                    break;
                case TagOutcome.BlockedByNoFaceSpray:
                    lastFeedback = "Invalid: No water spray on face";
                    break;
                case TagOutcome.BlockedByWeaponRule:
                    lastFeedback = "Invalid: Wrong weapon rule";
                    break;
                case TagOutcome.BlockedByShieldToken:
                    lastFeedback = "Blocked by Shield Token!";
                    break;
                case TagOutcome.SelfDefenseFreeze:
                    lastFeedback = "Self-defense! Hunter frozen!";
                    break;
                case TagOutcome.ConfirmedTag:
                case TagOutcome.ConfirmedBountyTag:
                    lastFeedback = targetId == PlayerId ? "You were tagged out!" : $"Confirmed tag: {targetId}!";
                    break;
                default:
                    return;
            }

            feedbackTimer = 2.5f;
            RefreshDisplay();
        }

        private void HandleMissionCompleted(string winnerId)
        {
            matchOutcomeText = winnerId == PlayerId
                ? "VICTORY! Press F9 for Rematch"
                : $"DEFEAT ({winnerId} won) — F9 Retry";
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (hudCanvas == null || titleText == null || bodyText == null)
            {
                return;
            }

            bool show = missionDirector != null && (missionDirector.IsMissionActive || !string.IsNullOrEmpty(matchOutcomeText));
            if (hudCanvas.enabled != show)
            {
                hudCanvas.enabled = show;
            }
            if (!show)
            {
                return;
            }

            if (!string.IsNullOrEmpty(matchOutcomeText))
            {
                titleText.text = "SECRET COLOUR WAR";
                bodyText.text = matchOutcomeText;
                return;
            }

            string targetName = "Free-for-all";
            string ruleName = "Any Valid Tag";
            if (assignmentSystem != null && assignmentSystem.TryGetAssignment(PlayerId, out AssignmentRecord rec))
            {
                targetName = rec.IsDoubleAgent ? "Double Agent (Survive)" : (rec.HasTarget ? rec.TargetId : "None");
                ruleName = FormatRule(rec.WeaponRule);
            }

            int tags = scoreManager != null ? scoreManager.GetConfirmedTags(PlayerId) : 0;
            string safeLabel = safeZoneManager != null && safeZoneManager.IsLockdownActive ? "LOCKDOWN" : "SAFE ON";

            titleText.text = $"TARGET: {targetName}";
            string extra = string.IsNullOrEmpty(lastFeedback)
                ? $"Rule: {ruleName}\nTags: {tags}  |  Zones: {safeLabel}"
                : $"Rule: {ruleName}\n{lastFeedback}";
            bodyText.text = extra;
        }

        private static string FormatRule(WeaponRuleType rule)
        {
            switch (rule)
            {
                case WeaponRuleType.TheWhisperStealth: return "The Whisper (Rear Gulal)";
                case WeaponRuleType.TheHandshakeDeception: return "The Handshake (Close Gulal)";
                case WeaponRuleType.TheSniperRange: return "The Sniper (Pichkari 10ft+)";
                case WeaponRuleType.TheSplashZoneChaos:
                case WeaponRuleType.WaterBalloonSplash: return "The Splash Zone (Balloon)";
                case WeaponRuleType.TheSaboteurTrap: return "The Saboteur (Prop Trap)";
                case WeaponRuleType.DryGulalCheek: return "Dry Gulal on Cheek";
                case WeaponRuleType.WaterSprayBack: return "Water Spray on Back";
                default: return "Any Weapon";
            }
        }

        private void BuildUi()
        {
            hudCanvas = GetComponent<Canvas>();
            if (hudCanvas == null) hudCanvas = gameObject.AddComponent<Canvas>();
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.overrideSorting = true;
            hudCanvas.sortingOrder = 55;

            CanvasScaler scaler = GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject cardGo = new GameObject("SecretWarCard", typeof(RectTransform));
            cardGo.transform.SetParent(hudCanvas.transform, false);
            Image bg = cardGo.AddComponent<Image>();
            bg.color = new UnityEngine.Color(0.969f, 0.945f, 0.902f, 0.96f);
            bg.raycastTarget = false;

            Outline outline = cardGo.AddComponent<Outline>();
            outline.effectColor = new UnityEngine.Color(0.91f, 0.27f, 0.54f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);

            RectTransform rect = bg.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(20f, -20f);
            rect.sizeDelta = new Vector2(320f, 84f);
            rect.localScale = Vector3.one;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject titleGo = new GameObject("MissionTitle", typeof(RectTransform));
            titleGo.transform.SetParent(cardGo.transform, false);
            titleText = titleGo.AddComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 17;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new UnityEngine.Color(0.165f, 0.094f, 0.071f, 1f);
            titleText.raycastTarget = false;
            titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            RectTransform tRect = titleText.rectTransform;
            tRect.anchorMin = new Vector2(0f, 0.54f);
            tRect.anchorMax = new Vector2(1f, 1f);
            tRect.offsetMin = new Vector2(14f, 0f);
            tRect.offsetMax = new Vector2(-10f, -4f);

            GameObject bodyGo = new GameObject("MissionBody", typeof(RectTransform));
            bodyGo.transform.SetParent(cardGo.transform, false);
            bodyText = bodyGo.AddComponent<Text>();
            bodyText.font = font;
            bodyText.fontSize = 12;
            bodyText.color = new UnityEngine.Color(0.24f, 0.16f, 0.13f, 0.95f);
            bodyText.raycastTarget = false;
            bodyText.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform bRect = bodyText.rectTransform;
            bRect.anchorMin = new Vector2(0f, 0f);
            bRect.anchorMax = new Vector2(1f, 0.56f);
            bRect.offsetMin = new Vector2(14f, 6f);
            bRect.offsetMax = new Vector2(-10f, 0f);

            hudCanvas.enabled = false;
        }
    }
}
