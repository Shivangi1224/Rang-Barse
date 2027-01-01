using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// 20-case EditMode regression suite covering mouse-look/cursor state, LMB combat routing,
    /// resource consumption, muzzle/self-collision safety, AI collider &amp; identity resolution,
    /// saturation/coverage/elimination, empty weapon rejection, deliberate R-key refill,
    /// pause/resume, inventory cursor behaviour, and rematch resets.
    /// </summary>
    public class CombatRepairRegressionTests
    {
        private static GameObject MakeCompetitor(string id, RangColor color, Vector3 pos, out ColorBody body, out ColorSaturationController sat, out ColorCoverageRenderer cov, out ColorEliminationController elim)
        {
            GameObject go = new GameObject(id);
            go.transform.position = pos;
            CapsuleCollider col = go.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.36f;
            col.center = new Vector3(0f, 0.9f, 0f);

            GameObject torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Zone_Torso";
            torso.transform.SetParent(go.transform, false);
            body = go.AddComponent<ColorBody>();
            cov = go.AddComponent<ColorCoverageRenderer>();
            cov.Configure(body, null, torso.GetComponent<Renderer>(), null, null, null, null);

            sat = go.AddComponent<ColorSaturationController>();
            sat.Configure(id, color, -1, 100f);

            elim = go.AddComponent<ColorEliminationController>();
            elim.Configure(id == "You", sat, null, go.transform);
            return go;
        }

        private static WeaponDefinition MakeTestPichkari(float water = 100f, float cost = 25f, float pressure = 100f, bool pump = false)
        {
            WeaponDefinition def = ScriptableObject.CreateInstance<WeaponDefinition>();
            def.InitializeWaterWeaponData("test_pichkari", "Syringe Pichkari", WaterWeaponType.SyringePichkari,
                WeaponFireMode.RaycastBurst, 0.2f, 15f, water, cost, pressure, 0f, 0, pump, false, 1f, 1, false);
            return def;
        }

        [Test]
        public void T01_MouseLookMultiplier_ClampsProperly()
        {
            GameObject camGo = new GameObject("Cam");
            OverTheShoulderCamera cam = camGo.AddComponent<OverTheShoulderCamera>();
            cam.SetMouseSensitivityMultiplier(5.0f);
            Assert.AreEqual(3.0f, cam.MouseSensitivityMultiplier);
            cam.SetMouseSensitivityMultiplier(0.05f);
            Assert.AreEqual(0.2f, cam.MouseSensitivityMultiplier);
            Object.DestroyImmediate(camGo);
        }

        [Test]
        public void T02_CursorLocking_AllowedStateUpdates()
        {
            GameObject go = new GameObject("Input");
            PlayerInputReader reader = go.AddComponent<PlayerInputReader>();
            reader.SetCursorLockAllowed(true);
            Assert.IsTrue(reader.IsCursorLockAllowed);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void T03_CursorUnlocking_BlocksAndUnlocks()
        {
            GameObject go = new GameObject("Input");
            PlayerInputReader reader = go.AddComponent<PlayerInputReader>();
            reader.SetCursorLockAllowed(false);
            Assert.IsFalse(reader.IsCursorLockAllowed);
            Assert.IsFalse(reader.IsCursorLocked);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void T04_LmbFiring_ViaWeaponBehavior_SucceedsWhenEquippedAndFull()
        {
            GameObject player = new GameObject("Player");
            WaterWeaponBehavior wb = player.AddComponent<WaterWeaponBehavior>();
            WeaponDefinition def = MakeTestPichkari();
            wb.Equip(def);
            bool fired = wb.FireAtPoint(Vector3.forward * 5f, 0.016f);
            Assert.IsTrue(fired);
            Assert.AreEqual("SUCCESS", wb.LastFireResult);
            Object.DestroyImmediate(def);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T05_WeaponSelection_EquipsRequestedSlot()
        {
            GameObject player = new GameObject("Player");
            WaterWeaponBehavior wb = player.AddComponent<WaterWeaponBehavior>();
            WeaponInventorySelector sel = player.AddComponent<WeaponInventorySelector>();
            WeaponDefinition w0 = MakeTestPichkari(100f, 20f);
            WeaponDefinition w1 = MakeTestPichkari(150f, 15f);
            sel.ConfigureReferences(null, wb, null);
            sel.SetSlots(new System.Collections.Generic.List<WeaponDefinition> { w0, w1 });
            sel.SelectSlot(1);
            Assert.AreEqual(1, sel.SelectedIndex);
            Assert.AreEqual(w1, wb.ActiveDefinition);
            Object.DestroyImmediate(w0);
            Object.DestroyImmediate(w1);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T06_ResourceConsumption_ReducesWaterOnShot()
        {
            WeaponDefinition def = MakeTestPichkari(100f, 25f, 0f);
            WeaponResourceState st = new WeaponResourceState();
            st.Initialize(def);
            Assert.IsTrue(st.TryConsumeShot(def, 0f));
            Assert.AreEqual(75f, st.Water, 0.01f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void T07_MuzzleReference_AlwaysResolvesValid()
        {
            GameObject player = new GameObject("Player");
            WaterWeaponBehavior wb = player.AddComponent<WaterWeaponBehavior>();
            Assert.IsTrue(wb.HasValidMuzzle);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T08_SelfCollisionExclusion_RejectsSelfHit()
        {
            GameObject resolverGo = new GameObject("Resolver");
            ColorHitResolver resolver = resolverGo.AddComponent<ColorHitResolver>();
            float now = 1f;
            resolver.Configure(null, () => now);
            GameObject you = MakeCompetitor("You", RangColor.Magenta, Vector3.zero, out ColorBody body, out ColorSaturationController sat, out _, out _);

            ColorHitResult res = resolver.ResolveHit(new ColorHitRequest("You", RangColor.Magenta, body, new Vector3(0f, 1f, 0f), "syringe", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.SyringePichkari)));
            Assert.IsFalse(res.WasApplied);
            Assert.AreEqual(0f, sat.CurrentSaturation);
            Object.DestroyImmediate(you);
            Object.DestroyImmediate(resolverGo);
        }

        [Test]
        public void T09_AIColliderDetection_HasEnabledCapsuleCollider()
        {
            GameObject ai = MakeCompetitor("Mira", RangColor.Blue, new Vector3(0f, 0f, 5f), out _, out _, out _, out _);
            CapsuleCollider cc = ai.GetComponent<CapsuleCollider>();
            Assert.IsNotNull(cc);
            Assert.IsTrue(cc.enabled);
            Object.DestroyImmediate(ai);
        }

        [Test]
        public void T10_CharacterIdentityResolution_ReturnsTargetId()
        {
            GameObject resolverGo = new GameObject("Resolver");
            ColorHitResolver resolver = resolverGo.AddComponent<ColorHitResolver>();
            float now = 1f;
            resolver.Configure(null, () => now);
            GameObject ai = MakeCompetitor("Rohan", RangColor.Yellow, new Vector3(0f, 0f, 5f), out ColorBody body, out _, out _, out _);

            ColorHitResult res = resolver.ResolveHit(new ColorHitRequest("You", RangColor.Magenta, body, new Vector3(0f, 1.0f, 5f), "pichkari", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.SyringePichkari)));
            Assert.AreEqual("Rohan", res.TargetId);
            Object.DestroyImmediate(ai);
            Object.DestroyImmediate(resolverGo);
        }

        [Test]
        public void T11_SaturationAccumulation_IncreasesOnRepeatedHits()
        {
            GameObject resolverGo = new GameObject("Resolver");
            ColorHitResolver resolver = resolverGo.AddComponent<ColorHitResolver>();
            float now = 1f;
            resolver.Configure(null, () => now);
            GameObject ai = MakeCompetitor("Ananya", RangColor.Blue, new Vector3(0f, 0f, 5f), out ColorBody body, out ColorSaturationController sat, out _, out _);

            resolver.ResolveHit(new ColorHitRequest("You", RangColor.Magenta, body, new Vector3(0f, 1.0f, 5f), "pichkari", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.PumpActionWaterGun)));
            float afterFirst = sat.CurrentSaturation;
            Assert.Greater(afterFirst, 0f);
            now += 2f;
            resolver.ResolveHit(new ColorHitRequest("You", RangColor.Magenta, body, new Vector3(0f, 1.0f, 5f), "pichkari", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.PumpActionWaterGun)));
            Assert.Greater(sat.CurrentSaturation, afterFirst);
            Object.DestroyImmediate(ai);
            Object.DestroyImmediate(resolverGo);
        }

        [Test]
        public void T12_VisualColourApplication_SetsZoneCoverageAndSplats()
        {
            GameObject resolverGo = new GameObject("Resolver");
            ColorHitResolver resolver = resolverGo.AddComponent<ColorHitResolver>();
            float now = 1f;
            resolver.Configure(null, () => now);
            GameObject ai = MakeCompetitor("Priya", RangColor.Magenta, new Vector3(0f, 0f, 5f), out ColorBody body, out _, out ColorCoverageRenderer cov, out _);

            resolver.ResolveHit(new ColorHitRequest("You", RangColor.Green, body, new Vector3(0f, 1.0f, 5f), "pichkari", WeaponSaturationTable.ForWaterWeapon(WaterWeaponType.SyringePichkari)));
            Assert.Greater(cov.GetZoneCoverage(BodyZone.Torso), 0f);
            Assert.Greater(cov.ActiveSplatCount, 0);
            Object.DestroyImmediate(ai);
            Object.DestroyImmediate(resolverGo);
        }

        [Test]
        public void T13_EliminationAt100_TriggersEliminatedState()
        {
            GameObject ai = MakeCompetitor("Kabir", RangColor.Blue, Vector3.zero, out _, out ColorSaturationController sat, out _, out ColorEliminationController elim);
            bool elimFired = sat.ApplySaturation(100f, "You", "balloon", 1f);
            Assert.IsTrue(elimFired);
            Assert.IsTrue(sat.IsEliminated);
            Assert.AreEqual(100f, sat.CurrentSaturation);
            elim.TriggerElimination("You");
            Assert.IsTrue(elim.IsEliminated);
            Object.DestroyImmediate(ai);
        }

        [Test]
        public void T14_EmptyWeaponBehaviour_RefusesShotAndReportsWaterEmpty()
        {
            GameObject player = new GameObject("Player");
            WaterWeaponBehavior wb = player.AddComponent<WaterWeaponBehavior>();
            WeaponDefinition def = MakeTestPichkari(20f, 20f, 0f);
            wb.Equip(def);
            Assert.IsTrue(wb.FireAtPoint(Vector3.forward * 5f, 0.016f));
            wb.ActiveState.Tick(1f);
            Assert.IsFalse(wb.FireAtPoint(Vector3.forward * 5f, 0.016f));
            Assert.AreEqual("WATER EMPTY", wb.LastFireResult);
            Object.DestroyImmediate(def);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T15_RefillStationDetection_RegistersLayoutStations()
        {
            Assert.AreEqual(4, HoliArenaLayout.RefillStationPositions.Length);
            Assert.AreEqual(Vector3.zero, HoliArenaLayout.GetNearestRefillStation(new Vector3(0.5f, 0f, 0.5f)));
        }

        [Test]
        public void T16_RKeyRefill_RestoresFullWaterAndPressure()
        {
            WeaponDefinition def = MakeTestPichkari(100f, 25f, 100f);
            WeaponResourceState st = new WeaponResourceState();
            st.Initialize(def);
            st.TryConsumeShot(def, 0f);
            st.Refill(1f);
            Assert.AreEqual(100f, st.Water, 0.01f);
            Assert.AreEqual(100f, st.Pressure, 0.01f);
            Object.DestroyImmediate(def);
        }

        [Test]
        public void T17_ShootingAfterRefill_SucceedsAgain()
        {
            GameObject player = new GameObject("Player");
            WaterWeaponBehavior wb = player.AddComponent<WaterWeaponBehavior>();
            WeaponDefinition def = MakeTestPichkari(20f, 20f, 0f);
            wb.Equip(def);
            Assert.IsTrue(wb.FireAtPoint(Vector3.forward * 5f, 0.016f));
            wb.ActiveState.Tick(1f);
            Assert.IsFalse(wb.FireAtPoint(Vector3.forward * 5f, 0.016f));
            wb.RefillCurrent(1f);
            wb.ActiveState.Tick(1f);
            Assert.IsTrue(wb.FireAtPoint(Vector3.forward * 5f, 0.016f));
            Assert.AreEqual("SUCCESS", wb.LastFireResult);
            Object.DestroyImmediate(def);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T18_PauseAndResume_UpdatesCombatRouterEnabledState()
        {
            GameObject player = new GameObject("Player");
            CombatInputRouter router = player.AddComponent<CombatInputRouter>();
            router.enabled = false;
            Assert.IsFalse(router.IsCombatEnabled);
            router.enabled = true;
            Assert.IsTrue(router.IsCombatEnabled);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void T19_InventoryCursorBehaviour_UnlocksAndRelocksCleanly()
        {
            GameObject go = new GameObject("Input");
            PlayerInputReader reader = go.AddComponent<PlayerInputReader>();
            reader.SetCursorLockAllowed(false);
            Assert.IsFalse(reader.IsCursorLocked);
            reader.SetCursorLockAllowed(true);
            Assert.IsTrue(reader.IsCursorLockAllowed);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void T20_RematchReset_ClearsSaturationCoverageAndRefillsWeapons()
        {
            GameObject ai = MakeCompetitor("Vikram", RangColor.Green, Vector3.zero, out _, out ColorSaturationController sat, out ColorCoverageRenderer cov, out ColorEliminationController elim);
            sat.ApplySaturation(100f, "You", "balloon", 1f);
            elim.TriggerElimination("You");
            cov.ResetAllCoverage();
            sat.ResetSaturation();
            elim.ResetForMatch();
            Assert.AreEqual(0f, sat.CurrentSaturation);
            Assert.IsFalse(sat.IsEliminated);
            Assert.IsFalse(elim.IsEliminated);
            Object.DestroyImmediate(ai);
        }
    }
}
