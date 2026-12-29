using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// One-shot procedural action poses triggered on <see cref="ProceduralCharacterAnimator"/>.
    /// </summary>
    public enum CharacterActionPose
    {
        None = 0,
        Shoot = 1,
        Throw = 2,
        Reload = 3,
        Refill = 4,
        Equip = 5,
        Interact = 6,
        Celebrate = 7
    }

    /// <summary>
    /// Procedural animator for the six-zone white kurta characters supporting
    /// Idle, Walk, Run, Sprint, Crouch, Jump, Aim, Shoot, Throw, Reload, Refill,
    /// Equip, Interact, and Celebrate without requiring external animation clips
    /// or leaving broken Animator Controller references.
    /// </summary>
    public class ProceduralCharacterAnimator : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform torso;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private float strideFrequency = 9.5f;
        [SerializeField] private float maxArmSwing = 28f;
        [SerializeField] private float maxLegSwing = 32f;
        [SerializeField] private float crouchDrop = 0.28f;

        private Vector3 lastPosition;
        private float cyclePhase;
        private float breathPhase;
        private float currentCrouchBlend;
        private float currentAimBlend;
        private float currentAirBlend;
        private CharacterActionPose activePose = CharacterActionPose.None;
        private float poseTimer;
        private float poseDuration;
        private Vector3 headBasePos;
        private Vector3 torsoBasePos;
        private Quaternion torsoBaseRot;
        private Quaternion lArmBaseRot;
        private Quaternion rArmBaseRot;
        private Quaternion lLegBaseRot;
        private Quaternion rLegBaseRot;
        private bool initialized;

        public CharacterActionPose ActivePose => activePose;

        private void Awake()
        {
            if (motor == null)
            {
                motor = GetComponent<ThirdPersonMotor>();
            }
            CaptureDefaults();
        }

        /// <summary>Assigns the six zone transforms in code.</summary>
        public void SetLimbs(Transform h, Transform t, Transform la, Transform ra, Transform ll, Transform rl)
        {
            head = h;
            torso = t;
            leftArm = la;
            rightArm = ra;
            leftLeg = ll;
            rightLeg = rl;
            initialized = false;
            CaptureDefaults();
        }

        /// <summary>Triggers a temporary procedural pose (Shoot, Throw, Reload, Refill, Equip, Interact, Celebrate).</summary>
        public void TriggerPose(CharacterActionPose pose, float duration = 0.35f)
        {
            if (pose == CharacterActionPose.None)
            {
                return;
            }

            activePose = pose;
            poseDuration = Mathf.Max(0.08f, duration);
            poseTimer = poseDuration;
        }

        private void CaptureDefaults()
        {
            if (initialized) return;
            initialized = true;
            lastPosition = transform.position;
            if (head != null) headBasePos = head.localPosition;
            if (torso != null)
            {
                torsoBasePos = torso.localPosition;
                torsoBaseRot = torso.localRotation;
            }
            if (leftArm != null) lArmBaseRot = leftArm.localRotation;
            if (rightArm != null) rArmBaseRot = rightArm.localRotation;
            if (leftLeg != null) lLegBaseRot = leftLeg.localRotation;
            if (rightLeg != null) rLegBaseRot = rightLeg.localRotation;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f)
            {
                return;
            }

            Vector3 delta = transform.position - lastPosition;
            delta.y = 0f;
            float speed = delta.magnitude / dt;
            lastPosition = transform.position;

            bool isGrounded = motor == null || motor.IsGrounded;
            bool isSprinting = motor != null && motor.IsSprinting;
            bool isCrouching = motor != null && motor.IsCrouching;
            bool isAiming = motor != null && motor.IsAiming;

            float blend = 1f - Mathf.Exp(-12f * dt);
            currentCrouchBlend = Mathf.Lerp(currentCrouchBlend, isCrouching ? 1f : 0f, blend);
            currentAimBlend = Mathf.Lerp(currentAimBlend, isAiming ? 1f : 0f, blend);
            currentAirBlend = Mathf.Lerp(currentAirBlend, isGrounded ? 0f : 1f, blend);

            float moveFactor = Mathf.Clamp01(speed / 5.5f);
            float sprintBoost = isSprinting ? 1.38f : 1f;
            breathPhase += dt * 2.1f;

            if (moveFactor > 0.05f && isGrounded)
            {
                cyclePhase += dt * strideFrequency * (0.4f + moveFactor * 0.7f) * sprintBoost;
            }

            float swing = Mathf.Sin(cyclePhase) * moveFactor * (1f - currentAirBlend * 0.65f);
            float bob = (Mathf.Abs(Mathf.Sin(cyclePhase)) * 0.045f * moveFactor * sprintBoost) + (Mathf.Sin(breathPhase) * 0.012f);

            float poseProgress = 0f;
            float poseWeight = 0f;
            if (poseTimer > 0f)
            {
                poseTimer = Mathf.Max(0f, poseTimer - dt);
                poseProgress = 1f - (poseTimer / poseDuration);
                poseWeight = Mathf.Sin(poseProgress * Mathf.PI);
                if (poseTimer <= 0f)
                {
                    activePose = CharacterActionPose.None;
                }
            }

            float yOffset = bob - (currentCrouchBlend * crouchDrop);
            float torsoPitch = (isSprinting ? 10f * moveFactor : 0f) + (currentCrouchBlend * 12f);
            float rArmPitch = swing * maxArmSwing;
            float lArmPitch = -swing * maxArmSwing;
            float lLegPitch = swing * maxLegSwing + (currentAirBlend * -24f) + (currentCrouchBlend * -18f);
            float rLegPitch = -swing * maxLegSwing + (currentAirBlend * 16f) + (currentCrouchBlend * -18f);

            rArmPitch = Mathf.Lerp(rArmPitch, -78f, currentAimBlend);

            switch (activePose)
            {
                case CharacterActionPose.Shoot:
                    rArmPitch = Mathf.Lerp(rArmPitch, -94f, poseWeight);
                    torsoPitch -= 6f * poseWeight;
                    break;
                case CharacterActionPose.Throw:
                    rArmPitch = Mathf.Lerp(rArmPitch, Mathf.Lerp(-145f, -35f, poseProgress), poseWeight);
                    torsoPitch += Mathf.Lerp(-10f, 14f, poseProgress) * poseWeight;
                    break;
                case CharacterActionPose.Reload:
                case CharacterActionPose.Refill:
                    rArmPitch = Mathf.Lerp(rArmPitch, -45f, poseWeight);
                    lArmPitch = Mathf.Lerp(lArmPitch, -45f, poseWeight);
                    torsoPitch += 8f * poseWeight;
                    break;
                case CharacterActionPose.Equip:
                    rArmPitch = Mathf.Lerp(rArmPitch, -55f, poseWeight);
                    break;
                case CharacterActionPose.Interact:
                    rArmPitch = Mathf.Lerp(rArmPitch, -85f, poseWeight);
                    torsoPitch += 10f * poseWeight;
                    break;
                case CharacterActionPose.Celebrate:
                    yOffset += Mathf.Abs(Mathf.Sin(poseProgress * Mathf.PI * 2f)) * 0.24f;
                    lArmPitch = Mathf.Lerp(lArmPitch, -145f, poseWeight);
                    rArmPitch = Mathf.Lerp(rArmPitch, -145f, poseWeight);
                    break;
            }

            if (torso != null)
            {
                torso.localPosition = torsoBasePos + Vector3.up * yOffset;
                torso.localRotation = torsoBaseRot * Quaternion.Euler(torsoPitch, 0f, 0f);
            }

            if (head != null)
            {
                head.localPosition = headBasePos + Vector3.up * (yOffset * 1.05f);
            }

            if (leftLeg != null) leftLeg.localRotation = lLegBaseRot * Quaternion.Euler(lLegPitch, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = rLegBaseRot * Quaternion.Euler(rLegPitch, 0f, 0f);
            if (leftArm != null) leftArm.localRotation = lArmBaseRot * Quaternion.Euler(lArmPitch, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = rArmBaseRot * Quaternion.Euler(rArmPitch, 0f, 0f);
        }
    }
}
