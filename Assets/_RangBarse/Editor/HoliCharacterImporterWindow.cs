using System.Text;
using RangBarse.Color;
using RangBarse.Player;
using UnityEditor;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Editor utility to validate and upgrade imported semi-realistic Humanoid FBX characters
    /// to <c>RangBarse/HoliCharacterCoverage</c> URP materials (preserving existing albedo/normal
    /// textures), verify Humanoid rigs and RightHand/Head sockets, and attach core gameplay components.
    /// </summary>
    public sealed class HoliCharacterImporterWindow : EditorWindow
    {
        private const string CoverageShaderName = "RangBarse/HoliCharacterCoverage";

        private GameObject targetCharacter;
        private string reportText = "Assign a Humanoid character GameObject or prefab instance, then click Validate or Upgrade.";

        [MenuItem("Rang Barse/Art/Character Rig & Coverage Importer")]
        public static void OpenWindow()
        {
            GetWindow<HoliCharacterImporterWindow>("Character Importer");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Holi Battlegrounds — Humanoid Character Pipeline", EditorStyles.boldLabel);
            EditorGUILayout.Space(6);

            targetCharacter = (GameObject)EditorGUILayout.ObjectField("Character Root", targetCharacter, typeof(GameObject), true);

            EditorGUILayout.Space(8);
            using (new EditorGUI.DisabledScope(targetCharacter == null))
            {
                if (GUILayout.Button("1. Validate Rig, Sockets & Shaders", GUILayout.Height(30)))
                {
                    ValidateCharacter(targetCharacter);
                }

                if (GUILayout.Button("2. Upgrade Materials to Multi-Pigment URP Shader", GUILayout.Height(30)))
                {
                    UpgradeMaterials(targetCharacter);
                }

                if (GUILayout.Button("3. Attach Colour Saturation & Humanoid Bridge", GUILayout.Height(30)))
                {
                    AttachGameplayComponents(targetCharacter);
                }
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.HelpBox(reportText, MessageType.Info);
        }

        private void ValidateCharacter(GameObject root)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== Validation: {root.name} ===");

            Animator anim = root.GetComponentInChildren<Animator>(true);
            if (anim == null)
            {
                sb.AppendLine("RIG: Missing Animator (required for Humanoid animation retargeting).");
            }
            else if (!anim.isHuman)
            {
                sb.AppendLine("RIG: Animator found, but Avatar is NOT Humanoid. Set Rig -> Animation Type = Humanoid.");
            }
            else
            {
                Transform rh = anim.GetBoneTransform(HumanBodyBones.RightHand);
                Transform hd = anim.GetBoneTransform(HumanBodyBones.Head);
                sb.AppendLine($"RIG: Humanoid OK | RightHand={(rh != null ? rh.name : "MISSING")} | Head={(hd != null ? hd.name : "MISSING")}");
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            int pinkCount = 0;
            int urpCount = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i].sharedMaterial;
                if (m == null || m.shader == null || m.shader.name.Contains("Error"))
                {
                    pinkCount++;
                }
                else if (m.shader.name.Contains("Universal Render Pipeline") || m.shader.name == CoverageShaderName)
                {
                    urpCount++;
                }
            }

            sb.AppendLine($"MATERIALS: {renderers.Length} renderers | URP/Holi={urpCount} | Broken/Pink={pinkCount}");
            reportText = sb.ToString();
            Debug.Log(reportText);
        }

        private void UpgradeMaterials(GameObject root)
        {
            Shader coverageShader = Shader.Find(CoverageShaderName);
            if (coverageShader == null)
            {
                reportText = $"Shader '{CoverageShaderName}' not found. Reimport Assets/_RangBarse/Shaders/HoliCharacterCoverage.shader.";
                Debug.LogError(reportText);
                return;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            int upgraded = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i].sharedMaterial;
                if (m == null || m.shader == coverageShader) continue;

                Texture albedo = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : (m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null);
                Texture normal = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
                UnityEngine.Color tint = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color") ? m.GetColor("_Color") : UnityEngine.Color.white);

                Undo.RecordObject(m, "Upgrade to HoliCharacterCoverage");
                m.shader = coverageShader;
                if (albedo != null) m.SetTexture("_BaseMap", albedo);
                if (normal != null) m.SetTexture("_BumpMap", normal);
                m.SetColor("_BaseColor", tint);
                EditorUtility.SetDirty(m);
                upgraded++;
            }

            reportText = $"Upgraded {upgraded} material(s) to {CoverageShaderName} while preserving existing albedo and normal maps.";
            Debug.Log(reportText);
        }

        private void AttachGameplayComponents(GameObject root)
        {
            Undo.RegisterFullObjectHierarchyUndo(root, "Attach Holi Character Components");

            if (root.GetComponent<ColorBody>() == null) root.AddComponent<ColorBody>();
            if (root.GetComponent<ColorCoverageRenderer>() == null) root.AddComponent<ColorCoverageRenderer>();
            if (root.GetComponent<ColorSaturationController>() == null) root.AddComponent<ColorSaturationController>();
            if (root.GetComponent<ColorEliminationController>() == null) root.AddComponent<ColorEliminationController>();
            HumanoidAnimationBridge bridge = root.GetComponent<HumanoidAnimationBridge>() ?? root.AddComponent<HumanoidAnimationBridge>();

            Animator anim = root.GetComponentInChildren<Animator>(true);
            Transform socket = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.RightHand) : null;
            bridge.Configure(anim, root.GetComponent<ProceduralCharacterAnimator>(), root.GetComponent<ThirdPersonMotor>(), socket);

            EditorUtility.SetDirty(root);
            reportText = $"Attached ColorBody, ColorCoverageRenderer, ColorSaturationController, ColorEliminationController, and HumanoidAnimationBridge to {root.name}.";
            Debug.Log(reportText);
        }
    }
}
