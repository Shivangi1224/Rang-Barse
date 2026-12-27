using System;
using System.Collections.Generic;

namespace RangBarse.Core
{
    /// <summary>
    /// Pure C# implementation of all Rang Barse scoring rules and cooldowns
    /// defined in <c>Documentation/Rules.md</c>.
    /// </summary>
    public sealed class ScoreRules
    {
        public const int DirectHitRang = 10;
        public const double DirectHitCooldownSeconds = 1.0;
        public const int DripHitRang1Surface = 20;
        public const int DripHitRang2Surfaces = 25;
        public const int DripHitRang3PlusSurfaces = 30;
        public const int SplashPerDistinctOtherZone = 5;
        public const int SplashPerDistinctSurface = 5;
        public const int JoyDripHit = 15;
        public const int JoyMultiCharacterHit = 20;
        public const int JoyWakeOtherDust = 5;
        public const int JoyForgivenessEach = 10;
        public const int JoyPaintSelf = 2;
        public const int StylePerSurfaceCrossed = 5;

        private readonly Dictionary<(string attacker, string target), double> lastDirectHitTimes =
            new Dictionary<(string attacker, string target), double>();

        private readonly Dictionary<string, HashSet<(string target, string zone)>> paintedOtherZones =
            new Dictionary<string, HashSet<(string target, string zone)>>();

        private readonly Dictionary<string, HashSet<string>> coloredSurfaces =
            new Dictionary<string, HashSet<string>>();

        private readonly Dictionary<int, HashSet<string>> sourceEventTargets =
            new Dictionary<int, HashSet<string>>();

        private readonly HashSet<int> multiHitAwardedEvents = new HashSet<int>();

        /// <summary>
        /// Clears all tracked cooldowns, distinct pairs, surfaces, and multi-hit state.
        /// </summary>
        public void Reset()
        {
            lastDirectHitTimes.Clear();
            paintedOtherZones.Clear();
            coloredSurfaces.Clear();
            sourceEventTargets.Clear();
            multiHitAwardedEvents.Clear();
        }

        /// <summary>
        /// Evaluates one <see cref="HitEvent"/> and populates <paramref name="awards"/>
        /// with all resulting per-character point awards.
        /// </summary>
        public void Evaluate(HitEvent evt, List<ScoreAward> awards)
        {
            awards.Clear();

            switch (evt.Kind)
            {
                case HitKind.DirectHit:
                    EvaluateDirectOrBurstHit(evt, awards, trackMultiHit: false);
                    break;
                case HitKind.BurstHit:
                    EvaluateDirectOrBurstHit(evt, awards, trackMultiHit: true);
                    break;
                case HitKind.DripHit:
                    EvaluateDripHit(evt, awards);
                    break;
                case HitKind.SurfaceColored:
                    EvaluateSurfaceColored(evt, awards);
                    break;
                case HitKind.DustWoken:
                    EvaluateDustWoken(evt, awards);
                    break;
                case HitKind.Forgiveness:
                    EvaluateForgiveness(evt, awards);
                    break;
            }
        }

        /// <summary>
        /// Returns the drip hit Rang score for the number of anchors crossed (including source).
        /// </summary>
        public static int GetDripRang(int surfacesCrossed)
        {
            if (surfacesCrossed >= 3)
            {
                return DripHitRang3PlusSurfaces;
            }

            if (surfacesCrossed == 2)
            {
                return DripHitRang2Surfaces;
            }

            return DripHitRang1Surface;
        }

        /// <summary>
        /// Returns the Style score for a hit: rounded metres travelled plus 5 per surface crossed.
        /// </summary>
        public static int GetStylePoints(float travelMetres, int surfacesCrossed)
        {
            int roundedMetres = (int)Math.Round(travelMetres, MidpointRounding.AwayFromZero);
            int surfaceBonus = surfacesCrossed > 0 ? surfacesCrossed * StylePerSurfaceCrossed : 0;
            return roundedMetres + surfaceBonus;
        }

