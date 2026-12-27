using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Common contract for any surface or character that can receive pigment (dust or paint)
    /// or be wetted by water tools.
    /// </summary>
    public interface IPigmentTarget
    {
        /// <summary>
        /// Applies dry dust (when <paramref name="dustAmount"/> &gt; 0) or direct paint at a world hit point.
        /// </summary>
        void ApplyPigment(Vector3 worldHitPoint, float dustAmount, RangColor color, string ownerId);

        /// <summary>
        /// Applies wetness to the target. Returns true if a dusty surface woke into a drip.
        /// </summary>
        bool ApplyWet(float amount);
    }
}
