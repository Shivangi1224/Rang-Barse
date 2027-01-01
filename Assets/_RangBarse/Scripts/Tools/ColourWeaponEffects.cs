using System.Collections.Generic;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pooled VFX and spatial impact helper for Weapons 11–26:
    /// manages pooled <see cref="SmokeVisibilityVolume"/> clouds, pooled <see cref="ReusableGulalBall"/>
    /// instances, and zero-alloc area/cone pigment application integrating with <see cref="IPigmentTarget"/>.
    /// </summary>
    public class ColourWeaponEffects : MonoBehaviour
    {
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private Material sharedUrpMaterial;
        [SerializeField] private int smokePoolSize = 8;

        private readonly List<SmokeVisibilityVolume> smokePool = new List<SmokeVisibilityVolume>(8);
        private readonly Collider[] overlapScratch = new Collider[24];
        private readonly HashSet<ColorBody> visitedBodies = new HashSet<ColorBody>();
        private ReusableGulalBall reusableBall;

        /// <summary>Wires existing puff pool and URP material reference.</summary>
        public void Configure(PuffPool puffs, Material urpMat)
        {
            puffPool = puffs;
            sharedUrpMaterial = urpMat;
        }

        /// <summary>Spawns a pooled puff burst at <paramref name="worldPos"/>.</summary>
        public void SpawnPuff(Vector3 worldPos, UnityEngine.Color color, float scale = 0.65f)
        {
            if (puffPool != null)
            {
                puffPool.Spawn(worldPos, color, scale);
            }
        }

        /// <summary>Activates a pooled coloured smoke/fog volume that blocks AI sightlines.</summary>
        public SmokeVisibilityVolume SpawnSmokeVolume(Vector3 worldPos, float radius, float durationSeconds, UnityEngine.Color color)
        {
            SmokeVisibilityVolume vol = GetOrCreateSmokeVolume();
            vol.Activate(worldPos, radius, durationSeconds, color, sharedUrpMaterial);
            return vol;
        }

        /// <summary>Returns the reusable gulal ball instance (creating once if absent).</summary>
        public ReusableGulalBall GetOrCreateReusableBall()
        {
            if (reusableBall == null)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "ReusableGulalBall_Instance";
                go.transform.localScale = Vector3.one * 0.24f;
                reusableBall = go.AddComponent<ReusableGulalBall>();
                go.SetActive(false);
            }
            return reusableBall;
        }

        /// <summary>
        /// Applies pigment and optional saturation through <see cref="ColorHitResolver"/>
        /// to all character <see cref="ColorBody"/> targets within a radius or forward cone.
        /// Environmental surfaces do not score or emit saturation hits.
        /// Returns the number of characters affected.
        /// </summary>
        public int ApplyAreaPigment(
            Vector3 origin,
            Vector3 forward,
            float radius,
            float coneHalfAngleDeg,
            float dustAmount,
            float wetnessAmount,
            RangColor color,
            string ownerId,
            LayerMask mask,
            string weaponId = "colour_weapon",
            WeaponSaturationProfile? profileOverride = null)
        {
            int hits = Physics.OverlapSphereNonAlloc(origin, radius, overlapScratch, mask, QueryTriggerInteraction.Ignore);
            int affected = 0;
            float cosLimit = Mathf.Cos(coneHalfAngleDeg * Mathf.Deg2Rad);
            visitedBodies.Clear();

            WeaponSaturationProfile profile = profileOverride ?? new WeaponSaturationProfile(
                wetnessAmount > 0f ? ColorHitCategory.WaterStream : ColorHitCategory.GulalPowder,
                Mathf.Max(6f, dustAmount * 36f),
                0.28f,
                wetnessAmount > 0f);

            for (int i = 0; i < hits; i++)
            {
                Collider col = overlapScratch[i];
                if (col == null) continue;

                Vector3 hitPoint = col.ClosestPoint(origin);
                if (coneHalfAngleDeg < 179f)
                {
                    Vector3 dir = hitPoint - origin;
                    if (dir.sqrMagnitude > 0.001f && Vector3.Dot(forward.normalized, dir.normalized) < cosLimit)
                    {
                        continue;
                    }
                }

                ColorBody body = col.GetComponentInParent<ColorBody>();
                if (body == null || !visitedBodies.Add(body))
                {
                    continue;
                }

                // Never let the thrower's own collider eat a close-range cone/area shot.
                ColorSaturationController sat = body.GetComponent<ColorSaturationController>();
                if (sat != null && !string.IsNullOrEmpty(ownerId) && sat.CompetitorId == ownerId)
                {
                    continue;
                }

                if (ColorHitResolver.ActiveInstance != null)
                {
                    ColorHitResult res = ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                        ownerId,
                        color,
                        body,
                        hitPoint,
                        weaponId,
                        profile,
                        Vector3.Distance(origin, hitPoint)));
                    if (res.WasApplied || res.RejectReason == ColorHitRejectReason.ZeroSaturationSmoke)
                    {
                        affected++;
                    }
                }
                else
                {
                    body.ApplyPigment(hitPoint, dustAmount, color, ownerId);
                    affected++;
                }
            }

            return affected;
        }

        /// <summary>Deactivates every pooled smoke volume and hides the reusable ball (rematch reset).</summary>
        public void ResetAll()
        {
            for (int i = 0; i < smokePool.Count; i++)
            {
                if (smokePool[i] != null)
                {
                    smokePool[i].Deactivate();
                }
            }

            if (reusableBall != null)
            {
                reusableBall.gameObject.SetActive(false);
            }
        }

        private SmokeVisibilityVolume GetOrCreateSmokeVolume()
        {
            for (int i = 0; i < smokePool.Count; i++)
            {
                if (smokePool[i] != null && !smokePool[i].gameObject.activeSelf)
                {
                    return smokePool[i];
                }
            }

            if (smokePool.Count >= smokePoolSize && smokePool.Count > 0)
            {
                return smokePool[0];
            }

            GameObject go = new GameObject("SmokeVolume_Pooled_" + smokePool.Count);
            go.transform.SetParent(transform, false);
            SmokeVisibilityVolume vol = go.AddComponent<SmokeVisibilityVolume>();
            smokePool.Add(vol);
            return vol;
        }
    }
}
