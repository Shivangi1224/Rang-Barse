using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Bottom-center 4-slot tool tray (76×76, gap 12) with cut-paper icons, 4 refill pips,
    /// top-to-bottom cloth cooldown veil, locked cloth knot, equipped gold highlight,
    /// bucket 0.7 s windup ring, and "The well" label when refilling.
    /// </summary>
    public class ToolTrayView : MonoBehaviour
    {
        [System.Serializable]
        public struct SlotWidgets
        {
            public RectTransform Root;
            public Image Background;
            public Image Ring;
            public Image Icon;
            public Image CooldownVeil;
            public Image LockedKnot;
            public Image[] Pips;
            public Text Label;
            public Text KeyHint;
        }

        [SerializeField] private UITheme theme;
        [SerializeField] private GameTuning tuning;
        [SerializeField] private ToolController toolController;
        [SerializeField] private GulalPouchThrower pouchThrower;
        [SerializeField] private PichkariTool pichkariTool;
        [SerializeField] private WaterBalloonTool waterBalloonTool;
        [SerializeField] private BucketDumpTool bucketDumpTool;
        [SerializeField] private WellRefillZone wellRefillZone;
        [SerializeField] private Text wellLabel;
        [SerializeField] private SlotWidgets[] slots = new SlotWidgets[4];

        public void Configure(
            UITheme uiTheme,
            GameTuning gameTuning,
            ToolController tc,
            GulalPouchThrower pouch,
            PichkariTool pichkari,
            WaterBalloonTool balloons,
            BucketDumpTool bucket,
            WellRefillZone well,
            Text wellText,
            SlotWidgets[] slotWidgets)
        {
            theme = uiTheme;
            tuning = gameTuning;
            toolController = tc;
            pouchThrower = pouch;
            pichkariTool = pichkari;
            waterBalloonTool = balloons;
            bucketDumpTool = bucket;
            wellRefillZone = well;
            wellLabel = wellText;
            slots = slotWidgets;
        }

        private void Update()
        {
            if (theme == null || slots == null || slots.Length < 4 || toolController == null)
            {
                return;
            }

            ToolType active = toolController.ActiveTool;

            for (int i = 0; i < 4; i++)
            {
                ToolType tool = (ToolType)i;
                SlotWidgets s = slots[i];
                bool unlocked = toolController.IsToolUnlocked(tool);
                bool equipped = unlocked && active == tool;

                if (s.Root != null)
                {
                    Vector2 anchored = s.Root.anchoredPosition;
                    anchored.y = equipped ? 6f : 0f;
                    s.Root.anchoredPosition = anchored;
                }

                if (s.Background != null)
                {
                    s.Background.color = unlocked ? theme.ClothAlpha(0.97f) : new UnityEngine.Color(0.84f, 0.78f, 0.70f, 0.94f);
                }

                if (s.Ring != null)
                {
                    if (tool == ToolType.Bucket && bucketDumpTool != null && bucketDumpTool.IsWindingUp)
                    {
                        float windupTotal = tuning != null ? Mathf.Max(0.05f, tuning.BucketWindup) : 0.7f;
                        s.Ring.color = theme.Marigold;
                        s.Ring.fillAmount = Mathf.Clamp01(1f - bucketDumpTool.WindupRemaining / windupTotal);
                    }
                    else
                    {
                        s.Ring.color = equipped ? theme.GoldLine : theme.GoldHairline(0.35f);
                        s.Ring.fillAmount = 1f;
                    }
                }

                if (s.Icon != null)
                {
                    s.Icon.color = unlocked ? theme.Ink : theme.InkSoft * 0.65f;
                }

                if (s.LockedKnot != null)
                {
                    s.LockedKnot.enabled = !unlocked;
                    s.LockedKnot.color = theme.Ink;
                }

                if (s.CooldownVeil != null)
                {
                    float cdNorm = GetCooldownNormalized(tool);
                    s.CooldownVeil.enabled = unlocked && cdNorm > 0.005f;
                    s.CooldownVeil.fillAmount = cdNorm;
                    s.CooldownVeil.color = theme.ClothAlpha(0.76f);
                }

                UpdatePips(s, tool, unlocked);
            }

            if (wellLabel != null)
            {
                bool showWell = wellRefillZone != null && wellRefillZone.IsRefilling;
                wellLabel.enabled = showWell;
                if (showWell)
                {
                    wellLabel.color = theme.Indigo;
                }
            }
        }

        private void UpdatePips(SlotWidgets s, ToolType tool, bool unlocked)
        {
            if (s.Pips == null)
            {
                return;
            }

            int filled = 0;
            UnityEngine.Color filledColor = theme.Wet;

            if (unlocked)
            {
                switch (tool)
                {
                    case ToolType.Pouch:
                        filled = 4;
                        filledColor = theme.FestivalPink;
                        break;
                    case ToolType.Pichkari:
                        if (pichkariTool != null)
                        {
                            filled = Mathf.CeilToInt(pichkariTool.TankNormalized * 4f);
                        }
                        filledColor = theme.Wet;
                        break;
                    case ToolType.WaterBalloon:
                        if (waterBalloonTool != null)
                        {
                            filled = waterBalloonTool.BalloonsCarried;
                        }
                        filledColor = theme.Wet;
                        break;
                    case ToolType.Bucket:
                        filled = (bucketDumpTool != null && bucketDumpTool.CooldownRemaining <= 0.01f) ? 4 : 0;
                        filledColor = theme.Wet;
                        break;
                }
            }

            for (int p = 0; p < s.Pips.Length; p++)
            {
                Image pip = s.Pips[p];
                if (pip == null) continue;
                pip.enabled = unlocked;
                pip.color = p < filled ? filledColor : theme.Dust;
            }
        }

        private float GetCooldownNormalized(ToolType tool)
        {
            if (tuning == null)
            {
                return 0f;
            }

            switch (tool)
            {
                case ToolType.Pouch:
                    return pouchThrower != null ? Mathf.Clamp01(pouchThrower.CooldownRemaining / Mathf.Max(0.05f, tuning.PouchCooldown)) : 0f;
                case ToolType.WaterBalloon:
                    return waterBalloonTool != null ? Mathf.Clamp01(waterBalloonTool.CooldownRemaining / Mathf.Max(0.05f, tuning.BalloonCooldown)) : 0f;
                case ToolType.Bucket:
                    return bucketDumpTool != null ? Mathf.Clamp01(bucketDumpTool.CooldownRemaining / Mathf.Max(0.05f, tuning.BucketCooldown)) : 0f;
                default:
                    return 0f;
            }
        }
    }
}
