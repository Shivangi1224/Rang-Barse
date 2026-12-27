using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Event payload emitted when a dusty <see cref="PigmentLayer"/> is woken by wetness.
    /// </summary>
    public readonly struct PigmentWakeEvent
    {
        public readonly PigmentLayer Surface;
        public readonly RangColor Color;
        public readonly string OwnerId;
        public readonly float PreviousDustAmount;
        public readonly DripAnchor SourceAnchor;
        public readonly Vector3 WorldPosition;

        public PigmentWakeEvent(
            PigmentLayer surface,
            RangColor color,
            string ownerId,
            float previousDustAmount,
            DripAnchor sourceAnchor,
            Vector3 worldPosition)
        {
            Surface = surface;
            Color = color;
            OwnerId = ownerId ?? string.Empty;
            PreviousDustAmount = previousDustAmount;
            SourceAnchor = sourceAnchor;
            WorldPosition = worldPosition;
        }
    }
}
