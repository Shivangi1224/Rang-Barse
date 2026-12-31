using RangBarse.Color;
using UnityEngine;

namespace RangBarse.AI
{
    /// <summary>
    /// All 11 distinct Holi Battlegrounds AI opponent personalities.
    /// </summary>
    public enum BattleAIPersonalityType
    {
        AggressiveSprayer = 0,
        BalloonSniper = 1,
        GulalSpecialist = 2,
        StealthHunter = 3,
        DefensiveCompetitor = 4,
        FastFlanker = 5,
        SmokeTactician = 6,
        WaterGunSpecialist = 7,
        OpportunisticHunter = 8,
        BalancedCompetitor = 9,
        EliteFinalChallenger = 10
    }

    /// <summary>
    /// High-level runtime states for <see cref="HoliBattleAI"/>.
    /// </summary>
    public enum BattleAIState
    {
        Search = 0,
        Chase = 1,
        Combat = 2,
        Dodge = 3,
        TakeCover = 4,
        Retreat = 5,
        Refill = 6,
        ReactToHit = 7,
        Eliminated = 8
    }

    /// <summary>
    /// Preferred offensive weapon category for an AI personality.
    /// </summary>
    public enum AIWeaponChoice
    {
        WaterStream = 0,
        WaterBalloon = 1,
        GulalPouch = 2,
        SmokeDeploy = 3
    }

