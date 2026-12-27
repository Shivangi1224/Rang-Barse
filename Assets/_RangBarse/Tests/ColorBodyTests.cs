using NUnit.Framework;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// EditMode tests covering six-zone selection, initial white state, painting, repainting, and events.
    /// </summary>
    public class ColorBodyTests
    {
        private GameObject testObject;
        private ColorBody colorBody;

        [SetUp]
        public void SetUp()
        {
            testObject = new GameObject("TestColorBody");
            colorBody = testObject.AddComponent<ColorBody>();
        }

        [TearDown]
        public void TearDown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
        }

        [Test]
        public void AllZones_StartWhiteWithEmptyOwner()
        {
            BodyZone[] zones =
            {
                BodyZone.Head,
                BodyZone.Torso,
                BodyZone.LeftArm,
                BodyZone.RightArm,
                BodyZone.LeftLeg,
                BodyZone.RightLeg
            };

            foreach (BodyZone zone in zones)
            {
                Assert.AreEqual(RangColor.None, colorBody.GetZoneColor(zone), zone + " should start white.");
                Assert.AreEqual(string.Empty, colorBody.GetZoneOwner(zone), zone + " should start with no owner.");
            }
        }

        [TestCase(0.0f, 1.55f, 0.1f, BodyZone.Head)]
        [TestCase(0.0f, 1.15f, 0.1f, BodyZone.Torso)]
        [TestCase(-0.36f, 1.15f, 0.0f, BodyZone.LeftArm)]
        [TestCase(0.36f, 1.15f, 0.0f, BodyZone.RightArm)]
        [TestCase(-0.14f, 0.45f, 0.0f, BodyZone.LeftLeg)]
        [TestCase(0.14f, 0.45f, 0.0f, BodyZone.RightLeg)]
        public void SelectZone_MapsLocalHitPointToExpectedZone(float x, float y, float z, BodyZone expected)
        {
            BodyZone actual = ColorBody.SelectZone(new Vector3(x, y, z));
            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void PaintZone_SetsColorOwnerAndRaisesEventWithWasRepaintFalse()
        {
            ZonePaintEvent? received = null;
            colorBody.OnZonePainted += evt => received = evt;

            colorBody.PaintZone(BodyZone.Torso, RangColor.Magenta, "You");

            Assert.AreEqual(RangColor.Magenta, colorBody.GetZoneColor(BodyZone.Torso));
            Assert.AreEqual("You", colorBody.GetZoneOwner(BodyZone.Torso));
            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(BodyZone.Torso, received.Value.Zone);
            Assert.AreEqual(RangColor.Magenta, received.Value.Color);
            Assert.AreEqual(RangColor.None, received.Value.PreviousColor);
            Assert.AreEqual("You", received.Value.OwnerId);
            Assert.AreEqual(string.Empty, received.Value.PreviousOwnerId);
            Assert.IsFalse(received.Value.WasRepaint);
        }

        [Test]
        public void RepaintZone_UpdatesColorOwnerAndTracksPreviousState()
        {
            colorBody.PaintZone(BodyZone.LeftArm, RangColor.Yellow, "Cousin");

            ZonePaintEvent? received = null;
            colorBody.OnZonePainted += evt => received = evt;

            colorBody.PaintZone(BodyZone.LeftArm, RangColor.Blue, "Mira");

            Assert.AreEqual(RangColor.Blue, colorBody.GetZoneColor(BodyZone.LeftArm));
            Assert.AreEqual("Mira", colorBody.GetZoneOwner(BodyZone.LeftArm));
            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(BodyZone.LeftArm, received.Value.Zone);
            Assert.AreEqual(RangColor.Blue, received.Value.Color);
            Assert.AreEqual(RangColor.Yellow, received.Value.PreviousColor);
            Assert.AreEqual("Mira", received.Value.OwnerId);
            Assert.AreEqual("Cousin", received.Value.PreviousOwnerId);
            Assert.IsTrue(received.Value.WasRepaint);
        }

        [Test]
        public void PaintAtWorldPoint_RespectsTransformPositionAndRotation()
        {
            testObject.transform.position = new Vector3(4f, 0f, -3f);
            testObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            // Facing South (180 deg), character's right arm (+X local) is at -X world.
            Vector3 worldRightArmHit = testObject.transform.position + new Vector3(-0.36f, 1.15f, 0f);

            BodyZone painted = colorBody.PaintAtWorldPoint(worldRightArmHit, RangColor.Green, "Uncle");

            Assert.AreEqual(BodyZone.RightArm, painted);
            Assert.AreEqual(RangColor.Green, colorBody.GetZoneColor(BodyZone.RightArm));
            Assert.AreEqual("Uncle", colorBody.GetZoneOwner(BodyZone.RightArm));
        }

        [Test]
        public void ResetAllZones_ClearsAllColorsAndOwners()
        {
            colorBody.PaintZone(BodyZone.Head, RangColor.Magenta, "You");
            colorBody.PaintZone(BodyZone.RightLeg, RangColor.Yellow, "Cousin");

            colorBody.ResetAllZones();

            Assert.AreEqual(RangColor.None, colorBody.GetZoneColor(BodyZone.Head));
            Assert.AreEqual(string.Empty, colorBody.GetZoneOwner(BodyZone.Head));
            Assert.AreEqual(RangColor.None, colorBody.GetZoneColor(BodyZone.RightLeg));
            Assert.AreEqual(string.Empty, colorBody.GetZoneOwner(BodyZone.RightLeg));
        }
    }
}
