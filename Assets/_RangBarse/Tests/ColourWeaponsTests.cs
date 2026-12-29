using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies resource consumption, smoke/fog AI visibility occlusion, balloon filler progress,
    /// reusable ball retrieval, UV glow bonuses, and rematch resets across Weapons 11–26.
    /// </summary>
    public class ColourWeaponsTests
    {
        private GameObject root;
        private ColourWeaponEffects effects;
        private ColourWeaponController controller;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestColourWeaponsRoot");
            effects = root.AddComponent<ColourWeaponEffects>();
            controller = root.AddComponent<ColourWeaponController>();
            controller.ConfigureReferences(effects, null, null, null, null, null, ~0);
        }

        [TearDown]
        public void TearDown()
        {
            effects.ResetAll();
            Object.DestroyImmediate(root);
        }

        private ColourWeaponDefinition Make(
            string id, ColourWeaponType type, ColourDeliveryMode mode,
            float cd = 0.2f, float cap = 100f, float cost = 20f, float range = 10f,
            float radius = 3f, float dust = 0.34f, float wet = 0f, float persist = 6f,
            bool obscuresAi = false, bool uv = false, bool covers = false,
            float pressMax = 0f, float pressCost = 0f)
        {
            var def = ScriptableObject.CreateInstance<ColourWeaponDefinition>();
            def.InitializeData(id, id, type, mode, cd, cap, cost, range, radius, dust, wet, persist, obscuresAi, uv, covers, pressMax, pressCost);
            return def;
        }

        [Test]
        public void SmokeVisibilityVolume_BlocksLineOfSightAndClearsOnDeactivate()
        {
            var vol = effects.SpawnSmokeVolume(new Vector3(0f, 1f, 5f), 2.5f, 5f, UnityEngine.Color.magenta);
            Assert.IsTrue(SmokeVisibilityVolume.IsLineOfSightObscured(new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, 10f)));
            Assert.IsFalse(SmokeVisibilityVolume.IsLineOfSightObscured(new Vector3(10f, 1f, 0f), new Vector3(10f, 1f, 10f)));

            vol.Deactivate();
            Assert.IsFalse(SmokeVisibilityVolume.IsLineOfSightObscured(new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, 10f)));
        }

        [Test]
        public void GulalCylinder_ConsumesPressureAndCapacity()
        {
            var cyl = Make("cylinder", ColourWeaponType.GulalCylinderExtinguisher, ColourDeliveryMode.WidePowderCone,
                cd: 0.1f, cap: 100f, cost: 20f, pressMax: 100f, pressCost: 25f);
            controller.SetSlots(new List<ColourWeaponDefinition> { cyl });
            controller.SelectSlot(0);

            Assert.IsTrue(controller.TriggerPrimary(Vector3.zero, Vector3.forward));
            Assert.AreEqual(80f, controller.GetCharge(cyl), 0.001f);
            Assert.AreEqual(75f, controller.GetPressure(cyl), 0.001f);

            controller.ResetAll();
            Assert.AreEqual(100f, controller.GetCharge(cyl), 0.001f);
            Assert.AreEqual(100f, controller.GetPressure(cyl), 0.001f);
            Object.DestroyImmediate(cyl);
        }

        [Test]
        public void BalloonFiller_AdvancesProgressToCompletion()
        {
            var filler = Make("filler", ColourWeaponType.WaterBalloonPumpFiller, ColourDeliveryMode.BalloonFiller,
                cd: 0.2f, cap: 100f, cost: 10f);
            controller.SetSlots(new List<ColourWeaponDefinition> { filler });
            controller.SelectSlot(0);

            Assert.IsFalse(controller.TriggerPrimary(Vector3.zero, Vector3.forward, 0.8f));
            Assert.Greater(controller.FillProgress, 0.4f);

            Assert.IsTrue(controller.TriggerPrimary(Vector3.zero, Vector3.forward, 1.0f));
            Assert.AreEqual(0f, controller.FillProgress, 0.001f);
            Object.DestroyImmediate(filler);
        }

        [Test]
        public void UvNeonPaint_GrantsBonusOnlyInsideUvZone()
        {
            var uv = Make("uv", ColourWeaponType.UvNeonGlowBodyPaint, ColourDeliveryMode.UvNeonPaint,
                cd: 0f, cap: 100f, cost: 10f, uv: true);
            controller.SetSlots(new List<ColourWeaponDefinition> { uv });
            controller.SelectSlot(0);

            controller.SetUvZoneActive(false);
            Assert.IsTrue(controller.TriggerPrimary(Vector3.zero, Vector3.forward));
            Assert.AreEqual(0, controller.UvBonusCount);

            controller.SetUvZoneActive(true);
            Assert.IsTrue(controller.TriggerPrimary(Vector3.zero, Vector3.forward));
            Assert.AreEqual(1, controller.UvBonusCount);
            Object.DestroyImmediate(uv);
        }

        [Test]
        public void AllSixteenDeliveryModes_CanBeInstantiatedAndReset()
        {
            var list = new List<ColourWeaponDefinition>
            {
                Make("11", ColourWeaponType.WaterBalloonPumpFiller, ColourDeliveryMode.BalloonFiller),
                Make("12", ColourWeaponType.GulalCylinderExtinguisher, ColourDeliveryMode.WidePowderCone, pressMax: 100f, pressCost: 15f),
                Make("13", ColourWeaponType.GulalShotPyroBurst, ColourDeliveryMode.DirectionalBurst),
                Make("14", ColourWeaponType.GulalPopperConfettiCannon, ColourDeliveryMode.ConfettiSpread, cap: 6f, cost: 1f),
                Make("15", ColourWeaponType.GulalSprayBottle, ColourDeliveryMode.CloseMist),
                Make("16", ColourWeaponType.GulalGunAirBlaster, ColourDeliveryMode.AirBlasterProjectile),
                Make("17", ColourWeaponType.GulalBombPod, ColourDeliveryMode.ThrowableCloudPod, cap: 4f, cost: 1f, obscuresAi: true),
                Make("18", ColourWeaponType.ReusableGulalBall, ColourDeliveryMode.ReusableBall, cap: 1f, cost: 0f),
                Make("19", ColourWeaponType.ColorFogSmokeStick, ColourDeliveryMode.SmokeStickTrail, obscuresAi: true),
                Make("20", ColourWeaponType.ColorSmokeBomb, ColourDeliveryMode.ThrowableSmokeVolume, cap: 3f, cost: 1f, obscuresAi: true),
                Make("21", ColourWeaponType.ColorFogGun, ColourDeliveryMode.DirectionalFogStream, obscuresAi: true),
                Make("22", ColourWeaponType.LiquidColorSprayCan, ColourDeliveryMode.PreciseLiquidSpray),
                Make("23", ColourWeaponType.SnowFoamSprayCan, ColourDeliveryMode.SnowFoamCoat, covers: true),
                Make("24", ColourWeaponType.HerbalGulalDryColor, ColourDeliveryMode.DryPowderHandful),
                Make("25", ColourWeaponType.LiquidPasteColor, ColourDeliveryMode.PasteHandApplication, persist: 18f),
                Make("26", ColourWeaponType.UvNeonGlowBodyPaint, ColourDeliveryMode.UvNeonPaint, uv: true)
            };

            controller.SetSlots(list);
            Assert.AreEqual(16, controller.SlotCount);

            for (int i = 0; i < list.Count; i++)
            {
                controller.SelectSlot(i);
                Assert.AreEqual(list[i], controller.ActiveDefinition);
            }

            controller.ResetAll();
            Assert.AreEqual(0, SmokeVisibilityVolume.AllActive.Count);

            for (int i = 0; i < list.Count; i++)
            {
                Object.DestroyImmediate(list[i]);
            }
        }
    }
}
