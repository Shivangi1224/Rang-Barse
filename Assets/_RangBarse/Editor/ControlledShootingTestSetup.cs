using RangBarse.Color;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEditor;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Temporary controlled shooting test setup (Phase 11): places a stationary AI target
    /// exactly 5m directly in front of the player, equips <c>Syringe Pichkari</c> with full
    /// water &amp; pressure, and enables the F9 <see cref="CombatDiagnosticsOverlay"/>.
    /// </summary>
    public static class ControlledShootingTestSetup
    {
        private const string DummyName = "QA_TestDummy_5m";

        [MenuItem("Rang Barse/QA/Spawn Controlled Shooting Test (5m AI)")]
        public static void SpawnFiveMeterTest()
        {
            RemoveFiveMeterTest();

            ThirdPersonMotor motor = Object.FindAnyObjectByType<ThirdPersonMotor>();
            if (motor == null)
            {
                Debug.LogWarning("[ControlledShootingTest] No active Player (ThirdPersonMotor) found in scene.");
                return;
            }

            // Place stationary test AI exactly 5m in front of the player at ground height.
            Vector3 spawnPos = motor.transform.position + motor.transform.forward * 5.0f;
            spawnPos.y = motor.transform.position.y;

            GameObject dummy = new GameObject(DummyName);
            dummy.transform.position = spawnPos;
            dummy.transform.rotation = Quaternion.LookRotation(-motor.transform.forward, Vector3.up);

            CapsuleCollider cc = dummy.AddComponent<CapsuleCollider>();
            cc.height = 1.8f;
            cc.radius = 0.36f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            // Simple visible torso/head/arms/legs test silhouette using URP Lit so splats show immediately.
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            Material whiteMat = new Material(sh);
            whiteMat.name = "Mat_QA_TestDummy";
            whiteMat.SetColor("_BaseColor", UnityEngine.Color.white);

            GameObject torso = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            torso.name = "Zone_Torso";
            torso.transform.SetParent(dummy.transform, false);
            torso.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            torso.transform.localScale = new Vector3(0.62f, 0.52f, 0.42f);
            Object.DestroyImmediate(torso.GetComponent<Collider>());
            torso.GetComponent<Renderer>().sharedMaterial = whiteMat;

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Zone_Head";
            head.transform.SetParent(dummy.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.56f, 0f);
            head.transform.localScale = Vector3.one * 0.34f;
            Object.DestroyImmediate(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().sharedMaterial = whiteMat;

            ColorBody body = dummy.AddComponent<ColorBody>();
            ColorCoverageRenderer cov = dummy.AddComponent<ColorCoverageRenderer>();
            cov.Configure(body, head.GetComponent<Renderer>(), torso.GetComponent<Renderer>(), null, null, null, null);

            ColorSaturationController sat = dummy.AddComponent<ColorSaturationController>();
            sat.Configure("QA_Target_5m", RangColor.Yellow, -1, ColorSaturationController.DefaultMaxSaturation);

            ColorEliminationController elim = dummy.AddComponent<ColorEliminationController>();
            elim.Configure(false, sat, null, dummy.transform);

            // Equip Syringe Pichkari at full water/pressure on the player.
            WeaponInventorySelector selector = motor.GetComponent<WeaponInventorySelector>();
            if (selector != null && selector.SlotCount > 0)
            {
                selector.SelectSlot(0);
            }
            WaterWeaponBehavior water = motor.GetComponent<WaterWeaponBehavior>();
            if (water != null)
            {
                water.EnsureAutoWiredReferences();
                water.ResetAllWeapons();
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            CombatDiagnosticsOverlay overlay = Object.FindAnyObjectByType<CombatDiagnosticsOverlay>();
            if (overlay == null)
            {
                overlay = new GameObject("CombatDiagnosticsOverlay_F9").AddComponent<CombatDiagnosticsOverlay>();
            }
            overlay.SetVisible(true);
#endif

            Debug.Log($"[ControlledShootingTest] Spawned {DummyName} at 5.0m ahead ({spawnPos}). Syringe Pichkari reset to full and F9 overlay enabled.");
        }

        [MenuItem("Rang Barse/QA/Remove Controlled Shooting Test")]
        public static void RemoveFiveMeterTest()
        {
            GameObject existing = GameObject.Find(DummyName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }
    }
}
