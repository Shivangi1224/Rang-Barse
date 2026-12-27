namespace RangBarse.Core
{
    /// <summary>
    /// Categories of scoring events evaluated by <see cref="ScoreRules"/>.
    /// </summary>
    public enum HitKind
    {
        DirectHit = 0,
        DripHit = 1,
        BurstHit = 2,
        SurfaceColored = 3,
        DustWoken = 4,
        Forgiveness = 5
    }

    /// <summary>
    /// Immutable scoring input carrying attacker, waker, target, body zone,
    /// drip surfaces crossed, travel metres, grouping event id, and timestamp.
    /// </summary>
    public readonly struct HitEvent
    {
        public readonly HitKind Kind;
        public readonly string AttackerId;
        public readonly string WakerId;
        public readonly string TargetId;
        public readonly string ZoneId;
        public readonly int SurfacesCrossed;
        public readonly float TravelMetres;
        public readonly int SourceEventId;
        public readonly double TimeSeconds;

        public HitEvent(
            HitKind kind,
            string attackerId,
            string wakerId,
            string targetId,
            string zoneId,
            int surfacesCrossed,
            float travelMetres,
            int sourceEventId,
            double timeSeconds)
        {
            Kind = kind;
            AttackerId = attackerId ?? string.Empty;
            WakerId = wakerId ?? string.Empty;
            TargetId = targetId ?? string.Empty;
            ZoneId = zoneId ?? string.Empty;
            SurfacesCrossed = surfacesCrossed < 0 ? 0 : surfacesCrossed;
            TravelMetres = travelMetres < 0f ? 0f : travelMetres;
            SourceEventId = sourceEventId;
            TimeSeconds = timeSeconds;
        }
    }
}
