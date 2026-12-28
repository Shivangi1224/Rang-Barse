using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.AI
{
    /// <summary>
    /// High-level tactical decision selected by <see cref="AICombatBrain"/> for Secret Colour War.
    /// </summary>
    public enum TacticalIntent
    {
        Mingle = 0,
        PursueTarget = 1,
        EvadeHunter = 2,
        SelfDefenseFreeze = 3,
        HuntBounty = 4,
        WaitOutsideSafeZone = 5,
        PurgeDuel = 6
    }

    /// <summary>
    /// Modular tactical combat evaluator for AI bots in Secret Colour War.
    /// Works alongside the existing <see cref="BotBrain"/> without replacing Classic navigation or tool logic.
    /// </summary>
    public class AICombatBrain : MonoBehaviour
    {
        [SerializeField] private string botId = "Bot";
        [SerializeField] private MissionDirector missionDirector;
        [SerializeField] private TargetAssignmentSystem assignmentSystem;
        [SerializeField] private BountySystem bountySystem;
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private ColorStatusSystem statusSystem;
        [SerializeField] private float hunterDangerRadius = 6.5f;

        private TacticalIntent currentIntent = TacticalIntent.Mingle;

        public TacticalIntent CurrentIntent => currentIntent;

        /// <summary>
        /// Evaluates the best tactical intent given the bot's current position and threat context.
        /// </summary>
        public TacticalIntent EvaluateIntent(
            Vector3 myPosition,
            bool hasHunterNearby,
            float distanceToHunter,
            Vector3 targetPosition,
            bool hasTarget)
        {
            if (statusSystem != null && (!statusSystem.IsActive(botId) || statusSystem.IsFrozen(botId)))
            {
                currentIntent = TacticalIntent.Mingle;
                return currentIntent;
            }

            if (missionDirector != null && missionDirector.IsPurgeActive)
            {
                currentIntent = hasTarget ? TacticalIntent.PurgeDuel : TacticalIntent.Mingle;
                return currentIntent;
            }

            if (hasHunterNearby && distanceToHunter <= hunterDangerRadius)
            {
                currentIntent = distanceToHunter <= 3.5f
                    ? TacticalIntent.SelfDefenseFreeze
                    : TacticalIntent.EvadeHunter;
                return currentIntent;
            }

            if (bountySystem != null && bountySystem.IsBountyActive && !bountySystem.IsBountyTarget(botId))
            {
                currentIntent = TacticalIntent.HuntBounty;
                return currentIntent;
            }

            if (hasTarget)
            {
                if (safeZoneManager != null && safeZoneManager.IsPositionInSafeZone(targetPosition))
                {
                    currentIntent = TacticalIntent.WaitOutsideSafeZone;
                }
                else
                {
                    currentIntent = TacticalIntent.PursueTarget;
                }
                return currentIntent;
            }

            currentIntent = TacticalIntent.Mingle;
            return currentIntent;
        }

        /// <summary>Selects the preferred Classic tool matching the bot's active Secret Colour War weapon rule.</summary>
        public ToolType GetPreferredToolForRule(WeaponRuleType rule)
        {
            switch (rule)
            {
                case WeaponRuleType.WaterSprayBack:
                case WeaponRuleType.TheSniperRange:
                    return ToolType.Pichkari;
                case WeaponRuleType.WaterBalloonSplash:
                case WeaponRuleType.TheSplashZoneChaos:
                    return ToolType.WaterBalloon;
                default:
                    return ToolType.Pouch;
            }
        }
    }
}
