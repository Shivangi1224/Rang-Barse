using RangBarse.Color;
using UnityEngine;

namespace RangBarse.AI
{
    /// <summary>
    /// Modular stealth evaluator helping AI bots position behind targets for The Whisper,
    /// avoid a target's forward sight cone, and compute rear ambush waypoints.
    /// </summary>
    public class AIStealthBrain : MonoBehaviour
    {
        [SerializeField, Range(15f, 120f)] private float targetSightHalfAngle = 55f;
        [SerializeField] private float targetSightRange = 14f;
        [SerializeField] private float rearApproachDistance = 2.4f;
        [SerializeField] private ColorImpactSystem impactSystem;

        /// <summary>
        /// Returns true if <paramref name="observerPosition"/> is within the target's forward sight cone.
        /// </summary>
        public bool IsInsideTargetSightCone(Vector3 observerPosition, Transform targetTransform)
        {
            if (targetTransform == null)
            {
                return false;
            }

            if (SmokeVisibilityVolume.IsLineOfSightObscured(targetTransform.position + Vector3.up * 1.2f, observerPosition + Vector3.up * 1.2f))
            {
                return false;
            }

            Vector3 toObserver = observerPosition - targetTransform.position;
            toObserver.y = 0f;
            float dist = toObserver.magnitude;
            float effectiveRange = targetSightRange;
            RangBarse.Tools.WearableEquipmentController wearables = observerPosition == Vector3.zero
                ? null
                : targetTransform.GetComponent<RangBarse.Tools.WearableEquipmentController>();
            if (wearables != null)
            {
                effectiveRange = wearables.GetEffectiveAiSightRange(targetSightRange);
            }

            if (dist > effectiveRange || dist < 0.01f)
            {
                return false;
            }

            Vector3 forward = targetTransform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            float angle = Vector3.Angle(forward.normalized, toObserver / dist);
            return angle <= targetSightHalfAngle;
        }

        /// <summary>
        /// Returns true when approaching from behind the target (valid for stealth rules).
        /// </summary>
        public bool IsStealthWindowOpen(Vector3 myPosition, Transform targetTransform)
        {
            if (targetTransform == null)
            {
                return false;
            }

            if (impactSystem != null)
            {
                return impactSystem.IsApproachFromBehind(myPosition, targetTransform);
            }

            return !IsInsideTargetSightCone(myPosition, targetTransform);
        }

        /// <summary>Computes a quiet approach point positioned behind the target's facing direction.</summary>
        public Vector3 GetRearApproachPoint(Transform targetTransform)
        {
            if (targetTransform == null)
            {
                return transform.position;
            }

            Vector3 behind = -targetTransform.forward;
            behind.y = 0f;
            if (behind.sqrMagnitude < 0.001f)
            {
                behind = Vector3.back;
            }

            return targetTransform.position + behind.normalized * rearApproachDistance;
        }
    }
}
