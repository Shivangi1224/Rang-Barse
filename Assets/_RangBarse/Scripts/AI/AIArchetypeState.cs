namespace RangBarse.AI
{
    /// <summary>
    /// Expanded state machine states for single-player festival AI participants.
    /// </summary>
    public enum ExpandedAIState
    {
        Celebrating = 0,
        Wandering = 1,
        Socializing = 2,
        Searching = 3,
        TrackingTarget = 4,
        PreparingAttack = 5,
        Attacking = 6,
        Escaping = 7,
        Refilling = 8,
        Hiding = 9,
        InvestigatingNoise = 10,
        Recovering = 11,
        MarkedOut = 12
    }

    /// <summary>
    /// Distinct opponent personality archetypes for Secret Colour War.
    /// </summary>
    public enum AIArchetype
    {
        AggressiveHunter = 0,
        StealthChaser = 1,
        BalloonSpecialist = 2,
        GulalTrickster = 3,
        DefensivePlayer = 4,
        Opportunist = 5
    }
}
