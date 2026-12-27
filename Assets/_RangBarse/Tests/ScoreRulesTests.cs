using NUnit.Framework;
using RangBarse.Core;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests covering every scoring rule, cooldown, self-hit rule,
    /// drip-woken-by-other rule, and shared Joy meter calculation in Rules.md.
    /// </summary>
    public class ScoreRulesTests
    {
        private Scoreboard board;

        [SetUp]
        public void SetUp()
        {
            board = new Scoreboard();
        }

        [Test]
        public void DirectHit_Awards10RangOncePerTargetPerSecondPerAttacker()
        {
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Torso", 0, 6.4f, 0, 1.0));
            Assert.AreEqual(10, board.GetOrCreate("You").Rang);

            // Within 1.0 s cooldown: no extra Rang.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Torso", 0, 6.4f, 0, 1.5));
            Assert.AreEqual(10, board.GetOrCreate("You").Rang);

            // At 1.0 s elapsed: Rang awarded again.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Torso", 0, 6.4f, 0, 2.0));
            Assert.AreEqual(20, board.GetOrCreate("You").Rang);

            // Different target is independent of Cousin's cooldown.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Mira", "Head", 0, 4.0f, 0, 2.1));
            Assert.AreEqual(30, board.GetOrCreate("You").Rang);

            // Different attacker is independent of You's cooldown.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "Uncle", "", "Mira", "Head", 0, 5.0f, 0, 2.2));
            Assert.AreEqual(10, board.GetOrCreate("Uncle").Rang);
        }

        [TestCase(1, 20)]
        [TestCase(2, 25)]
        [TestCase(3, 30)]
        [TestCase(4, 30)]
        public void DripHit_AwardsRangBySurfacesCrossed(int surfacesCrossed, int expectedRang)
        {
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "You", "Mira", "Head", surfacesCrossed, 4.0f, 1, 1.0));
            Assert.AreEqual(expectedRang, board.GetOrCreate("You").Rang);
            Assert.AreEqual(15, board.GetOrCreate("You").Joy);
        }

        [Test]
        public void Splash_Awards5PerDistinctOtherCharacterZonePair()
        {
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Torso", 0, 5f, 0, 1.0));
            Assert.AreEqual(5, board.GetOrCreate("You").Splash);

            // Same (other character, zone) does not award Splash again.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Torso", 0, 5f, 0, 3.0));
            Assert.AreEqual(5, board.GetOrCreate("You").Splash);

            // New zone on same character awards +5.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Cousin", "Head", 0, 5f, 0, 4.0));
            Assert.AreEqual(10, board.GetOrCreate("You").Splash);

            // Same zone on different character awards +5.
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "Mira", "Head", 0, 5f, 0, 5.0));
            Assert.AreEqual(15, board.GetOrCreate("You").Splash);
        }

        [Test]
        public void Splash_Awards5PerDistinctSurfaceColored()
        {
            board.RecordEvent(new HitEvent(HitKind.SurfaceColored, "You", "", "Cloth_01", "", 0, 0f, 0, 1.0));
            Assert.AreEqual(5, board.GetOrCreate("You").Splash);

            // Duplicate surface does not award again.
            board.RecordEvent(new HitEvent(HitKind.SurfaceColored, "You", "", "Cloth_01", "", 0, 0f, 0, 2.0));
            Assert.AreEqual(5, board.GetOrCreate("You").Splash);

            board.RecordEvent(new HitEvent(HitKind.SurfaceColored, "You", "", "Cloth_02", "", 0, 0f, 0, 3.0));
            Assert.AreEqual(10, board.GetOrCreate("You").Splash);
        }

        [Test]
        public void MultiCharacterHit_OneDripOrBurstAwards20JoyOnce()
        {
            const int dripId = 42;
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "You", "Cousin", "Head", 2, 5.0f, dripId, 1.0));
            Assert.AreEqual(15, board.GetOrCreate("You").Joy);

            // Second distinct character reached by the same drip triggers +20 Joy.
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "You", "Mira", "Head", 2, 5.0f, dripId, 1.1));
            Assert.AreEqual(15 + 15 + 20, board.GetOrCreate("You").Joy);

            // Third character on same drip does NOT re-award +20.
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "You", "Uncle", "Head", 2, 5.0f, dripId, 1.2));
            Assert.AreEqual(15 + 15 + 15 + 20, board.GetOrCreate("You").Joy);

            // Same rule applies to a single WaterBalloon burst.
            const int burstId = 99;
            board.RecordEvent(new HitEvent(HitKind.BurstHit, "Mira", "", "Cousin", "Torso", 0, 6.0f, burstId, 2.0));
            Assert.AreEqual(0, board.GetOrCreate("Mira").Joy);
            board.RecordEvent(new HitEvent(HitKind.BurstHit, "Mira", "", "Uncle", "Torso", 0, 6.0f, burstId, 2.0));
            Assert.AreEqual(20, board.GetOrCreate("Mira").Joy);
        }

        [Test]
        public void DripWokenBySomeoneElse_CreditsOwnerForHitAndWakerFor5Joy()
        {
            // Mira wakes You's dust.
            board.RecordEvent(new HitEvent(HitKind.DustWoken, "You", "Mira", "Cloth_03", "", 0, 0f, 7, 1.0));
            Assert.AreEqual(5, board.GetOrCreate("Mira").Joy);
            Assert.AreEqual(0, board.GetOrCreate("You").Joy);
            Assert.AreEqual(2.5f, board.JoyMeter.Value, 0.0001f);

            // The drip hits Uncle: You (dust owner) gets drip credit; Mira keeps wake Joy.
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "Mira", "Uncle", "Head", 3, 4.6f, 7, 1.6));
            Assert.AreEqual(30, board.GetOrCreate("You").Rang);
            Assert.AreEqual(15, board.GetOrCreate("You").Joy);
            Assert.AreEqual(5, board.GetOrCreate("You").Splash);
            Assert.AreEqual(5 + 15, board.GetOrCreate("You").Style); // round(4.6)=5 + 3*5=15
            Assert.AreEqual(5, board.GetOrCreate("Mira").Joy);
            Assert.AreEqual(10.0f, board.JoyMeter.Value, 0.0001f); // half of (5 + 15)
        }

        [Test]
        public void WakingOwnDust_DoesNotAwardWakeJoy()
        {
            board.RecordEvent(new HitEvent(HitKind.DustWoken, "You", "You", "Cloth_01", "", 0, 0f, 1, 1.0));
            Assert.AreEqual(0, board.GetOrCreate("You").Joy);
            Assert.AreEqual(0f, board.JoyMeter.Value, 0.0001f);
        }

        [Test]
        public void SelfHit_AwardsOnly2JoyNoRangAndNoOtherZoneSplash()
        {
            board.RecordEvent(new HitEvent(HitKind.DirectHit, "You", "", "You", "LeftLeg", 0, 1.5f, 0, 1.0));
            Assert.AreEqual(0, board.GetOrCreate("You").Rang);
            Assert.AreEqual(0, board.GetOrCreate("You").Splash);
            Assert.AreEqual(2, board.GetOrCreate("You").Joy);
            Assert.AreEqual(0, board.GetOrCreate("You").Style);
            Assert.AreEqual(1.0f, board.JoyMeter.Value, 0.0001f);

            // Self-hit by own drip also awards +2 Joy, no Rang, no other-zone Splash.
            board.RecordEvent(new HitEvent(HitKind.DripHit, "You", "You", "You", "Head", 3, 4.0f, 8, 2.0));
            Assert.AreEqual(0, board.GetOrCreate("You").Rang);
            Assert.AreEqual(0, board.GetOrCreate("You").Splash);
            Assert.AreEqual(4, board.GetOrCreate("You").Joy);
            Assert.AreEqual(2.0f, board.JoyMeter.Value, 0.0001f);
        }

        [Test]
        public void Forgiveness_Awards10JoyToBothAnd10ToSharedJoyMeter()
        {
            board.RecordEvent(new HitEvent(HitKind.Forgiveness, "You", "", "Cousin", "", 0, 0f, 0, 1.0));
            Assert.AreEqual(10, board.GetOrCreate("You").Joy);
            Assert.AreEqual(10, board.GetOrCreate("Cousin").Joy);
            Assert.AreEqual(10.0f, board.JoyMeter.Value, 0.0001f);
        }

        [Test]
        public void Style_RoundsMetresAndAdds5PerSurfaceCrossed()
        {
            Assert.AreEqual(6, ScoreRules.GetStylePoints(6.4f, 0));
            Assert.AreEqual(7, ScoreRules.GetStylePoints(6.5f, 0));
            Assert.AreEqual(20, ScoreRules.GetStylePoints(4.6f, 3));
        }

        [Test]
        public void JoyMeter_RisesByHalfAndClampsAt100()
        {
            JoyMeter meter = new JoyMeter();
            meter.AddPersonalJoy(5);
            Assert.AreEqual(2.5f, meter.Value, 0.0001f);

            meter.AddPersonalJoy(250);
            Assert.AreEqual(100f, meter.Value, 0.0001f);
            Assert.IsTrue(meter.IsFull);
        }
    }
}
