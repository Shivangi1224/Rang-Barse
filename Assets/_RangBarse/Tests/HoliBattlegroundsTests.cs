using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests verifying Rang Barse: Holi Battlegrounds core systems:
    /// ColorSaturationController, ColorHitResolver, ColorCoverageRenderer (temporary foam),
    /// WeaponSaturationTable uniqueness, face-water blocking, elimination, and CombatInputRouter.
    /// </summary>
    public class HoliBattlegroundsTests
    {
        private GameObject host;
        private GameObject targetGo;
        private ColorHitResolver resolver;
        private ColorBody targetBody;
        private ColorSaturationController targetSat;
        private ColorCoverageRenderer targetCoverage;
        private float fakeClock;

        [SetUp]
        public void SetUp()
        {
            fakeClock = 10f;
            host = new GameObject("BattlegroundsTestHost");
            resolver = host.AddComponent<ColorHitResolver>();
            resolver.Configure(null, () => fakeClock);

            targetGo = new GameObject("TestCompetitor");
            targetBody = targetGo.AddComponent<ColorBody>();
            targetSat = targetGo.AddComponent<ColorSaturationController>();
            targetSat.Configure("Rohan", RangColor.Yellow, -1, 100f);
            targetCoverage = targetGo.AddComponent<ColorCoverageRenderer>();
            targetCoverage.Configure(targetBody, null, null, null, null, null, null);
        }

        [TearDown]
        public void TearDown()
        {
            if (targetGo != null) Object.DestroyImmediate(targetGo);
            if (host != null) Object.DestroyImmediate(host);
        }

        [Test]
        public void Competitor_StartsAtZeroSaturation_AndEliminatesAtOneHundred()
        {
            Assert.AreEqual(0f, targetSat.CurrentSaturation, 0.001f);
            Assert.IsFalse(targetSat.IsEliminated);

            bool elimFired = false;
            targetSat.OnEliminated += (c, by) => elimFired = true;

            ColorHitResult hit1 = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, new Vector3(0f, 1.15f, 0f),
                "water_balloons", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.WaterBalloons)));
            Assert.IsTrue(hit1.WasApplied);
            Assert.AreEqual(24f, hit1.NewSaturation, 0.01f);
            Assert.IsFalse(hit1.TriggeredElimination);

            for (int i = 0; i < 4; i++)
            {
                fakeClock += 1.0f;
                resolver.ResolveHit(new ColorHitRequest(
                    "You", RangColor.Magenta, targetBody, new Vector3(0f, 1.15f, 0f),
                    "water_balloons", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.WaterBalloons)));
            }

            Assert.AreEqual(100f, targetSat.CurrentSaturation, 0.01f);
            Assert.IsTrue(targetSat.IsEliminated);
            Assert.IsTrue(elimFired);

            fakeClock += 5f;
            ColorHitResult afterElim = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, new Vector3(0f, 1.15f, 0f),
                "water_balloons", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.WaterBalloons)));
            Assert.IsFalse(afterElim.WasApplied);
            Assert.AreEqual(ColorHitRejectReason.AlreadyEliminated, afterElim.RejectReason);
        }

        [Test]
        public void WaterAttackOnFace_IsBlocked_WhileGulalOnFaceIsAllowed()
        {
            Vector3 headPoint = new Vector3(0f, 1.55f, 0f);
            ColorHitResult waterFace = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, headPoint,
                "syringe_pichkari", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.SyringePichkari)));
            Assert.IsFalse(waterFace.WasApplied);
            Assert.AreEqual(ColorHitRejectReason.BlockedWaterOnFace, waterFace.RejectReason);
            Assert.AreEqual(0f, targetSat.CurrentSaturation, 0.001f);

            ColorHitResult gulalFace = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, headPoint,
                "herbal_gulal", WeaponSaturationTable.ForColourWeapon(ColourWeaponType.HerbalGulalDryColor)));
            Assert.IsTrue(gulalFace.WasApplied);
            Assert.AreEqual(BodyZone.Head, gulalFace.HitZone);
            Assert.AreEqual(13f, targetSat.CurrentSaturation, 0.01f);
        }

        [Test]
        public void CooldownAndSelfHitFiltering_PreventDuplicateAndSelfHits()
        {
            ColorHitResult selfHit = resolver.ResolveHit(new ColorHitRequest(
                "Rohan", RangColor.Yellow, targetBody, new Vector3(0f, 1.15f, 0f),
                "gulal_pouch", WeaponSaturationTable.ForTool(ToolType.Pouch)));
            Assert.IsFalse(selfHit.WasApplied);
            Assert.AreEqual(ColorHitRejectReason.SelfHitFiltered, selfHit.RejectReason);

            ColorHitResult first = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, new Vector3(0f, 1.15f, 0f),
                "gulal_pouch", WeaponSaturationTable.ForTool(ToolType.Pouch)));
            Assert.IsTrue(first.WasApplied);

            // Within 0.25s cooldown: rejected.
            fakeClock += 0.05f;
            ColorHitResult dup = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Magenta, targetBody, new Vector3(0f, 1.15f, 0f),
                "gulal_pouch", WeaponSaturationTable.ForTool(ToolType.Pouch)));
            Assert.IsFalse(dup.WasApplied);
            Assert.AreEqual(ColorHitRejectReason.CooldownActive, dup.RejectReason);
        }

        [Test]
        public void WeaponCategories_HaveDistinctSaturationProfiles_AndSmokeHasZeroDirect()
        {
            float stream = WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.PressureTankWaterGun).SaturationAmount;
            float balloon = WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.WaterBalloons).SaturationAmount;
            float gulal = WeaponSaturationTable.ForColourWeapon(ColourWeaponType.HerbalGulalDryColor).SaturationAmount;
            float bomb = WeaponSaturationTable.ForColourWeapon(ColourWeaponType.GulalBombPod).SaturationAmount;
            float foam = WeaponSaturationTable.ForColourWeapon(ColourWeaponType.SnowFoamSprayCan).SaturationAmount;
            float smoke = WeaponSaturationTable.ForColourWeapon(ColourWeaponType.ColorFogSmokeStick).SaturationAmount;

            Assert.AreNotEqual(stream, balloon);
            Assert.AreNotEqual(balloon, gulal);
            Assert.AreNotEqual(gulal, bomb);
            Assert.AreNotEqual(foam, bomb);
            Assert.AreEqual(0f, smoke, 0.001f);

            ColorHitResult smokeRes = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Blue, targetBody, new Vector3(0f, 1.15f, 0f),
                "smoke_stick", WeaponSaturationTable.ForColourWeapon(ColourWeaponType.ColorFogSmokeStick)));
            Assert.IsFalse(smokeRes.WasApplied);
            Assert.AreEqual(ColorHitRejectReason.ZeroSaturationSmoke, smokeRes.RejectReason);

            ColorHitResult foamRes = resolver.ResolveHit(new ColorHitRequest(
                "You", RangColor.Blue, targetBody, new Vector3(0f, 1.15f, 0f),
                "snow_foam", WeaponSaturationTable.ForColourWeapon(ColourWeaponType.SnowFoamSprayCan)));
            Assert.IsTrue(foamRes.WasApplied);
            Assert.IsTrue(targetCoverage.HasActiveFoam(BodyZone.Torso));
            Assert.AreEqual(foam, targetSat.CurrentSaturation, 0.01f);
        }

        [Test]
        public void CombatInputRouter_GrantsSingleLayerOwnership()
        {
            GameObject player = new GameObject("PlayerRouterTest");
            try
            {
                ToolController classic = player.AddComponent<ToolController>();
                CombatInputRouter router = player.AddComponent<CombatInputRouter>();
                router.Configure(null, null, null, null, classic, null);

                router.SetActiveLayer(ActiveWeaponLayer.WaterWeapon);
                Assert.IsTrue(classic.IsSuppressedByRouter);
                Assert.IsTrue(router.CanReadScrollCycle(ActiveWeaponLayer.WaterWeapon));
                Assert.IsFalse(router.CanReadScrollCycle(ActiveWeaponLayer.ColourWeapon));

                router.SetActiveLayer(ActiveWeaponLayer.ColourWeapon);
                Assert.IsTrue(classic.IsSuppressedByRouter);
                Assert.IsTrue(router.CanReadScrollCycle(ActiveWeaponLayer.ColourWeapon));
                Assert.IsFalse(router.CanReadScrollCycle(ActiveWeaponLayer.WaterWeapon));

                router.SetActiveLayer(ActiveWeaponLayer.ClassicTool);
                Assert.IsFalse(classic.IsSuppressedByRouter);
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }

        [Test]
        public void CompetitorVisualRoster_Defines12UniqueCompetitors()
        {
            var profiles = CompetitorVisualRoster.Profiles;
            Assert.AreEqual(12, profiles.Count);

            var ids = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < profiles.Count; i++)
            {
                Assert.IsTrue(ids.Add(profiles[i].CompetitorId), $"Duplicate competitor id: {profiles[i].CompetitorId}");
                Assert.IsFalse(string.IsNullOrEmpty(profiles[i].OutfitDescription));
                Assert.IsFalse(string.IsNullOrEmpty(profiles[i].HairStyle));
                Assert.IsFalse(string.IsNullOrEmpty(profiles[i].CombatPersonality));
            }
        }

        [Test]
        public void ColorCoverageRenderer_AccumulatesMultiplePigmentSplatsAndResets()
        {
            targetCoverage.ApplyCoverageAtLocalPoint(BodyZone.Torso, new Vector3(0f, 1.15f, 0.1f), RangColor.Magenta, 0.3f, "You", false, 0f);
            targetCoverage.ApplyCoverageAtLocalPoint(BodyZone.LeftArm, new Vector3(-0.32f, 1.15f, 0.05f), RangColor.Yellow, 0.3f, "Cousin", false, 0f);
            targetCoverage.ApplyCoverageAtLocalPoint(BodyZone.RightLeg, new Vector3(0.12f, 0.45f, 0.05f), RangColor.Blue, 0.3f, "Mira", false, 0f);

            Assert.AreEqual(3, targetCoverage.ActiveSplatCount);
            Assert.AreEqual(3, targetCoverage.CountCoveredZones());

            targetCoverage.ResetAllCoverage();
            Assert.AreEqual(0, targetCoverage.ActiveSplatCount);
            Assert.AreEqual(0, targetCoverage.CountCoveredZones());
        }

        [Test]
        public void HumanoidAnimationBridge_TriggersStatesSafelyWithoutAnimator()
        {
            GameObject go = new GameObject("AnimBridgeTest");
            try
            {
                var proc = go.AddComponent<ProceduralCharacterAnimator>();
                var bridge = go.AddComponent<HumanoidAnimationBridge>();
                bridge.Configure(null, proc, null, go.transform);

                Assert.IsFalse(bridge.HasValidHumanoidAnimator);
                bridge.TriggerState(HumanoidAnimState.Throw, 0.3f);
                Assert.AreEqual(HumanoidAnimState.Throw, bridge.CurrentState);
                Assert.AreEqual(CharacterActionPose.Throw, proc.ActivePose);

                bridge.TriggerState(HumanoidAnimState.Elimination, 1.0f);
                Assert.AreEqual(HumanoidAnimState.Elimination, bridge.CurrentState);
                Assert.AreEqual(CharacterActionPose.Celebrate, proc.ActivePose);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
