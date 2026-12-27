using System;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Trigger zone around the courtyard well that refills the player's pichkari tank
    /// and carried water balloons in <see cref="GameTuning.WellRefillDuration"/> seconds.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WellRefillZone : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;

        private PichkariTool insidePichkari;
        private WaterBalloonTool insideBalloons;
        private float refillElapsed;
        private bool isRefilling;

        /// <summary>Raised while standing in the well with normalized refill progress (0..1).</summary>
        public event Action<float> OnRefillProgress;

        /// <summary>Raised when tank and balloons finish refilling to full.</summary>
        public event Action OnRefillCompleted;

        public bool IsRefilling => isRefilling;
        public float RefillProgress => RefillDuration > 0.001f ? Mathf.Clamp01(refillElapsed / RefillDuration) : 0f;
        private float RefillDuration => tuning != null ? tuning.WellRefillDuration : 2.0f;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PichkariTool pichkari = other.GetComponentInParent<PichkariTool>();
            WaterBalloonTool balloons = other.GetComponentInParent<WaterBalloonTool>();

            if (pichkari == null && balloons == null)
            {
                return;
            }

            insidePichkari = pichkari;
            insideBalloons = balloons;
            refillElapsed = 0f;
            isRefilling = NeedsRefill();
        }

        private void OnTriggerExit(Collider other)
        {
            if (insidePichkari != null && other.GetComponentInParent<PichkariTool>() == insidePichkari)
            {
                insidePichkari = null;
                insideBalloons = null;
                refillElapsed = 0f;
                isRefilling = false;
            }
        }

        private void Update()
        {
            if (insidePichkari == null && insideBalloons == null)
            {
                return;
            }

            if (!NeedsRefill())
            {
                isRefilling = false;
                refillElapsed = 0f;
                return;
            }

            isRefilling = true;
            float dt = Time.deltaTime;
            float duration = Mathf.Max(0.1f, RefillDuration);
            refillElapsed += dt;

            if (insidePichkari != null)
            {
                float rate = insidePichkari.TankCapacity / duration;
                insidePichkari.Refill(rate * dt);
            }

            float progress = Mathf.Clamp01(refillElapsed / duration);
            OnRefillProgress?.Invoke(progress);

            if (refillElapsed >= duration)
            {
                if (insidePichkari != null)
                {
                    insidePichkari.RefillFull();
                }

                if (insideBalloons != null)
                {
                    insideBalloons.RefillFull();
                }

                refillElapsed = 0f;
                isRefilling = false;
                OnRefillCompleted?.Invoke();
            }
        }

        private bool NeedsRefill()
        {
            bool tankLow = insidePichkari != null && insidePichkari.TankRemaining < insidePichkari.TankCapacity - 0.001f;
            bool balloonsLow = insideBalloons != null && insideBalloons.BalloonsCarried < insideBalloons.MaxBalloons;
            return tankLow || balloonsLow;
        }
    }
}
