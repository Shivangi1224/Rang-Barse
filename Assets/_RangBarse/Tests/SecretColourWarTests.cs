using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies the modular Secret Colour War ruleset: target ring assignment, inheritance,
    /// weapon rule cards, safe zones, lockdown, No-Face-Spray, self-defense freeze, bounty
    /// Shield Tokens, Weapon Swap, and Final-4 Purge free-for-all.
    /// </summary>
    public class SecretColourWarTests
    {
        private GameObject root;
        private TargetAssignmentSystem assignments;
        private SafeZoneManager safeZones;
        private BountySystem bounty;
        private ColorStatusSystem statuses;
        private ScoreManager scores;
        private WeaponManager weapons;
        private MissionDirector mission;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestSecretWarRoot");
            assignments = root.AddComponent<TargetAssignmentSystem>();
            safeZones = root.AddComponent<SafeZoneManager>();
            bounty = root.AddComponent<BountySystem>();
            statuses = root.AddComponent<ColorStatusSystem>();
            scores = root.AddComponent<ScoreManager>();
            weapons = root.AddComponent<WeaponManager>();
            mission = root.AddComponent<MissionDirector>();
            mission.ConfigureReferences(assignments, safeZones, bounty, statuses, scores, weapons);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void AssignRing_CreatesClosedLoopWithNoSelfTargets()
        {
            var players = new[] { "You", "Cousin", "Mira", "Uncle" };
            assignments.AssignRing(players, seed: 42);

            Assert.AreEqual(4, assignments.AssignmentCount);
            var seenTargets = new HashSet<string>();

            foreach (string id in players)
            {
                Assert.IsTrue(assignments.TryGetAssignment(id, out AssignmentRecord rec));
                Assert.IsTrue(rec.HasTarget);
                Assert.AreNotEqual(id, rec.TargetId);
                Assert.IsTrue(seenTargets.Add(rec.TargetId));
            }
        }

        [Test]
        public void ConfirmedTag_InheritsNextTargetAndRule()
        {
            var players = new[] { "A", "B", "C" };
            assignments.AssignRing(players, seed: 7);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aBefore));
            string targetOfA = aBefore.TargetId;
            Assert.IsTrue(assignments.TryGetAssignment(targetOfA, out AssignmentRecord victimBefore));
            string expectedNextTarget = victimBefore.TargetId;
            WeaponRuleType expectedNextRule = victimBefore.WeaponRule;

            Assert.IsTrue(assignments.HandleTargetTaggedOut("A", targetOfA));
            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aAfter));
            Assert.AreEqual(expectedNextTarget, aAfter.TargetId);
            Assert.AreEqual(expectedNextRule, aAfter.WeaponRule);
        }

        [Test]
        public void SafeZone_BlocksTagUntilLockdownStarts()
        {
            var zoneObj = new GameObject("FoodTable");
            zoneObj.transform.SetParent(root.transform);
            zoneObj.transform.position = Vector3.zero;
            safeZones.RegisterZone("FoodTable", zoneObj.transform, 3.0f);

            Assert.IsTrue(safeZones.IsPositionInSafeZone(new Vector3(1.5f, 0f, 0f)));
            Assert.IsFalse(safeZones.IsPositionInSafeZone(new Vector3(5.0f, 0f, 0f)));

            safeZones.StartLockdown(30f);
            Assert.IsTrue(safeZones.IsLockdownActive);
            Assert.IsFalse(safeZones.IsPositionInSafeZone(new Vector3(1.5f, 0f, 0f)));

            safeZones.Advance(31f);
            Assert.IsFalse(safeZones.IsLockdownActive);
            Assert.IsTrue(safeZones.IsPositionInSafeZone(new Vector3(1.5f, 0f, 0f)));
        }

        [Test]
        public void NoFaceSpray_BlocksWaterToolsOnHead()
        {
            var players = new[] { "A", "B", "C", "D", "E" };
            mission.StartMission(players, seed: 11);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aRec));
            TagOutcome outcome = mission.ProcessTagAttempt(
                "A",
                aRec.TargetId,
                new Vector3(10f, 0f, 10f),
                BodyZone.Head,
                ToolType.Pichkari,
                isFromBehind: false,
                travelMetres: 5.0f);

            Assert.AreEqual(TagOutcome.BlockedByNoFaceSpray, outcome);
        }

        [Test]
        public void SelfDefense_FreezesOwnHunterInsteadOfTaggingOut()
        {
            var players = new[] { "A", "B", "C" };
            mission.StartMission(players, seed: 19);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aRec));
            string hunter = "A";
            string target = aRec.TargetId;

            TagOutcome outcome = mission.ProcessTagAttempt(
                target,
                hunter,
                new Vector3(10f, 0f, 10f),
                BodyZone.Torso,
                ToolType.Pichkari,
                isFromBehind: false,
                travelMetres: 4.0f);

            Assert.AreEqual(TagOutcome.SelfDefenseFreeze, outcome);
            Assert.IsTrue(statuses.IsActive(hunter));
            Assert.IsTrue(statuses.IsFrozen(hunter));
            Assert.AreEqual(1, scores.GetSelfDefenseFreezes(target));
        }

        [Test]
        public void BountyClaim_GrantsShieldTokenWhichBlocksNextTag()
        {
            var players = new[] { "A", "B", "C", "D", "E" };
            mission.StartMission(players, seed: 23);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aRec));
            string targetA = aRec.TargetId;
            Assert.IsTrue(bounty.StartBounty(targetA, 180f));

            // Bounty allows any weapon rule.
            TagOutcome claim = mission.ProcessTagAttempt(
                "A",
                targetA,
                new Vector3(12f, 0f, 12f),
                BodyZone.Torso,
                ToolType.WaterBalloon,
                isFromBehind: false,
                travelMetres: 6.0f);

            Assert.AreEqual(TagOutcome.ConfirmedBountyTag, claim);
            Assert.AreEqual(1, scores.GetConfirmedTags("A"));
            Assert.AreEqual(1, scores.GetBountyClaims("A"));
            Assert.IsTrue(statuses.TryGetStatus("A", out ColorStatusSystem.StatusEntry aStatus));
            Assert.AreEqual(1, aStatus.ShieldTokens);

            // Now A is in the Final-4 Purge (4 players left). Another player tags A -> blocked by Shield Token.
            Assert.IsTrue(mission.IsPurgeActive);
            string attacker = mission.ActiveParticipants[0] == "A" ? mission.ActiveParticipants[1] : mission.ActiveParticipants[0];
            TagOutcome blocked = mission.ProcessTagAttempt(
                attacker,
                "A",
                new Vector3(12f, 0f, 12f),
                BodyZone.Torso,
                ToolType.Pouch,
                isFromBehind: false,
                travelMetres: 2.0f);

            Assert.AreEqual(TagOutcome.BlockedByShieldToken, blocked);
            Assert.IsTrue(statuses.IsActive("A"));
        }

        [Test]
        public void EvaluateWeaponRule_ChecksSpecialCardsAccurately()
        {
            Assert.IsTrue(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheWhisperStealth, ToolType.Pouch, BodyZone.Head, true, 1.0f, false));
            Assert.IsFalse(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheWhisperStealth, ToolType.Pouch, BodyZone.Head, false, 1.0f, false));

            Assert.IsTrue(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheSniperRange, ToolType.Pichkari, BodyZone.Torso, false, 3.5f, false));
            Assert.IsFalse(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheSniperRange, ToolType.Pichkari, BodyZone.Torso, false, 2.0f, false));

            Assert.IsTrue(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheSaboteurTrap, ToolType.Pouch, BodyZone.Torso, false, 1.0f, true));
            Assert.IsFalse(MissionDirector.EvaluateWeaponRule(WeaponRuleType.TheSaboteurTrap, ToolType.Pouch, BodyZone.Torso, false, 1.0f, false));
        }

        [Test]
        public void WeaponSwap_ExchangesRulesBetweenClosestParticipants()
        {
            var players = new[] { "A", "B", "C", "D" };
            assignments.AssignRing(players, seed: 5);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aBefore));
            Assert.IsTrue(assignments.TryGetAssignment("B", out AssignmentRecord bBefore));

            var positions = new Dictionary<string, Vector3>
            {
                { "A", new Vector3(0f, 0f, 0f) },
                { "B", new Vector3(1f, 0f, 0f) },
                { "C", new Vector3(10f, 0f, 0f) },
                { "D", new Vector3(11f, 0f, 0f) }
            };

            assignments.SwapWeaponsWithClosest(positions);

            Assert.IsTrue(assignments.TryGetAssignment("A", out AssignmentRecord aAfter));
            Assert.IsTrue(assignments.TryGetAssignment("B", out AssignmentRecord bAfter));
            Assert.AreEqual(bBefore.WeaponRule, aAfter.WeaponRule);
            Assert.AreEqual(aBefore.WeaponRule, bAfter.WeaponRule);
        }
    }
}
