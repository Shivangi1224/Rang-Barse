namespace RangBarse.Tools
{
    /// <summary>
    /// Identifiers for the 10 distinct modular water weapons in Rang Barse.
    /// </summary>
    public enum WaterWeaponType
    {
        None = 0,
        SyringePichkari = 1,
        PumpActionWaterGun = 2,
        PressureTankWaterGun = 3,
        BackpackTankPichkari = 4,
        ElectricMotorizedGun = 5,
        MetalBrassPichkari = 6,
        CharacterNoveltyPichkari = 7,
        WaterBalloons = 8,
        QuickFillBalloonBunch = 9,
        WaterBalloonSlingshot = 10
    }

    /// <summary>
    /// Delivery archetype used by a <see cref="WeaponDefinition"/>.
    /// </summary>
    public enum WeaponFireMode
    {
        RaycastBurst = 0,
        ContinuousStream = 1,
        AutoPulse = 2,
        ChargeReleaseStream = 3,
        MultiStreamPattern = 4,
        PhysicsBalloon = 5,
        RapidBalloonBunch = 6,
        ChargedBalloonLauncher = 7
    }
}
