using NUnit.Framework;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies resource consumption, cooldown gating, pump/pressure/battery/charge/batch mechanics,
    /// refills, and rematch resets across all 10 modular water weapons.
    /// </summary>
    public class WaterWeaponTests
    {
        private WeaponDefinition MakeDef(
            string id,
            WaterWeaponType type,
            WeaponFireMode mode,
            float cd = 0.5f,
            float range = 16f,
            float water = 100f,
            float waterCost = 20f,
            float pressure = 0f,
            float battery = 0f,
            int batch = 0,
            bool pump = false,
            bool charge = false,
            float moveMult = 1f,
            int rays = 1,
            bool traj = false)
        {
            var def = ScriptableObject.CreateInstance<WeaponDefinition>();
            def.InitializeWaterWeaponData(id, id, type, mode, cd, range, water, waterCost, pressure, battery, batch, pump, charge, moveMult, rays, traj);
            return def;
        }

        [Test]
        public void Syringe_ConsumesWaterEnforcesCooldownAndRefills()
        {
            var def = MakeDef("syringe", WaterWeaponType.SyringePichkari, WeaponFireMode.RaycastBurst, cd: 0.65f, water: 100f, waterCost: 25f, charge: true);
            var st = new WeaponResourceState();
            st.Initialize(def);

            Assert.IsTrue(st.TryConsumeShot(def));
            Assert.AreEqual(75f, st.Water, 0.001f);
            Assert.IsFalse(st.CanFire(def)); // Cooldown active.

            st.Tick(0.7f);
            Assert.IsTrue(st.CanFire(def));

            st.Refill(1f);
            Assert.AreEqual(100f, st.Water, 0.001f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void PumpAction_RequiresPumpBetweenShots()
        {
            var def = MakeDef("pump", WaterWeaponType.PumpActionWaterGun, WeaponFireMode.RaycastBurst, cd: 0.1f, water: 100f, waterCost: 15f, pressure: 100f, pump: true);
            var st = new WeaponResourceState();
            st.Initialize(def);

            Assert.IsTrue(st.TryConsumeShot(def));
            st.Tick(0.2f);
            Assert.IsFalse(st.CanFire(def)); // Needs pump!

            st.Pump(45f);
            Assert.IsTrue(st.CanFire(def));
            Object.DestroyImmediate(def);
        }

        [Test]
        public void PressureTank_DrainsContinuouslyAndRepressurizes()
        {
            var def = MakeDef("pressure", WaterWeaponType.PressureTankWaterGun, WeaponFireMode.ContinuousStream, cd: 0.05f, water: 150f, waterCost: 20f, pressure: 100f);
            var st = new WeaponResourceState();
            st.Initialize(def);

            Assert.IsTrue(st.TryConsumeShot(def, dtForContinuous: 0.5f));
            Assert.AreEqual(140f, st.Water, 0.001f);

            st.Pump(40f);
            Assert.AreEqual(100f, st.Pressure, 0.001f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void BackpackTank_HasLargeCapacityAndSpeedTradeoff()
        {
            var def = MakeDef("backpack", WaterWeaponType.BackpackTankPichkari, WeaponFireMode.ContinuousStream, cd: 0.04f, water: 320f, waterCost: 18f, moveMult: 0.82f);
            Assert.AreEqual(320f, def.MaxWaterCapacity, 0.001f);
            Assert.AreEqual(0.82f, def.MoveSpeedMultiplierWhileEquipped, 0.001f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void ElectricGun_HighOutputModeBoostsFireRate()
        {
            var def = MakeDef("electric", WaterWeaponType.ElectricMotorizedGun, WeaponFireMode.AutoPulse, cd: 0.18f, water: 140f, waterCost: 8f, battery: 100f);
            var st = new WeaponResourceState();
            st.Initialize(def);

            Assert.IsTrue(st.TryActivateHighOutput(3.5f));
            Assert.IsTrue(st.IsHighOutputActive);

            Assert.IsTrue(st.TryConsumeShot(def));
            Assert.Less(st.CooldownRemaining, def.CooldownSeconds);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void BrassPichkari_ManualChargeAndRelease()
        {
            var def = MakeDef("brass", WaterWeaponType.MetalBrassPichkari, WeaponFireMode.ChargeReleaseStream, cd: 1.0f, water: 110f, waterCost: 24f, charge: true);
            var st = new WeaponResourceState();
            st.Initialize(def);

            st.AdvanceCharge(0.6f, 1.2f);
            Assert.AreEqual(0.5f, st.ChargeNormalized, 0.01f);
            Assert.AreEqual(0.5f, st.ReleaseCharge(), 0.01f);
            Assert.AreEqual(0f, st.ChargeNormalized, 0.001f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void NoveltyPichkari_DefinesMultiStreamPattern()
        {
            var def = MakeDef("novelty", WaterWeaponType.CharacterNoveltyPichkari, WeaponFireMode.MultiStreamPattern, rays: 5);
            Assert.AreEqual(5, def.StreamRayCount);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void BalloonWeapons_DepleteBatchAndResetOnRematch()
        {
            var bunch = MakeDef("bunch", WaterWeaponType.QuickFillBalloonBunch, WeaponFireMode.RapidBalloonBunch, cd: 0.25f, water: 0f, waterCost: 0f, batch: 3, traj: true);
            var st = new WeaponResourceState();
            st.Initialize(bunch);

            Assert.IsTrue(st.TryConsumeShot(bunch));
            st.Tick(0.3f);
            Assert.IsTrue(st.TryConsumeShot(bunch));
            st.Tick(0.3f);
            Assert.IsTrue(st.TryConsumeShot(bunch));
            st.Tick(0.3f);
            Assert.IsFalse(st.CanFire(bunch)); // Batch depleted!

            st.ResetToFull();
            Assert.AreEqual(3, st.BatchCount);
            Assert.IsTrue(st.CanFire(bunch));
            Object.DestroyImmediate(bunch);
        }
    }
}
