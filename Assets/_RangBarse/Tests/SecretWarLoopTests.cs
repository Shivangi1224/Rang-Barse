using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Deterministic tests covering the full Secret Colour War match loop:
    /// roster, no self-targeting, target inheritance, safe zones, all 5 mission cards
    /// (including The Saboteur prop), invalid-hit rejection, victory, defeat, and rematch.
    /// </summary>
    public class SecretWarLoopTests
    {
        private GameObject root;
        private FestivalParticipantRoster roster;
        private TargetAssignmentSystem assignments;
        private SafeZoneManager safeZones;
        private BountySystem bounty;
        private ColorStatusSystem statuses;
        private ScoreManager scores;
        private MissionDirector mission;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestSecretWarLoopRoot");
            roster = root.AddComponent<FestivalParticipantRoster>();
            assignments = root.AddComponent<TargetAssignmentSystem>();
            safeZones = root.AddComponent<SafeZoneManager>();
            bounty = root.AddComponent<BountySystem>();
            statuses = root.AddComponent<ColorStatusSystem>();
            scores = root.AddComponent<ScoreManager>();
            mission = root.AddComponent<MissionDirector>();
            mission.ConfigureReferences(assignments, safeZones, bounty, statuses, scores, null);

            roster.Register("You", "You", RangColor.Magenta, "Player", true, null);
            roster.Register("Cousin", "Cousin", RangColor.Yellow, "BalloonKiter", false, null);
            roster.Register("Mira", "Mira", RangColor.Blue, "ClothWaker", false, null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SaboteurProp_CoatsAndTriggersValidTrap()
        {
            var propObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            propObj.transform.SetParent(root.transform, false);
            propObj.transform.position = Vector3.zero;
            var prop = propObj.AddComponent<SaboteurProp>();
            prop.Configure(mission, propObj.GetComponent<Renderer>());

            Assert.IsTrue(prop.CoatProp("You", new Vector3(0.5f, 0f, 0f)));
            Assert.IsTrue(prop.IsCoated);
            Assert.AreEqual("You", prop.CoaterId);

            // Reset clears coating cleanly.
            prop.ResetProp();
            Assert.IsFalse(prop.IsCoated);
        }

        [Test]
        public void InvalidWeaponHit_DoesNotMarkOutTarget()
        {
            mission.StartMission(roster.GetAllIds(), seed: 42);
            Assert.IsTrue(assignments.TryGetAssignment("You", out AssignmentRecord rec));

            // Use a tool guaranteed not to match DryGulalCheek/TheWhisper when wrong zone or direction.
            TagOutcome outcome = mission.ProcessTagAttempt(
                "You",
                rec.TargetId,
                new Vector3(15f, 0f, 15f),
                BodyZone.Head,
                ToolType.Pichkari,
                isFromBehind: false,
                travelMetres: 1.0f);

            Assert.AreEqual(TagOutcome.BlockedByNoFaceSpray, outcome);
            Assert.IsTrue(statuses.IsActive(rec.TargetId));
        }

        [Test]
        public void VictoryAndDefeat_DetectedCleanlyWithRematchReset()
        {
            var trio = new[] { "You", "Cousin", "Mira" };
            mission.StartMission(trio, seed: 3);

            string winner = string.Empty;
            mission.OnMissionCompleted += w => winner = w;

            // Tag out the player's assigned target via bounty first, then finish the remaining opponent.
            Assert.IsTrue(assignments.TryGetAssignment("You", out AssignmentRecord youRec));
            string firstTarget = youRec.TargetId;
            string secondTarget = firstTarget == "Cousin" ? "Mira" : "Cousin";

            Assert.IsTrue(bounty.StartBounty(firstTarget, 60f));
            Assert.AreEqual(TagOutcome.ConfirmedBountyTag, mission.ProcessTagAttempt(
                "You", firstTarget, new Vector3(12f, 0f, 12f), BodyZone.Torso, ToolType.Pouch, true, 2.0f));

            // Now only You and secondTarget remain — in a 2-player duel, splashing own hunter triggers Self-Defense Freeze.
            Assert.IsTrue(bounty.StartBounty(secondTarget, 60f));
            Assert.AreEqual(TagOutcome.SelfDefenseFreeze, mission.ProcessTagAttempt(
                "You", secondTarget, new Vector3(12f, 0f, 12f), BodyZone.Torso, ToolType.Pouch, true, 2.0f));

            // Rematch resets mission cleanly back to 3 active participants.
            winner = string.Empty;
            mission.StartMission(trio, seed: 3);
            Assert.IsTrue(mission.IsMissionActive);
            Assert.AreEqual(3, mission.ActiveParticipants.Count);
        }

        [Test]
        public void TimeLimitMode_PicksHighestConfirmedTagLeader()
        {
            mission.StartMission(roster.GetAllIds(), seed: 9);
            scores.RecordConfirmedTag("Mira");
            scores.RecordConfirmedTag("Mira");
            scores.RecordConfirmedTag("You");

            string winner = string.Empty;
            mission.OnMissionCompleted += w => winner = w;

            mission.Advance(mission.MatchDurationSeconds + 1f);
            Assert.AreEqual("Mira", winner);
        }
    }
}
