using System.Collections.Generic;
using RangBarse.AI;
using RangBarse.Core;
using RangBarse.Tools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RangBarse.Editor
{
    /// <summary>
    /// Editor-only environment builder that replaces the primitive geometric Courtyard with a dense,
    /// interconnected 100m x 100m Indian Holi Festival Neighbourhood built from textured Synty Studios
    /// buildings, shops, stalls, doors, windows, stairs, rooftop decks, trees, planters, furniture,
    /// and wells — upgraded to URP Lit with GPU Instancing, static batching, LOD distance culling,
    /// custom sandstone/rangoli/toran textures, warm daylight, probes, and a freshly baked NavMesh.
    /// Keeps <c>Assets/SyntyStudios/</c> untouched and git-ignored, with zero cloth-painting objectives.
    /// </summary>
    public static class HoliNeighbourhoodBuilder
    {
        private const string NavMeshAssetPath = "Assets/_RangBarse/Data/Courtyard_100m_NavMesh.asset";
        private const string VolumeProfilePath = "Assets/_RangBarse/Data/Courtyard_VolumeProfile.asset";
        private const string GeneratedMatDir = "Assets/_RangBarse/Materials/Neighbourhood";

        private const string CityBase = "Assets/SyntyStudios/PolygonCity/Prefabs/";
        private const string AdvBase = "Assets/SyntyStudios/PolygonAdventure/Prefabs/";
        private const string KniBase = "Assets/SyntyStudios/PolygonKnights/Prefabs/";

        private static readonly string[] LegacyObjectsToHide =
        {
            "Graybox_Courtyard",
            "HaveliArtDressing",
            "FestivalProps",
            "BalconyLipPigments",
            "DripSystem",
            "DripGroundAnchors"
        };

        // Warm Jaipur/Jodhpur-inspired facade tints (multiplied gently over original textured atlases).
        private static readonly UnityEngine.Color TintWarmSand = new UnityEngine.Color(1.00f, 0.94f, 0.85f);
        private static readonly UnityEngine.Color TintJaipurPink = new UnityEngine.Color(1.00f, 0.80f, 0.78f);
        private static readonly UnityEngine.Color TintSaffronGold = new UnityEngine.Color(1.00f, 0.86f, 0.64f);
        private static readonly UnityEngine.Color TintIvoryCream = new UnityEngine.Color(0.98f, 0.97f, 0.93f);
        private static readonly UnityEngine.Color TintMintLime = new UnityEngine.Color(0.84f, 0.97f, 0.86f);
        private static readonly UnityEngine.Color TintSkyIndigo = new UnityEngine.Color(0.80f, 0.90f, 1.00f);

        private static readonly UnityEngine.Color[] GulalPalette =
        {
            new UnityEngine.Color(0.94f, 0.14f, 0.50f), // Magenta gulal
            new UnityEngine.Color(0.99f, 0.80f, 0.12f), // Turmeric yellow
            new UnityEngine.Color(0.10f, 0.62f, 0.92f), // Peacock blue
            new UnityEngine.Color(0.98f, 0.44f, 0.08f), // Marigold saffron
            new UnityEngine.Color(0.18f, 0.74f, 0.34f)  // Spring green
        };

        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, GameObject> PrefabCache = new Dictionary<string, GameObject>();

        [MenuItem("Rang Barse/Art/Build 100m Holi Festival Neighbourhood")]
        public static void BuildNeighbourhood()
        {
            MaterialCache.Clear();
            PrefabCache.Clear();
            HoliNeighbourhoodTextures.EnsureAllTextures();

            if (!AssetDatabase.IsValidFolder(GeneratedMatDir))
            {
                AssetDatabase.CreateFolder("Assets/_RangBarse/Materials", "Neighbourhood");
            }

            // Remove previous generated root so rebuilds are completely idempotent.
            GameObject existing = GameObject.Find(HoliArenaLayout.RootObjectName);
            if (existing != null)
            {
                Undo.DestroyObjectImmediate(existing);
            }

            // Hide legacy primitive courtyard & retired cloth-drip props (preserved safely for rollback).
            ToggleLegacyObjects(false);

            GameObject root = new GameObject(HoliArenaLayout.RootObjectName);
            Undo.RegisterCreatedObjectUndo(root, "Build 100m Holi Festival Neighbourhood");

            BuildGroundAndStreets(root.transform);
            BuildFestivalSquare(root.transform);
            BuildHaveliComplex(root.transform);
            BuildRooftopRoutes(root.transform);
            BuildColourBazaar(root.transform);
            BuildFoodStreet(root.transform);
            BuildGardenArea(root.transform);
            BuildPerformanceStage(root.transform);
            BuildResidentialStreetsAndPerimeter(root.transform);
            BuildNarrowTacticalAlleys(root.transform);
            BuildRefillStations(root.transform);
            BuildFestiveOverheadDressing(root.transform);
            BuildAmbientFestivalParticles(root.transform);
            ConfigureLightingAndProbes(root.transform);
            PositionPlayerForNewMap();
            BakeNavMesh(root);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("[HoliNeighbourhoodBuilder] Built 100m x 100m Indian Holi Festival Neighbourhood, upgraded URP materials, configured lighting/probes, and baked Courtyard_100m_NavMesh.asset.");
        }

        [MenuItem("Rang Barse/Art/Upgrade Neighbourhood Normal Maps")]
        public static void UpgradeNeighbourhoodNormalMaps()
        {
            HoliNeighbourhoodTextures.EnsureAllTextures();
            ApplyNormalToExistingMaterial("Mat_NB_PlazaSandstone", HoliNeighbourhoodTextures.SandstonePlazaNormalPath, new Vector2(18f, 18f), 1.0f);
            ApplyNormalToExistingMaterial("Mat_NB_TerraceSandstone", HoliNeighbourhoodTextures.SandstonePlazaNormalPath, new Vector2(2f, 2f), 1.0f);
            ApplyNormalToExistingMaterial("Mat_NB_StreetCobble", HoliNeighbourhoodTextures.StreetCobbleNormalPath, new Vector2(4f, 14f), 1.15f);
            ApplyNormalToExistingMaterial("Mat_NB_StreetCobbleCross", HoliNeighbourhoodTextures.StreetCobbleNormalPath, new Vector2(14f, 4f), 1.15f);
            ApplyNormalToExistingMaterial("Mat_NB_GardenGrass", HoliNeighbourhoodTextures.GardenGrassNormalPath, new Vector2(8f, 8f), 0.75f);
            ApplyNormalToExistingMaterial("Mat_NB_TerracottaDeck", HoliNeighbourhoodTextures.TerracottaRoofNormalPath, new Vector2(5f, 4f), 1.0f);
            ApplyNormalToExistingMaterial("Mat_NB_TerraceTrim", HoliNeighbourhoodTextures.TerracottaRoofNormalPath, new Vector2(3f, 1f), 1.0f);
            ApplyNormalToExistingMaterial("Mat_NB_StageWood", HoliNeighbourhoodTextures.TerracottaRoofNormalPath, new Vector2(3f, 2f), 0.9f);
            AssetDatabase.SaveAssets();
            Debug.Log("[HoliNeighbourhoodBuilder] Generated and wired PBR normal maps onto all 8 neighbourhood surface materials.");
        }

        private static void ApplyNormalToExistingMaterial(string matName, string normalPath, Vector2 tiling, float bumpScale)
        {
            string path = GeneratedMatDir + "/" + matName + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Texture normal = AssetDatabase.LoadAssetAtPath<Texture>(normalPath);
            if (mat == null || normal == null) return;
            mat.SetTexture("_BumpMap", normal);
            mat.SetTextureScale("_BumpMap", tiling);
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(mat);
        }

        [MenuItem("Rang Barse/Art/Restore Legacy Courtyard")]
        public static void RestoreLegacyCourtyard()
        {
            GameObject generated = GameObject.Find(HoliArenaLayout.RootObjectName);
            if (generated != null)
            {
                Undo.DestroyObjectImmediate(generated);
            }
            ToggleLegacyObjects(true);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[HoliNeighbourhoodBuilder] Restored legacy courtyard objects.");
        }

        private static void ToggleLegacyObjects(bool active)
        {
            for (int i = 0; i < LegacyObjectsToHide.Length; i++)
            {
                GameObject obj = FindInactiveOrActive(LegacyObjectsToHide[i]);
                if (obj != null)
                {
                    Undo.RecordObject(obj, active ? "Restore Legacy" : "Hide Legacy");
                    obj.SetActive(active);
                }
            }

            // Also disable any stray legacy CentralWell outside our new root so there is only one CentralWell.
            if (!active)
            {
                GameObject oldWell = FindInactiveOrActive("CentralWell");
                if (oldWell != null && (oldWell.transform.root == null || oldWell.transform.root.name != HoliArenaLayout.RootObjectName))
                {
                    Undo.RecordObject(oldWell, "Hide Legacy CentralWell");
                    oldWell.SetActive(false);
                }
            }
        }

        private static void BuildGroundAndStreets(Transform parent)
        {
            Transform group = CreateGroup("00_Ground_And_Streets", parent);

            Material plazaMat = GetTexturedMaterial("PlazaSandstone", HoliNeighbourhoodTextures.SandstonePlazaPath, new Vector2(18f, 18f), 0.16f, 0f);
            Material roadMat = GetTexturedMaterial("StreetCobble", HoliNeighbourhoodTextures.StreetCobblePath, new Vector2(4f, 14f), 0.12f, 0f);
            Material roadMatCross = GetTexturedMaterial("StreetCobbleCross", HoliNeighbourhoodTextures.StreetCobblePath, new Vector2(14f, 4f), 0.12f, 0f);
            Material grassMat = GetTexturedMaterial("GardenGrass", HoliNeighbourhoodTextures.GardenGrassPath, new Vector2(8f, 8f), 0.08f, 0f);
            Material rangoliMat = GetCutoutDecalMaterial("HoliRangoli", HoliNeighbourhoodTextures.RangoliPath);

            // Base 100m x 100m collision ground plane (invisible collider + tiled sandstone surface).
            CreateGroundSlab("Plaza_Base_100x100", group, new Vector3(0f, -0.1f, 0f), new Vector3(102f, 0.2f, 102f), plazaMat, true);

            // Interconnecting 7m cobble streets linking all districts.
            CreateGroundSlab("Road_NorthSouth", group, new Vector3(0f, 0.015f, 0f), new Vector3(7.5f, 0.03f, 88f), roadMat, false);
            CreateGroundSlab("Road_EastWest", group, new Vector3(0f, 0.015f, 0f), new Vector3(88f, 0.03f, 7.5f), roadMatCross, false);
            CreateGroundSlab("Road_RingNorth", group, new Vector3(0f, 0.014f, 18f), new Vector3(72f, 0.028f, 6.2f), roadMatCross, false);
            CreateGroundSlab("Road_RingSouth", group, new Vector3(0f, 0.014f, -18f), new Vector3(72f, 0.028f, 6.2f), roadMatCross, false);
            CreateGroundSlab("Road_RingEast", group, new Vector3(18f, 0.014f, 0f), new Vector3(6.2f, 0.028f, 74f), roadMat, false);
            CreateGroundSlab("Road_RingWest", group, new Vector3(-18f, 0.014f, 0f), new Vector3(6.2f, 0.028f, 74f), roadMat, false);

            // Garden lawn turf patch in SW corner.
            CreateGroundSlab("Garden_Lawn_SW", group, new Vector3(-28f, 0.02f, -28f), new Vector3(22f, 0.04f, 22f), grassMat, false);

            // Rangoli mandala decals at Festival Square & Haveli forecourt (purely decorative).
            CreateDecalQuad("Rangoli_FestivalSquare", group, new Vector3(0f, 0.042f, 0f), 11.5f, rangoliMat);
            CreateDecalQuad("Rangoli_HaveliEntry", group, new Vector3(0f, 0.042f, 21f), 6.5f, rangoliMat);
            CreateDecalQuad("Rangoli_StageFront", group, new Vector3(0f, 0.042f, -23.5f), 6.0f, rangoliMat);

            // Invisible perimeter containment walls at +-47m.
            Transform bounds = CreateGroup("Invisible_Arena_Bounds", parent);
            float b = HoliArenaLayout.PlayableBoundary + 1f;
            CreateInvisibleWall("Wall_N", bounds, new Vector3(0f, 6f, b), new Vector3(98f, 12f, 1.5f));
            CreateInvisibleWall("Wall_S", bounds, new Vector3(0f, 6f, -b), new Vector3(98f, 12f, 1.5f));
            CreateInvisibleWall("Wall_E", bounds, new Vector3(b, 6f, 0f), new Vector3(1.5f, 12f, 98f));
            CreateInvisibleWall("Wall_W", bounds, new Vector3(-b, 6f, 0f), new Vector3(1.5f, 12f, 98f));
        }

        private static void BuildFestivalSquare(Transform parent)
        {
            Transform group = CreateGroup("01_Festival_Square", parent);

            // Four corner planter beds + street lamps framing the open celebration plaza.
            Vector3[] corners =
            {
                new Vector3(-11f, 0f, -11f),
                new Vector3(11f, 0f, -11f),
                new Vector3(-11f, 0f, 11f),
                new Vector3(11f, 0f, 11f)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                PlaceProp(CityBase + "Props/SM_Prop_Planter_01.prefab", group, corners[i], i * 90f, 1.25f, TintWarmSand, true);
                PlaceProp(AdvBase + "Environments/SM_Env_Flower_0" + ((i % 4) + 1) + ".prefab", group, corners[i] + new Vector3(0f, 0.4f, 0f), i * 45f, 1.3f, UnityEngine.Color.white, false, true);
                PlaceProp(KniBase + "Props/SM_Prop_Lampost_01.prefab", group, corners[i] + (corners[i].normalized * 2.2f), i * 90f, 1.05f, TintSaffronGold, true);
                PlaceProp(KniBase + "Props/SM_Prop_Banner_0" + ((i % 3) + 1) + ".prefab", group, corners[i] + new Vector3(i % 2 == 0 ? 1.8f : -1.8f, 0f, 0f), i * 90f, 1.05f, GulalPalette[i % GulalPalette.Length], false, true);
            }

            // Mid-plaza cover clusters (pots of bright gulal powder, baskets, low crates — tactical waist-high cover).
            Vector3[] powderClusters =
            {
                new Vector3(-6.2f, 0f, 0f),
                new Vector3(6.2f, 0f, 0f),
                new Vector3(0f, 0f, -6.5f),
                new Vector3(0f, 0f, 6.5f)
            };

            for (int i = 0; i < powderClusters.Length; i++)
            {
                PlaceGulalCluster(group, powderClusters[i], i * 90f);
            }

            // Festive brass braziers flanking the square axis.
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, new Vector3(-5.0f, 0f, 13.5f), 0f, 1.15f, TintSaffronGold, true);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, new Vector3(5.0f, 0f, 13.5f), 0f, 1.15f, TintSaffronGold, true);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, new Vector3(-5.0f, 0f, -13.5f), 0f, 1.15f, TintSaffronGold, true);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, new Vector3(5.0f, 0f, -13.5f), 0f, 1.15f, TintSaffronGold, true);
        }

        private static void BuildHaveliComplex(Transform parent)
        {
            Transform group = CreateGroup("04_Haveli_Complex", parent);

            // Grand north landmark Haveli inspired by heritage sandstone mansions.
            PlaceProp(CityBase + "Buildings/SM_Bld_CityHall_01.prefab", group, new Vector3(0f, 0f, 38f), 180f, 1.0f, TintWarmSand, true);
            PlaceProp(KniBase + "Buildings/SM_Bld_House_RoomTall_01.prefab", group, new Vector3(-16f, 0f, 36f), 180f, 1.05f, TintJaipurPink, true);
            PlaceProp(KniBase + "Buildings/SM_Bld_House_RoomTall_02.prefab", group, new Vector3(16f, 0f, 36f), 180f, 1.05f, TintJaipurPink, true);
            PlaceProp(KniBase + "Buildings/SM_Bld_House_Door_01.prefab", group, new Vector3(0f, 0f, 29.8f), 180f, 1.25f, TintSaffronGold, true);

            // Decorative entrance archways & flanking columns framing the Haveli forecourt.
            PlaceProp(KniBase + "Buildings/SM_Bld_Rockwall_Archway_01.prefab", group, new Vector3(0f, 0f, 22f), 0f, 1.15f, TintWarmSand, true);
            PlaceProp(KniBase + "Props/SM_Prop_Plinth_01.prefab", group, new Vector3(-9f, 0f, 26f), 0f, 1.2f, TintWarmSand, true);
            PlaceProp(KniBase + "Props/SM_Prop_Plinth_01.prefab", group, new Vector3(9f, 0f, 26f), 0f, 1.2f, TintWarmSand, true);
            PlaceProp(CityBase + "Props/SM_Prop_PotPlant_01.prefab", group, new Vector3(-6.5f, 0f, 26f), 0f, 1.4f, TintMintLime, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_PotPlant_02.prefab", group, new Vector3(6.5f, 0f, 26f), 0f, 1.4f, TintMintLime, true, true);
            PlaceProp(KniBase + "Props/SM_Prop_Banner_01.prefab", group, new Vector3(-7.5f, 0f, 22f), 180f, 1.2f, GulalPalette[0], false, true);
            PlaceProp(KniBase + "Props/SM_Prop_Banner_02.prefab", group, new Vector3(7.5f, 0f, 22f), 180f, 1.2f, GulalPalette[3], false, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Pot_01.prefab", group, new Vector3(-11f, 0f, 24f), 0f, 1.5f, GulalPalette[1], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Pot_02.prefab", group, new Vector3(11f, 0f, 24f), 0f, 1.5f, GulalPalette[2], true, true);
        }

        private static void BuildRooftopRoutes(Transform parent)
        {
            Transform group = CreateGroup("05_Rooftop_Routes", parent);
            Material roofMat = GetTexturedMaterial("TerracottaDeck", HoliNeighbourhoodTextures.TerracottaRoofPath, new Vector2(5f, 4f), 0.14f, 0f);
            Material stoneMat = GetTexturedMaterial("TerraceSandstone", HoliNeighbourhoodTextures.SandstonePlazaPath, new Vector2(2f, 2f), 0.18f, 0f);
            Material trimMat = GetTexturedMaterial("TerraceTrim", HoliNeighbourhoodTextures.TerracottaRoofPath, new Vector2(3f, 1f), 0.22f, 0f);

            // Walkable elevated East & West terraces overlooking the Festival Square & Haveli forecourt.
            BuildElevatedTerrace(group, "Rooftop_East", new Vector3(14f, HoliArenaLayout.RooftopHeight, 25f), new Vector3(11f, 0.45f, 9f), new Vector3(14f, 0f, 13.5f), true, roofMat, stoneMat, trimMat);
            BuildElevatedTerrace(group, "Rooftop_West", new Vector3(-14f, HoliArenaLayout.RooftopHeight, 25f), new Vector3(11f, 0.45f, 9f), new Vector3(-14f, 0f, 13.5f), false, roofMat, stoneMat, trimMat);

            // Grounded sandstone skybridge joining East and West overlooking terraces with side parapets & support pillars.
            Vector3 bridgeCenter = new Vector3(0f, HoliArenaLayout.RooftopHeight, 28f);
            Vector3 bridgeSize = new Vector3(18f, 0.42f, 3.8f);
            CreateGroundSlab("Rooftop_Bridge", group, bridgeCenter - new Vector3(0f, bridgeSize.y * 0.5f, 0f), bridgeSize, roofMat, true);

            // North & south parapet walls with terracotta coping caps along the skybridge.
            CreateParapetWall(group, "Bridge_Parapet_N", bridgeCenter + new Vector3(0f, 0f, bridgeSize.z * 0.5f - 0.16f), new Vector3(17.2f, 1.0f, 0.32f), stoneMat, trimMat);
            CreateParapetWall(group, "Bridge_Parapet_S", bridgeCenter + new Vector3(0f, 0f, -bridgeSize.z * 0.5f + 0.16f), new Vector3(17.2f, 1.0f, 0.32f), stoneMat, trimMat);

            // Grounded support columns anchoring the skybridge cleanly to Y = 0 (flanking Haveli archway).
            CreateMasonryPillar(group, "Bridge_Pillar_W", new Vector3(-6.4f, 0f, 28f), HoliArenaLayout.RooftopHeight - bridgeSize.y, 0.85f, stoneMat, trimMat);
            CreateMasonryPillar(group, "Bridge_Pillar_E", new Vector3(6.4f, 0f, 28f), HoliArenaLayout.RooftopHeight - bridgeSize.y, 0.85f, stoneMat, trimMat);
            CreateMasonryPillar(group, "Bridge_Post_MidN", new Vector3(0f, HoliArenaLayout.RooftopHeight, 29.74f), 1.25f, 0.46f, stoneMat, trimMat);
            CreateMasonryPillar(group, "Bridge_Post_MidS", new Vector3(0f, HoliArenaLayout.RooftopHeight, 26.26f), 1.25f, 0.46f, stoneMat, trimMat);

            // Roof access shelters & rooftop cover crates seated cleanly flush on Y = 4.2m.
            PlaceProp(CityBase + "Buildings/SM_Bld_Roof_Access_01.prefab", group, new Vector3(16.8f, HoliArenaLayout.RooftopHeight, 27.6f), 180f, 0.85f, TintIvoryCream, true);
            PlaceProp(CityBase + "Buildings/SM_Bld_Roof_Access_01.prefab", group, new Vector3(-16.8f, HoliArenaLayout.RooftopHeight, 27.6f), 180f, 0.85f, TintIvoryCream, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Crate_01.prefab", group, new Vector3(10.8f, HoliArenaLayout.RooftopHeight, 23.0f), 20f, 1.0f, GulalPalette[3], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Crate_01.prefab", group, new Vector3(-10.8f, HoliArenaLayout.RooftopHeight, 23.0f), -18f, 1.0f, GulalPalette[0], true, true);
        }

        private static void BuildElevatedTerrace(
            Transform parent,
            string name,
            Vector3 deckCenter,
            Vector3 deckSize,
            Vector3 stairBottom,
            bool bridgeOnWestSide,
            Material deckMat,
            Material stoneMat,
            Material trimMat)
        {
            Transform tGroup = CreateGroup(name, parent);
            float deckTopY = deckCenter.y;
            float deckBottomY = deckTopY - deckSize.y;
            float halfW = deckSize.x * 0.5f;
            float halfD = deckSize.z * 0.5f;

            // Main walkable terracotta deck slab.
            CreateGroundSlab(name + "_WalkableDeck", tGroup, new Vector3(deckCenter.x, deckTopY - deckSize.y * 0.5f, deckCenter.z), deckSize, deckMat, true);

            // Four grounded sandstone corner masonry pillars (Y = 0 -> deck underside) + subtle under-deck cross-beams.
            float pOffX = halfW - 0.55f;
            float pOffZ = halfD - 0.55f;
            CreateMasonryPillar(tGroup, name + "_Pillar_SW", new Vector3(deckCenter.x - pOffX, 0f, deckCenter.z - pOffZ), deckBottomY, 0.95f, stoneMat, trimMat);
            CreateMasonryPillar(tGroup, name + "_Pillar_SE", new Vector3(deckCenter.x + pOffX, 0f, deckCenter.z - pOffZ), deckBottomY, 0.95f, stoneMat, trimMat);
            CreateMasonryPillar(tGroup, name + "_Pillar_NW", new Vector3(deckCenter.x - pOffX, 0f, deckCenter.z + pOffZ), deckBottomY, 0.95f, stoneMat, trimMat);
            CreateMasonryPillar(tGroup, name + "_Pillar_NE", new Vector3(deckCenter.x + pOffX, 0f, deckCenter.z + pOffZ), deckBottomY, 0.95f, stoneMat, trimMat);

            // Solid rear sandstone pavilion wall anchoring the terrace visually while leaving front/side arches open for combat cover.
            CreateGroundSlab(name + "_RearWall", tGroup, new Vector3(deckCenter.x, deckBottomY * 0.5f, deckCenter.z + halfD - 0.35f), new Vector3(deckSize.x - 1.4f, deckBottomY, 0.7f), stoneMat, true);
            CreateGroundSlab(name + "_UnderFascia_Front", tGroup, new Vector3(deckCenter.x, deckBottomY - 0.25f, deckCenter.z - halfD + 0.3f), new Vector3(deckSize.x - 0.4f, 0.5f, 0.6f), trimMat, false);

            // Outer terrace parapet walls (leaving stair entry wide open in front and bridge entry wide open on inner side).
            float stairWidth = 3.4f;
            float frontSideW = (deckSize.x - stairWidth) * 0.5f - 0.15f;
            CreateParapetWall(tGroup, name + "_Parapet_FrontL", new Vector3(deckCenter.x - (stairWidth * 0.5f + frontSideW * 0.5f), deckTopY, deckCenter.z - halfD + 0.16f), new Vector3(frontSideW, 1.0f, 0.32f), stoneMat, trimMat);
            CreateParapetWall(tGroup, name + "_Parapet_FrontR", new Vector3(deckCenter.x + (stairWidth * 0.5f + frontSideW * 0.5f), deckTopY, deckCenter.z - halfD + 0.16f), new Vector3(frontSideW, 1.0f, 0.32f), stoneMat, trimMat);
            CreateParapetWall(tGroup, name + "_Parapet_Back", new Vector3(deckCenter.x, deckTopY, deckCenter.z + halfD - 0.16f), new Vector3(deckSize.x - 0.4f, 1.0f, 0.32f), stoneMat, trimMat);

            float outerSideX = bridgeOnWestSide ? (deckCenter.x + halfW - 0.16f) : (deckCenter.x - halfW + 0.16f);
            CreateParapetWall(tGroup, name + "_Parapet_Outer", new Vector3(outerSideX, deckTopY, deckCenter.z), new Vector3(0.32f, 1.0f, deckSize.z - 0.6f), stoneMat, trimMat);

            // Planter boxes placed left & right of stair entry (never blocking the center staircase opening!).
            PlaceProp(CityBase + "Props/SM_Prop_Planter_02.prefab", tGroup, new Vector3(deckCenter.x - 3.6f, deckTopY, deckCenter.z - halfD + 0.85f), 0f, 0.95f, TintWarmSand, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_Planter_02.prefab", tGroup, new Vector3(deckCenter.x + 3.6f, deckTopY, deckCenter.z - halfD + 0.85f), 0f, 0.95f, TintWarmSand, true, true);

            // Continuous full-height 14-step sandstone staircase from Y = 0.0 -> deckTopY (Y = 4.2m), zero gap!
            Vector3 deckEntry = new Vector3(deckCenter.x, deckTopY, deckCenter.z - halfD);
            BuildContinuousStaircase(tGroup, name + "_Stairs", stairBottom, deckEntry, stairWidth, 14, stoneMat, trimMat);

            // Warm entrance lanterns/braziers framing the foot of the stairs so rooftop routes read clearly from the plaza.
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", tGroup, stairBottom + new Vector3(-(stairWidth * 0.5f + 0.8f), 0f, -0.3f), 0f, 0.95f, TintSaffronGold, true);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", tGroup, stairBottom + new Vector3(stairWidth * 0.5f + 0.8f, 0f, -0.3f), 0f, 0.95f, TintSaffronGold, true);
        }

        private static void BuildContinuousStaircase(
            Transform parent,
            string name,
            Vector3 bottomCenter,
            Vector3 topCenter,
            float width,
            int stepCount,
            Material stoneMat,
            Material trimMat)
        {
            Transform stairGroup = CreateGroup(name, parent);
            float totalRun = topCenter.z - bottomCenter.z;
            float totalRise = topCenter.y - bottomCenter.y;
            float stepDepth = totalRun / stepCount;
            float stepRise = totalRise / stepCount;

            for (int i = 0; i < stepCount; i++)
            {
                float topY = bottomCenter.y + (i + 1) * stepRise;
                float zCenter = bottomCenter.z + (i + 0.5f) * stepDepth;

                // Each step sits solidly all the way down to Y = 0 (zero floating steps underneath!).
                GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"{name}_Step_{i + 1:00}";
                step.transform.SetParent(stairGroup, false);
                step.transform.position = new Vector3(bottomCenter.x, topY * 0.5f, zCenter);
                step.transform.localScale = new Vector3(width, topY, stepDepth + 0.02f);
                step.GetComponent<Renderer>().sharedMaterial = stoneMat;
                Object.DestroyImmediate(step.GetComponent<Collider>());
                GameObjectUtility.SetStaticEditorFlags(step, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

                // Subtle terracotta nosing lip on each step edge for crisp visual depth & readability.
                GameObject nosing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                nosing.name = $"{name}_Lip_{i + 1:00}";
                nosing.transform.SetParent(stairGroup, false);
                nosing.transform.position = new Vector3(bottomCenter.x, topY - 0.03f, zCenter - stepDepth * 0.44f);
                nosing.transform.localScale = new Vector3(width + 0.04f, 0.06f, 0.12f);
                nosing.GetComponent<Renderer>().sharedMaterial = trimMat;
                Object.DestroyImmediate(nosing.GetComponent<Collider>());
                GameObjectUtility.SetStaticEditorFlags(nosing, StaticEditorFlags.BatchingStatic);
            }

            // Continuous sloped sandstone side parapet walls (left & right) with terracotta coping rails.
            float slopeLength = Mathf.Sqrt(totalRun * totalRun + totalRise * totalRise);
            float pitchDeg = -Mathf.Atan2(totalRise, totalRun) * Mathf.Rad2Deg;
            Vector3 mid = (bottomCenter + topCenter) * 0.5f;

            for (int side = -1; side <= 1; side += 2)
            {
                float xOff = side * (width * 0.5f + 0.18f);
                GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = side < 0 ? name + "_Handrail_L" : name + "_Handrail_R";
                rail.transform.SetParent(stairGroup, false);
                rail.transform.position = mid + new Vector3(xOff, 0.58f, 0f);
                rail.transform.rotation = Quaternion.Euler(pitchDeg, 0f, 0f);
                rail.transform.localScale = new Vector3(0.32f, 0.85f, slopeLength + 0.25f);
                rail.GetComponent<Renderer>().sharedMaterial = stoneMat;
                GameObjectUtility.SetStaticEditorFlags(rail, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

                GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cap.name = side < 0 ? name + "_RailCap_L" : name + "_RailCap_R";
                cap.transform.SetParent(stairGroup, false);
                cap.transform.position = mid + new Vector3(xOff, 1.04f, 0f);
                cap.transform.rotation = Quaternion.Euler(pitchDeg, 0f, 0f);
                cap.transform.localScale = new Vector3(0.40f, 0.10f, slopeLength + 0.35f);
                cap.GetComponent<Renderer>().sharedMaterial = trimMat;
                Object.DestroyImmediate(cap.GetComponent<Collider>());
                GameObjectUtility.SetStaticEditorFlags(cap, StaticEditorFlags.BatchingStatic);

                // Solid grounded newel posts at bottom and top landing.
                CreateMasonryPillar(stairGroup, name + (side < 0 ? "_NewelBot_L" : "_NewelBot_R"), bottomCenter + new Vector3(xOff, 0f, -0.08f), 1.35f, 0.44f, stoneMat, trimMat);
                CreateMasonryPillar(stairGroup, name + (side < 0 ? "_NewelTop_L" : "_NewelTop_R"), topCenter + new Vector3(xOff, 0f, 0.08f), 1.35f, 0.44f, stoneMat, trimMat);
            }

            // Smooth invisible ramp collider from exact ground edge -> exact deck top edge for glitch-free player & NavMesh traversal.
            GameObject ramp = new GameObject(name + "_NavRamp");
            ramp.transform.SetParent(stairGroup, false);
            ramp.transform.position = mid + Quaternion.Euler(pitchDeg, 0f, 0f) * new Vector3(0f, -0.12f, 0f);
            ramp.transform.rotation = Quaternion.Euler(pitchDeg, 0f, 0f);
            BoxCollider bc = ramp.AddComponent<BoxCollider>();
            bc.size = new Vector3(width, 0.24f, slopeLength + 0.45f);
        }

        private static void CreateParapetWall(Transform parent, string name, Vector3 baseCenter, Vector3 size, Material stoneMat, Material trimMat)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.position = baseCenter + new Vector3(0f, size.y * 0.5f, 0f);
            wall.transform.localScale = size;
            wall.GetComponent<Renderer>().sharedMaterial = stoneMat;
            GameObjectUtility.SetStaticEditorFlags(wall, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cap.name = name + "_Cap";
            cap.transform.SetParent(parent, false);
            cap.transform.position = baseCenter + new Vector3(0f, size.y + 0.05f, 0f);
            cap.transform.localScale = new Vector3(size.x + 0.08f, 0.10f, size.z + 0.08f);
            cap.GetComponent<Renderer>().sharedMaterial = trimMat;
            Object.DestroyImmediate(cap.GetComponent<Collider>());
            GameObjectUtility.SetStaticEditorFlags(cap, StaticEditorFlags.BatchingStatic);
        }

        private static void CreateMasonryPillar(Transform parent, string name, Vector3 basePos, float height, float width, Material stoneMat, Material trimMat)
        {
            GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shaft.name = name;
            shaft.transform.SetParent(parent, false);
            shaft.transform.position = basePos + new Vector3(0f, height * 0.5f, 0f);
            shaft.transform.localScale = new Vector3(width, height, width);
            shaft.GetComponent<Renderer>().sharedMaterial = stoneMat;
            GameObjectUtility.SetStaticEditorFlags(shaft, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

            GameObject plinth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plinth.name = name + "_Base";
            plinth.transform.SetParent(parent, false);
            plinth.transform.position = basePos + new Vector3(0f, 0.15f, 0f);
            plinth.transform.localScale = new Vector3(width * 1.24f, 0.30f, width * 1.24f);
            plinth.GetComponent<Renderer>().sharedMaterial = trimMat;
            Object.DestroyImmediate(plinth.GetComponent<Collider>());
            GameObjectUtility.SetStaticEditorFlags(plinth, StaticEditorFlags.BatchingStatic);

            GameObject capital = GameObject.CreatePrimitive(PrimitiveType.Cube);
            capital.name = name + "_Cap";
            capital.transform.SetParent(parent, false);
            capital.transform.position = basePos + new Vector3(0f, height - 0.11f, 0f);
            capital.transform.localScale = new Vector3(width * 1.28f, 0.22f, width * 1.28f);
            capital.GetComponent<Renderer>().sharedMaterial = trimMat;
            Object.DestroyImmediate(capital.GetComponent<Collider>());
            GameObjectUtility.SetStaticEditorFlags(capital, StaticEditorFlags.BatchingStatic);
        }

        private static void BuildColourBazaar(Transform parent)
        {
            Transform group = CreateGroup("03_Colour_Bazaar", parent);

            // Back row of colourful shopfronts along east perimeter.
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_01.prefab", group, new Vector3(39f, 0f, 12f), -90f, 1.0f, TintJaipurPink, true);
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_02.prefab", group, new Vector3(39f, 0f, 2f), -90f, 1.0f, TintSaffronGold, true);
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_03.prefab", group, new Vector3(39f, 0f, -8f), -90f, 1.0f, TintSkyIndigo, true);

            // Dense market stalls & colour powder tables creating rich mid-range cover lanes.
            Vector3[] stallSpots =
            {
                new Vector3(23f, 0f, 9f),
                new Vector3(31f, 0f, 10f),
                new Vector3(23f, 0f, -6f),
                new Vector3(31f, 0f, -7f),
                new Vector3(33f, 0f, 2f)
            };

            for (int i = 0; i < stallSpots.Length; i++)
            {
                string stallPrefab = AdvBase + "Buildings/SM_Bld_Stall_0" + ((i % 4) + 1) + ".prefab";
                string coverPrefab = AdvBase + "Buildings/SM_Bld_Stall_Cover_0" + ((i % 4) + 1) + ".prefab";
                float yaw = i % 2 == 0 ? 90f : -90f;
                PlaceProp(stallPrefab, group, stallSpots[i], yaw, 1.1f, TintWarmSand, true);
                PlaceProp(coverPrefab, group, stallSpots[i], yaw, 1.1f, GulalPalette[i % GulalPalette.Length], false, true);
                PlaceGulalCluster(group, stallSpots[i] + new Vector3(i % 2 == 0 ? -1.8f : 1.8f, 0f, 0f), i * 60f);
            }

            PlaceProp(AdvBase + "Props/SM_Prop_Cart_01.prefab", group, new Vector3(27f, 0f, 13f), 32f, 1.05f, TintSaffronGold, true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Cart_02.prefab", group, new Vector3(27f, 0f, -12f), -18f, 1.05f, TintJaipurPink, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_LightPole_Base_01.prefab", group, new Vector3(21f, 0f, 2f), 0f, 1.0f, TintIvoryCream, true);
        }

        private static void BuildFoodStreet(Transform parent)
        {
            Transform group = CreateGroup("09_Food_Street", parent);

            // West row of neighbourhood eateries & tea shops.
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_04.prefab", group, new Vector3(-39f, 0f, 13f), 90f, 1.0f, TintSaffronGold, true);
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_05.prefab", group, new Vector3(-39f, 0f, 3f), 90f, 1.0f, TintMintLime, true);
            PlaceProp(CityBase + "Buildings/SM_Bld_Shop_Corner_01.prefab", group, new Vector3(-39f, 0f, -7f), 90f, 1.0f, TintJaipurPink, true);

            // Street-food carts, festival stalls, picnic seating, and bright shaded umbrellas.
            Vector3[] tableSpots =
            {
                new Vector3(-24f, 0f, 10f),
                new Vector3(-24f, 0f, -4f),
                new Vector3(-31f, 0f, 6f),
                new Vector3(-31f, 0f, -2f)
            };

            for (int i = 0; i < tableSpots.Length; i++)
            {
                PlaceProp(CityBase + "Props/SM_Prop_PicnicTable_01.prefab", group, tableSpots[i], i * 18f, 1.05f, TintWarmSand, true, true);
                PlaceProp(CityBase + "Props/SM_Prop_Umbrella_01.prefab", group, tableSpots[i] + new Vector3(0f, 0.25f, 0f), i * 40f, 1.25f, GulalPalette[(i + 1) % GulalPalette.Length], false, true);
            }

            PlaceProp(CityBase + "Props/SM_Prop_HotdogStand_01.prefab", group, new Vector3(-28f, 0f, 12.5f), 90f, 1.1f, TintSaffronGold, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Stall_02.prefab", group, new Vector3(-28f, 0f, -9f), 90f, 1.1f, TintJaipurPink, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Stall_Cover_03.prefab", group, new Vector3(-28f, 0f, -9f), 90f, 1.1f, GulalPalette[4], false, true);
            PlaceProp(CityBase + "Props/SM_Prop_PotPlant_01.prefab", group, new Vector3(-21f, 0f, 13f), 0f, 1.3f, TintMintLime, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_PotPlant_02.prefab", group, new Vector3(-21f, 0f, -10f), 0f, 1.3f, TintMintLime, true, true);
        }

        private static void BuildGardenArea(Transform parent)
        {
            Transform group = CreateGroup("08_Garden_Area", parent);

            // Lush trees casting soft dappled afternoon shadows across the SW park.
            PlaceProp(AdvBase + "Environments/SM_Env_Tree_01.prefab", group, new Vector3(-35f, 0f, -35f), 25f, 1.35f, UnityEngine.Color.white, true);
            PlaceProp(AdvBase + "Environments/SM_Env_Tree_02.prefab", group, new Vector3(-19f, 0f, -35f), 110f, 1.25f, UnityEngine.Color.white, true);
            PlaceProp(AdvBase + "Environments/SM_Env_Tree_03.prefab", group, new Vector3(-35f, 0f, -20f), 75f, 1.2f, UnityEngine.Color.white, true);
            PlaceProp(CityBase + "Environments/SM_Env_Tree_01.prefab", group, new Vector3(-21f, 0f, -27f), 45f, 1.1f, UnityEngine.Color.white, true);
            PlaceProp(CityBase + "Environments/SM_Env_Tree_02.prefab", group, new Vector3(-33f, 0f, -28f), 160f, 1.05f, UnityEngine.Color.white, true);

            // Park benches & trimmed hedges giving crisp sightline breaks & cover.
            PlaceProp(CityBase + "Props/SM_Prop_ParkBench_01.prefab", group, new Vector3(-22f, 0f, -22f), -45f, 1.1f, TintWarmSand, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_ParkBench_01.prefab", group, new Vector3(-30f, 0f, -22f), 45f, 1.1f, TintWarmSand, true, true);
            PlaceProp(CityBase + "Props/SM_Prop_ParkBench_01.prefab", group, new Vector3(-26f, 0f, -31f), 0f, 1.1f, TintWarmSand, true, true);

            PlaceProp(AdvBase + "Environments/SM_Env_Hedge_01.prefab", group, new Vector3(-17.5f, 0f, -27f), 90f, 1.2f, UnityEngine.Color.white, true, true);
            PlaceProp(AdvBase + "Environments/SM_Env_Hedge_01.prefab", group, new Vector3(-26f, 0f, -38f), 0f, 1.3f, UnityEngine.Color.white, true, true);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(-26f + Mathf.Cos(angle) * 6.5f, 0f, -26f + Mathf.Sin(angle) * 6.5f);
                PlaceProp(AdvBase + "Environments/SM_Env_Bush_0" + ((i % 2) + 1) + ".prefab", group, pos, i * 40f, 1.0f, UnityEngine.Color.white, false, true);
                PlaceProp(AdvBase + "Environments/SM_Env_Flower_0" + ((i % 4) + 1) + ".prefab", group, pos + new Vector3(0.8f, 0f, 0.4f), i * 35f, 1.15f, UnityEngine.Color.white, false, true);
            }
        }

        private static void BuildPerformanceStage(Transform parent)
        {
            Transform group = CreateGroup("06_Performance_Stage", parent);
            Material woodMat = GetTexturedMaterial("StageWood", HoliNeighbourhoodTextures.TerracottaRoofPath, new Vector2(3f, 2f), 0.22f, 0f);

            Vector3 stageCenter = new Vector3(0f, 0f, -31f);
            CreateGroundSlab("Stage_Deck", group, stageCenter + new Vector3(0f, HoliArenaLayout.StageHeight * 0.5f, 0f), new Vector3(16f, HoliArenaLayout.StageHeight, 9f), woodMat, true);

            // Stage pavilion canopy & steps.
            PlaceProp(KniBase + "Buildings/SM_Bld_Tent_02.prefab", group, stageCenter + new Vector3(0f, HoliArenaLayout.StageHeight, 0f), 180f, 1.25f, GulalPalette[3], false);
            PlaceProp(KniBase + "Buildings/SM_Bld_Rockwall_Stairs_01.prefab", group, stageCenter + new Vector3(-5f, 0f, 5.2f), 180f, 0.85f, TintWarmSand, false);
            PlaceProp(KniBase + "Buildings/SM_Bld_Rockwall_Stairs_01.prefab", group, stageCenter + new Vector3(5f, 0f, 5.2f), 180f, 0.85f, TintWarmSand, false);

            // Twin festive Dhol drums on the stage (decorative props).
            BuildDholDrum(group, stageCenter + new Vector3(-3.2f, HoliArenaLayout.StageHeight + 0.5f, 1.6f), 22f);
            BuildDholDrum(group, stageCenter + new Vector3(3.2f, HoliArenaLayout.StageHeight + 0.5f, 1.6f), -22f);

            // Stage flanking banners, braziers & crowd benches.
            PlaceProp(KniBase + "Props/SM_Prop_Banner_01.prefab", group, stageCenter + new Vector3(-8.8f, 0f, 4.2f), 0f, 1.3f, GulalPalette[0], false, true);
            PlaceProp(KniBase + "Props/SM_Prop_Banner_03.prefab", group, stageCenter + new Vector3(8.8f, 0f, 4.2f), 0f, 1.3f, GulalPalette[1], false, true);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, stageCenter + new Vector3(-7.0f, HoliArenaLayout.StageHeight, 3.6f), 0f, 1.0f, TintSaffronGold, false);
            PlaceProp(KniBase + "Props/SM_Prop_Brazier_01.prefab", group, stageCenter + new Vector3(7.0f, HoliArenaLayout.StageHeight, 3.6f), 0f, 1.0f, TintSaffronGold, false);

            // Warm stage spotlight ambience.
            GameObject lightGo = new GameObject("Stage_WarmAccentLight");
            lightGo.transform.SetParent(group, false);
            lightGo.transform.position = stageCenter + new Vector3(0f, 5.5f, 2f);
            Light stageLight = lightGo.AddComponent<Light>();
            stageLight.type = LightType.Point;
            stageLight.color = new UnityEngine.Color(1.0f, 0.78f, 0.42f);
            stageLight.intensity = 10f;
            stageLight.range = 18f;
            stageLight.shadows = LightShadows.None;
        }

        private static void BuildDholDrum(Transform parent, Vector3 pos, float yaw)
        {
            // Uses existing Holi materials (wood, drum skin, gold hoops) solely as a compact stage instrument prop.
            GameObject dhol = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dhol.name = "Stage_Dhol_Drum";
            dhol.transform.SetParent(parent, false);
            dhol.transform.position = pos;
            dhol.transform.rotation = Quaternion.Euler(0f, yaw, 90f);
            dhol.transform.localScale = new Vector3(0.65f, 0.6f, 0.65f);
            Renderer r = dhol.GetComponent<Renderer>();
            Material wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/_RangBarse/Materials/Mat_Holi_Wood.mat");
            if (r != null && wood != null) r.sharedMaterial = wood;
            GameObjectUtility.SetStaticEditorFlags(dhol, StaticEditorFlags.BatchingStatic);
        }

        private static void BuildResidentialStreetsAndPerimeter(Transform parent)
        {
            Transform group = CreateGroup("02_Residential_Streets_Perimeter", parent);

            string[] apartments =
            {
                CityBase + "Buildings/SM_Bld_Apartment_01.prefab",
                CityBase + "Buildings/SM_Bld_Apartment_02.prefab",
                CityBase + "Buildings/SM_Bld_Apartment_03.prefab",
                CityBase + "Buildings/SM_Bld_Apartment_Corner_01.prefab",
                CityBase + "Buildings/SM_Bld_Apartment_Corner_02.prefab",
                CityBase + "Buildings/SM_Bld_Apartment_Corner_03.prefab"
            };
            UnityEngine.Color[] tints = { TintJaipurPink, TintWarmSand, TintSaffronGold, TintIvoryCream, TintSkyIndigo, TintMintLime };

            // SE Residential neighbourhood interior block with inviting street lanes & balconies.
            PlaceProp(apartments[0], group, new Vector3(31f, 0f, -31f), -90f, 1.0f, TintJaipurPink, true);
            PlaceProp(apartments[1], group, new Vector3(39f, 0f, -24f), -90f, 1.0f, TintSaffronGold, true);
            PlaceProp(apartments[2], group, new Vector3(24f, 0f, -37f), 0f, 1.0f, TintIvoryCream, true);
            PlaceProp(CityBase + "Props/SM_Prop_PlanterWindow_01.prefab", group, new Vector3(27f, 2.2f, -27f), 0f, 1.2f, TintMintLime, false, true);
            PlaceProp(CityBase + "Props/SM_Prop_ParkBench_01.prefab", group, new Vector3(26.5f, 0f, -22.5f), 90f, 1.05f, TintWarmSand, true, true);

            // Outer colourful residential skyline framing all four horizons (zero empty void!).
            int idx = 0;
            for (float x = -40f; x <= 40f; x += 16f)
            {
                if (Mathf.Abs(x) > 12f)
                {
                    PlaceProp(apartments[idx % apartments.Length], group, new Vector3(x, 0f, 44f), 180f, 1.0f, tints[idx % tints.Length], true);
                    idx++;
                }
                if (Mathf.Abs(x) > 10f)
                {
                    PlaceProp(apartments[idx % apartments.Length], group, new Vector3(x, 0f, -44f), 0f, 1.0f, tints[idx % tints.Length], true);
                    idx++;
                }
            }

            for (float z = -28f; z <= 28f; z += 16f)
            {
                PlaceProp(apartments[idx % apartments.Length], group, new Vector3(45f, 0f, z), -90f, 1.0f, tints[idx % tints.Length], true);
                idx++;
                PlaceProp(apartments[idx % apartments.Length], group, new Vector3(-45f, 0f, z), 90f, 1.0f, tints[idx % tints.Length], true);
                idx++;
            }
        }

        private static void BuildNarrowTacticalAlleys(Transform parent)
        {
            Transform group = CreateGroup("10_Narrow_Tactical_Alleys", parent);

            // Close-quarters NW alley corridor flanked by village facades, archway, carts & barrels (kept clear of West Rooftop stairs).
            PlaceProp(AdvBase + "Buildings/SM_Bld_Village_01.prefab", group, new Vector3(-26f, 0f, 25f), 0f, 1.0f, TintJaipurPink, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Village_02.prefab", group, new Vector3(-26f, 0f, 14f), 90f, 1.0f, TintSaffronGold, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Village_03.prefab", group, new Vector3(-31f, 0f, 33f), -90f, 1.0f, TintWarmSand, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Wall_01.prefab", group, new Vector3(-19.5f, 0f, 16f), 0f, 1.05f, TintWarmSand, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Cart_01.prefab", group, new Vector3(-21.5f, 0f, 20.5f), 25f, 1.0f, TintSaffronGold, true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Barrel_01.prefab", group, new Vector3(-21.0f, 0f, 18.0f), 0f, 1.1f, GulalPalette[2], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Barrel_02.prefab", group, new Vector3(-22.8f, 0f, 22.8f), 0f, 1.1f, GulalPalette[0], true, true);

            // Complementary NE tight lane linking Bazaar to Rooftop stairs.
            PlaceProp(AdvBase + "Buildings/SM_Bld_Village_04.prefab", group, new Vector3(26f, 0f, 25f), 180f, 1.0f, TintMintLime, true);
            PlaceProp(AdvBase + "Buildings/SM_Bld_Wall_02.prefab", group, new Vector3(19.5f, 0f, 16f), 0f, 1.05f, TintWarmSand, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Crate_01.prefab", group, new Vector3(21.5f, 0f, 20f), 14f, 1.1f, GulalPalette[1], true, true);
        }

        private static void BuildRefillStations(Transform parent)
        {
            Transform group = CreateGroup("07_Water_Refill_Stations", parent);
            GameTuning tuning = AssetDatabase.LoadAssetAtPath<GameTuning>("Assets/_RangBarse/Data/GameTuning.asset");
            Material waterMat = GetColoredUrpMaterial("RefillStationWater", new UnityEngine.Color(0.08f, 0.72f, 0.94f, 0.85f), 0.86f, 0.05f);

            string[] stationNames = { "CentralWell", "RefillStation_Bazaar", "RefillStation_Garden", "RefillStation_Haveli" };
            string[] wellPrefabs =
            {
                AdvBase + "Buildings/SM_Bld_Well_01.prefab",
                KniBase + "Buildings/SM_Bld_Village_Well_01.prefab",
                KniBase + "Buildings/SM_Bld_Village_Well_01.prefab",
                AdvBase + "Buildings/SM_Bld_Well_01.prefab"
            };

            for (int i = 0; i < HoliArenaLayout.RefillStationPositions.Length; i++)
            {
                Vector3 pos = HoliArenaLayout.RefillStationPositions[i];
                GameObject station = new GameObject(stationNames[i]);
                station.transform.SetParent(group, false);
                station.transform.position = pos;

                PlaceProp(wellPrefabs[i], station.transform, pos, i * 45f, 1.18f, TintWarmSand, true);

                // Shimmering coloured water disc inside the well rim for clear visual readability.
                GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = "WaterSurface";
                disc.transform.SetParent(station.transform, false);
                disc.transform.localPosition = new Vector3(0f, 0.82f, 0f);
                disc.transform.localScale = new Vector3(1.55f, 0.05f, 1.55f);
                Object.DestroyImmediate(disc.GetComponent<Collider>());
                disc.GetComponent<Renderer>().sharedMaterial = waterMat;

                // Interactive WellRefillZone sphere trigger.
                SphereCollider trigger = station.AddComponent<SphereCollider>();
                trigger.isTrigger = true;
                trigger.radius = 3.2f;
                trigger.center = new Vector3(0f, 1f, 0f);

                WellRefillZone zone = station.AddComponent<WellRefillZone>();
                if (tuning != null)
                {
                    SerializedObject so = new SerializedObject(zone);
                    SerializedProperty prop = so.FindProperty("tuning");
                    if (prop != null)
                    {
                        prop.objectReferenceValue = tuning;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                }

                // Bright sky-blue lantern glow so players spot refill points immediately.
                GameObject signLightGo = new GameObject("RefillBeacon");
                signLightGo.transform.SetParent(station.transform, false);
                signLightGo.transform.localPosition = new Vector3(0f, 2.2f, 0f);
                Light beacon = signLightGo.AddComponent<Light>();
                beacon.type = LightType.Point;
                beacon.color = new UnityEngine.Color(0.22f, 0.82f, 1.0f);
                beacon.intensity = 4.5f;
                beacon.range = 8f;
                beacon.shadows = LightShadows.None;
            }
        }

        private static void BuildFestiveOverheadDressing(Transform parent)
        {
            Transform group = CreateGroup("11_Decorative_Garlands_And_Banners", parent);
            Material toranMat = GetCutoutDecalMaterial("ToranBanner", HoliNeighbourhoodTextures.ToranBannerPath);

            // Overhead decorative marigold/toran bunting across main streets (purely decorative, zero scoring).
            CreateBannerRibbon(group, "Toran_SquareNorth", new Vector3(-9f, 5.4f, 13f), new Vector3(9f, 5.4f, 13f), 1.0f, toranMat);
            CreateBannerRibbon(group, "Toran_SquareSouth", new Vector3(-9f, 5.4f, -13f), new Vector3(9f, 5.4f, -13f), 1.0f, toranMat);
            CreateBannerRibbon(group, "Toran_SquareEast", new Vector3(13f, 5.4f, -9f), new Vector3(13f, 5.4f, 9f), 1.0f, toranMat);
            CreateBannerRibbon(group, "Toran_SquareWest", new Vector3(-13f, 5.4f, -9f), new Vector3(-13f, 5.4f, 9f), 1.0f, toranMat);
            CreateBannerRibbon(group, "Toran_Bazaar", new Vector3(22f, 5.2f, 14f), new Vector3(22f, 5.2f, -10f), 0.95f, toranMat);
            CreateBannerRibbon(group, "Toran_FoodStreet", new Vector3(-22f, 5.2f, 14f), new Vector3(-22f, 5.2f, -10f), 0.95f, toranMat);
            CreateBannerRibbon(group, "Toran_AlleyNW", new Vector3(-21f, 4.9f, 22f), new Vector3(-13f, 4.9f, 22f), 0.85f, toranMat);
            CreateBannerRibbon(group, "Toran_Stage", new Vector3(-8f, 6.0f, -26f), new Vector3(8f, 6.0f, -26f), 1.15f, toranMat);
        }

        private static void BuildAmbientFestivalParticles(Transform parent)
        {
            GameObject go = new GameObject("12_Ambient_Gulal_Petals");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 3.8f, 0f);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.maxParticles = 80;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new ParticleSystem.MinMaxGradient(
                new UnityEngine.Color(0.99f, 0.56f, 0.14f, 0.65f),
                new UnityEngine.Color(0.94f, 0.22f, 0.58f, 0.55f));

            var emission = ps.emission;
            emission.rateOverTime = 12f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(58f, 5f, 58f);

            ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
            Material moteMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_RangBarse/Materials/Mat_AmbientMotes.mat");
            if (moteMat != null) psr.sharedMaterial = moteMat;
        }

        private static void ConfigureLightingAndProbes(Transform parent)
        {
            // Warm late-afternoon Holi golden-hour sunlight with soft shadows.
            Light sun = RenderSettings.sun;
            if (sun == null)
            {
                GameObject dirGo = GameObject.Find("Directional Light");
                if (dirGo != null) sun = dirGo.GetComponent<Light>();
            }
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(38f, -34f, 0f);
                sun.color = new UnityEngine.Color(1.0f, 0.93f, 0.81f);
                sun.intensity = 1.9f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.72f;
                RenderSettings.sun = sun;
            }

            // Balanced warm ambient gradient so shaded alleys remain crisp and playable.
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new UnityEngine.Color(0.68f, 0.78f, 0.96f);
            RenderSettings.ambientEquatorColor = new UnityEngine.Color(0.92f, 0.80f, 0.66f);
            RenderSettings.ambientGroundColor = new UnityEngine.Color(0.46f, 0.36f, 0.28f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new UnityEngine.Color(0.96f, 0.86f, 0.74f);
            RenderSettings.fogDensity = 0.0042f;

            // Reflection Probe covering the full neighbourhood.
            GameObject rpGo = new GameObject("ReflectionProbe_Neighbourhood");
            rpGo.transform.SetParent(parent, false);
            rpGo.transform.position = new Vector3(0f, 5f, 0f);
            ReflectionProbe rp = rpGo.AddComponent<ReflectionProbe>();
            rp.size = new Vector3(104f, 28f, 104f);
            rp.resolution = 128;
            rp.mode = ReflectionProbeMode.Realtime;
            rp.refreshMode = ReflectionProbeRefreshMode.OnAwake;

            // Light Probe Group grid for smooth character & prop lighting inside alleys & under awnings.
            GameObject lpGo = new GameObject("LightProbeGroup_Neighbourhood");
            lpGo.transform.SetParent(parent, false);
            LightProbeGroup lpg = lpGo.AddComponent<LightProbeGroup>();
            List<Vector3> probes = new List<Vector3>(80);
            for (int x = -36; x <= 36; x += 18)
            {
                for (int z = -36; z <= 36; z += 18)
                {
                    probes.Add(new Vector3(x, 1.5f, z));
                    probes.Add(new Vector3(x, 5.2f, z));
                }
            }
            lpg.probePositions = probes.ToArray();

            // Restrained bloom + warm festival colour grading.
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile != null)
            {
                if (profile.TryGet(out Bloom bloom))
                {
                    bloom.active = true;
                    bloom.intensity.Override(0.28f);
                    bloom.threshold.Override(1.08f);
                    bloom.scatter.Override(0.55f);
                }
                if (profile.TryGet(out ColorAdjustments colorAdj))
                {
                    colorAdj.active = true;
                    colorAdj.postExposure.Override(0.10f);
                    colorAdj.contrast.Override(12f);
                    colorAdj.saturation.Override(14f);
                }
                EditorUtility.SetDirty(profile);
            }
        }

        private static void PositionPlayerForNewMap()
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                Undo.RecordObject(player.transform, "Move Player to Festival Square Spawn");
                player.transform.position = HoliArenaLayout.SpawnPoints[0] + Vector3.up * 0.1f;
                player.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            }
        }

        private static void BakeNavMesh(GameObject root)
        {
            List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>(256);
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>(false);
            for (int i = 0; i < filters.Length; i++)
            {
                MeshFilter mf = filters[i];
                if (mf == null || mf.sharedMesh == null) continue;
                Collider col = mf.GetComponent<Collider>();
                if (col == null || col.isTrigger) continue;

                NavMeshBuildSource src = new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.Mesh,
                    sourceObject = mf.sharedMesh,
                    transform = mf.transform.localToWorldMatrix,
                    area = 0
                };
                sources.Add(src);
            }

            BoxCollider[] boxes = root.GetComponentsInChildren<BoxCollider>(false);
            for (int i = 0; i < boxes.Length; i++)
            {
                BoxCollider bc = boxes[i];
                if (bc == null || bc.isTrigger || bc.GetComponent<MeshFilter>() != null) continue;
                NavMeshBuildSource src = new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.Box,
                    size = bc.size,
                    transform = bc.transform.localToWorldMatrix * Matrix4x4.Translate(bc.center),
                    area = 0
                };
                sources.Add(src);
            }

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = 0.48f;
            settings.agentHeight = 1.9f;
            settings.agentSlope = 45f;
            settings.agentClimb = 0.55f;

            Bounds worldBounds = new Bounds(new Vector3(0f, 3f, 0f), new Vector3(106f, 20f, 106f));
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, worldBounds, Vector3.zero, Quaternion.identity);
            if (data == null)
            {
                Debug.LogWarning("[HoliNeighbourhoodBuilder] NavMeshBuilder returned null data.");
                return;
            }

            AssetDatabase.DeleteAsset(NavMeshAssetPath);
            AssetDatabase.CreateAsset(data, NavMeshAssetPath);
            AssetDatabase.SaveAssets();

            NavMeshBootstrap bootstrap = Object.FindAnyObjectByType<NavMeshBootstrap>();
            if (bootstrap != null)
            {
                Undo.RecordObject(bootstrap, "Assign 100m NavMeshData");
                bootstrap.SetNavMeshData(data);
                EditorUtility.SetDirty(bootstrap);
            }
        }

        private static void PlaceGulalCluster(Transform parent, Vector3 center, float yaw)
        {
            PlaceProp(AdvBase + "Props/SM_Prop_Basket_01.prefab", parent, center, yaw, 1.35f, GulalPalette[0], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Basket_02.prefab", parent, center + new Vector3(0.95f, 0f, 0.45f), yaw + 25f, 1.35f, GulalPalette[1], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Pot_01.prefab", parent, center + new Vector3(-0.85f, 0f, 0.6f), yaw + 60f, 1.25f, GulalPalette[2], true, true);
            PlaceProp(AdvBase + "Props/SM_Prop_Pot_02.prefab", parent, center + new Vector3(0.2f, 0f, -0.9f), yaw - 35f, 1.2f, GulalPalette[3], true, true);
        }

        private static GameObject PlaceProp(string prefabPath, Transform parent, Vector3 worldPos, float yawDeg, float scale, UnityEngine.Color tint, bool addBoxCollider, bool addLod = false)
        {
            if (!PrefabCache.TryGetValue(prefabPath, out GameObject prefab))
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                PrefabCache[prefabPath] = prefab;
            }
            if (prefab == null)
            {
                return null;
            }

            GameObject go = Object.Instantiate(prefab, parent);
            go.name = prefab.name;
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);
            go.transform.localScale = Vector3.one * scale;

            // Upgrade every renderer material to URP Lit with GPU Instancing preserving original textures & normals.
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null || r.sharedMaterial == null) continue;
                r.sharedMaterial = GetUpgradedSyntyUrpMaterial(r.sharedMaterial, tint);
                GameObjectUtility.SetStaticEditorFlags(r.gameObject,
                    StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);
            }

            // Snap lowest renderer bound flush to worldPos.y so nothing floats or sinks.
            if (TryGetCombinedBounds(go, out Bounds b))
            {
                float deltaY = worldPos.y - b.min.y;
                if (Mathf.Abs(deltaY) < 6f)
                {
                    go.transform.position += Vector3.up * deltaY;
                }

                if (addBoxCollider && go.GetComponentInChildren<Collider>() == null)
                {
                    BoxCollider col = go.AddComponent<BoxCollider>();
                    col.center = go.transform.InverseTransformPoint(b.center + Vector3.up * deltaY);
                    Vector3 worldSize = b.size;
                    float inv = Mathf.Max(0.01f, scale);
                    col.size = new Vector3(worldSize.x / inv, worldSize.y / inv, worldSize.z / inv);
                }
            }

            if (addLod && renderers.Length > 0 && go.GetComponent<LODGroup>() == null)
            {
                LODGroup lg = go.AddComponent<LODGroup>();
                lg.SetLODs(new[] { new LOD(0.03f, renderers) });
                lg.RecalculateBounds();
            }

            return go;
        }

        private static bool TryGetCombinedBounds(GameObject go, out Bounds bounds)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            bounds = default;
            bool hasBounds = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                if (!hasBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }
            return hasBounds;
        }

        private static Material GetUpgradedSyntyUrpMaterial(Material src, UnityEngine.Color tint)
        {
            string key = src.name + "_" + ColorUtility.ToHtmlStringRGB(tint);
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            string path = GeneratedMatDir + "/Mat_NB_" + Sanitize(key) + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != urpLit)
            {
                mat.shader = urpLit;
            }

            Texture mainTex = src.HasProperty("_BaseMap") ? src.GetTexture("_BaseMap") : null;
            if (mainTex == null && src.HasProperty("_MainTex")) mainTex = src.GetTexture("_MainTex");
            Texture normalTex = src.HasProperty("_BumpMap") ? src.GetTexture("_BumpMap") : null;

            if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
            if (normalTex != null) mat.SetTexture("_BumpMap", normalTex);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", 0.22f);
            mat.SetFloat("_Metallic", 0.0f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);

            MaterialCache[key] = mat;
            return mat;
        }

        private static Material GetTexturedMaterial(string key, string texPath, Vector2 tiling, float smoothness, float metallic)
        {
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            string path = GeneratedMatDir + "/Mat_NB_" + key + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }

            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(texPath);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetTextureScale("_BaseMap", tiling);

            string normalPath = ResolveNormalPath(texPath);
            if (!string.IsNullOrEmpty(normalPath))
            {
                Texture normal = AssetDatabase.LoadAssetAtPath<Texture>(normalPath);
                if (normal != null)
                {
                    mat.SetTexture("_BumpMap", normal);
                    mat.SetTextureScale("_BumpMap", tiling);
                    mat.SetFloat("_BumpScale", 1.05f);
                    mat.EnableKeyword("_NORMALMAP");
                }
            }

            mat.SetColor("_BaseColor", UnityEngine.Color.white);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            MaterialCache[key] = mat;
            return mat;
        }

        private static string ResolveNormalPath(string albedoPath)
        {
            if (albedoPath == HoliNeighbourhoodTextures.SandstonePlazaPath) return HoliNeighbourhoodTextures.SandstonePlazaNormalPath;
            if (albedoPath == HoliNeighbourhoodTextures.StreetCobblePath) return HoliNeighbourhoodTextures.StreetCobbleNormalPath;
            if (albedoPath == HoliNeighbourhoodTextures.GardenGrassPath) return HoliNeighbourhoodTextures.GardenGrassNormalPath;
            if (albedoPath == HoliNeighbourhoodTextures.TerracottaRoofPath) return HoliNeighbourhoodTextures.TerracottaRoofNormalPath;
            return null;
        }

        private static Material GetColoredUrpMaterial(string key, UnityEngine.Color color, float smoothness, float metallic)
        {
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            string path = GeneratedMatDir + "/Mat_NB_" + key + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            MaterialCache[key] = mat;
            return mat;
        }

        private static Material GetCutoutDecalMaterial(string key, string texPath)
        {
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            string path = GeneratedMatDir + "/Mat_NB_" + key + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(texPath);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", UnityEngine.Color.white);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.35f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
            mat.SetFloat("_Smoothness", 0.08f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            MaterialCache[key] = mat;
            return mat;
        }

        private static void CreateGroundSlab(string name, Transform parent, Vector3 pos, Vector3 size, Material mat, bool isStaticCollider)
        {
            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.name = name;
            slab.transform.SetParent(parent, false);
            slab.transform.position = pos;
            slab.transform.localScale = size;
            slab.GetComponent<Renderer>().sharedMaterial = mat;
            if (!isStaticCollider)
            {
                Object.DestroyImmediate(slab.GetComponent<Collider>());
            }
            GameObjectUtility.SetStaticEditorFlags(slab, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);
        }

        private static void CreateDecalQuad(string name, Transform parent, Vector3 pos, float size, Material mat)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.position = pos;
            quad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            quad.transform.localScale = new Vector3(size, size, 1f);
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.GetComponent<Renderer>().sharedMaterial = mat;
            GameObjectUtility.SetStaticEditorFlags(quad, StaticEditorFlags.BatchingStatic);
        }

        private static void CreateBannerRibbon(Transform parent, string name, Vector3 a, Vector3 b, float height, Material mat)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.position = (a + b) * 0.5f;
            Vector3 dir = b - a;
            float len = dir.magnitude;
            quad.transform.rotation = Quaternion.LookRotation(Vector3.Cross(dir.normalized, Vector3.up), Vector3.up);
            quad.transform.localScale = new Vector3(len, height, 1f);
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.GetComponent<Renderer>().sharedMaterial = mat;
            GameObjectUtility.SetStaticEditorFlags(quad, StaticEditorFlags.BatchingStatic);
        }

        private static void CreateInvisibleWall(string name, Transform parent, Vector3 pos, Vector3 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            BoxCollider bc = wall.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static Transform CreateGroup(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static GameObject FindInactiveOrActive(string name)
        {
            GameObject active = GameObject.Find(name);
            if (active != null) return active;

            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == name && all[i].gameObject.scene.IsValid())
                {
                    return all[i].gameObject;
                }
            }
            return null;
        }

        private static string Sanitize(string s)
        {
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            for (int i = 0; i < invalid.Length; i++)
            {
                s = s.Replace(invalid[i], '_');
            }
            return s.Replace(' ', '_');
        }
    }
}
