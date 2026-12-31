using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Editor-only temporary rig wiring that swaps placeholder capsule/sphere figures with the
    /// 12 distinct local Synty Humanoid prefabs (<c>PolygonCity</c>, <c>PolygonStarter</c>,
    /// <c>PolygonAdventure</c>) shaded with <c>RangBarse/HoliCharacterCoverage</c> URP materials.
    /// Keeps <c>Assets/SyntyStudios/</c> untouched and git-ignored, with automatic fallback to
    /// <c>RoundedFigure</c> whenever Synty packs are absent.
    /// </summary>
    [InitializeOnLoad]
    public static class HoliSyntyRigWiring
    {
        private const string CoverageShaderName = "RangBarse/HoliCharacterCoverage";
        private const string VisualChildName = "SyntyHumanoidVisual";

        private readonly struct RigMapping
        {
            public readonly string CompetitorId;
            public readonly string PrefabPath;
            public readonly string TexturePath;
            public readonly string NormalPath;

            public RigMapping(string id, string prefab, string texture, string normal)
            {
                CompetitorId = id;
                PrefabPath = prefab;
                TexturePath = texture;
                NormalPath = normal;
            }
        }

        private static readonly RigMapping[] Mappings =
        {
            new RigMapping("You", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_Male_Jacket.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_01_A.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Cousin", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_Male_Hoodie.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_02_B.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Mira", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_Female_Jacket.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_01_B.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Uncle", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_BusinessMan_Shirt.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_03_A.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Rohan", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_BusinessMan_Suit.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_04_B.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Ananya", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_BusinessWoman.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_02_A.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Vikram", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_Male_Police.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_03_B.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Priya", "Assets/SyntyStudios/PolygonCity/Prefabs/Characters/FixedScaleCharacters/Character_Female_Coat.prefab", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_04_A.png", "Assets/SyntyStudios/PolygonCity/Textures/PolygonCity_Texture_Normal.png"),
            new RigMapping("Kabir", "Assets/SyntyStudios/PolygonStarter/Prefabs/Characters/SM_Character_Male_01.prefab", "Assets/SyntyStudios/PolygonStarter/Textures/PolygonStarter_Texture_01.png", null),
            new RigMapping("Neha", "Assets/SyntyStudios/PolygonStarter/Prefabs/Characters/SM_Character_Female_01.prefab", "Assets/SyntyStudios/PolygonStarter/Textures/PolygonStarter_Texture_02.png", null),
            new RigMapping("Arjun", "Assets/SyntyStudios/PolygonAdventure/Prefabs/Characters/Character_Peasant_White.prefab", null, null),
            new RigMapping("Diya", "Assets/SyntyStudios/PolygonAdventure/Prefabs/Characters/Character_Shopkeeper_White.prefab", null, null)
        };

        private static readonly Dictionary<string, Material> RuntimeMaterialCache = new Dictionary<string, Material>();

        static HoliSyntyRigWiring()
        {
            HoliBattlegroundsBootstrap.ExternalRigSwapHandler = TryApplySyntyRig;
        }

        [MenuItem("Rang Barse/Art/Apply Temporary Synty Rigs to Open Scene")]
        public static void ApplyToOpenScene()
        {
            int count = 0;
            ThirdPersonMotor player = Object.FindAnyObjectByType<ThirdPersonMotor>();
            if (player != null && TryApplySyntyRig(player.gameObject, "You"))
            {
                count++;
            }

            ColorSaturationController[] sats = Object.FindObjectsByType<ColorSaturationController>();
            for (int i = 0; i < sats.Length; i++)
            {
                if (sats[i] != null && sats[i].CompetitorId != "You" && TryApplySyntyRig(sats[i].gameObject, sats[i].CompetitorId))
                {
                    count++;
                }
            }

            Debug.Log($"[HoliSyntyRigWiring] Applied temporary Synty Humanoid rigs to {count} character(s) in scene.");
        }

        [MenuItem("Rang Barse/Art/Revert to Fallback Rounded Rigs")]
        public static void RevertToFallback()
        {
            int reverted = 0;
            GameObject[] all = Object.FindObjectsByType<GameObject>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] == null || all[i].name != VisualChildName) continue;
                Transform parent = all[i].transform.parent;
                if (parent != null)
                {
                    Transform rf = parent.Find("RoundedFigure");
                    if (rf != null) rf.gameObject.SetActive(true);
                }
                Object.DestroyImmediate(all[i]);
                reverted++;
            }

            Debug.Log($"[HoliSyntyRigWiring] Reverted {reverted} character(s) to fallback RoundedFigure.");
        }

        /// <summary>
        /// Replaces a character's placeholder <c>RoundedFigure</c> visual with its mapped Synty
        /// Humanoid prefab upgraded to <c>RangBarse/HoliCharacterCoverage</c> URP material.
        /// Returns false cleanly if the Synty prefab is absent.
        /// </summary>
        public static bool TryApplySyntyRig(GameObject competitorRoot, string competitorId)
        {
            if (competitorRoot == null || string.IsNullOrEmpty(competitorId))
            {
                return false;
            }

            // Avoid duplicating if already applied.
            Transform existing = competitorRoot.transform.Find(VisualChildName);
            if (existing != null)
            {
                return true;
            }

            RigMapping mapping = FindMapping(competitorId);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(mapping.PrefabPath);
            if (prefab == null)
            {
                return false;
            }

            Shader coverageShader = Shader.Find(CoverageShaderName);
            if (coverageShader == null)
            {
                coverageShader = Shader.Find("Universal Render Pipeline/Lit");
            }
            if (coverageShader == null)
            {
                return false;
            }

            // Instantiate purely as a visual child (strip colliders so gameplay capsule/triggers remain authoritative).
            GameObject visual = Object.Instantiate(prefab, competitorRoot.transform, false);
            visual.name = VisualChildName;
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            CharacterVisualProfile profile = CompetitorVisualRoster.FindById(competitorId);
            visual.transform.localScale = profile != null ? profile.SilhouetteScale : Vector3.one;

            Collider[] cols = visual.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                if (Application.isPlaying) Object.Destroy(cols[i]);
                else Object.DestroyImmediate(cols[i]);
            }

            // Upgrade every renderer material to RangBarse/HoliCharacterCoverage (zero pink shaders!).
            Material sharedMat = GetOrBuildCoverageMaterial(competitorId, mapping, visual, coverageShader);
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && sharedMat != null)
                {
                    renderers[i].sharedMaterial = sharedMat;
                }
            }

            // Hide legacy primitive RoundedFigure while keeping it intact as fallback.
            Transform rounded = competitorRoot.transform.Find("RoundedFigure");
            if (rounded != null)
            {
                rounded.gameObject.SetActive(false);
            }

            // Wire Animator + 18-state HumanoidController (if built) + bone motion fallback (zero T-pose!).
            Animator anim = visual.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(HoliAnimatorControllerBuilder.ControllerAssetPath);
                if (controller != null)
                {
                    anim.runtimeAnimatorController = controller;
                }
                anim.applyRootMotion = false;
            }

            HumanoidAnimationBridge bridge = competitorRoot.GetComponent<HumanoidAnimationBridge>() ?? competitorRoot.AddComponent<HumanoidAnimationBridge>();
            Transform rightHand = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.RightHand) : null;
            bridge.Configure(anim, null, competitorRoot.GetComponent<ThirdPersonMotor>(), rightHand);

            SimpleHumanoidBoneMotion boneMotion = visual.GetComponent<SimpleHumanoidBoneMotion>() ?? visual.AddComponent<SimpleHumanoidBoneMotion>();
            boneMotion.Configure(anim, competitorRoot.GetComponent<ThirdPersonMotor>(), competitorRoot.GetComponent<ColorSaturationController>());

            // Re-point ColorEliminationController and ColorCoverageRenderer to the visible Synty rig.
            ColorEliminationController elim = competitorRoot.GetComponent<ColorEliminationController>();
            if (elim != null)
            {
                elim.SetVisualRoot(visual.transform);
            }

            ColorCoverageRenderer coverage = competitorRoot.GetComponent<ColorCoverageRenderer>();
            if (coverage != null)
            {
                coverage.RefreshSkinnedMeshes();
            }

            return true;
        }

        private static Material GetOrBuildCoverageMaterial(string key, RigMapping mapping, GameObject instance, Shader shader)
        {
            if (RuntimeMaterialCache.TryGetValue(key, out Material cached) && cached != null && cached.shader == shader)
            {
                return cached;
            }

            Texture albedo = !string.IsNullOrEmpty(mapping.TexturePath)
                ? AssetDatabase.LoadAssetAtPath<Texture>(mapping.TexturePath)
                : null;
            Texture normal = !string.IsNullOrEmpty(mapping.NormalPath)
                ? AssetDatabase.LoadAssetAtPath<Texture>(mapping.NormalPath)
                : null;

            if (albedo == null)
            {
                Renderer sample = instance.GetComponentInChildren<Renderer>(true);
                if (sample != null && sample.sharedMaterial != null)
                {
                    if (sample.sharedMaterial.HasProperty("_BaseMap")) albedo = sample.sharedMaterial.GetTexture("_BaseMap");
                    if (albedo == null && sample.sharedMaterial.HasProperty("_MainTex")) albedo = sample.sharedMaterial.GetTexture("_MainTex");
                }
            }

            Material mat = new Material(shader);
            mat.name = "Mat_HoliSynty_" + key;
            if (albedo != null) mat.SetTexture("_BaseMap", albedo);
            if (normal != null) mat.SetTexture("_BumpMap", normal);
            mat.SetColor("_BaseColor", UnityEngine.Color.white);
            mat.SetFloat("_DetailPreserve", 0.72f);
            mat.SetFloat("_Smoothness", 0.24f);

            RuntimeMaterialCache[key] = mat;
            return mat;
        }

        private static RigMapping FindMapping(string competitorId)
        {
            for (int i = 0; i < Mappings.Length; i++)
            {
                if (Mappings[i].CompetitorId == competitorId)
                {
                    return Mappings[i];
                }
            }

            return Mappings[0];
        }
    }
}
