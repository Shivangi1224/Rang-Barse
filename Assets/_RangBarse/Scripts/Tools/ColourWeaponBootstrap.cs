using System.Collections.Generic;
using RangBarse.Audio;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RangBarse.Tools
{
    /// <summary>
    /// Automatically attaches and wires the 16 Holi colour weapons (items 11–26) onto
    /// <c>Player</c> in <c>Courtyard</c> using <c>RoundedFigure/RightArm/RightHand</c>
    /// without conflicting with Weapons 1–10 (<c>Q</c> / scroll). Cycle with <c>[</c> / <c>]</c>.
    /// </summary>
    public static class ColourWeaponBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttach(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttach(scene);
        }

        private static void TryAttach(Scene scene)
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
            if (player.GetComponent<ColourWeaponController>() != null)
            {
                return;
            }

            Material urpMat = FindNeutralUrpMaterial(player);

            Transform rightHand = player.transform.Find("RoundedFigure/RightArm/RightHand");
            Transform mount = rightHand != null
                ? rightHand
                : player.transform.Find("RoundedFigure/RightArm") ?? player.transform;

            ColourWeaponEffects fx = player.AddComponent<ColourWeaponEffects>();
            fx.Configure(Object.FindAnyObjectByType<PuffPool>(), urpMat);

            ColourWeaponVisualRig rig = player.AddComponent<ColourWeaponVisualRig>();
            rig.Configure(mount, urpMat);

            ColourWeaponController controller = player.AddComponent<ColourWeaponController>();
            controller.ConfigureReferences(
                fx,
                rig,
                player.GetComponent<PlayerInputReader>(),
                player.GetComponent<ProceduralCharacterAnimator>(),
                Object.FindAnyObjectByType<AudioManager>(),
                player.GetComponent<WaterWeaponBehavior>(),
                ~(1 << player.layer),
                mount,
                Camera.main);

            controller.SetSlots(LoadOrBuildSixteenWeapons());
        }

        private static Material FindNeutralUrpMaterial(GameObject player)
        {
            Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i] != null ? renderers[i].sharedMaterial : null;
                if (m == null) continue;
                if (m.name.IndexOf("Kurta", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    m.name.IndexOf("Cloth", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    m.name.IndexOf("White", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return m;
                }
            }
            return renderers.Length > 0 && renderers[0] != null ? renderers[0].sharedMaterial : null;
        }

        private static List<ColourWeaponDefinition> LoadOrBuildSixteenWeapons()
        {
            ColourWeaponDefinition[] loaded = Resources.LoadAll<ColourWeaponDefinition>("ColourWeapons");
            if (loaded != null && loaded.Length >= 16)
            {
                List<ColourWeaponDefinition> list = new List<ColourWeaponDefinition>(loaded);
                list.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));
                return list;
            }

            return new List<ColourWeaponDefinition>
            {
                Make("11_balloon_pump_filler", "Water Balloon Filler", ColourWeaponType.WaterBalloonPumpFiller, ColourDeliveryMode.BalloonFiller, 0.5f, 100f, 15f, 2f, 1f, 0f, 0f, 0f),
                Make("12_gulal_cylinder", "Gulal Cylinder", ColourWeaponType.GulalCylinderExtinguisher, ColourDeliveryMode.WidePowderCone, 0.55f, 100f, 15f, 9f, 4f, 0.34f, 0f, 6f, false, false, false, 100f, 20f, 28f),
                Make("13_gulal_shot_burst", "Gulal Shot Burst", ColourWeaponType.GulalShotPyroBurst, ColourDeliveryMode.DirectionalBurst, 0.9f, 60f, 15f, 7f, 2.8f, 0.45f, 0f, 6f),
                Make("14_confetti_cannon", "Gulal Confetti Cannon", ColourWeaponType.GulalPopperConfettiCannon, ColourDeliveryMode.ConfettiSpread, 0.85f, 6f, 1f, 8f, 3.2f, 0.34f, 0f, 8f),
                Make("15_gulal_spray_bottle", "Gulal Spray Bottle", ColourWeaponType.GulalSprayBottle, ColourDeliveryMode.CloseMist, 0.3f, 80f, 8f, 4.5f, 1.4f, 0.20f, 0.08f, 5f),
                Make("16_gulal_air_blaster", "Gulal Air Blaster", ColourWeaponType.GulalGunAirBlaster, ColourDeliveryMode.AirBlasterProjectile, 0.45f, 90f, 12f, 12f, 2.2f, 0.34f, 0f, 6f),
                Make("17_gulal_bomb_pod", "Gulal Bomb Pod", ColourWeaponType.GulalBombPod, ColourDeliveryMode.ThrowableCloudPod, 1.2f, 4f, 1f, 14f, 3.5f, 0.42f, 0f, 6f, true),
                Make("18_reusable_gulal_ball", "Reusable Gulal Ball", ColourWeaponType.ReusableGulalBall, ColourDeliveryMode.ReusableBall, 0.6f, 1f, 0f, 16f, 1.6f, 0.40f, 0f, 10f),
                Make("19_color_smoke_stick", "Color Smoke Stick", ColourWeaponType.ColorFogSmokeStick, ColourDeliveryMode.SmokeStickTrail, 0.4f, 100f, 10f, 4f, 2.6f, 0.12f, 0f, 7f, true),
                Make("20_color_smoke_bomb", "Color Smoke Bomb", ColourWeaponType.ColorSmokeBomb, ColourDeliveryMode.ThrowableSmokeVolume, 1.4f, 3f, 1f, 14f, 4.2f, 0.10f, 0f, 9f, true),
                Make("21_color_fog_gun", "Color Fog Gun", ColourWeaponType.ColorFogGun, ColourDeliveryMode.DirectionalFogStream, 0.5f, 100f, 12f, 11f, 3.0f, 0.14f, 0f, 6f, true),
                Make("22_liquid_spray_can", "Liquid Color Spray Can", ColourWeaponType.LiquidColorSprayCan, ColourDeliveryMode.PreciseLiquidSpray, 0.25f, 100f, 8f, 4.5f, 1.5f, 0.28f, 0.25f, 12f),
                Make("23_snow_foam_can", "Snow Foam Spray Can", ColourWeaponType.SnowFoamSprayCan, ColourDeliveryMode.SnowFoamCoat, 0.35f, 100f, 10f, 5.5f, 2.2f, 0.22f, 0.18f, 8f, false, false, true),
                Make("24_herbal_gulal", "Herbal Gulal Handful", ColourWeaponType.HerbalGulalDryColor, ColourDeliveryMode.DryPowderHandful, 0.45f, 100f, 10f, 6f, 2.0f, 0.34f, 0f, 10f),
                Make("25_liquid_paste_color", "Liquid / Paste Color", ColourWeaponType.LiquidPasteColor, ColourDeliveryMode.PasteHandApplication, 0.65f, 80f, 12f, 2.5f, 1.4f, 0.50f, 0.15f, 18f),
                Make("26_uv_neon_paint", "UV / Neon Glow Paint", ColourWeaponType.UvNeonGlowBodyPaint, ColourDeliveryMode.UvNeonPaint, 0.55f, 60f, 10f, 3.5f, 1.6f, 0.38f, 0f, 16f, false, true)
            };
        }

        private static ColourWeaponDefinition Make(
            string id, string title, ColourWeaponType type, ColourDeliveryMode mode,
            float cd, float cap, float cost, float range, float radius,
            float dust, float wet, float persist,
            bool obscuresAi = false, bool uv = false, bool covers = false,
            float pressMax = 0f, float pressCost = 0f, float cone = 18f)
        {
            ColourWeaponDefinition def = ScriptableObject.CreateInstance<ColourWeaponDefinition>();
            def.name = id;
            def.InitializeData(id, title, type, mode, cd, cap, cost, range, radius, dust, wet, persist, obscuresAi, uv, covers, pressMax, pressCost, cone);
            return def;
        }
    }
}
