using NUnit.Framework;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Deterministic EditMode unit tests verifying local save corruption recovery,
    /// progression unlocks, Colour Challenges win/lose/timeout, Interactive Tutorial progression,
    /// and anti-soft-lock flow controller transitions.
    /// </summary>
    public class ExperienceAndSaveTests
    {
        private GameObject tempHost;

        [SetUp]
        public void SetUp()
        {
            ProgressionStore.ResetAll();
            tempHost = new GameObject("ExperienceTestHost");
        }

        [TearDown]
        public void TearDown()
        {
            if (tempHost != null)
            {
                Object.DestroyImmediate(tempHost);
            }
            ProgressionStore.ResetAll();
        }

        [Test]
        public void SaveSystem_RecoversGracefullyFromCorruptedOrEmptyJson()
        {
            ProgressionSaveData empty = ProgressionStore.TryParseOrRecover(string.Empty);
            ProgressionSaveData corrupt = ProgressionStore.TryParseOrRecover("{not-valid-json!!!");

            Assert.IsNotNull(empty);
            Assert.IsNotNull(corrupt);
            Assert.GreaterOrEqual(empty.UnlockedCosmetics.Count, 1);
            Assert.GreaterOrEqual(corrupt.UnlockedCosmetics.Count, 1);
            Assert.AreEqual(0, corrupt.TotalMatchesPlayed);
        }

        [Test]
        public void Progression_TracksStatsBestScoresAchievementsCosmeticsAndMastery()
        {
            ProgressionStore.RecordMatchResult(
                GameModeType.SecretColourWar, true, 3, 250, 45, 30, 88f);
            for (int i = 0; i < 10; i++)
            {
                ProgressionStore.RecordWeaponUse(5);
            }

            Assert.AreEqual(1, ProgressionStore.Data.TotalMatchesPlayed);
            Assert.AreEqual(1, ProgressionStore.Data.TotalVictories);
            Assert.AreEqual(250, ProgressionStore.Data.BestRangScore);
            Assert.IsTrue(ProgressionStore.HasAchievement("FestivalChampion"));
            Assert.IsTrue(ProgressionStore.HasAchievement("StyleIcon"));
            Assert.IsTrue(ProgressionStore.HasAchievement("WeaponSpecialist"));
            Assert.IsTrue(ProgressionStore.HasCosmetic("MarigoldCrownTrim"));
            Assert.AreEqual(10, ProgressionStore.GetWeaponUses(5));
        }

        [Test]
        public void ColourChallenges_WinLoseAndTimeoutNeverSoftLock()
        {
            ColourChallengeDirector dir = tempHost.AddComponent<ColourChallengeDirector>();

            dir.StartChallenge(ColourChallengeType.BalloonAccuracy);
            dir.RecordProgress(5);
            Assert.IsTrue(dir.IsComplete);
            Assert.IsTrue(dir.IsVictory);

            dir.StartChallenge(ColourChallengeType.StealthMission);
            dir.FailChallenge();
            Assert.IsTrue(dir.IsComplete);
            Assert.IsFalse(dir.IsVictory);

            dir.StartChallenge(ColourChallengeType.TimedTargetTagging);
            dir.Tick(999f);
            Assert.IsTrue(dir.IsComplete);
            Assert.IsFalse(dir.IsVictory);
            Assert.AreEqual(0f, dir.RemainingSeconds);
        }

        [Test]
        public void InteractiveTutorial_CompletesAllNineStepsAndUnlocksBadge()
        {
            InteractiveTutorialDirector tut = tempHost.AddComponent<InteractiveTutorialDirector>();
            bool finished = false;
            tut.OnTutorialCompleted += () => finished = true;

            tut.StartTutorial(null, null, null, null, null, null);
            for (int i = 0; i < 9; i++)
            {
                tut.AdvanceStep();
            }

            Assert.IsTrue(finished);
            Assert.IsFalse(tut.IsActive);
            Assert.IsTrue(ProgressionStore.Data.TutorialCompleted);
            Assert.IsTrue(ProgressionStore.HasAchievement("CourtyardGraduate"));
        }

        [Test]
        public void ExperienceFlowController_CompletesCleanlyToResults()
        {
            GameExperienceFlowController flow = tempHost.AddComponent<GameExperienceFlowController>();
            flow.SelectMode(GameModeType.SecretColourWar);
            flow.EnterStage(GameExperienceFlowController.FlowStage.MissionBriefing);
            flow.EnterStage(GameExperienceFlowController.FlowStage.Match);
            flow.EnterStage(GameExperienceFlowController.FlowStage.DynamicEvents);
            flow.EnterStage(GameExperienceFlowController.FlowStage.FinalDuel);
            flow.CompleteMatchToResults();

            Assert.AreEqual(GameExperienceFlowController.FlowStage.Results, flow.CurrentStage);
        }
    }
}
