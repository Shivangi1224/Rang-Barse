using System;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Single authoritative resolver for every character-on-character colour hit in
    /// Rang Barse: Holi Battlegrounds. Executes the 9-step pipeline:
    /// identify struck character, zone, weapon, colour, enforce face-water &amp; cooldown rules,
    /// apply visible coverage, increase saturation, play impact feedback, and trigger elimination.
    /// </summary>
    public class ColorHitResolver : MonoBehaviour
    {
        private static ColorHitResolver activeInstance;

        private FestivalVfxPool vfxPool;
        private Func<float> clockOverride;

        /// <summary>Raised after any hit attempt is resolved (applied or rejected).</summary>
        public event Action<ColorHitResult> OnHitResolved;

        /// <summary>Returns the active scene resolver instance if present.</summary>
        public static ColorHitResolver ActiveInstance => activeInstance;

        /// <summary>Wires optional VFX pool and custom clock (for deterministic EditMode tests).</summary>
        public void Configure(FestivalVfxPool pool, Func<float> timeProvider = null)
        {
            vfxPool = pool;
            clockOverride = timeProvider;
        }

        private void Awake()
        {
            activeInstance = this;
        }

        private void OnDestroy()
        {
            if (activeInstance == this)
            {
                activeInstance = null;
            }
        }

        /// <summary>
        /// Resolves a single colour hit against a character through all rules, coverage,
        /// saturation accumulation, VFX feedback, and elimination checks.
        /// </summary>
        public ColorHitResult ResolveHit(ColorHitRequest request)
        {
            // 1. Identify struck character.
            if (request.TargetBody == null)
            {
                return EmitResult(new ColorHitResult(
                    false, ColorHitRejectReason.NullTarget, request.AttackerId, string.Empty,
                    request.WeaponId, BodyZone.Torso, request.AttackerColor, request.Profile.Category,
                    0f, 0f, ColorSaturationController.DefaultMaxSaturation, false, request.WorldHitPoint));
            }

            ColorBody body = request.TargetBody;
            ColorSaturationController saturation = body.GetComponent<ColorSaturationController>();
            ColorCoverageRenderer coverage = body.GetComponent<ColorCoverageRenderer>();
            ColorEliminationController elimination = body.GetComponent<ColorEliminationController>();
            string targetId = saturation != null ? saturation.CompetitorId : body.CharacterId;

            // 2. Identify impact location (body region).
            Vector3 localHit = body.transform.InverseTransformPoint(request.WorldHitPoint);
            BodyZone zone = ColorBody.SelectZone(localHit);

            // 3. Enforce strict No-Face-Water rule: direct water attacks cannot target Head/Face.
            if (request.Profile.IsWaterBased && zone == BodyZone.Head)
            {
                return EmitResult(new ColorHitResult(
                    false, ColorHitRejectReason.BlockedWaterOnFace, request.AttackerId, targetId,
                    request.WeaponId, zone, request.AttackerColor, request.Profile.Category,
                    0f, saturation != null ? saturation.CurrentSaturation : 0f,
                    saturation != null ? saturation.MaxSaturation : ColorSaturationController.DefaultMaxSaturation,
                    false, request.WorldHitPoint));
            }

            // 4. Validate elimination, self-hit, friendly, and per-(attacker, weapon) cooldown.
            float now = clockOverride != null ? clockOverride() : Time.time;
            if (saturation != null)
            {
                ColorHitRejectReason reject = saturation.ValidateIncomingHit(
                    request.AttackerId,
                    request.AttackerTeamId,
                    request.WeaponId,
                    request.Profile.CooldownSeconds,
                    now);
                if (reject != ColorHitRejectReason.None)
                {
                    return EmitResult(new ColorHitResult(
                        false, reject, request.AttackerId, targetId,
                        request.WeaponId, zone, request.AttackerColor, request.Profile.Category,
                        0f, saturation.CurrentSaturation, saturation.MaxSaturation, false, request.WorldHitPoint));
                }
            }

            // 5. Determine colour & apply visible region coverage (permanent colour or temporary foam).
            RangColor appliedColor = request.AttackerColor != RangColor.None ? request.AttackerColor : RangColor.Magenta;
            float scaledSaturation = request.Profile.SaturationAmount * request.ScaleMultiplier;
            float coverageDelta = request.Profile.Category == ColorHitCategory.SmokeScreen
                ? 0f
                : Mathf.Clamp(scaledSaturation / 45f, 0.14f, 0.85f);

            if (coverageDelta > 0f || request.Profile.IsTemporaryFoam)
            {
                if (coverage != null)
                {
                    coverage.ApplyCoverageAtLocalPoint(
                        zone,
                        localHit,
                        appliedColor,
                        coverageDelta,
                        request.AttackerId,
                        request.Profile.IsTemporaryFoam,
                        request.Profile.FoamDurationSeconds);
                }
                else
                {
                    body.PaintZone(zone, appliedColor, request.AttackerId);
                }
            }

            // Zero-saturation smoke disrupts visibility without scoring/eliminating directly.
            if (scaledSaturation <= 0.0001f)
            {
                return EmitResult(new ColorHitResult(
                    false, ColorHitRejectReason.ZeroSaturationSmoke, request.AttackerId, targetId,
                    request.WeaponId, zone, appliedColor, request.Profile.Category,
                    0f, saturation != null ? saturation.CurrentSaturation : 0f,
                    saturation != null ? saturation.MaxSaturation : ColorSaturationController.DefaultMaxSaturation,
                    false, request.WorldHitPoint));
            }

            // 6. Increase saturation & check elimination.
            bool triggeredElimination = false;
            float newSat = 0f;
            float maxSat = ColorSaturationController.DefaultMaxSaturation;
            if (saturation != null)
            {
                triggeredElimination = saturation.ApplySaturation(scaledSaturation, request.AttackerId, request.WeaponId, now);
                newSat = saturation.CurrentSaturation;
                maxSat = saturation.MaxSaturation;
            }

            if (triggeredElimination && elimination != null)
            {
                elimination.TriggerElimination(request.AttackerId);
            }

            // 7. Play pooled impact VFX.
            SpawnImpactVfx(request.Profile.Category, request.WorldHitPoint, appliedColor);

            return EmitResult(new ColorHitResult(
                true, ColorHitRejectReason.None, request.AttackerId, targetId,
                request.WeaponId, zone, appliedColor, request.Profile.Category,
                scaledSaturation, newSat, maxSat, triggeredElimination, request.WorldHitPoint));
        }

        private void SpawnImpactVfx(ColorHitCategory category, Vector3 worldPos, RangColor color)
        {
            if (vfxPool == null)
            {
                vfxPool = FindAnyObjectByType<FestivalVfxPool>();
            }
            if (vfxPool == null)
            {
                return;
            }

            UnityEngine.Color tint = RangColorPalette.ToUnityColor(color);
            switch (category)
            {
                case ColorHitCategory.WaterStream:
                    vfxPool.Spawn(FestivalVfxType.WaterDroplets, worldPos, Vector3.up, tint, 0.85f);
                    break;
                case ColorHitCategory.WaterBalloon:
                case ColorHitCategory.BucketSplash:
                    vfxPool.Spawn(FestivalVfxType.BalloonExplosion, worldPos, Vector3.up, tint, 1.15f);
                    break;
                case ColorHitCategory.SnowFoam:
                    vfxPool.Spawn(FestivalVfxType.FoamParticles, worldPos, Vector3.up, UnityEngine.Color.white, 1.0f);
                    break;
                case ColorHitCategory.SmokeScreen:
                    vfxPool.Spawn(FestivalVfxType.ColourSmoke, worldPos, Vector3.up, tint, 1.1f);
                    break;
                case ColorHitCategory.UvNeonPaint:
                    vfxPool.Spawn(FestivalVfxType.NeonGlow, worldPos, Vector3.up, tint, 1.05f);
                    break;
                case ColorHitCategory.ColourBomb:
                    vfxPool.Spawn(FestivalVfxType.ConfettiBurst, worldPos, Vector3.up, tint, 1.2f);
                    break;
                default:
                    vfxPool.Spawn(FestivalVfxType.PowderCloud, worldPos, Vector3.up, tint, 0.95f);
                    break;
            }
        }

        private ColorHitResult EmitResult(ColorHitResult result)
        {
            OnHitResolved?.Invoke(result);
            return result;
        }
    }
}
