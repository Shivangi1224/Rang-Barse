using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RangBarse.Tools
{
    /// <summary>
    /// Development-only combat diagnostics overlay (toggle with <c>F9</c>).
    /// Shows live input, cursor, camera, weapon, muzzle, fire result, hit collider,
    /// target saturation, and colour application status. Compiled out in release builds.
    /// </summary>
    public class CombatDiagnosticsOverlay : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private bool isVisible;
        private PlayerInputReader inputReader;
        private WaterWeaponBehavior waterWeapon;
        private OverTheShoulderCamera shoulderCamera;
        private GUIStyle boxStyle;
        private GUIStyle textStyle;

        public bool IsVisible => isVisible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInstall()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryInstall(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryInstall(scene);
        }

        private static void TryInstall(Scene scene)
        {
            if (!scene.IsValid() || scene.name != "Courtyard") return;
            if (FindAnyObjectByType<CombatDiagnosticsOverlay>() != null) return;

            GameObject go = new GameObject("CombatDiagnosticsOverlay_F9");
            go.AddComponent<CombatDiagnosticsOverlay>();
        }

        /// <summary>Explicitly toggles diagnostic display visibility.</summary>
        public void SetVisible(bool visible)
        {
            isVisible = visible;
        }

        private void Start()
        {
            CacheReferences();
        }

        private void CacheReferences()
        {
            if (inputReader == null) inputReader = FindAnyObjectByType<PlayerInputReader>();
            if (waterWeapon == null)
            {
                ThirdPersonMotor motor = FindAnyObjectByType<ThirdPersonMotor>();
                if (motor != null) waterWeapon = motor.GetComponent<WaterWeaponBehavior>();
            }
            if (shoulderCamera == null) shoulderCamera = FindAnyObjectByType<OverTheShoulderCamera>();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
            {
                isVisible = !isVisible;
                CacheReferences();
            }
        }

        private void OnGUI()
        {
            if (!isVisible)
            {
                return;
            }

            if (boxStyle == null)
            {
                boxStyle = new GUIStyle(GUI.skin.box);
                textStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    richText = true
                };
                textStyle.normal.textColor = UnityEngine.Color.white;
            }

            CacheReferences();

            bool focus = inputReader != null && inputReader.HasApplicationFocus;
            bool locked = inputReader != null && inputReader.IsCursorLocked;
            Vector2 delta = inputReader != null ? inputReader.LastLookDelta : Vector2.zero;
            bool fireRec = inputReader != null && inputReader.FireInputReceivedRecently;
            string weaponName = waterWeapon != null && waterWeapon.ActiveDefinition != null ? waterWeapon.ActiveDefinition.DisplayName : "NONE";
            bool weaponEnabled = waterWeapon != null && waterWeapon.enabled;
            string waterRem = waterWeapon != null && waterWeapon.ActiveState != null
                ? $"{waterWeapon.ActiveState.Water:F1} / {waterWeapon.ActiveState.MaxWater:F0}"
                : "N/A";
            string pressure = waterWeapon != null && waterWeapon.ActiveState != null
                ? $"{waterWeapon.ActiveState.Pressure:F1} / {waterWeapon.ActiveState.MaxPressure:F0}"
                : "N/A";
            string fireResult = waterWeapon != null ? waterWeapon.LastFireResult : "NO WEAPON";
            bool muzzleValid = waterWeapon != null && waterWeapon.HasValidMuzzle;
            string hitObj = waterWeapon != null ? waterWeapon.LastHitObjectName : "-";
            string hitCol = waterWeapon != null ? waterWeapon.LastHitColliderName : "-";
            string resolved = waterWeapon != null ? waterWeapon.LastResolvedTargetName : "-";
            string satText = waterWeapon != null ? $"{waterWeapon.LastTargetSaturation:F1} / 100" : "0 / 100";
            string colApplied = waterWeapon != null && waterWeapon.LastColourApplied ? "YES" : "NO";
            string camAngles = shoulderCamera != null ? $"Yaw {shoulderCamera.CurrentYaw:F1}  Pitch {shoulderCamera.CurrentPitch:F1}" : "-";

            Rect panel = new Rect(16f, 155f, 380f, 356f);
            GUI.Box(panel, "COMBAT DIAGNOSTICS (F9 to toggle)", boxStyle);

            GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 26f, panel.width - 24f, panel.height - 34f));
            GUILayout.Label($"Input Focus: <b>{(focus ? "YES" : "NO")}</b>", textStyle);
            GUILayout.Label($"Cursor Locked: <b>{(locked ? "YES" : "NO")}</b>  ({camAngles})", textStyle);
            GUILayout.Label($"Mouse Delta: <b>{delta.x:F2}, {delta.y:F2}</b>", textStyle);
            GUILayout.Label($"Fire Input: <b>{(fireRec ? "RECEIVED" : "NOT RECEIVED")}</b>", textStyle);
            GUILayout.Label($"Active Weapon: <b>{weaponName}</b>", textStyle);
            GUILayout.Label($"Weapon Enabled: <b>{(weaponEnabled ? "YES" : "NO")}</b>", textStyle);
            GUILayout.Label($"Water Remaining: <b>{waterRem}</b>", textStyle);
            GUILayout.Label($"Pressure: <b>{pressure}</b>", textStyle);
            GUILayout.Label($"Fire Result: <b>{fireResult}</b>", textStyle);
            GUILayout.Label($"Muzzle Valid: <b>{(muzzleValid ? "YES" : "NO")}</b>", textStyle);
            GUILayout.Label($"Last Hit Object: <b>{hitObj}</b>", textStyle);
            GUILayout.Label($"Last Hit Collider: <b>{hitCol}</b>", textStyle);
            GUILayout.Label($"Resolved Target: <b>{resolved}</b>", textStyle);
            GUILayout.Label($"Target Saturation: <b>{satText}</b>", textStyle);
            GUILayout.Label($"Colour Applied: <b>{colApplied}</b>", textStyle);
            GUILayout.EndArea();
        }
#endif
    }
}
