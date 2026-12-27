namespace RangBarse.Color
{
    /// <summary>
    /// Event payload raised whenever a body zone is painted or repainted.
    /// </summary>
    public readonly struct ZonePaintEvent
    {
        public readonly BodyZone Zone;
        public readonly RangColor Color;
        public readonly RangColor PreviousColor;
        public readonly string OwnerId;
        public readonly string PreviousOwnerId;
        public readonly bool WasRepaint;

        public ZonePaintEvent(
            BodyZone zone,
            RangColor color,
            RangColor previousColor,
            string ownerId,
            string previousOwnerId,
            bool wasRepaint)
        {
            Zone = zone;
            Color = color;
            PreviousColor = previousColor;
            OwnerId = ownerId;
            PreviousOwnerId = previousOwnerId;
            WasRepaint = wasRepaint;
        }
    }
}
