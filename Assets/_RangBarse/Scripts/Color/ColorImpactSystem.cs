using System;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Normalized metadata describing a colour impact against a body zone or courtyard surface.
    /// </summary>
    public readonly struct ColorImpactData
    {
        public readonly string AttackerId;
        public readonly string TargetId;
        public readonly Vector3 SourcePosition;
        public readonly Vector3 ImpactPoint;
        public readonly BodyZone HitZone;
        public readonly RangColor Color;
        public readonly bool IsWaterBased;
        public readonly bool IsFromBehind;
        public readonly float TravelMetres;

        public ColorImpactData(
            string attackerId,
            string targetId,
            Vector3 sourcePosition,
            Vector3 impactPoint,
            BodyZone hitZone,
            RangColor color,
            bool isWaterBased,
            bool isFromBehind,
            float travelMetres)
        {
            AttackerId = attackerId ?? string.Empty;
            TargetId = targetId ?? string.Empty;
            SourcePosition = sourcePosition;
            ImpactPoint = impactPoint;
            HitZone = hitZone;
            Color = color;
            IsWaterBased = isWaterBased;
            IsFromBehind = isFromBehind;
            TravelMetres = travelMetres < 0f ? 0f : travelMetres;
        }
    }

    /// <summary>
    /// Bridges colour painting on <see cref="ColorBody"/> with directional stealth checks,
    /// distance calculations, and No-Face-Spray inspection for Secret Colour War.
    /// </summary>
    public class ColorImpactSystem : MonoBehaviour
    {
        [SerializeField, Range(0f, 180f)] private float behindConeDegrees = 70f;

        /// <summary>Raised whenever a character impact is processed.</summary>
        public event Action<ColorImpactData> OnCharacterImpact;

        /// <summary>
        /// Evaluates whether an impact originated from behind <paramref name="targetTransform"/>.
        /// </summary>
        public bool IsApproachFromBehind(Vector3 sourcePosition, Transform targetTransform)
        {
            if (targetTransform == null)
            {
                return false;
            }

            Vector3 toAttacker = sourcePosition - targetTransform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            Vector3 targetBack = -targetTransform.forward;
            targetBack.y = 0f;
            if (targetBack.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            float angle = Vector3.Angle(targetBack.normalized, toAttacker.normalized);
            return angle <= behindConeDegrees;
        }

        /// <summary>
        /// Computes impact metadata and applies pigment to <paramref name="targetBody"/>
        /// while broadcasting <see cref="OnCharacterImpact"/> for scoring and mission rules.
        /// </summary>
        public ColorImpactData ApplyBodyImpact(
            string attackerId,
            ColorBody targetBody,
            Vector3 sourcePosition,
            Vector3 worldImpactPoint,
            RangColor color,
            bool isWaterBased,
            bool paintBody = true)
        {
            if (targetBody == null)
            {
                return default;
            }

            Vector3 localHit = targetBody.transform.InverseTransformPoint(worldImpactPoint);
            BodyZone zone = ColorBody.SelectZone(localHit);
            bool fromBehind = IsApproachFromBehind(sourcePosition, targetBody.transform);
            float distance = Vector3.Distance(sourcePosition, worldImpactPoint);

            if (paintBody)
            {
                targetBody.PaintZone(zone, color, attackerId);
            }

            ColorImpactData data = new ColorImpactData(
                attackerId,
                targetBody.CharacterId,
                sourcePosition,
                worldImpactPoint,
                zone,
                color,
                isWaterBased,
                fromBehind,
                distance);

            OnCharacterImpact?.Invoke(data);
            return data;
        }
    }
}
