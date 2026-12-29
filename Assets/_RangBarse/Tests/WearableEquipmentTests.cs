using System.Collections.Generic;
using NUnit.Framework;
using RangBarse.Color;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies all 7 wearable Holi items (27–33): equip/unequip attachments, style bonuses,
    /// water tablet colour mixing, realistic disguise detection floor, whistle sound radius,
    /// protective goggles fog/splatter reduction, and rematch reset.
    /// </summary>
    public class WearableEquipmentTests
    {
        private GameObject root;
        private WearableAttachmentRig rig;
        private WearableEquipmentController controller;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestWearableRoot");
            rig = root.AddComponent<WearableAttachmentRig>();
            controller = root.AddComponent<WearableEquipmentController>();
            controller.ConfigureReferences(rig, null, null, null);
        }

        [TearDown]
        public void TearDown()
        {
            rig.ClearAll();
            Object.DestroyImmediate(root);
        }

        private WearableItemDefinition Make(
            string id, WearableItemType type, WearableSlot slot,
            int style = 0, float disguise = 0f, float minRecog = 4f,
            float soundRadius = 0f, float splatter = 0f, float fog = 0f,
            RangColor tint = RangColor.Blue, bool persists = true)
        {
            var def = ScriptableObject.CreateInstance<WearableItemDefinition>();
            def.InitializeData(id, id, id, type, slot, style, disguise, minRecog, soundRadius, splatter, fog, tint, UnityEngine.Color.yellow, persists);
            return def;
        }

        [Test]
        public void EquipAndUnequip_AttachesAndRemovesVisibleGeometry()
        {
            var hat = Make("hat", WearableItemType.HoliHatCap, WearableSlot.Head, style: 8);
            controller.Equip(hat, saveToPrefs: false);
            Assert.IsTrue(rig.HasAttachment(WearableSlot.Head));
            Assert.AreEqual(hat, controller.GetEquipped(WearableSlot.Head));

            controller.Unequip(WearableSlot.Head, saveToPrefs: false);
            Assert.IsFalse(rig.HasAttachment(WearableSlot.Head));
            Assert.IsNull(controller.GetEquipped(WearableSlot.Head));
            Object.DestroyImmediate(hat);
        }

        [Test]
        public void CompletedFestivalLook_AwardsBonusStylePoints()
        {
            var face = Make("face", WearableItemType.FacePaintGlitterGel, WearableSlot.Face, style: 12);
            var wig = Make("wig", WearableItemType.HoliWig, WearableSlot.Head, style: 10);
            var goggles = Make("goggles", WearableItemType.ProtectiveGoggles, WearableSlot.Eyes, style: 5, splatter: 0.65f, fog: 0.4f);

            controller.Equip(face, false);
            controller.Equip(wig, false);
            Assert.AreEqual(22, controller.TotalStyleBonus);

            controller.Equip(goggles, false);
            Assert.AreEqual(37, controller.TotalStyleBonus); // 12 + 10 + 5 + 10 complete look bonus.
            Assert.AreEqual(0.65f, controller.ScreenSplatterReduction, 0.001f);
            Assert.AreEqual(0.4f, controller.FogVisibilityBonus, 0.001f);

            Object.DestroyImmediate(face);
            Object.DestroyImmediate(wig);
            Object.DestroyImmediate(goggles);
        }

        [Test]
        public void Disguise_ShortensSightRangeButNeverDropsBelowCloseFloor()
        {
            var mask = Make("mask", WearableItemType.HoliMask, WearableSlot.Face, disguise: 0.6f, minRecog: 4.0f);
            controller.Equip(mask, false);

            Assert.AreEqual(5.6f, controller.GetEffectiveAiSightRange(14f), 0.01f);
            Assert.AreEqual(4.0f, controller.GetEffectiveAiSightRange(6f), 0.01f); // Floor prevents invisibility.
            Object.DestroyImmediate(mask);
        }

        [Test]
        public void WaterTablet_ChangesWaterColorAndResetsOnRematch()
        {
            var tablet = Make("tablet", WearableItemType.ColorMagicWaterTablet, WearableSlot.WaterAdditive, tint: RangColor.Blue, persists: false);
            controller.Equip(tablet, false);
            Assert.AreEqual(RangColor.Blue, controller.ActiveWaterColor);

            controller.ResetForRematch(clearAllCosmetics: false);
            Assert.IsNull(controller.GetEquipped(WearableSlot.WaterAdditive));
            Assert.AreEqual(RangColor.Magenta, controller.ActiveWaterColor);
            Object.DestroyImmediate(tablet);
        }

        [Test]
        public void Whistle_EmitsSoundEventWithConfiguredRadius()
        {
            var whistle = Make("whistle", WearableItemType.PartyBlowoutWhistle, WearableSlot.SoundTool, soundRadius: 14f);
            controller.Equip(whistle, false);

            float emittedRadius = 0f;
            controller.OnWhistleSoundEmitted += (_, r) => emittedRadius = r;
            Assert.IsTrue(controller.TriggerWhistle());
            Assert.AreEqual(14f, emittedRadius, 0.001f);
            Object.DestroyImmediate(whistle);
        }
    }
}