        private void EvaluateDirectOrBurstHit(HitEvent evt, List<ScoreAward> awards, bool trackMultiHit)
        {
            if (string.IsNullOrEmpty(evt.AttackerId) || string.IsNullOrEmpty(evt.TargetId))
            {
                return;
            }

            if (evt.AttackerId == evt.TargetId)
            {
                int selfJoy = JoyPaintSelf;
                if (trackMultiHit && CheckMultiCharacterBonus(evt.SourceEventId, evt.TargetId))
                {
                    selfJoy += JoyMultiCharacterHit;
                }
                awards.Add(new ScoreAward(evt.AttackerId, 0, 0, selfJoy, 0));
                return;
            }

            int rang = 0;
            var key = (evt.AttackerId, evt.TargetId);
            if (!lastDirectHitTimes.TryGetValue(key, out double lastTime) ||
                evt.TimeSeconds - lastTime >= DirectHitCooldownSeconds - 1e-9)
            {
                rang = DirectHitRang;
                lastDirectHitTimes[key] = evt.TimeSeconds;
            }

            int splash = TryAddDistinctOtherZone(evt.AttackerId, evt.TargetId, evt.ZoneId)
                ? SplashPerDistinctOtherZone
                : 0;

            int joy = trackMultiHit && CheckMultiCharacterBonus(evt.SourceEventId, evt.TargetId)
                ? JoyMultiCharacterHit
                : 0;

            int style = GetStylePoints(evt.TravelMetres, evt.SurfacesCrossed);

            ScoreAward award = new ScoreAward(evt.AttackerId, rang, splash, joy, style);
            if (award.HasAny)
            {
                awards.Add(award);
            }
        }

        private void EvaluateDripHit(HitEvent evt, List<ScoreAward> awards)
        {
            if (string.IsNullOrEmpty(evt.AttackerId) || string.IsNullOrEmpty(evt.TargetId))
            {
                return;
            }

            if (evt.AttackerId == evt.TargetId)
            {
                int selfJoy = JoyPaintSelf;
                if (CheckMultiCharacterBonus(evt.SourceEventId, evt.TargetId))
                {
                    selfJoy += JoyMultiCharacterHit;
                }
                awards.Add(new ScoreAward(evt.AttackerId, 0, 0, selfJoy, 0));
                return;
            }

            int rang = GetDripRang(evt.SurfacesCrossed);
            int splash = TryAddDistinctOtherZone(evt.AttackerId, evt.TargetId, evt.ZoneId)
                ? SplashPerDistinctOtherZone
                : 0;
            int joy = JoyDripHit;
            if (CheckMultiCharacterBonus(evt.SourceEventId, evt.TargetId))
            {
                joy += JoyMultiCharacterHit;
            }
            int style = GetStylePoints(evt.TravelMetres, evt.SurfacesCrossed);

            awards.Add(new ScoreAward(evt.AttackerId, rang, splash, joy, style));
        }

        private void EvaluateSurfaceColored(HitEvent evt, List<ScoreAward> awards)
        {
            if (string.IsNullOrEmpty(evt.AttackerId) || string.IsNullOrEmpty(evt.TargetId))
            {
                return;
            }

            if (!coloredSurfaces.TryGetValue(evt.AttackerId, out HashSet<string> surfaces))
            {
                surfaces = new HashSet<string>();
                coloredSurfaces[evt.AttackerId] = surfaces;
            }

            if (surfaces.Add(evt.TargetId))
            {
                awards.Add(new ScoreAward(evt.AttackerId, 0, SplashPerDistinctSurface, 0, 0));
            }
        }

        private void EvaluateDustWoken(HitEvent evt, List<ScoreAward> awards)
        {
            if (string.IsNullOrEmpty(evt.WakerId) ||
                string.IsNullOrEmpty(evt.AttackerId) ||
                evt.WakerId == evt.AttackerId)
            {
                return;
            }

            awards.Add(new ScoreAward(evt.WakerId, 0, 0, JoyWakeOtherDust, 0));
        }

        private void EvaluateForgiveness(HitEvent evt, List<ScoreAward> awards)
        {
            if (string.IsNullOrEmpty(evt.AttackerId) ||
                string.IsNullOrEmpty(evt.TargetId) ||
                evt.AttackerId == evt.TargetId)
            {
                return;
            }

            awards.Add(new ScoreAward(evt.AttackerId, 0, 0, JoyForgivenessEach, 0));
            awards.Add(new ScoreAward(evt.TargetId, 0, 0, JoyForgivenessEach, 0));
        }

        private bool TryAddDistinctOtherZone(string attackerId, string targetId, string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId))
            {
                return false;
            }

            if (!paintedOtherZones.TryGetValue(attackerId, out HashSet<(string, string)> pairs))
            {
                pairs = new HashSet<(string, string)>();
                paintedOtherZones[attackerId] = pairs;
            }

            return pairs.Add((targetId, zoneId));
        }

        private bool CheckMultiCharacterBonus(int sourceEventId, string targetId)
        {
            if (sourceEventId == 0 || multiHitAwardedEvents.Contains(sourceEventId))
            {
                return false;
            }

            if (!sourceEventTargets.TryGetValue(sourceEventId, out HashSet<string> targets))
            {
                targets = new HashSet<string>();
                sourceEventTargets[sourceEventId] = targets;
            }

            targets.Add(targetId);
            if (targets.Count >= 2)
            {
                multiHitAwardedEvents.Add(sourceEventId);
                return true;
            }

            return false;
        }
    }
}
