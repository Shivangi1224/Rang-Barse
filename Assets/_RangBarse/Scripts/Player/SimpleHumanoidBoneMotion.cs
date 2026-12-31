using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Lightweight humanoid bone motion driver that prevents T-pose stiffness when an imported
    /// Humanoid rig does not yet have motion-capture <see cref="AnimationClip"/> assets assigned.
    /// Automatically yields once real clips exist on the <see cref="Animator"/>'s runtime controller.
    /// </summary>
    public class SimpleHumanoidBoneMotion : MonoBehaviour
    {
        [SerializeField] private Animator humanoidAnimator;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private ColorSaturationController saturation;
        [SerializeField] private float strideFrequency = 8.5f;

        private Transform leftUpperArm;
        private Transform rightUpperArm;
        private Transform leftLowerArm;
        private Transform rightLowerArm;
        private Transform leftUpperLeg;
        private Transform rightUpperLeg;
        private Transform leftLowerLeg;
        private Transform rightLowerLeg;
        private Transform spine;

        private Quaternion lUpperArmBase;
        private Quaternion rUpperArmBase;
        private Quaternion lLowerArmBase;
        private Quaternion rLowerArmBase;
        private Quaternion lUpperLegBase;
        private Quaternion rUpperLegBase;
        private Quaternion lLowerLegBase;
        private Quaternion rLowerLegBase;
        private Quaternion spineBase;

        private Vector3 lastWorldPos;
        private float cyclePhase;
        private float breathPhase;
        private bool bonesCached;
        private bool hasAssignedClips;

        /// <summary>Wires the humanoid animator and optional player motor.</summary>
        public void Configure(Animator animator, ThirdPersonMotor playerMotor, ColorSaturationController sat = null)
        {
            humanoidAnimator = animator;
            motor = playerMotor;
            saturation = sat;
            bonesCached = false;
            CacheBones();
        }

        private void Awake()
        {
            if (humanoidAnimator == null) humanoidAnimator = GetComponentInChildren<Animator>(true);
            if (motor == null) motor = GetComponent<ThirdPersonMotor>();
            if (saturation == null) saturation = GetComponent<ColorSaturationController>();
            CacheBones();
        }

        private void CacheBones()
        {
            if (bonesCached || humanoidAnimator == null || !humanoidAnimator.isHuman)
            {
                return;
            }

            bonesCached = true;
            lastWorldPos = transform.position;
            hasAssignedClips = CheckForAssignedClips();

            leftUpperArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightUpperArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            leftLowerArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            rightLowerArm = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            leftUpperLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            rightUpperLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftLowerLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightLowerLeg = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            spine = humanoidAnimator.GetBoneTransform(HumanBodyBones.Spine);

            if (leftUpperArm != null) lUpperArmBase = leftUpperArm.localRotation;
            if (rightUpperArm != null) rUpperArmBase = rightUpperArm.localRotation;
            if (leftLowerArm != null) lLowerArmBase = leftLowerArm.localRotation;
            if (rightLowerArm != null) rLowerArmBase = rightLowerArm.localRotation;
            if (leftUpperLeg != null) lUpperLegBase = leftUpperLeg.localRotation;
            if (rightUpperLeg != null) rUpperLegBase = rightUpperLeg.localRotation;
            if (leftLowerLeg != null) lLowerLegBase = leftLowerLeg.localRotation;
            if (rightLowerLeg != null) rLowerLegBase = rightLowerLeg.localRotation;
            if (spine != null) spineBase = spine.localRotation;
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

            Vector3 delta = transform.position - lastWorldPos;
            delta.y = 0f;
            float speed = delta.magnitude / dt;
            lastWorldPos = transform.position;

            float moveFactor = Mathf.Clamp01(speed / 5.2f);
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
            float breathe = Mathf.Sin(breathPhase) * 2.0f;

            // Relax arms naturally downward from T-pose (approx 68 deg Z drop).
            if (isEliminated)
            {
                if (leftUpperArm != null) leftUpperArm.localRotation = lUpperArmBase * Quaternion.Euler(0f, 0f, -20f) * Quaternion.Euler(-120f, 0f, 0f);
                if (rightUpperArm != null) rightUpperArm.localRotation = rUpperArmBase * Quaternion.Euler(0f, 0f, 20f) * Quaternion.Euler(-120f, 0f, 0f);
                if (spine != null) spine.localRotation = spineBase * Quaternion.Euler(-6f, Mathf.Sin(breathPhase * 2f) * 8f, 0f);
                return;
            }

            if (leftUpperArm != null)
            {
                leftUpperArm.localRotation = lUpperArmBase * Quaternion.Euler(-swing * 26f, 0f, 68f + breathe * 0.5f);
            }

            if (rightUpperArm != null)
            {
                float rPitch = isAiming ? -72f : swing * 26f - 18f;
                float rRoll = isAiming ? -18f : -66f - breathe * 0.5f;
                rightUpperArm.localRotation = rUpperArmBase * Quaternion.Euler(rPitch, 0f, rRoll);
            }

            if (leftLowerArm != null)
            {
                leftLowerArm.localRotation = lLowerArmBase * Quaternion.Euler(0f, -14f, 0f);
            }

            if (rightLowerArm != null)
            {
                rightLowerArm.localRotation = rLowerArmBase * Quaternion.Euler(0f, isAiming ? 26f : 18f, 0f);
            }

            if (leftUpperLeg != null)
            {
                float crouchBend = isCrouching ? -32f : 0f;
                leftUpperLeg.localRotation = lUpperLegBase * Quaternion.Euler(swing * 30f + crouchBend, 0f, 0f);
            }

            if (rightUpperLeg != null)
            {
                float crouchBend = isCrouching ? -32f : 0f;
                rightUpperLeg.localRotation = rUpperLegBase * Quaternion.Euler(-swing * 30f + crouchBend, 0f, 0f);
            }

            if (leftLowerLeg != null)
            {
                float knee = Mathf.Max(0f, -swing) * 32f + (isCrouching ? 44f : 0f);
                leftLowerLeg.localRotation = lLowerLegBase * Quaternion.Euler(knee, 0f, 0f);
            }

            if (rightLowerLeg != null)
            {
                float knee = Mathf.Max(0f, swing) * 32f + (isCrouching ? 44f : 0f);
                rightLowerLeg.localRotation = rLowerLegBase * Quaternion.Euler(knee, 0f, 0f);
            }

            if (spine != null)
            {
                float lean = (isSprinting ? 10f * moveFactor : 3f * moveFactor) + (isCrouching ? 16f : 0f);
                spine.localRotation = spineBase * Quaternion.Euler(lean + breathe * 0.35f, 0f, 0f);
            }
        }
    }
}
