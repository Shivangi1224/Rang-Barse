using System;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// High-level delivery category governing how a colour attack accumulates saturation
    /// and renders coverage on a struck character.
    /// </summary>
    public enum ColorHitCategory
    {
        WaterStream = 0,
        WaterBalloon = 1,
        GulalPowder = 2,
        ColourBomb = 3,
        SnowFoam = 4,
        SmokeScreen = 5,
        LiquidPaste = 6,
        UvNeonPaint = 7,
        BucketSplash = 8
    }

    /// <summary>
    /// Reason a colour hit request was rejected or produced zero saturation.
    /// </summary>
    public enum ColorHitRejectReason
    {
        None = 0,
        NullTarget = 1,
        AlreadyEliminated = 2,
        SelfHitFiltered = 3,
        FriendlyFiltered = 4,
        CooldownActive = 5,
        BlockedWaterOnFace = 6,
        ZeroSaturationSmoke = 7
    }

    /// <summary>
    /// Data-driven saturation profile for a single weapon or colour item.
    /// </summary>
    [Serializable]
    public readonly struct WeaponSaturationProfile
    {
        public readonly ColorHitCategory Category;
        public readonly float SaturationAmount;
        public readonly float CooldownSeconds;
        public readonly bool IsWaterBased;
        public readonly bool IsTemporaryFoam;
        public readonly float FoamDurationSeconds;
        public readonly bool DisruptsVisibility;

        public WeaponSaturationProfile(
            ColorHitCategory category,
            float saturationAmount,
            float cooldownSeconds,
            bool isWaterBased,
            bool isTemporaryFoam = false,
            float foamDurationSeconds = 0f,
            bool disruptsVisibility = false)
        {
            Category = category;
            SaturationAmount = Mathf.Max(0f, saturationAmount);
            CooldownSeconds = Mathf.Max(0f, cooldownSeconds);
            IsWaterBased = isWaterBased;
            IsTemporaryFoam = isTemporaryFoam;
            FoamDurationSeconds = Mathf.Max(0f, foamDurationSeconds);
            DisruptsVisibility = disruptsVisibility;
        }
    }

    /// <summary>
    /// Immutable payload passed into <see cref="ColorHitResolver"/> for every weapon hit.
    /// </summary>
    public readonly struct ColorHitRequest
    {
        public readonly string AttackerId;
        public readonly RangColor AttackerColor;
        public readonly ColorBody TargetBody;
        public readonly Vector3 WorldHitPoint;
        public readonly string WeaponId;
        public readonly WeaponSaturationProfile Profile;
        public readonly float TravelMetres;
        public readonly float ScaleMultiplier;
        public readonly int AttackerTeamId;

        public ColorHitRequest(
            string attackerId,
            RangColor attackerColor,
            ColorBody targetBody,
            Vector3 worldHitPoint,
            string weaponId,
            WeaponSaturationProfile profile,
            float travelMetres = 0f,
            float scaleMultiplier = 1f,
            int attackerTeamId = -1)
        {
            AttackerId = attackerId ?? string.Empty;
            AttackerColor = attackerColor;
            TargetBody = targetBody;
            WorldHitPoint = worldHitPoint;
            WeaponId = weaponId ?? string.Empty;
            Profile = profile;
            TravelMetres = Mathf.Max(0f, travelMetres);
            ScaleMultiplier = Mathf.Max(0f, scaleMultiplier);
            AttackerTeamId = attackerTeamId;
        }
    }

    /// <summary>
    /// Result returned by <see cref="ColorHitResolver"/> after resolving a hit.
    /// </summary>
    public readonly struct ColorHitResult
    {
        public readonly bool WasApplied;
        public readonly ColorHitRejectReason RejectReason;
        public readonly string AttackerId;
        public readonly string TargetId;
        public readonly string WeaponId;
        public readonly BodyZone HitZone;
        public readonly RangColor Color;
        public readonly ColorHitCategory Category;
        public readonly float AppliedSaturation;
        public readonly float NewSaturation;
        public readonly float MaxSaturation;
        public readonly bool TriggeredElimination;
        public readonly Vector3 WorldHitPoint;

        public ColorHitResult(
            bool wasApplied,
            ColorHitRejectReason rejectReason,
            string attackerId,
            string targetId,
            string weaponId,
            BodyZone hitZone,
            RangColor color,
            ColorHitCategory category,
            float appliedSaturation,
            float newSaturation,
            float maxSaturation,
            bool triggeredElimination,
            Vector3 worldHitPoint)
        {
            WasApplied = wasApplied;
            RejectReason = rejectReason;
            AttackerId = attackerId ?? string.Empty;
            TargetId = targetId ?? string.Empty;
            WeaponId = weaponId ?? string.Empty;
            HitZone = hitZone;
            Color = color;
            Category = category;
            AppliedSaturation = appliedSaturation;
            NewSaturation = newSaturation;
            MaxSaturation = maxSaturation;
            TriggeredElimination = triggeredElimination;
            WorldHitPoint = worldHitPoint;
        }
    }

    /// <summary>
    /// Authoritative data table providing distinct saturation values, cooldowns, and hit
    /// behaviours for every water weapon (1–10), colour weapon (11–26), and classic tool.
    /// </summary>
    public static class WeaponSaturationTable
    {
        /// <summary>Returns the saturation profile for one of the 10 modular water weapons.</summary>
        public static WeaponSaturationProfile ForWaterWeapon(WaterWeaponType type)
        {
            switch (type)
            {
                case WaterWeaponType.SyringePichkari:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 11f, 0.25f, true);
                case WaterWeaponType.PumpActionWaterGun:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 14f, 0.28f, true);
                case WaterWeaponType.PressureTankWaterGun:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 7f, 0.14f, true);
                case WaterWeaponType.BackpackTankPichkari:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 6f, 0.12f, true);
                case WaterWeaponType.ElectricMotorizedGun:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 5.5f, 0.10f, true);
                case WaterWeaponType.MetalBrassPichkari:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 18f, 0.40f, true);
                case WaterWeaponType.CharacterNoveltyPichkari:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 4.5f, 0.18f, true);
                case WaterWeaponType.WaterBalloons:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterBalloon, 24f, 0.35f, true);
                case WaterWeaponType.QuickFillBalloonBunch:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterBalloon, 15f, 0.22f, true);
                case WaterWeaponType.WaterBalloonSlingshot:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterBalloon, 30f, 0.45f, true);
                default:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 8f, 0.20f, true);
            }
        }

        /// <summary>Returns the saturation profile for one of the 16 Holi colour weapons (11–26).</summary>
        public static WeaponSaturationProfile ForColourWeapon(ColourWeaponType type)
        {
            switch (type)
            {
                case ColourWeaponType.WaterBalloonPumpFiller:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 0f, 0.50f, true);
                case ColourWeaponType.GulalCylinderExtinguisher:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 17f, 0.32f, false);
                case ColourWeaponType.GulalShotPyroBurst:
                    return new WeaponSaturationProfile(ColorHitCategory.ColourBomb, 26f, 0.45f, false);
                case ColourWeaponType.GulalPopperConfettiCannon:
                    return new WeaponSaturationProfile(ColorHitCategory.ColourBomb, 21f, 0.40f, false);
                case ColourWeaponType.GulalSprayBottle:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 9f, 0.20f, false);
                case ColourWeaponType.GulalGunAirBlaster:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 16f, 0.28f, false);
                case ColourWeaponType.GulalBombPod:
                    return new WeaponSaturationProfile(ColorHitCategory.ColourBomb, 28f, 0.50f, false, false, 0f, true);
                case ColourWeaponType.ReusableGulalBall:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 20f, 0.35f, false);
                case ColourWeaponType.ColorFogSmokeStick:
                    return new WeaponSaturationProfile(ColorHitCategory.SmokeScreen, 0f, 0.40f, false, false, 0f, true);
                case ColourWeaponType.ColorSmokeBomb:
                    return new WeaponSaturationProfile(ColorHitCategory.SmokeScreen, 2f, 0.80f, false, false, 0f, true);
                case ColourWeaponType.ColorFogGun:
                    return new WeaponSaturationProfile(ColorHitCategory.SmokeScreen, 1.5f, 0.45f, false, false, 0f, true);
                case ColourWeaponType.LiquidColorSprayCan:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 10f, 0.18f, true);
                case ColourWeaponType.SnowFoamSprayCan:
                    return new WeaponSaturationProfile(ColorHitCategory.SnowFoam, 6f, 0.22f, false, true, 5.5f, false);
                case ColourWeaponType.HerbalGulalDryColor:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 13f, 0.26f, false);
                case ColourWeaponType.LiquidPasteColor:
                    return new WeaponSaturationProfile(ColorHitCategory.LiquidPaste, 22f, 0.42f, false);
                case ColourWeaponType.UvNeonGlowBodyPaint:
                    return new WeaponSaturationProfile(ColorHitCategory.UvNeonPaint, 15f, 0.30f, false);
                default:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 12f, 0.25f, false);
            }
        }

        /// <summary>Returns the saturation profile for a Classic tool slot.</summary>
        public static WeaponSaturationProfile ForTool(ToolType tool)
        {
            switch (tool)
            {
                case ToolType.Pouch:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 13f, 0.25f, false);
                case ToolType.Pichkari:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterStream, 8f, 0.15f, true);
                case ToolType.WaterBalloon:
                    return new WeaponSaturationProfile(ColorHitCategory.WaterBalloon, 24f, 0.35f, true);
                case ToolType.Bucket:
                    return new WeaponSaturationProfile(ColorHitCategory.BucketSplash, 34f, 0.60f, true);
                default:
                    return new WeaponSaturationProfile(ColorHitCategory.GulalPowder, 12f, 0.25f, false);
            }
        }
    }
}
