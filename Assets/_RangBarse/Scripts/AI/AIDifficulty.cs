namespace RangBarse.AI
{
    /// <summary>
    /// Difficulty levels controlling AI reaction time, aim accuracy, detection range,
    /// and tactical decision frequency.
    /// </summary>
    public enum AIDifficulty
    {
        Easy = 0,
        Normal = 1,
        Hard = 2
    }

    /// <summary>
    /// Tuned parameters derived from an <see cref="AIDifficulty"/> tier.
    /// </summary>
    public readonly struct AIDifficultyProfile
    {
        public readonly float ReactionDelaySeconds;
        public readonly float AimErrorDegrees;
        public readonly float DetectionRange;
        public readonly float TacticalAggression;

        public AIDifficultyProfile(
            float reactionDelaySeconds,
            float aimErrorDegrees,
            float detectionRange,
            float tacticalAggression)
        {
            ReactionDelaySeconds = reactionDelaySeconds;
            AimErrorDegrees = aimErrorDegrees;
            DetectionRange = detectionRange;
            TacticalAggression = tacticalAggression;
        }

        /// <summary>Returns the balanced tuning profile for the requested difficulty.</summary>
        public static AIDifficultyProfile ForDifficulty(AIDifficulty difficulty)
        {
            switch (difficulty)
            {
                case AIDifficulty.Easy:
                    return new AIDifficultyProfile(reactionDelaySeconds: 0.65f, aimErrorDegrees: 9.5f, detectionRange: 10.5f, tacticalAggression: 0.35f);
                case AIDifficulty.Hard:
                    return new AIDifficultyProfile(reactionDelaySeconds: 0.18f, aimErrorDegrees: 2.8f, detectionRange: 16.5f, tacticalAggression: 0.88f);
                default:
                    return new AIDifficultyProfile(reactionDelaySeconds: 0.36f, aimErrorDegrees: 5.5f, detectionRange: 13.5f, tacticalAggression: 0.62f);
            }
        }
    }
}
