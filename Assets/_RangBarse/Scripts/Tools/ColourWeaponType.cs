namespace RangBarse.Tools
{
    /// <summary>
    /// Identifiers for the 16 Holi colour weapons &amp; tools (items 11–26).
    /// </summary>
    public enum ColourWeaponType
    {
        None = 0,
        WaterBalloonPumpFiller = 11,
        GulalCylinderExtinguisher = 12,
        GulalShotPyroBurst = 13,
        GulalPopperConfettiCannon = 14,
        GulalSprayBottle = 15,
        GulalGunAirBlaster = 16,
        GulalBombPod = 17,
        ReusableGulalBall = 18,
        ColorFogSmokeStick = 19,
        ColorSmokeBomb = 20,
        ColorFogGun = 21,
        LiquidColorSprayCan = 22,
        SnowFoamSprayCan = 23,
        HerbalGulalDryColor = 24,
        LiquidPasteColor = 25,
        UvNeonGlowBodyPaint = 26
    }

    /// <summary>
    /// Primary delivery archetype for each of the 16 colour weapons.
    /// </summary>
    public enum ColourDeliveryMode
    {
        BalloonFiller = 0,
        WidePowderCone = 1,
        DirectionalBurst = 2,
        ConfettiSpread = 3,
        CloseMist = 4,
        AirBlasterProjectile = 5,
        ThrowableCloudPod = 6,
        ReusableBall = 7,
        SmokeStickTrail = 8,
        ThrowableSmokeVolume = 9,
        DirectionalFogStream = 10,
        PreciseLiquidSpray = 11,
        SnowFoamCoat = 12,
        DryPowderHandful = 13,
        PasteHandApplication = 14,
        UvNeonPaint = 15
    }
}
