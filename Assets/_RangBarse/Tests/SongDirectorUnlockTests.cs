using NUnit.Framework;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies the updated tool unlock schedule:
    /// 0-10 s Dust (Pouch only), 10-60 s Water (+Stream, +Balloon), 60-180 s Festival (+Bucket).
    /// </summary>
    public class SongDirectorUnlockTests
    {
        private GameObject root;
        private GameManager gameManager;
        private SongDirector director;
        private ToolController tools;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestSongDirectorRoot");
            gameManager = root.AddComponent<GameManager>();
            director = root.AddComponent<SongDirector>();
            tools = root.AddComponent<ToolController>();
            director.ConfigureReferences(gameManager, tools, null, null, null);
            gameManager.SetState(GameState.Dust, true);
            director.ResetSong();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void DustPhase_StartsWithPouchOnly()
        {
            Assert.AreEqual(GameState.Dust, gameManager.CurrentState);
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Pouch));
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.Pichkari));
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.WaterBalloon));
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.Bucket));
        }

        [Test]
        public void At10Seconds_StreamAndBalloonUnlock_BucketStaysLocked()
        {
            director.Advance(9.9f, false);
            Assert.AreEqual(GameState.Dust, gameManager.CurrentState);
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.Pichkari));
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.WaterBalloon));

            director.Advance(0.2f, false);
            Assert.AreEqual(GameState.Water, gameManager.CurrentState);
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Pouch));
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Pichkari));
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.WaterBalloon));
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.Bucket));
        }

        [Test]
        public void At60Seconds_BucketUnlocksAndFestivalStarts()
        {
            director.Advance(10.0f, false);
            Assert.AreEqual(GameState.Water, gameManager.CurrentState);

            director.Advance(49.9f, false);
            Assert.AreEqual(GameState.Water, gameManager.CurrentState);
            Assert.IsFalse(tools.IsToolUnlocked(ToolType.Bucket));

            director.Advance(0.2f, false);
            Assert.AreEqual(GameState.Festival, gameManager.CurrentState);
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Pouch));
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Pichkari));
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.WaterBalloon));
            Assert.IsTrue(tools.IsToolUnlocked(ToolType.Bucket));
        }

        [Test]
        public void At180Seconds_MatchEndsToPhotoThenResults()
        {
            director.Advance(10.0f, false);
            director.Advance(50.0f, false);
            director.Advance(120.0f, false);
            Assert.AreEqual(GameState.Photo, gameManager.CurrentState);

            director.Advance(SongDirector.PhotoDurationSeconds + 0.1f, false);
            Assert.AreEqual(GameState.Results, gameManager.CurrentState);
        }

        [Test]
        public void ToolsSwitchWithSelectToolWhenUnlocked()
        {
            director.Advance(10.0f, false);
            tools.SelectTool(ToolType.Pichkari);
            Assert.AreEqual(ToolType.Pichkari, tools.ActiveTool);

            tools.SelectTool(ToolType.WaterBalloon);
            Assert.AreEqual(ToolType.WaterBalloon, tools.ActiveTool);

            // Bucket still locked at 10 s -> fires OnLockedToolAttempted
            ToolType attempted = ToolType.Pouch;
            tools.OnLockedToolAttempted += t => attempted = t;
            tools.SelectTool(ToolType.Bucket);
            Assert.AreEqual(ToolType.WaterBalloon, tools.ActiveTool);
            Assert.AreEqual(ToolType.Bucket, attempted);

            director.Advance(50.0f, false);
            tools.SelectTool(ToolType.Bucket);
            Assert.AreEqual(ToolType.Bucket, tools.ActiveTool);

            tools.SelectTool(ToolType.Pouch);
            Assert.AreEqual(ToolType.Pouch, tools.ActiveTool);
        }
    }
}
