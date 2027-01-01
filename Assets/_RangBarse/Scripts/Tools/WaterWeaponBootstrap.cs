using System.Collections.Generic;
using RangBarse.Audio;
using RangBarse.Player;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RangBarse.Tools
{
    /// <summary>
    /// Automatically attaches and wires the 10-weapon water system onto the existing
    /// <c>Player</c> object when <c>Courtyard</c> loads — requiring zero manual scene editing
    /// and never modifying the existing player prefab.
    /// </summary>
    public static class WaterWeaponBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttachToActiveScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttachToActiveScene(scene);
        }

        private static void TryAttachToActiveScene(Scene scene)
        {
            if (!scene.IsValid() || scene.name != "Courtyard")
            {
                return;
            }

            ThirdPersonMotor motor = Object.FindAnyObjectByType<ThirdPersonMotor>();
            if (motor == null)
            {
                return;
            }

            GameObject player = motor.gameObject;
            WeaponInventorySelector existingSelector = player.GetComponent<WeaponInventorySelector>();
            if (existingSelector != null)
            {
                // Repair scene-saved null references (inputReader, aimCamera, streamLine) even if already attached.
                WaterWeaponBehavior existingBehavior = player.GetComponent<WaterWeaponBehavior>();
                if (existingBehavior != null)
                {
                    existingBehavior.EnsureAutoWiredReferences();
                }
                existingSelector.ConfigureReferences(
                    player.GetComponent<PlayerInputReader>(),
                    existingBehavior,
                    Object.FindAnyObjectByType<WeaponManager>());
                if (existingBehavior != null && existingBehavior.ActiveDefinition == null && existingSelector.SlotCount > 0)
                {
                    existingSelector.SelectSlot(0);
                }
                return;
            }

            // Pick an existing URP material from the player's own renderers so visuals are never pink.
            Material fallbackMat = FindExistingUrpMaterial(player);

            // Parent weapon visuals directly under RoundedFigure/RightArm/RightHand
            // (WeaponVisualRig handles the 0.13 hand-scale compensation and -10° Z leveling).
            Transform rightHand = player.transform.Find("RoundedFigure/RightArm/RightHand");
            Transform mount = rightHand != null
                ? rightHand
                : player.transform.Find("RoundedFigure/RightArm") ?? player.transform;

            WeaponVisualRig visualRig = player.GetComponent<WeaponVisualRig>();
            if (visualRig == null)
            {
                visualRig = player.AddComponent<WeaponVisualRig>();
            }
            visualRig.Configure(mount, fallbackMat);

            // Attach trajectory preview line child.
            GameObject trajGo = new GameObject("TrajectoryPreview");
            trajGo.transform.SetParent(player.transform, false);
            LineRenderer trajLine = trajGo.AddComponent<LineRenderer>();
            if (fallbackMat != null) trajLine.sharedMaterial = fallbackMat;
            TrajectoryPreviewLine trajectoryPreview = trajGo.AddComponent<TrajectoryPreviewLine>();

            // Attach stream line renderer directly on player for raycast water streams.
            LineRenderer streamLine = player.GetComponent<LineRenderer>();
            if (streamLine == null)
            {
                streamLine = player.AddComponent<LineRenderer>();
                streamLine.startWidth = 0.08f;
                streamLine.endWidth = 0.05f;
                streamLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                streamLine.receiveShadows = false;
                if (fallbackMat != null) streamLine.sharedMaterial = fallbackMat;
                streamLine.enabled = false;
            }

            // Attach and wire WaterWeaponBehavior directly (zero reflection, WebGL-safe).
            WaterWeaponBehavior behavior = player.AddComponent<WaterWeaponBehavior>();
            behavior.ConfigureReferences(
                mount,
                Camera.main,
                Object.FindAnyObjectByType<WaterBalloonPool>(),
                Object.FindAnyObjectByType<PuffPool>(),
                trajectoryPreview,
                visualRig,
                player.GetComponent<ProceduralCharacterAnimator>(),
                Object.FindAnyObjectByType<OverTheShoulderCamera>(),
                Object.FindAnyObjectByType<AimRingView>(),
                Object.FindAnyObjectByType<AudioManager>(),
                player.GetComponent<PlayerInputReader>(),
                ~(1 << player.layer));

            // Load all 10 WeaponDefinition assets from Resources/Weapons (with guaranteed fallback).
            List<WeaponDefinition> weapons = LoadOrBuildTenWeapons();

            WeaponInventorySelector selector = player.AddComponent<WeaponInventorySelector>();
            selector.ConfigureReferences(
                player.GetComponent<PlayerInputReader>(),
                behavior,
                Object.FindAnyObjectByType<WeaponManager>());
            selector.SetSlots(weapons);
            selector.SelectSlot(0);

            // Spawn compact top-right HUD card so every weapon swap & resource bar is immediately visible.
            GameObject hudGo = new GameObject(
                "WaterWeaponHUD_Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler));
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0)
            {
                hudGo.layer = uiLayer;
            }
            hudGo.SetActive(true);
            WaterWeaponHud hud = hudGo.AddComponent<WaterWeaponHud>();
            hud.Initialize(selector, behavior);
        }

        private static List<WeaponDefinition> LoadOrBuildTenWeapons()
        {
            WeaponDefinition[] loaded = Resources.LoadAll<WeaponDefinition>("Weapons");
            if (loaded != null && loaded.Length >= 10)
            {
                List<WeaponDefinition> list = new List<WeaponDefinition>(loaded);
                list.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));
                return list;
            }

            // Fallback in case Resources assets are not yet imported.
            return new List<WeaponDefinition>
            {
                Make("syringe_pichkari", "Syringe Pichkari", WaterWeaponType.SyringePichkari, WeaponFireMode.RaycastBurst, 0.65f, 10f, 100f, 20f, 0f, 0f, 0, false, true, 1.0f, 1, false),
                Make("pump_action_gun", "Pump-Action Water Gun", WaterWeaponType.PumpActionWaterGun, WeaponFireMode.RaycastBurst, 0.45f, 16f, 120f, 15f, 100f, 0f, 0, true, false, 1.0f, 1, false),
                Make("pressure_tank_gun", "Pressure Tank Water Gun", WaterWeaponType.PressureTankWaterGun, WeaponFireMode.ContinuousStream, 0.05f, 18f, 150f, 20f, 100f, 0f, 0, false, false, 0.95f, 1, false),
                Make("backpack_tank_pichkari", "Backpack Tank Pichkari", WaterWeaponType.BackpackTankPichkari, WeaponFireMode.ContinuousStream, 0.04f, 17f, 320f, 18f, 0f, 0f, 0, false, false, 0.82f, 1, false),
                Make("electric_motorized_gun", "Electric Water Gun", WaterWeaponType.ElectricMotorizedGun, WeaponFireMode.AutoPulse, 0.16f, 17f, 140f, 8f, 0f, 100f, 0, false, false, 1.0f, 1, false),
                Make("metal_brass_pichkari", "Metal Brass Pichkari", WaterWeaponType.MetalBrassPichkari, WeaponFireMode.ChargeReleaseStream, 1.0f, 24f, 110f, 24f, 0f, 0f, 0, false, true, 0.94f, 1, false),
                Make("novelty_pichkari", "Novelty Pichkari", WaterWeaponType.CharacterNoveltyPichkari, WeaponFireMode.MultiStreamPattern, 0.55f, 13f, 130f, 16f, 0f, 0f, 0, false, false, 1.0f, 5, false),
                Make("water_balloons", "Water Balloons", WaterWeaponType.WaterBalloons, WeaponFireMode.PhysicsBalloon, 1.05f, 22f, 0f, 0f, 0f, 0f, 4, false, false, 1.0f, 1, true),
                Make("quick_fill_bunch", "Quick-Fill Balloon Bunch", WaterWeaponType.QuickFillBalloonBunch, WeaponFireMode.RapidBalloonBunch, 0.32f, 19f, 0f, 0f, 0f, 0f, 8, false, false, 1.0f, 1, true),
                Make("balloon_slingshot", "Water Balloon Slingshot", WaterWeaponType.WaterBalloonSlingshot, WeaponFireMode.ChargedBalloonLauncher, 1.2f, 32f, 0f, 0f, 0f, 0f, 5, false, true, 0.96f, 1, true)
            };
        }

        private static WeaponDefinition Make(
            string id, string title, WaterWeaponType type, WeaponFireMode mode,
            float cd, float range, float water, float wCost, float pressure, float battery,
            int batch, bool pump, bool charge, float moveMult, int rays, bool traj)
        {
            WeaponDefinition def = ScriptableObject.CreateInstance<WeaponDefinition>();
            def.name = id;
            def.InitializeWaterWeaponData(id, title, type, mode, cd, range, water, wCost, pressure, battery, batch, pump, charge, moveMult, rays, traj);
            return def;
        }

        private static Material FindExistingUrpMaterial(GameObject player)
        {
            Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i] != null ? renderers[i].sharedMaterial : null;
                if (m == null) continue;
                string matName = m.name;
                if (matName.IndexOf("Kurta", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    matName.IndexOf("Cloth", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    matName.IndexOf("White", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return m;
                }
            }
            return renderers.Length > 0 && renderers[0] != null ? renderers[0].sharedMaterial : null;
        }
    }
}
