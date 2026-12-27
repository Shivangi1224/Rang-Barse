using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Computes path length, surfacesCrossed, and segment durations for a drip chain,
    /// guaranteeing that the landing telegraph appears at least <c>minTelegraphLeadTime</c>
    /// seconds before arrival by lengthening the first segment if needed.
    /// </summary>
    public static class DripPath
    {
        private const float MinSegmentDuration = 0.05f;

        /// <summary>
        /// Fills <paramref name="segmentDurations"/> with one duration per segment between consecutive
        /// positions in <paramref name="positions"/> and returns total path length and total duration.
        /// </summary>
        public static void ComputeTiming(
            IReadOnlyList<Vector3> positions,
            float floorHeight,
            float secondsPerFloor,
            float speedMultiplier,
            float minTelegraphLeadTime,
            List<float> segmentDurations,
            out float totalPathLength,
            out float totalDuration)
        {
            segmentDurations.Clear();
            totalPathLength = 0f;
            totalDuration = 0f;

            if (positions == null || positions.Count < 2)
            {
                return;
            }

            float safeFloor = Mathf.Max(0.5f, floorHeight);
            float safeSpeed = Mathf.Max(0.1f, speedMultiplier);
            float secondsPerMeter = (Mathf.Max(0.05f, secondsPerFloor) / safeFloor) / safeSpeed;

            for (int i = 0; i < positions.Count - 1; i++)
            {
                float segLength = Vector3.Distance(positions[i], positions[i + 1]);
                totalPathLength += segLength;
                float segDuration = Mathf.Max(MinSegmentDuration, segLength * secondsPerMeter);
                segmentDurations.Add(segDuration);
                totalDuration += segDuration;
            }

            // Guarantee the ground telegraph is visible at least minTelegraphLeadTime before arrival.
            if (totalDuration < minTelegraphLeadTime && segmentDurations.Count > 0)
            {
                float extra = minTelegraphLeadTime - totalDuration;
                segmentDurations[0] += extra;
                totalDuration += extra;
            }
        }

        /// <summary>
        /// Counts how many anchors are crossed in a chain, including the source anchor.
        /// </summary>
        public static int CountSurfacesCrossed(IReadOnlyList<DripAnchor> chain)
        {
            return chain != null ? chain.Count : 0;
        }
    }
}
