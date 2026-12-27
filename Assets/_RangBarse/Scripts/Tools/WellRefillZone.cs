using System;
using System.Collections.Generic;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Trigger zone around the courtyard well that refills any player or bot inside
    /// (pichkari tank and carried water balloons) in <see cref="GameTuning.WellRefillDuration"/> seconds.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WellRefillZone : MonoBehaviour
    {
        private struct Visitor
        {
            public Transform Root;
            public PichkariTool Pichkari;
            public WaterBalloonTool Balloons;
            public float Elapsed;
        }

        [SerializeField] private GameTuning tuning;

        private readonly List<Visitor> visitors = new List<Visitor>(6);

        /// <summary>Raised while a visitor is refilling with normalized progress (0..1).</summary>
        public event Action<float> OnRefillProgress;

        /// <summary>Raised when a visitor finishes refilling to full.</summary>
        public event Action OnRefillCompleted;

        public bool IsRefilling => visitors.Count > 0;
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

            Transform root = pichkari != null ? pichkari.transform : balloons.transform;
            for (int i = 0; i < visitors.Count; i++)
            {
                if (visitors[i].Root == root)
                {
                    return;
                }
            }

            visitors.Add(new Visitor
            {
                Root = root,
                Pichkari = pichkari,
                Balloons = balloons,
                Elapsed = 0f
            });
        }

        private void OnTriggerExit(Collider other)
        {
            PichkariTool pichkari = other.GetComponentInParent<PichkariTool>();
            WaterBalloonTool balloons = other.GetComponentInParent<WaterBalloonTool>();
            Transform root = pichkari != null ? pichkari.transform : (balloons != null ? balloons.transform : null);
            if (root == null)
            {
                return;
            }

            for (int i = visitors.Count - 1; i >= 0; i--)
            {
                if (visitors[i].Root == root)
                {
                    visitors.RemoveAt(i);
                }
            }
        }

        private void Update()
        {
            if (visitors.Count == 0)
            {
                return;
            }

            float dt = Time.deltaTime;
            float duration = Mathf.Max(0.1f, RefillDuration);

            for (int i = visitors.Count - 1; i >= 0; i--)
            {
                Visitor v = visitors[i];
                if (v.Root == null)
                {
                    visitors.RemoveAt(i);
                    continue;
                }

                if (!NeedsRefill(v))
                {
                    v.Elapsed = 0f;
                    visitors[i] = v;
                    continue;
                }

                v.Elapsed += dt;

                if (v.Pichkari != null)
                {
                    v.Pichkari.Refill((v.Pichkari.TankCapacity / duration) * dt);
                }

                OnRefillProgress?.Invoke(Mathf.Clamp01(v.Elapsed / duration));

                if (v.Elapsed >= duration)
                {
                    if (v.Pichkari != null)
                    {
                        v.Pichkari.RefillFull();
                    }

                    if (v.Balloons != null)
                    {
                        v.Balloons.RefillFull();
                    }

                    v.Elapsed = 0f;
                    OnRefillCompleted?.Invoke();
                }

                visitors[i] = v;
            }
        }

        private static bool NeedsRefill(Visitor v)
        {
            bool tankLow = v.Pichkari != null && v.Pichkari.TankRemaining < v.Pichkari.TankCapacity - 0.001f;
            bool balloonsLow = v.Balloons != null && v.Balloons.BalloonsCarried < v.Balloons.MaxBalloons;
            return tankLow || balloonsLow;
        }
    }
}
