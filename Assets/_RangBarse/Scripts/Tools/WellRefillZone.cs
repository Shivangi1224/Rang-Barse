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
            public WaterWeaponBehavior WaterWeapons;
            public float Elapsed;
        }

        [SerializeField] private GameTuning tuning;

        private static readonly List<WellRefillZone> ActiveZones = new List<WellRefillZone>(6);

        private readonly List<Visitor> visitors = new List<Visitor>(6);

        /// <summary>True if the specified character root is inside or right beside any active refill zone.</summary>
        public static bool IsCharacterInAnyZone(GameObject character)
        {
            if (character == null) return false;
            Vector3 pos = character.transform.position;
            for (int z = 0; z < ActiveZones.Count; z++)
            {
                WellRefillZone zone = ActiveZones[z];
                if (zone == null) continue;
                for (int i = 0; i < zone.visitors.Count; i++)
                {
                    if (zone.visitors[i].Root != null && zone.visitors[i].Root.gameObject == character)
                    {
                        return true;
                    }
                }

                // Direct distance fallback so standing on the rim / spawning inside never misses OnTriggerEnter.
                float radius = 4.2f;
                SphereCollider sc = zone.GetComponent<SphereCollider>();
                if (sc != null) radius = Mathf.Max(3.6f, sc.radius + 0.9f);
                Vector3 diff = pos - zone.transform.position;
                diff.y = 0f;
                if (diff.sqrMagnitude <= radius * radius)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Instantly refills ALL water AND colour/gulal weapons if inside any blue refill station.</summary>
        public static bool TryInstantRefillFor(GameObject character)
        {
            if (!IsCharacterInAnyZone(character))
            {
                return false;
            }

            PichkariTool pichkari = character.GetComponent<PichkariTool>();
            if (pichkari != null) pichkari.RefillFull();

            WaterBalloonTool balloons = character.GetComponent<WaterBalloonTool>();
            if (balloons != null) balloons.RefillFull();

            WaterWeaponBehavior water = character.GetComponent<WaterWeaponBehavior>();
            if (water != null) water.ResetAllWeapons();

            ColourWeaponController colour = character.GetComponent<ColourWeaponController>();
            if (colour != null) colour.ResetAll();

            return true;
        }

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

            // Ensure unmistakable glowing blue ring, vertical beam, and floating label exist on every well.
            if (GetComponent<RefillStationVisual>() == null)
            {
                gameObject.AddComponent<RefillStationVisual>();
            }
        }

        private void OnEnable()
        {
            if (!ActiveZones.Contains(this))
            {
                ActiveZones.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveZones.Remove(this);
        }

        private void OnTriggerEnter(Collider other)
        {
            PichkariTool pichkari = other.GetComponentInParent<PichkariTool>();
            WaterBalloonTool balloons = other.GetComponentInParent<WaterBalloonTool>();
            WaterWeaponBehavior waterWeapons = other.GetComponentInParent<WaterWeaponBehavior>();
            if (pichkari == null && balloons == null && waterWeapons == null)
            {
                return;
            }

            Transform root = pichkari != null
                ? pichkari.transform
                : (balloons != null ? balloons.transform : waterWeapons.transform);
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
                WaterWeapons = waterWeapons,
                Elapsed = 0f
            });
        }

        private void OnTriggerExit(Collider other)
        {
            PichkariTool pichkari = other.GetComponentInParent<PichkariTool>();
            WaterBalloonTool balloons = other.GetComponentInParent<WaterBalloonTool>();
            WaterWeaponBehavior waterWeapons = other.GetComponentInParent<WaterWeaponBehavior>();
            Transform root = pichkari != null
                ? pichkari.transform
                : (balloons != null ? balloons.transform : (waterWeapons != null ? waterWeapons.transform : null));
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

                // Player refills deliberately by pressing R (no contradictory passive auto-refill!).
                // AI competitors still refill automatically when they navigate inside a well.
                if (v.Root.GetComponent<RangBarse.Player.ThirdPersonMotor>() != null)
                {
                    visitors[i] = v;
                    continue;
                }

                v.Elapsed += dt;

                if (v.Pichkari != null)
                {
                    v.Pichkari.Refill((v.Pichkari.TankCapacity / duration) * dt);
                }

                if (v.WaterWeapons != null)
                {
                    v.WaterWeapons.RefillCurrent(dt / duration);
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

                    if (v.WaterWeapons != null)
                    {
                        v.WaterWeapons.RefillCurrent(1f);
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
            bool activeWeaponLow = v.WaterWeapons != null && v.WaterWeapons.ActiveState != null &&
                (v.WaterWeapons.ActiveState.WaterNormalized < 0.999f || v.WaterWeapons.ActiveState.PressureNormalized < 0.999f);
            return tankLow || balloonsLow || activeWeaponLow;
        }
    }
}