    /// <summary>
    /// Immutable tactical configuration for one AI personality and difficulty tier.
    /// Ensures every opponent feels distinct while remaining strictly fair.
    /// </summary>
    public readonly struct BattleAIPersonalityProfile
    {
        public readonly BattleAIPersonalityType Personality;
        public readonly string DisplayTitle;
        public readonly AIWeaponChoice PrimaryWeapon;
        public readonly AIWeaponChoice SecondaryWeapon;
        public readonly float PreferredRange;
        public readonly float MinSafeRange;
        public readonly float DetectionRange;
        public readonly float SightHalfAngleDegrees;
        public readonly float ReactionTimeSeconds;
        public readonly float AimErrorDegrees;
        public readonly float AttackCooldownMultiplier;
        public readonly float RetreatSaturationThreshold;
        public readonly float CoverTendency;
        public readonly float DodgeChance;
        public readonly float FlankBias;
        public readonly float OpportunistBias;
        public readonly float MoveSpeedMultiplier;
        public readonly bool UsesSmokeTactics;

        public BattleAIPersonalityProfile(
            BattleAIPersonalityType personality,
            string displayTitle,
            AIWeaponChoice primaryWeapon,
            AIWeaponChoice secondaryWeapon,
            float preferredRange,
            float minSafeRange,
            float detectionRange,
            float sightHalfAngleDegrees,
            float reactionTimeSeconds,
            float aimErrorDegrees,
            float attackCooldownMultiplier,
            float retreatSaturationThreshold,
            float coverTendency,
            float dodgeChance,
            float flankBias,
            float opportunistBias,
            float moveSpeedMultiplier,
            bool usesSmokeTactics)
        {
            Personality = personality;
            DisplayTitle = displayTitle;
            PrimaryWeapon = primaryWeapon;
            SecondaryWeapon = secondaryWeapon;
            PreferredRange = preferredRange;
            MinSafeRange = minSafeRange;
            DetectionRange = detectionRange;
            SightHalfAngleDegrees = sightHalfAngleDegrees;
            ReactionTimeSeconds = reactionTimeSeconds;
            AimErrorDegrees = aimErrorDegrees;
            AttackCooldownMultiplier = attackCooldownMultiplier;
            RetreatSaturationThreshold = retreatSaturationThreshold;
            CoverTendency = coverTendency;
            DodgeChance = dodgeChance;
            FlankBias = flankBias;
            OpportunistBias = opportunistBias;
            MoveSpeedMultiplier = moveSpeedMultiplier;
            UsesSmokeTactics = usesSmokeTactics;
        }

        /// <summary>Returns the profile for the specified personality scaled by difficulty.</summary>
        public static BattleAIPersonalityProfile For(BattleAIPersonalityType type, AIDifficulty difficulty)
        {
            float reactMult = difficulty == AIDifficulty.Easy ? 1.45f : (difficulty == AIDifficulty.Hard ? 0.68f : 1.0f);
            float aimMult = difficulty == AIDifficulty.Easy ? 1.65f : (difficulty == AIDifficulty.Hard ? 0.62f : 1.0f);
            float detectMult = difficulty == AIDifficulty.Easy ? 0.82f : (difficulty == AIDifficulty.Hard ? 1.18f : 1.0f);
            float cdMult = difficulty == AIDifficulty.Easy ? 1.50f : (difficulty == AIDifficulty.Hard ? 0.85f : 1.12f);

            switch (type)
            {
                case BattleAIPersonalityType.AggressiveSprayer:
                    return new BattleAIPersonalityProfile(type, "Aggressive Sprayer", AIWeaponChoice.WaterStream, AIWeaponChoice.GulalPouch,
                        6.5f, 3.0f, 16f * detectMult, 68f, 0.55f * reactMult, 7.2f * aimMult, 0.92f * cdMult, 82f, 0.25f, 0.30f, 0.35f, 0.2f, 1.08f, false);
                case BattleAIPersonalityType.BalloonSniper:
                    return new BattleAIPersonalityProfile(type, "Balloon Sniper", AIWeaponChoice.WaterBalloon, AIWeaponChoice.WaterStream,
                        12.5f, 7.0f, 20f * detectMult, 58f, 0.72f * reactMult, 4.8f * aimMult, 1.15f * cdMult, 62f, 0.55f, 0.25f, 0.20f, 0.35f, 0.98f, false);
                case BattleAIPersonalityType.GulalSpecialist:
                    return new BattleAIPersonalityProfile(type, "Gulal Specialist", AIWeaponChoice.GulalPouch, AIWeaponChoice.WaterBalloon,
                        8.0f, 3.5f, 16f * detectMult, 65f, 0.60f * reactMult, 5.8f * aimMult, 0.95f * cdMult, 72f, 0.35f, 0.32f, 0.40f, 0.25f, 1.03f, false);
                case BattleAIPersonalityType.StealthHunter:
                    return new BattleAIPersonalityProfile(type, "Stealth Hunter", AIWeaponChoice.GulalPouch, AIWeaponChoice.WaterStream,
                        5.5f, 2.5f, 17f * detectMult, 72f, 0.58f * reactMult, 5.4f * aimMult, 1.05f * cdMult, 58f, 0.70f, 0.45f, 0.85f, 0.55f, 1.06f, true);
                case BattleAIPersonalityType.DefensiveCompetitor:
                    return new BattleAIPersonalityProfile(type, "Defensive Competitor", AIWeaponChoice.WaterStream, AIWeaponChoice.WaterBalloon,
                        10.5f, 6.0f, 15f * detectMult, 66f, 0.75f * reactMult, 6.5f * aimMult, 1.18f * cdMult, 48f, 0.85f, 0.42f, 0.30f, 0.15f, 0.95f, false);
                case BattleAIPersonalityType.FastFlanker:
                    return new BattleAIPersonalityProfile(type, "Fast Flanker", AIWeaponChoice.GulalPouch, AIWeaponChoice.WaterStream,
                        7.5f, 4.0f, 16f * detectMult, 68f, 0.52f * reactMult, 6.8f * aimMult, 1.02f * cdMult, 66f, 0.40f, 0.72f, 0.92f, 0.30f, 1.14f, false);
                case BattleAIPersonalityType.SmokeTactician:
                    return new BattleAIPersonalityProfile(type, "Smoke Tactician", AIWeaponChoice.SmokeDeploy, AIWeaponChoice.GulalPouch,
                        9.0f, 4.5f, 16f * detectMult, 64f, 0.68f * reactMult, 6.4f * aimMult, 1.10f * cdMult, 55f, 0.65f, 0.50f, 0.60f, 0.35f, 1.02f, true);
                case BattleAIPersonalityType.WaterGunSpecialist:
                    return new BattleAIPersonalityProfile(type, "Water Gun Specialist", AIWeaponChoice.WaterStream, AIWeaponChoice.WaterBalloon,
                        9.5f, 4.8f, 18f * detectMult, 62f, 0.60f * reactMult, 5.2f * aimMult, 0.98f * cdMult, 64f, 0.48f, 0.36f, 0.45f, 0.30f, 1.02f, false);
                case BattleAIPersonalityType.OpportunisticHunter:
                    return new BattleAIPersonalityProfile(type, "Opportunistic Hunter", AIWeaponChoice.WaterBalloon, AIWeaponChoice.GulalPouch,
                        8.8f, 4.5f, 18f * detectMult, 70f, 0.56f * reactMult, 5.9f * aimMult, 1.00f * cdMult, 60f, 0.52f, 0.40f, 0.55f, 0.95f, 1.04f, false);
                case BattleAIPersonalityType.BalancedCompetitor:
                    return new BattleAIPersonalityProfile(type, "Balanced Competitor", AIWeaponChoice.WaterStream, AIWeaponChoice.WaterBalloon,
                        9.0f, 4.5f, 16f * detectMult, 64f, 0.65f * reactMult, 6.2f * aimMult, 1.05f * cdMult, 65f, 0.50f, 0.38f, 0.50f, 0.40f, 1.00f, false);
                case BattleAIPersonalityType.EliteFinalChallenger:
                    return new BattleAIPersonalityProfile(type, "Elite Final Challenger", AIWeaponChoice.WaterStream, AIWeaponChoice.WaterBalloon,
                        8.2f, 4.0f, 19f * detectMult, 72f, 0.46f * reactMult, 4.5f * aimMult, 0.90f * cdMult, 70f, 0.62f, 0.58f, 0.68f, 0.72f, 1.06f, true);
                default:
                    return For(BattleAIPersonalityType.BalancedCompetitor, difficulty);
            }
        }
    }
}
