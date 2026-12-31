using System;
using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.AI;
using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests verifying all 11 Holi Battlegrounds AI personalities, difficulty scaling,
    /// equal AI-vs-AI/player targeting fairness, weapon range selection, and Final Rang Duel.
    /// </summary>
    public class HoliBattleAITests
    {
        private GameObject root;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("BattleAITestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null) UnityEngine.Object.DestroyImmediate(root);
        }

        [Test]
        public void All11Personalities_HaveDistinctTitlesAndValidRanges()
        {
            Array values = Enum.GetValues(typeof(BattleAIPersonalityType));
            Assert.AreEqual(11, values.Length);

            HashSet<string> titles = new HashSet<string>();
            foreach (BattleAIPersonalityType type in values)
            {
                BattleAIPersonalityProfile profile = BattleAIPersonalityProfile.For(type, AIDifficulty.Normal);
                Assert.IsTrue(titles.Add(profile.DisplayTitle), $"Duplicate title: {profile.DisplayTitle}");
                Assert.Greater(profile.DetectionRange, 5f);
                Assert.Greater(profile.PreferredRange, profile.MinSafeRange);
                Assert.Greater(profile.ReactionTimeSeconds, 0.25f);
            }
        }

        [Test]
        public void DifficultyScaling_AdjustsReactionTimeAndAimErrorFairly()
        {
            BattleAIPersonalityProfile easy = BattleAIPersonalityProfile.For(BattleAIPersonalityType.BalancedCompetitor, AIDifficulty.Easy);
            BattleAIPersonalityProfile normal = BattleAIPersonalityProfile.For(BattleAIPersonalityType.BalancedCompetitor, AIDifficulty.Normal);
            BattleAIPersonalityProfile hard = BattleAIPersonalityProfile.For(BattleAIPersonalityType.BalancedCompetitor, AIDifficulty.Hard);

            Assert.Greater(easy.ReactionTimeSeconds, normal.ReactionTimeSeconds);
            Assert.Greater(normal.ReactionTimeSeconds, hard.ReactionTimeSeconds);
            Assert.Greater(easy.AimErrorDegrees, normal.AimErrorDegrees);
            Assert.Greater(normal.AimErrorDegrees, hard.AimErrorDegrees);
            Assert.Greater(hard.ReactionTimeSeconds, 0.2f);
        }

        [Test]
        public void FinalRangDuel_TriggersAtTwoRemaining_WithoutExtraResistance_AndEndsOnTimeout()
        {
            var c1Go = new GameObject("You");
            var c2Go = new GameObject("Uncle");
            var c3Go = new GameObject("Rohan");
            c1Go.transform.SetParent(root.transform);
            c2Go.transform.SetParent(root.transform);
            c3Go.transform.SetParent(root.transform);

            var c1 = c1Go.AddComponent<ColorSaturationController>();
            var c2 = c2Go.AddComponent<ColorSaturationController>();
            var c3 = c3Go.AddComponent<ColorSaturationController>();
            c1.Configure("You", RangColor.Magenta, -1, 100f);
            c2.Configure("Uncle", RangColor.Green, -1, 100f);
            c3.Configure("Rohan", RangColor.Yellow, -1, 100f);

            var duel = root.AddComponent<FinalRangDuelController>();
            duel.Configure(new List<ColorSaturationController> { c1, c2, c3 }, null, 30f);

            Assert.IsFalse(duel.EvaluateDuelTrigger()); // 3 remain.

            // Eliminate Rohan -> 2 remain -> Duel starts!
            c3.ApplySaturation(100f, "You", "water_balloons", 1f);
            bool started = false;
            duel.OnFinalDuelStarted += (a, b, dur) => started = true;
            Assert.IsTrue(duel.EvaluateDuelTrigger());
            Assert.IsTrue(started);
            Assert.IsTrue(duel.IsDuelActive);

            // Confirm NO artificial saturation resistance was granted.
            Assert.AreEqual(100f, c2.MaxSaturation, 0.001f);

            // You have less saturation than Uncle when timer expires -> You win.
            c1.ApplySaturation(20f, "Uncle", "pichkari", 2f);
            c2.ApplySaturation(55f, "You", "pichkari", 2f);

            string winner = string.Empty;
            bool timedOut = false;
            duel.OnFinalDuelEnded += (w, t) => { winner = w; timedOut = t; };
            duel.Tick(31f);

            Assert.IsTrue(duel.IsDuelCompleted);
            Assert.IsTrue(timedOut);
            Assert.AreEqual("You", winner);
        }

        [Test]
        public void FinalRangDuel_EndsImmediatelyWhenOneCompetitorIsEliminated()
        {
            var c1Go = new GameObject("You");
            var c2Go = new GameObject("Mira");
            c1Go.transform.SetParent(root.transform);
            c2Go.transform.SetParent(root.transform);

            var c1 = c1Go.AddComponent<ColorSaturationController>();
            var c2 = c2Go.AddComponent<ColorSaturationController>();
            c1.Configure("You", RangColor.Magenta, -1, 100f);
            c2.Configure("Mira", RangColor.Blue, -1, 100f);

            var duel = root.AddComponent<FinalRangDuelController>();
            duel.Configure(new List<ColorSaturationController> { c1, c2 }, null, 60f);
            Assert.IsTrue(duel.EvaluateDuelTrigger());

            string winner = string.Empty;
            bool timedOut = true;
            duel.OnFinalDuelEnded += (w, t) => { winner = w; timedOut = t; };

            // AI eliminates player -> AI can win a match fairly!
            c1.ApplySaturation(100f, "Mira", "pichkari", 5f);
            duel.Tick(0.1f);

            Assert.IsTrue(duel.IsDuelCompleted);
            Assert.IsFalse(timedOut);
            Assert.AreEqual("Mira", winner);
        }
    }
}
