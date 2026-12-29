using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Ensures TextMeshPro Essential Resources (<c>Assets/TextMesh Pro/Resources/TMP Settings.asset</c>)
    /// are imported automatically without modal dialogs, eliminating all <c>TMP_Settings</c>
    /// <see cref="System.NullReferenceException"/> errors at edit time, play time, and in builds.
    /// </summary>
    [InitializeOnLoad]
    public static class TMPEssentialsAutoImporter
    {
        private const string SessionKey = "RangBarse_TMP_AutoImported";
        private const string SettingsAssetPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        static TMPEssentialsAutoImporter()
        {
            EditorApplication.delayCall += TryImportIfSafe;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                TryImportIfSafe();
            }
        }

        private static void TryImportIfSafe()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            EnsureEssentialsImported();
        }

        /// <summary>Imports TMP Essential Resources if the settings asset is missing (Edit Mode only).</summary>
        [MenuItem("Rang Barse/Import TMP Essential Resources")]
        public static void EnsureEssentialsImported()
        {
            if (File.Exists(SettingsAssetPath))
            {
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.Log("[RangBarse] Deferring TMP Essential Resources import until Edit Mode.");
                return;
            }

            if (SessionState.GetBool(SessionKey, false))
            {
                return;
            }

            SessionState.SetBool(SessionKey, true);
            Debug.Log("[RangBarse] TextMeshPro Essential Resources not found. Importing silently...");
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            AssetDatabase.Refresh();
        }
    }
}
