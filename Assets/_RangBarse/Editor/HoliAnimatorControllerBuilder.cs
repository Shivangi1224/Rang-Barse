using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace RangBarse.Editor
{
    /// <summary>
    /// Generates the 18-state Humanoid <see cref="AnimatorController"/> asset used by
    /// <c>HumanoidAnimationBridge</c> so licensed Mixamo / Asset Store animation clips can
    /// be dropped into any state slot with zero parameter or transition rewiring.
    /// </summary>
    public static class HoliAnimatorControllerBuilder
    {
        public const string ControllerAssetPath = "Assets/_RangBarse/Data/HoliHumanoid.controller";

        private static readonly string[] TriggerNames =
        {
            "Shoot", "Throw", "Reload", "Refill", "Equip",
            "HitReaction", "Dodge", "Celebrate", "Elimination"
        };

        /// <summary>Builds or rebuilds the 18-state Humanoid AnimatorController asset.</summary>
        [MenuItem("Rang Barse/Art/Build 18-State Humanoid AnimatorController")]
        public static AnimatorController BuildController()
        {
            string dir = Path.GetDirectoryName(ControllerAssetPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerAssetPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveZ", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsSprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsAiming", AnimatorControllerParameterType.Bool);

            for (int i = 0; i < TriggerNames.Length; i++)
            {
                controller.AddParameter(TriggerNames[i], AnimatorControllerParameterType.Trigger);
            }

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            // Core 9 locomotion / posture states.
            AnimatorState idle = sm.AddState("Idle", new Vector3(240, 0, 0));
            AnimatorState walk = sm.AddState("Walk", new Vector3(480, -80, 0));
            AnimatorState jog = sm.AddState("Jog", new Vector3(480, 0, 0));
            AnimatorState sprint = sm.AddState("Sprint", new Vector3(480, 80, 0));
            AnimatorState strafe = sm.AddState("Strafe", new Vector3(480, 160, 0));
            AnimatorState crouch = sm.AddState("Crouch", new Vector3(240, 120, 0));
            AnimatorState jump = sm.AddState("Jump", new Vector3(0, -100, 0));
            AnimatorState land = sm.AddState("Land", new Vector3(0, -20, 0));
            AnimatorState aim = sm.AddState("Aim", new Vector3(240, -120, 0));
            sm.defaultState = idle;

            AddTransition(idle, walk, 0.12f, AnimatorConditionMode.Greater, 0.08f, "Speed");
            AddTransition(walk, idle, 0.12f, AnimatorConditionMode.Less, 0.06f, "Speed");
            AddTransition(walk, jog, 0.12f, AnimatorConditionMode.Greater, 0.55f, "Speed");
            AddTransition(jog, walk, 0.12f, AnimatorConditionMode.Less, 0.50f, "Speed");
            AddTransition(jog, sprint, 0.10f, AnimatorConditionMode.If, 0f, "IsSprinting");
            AddTransition(sprint, jog, 0.12f, AnimatorConditionMode.IfNot, 0f, "IsSprinting");
            AddTransition(idle, crouch, 0.12f, AnimatorConditionMode.If, 0f, "IsCrouching");
            AddTransition(crouch, idle, 0.12f, AnimatorConditionMode.IfNot, 0f, "IsCrouching");
            AddTransition(idle, aim, 0.10f, AnimatorConditionMode.If, 0f, "IsAiming");
            AddTransition(aim, idle, 0.10f, AnimatorConditionMode.IfNot, 0f, "IsAiming");
            AddTransition(jump, land, 0.06f, AnimatorConditionMode.If, 0f, "IsGrounded");
            AddExitTransition(land, idle, 0.12f);

            // Strafe accessible when moving laterally.
            AnimatorStateTransition toStrafe = sm.AddAnyStateTransition(strafe);
            toStrafe.hasExitTime = false;
            toStrafe.duration = 0.12f;
            toStrafe.AddCondition(AnimatorConditionMode.Greater, 0.55f, "MoveX");
            AddTransition(strafe, idle, 0.12f, AnimatorConditionMode.Less, 0.25f, "MoveX");

            // Jump from any grounded state.
            AnimatorStateTransition toJump = sm.AddAnyStateTransition(jump);
            toJump.hasExitTime = false;
            toJump.duration = 0.08f;
            toJump.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");

            // Action & reaction states (9 triggers -> 18 states total).
            float y = -220f;
            for (int i = 0; i < TriggerNames.Length; i++)
            {
                string trigger = TriggerNames[i];
                AnimatorState st = sm.AddState(trigger, new Vector3(760, y, 0));
                y += 58f;

                AnimatorStateTransition anyToState = sm.AddAnyStateTransition(st);
                anyToState.hasExitTime = false;
                anyToState.duration = 0.08f;
                anyToState.AddCondition(AnimatorConditionMode.If, 0f, trigger);

                if (trigger != "Elimination")
                {
                    AddExitTransition(st, idle, 0.14f);
                }
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Debug.Log($"[HoliAnimatorControllerBuilder] Built 18-state Humanoid AnimatorController at {ControllerAssetPath}");
            return controller;
        }

        private static void AddTransition(
            AnimatorState from,
            AnimatorState to,
            float duration,
            AnimatorConditionMode mode,
            float threshold,
            string paramName)
        {
            AnimatorStateTransition tr = from.AddTransition(to);
            tr.hasExitTime = false;
            tr.duration = duration;
            tr.AddCondition(mode, threshold, paramName);
        }

        private static void AddExitTransition(AnimatorState from, AnimatorState to, float duration)
        {
            AnimatorStateTransition tr = from.AddTransition(to);
            tr.hasExitTime = true;
            tr.exitTime = 0.85f;
            tr.duration = duration;
        }
    }
}
