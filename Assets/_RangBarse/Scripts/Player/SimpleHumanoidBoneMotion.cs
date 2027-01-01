using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Rig-independent humanoid bone motion driver that prevents T-pose stiffness when an imported
    /// Humanoid rig does not yet have motion-capture <see cref="AnimationClip"/> assets assigned.
    /// Computes all arm, leg, knee, and spine rotations in character-root space using bind-pose
    /// limb vectors (<see cref="Quaternion.FromToRotation"/> and <see cref="Quaternion.AngleAxis"/>)
    /// so arms always hang naturally down and legs swing strictly forward/backward regardless of
    /// each rig's local bone axes (Synty, Mixamo, CC4, etc.). Also keeps feet grounded at local Y = 0.
    /// Automatically yields once real clips exist on the <see cref="Animator"/>'s runtime controller.
    /// </summary>
    public class SimpleHumanoidBoneMotion : MonoBehaviour
    {
        [SerializeField] private Animator humanoidAnimator;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private ColorSaturationController saturation;
        [SerializeField] private float strideFrequency = 8.5f;

        private Transform characterRoot;
        private Transform hips;
        private Transform spine;
        private Transform leftUpperArm;
        private Transform rightUpperArm;
        private Transform leftLowerArm;
        private Transform rightLowerArm;
        private Transform leftHand;
        private Transform rightHand;
        private Transform leftUpperLeg;
        private Transform rightUpperLeg;
        private Transform leftLowerLeg;
        private Transform rightLowerLeg;
        private Transform leftFoot;
        private Transform rightFoot;

        // Bind-pose local rotations restored each LateUpdate so rotations never drift.
        private Quaternion spineBind;
        private Quaternion lUpperArmBind;
        private Quaternion rUpperArmBind;
        private Quaternion lLowerArmBind;
        private Quaternion rLowerArmBind;
        private Quaternion lUpperLegBind;
        private Quaternion rUpperLegBind;
        private Quaternion lLowerLegBind;
        private Quaternion rLowerLegBind;

        private float baseVisualLocalY;
        private Vector3 lastWorldPos;
        private float cyclePhase;
        private float breathPhase;
        private bool bonesCached;
        private bool hasAssignedClips;

        /// <summary>Wires the humanoid animator, optional player motor, saturation controller, and character root.</summary>
        public void Configure(
            Animator animator,
            ThirdPersonMotor playerMotor,
            ColorSaturationController sat = null,
            Transform rootOverride = null)
        {
            humanoidAnimator = animator;
            motor = playerMotor;
            saturation = sat;
            characterRoot = rootOverride != null ? rootOverride : (transform.parent != null ? transform.parent : transform);
            baseVisualLocalY = transform.localPosition.y;
            bonesCached = false;
            CacheBones();
        }

        private void Awake()
        {
            if (humanoidAnimator == null) humanoidAnimator = GetComponentInChildren<Animator>(true);
            if (motor == null) motor = GetComponentInParent<ThirdPersonMotor>();
            if (saturation == null) saturation = GetComponentInParent<ColorSaturationController>();
            if (characterRoot == null) characterRoot = transform.parent != null ? transform.parent : transform;
            baseVisualLocalY = transform.localPosition.y;
            CacheBones();
        }

        private void CacheBones()
        {
            if (bonesCached || humanoidAnimator == null || !humanoidAnimator.isHuman)
            {
                return;
            }

            bonesCached = true;
            lastWorldPos = characterRoot != null ? characterRoot.position : transform.position;
            hasAssignedClips = CheckForAssignedClips();

            hips = humanoidAnimator.GetBoneTransform(HumanBodyBones.Hips);
            spine = humanoidAnimator.GetBoneTransform(HumanBodyBones.Spine);
            leftUpperArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightUpperArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            leftLowerArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            rightLowerArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            leftHand = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
            rightHand = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightHand);
            leftUpperLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            rightUpperLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftLowerLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightLowerLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            leftFoot = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightFoot);

            if (spine != null) spineBind = spine.localRotation;
            if (leftUpperArm != null) lUpperArmBind = leftUpperArm.localRotation;
            if (rightUpperArm != null) rUpperArmBind = rightUpperArm.localRotation;
            if (leftLowerArm != null) lLowerArmBind = leftLowerArm.localRotation;
            if (rightLowerArm != null) rLowerArmBind = rightLowerArm.localRotation;
            if (leftUpperLeg != null) lUpperLegBind = leftUpperLeg.localRotation;
            if (rightUpperLeg != null) rUpperLegBind = rightUpperLeg.localRotation;
            if (leftLowerLeg != null) lLowerLegBind = leftLowerLeg.localRotation;
            if (rightLowerLeg != null) rLowerLegBind = rightLowerLeg.localRotation;
        }

        private bool CheckForAssignedClips()
        {
            if (humanoidAnimator == null || humanoidAnimator.runtimeAnimatorController == null)
            {
                return false;
            }

            AnimationClip[] clips = humanoidAnimator.runtimeAnimatorController.animationClips;
            return clips != null && clips.Length > 0;
        }

        private void LateUpdate()
        {
            if (!bonesCached)
            {
                CacheBones();
            }

            if (!bonesCached || hasAssignedClips)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.0001f)
            {
                return;
            }

            Transform root = characterRoot != null ? characterRoot : transform;
            Vector3 worldPos = root.position;
            Vector3 delta = worldPos - lastWorldPos;
            delta.y = 0f;
            float speed = delta.magnitude / dt;
            lastWorldPos = worldPos;

            float moveFactor = Mathf.Clamp01(speed / 5.0f);
            bool isAiming = motor != null && motor.IsAiming;
            bool isSprinting = motor != null && motor.IsSprinting;
            bool isCrouching = motor != null && motor.IsCrouching;
            bool isEliminated = saturation != null && saturation.IsEliminated;

            breathPhase += dt * 2.2f;
            if (moveFactor > 0.05f)
            {
                cyclePhase += dt * strideFrequency * (0.45f + moveFactor * 0.7f) * (isSprinting ? 1.25f : 1f);
            }

            float swing = Mathf.Sin(cyclePhase) * moveFactor;
            float breathe = Mathf.Sin(breathPhase);

            // Restore clean bind rotations before applying world-space pose so angles never accumulate.
            RestoreBindPose();

            Vector3 fwd = root.forward;
            Vector3 right = root.right;
            Vector3 up = Vector3.up;

            // Subtle breathing / sprint / crouch lean strictly around character's right axis.
            if (spine != null)
            {
                float leanDeg = isEliminated
                    ? -6f
                    : (isSprinting ? 10f * moveFactor : 3f * moveFactor) + (isCrouching ? 16f : 0f) + breathe * 0.9f;
                spine.rotation = Quaternion.AngleAxis(leanDeg, right) * spine.rotation;
            }

            if (isEliminated)
            {
                // Joyful Holi celebration arms raised forward & outward in a clean V.
                Vector3 celebL = (up * 0.86f - right * 0.44f + fwd * 0.24f).normalized;
                Vector3 celebR = (up * 0.86f + right * 0.44f + fwd * 0.24f).normalized;
                AimLimbToward(leftUpperArm, leftLowerArm, celebL);
                AimLimbToward(rightUpperArm, rightLowerArm, celebR);
                AimLimbToward(leftLowerArm, leftHand, (up * 0.94f - right * 0.18f + fwd * 0.25f).normalized);
                AimLimbToward(rightLowerArm, rightHand, (up * 0.94f + right * 0.18f + fwd * 0.25f).normalized);
                GroundFeetToRoot(root);
                return;
            }

            // Relaxed natural downward arm targets in character-root space (never flips upward on any rig!).
            Vector3 leftUpperDir = (-up * 0.95f - right * (0.18f + breathe * 0.015f) + fwd * (-swing * 0.45f + 0.06f)).normalized;
            Vector3 rightUpperDir = isAiming
                ? (fwd * 0.96f + up * 0.06f + right * 0.12f).normalized
                : (-up * 0.95f + right * (0.18f + breathe * 0.015f) + fwd * (swing * 0.45f + 0.08f)).normalized;

            AimLimbToward(leftUpperArm, leftLowerArm, leftUpperDir);
            AimLimbToward(rightUpperArm, rightLowerArm, rightUpperDir);

            // Slight natural elbow bend forward.
            Vector3 leftForeDir = (leftUpperDir + fwd * (0.28f + Mathf.Max(0f, -swing) * 0.22f) + up * 0.08f).normalized;
            Vector3 rightForeDir = isAiming
                ? (fwd * 0.99f + up * 0.04f - right * 0.05f).normalized
                : (rightUpperDir + fwd * (0.34f + Mathf.Max(0f, swing) * 0.22f) + up * 0.10f).normalized;

            AimLimbToward(leftLowerArm, leftHand, leftForeDir);
            AimLimbToward(rightLowerArm, rightHand, rightForeDir);

            // Leg swing strictly around character's right axis (immune to Synty's 90-deg-swapped hip bone axes!).
            float crouchHip = isCrouching ? -34f : 0f;
            float crouchKnee = isCrouching ? 48f : 0f;

            if (leftUpperLeg != null)
            {
                leftUpperLeg.rotation = Quaternion.AngleAxis(-swing * 32f + crouchHip, right) * leftUpperLeg.rotation;
            }
            if (rightUpperLeg != null)
            {
                rightUpperLeg.rotation = Quaternion.AngleAxis(swing * 32f + crouchHip, right) * rightUpperLeg.rotation;
            }
            if (leftLowerLeg != null)
            {
                float kneeL = Mathf.Max(0f, -swing) * 34f + crouchKnee;
                leftLowerLeg.rotation = Quaternion.AngleAxis(kneeL, right) * leftLowerLeg.rotation;
            }
            if (rightLowerLeg != null)
            {
                float kneeR = Mathf.Max(0f, swing) * 34f + crouchKnee;
                rightLowerLeg.rotation = Quaternion.AngleAxis(kneeR, right) * rightLowerLeg.rotation;
            }

            GroundFeetToRoot(root);
        }

        private void RestoreBindPose()
        {
            if (spine != null) spine.localRotation = spineBind;
            if (leftUpperArm != null) leftUpperArm.localRotation = lUpperArmBind;
            if (rightUpperArm != null) rightUpperArm.localRotation = rUpperArmBind;
            if (leftLowerArm != null) leftLowerArm.localRotation = lLowerArmBind;
            if (rightLowerArm != null) rightLowerArm.localRotation = rLowerArmBind;
            if (leftUpperLeg != null) leftUpperLeg.localRotation = lUpperLegBind;
            if (rightUpperLeg != null) rightUpperLeg.localRotation = rUpperLegBind;
            if (leftLowerLeg != null) leftLowerLeg.localRotation = lLowerLegBind;
            if (rightLowerLeg != null) rightLowerLeg.localRotation = rLowerLegBind;
        }

        private static void AimLimbToward(Transform limb, Transform childJoint, Vector3 desiredWorldDir)
        {
            if (limb == null || childJoint == null)
            {
                return;
            }

            Vector3 currentDir = childJoint.position - limb.position;
            if (currentDir.sqrMagnitude < 0.0001f || desiredWorldDir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion delta = Quaternion.FromToRotation(currentDir.normalized, desiredWorldDir.normalized);
            limb.rotation = delta * limb.rotation;
        }

        private void GroundFeetToRoot(Transform root)
        {
            if (leftFoot == null && rightFoot == null)
            {
                return;
            }

            // Foot bone sits at ankle (~0.08m above sole of shoe), so keep lowest ankle at root.y + 0.08m.
            float lowestFootY = float.MaxValue;
            if (leftFoot != null && leftFoot.position.y < lowestFootY) lowestFootY = leftFoot.position.y;
            if (rightFoot != null && rightFoot.position.y < lowestFootY) lowestFootY = rightFoot.position.y;
            if (lowestFootY == float.MaxValue)
            {
                return;
            }

            float targetAnkleY = root.position.y + 0.085f;
            float correction = targetAnkleY - lowestFootY;
            if (Mathf.Abs(correction) > 0.005f && Mathf.Abs(correction) < 1.2f)
            {
                Vector3 lp = transform.localPosition;
                lp.y = Mathf.Clamp(lp.y + correction, baseVisualLocalY - 0.5f, baseVisualLocalY + 0.9f);
                transform.localPosition = lp;
            }
        }
    }
}
