using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests verifying the 100m x 100m Holi Festival Neighbourhood layout invariants:
    /// all 10 districts present, 12 well-separated spawns, 24 tactical cover points,
    /// 4 refill stations, valid playable bounds, and nearest-station lookup accuracy.
    /// </summary>
    public class HoliArenaLayoutTests
    {
        [Test]
        public void AllTenDistricts_AreUniqueAndWithinBounds()
        {
            Assert.AreEqual(10, HoliArenaLayout.Districts.Length);

            HashSet<HoliArenaDistrict> seen = new HashSet<HoliArenaDistrict>();
            for (int i = 0; i < HoliArenaLayout.Districts.Length; i++)
            {
                HoliDistrictInfo info = HoliArenaLayout.Districts[i];
                Assert.IsTrue(seen.Add(info.District), $"Duplicate district: {info.District}");
                Assert.IsNotEmpty(info.DisplayName);
                Assert.LessOrEqual(Mathf.Abs(info.Center.x), HoliArenaLayout.ArenaHalfExtent);
                Assert.LessOrEqual(Mathf.Abs(info.Center.z), HoliArenaLayout.ArenaHalfExtent);
            }
        }

        [Test]
        public void SpawnPoints_ProvideTwelveWellSeparatedCompetitorPositions()
        {
            Assert.AreEqual(12, HoliArenaLayout.SpawnPoints.Length);

            for (int i = 0; i < HoliArenaLayout.SpawnPoints.Length; i++)
            {
                Vector3 a = HoliArenaLayout.SpawnPoints[i];
                Assert.LessOrEqual(Mathf.Abs(a.x), HoliArenaLayout.PlayableBoundary);
                Assert.LessOrEqual(Mathf.Abs(a.z), HoliArenaLayout.PlayableBoundary);

                for (int j = i + 1; j < HoliArenaLayout.SpawnPoints.Length; j++)
                {
                    float dist = Vector3.Distance(a, HoliArenaLayout.SpawnPoints[j]);
                    Assert.GreaterOrEqual(dist, 5.0f, $"Spawns {i} and {j} are too close ({dist:F2}m).");
                }
            }
        }

        [Test]
        public void CoverPoints_ProvideTwentyFourPositionsWithinArena()
        {
            Assert.AreEqual(24, HoliArenaLayout.CoverPoints.Length);
            for (int i = 0; i < HoliArenaLayout.CoverPoints.Length; i++)
            {
                Vector3 p = HoliArenaLayout.CoverPoints[i];
                Assert.LessOrEqual(Mathf.Abs(p.x), HoliArenaLayout.PlayableBoundary);
                Assert.LessOrEqual(Mathf.Abs(p.z), HoliArenaLayout.PlayableBoundary);
            }
        }

        [Test]
        public void RefillStations_ProvideFourStationsAndNearestLookupMatches()
        {
            Assert.AreEqual(4, HoliArenaLayout.RefillStationPositions.Length);
            Assert.AreEqual(Vector3.zero, HoliArenaLayout.GetNearestRefillStation(new Vector3(1f, 0f, 1f)));
            Assert.AreEqual(HoliArenaLayout.RefillStationPositions[1], HoliArenaLayout.GetNearestRefillStation(new Vector3(28f, 0f, 3f)));
            Assert.AreEqual(HoliArenaLayout.RefillStationPositions[2], HoliArenaLayout.GetNearestRefillStation(new Vector3(-25f, 0f, -21f)));
            Assert.AreEqual(HoliArenaLayout.RefillStationPositions[3], HoliArenaLayout.GetNearestRefillStation(new Vector3(1f, 0f, 26f)));
        }
    }
}
