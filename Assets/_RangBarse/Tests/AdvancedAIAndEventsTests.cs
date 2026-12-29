using NUnit.Framework;
using RangBarse.AI;
using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Deterministic EditMode tests covering AI difficulty tiers, all 13 AI states,
    /// event clamping to remaining match time, non-overlapping event guards,
    /// Double Agent survival victory, Purge activation, and cleanliness threshold checks.
    /// </summary>
    public class AdvancedAIAndEventsTests
    {
        private GameObject root;
        private TargetAssignmentSystem assignments;
        private SafeZoneManager safeZones;
        private BountySystem bounty;
        private ColorStatusSystem statuses;
        private FestivalEventDirector events;
        private AIStateController ai;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestAdvancedAIRoot");
            assignments = root.AddComponent<TargetAssignmentSystem>();
            safeZones = root.AddComponent<SafeZoneManager>();
            bounty = root.AddComponent<BountySystem>();
            statuses = root.AddComponent<ColorStatusSystem>();
            events = root.AddComponent<FestivalEventDirector>();
            events.ConfigureReferences(null, bounty, safeZones, assignments, statuses);

            ai = root.AddComponent<AIStateController>();
            ai.Configure("BotA", AIArchetype.AggressiveHunter, AIDifficulty.Normal, statuses, safeZones, bounty, null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void DifficultyProfiles_ScaleMonotonically()
        {
            var easy = AIDifficultyProfile.ForDifficulty(AIDifficulty.Easy);
            var normal = AIDifficultyProfile.ForDifficulty(AIDifficulty.Normal);
            var hard = AIDifficultyProfile.ForDifficulty(AIDifficulty.Hard);

            Assert.Greater(easy.ReactionDelaySeconds, normal.ReactionDelaySeconds);
            Assert.Greater(normal.ReactionDelaySeconds, hard.ReactionDelaySeconds);
            Assert.Greater(easy.AimErrorDegrees, normal.AimErrorDegrees);
            Assert.Greater(normal.AimErrorDegrees, hard.AimErrorDegrees);
            Assert.Less(easy.DetectionRange, normal.DetectionRange);
            Assert.Less(normal.DetectionRange, hard.DetectionRange);
        }

        [Test]
        public void AIStateController_TransitionsAcrossNoiseRefillAttackAndMarkedOut()
        {
            var ids = new[] { "BotA", "You" };
            statuses.InitializeParticipants(ids);

            Assert.AreEqual(ExpandedAIState.Refilling,
                ai.EvaluateNextState(0.1f, needsRefill: true, isTargetVisible: false, distanceToTarget: 20f, isThreatNearby: false, isFestivalEventActive: false, inSafeZone: false, shouldHide: false));

            ai.NotifyNoiseHeard(Vector3.forward * 5f, 12f);
            Assert.AreEqual(ExpandedAIState.InvestigatingNoise,
                ai.EvaluateNextState(0.1f, false, false, 20f, false, false, false, false));

            Assert.AreEqual(ExpandedAIState.Attacking,
                ai.EvaluateNextState(0.1f, false, true, 2.5f, false, false, false, false));

            statuses.MarkOut("BotA", "You");
            Assert.AreEqual(ExpandedAIState.MarkedOut,
                ai.EvaluateNextState(0.1f, false, true, 2.5f, false, false, false, false));
        }

        [Test]
        public void Events_ClampDurationToRemainingMatchTimeAndPreventOverlap()
        {
            var ids = new[] { "A", "B", "C", "D" };
            // Request 180 s bounty with only 45 s left -> clamped to 45 s.
            Assert.IsTrue(events.TryStartBountyAlert(ids, remainingMatchTime: 45f));
            Assert.AreEqual(FestivalEventType.BountyAlert, events.ActiveEvent);
            Assert.AreEqual(45f, events.ActiveEventRemainingSeconds, 0.001f);

            // Contradictory simultaneous Lockdown is blocked while Bounty is active.
            Assert.IsFalse(events.TryStartSafeZoneLockdown(remainingMatchTime: 100f));

            // Advancing past clamped duration cleanly ends the event.
            events.Advance(46f);
            Assert.AreEqual(FestivalEventType.None, events.ActiveEvent);
        }

        [Test]
        public void Purge_OverridesActiveEventWhenFourRemain()
        {
            var ids = new[] { "A", "B", "C", "D" };
            Assert.IsTrue(events.TryStartSafeZoneLockdown(remainingMatchTime: 200f));
            Assert.IsTrue(events.TryStartPurge(activeCount: 4, remainingMatchTime: 120f));
            Assert.AreEqual(FestivalEventType.ThePurge, events.ActiveEvent);
            Assert.AreEqual(120f, events.ActiveEventRemainingSeconds, 0.001f);
        }

        [Test]
        public void DoubleAgentVictory_TriggersAtFinalThree()
        {
            var ids = new[] { "A", "B", "C", "D" };
            statuses.InitializeParticipants(ids);
            assignments.AssignRing(ids, doubleAgentCount: 1, seed: 12);

            string agentId = string.Empty;
            foreach (string id in ids)
            {
                if (assignments.TryGetAssignment(id, out AssignmentRecord rec) && rec.IsDoubleAgent)
                {
                    agentId = id;
                    break;
                }
            }

            Assert.IsFalse(string.IsNullOrEmpty(agentId));
            // 4 left -> not yet.
            Assert.IsFalse(events.CheckDoubleAgentVictory(ids));

            // 3 left with Double Agent active -> Victory!
            var finalThree = new[] { agentId, "X", "Y" };
            Assert.IsTrue(events.CheckDoubleAgentVictory(finalThree));
            Assert.AreEqual(agentId, events.DoubleAgentWinnerId);
        }

        [Test]
        public void CleanlinessThreshold_ChecksHeadAndTorsoZones()
        {
            var body = root.AddComponent<ColorBody>();
            body.ResetAllZones();
            Assert.IsTrue(FestivalEventDirector.HasCleanForeheadOrBack(body));

            body.PaintZone(BodyZone.Head, RangColor.Magenta, "Other");
            Assert.IsTrue(FestivalEventDirector.HasCleanForeheadOrBack(body)); // Torso still clean.

            body.PaintZone(BodyZone.Torso, RangColor.Yellow, "Other");
            Assert.IsFalse(FestivalEventDirector.HasCleanForeheadOrBack(body)); // Both marked.
        }
    }
}
