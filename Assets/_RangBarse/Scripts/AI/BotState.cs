namespace RangBarse.AI
{
    /// <summary>
    /// States in the shared <see cref="BotBrain"/> state machine.
    /// </summary>
    public enum BotState
    {
        Roam = 0,
        ChaseTarget = 1,
        DustSurface = 2,
        WakeCloth = 3,
        RefillAtWell = 4,
        BalconyBucket = 5,
        EvadeTelegraph = 6,
        Dance = 7
    }
}
