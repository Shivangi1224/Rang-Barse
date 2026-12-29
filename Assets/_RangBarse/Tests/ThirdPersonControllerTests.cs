using NUnit.Framework;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tests
{
    /// <summary>
    /// Verifies third-person camera shoulder swapping, sensitivity clamping, procedural action poses,
    /// and input queue clearing on menu/pause transitions.
    /// </summary>
    public class ThirdPersonControllerTests
    {
        private GameObject root;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestThirdPersonRoot");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void OverTheShoulderCamera_TogglesShoulderAndClampsSensitivity()
        {
            var cam = root.AddComponent<OverTheShoulderCamera>();
            Assert.IsTrue(cam.IsRightShoulder);

            cam.ToggleShoulder();
            Assert.IsFalse(cam.IsRightShoulder);

            cam.ToggleShoulder();
            Assert.IsTrue(cam.IsRightShoulder);

            cam.SetMouseSensitivityMultiplier(5f);
            Assert.AreEqual(3f, cam.MouseSensitivityMultiplier, 0.001f);

            cam.SetMouseSensitivityMultiplier(0.01f);
            Assert.AreEqual(0.2f, cam.MouseSensitivityMultiplier, 0.001f);

            cam.SetGamepadSensitivityMultiplier(4f);
            Assert.AreEqual(3f, cam.GamepadSensitivityMultiplier, 0.001f);
        }

        [Test]
        public void ProceduralCharacterAnimator_TriggersAllActionPoses()
        {
            var animator = root.AddComponent<ProceduralCharacterAnimator>();
            CharacterActionPose[] poses =
            {
                CharacterActionPose.Shoot,
                CharacterActionPose.Throw,
                CharacterActionPose.Reload,
                CharacterActionPose.Refill,
                CharacterActionPose.Equip,
                CharacterActionPose.Interact,
                CharacterActionPose.Celebrate
            };

            foreach (CharacterActionPose pose in poses)
            {
                animator.TriggerPose(pose, 0.25f);
                Assert.AreEqual(pose, animator.ActivePose);
            }
        }

        [Test]
        public void PlayerInputReader_DisablesCursorLockSafelyAndClearsQueues()
        {
            var reader = root.AddComponent<PlayerInputReader>();
            reader.SetCursorLockAllowed(false);

            Assert.IsFalse(reader.IsCursorLocked);
            Assert.IsFalse(reader.IsThrowHeld);
            Assert.IsFalse(reader.ConsumeJumpPressed());
            Assert.IsFalse(reader.ConsumeThrowPressed());
            Assert.IsFalse(reader.ConsumeShoulderSwapPressed());
            Assert.IsFalse(reader.ConsumeReloadPressed());
            Assert.IsFalse(reader.ConsumeInteractPressed());
            Assert.IsFalse(reader.ConsumeEmotePressed());
            Assert.IsFalse(reader.ConsumeQuickEquipPressed());
            Assert.IsFalse(reader.ConsumeInventoryPressed());
        }
    }
}
