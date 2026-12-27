using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests covering dust wake threshold, owner replacement, emptying after wake,
    /// drip anchor chains, surfacesCrossed counting, and telegraph lead time guarantees.
    /// </summary>
    public class PigmentAndDripTests
    {
        private readonly List<GameObject> created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < created.Count; i++)
            {
                if (created[i] != null)
                {
                    Object.DestroyImmediate(created[i]);
                }
            }
            created.Clear();
        }

        private GameObject CreateTempObject(string name)
        {
            GameObject go = new GameObject(name);
            created.Add(go);
            return go;
        }

        [Test]
        public void AddDust_ClampsToOneAndReplacesOwnerWithLatestThrower()
        {
            PigmentLayer layer = CreateTempObject("ClothSurface").AddComponent<PigmentLayer>();

            layer.AddDust(0.34f, RangColor.Magenta, "You");
            Assert.AreEqual(0.34f, layer.DustAmount, 0.0001f);
            Assert.AreEqual(RangColor.Magenta, layer.DustColor);
            Assert.AreEqual("You", layer.OwnerId);

            layer.AddDust(0.34f, RangColor.Yellow, "Cousin");
            Assert.AreEqual(0.68f, layer.DustAmount, 0.0001f);
            Assert.AreEqual(RangColor.Yellow, layer.DustColor);
            Assert.AreEqual("Cousin", layer.OwnerId);

            layer.AddDust(0.6f, RangColor.Blue, "Mira");
            Assert.AreEqual(1.0f, layer.DustAmount, 0.0001f);
            Assert.AreEqual(RangColor.Blue, layer.DustColor);
            Assert.AreEqual("Mira", layer.OwnerId);
        }

        [Test]
        public void Wet_BelowThresholdDoesNotWake_AtOrAboveThresholdWakesOnce()
        {
            PigmentLayer layer = CreateTempObject("BalconyLip").AddComponent<PigmentLayer>();
            layer.AddDust(0.34f, RangColor.Green, "Uncle");

            int wakeCount = 0;
            PigmentWakeEvent? lastWake = null;
            layer.OnWoken += evt =>
            {
                wakeCount++;
                lastWake = evt;
            };

            bool wokeFirst = layer.Wet(0.49f);
            Assert.IsFalse(wokeFirst);
            Assert.AreEqual(0, wakeCount);
            Assert.AreEqual(0.34f, layer.DustAmount, 0.0001f);

            bool wokeSecond = layer.Wet(0.01f);
            Assert.IsTrue(wokeSecond);
            Assert.AreEqual(1, wakeCount);
            Assert.IsTrue(lastWake.HasValue);
            Assert.AreEqual(RangColor.Green, lastWake.Value.Color);
            Assert.AreEqual("Uncle", lastWake.Value.OwnerId);
            Assert.AreEqual(0.34f, lastWake.Value.PreviousDustAmount, 0.0001f);
        }

        [Test]
        public void Wet_EmptiesSurfaceAfterWakeAndDoesNotReWakeWithoutNewDust()
        {
            PigmentLayer layer = CreateTempObject("ClothSurface").AddComponent<PigmentLayer>();
            layer.AddDust(0.68f, RangColor.Magenta, "You");

            int wakeCount = 0;
            layer.OnWoken += _ => wakeCount++;

            bool woke = layer.Wet(0.5f);
            Assert.IsTrue(woke);
            Assert.AreEqual(0f, layer.DustAmount, 0.0001f);
            Assert.AreEqual(0f, layer.Wetness, 0.0001f);
            Assert.AreEqual(RangColor.None, layer.DustColor);
            Assert.AreEqual(string.Empty, layer.OwnerId);

            bool wokeAgain = layer.Wet(1.0f);
            Assert.IsFalse(wokeAgain);
            Assert.AreEqual(1, wakeCount);
        }

        [Test]
        public void Wet_DryCleanSurfaceDoesNotWake()
        {
            PigmentLayer layer = CreateTempObject("CleanSurface").AddComponent<PigmentLayer>();

            int wakeCount = 0;
            layer.OnWoken += _ => wakeCount++;

            bool woke = layer.Wet(1.0f);
            Assert.IsFalse(woke);
            Assert.AreEqual(0, wakeCount);
        }

        [Test]
        public void DripAnchor_BuildChainCountsSourceIntermediateAndGroundAnchors()
        {
            DripAnchor balconyLip = CreateTempObject("BalconyLipAnchor").AddComponent<DripAnchor>();
            DripAnchor cloth = CreateTempObject("ClothAnchor").AddComponent<DripAnchor>();
            DripAnchor ground = CreateTempObject("GroundAnchor").AddComponent<DripAnchor>();

            balconyLip.Configure(null, false, cloth);
            cloth.Configure(null, false, ground);
            ground.Configure(null, true);

            List<DripAnchor> chain = new List<DripAnchor>();
            balconyLip.BuildChain(chain);
            Assert.AreEqual(3, DripPath.CountSurfacesCrossed(chain));
            Assert.AreSame(balconyLip, chain[0]);
            Assert.AreSame(cloth, chain[1]);
            Assert.AreSame(ground, chain[2]);

            cloth.BuildChain(chain);
            Assert.AreEqual(2, DripPath.CountSurfacesCrossed(chain));

            ground.BuildChain(chain);
            Assert.AreEqual(1, DripPath.CountSurfacesCrossed(chain));
        }

        [Test]
        public void DripAnchor_BuildChainPreventsCycles()
        {
            DripAnchor a = CreateTempObject("AnchorA").AddComponent<DripAnchor>();
            DripAnchor b = CreateTempObject("AnchorB").AddComponent<DripAnchor>();
            a.Configure(null, false, b);
            b.Configure(null, false, a);

            List<DripAnchor> chain = new List<DripAnchor>();
            a.BuildChain(chain);

            Assert.AreEqual(2, chain.Count);
            Assert.AreEqual(2, DripPath.CountSurfacesCrossed(chain));
        }

        [Test]
        public void DripPath_LengthensFirstSegmentWhenFallIsShorterThanMinTelegraphLead()
        {
            List<Vector3> shortPositions = new List<Vector3>
            {
                new Vector3(0f, 1.0f, 0f),
                new Vector3(0f, 0.5f, 0f),
                new Vector3(0f, 0.0f, 0f)
            };
            List<float> durations = new List<float>();

            DripPath.ComputeTiming(
                shortPositions,
                floorHeight: 4.0f,
                secondsPerFloor: 0.6f,
                speedMultiplier: 1.5f,
                minTelegraphLeadTime: 0.4f,
                durations,
                out float totalPathLength,
                out float totalDuration);

            Assert.AreEqual(1.0f, totalPathLength, 0.0001f);
            Assert.GreaterOrEqual(totalDuration, 0.4f - 0.0001f);
            Assert.AreEqual(2, durations.Count);
            Assert.Greater(durations[0], durations[1], "First segment should be lengthened to meet minimum telegraph lead.");
        }
    }
}
