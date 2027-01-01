using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Modern tactical-festival Gameplay HUD displaying: crosshair, equipped weapon, ammo/resource,
    /// water/pressure/battery bars, mission objective, target info, safe-zone badge, pooled event
    /// notifications, shield indicator, score, and colour-independent status icons.
    /// </summary>
    public class FestivalGameplayHud : MonoBehaviour
    {
        private const string LocalPlayerId = "You";
        private const int NotificationPoolSize = 3;

        private sealed class NotificationSlot
        {
            public CanvasGroup Group;
            public UnityEngine.UI.Image Accent;
            public TextMeshProUGUI Label;
            public float Remaining;
        }

        private GameManager gameManager;
        private MissionDirector missionDirector;
        private TargetAssignmentSystem assignmentSystem;
        private SafeZoneManager safeZoneManager;
        private ScoreManager scoreManager;
        private ScoreDebugHud classicScoreSource;
        private WaterWeaponBehavior waterWeapon;
        private ColourWeaponController colourWeapon;
        private ToolController toolController;
        private ColorBody playerBody;
        private BountySystem bountySystem;

        private CanvasGroup hudGroup;
        private TextMeshProUGUI weaponNameText;
        private TextMeshProUGUI ammoText;
        private TextMeshProUGUI refillHintText;
        private UnityEngine.UI.Image waterBar;
        private UnityEngine.UI.Image pressureBar;
        private UnityEngine.UI.Image batteryBar;
        private TextMeshProUGUI objectiveText;
        private TextMeshProUGUI targetText;
        private TextMeshProUGUI safeZoneText;
        private UnityEngine.UI.Image safeZoneAccent;
        private TextMeshProUGUI shieldText;
        private TextMeshProUGUI scoreText;
        private TextMeshProUGUI colorStatusText;
        private TextMeshProUGUI activePigmentText;
        private UnityEngine.UI.Image activePigmentSwatch;
        private TextMeshProUGUI modeEyebrowText;

        private readonly NotificationSlot[] notifications = new NotificationSlot[NotificationPoolSize];
        private float nextRefreshTime;

        public void Build(
            Transform root,
            GameManager gm,
            MissionDirector mission,
            TargetAssignmentSystem assignments,
            SafeZoneManager safeZones,
            ScoreManager scores,
            ScoreDebugHud classicScore,
            WaterWeaponBehavior water,
            ToolController tools,
            ColorBody body,
            BountySystem bounty,
            ColourWeaponController colour = null)
        {
            gameManager = gm;
            missionDirector = mission;
            assignmentSystem = assignments;
            safeZoneManager = safeZones;
            scoreManager = scores;
            classicScoreSource = classicScore;
            waterWeapon = water;
            colourWeapon = colour;
            toolController = tools;
            playerBody = body;
            bountySystem = bounty;

            GameObject go = new GameObject("FestivalGameplayHUD", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(root, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            hudGroup = go.GetComponent<CanvasGroup>();
            hudGroup.blocksRaycasts = false;
            hudGroup.interactable = false;

            BuildCrosshair(go.transform);
            BuildTopLeftMissionCard(go.transform);
            BuildTopRightScoreAndSafeZone(go.transform);
            BuildBottomLeftStatusAndShield(go.transform);
            BuildBottomRightWeaponPanel(go.transform);
            BuildNotificationPool(go.transform);

            SubscribeEvents();
            RefreshValues();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        /// <summary>Displays a short pooled event notification banner.</summary>
        public void PushNotification(string message, UnityEngine.Color accentColor, float duration = 3.0f)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            NotificationSlot chosen = notifications[0];
            for (int i = 0; i < notifications.Length; i++)
            {
                if (notifications[i] != null && notifications[i].Remaining <= 0f)
                {
                    chosen = notifications[i];
                    break;
                }
                if (notifications[i] != null && (chosen == null || notifications[i].Remaining < chosen.Remaining))
                {
                    chosen = notifications[i];
                }
            }

            if (chosen == null)
            {
                return;
            }

            chosen.Label.text = message;
            chosen.Accent.color = accentColor;
            chosen.Remaining = duration;
            chosen.Group.alpha = 1f;
        }

        private void BuildCrosshair(Transform parent)
        {
            GameObject cross = new GameObject("TacticalCrosshair", typeof(RectTransform));
            cross.transform.SetParent(parent, false);
            FestivalUIBuilder.Place(cross.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 44f));

            // Four subtle crisp ticks around a cyan center dot (no raycasts)
            CreateTick(cross.transform, new Vector2(0f, 14f), new Vector2(2.5f, 9f));
            CreateTick(cross.transform, new Vector2(0f, -14f), new Vector2(2.5f, 9f));
            CreateTick(cross.transform, new Vector2(14f, 0f), new Vector2(9f, 2.5f));
            CreateTick(cross.transform, new Vector2(-14f, 0f), new Vector2(9f, 2.5f));

            RectTransform dot = FestivalUIBuilder.CreatePanel(cross.transform, "Dot", FestivalUIPalette.VibrantCyan, true, false);
            FestivalUIBuilder.Place(dot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(5f, 5f));
        }

        private static void CreateTick(Transform parent, Vector2 pos, Vector2 size)
        {
            RectTransform rt = FestivalUIBuilder.CreatePanel(parent, "Tick", FestivalUIPalette.WarmCream, false, false);
            FestivalUIBuilder.Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
        }

        private void BuildTopLeftMissionCard(Transform parent)
        {
            RectTransform card = FestivalUIBuilder.CreatePanel(parent, "MissionObjectiveCard", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -24f), new Vector2(400f, 118f));
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.FestivalPink, 0.72f), 2f);

            RectTransform accent = FestivalUIBuilder.CreatePanel(card, "Accent", FestivalUIPalette.FestivalPink, false, false);
            accent.anchorMin = new Vector2(0f, 0f);
            accent.anchorMax = new Vector2(0f, 1f);
            accent.pivot = new Vector2(0f, 0.5f);
            accent.anchoredPosition = Vector2.zero;
            accent.sizeDelta = new Vector2(6f, 0f);

            modeEyebrowText = FestivalUIBuilder.CreateText(card, "Eyebrow", "MODE: FESTIVAL", 14f, FestivalUIPalette.FestivalPink, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.CreateStatusIcon(card, "ObjIcon", FestivalUIPalette.FestivalPink, new Vector2(10f, 10f), false, 45f)
                .anchoredPosition = Vector2.zero;
            Transform objIcon = card.Find("ObjIcon");
            if (objIcon != null)
            {
                FestivalUIBuilder.Place(objIcon.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(24f, -23f), new Vector2(10f, 10f));
            }
            FestivalUIBuilder.Place(modeEyebrowText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -12f), new Vector2(340f, 22f));

            targetText = FestivalUIBuilder.CreateText(card, "TargetInfo", "ACTIVE: 12/12 RIVALS", 23f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(targetText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -38f), new Vector2(360f, 32f));

            objectiveText = FestivalUIBuilder.CreateText(card, "Objective", "Colour rivals to 100 saturation. No water on faces!", 16f, FestivalUIPalette.WarmCreamMuted, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            objectiveText.textWrappingMode = TextWrappingModes.Normal;
            FestivalUIBuilder.Place(objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -72f), new Vector2(360f, 38f));
        }

        private void BuildTopRightScoreAndSafeZone(Transform parent)
        {
            RectTransform scoreCard = FestivalUIBuilder.CreatePanel(parent, "ScorePanel", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(scoreCard, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -24f), new Vector2(270f, 74f));
            FestivalUIBuilder.AddBorder(scoreCard.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.Marigold, 0.7f), 2f);

            TextMeshProUGUI scoreCap = FestivalUIBuilder.CreateText(scoreCard, "ScoreCap", "SCORE", 13f, FestivalUIPalette.Marigold, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            FestivalUIBuilder.Place(scoreCap.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-18f, -10f), new Vector2(220f, 18f));

            scoreText = FestivalUIBuilder.CreateText(scoreCard, "ScoreValue", "0", 34f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            FestivalUIBuilder.Place(scoreText.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-18f, 10f), new Vector2(220f, 40f));

            RectTransform szCard = FestivalUIBuilder.CreatePanel(parent, "SafeZoneBadge", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(szCard, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -110f), new Vector2(270f, 44f));
            safeZoneAccent = szCard.GetComponent<UnityEngine.UI.Image>();
            FestivalUIBuilder.AddBorder(szCard.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.EmeraldStatus, 0.65f), 1.5f);

            safeZoneText = FestivalUIBuilder.CreateText(szCard, "SafeZoneText", "SAFE ZONE: OPEN", 15f, FestivalUIPalette.EmeraldStatus, FontStyles.Bold, TextAlignmentOptions.Center);
            FestivalUIBuilder.Stretch(safeZoneText.rectTransform, 12f, 2f, 12f, 2f);
        }

        private void BuildBottomLeftStatusAndShield(Transform parent)
        {
            RectTransform card = FestivalUIBuilder.CreatePanel(parent, "StatusShieldCard", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(card, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 28f), new Vector2(376f, 128f));
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.SoftBorder, 1.5f);

            RectTransform sIcon = FestivalUIBuilder.CreateStatusIcon(card, "ShieldIcon", FestivalUIPalette.Marigold, new Vector2(11f, 11f), false, 45f);
            FestivalUIBuilder.Place(sIcon, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(24f, -26f), new Vector2(11f, 11f));
            shieldText = FestivalUIBuilder.CreateText(card, "ShieldIndicator", "SHIELD: ACTIVE", 15f, FestivalUIPalette.Marigold, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(shieldText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -12f), new Vector2(320f, 26f));

            RectTransform cIcon = FestivalUIBuilder.CreateStatusIcon(card, "ColourIcon", FestivalUIPalette.VibrantCyan, new Vector2(12f, 12f), false, 0f);
            FestivalUIBuilder.Place(cIcon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, 0f), new Vector2(12f, 12f));
            colorStatusText = FestivalUIBuilder.CreateText(card, "ColourStatus", "COLOUR COVER: 0/6 ZONES", 15f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(colorStatusText.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(320f, 28f));

            RectTransform pIcon = FestivalUIBuilder.CreateStatusIcon(card, "PigmentSwatch", FestivalUIPalette.Marigold, new Vector2(14f, 14f), true, 0f);
            FestivalUIBuilder.Place(pIcon, new Vector2(0f, 0f), new Vector2(0.5f, 0.5f), new Vector2(24f, 26f), new Vector2(14f, 14f));
            activePigmentSwatch = pIcon.GetComponent<UnityEngine.UI.Image>();
            activePigmentText = FestivalUIBuilder.CreateText(card, "PigmentName", "INK: MAGENTA  (X: Switch)", 15f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(activePigmentText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 12f), new Vector2(320f, 28f));
        }

        private void BuildBottomRightWeaponPanel(Transform parent)
        {
            RectTransform card = FestivalUIBuilder.CreatePanel(parent, "WeaponResourceCard", FestivalUIPalette.DeepIndigoPanel, true, false);
            FestivalUIBuilder.Place(card, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 28f), new Vector2(400f, 148f));
            FestivalUIBuilder.AddBorder(card.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.72f), 2f);

            weaponNameText = FestivalUIBuilder.CreateText(card, "WeaponName", "GULAL POUCH", 22f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(weaponNameText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -14f), new Vector2(250f, 30f));

            ammoText = FestivalUIBuilder.CreateText(card, "AmmoValue", "INF READY", 19f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            FestivalUIBuilder.Place(ammoText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -14f), new Vector2(130f, 30f));

            waterBar = AddMiniMeter(card, "WATER", -54f, FestivalUIPalette.VibrantCyan);
            pressureBar = AddMiniMeter(card, "PRESS", -84f, FestivalUIPalette.Marigold);
            batteryBar = AddMiniMeter(card, "BATT", -114f, FestivalUIPalette.RichViolet);

            // Dynamic low-water / refill station prompt directly above the weapon card.
            refillHintText = FestivalUIBuilder.CreateText(parent, "RefillHintText", string.Empty, 16f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            FestivalUIBuilder.Place(refillHintText.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-32f, 182f), new Vector2(400f, 26f));

            // Always-visible compact Controls legend so players always know which key does what.
            RectTransform ctrlCard = FestivalUIBuilder.CreatePanel(parent, "ControlsLegendCard", FestivalUIPalette.WithAlpha(FestivalUIPalette.DeepIndigoPanel, 0.86f), true, false);
            FestivalUIBuilder.Place(ctrlCard, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 214f), new Vector2(288f, 152f));
            FestivalUIBuilder.AddBorder(ctrlCard.gameObject, FestivalUIPalette.SoftBorder, 1.5f);

            TextMeshProUGUI ctrlTitle = FestivalUIBuilder.CreateText(ctrlCard, "ControlsTitle", "CONTROLS", 13f, FestivalUIPalette.MarigoldBright, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(ctrlTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -8f), new Vector2(260f, 18f));

            TextMeshProUGUI ctrlBody = FestivalUIBuilder.CreateText(
                ctrlCard,
                "ControlsBody",
                "WASD : Move    Shift : Sprint\nC / Ctrl : Crouch    Space : Jump\nLMB : Attack    RMB : Aim\nQ / Wheel : Weapons    X : Colour\nR : Pump / Refill (Blue Wells)\nTab : Loadout    Esc : Pause",
                12.5f,
                FestivalUIPalette.WarmCreamMuted,
                FontStyles.Normal,
                TextAlignmentOptions.TopLeft);
            ctrlBody.lineSpacing = 12f;
            FestivalUIBuilder.Place(ctrlBody.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -30f), new Vector2(264f, 114f));
        }

        private static UnityEngine.UI.Image AddMiniMeter(Transform parent, string label, float yOffset, UnityEngine.Color fill)
        {
            TextMeshProUGUI lbl = FestivalUIBuilder.CreateText(parent, label + "_Label", label, 13f, FestivalUIPalette.WarmCreamMuted, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            FestivalUIBuilder.Place(lbl.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, yOffset), new Vector2(68f, 20f));

            UnityEngine.UI.Image barFill = FestivalUIBuilder.CreateBar(parent, label + "_Bar", FestivalUIPalette.WithAlpha(FestivalUIPalette.WarmCream, 0.14f), fill, out RectTransform rt);
            FestivalUIBuilder.Place(rt, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(92f, yOffset - 3f), new Vector2(286f, 14f));
            return barFill;
        }

        private void BuildNotificationPool(Transform parent)
        {
            for (int i = 0; i < NotificationPoolSize; i++)
            {
                RectTransform banner = FestivalUIBuilder.CreatePanel(parent, "EventToast_" + i, FestivalUIPalette.DeepIndigoCard, true, false);
                FestivalUIBuilder.Place(banner, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -26f - i * 54f), new Vector2(520f, 44f));

                RectTransform accent = FestivalUIBuilder.CreatePanel(banner, "Accent", FestivalUIPalette.Marigold, false, false);
                accent.anchorMin = new Vector2(0f, 0f);
                accent.anchorMax = new Vector2(0f, 1f);
                accent.pivot = new Vector2(0f, 0.5f);
                accent.anchoredPosition = Vector2.zero;
                accent.sizeDelta = new Vector2(6f, 0f);

                TextMeshProUGUI lbl = FestivalUIBuilder.CreateText(banner, "Text", string.Empty, 18f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.Center);
                FestivalUIBuilder.Stretch(lbl.rectTransform, 18f, 4f, 18f, 4f);

                CanvasGroup cg = banner.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                cg.blocksRaycasts = false;

                notifications[i] = new NotificationSlot
                {
                    Group = cg,
                    Accent = accent.GetComponent<UnityEngine.UI.Image>(),
                    Label = lbl,
                    Remaining = 0f
                };
            }
        }

        private void Update()
        {
            bool visible = (gameManager == null ||
                            gameManager.CurrentState == GameState.Dust ||
                            gameManager.CurrentState == GameState.Water ||
                            gameManager.CurrentState == GameState.Festival) &&
                           Time.timeScale > 0f;

            if (hudGroup != null)
            {
                hudGroup.alpha = visible ? 1f : 0f;
            }

            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < notifications.Length; i++)
            {
                NotificationSlot slot = notifications[i];
                if (slot != null && slot.Remaining > 0f)
                {
                    slot.Remaining -= dt;
                    slot.Group.alpha = slot.Remaining < 0.45f ? Mathf.Clamp01(slot.Remaining / 0.45f) : 1f;
                }
            }

            if (visible && Time.unscaledTime >= nextRefreshTime)
            {
                nextRefreshTime = Time.unscaledTime + 0.12f;
                RefreshValues();
            }
        }

        private void RefreshValues()
        {
            // Weapon & Resources
            if (colourWeapon != null && colourWeapon.IsActive && colourWeapon.ActiveDefinition != null)
            {
                ColourWeaponDefinition cdef = colourWeapon.ActiveDefinition;
                float chg = colourWeapon.GetCharge(cdef);
                float prs = colourWeapon.GetPressure(cdef);
                if (weaponNameText != null) weaponNameText.text = cdef.DisplayName.ToUpperInvariant();
                if (ammoText != null) ammoText.text = cdef.MaxCapacity > 0f ? $"{Mathf.RoundToInt(chg)} / {Mathf.RoundToInt(cdef.MaxCapacity)}" : "READY";
                if (waterBar != null) waterBar.fillAmount = cdef.MaxCapacity > 0f ? Mathf.Clamp01(chg / cdef.MaxCapacity) : 1f;
                if (pressureBar != null) pressureBar.fillAmount = cdef.MaxPressure > 0f ? Mathf.Clamp01(prs / cdef.MaxPressure) : 1f;
                if (batteryBar != null) batteryBar.fillAmount = 1f;
            }
            else if (waterWeapon != null && waterWeapon.ActiveDefinition != null)
            {
                WeaponDefinition def = waterWeapon.ActiveDefinition;
                WeaponResourceState res = waterWeapon.ActiveState;
                if (weaponNameText != null) weaponNameText.text = def.DisplayName.ToUpperInvariant();
                if (ammoText != null) ammoText.text = res != null ? $"{Mathf.RoundToInt(res.Water)} / {Mathf.RoundToInt(def.MaxWaterCapacity)}" : "READY";
                if (waterBar != null && res != null) waterBar.fillAmount = res.WaterNormalized;
                if (pressureBar != null && res != null) pressureBar.fillAmount = res.PressureNormalized;
                if (batteryBar != null && res != null) batteryBar.fillAmount = res.BatteryNormalized;
            }
            else
            {
                string toolName = toolController != null ? toolController.ActiveTool.ToString().ToUpperInvariant() : "GULAL POUCH";
                if (weaponNameText != null) weaponNameText.text = toolName;
                if (ammoText != null) ammoText.text = "INF READY";
                if (waterBar != null) waterBar.fillAmount = 1f;
                if (pressureBar != null) pressureBar.fillAmount = 1f;
                if (batteryBar != null) batteryBar.fillAmount = 1f;
            }

            // Dynamic low-water / refill station prompt.
            if (refillHintText != null)
            {
                GameObject playerObj = waterWeapon != null ? waterWeapon.gameObject : null;
                bool inWell = playerObj != null && WellRefillZone.IsCharacterInAnyZone(playerObj);
                float waterFrac = (waterWeapon != null && waterWeapon.ActiveState != null)
                    ? waterWeapon.ActiveState.WaterNormalized
                    : 1f;
                if (inWell)
                {
                    refillHintText.text = "PRESS [R] TO REFILL WATER & COLOUR";
                    refillHintText.color = FestivalUIPalette.VibrantCyan;
                }
                else if (waterFrac <= 0.001f)
                {
                    refillHintText.text = "EMPTY! Go to BLUE WELL & PRESS [R]";
                    refillHintText.color = FestivalUIPalette.FestivalPink;
                }
                else if (waterFrac < 0.25f)
                {
                    refillHintText.text = "LOW! Follow BLUE BEACON & PRESS [R]";
                    refillHintText.color = FestivalUIPalette.MarigoldBright;
                }
                else if (waterWeapon != null && !string.IsNullOrEmpty(waterWeapon.LastFireResult) &&
                         waterWeapon.LastFireResult != "READY" && waterWeapon.LastFireResult != "SUCCESS" &&
                         waterWeapon.LastFireResult != "REFILLED TO 100%" && waterWeapon.LastFireResult != "REPRESSURIZED" &&
                         waterWeapon.LastFireResult != "COOLDOWN ACTIVE")
                {
                    refillHintText.text = waterWeapon.LastFireResult;
                    refillHintText.color = FestivalUIPalette.FestivalPink;
                }
                else
                {
                    refillHintText.text = string.Empty;
                }
            }

            // Mode & Target & Objective
            GameModeType mode = ProgressionStore.GetSelectedMode();
            HoliBattlegroundsBootstrap arena = HoliBattlegroundsBootstrap.ActiveInstance;
            if (modeEyebrowText != null)
            {
                switch (mode)
                {
                    case GameModeType.SecretColourWar: modeEyebrowText.text = "MODE 1: SECRET COLOUR WAR (STEALTH)"; break;
                    case GameModeType.ClassicFestival: modeEyebrowText.text = "MODE 2: HOLI BATTLEGROUNDS (12 RIVALS)"; break;
                    case GameModeType.ColourChallenges: modeEyebrowText.text = "MODE 3: COLOUR CHALLENGE (TRIAL)"; break;
                    case GameModeType.Tutorial: modeEyebrowText.text = "INTERACTIVE TUTORIAL"; break;
                    case GameModeType.EquipmentTestRange: modeEyebrowText.text = "33-ITEM TEST RANGE"; break;
                }
            }

            if (missionDirector != null && missionDirector.IsMissionActive &&
                assignmentSystem != null && assignmentSystem.TryGetAssignment(LocalPlayerId, out AssignmentRecord rec))
            {
                if (targetText != null) targetText.text = rec.IsDoubleAgent ? "ROLE: DOUBLE AGENT" : $"TARGET: {rec.TargetId.ToUpperInvariant()}";
                if (objectiveText != null) objectiveText.text = $"Use: {rec.WeaponRule}  |  Avoid Safe Zones";
            }
            else if (arena != null)
            {
                int activeCount = arena.ActiveCompetitorCount;
                int totalCount = arena.TotalCompetitorCount;
                int elims = arena.GetEliminations(LocalPlayerId);
                if (arena.FinalDuel != null && arena.FinalDuel.IsDuelActive)
                {
                    int secs = Mathf.CeilToInt(arena.FinalDuel.RemainingSeconds);
                    if (targetText != null) targetText.text = $"FINAL RANG DUEL!  {secs}s";
                    if (objectiveText != null) objectiveText.text = $"{arena.FinalDuel.FighterAId} vs {arena.FinalDuel.FighterBId} — First to 100 is OUT!";
                }
                else
                {
                    if (targetText != null) targetText.text = $"ALIVE: {activeCount}/{totalCount}  |  OUTS: {elims}";
                    if (objectiveText != null) objectiveText.text = "Colour rivals to 100 saturation! No water on faces.";
                }
            }
            else
            {
                if (targetText != null) targetText.text = mode == GameModeType.EquipmentTestRange ? "SANDBOX: ALL 33 ITEMS" : mode.ToString().ToUpperInvariant();
                if (objectiveText != null) objectiveText.text = "Tab: Loadout  |  Q / Scroll / [ ]: Switch  |  X: Switch Ink";
            }

            RangColor activeCol = waterWeapon != null ? waterWeapon.OwnerColor : RangColor.Magenta;
            if (activePigmentText != null) activePigmentText.text = $"INK: {activeCol.ToString().ToUpperInvariant()}  (X: Switch)";
            if (activePigmentSwatch != null) activePigmentSwatch.color = RangColorPalette.ToUnityColor(activeCol);

            // Safe Zone
            bool lockdown = safeZoneManager != null && safeZoneManager.IsLockdownActive;
            if (safeZoneText != null)
            {
                safeZoneText.text = lockdown ? "[LOCK] SAFE ZONE: CLOSED" : "[OPEN] SAFE ZONE: OPEN";
                safeZoneText.color = lockdown ? FestivalUIPalette.FestivalPink : FestivalUIPalette.EmeraldStatus;
            }
            if (safeZoneAccent != null)
            {
                safeZoneAccent.color = FestivalUIPalette.DeepIndigoPanel;
            }

            // Score
            int totalScore = 0;
            if (classicScoreSource != null && classicScoreSource.Scoreboard != null &&
                classicScoreSource.Scoreboard.Scores.TryGetValue(LocalPlayerId, out CharacterScore cs))
            {
                totalScore = cs.Rang + cs.Splash + cs.Joy + cs.Style;
            }
            else if (scoreManager != null)
            {
                totalScore = scoreManager.GetConfirmedTags(LocalPlayerId) * 100;
            }
            if (scoreText != null) scoreText.text = totalScore.ToString();

            // Colour Coverage (6 zones) & Player Saturation (0..100)
            int painted = PhotoFinaleController.CountPaintedZones(playerBody);
            if (colorStatusText != null)
            {
                colorStatusText.text = $"COLOUR COVER: {painted}/6 ZONES";
            }

            if (shieldText != null)
            {
                if (arena != null && arena.PlayerSaturation != null)
                {
                    int satPct = Mathf.RoundToInt(arena.PlayerSaturation.CurrentSaturation);
                    int maxSat = Mathf.RoundToInt(arena.PlayerSaturation.MaxSaturation);
                    shieldText.text = $"SATURATION: {satPct} / {maxSat}";
                    shieldText.color = satPct >= 75 ? FestivalUIPalette.FestivalPink : (satPct >= 40 ? FestivalUIPalette.Marigold : FestivalUIPalette.EmeraldStatus);
                }
                else
                {
                    shieldText.text = "SHIELD: ACTIVE";
                    shieldText.color = FestivalUIPalette.Marigold;
                }
            }
        }

        private void SubscribeEvents()
        {
            if (missionDirector != null)
            {
                missionDirector.OnPurgeStarted += OnPurgeStarted;
                missionDirector.OnTagEvaluated += OnTagEvaluated;
            }
            if (bountySystem != null)
            {
                bountySystem.OnBountyStarted += OnBountyStarted;
            }
            if (safeZoneManager != null)
            {
                safeZoneManager.OnLockdownChanged += OnLockdownChanged;
            }
            if (HoliBattlegroundsBootstrap.ActiveInstance != null)
            {
                HoliBattlegroundsBootstrap.ActiveInstance.OnCompetitorEliminated -= OnCompetitorEliminated;
                HoliBattlegroundsBootstrap.ActiveInstance.OnCompetitorEliminated += OnCompetitorEliminated;
                if (HoliBattlegroundsBootstrap.ActiveInstance.FinalDuel != null)
                {
                    HoliBattlegroundsBootstrap.ActiveInstance.FinalDuel.OnFinalDuelStarted -= OnFinalDuelStarted;
                    HoliBattlegroundsBootstrap.ActiveInstance.FinalDuel.OnFinalDuelStarted += OnFinalDuelStarted;
                }
            }
            if (ColorHitResolver.ActiveInstance != null)
            {
                ColorHitResolver.ActiveInstance.OnHitResolved -= OnColorHitResolved;
                ColorHitResolver.ActiveInstance.OnHitResolved += OnColorHitResolved;
            }
        }

        private void UnsubscribeEvents()
        {
            if (missionDirector != null)
            {
                missionDirector.OnPurgeStarted -= OnPurgeStarted;
                missionDirector.OnTagEvaluated -= OnTagEvaluated;
            }
            if (bountySystem != null)
            {
                bountySystem.OnBountyStarted -= OnBountyStarted;
            }
            if (safeZoneManager != null)
            {
                safeZoneManager.OnLockdownChanged -= OnLockdownChanged;
            }
            if (HoliBattlegroundsBootstrap.ActiveInstance != null)
            {
                HoliBattlegroundsBootstrap.ActiveInstance.OnCompetitorEliminated -= OnCompetitorEliminated;
                if (HoliBattlegroundsBootstrap.ActiveInstance.FinalDuel != null)
                {
                    HoliBattlegroundsBootstrap.ActiveInstance.FinalDuel.OnFinalDuelStarted -= OnFinalDuelStarted;
                }
            }
            if (ColorHitResolver.ActiveInstance != null)
            {
                ColorHitResolver.ActiveInstance.OnHitResolved -= OnColorHitResolved;
            }
        }

        private void OnFinalDuelStarted(string fighterA, string fighterB, float durationSeconds)
        {
            PushNotification($"FINAL RANG DUEL: {fighterA.ToUpperInvariant()} VS {fighterB.ToUpperInvariant()}!", FestivalUIPalette.MarigoldBright, 4.0f);
        }

        private void OnCompetitorEliminated(string targetId, string attackerId, int remaining)
        {
            string label = string.IsNullOrEmpty(attackerId)
                ? $"{targetId.ToUpperInvariant()} OUT! ({remaining} LEFT)"
                : $"{attackerId.ToUpperInvariant()} -> {targetId.ToUpperInvariant()} OUT! ({remaining} LEFT)";
            PushNotification(label, FestivalUIPalette.FestivalPink, 3.0f);
        }

        private void OnColorHitResolved(ColorHitResult result)
        {
            if (result.AttackerId != LocalPlayerId)
            {
                return;
            }

            if (!result.WasApplied && result.RejectReason == ColorHitRejectReason.BlockedWaterOnFace)
            {
                PushNotification("NO WATER ON FACE — AIM FOR TORSO", FestivalUIPalette.FestivalPink, 1.8f);
            }
        }

        private void OnPurgeStarted() => PushNotification("FINAL 4 FREE-FOR-ALL BEGINS!", FestivalUIPalette.FestivalPink, 3.5f);
        private void OnBountyStarted(string id, float dur) => PushNotification($"BOUNTY ALERT: {id.ToUpperInvariant()}", FestivalUIPalette.Marigold, 3.2f);
        private void OnLockdownChanged(bool active) => PushNotification(active ? "SAFE ZONES LOCKED!" : "SAFE ZONES OPENED", active ? FestivalUIPalette.FestivalPink : FestivalUIPalette.EmeraldStatus, 3.0f);

        private void OnTagEvaluated(string attacker, string target, TagOutcome outcome)
        {
            switch (outcome)
            {
                case TagOutcome.ConfirmedTag:
                case TagOutcome.ConfirmedBountyTag:
                    PushNotification($"TAG CONFIRMED: {target.ToUpperInvariant()}", FestivalUIPalette.EmeraldStatus, 3.0f);
                    break;
                case TagOutcome.BlockedByShieldToken:
                    PushNotification("BLOCKED BY SHIELD TOKEN!", FestivalUIPalette.Marigold, 2.5f);
                    break;
                case TagOutcome.BlockedBySafeZone:
                    PushNotification("BLOCKED: INSIDE SAFE ZONE", FestivalUIPalette.VibrantCyan, 2.5f);
                    break;
                case TagOutcome.BlockedByNoFaceSpray:
                    PushNotification("NO WATER SPRAY ON FACE", FestivalUIPalette.FestivalPink, 2.5f);
                    break;
            }
        }
    }
}
