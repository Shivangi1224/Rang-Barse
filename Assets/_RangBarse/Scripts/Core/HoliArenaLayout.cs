using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Identifies the ten interconnected combat districts inside the 100m x 100m
    /// Rang Barse: Holi Battlegrounds neighbourhood arena.
    /// </summary>
    public enum HoliArenaDistrict
    {
        FestivalSquare,
        ResidentialStreets,
        ColourBazaar,
        HaveliComplex,
        RooftopRoutes,
        PerformanceStage,
        WaterRefillStations,
        GardenArea,
        FoodStreet,
        NarrowTacticalAlleys
    }

    /// <summary>
    /// Metadata describing a named combat district within the 100m x 100m arena.
    /// </summary>
    public readonly struct HoliDistrictInfo
    {
        public readonly HoliArenaDistrict District;
        public readonly string DisplayName;
        public readonly Vector3 Center;
        public readonly Vector2 HalfSize;

        public HoliDistrictInfo(HoliArenaDistrict district, string displayName, Vector3 center, Vector2 halfSize)
        {
            District = district;
            DisplayName = displayName;
            Center = center;
            HalfSize = halfSize;
        }
    }

    /// <summary>
    /// Single source of truth for the interconnected 100m x 100m Holi Festival Neighbourhood layout
    /// shared by the Editor builder, <see cref="HoliBattlegroundsBootstrap"/>, AI navigation, and tests.
    /// Keeps all decorative fabrics non-scorable; combat is strictly competitor-vs-competitor.
    /// </summary>
    public static class HoliArenaLayout
    {
        public const float ArenaSize = 100f;
        public const float ArenaHalfExtent = 48f;
        public const float PlayableBoundary = 46f;
        public const float RooftopHeight = 4.2f;
        public const float StageHeight = 1.1f;
        public const string RootObjectName = "HoliNeighbourhood_100m";

        /// <summary>Named positions of the ten interconnected neighbourhood districts.</summary>
        public static readonly HoliDistrictInfo[] Districts =
        {
            new HoliDistrictInfo(HoliArenaDistrict.FestivalSquare, "Main Holi Festival Square", new Vector3(0f, 0f, 0f), new Vector2(15f, 15f)),
            new HoliDistrictInfo(HoliArenaDistrict.HaveliComplex, "Haveli Complex", new Vector3(0f, 0f, 33f), new Vector2(20f, 12f)),
            new HoliDistrictInfo(HoliArenaDistrict.ColourBazaar, "Colour Bazaar", new Vector3(29f, 0f, 4f), new Vector2(13f, 16f)),
            new HoliDistrictInfo(HoliArenaDistrict.FoodStreet, "Food Street", new Vector3(-29f, 0f, 6f), new Vector2(13f, 15f)),
            new HoliDistrictInfo(HoliArenaDistrict.GardenArea, "Garden Area", new Vector3(-27f, 0f, -26f), new Vector2(15f, 14f)),
            new HoliDistrictInfo(HoliArenaDistrict.PerformanceStage, "Festival Performance Stage", new Vector3(0f, StageHeight, -31f), new Vector2(12f, 9f)),
            new HoliDistrictInfo(HoliArenaDistrict.ResidentialStreets, "Indian Residential Streets", new Vector3(29f, 0f, -27f), new Vector2(15f, 14f)),
            new HoliDistrictInfo(HoliArenaDistrict.RooftopRoutes, "Rooftop Routes", new Vector3(14f, RooftopHeight, 26f), new Vector2(10f, 8f)),
            new HoliDistrictInfo(HoliArenaDistrict.NarrowTacticalAlleys, "Narrow Tactical Alleys", new Vector3(-16f, 0f, 20f), new Vector2(8f, 10f)),
            new HoliDistrictInfo(HoliArenaDistrict.WaterRefillStations, "Water Refill Stations", new Vector3(0f, 0f, 0f), new Vector2(4f, 4f))
        };

        /// <summary>Four interactive water refill stations distributed fairly across the map.</summary>
        public static readonly Vector3[] RefillStationPositions =
        {
            new Vector3(0f, 0f, 0f),        // Central Festival Square well (named CentralWell)
            new Vector3(27f, 0f, 2f),       // Colour Bazaar station
            new Vector3(-26f, 0f, -22f),    // Garden Area fountain well
            new Vector3(0f, 0f, 25f)        // Haveli Complex north forecourt
        };

        /// <summary>Twelve balanced, clear spawn locations (index 0 is local player).</summary>
        public static readonly Vector3[] SpawnPoints =
        {
            new Vector3(0f, 0f, -13.5f),    // You (south Festival Square entrance facing Central Well & Haveli)
            new Vector3(-12.5f, 0f, 11.5f), // Cousin (NW square edge near alley)
            new Vector3(12.5f, 0f, 11.5f),  // Mira (NE square edge near rooftop stair)
            new Vector3(0f, 0f, 20.0f),     // Uncle (Haveli forecourt)
            new Vector3(22.0f, 0f, -4.0f),  // Rohan (Colour Bazaar west entry)
            new Vector3(-22.0f, 0f, 2.0f),  // Ananya (Food Street east entry)
            new Vector3(33.0f, 0f, 18.0f),  // Vikram (NE residential street)
            new Vector3(-31.0f, 0f, 21.0f), // Priya (NW residential lane)
            new Vector3(-21.0f, 0f, -29.0f),// Kabir (Garden north path)
            new Vector3(21.0f, 0f, -24.0f), // Neha (SE residential lane)
            new Vector3(34.0f, 0f, -14.0f), // Arjun (East flank avenue)
            new Vector3(-34.0f, 0f, -11.0f) // Diya (West flank lane)
        };

        /// <summary>Twenty-four tactical cover positions spanning street corners, stalls, garden, stage, and rooftops.</summary>
        public static readonly Vector3[] CoverPoints =
        {
            // Festival Square corners & central pillars
            new Vector3(-9.5f, 0f, -9.5f),
            new Vector3(9.5f, 0f, -9.5f),
            new Vector3(-9.5f, 0f, 9.5f),
            new Vector3(9.5f, 0f, 9.5f),
            new Vector3(-5.2f, 0f, 0.0f),
            new Vector3(5.2f, 0f, 0.0f),

            // Haveli Complex & forecourt
            new Vector3(-11.0f, 0f, 23.0f),
            new Vector3(11.0f, 0f, 23.0f),
            new Vector3(-6.0f, 0f, 29.0f),
            new Vector3(6.0f, 0f, 29.0f),

            // Colour Bazaar
            new Vector3(20.5f, 0f, 8.5f),
            new Vector3(28.0f, 0f, 11.5f),
            new Vector3(34.0f, 0f, -2.5f),
            new Vector3(24.5f, 0f, -10.5f),

            // Food Street
            new Vector3(-20.5f, 0f, 10.5f),
            new Vector3(-30.5f, 0f, 13.0f),
            new Vector3(-33.5f, 0f, -2.0f),
            new Vector3(-23.0f, 0f, -8.5f),

            // Garden Area & Performance Stage
            new Vector3(-19.5f, 0f, -22.5f),
            new Vector3(-32.0f, 0f, -28.0f),
            new Vector3(-11.5f, 0f, -27.0f),
            new Vector3(11.5f, 0f, -27.0f),

            // Residential Streets & Rooftop Vantage
            new Vector3(26.5f, 0f, -22.5f),
            new Vector3(-14.5f, 0f, 17.5f)
        };

        /// <summary>Returns the nearest refill station position to the supplied world coordinate.</summary>
        public static Vector3 GetNearestRefillStation(Vector3 worldPos)
        {
            Vector3 nearest = RefillStationPositions[0];
            float bestDistSq = (worldPos - nearest).sqrMagnitude;
            for (int i = 1; i < RefillStationPositions.Length; i++)
            {
                float dSq = (worldPos - RefillStationPositions[i]).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    nearest = RefillStationPositions[i];
                }
            }
            return nearest;
        }
    }
}
