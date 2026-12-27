using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Lightweight procedural idle/walk animator for the six-zone white kurta characters.
    /// Preserves all paintable zones without relying on third-party animation clips.
    /// </summary>
    public class ProceduralCharacterAnimator : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform torso;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private float strideFrequency = 9.5f;
        [SerializeField] private float maxArmSwing = 28f;
        [SerializeField] private float maxLegSwing = 32f;

        private Vector3 lastPosition;
        private float cyclePhase;
        private float breathPhase;
        private Vector3 headBasePos;
        private Vector3 torsoBasePos;
        private Quaternion lArmBaseRot;
        private Quaternion rArmBaseRot;
        private Quaternion lLegBaseRot;
        private Quaternion rLegBaseRot;
        private bool initialized;

        private void Awake()
        {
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

        private void CaptureDefaults()
        {
            if (initialized) return;
            initialized = true;
            lastPosition = transform.position;
            if (head != null) headBasePos = head.localPosition;
            if (torso != null) torsoBasePos = torso.localPosition;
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

            float moveFactor = Mathf.Clamp01(speed / 5.0f);
            breathPhase += dt * 2.1f;

            if (moveFactor > 0.05f)
            {
                cyclePhase += dt * strideFrequency * (0.4f + moveFactor * 0.7f);
            }

            float swing = Mathf.Sin(cyclePhase) * moveFactor;
            float bob = (Mathf.Abs(Mathf.Sin(cyclePhase)) * 0.04f * moveFactor) + (Mathf.Sin(breathPhase) * 0.012f);

            if (torso != null) torso.localPosition = torsoBasePos + Vector3.up * bob;
            if (head != null) head.localPosition = headBasePos + Vector3.up * (bob * 1.15f);

            if (leftLeg != null) leftLeg.localRotation = lLegBaseRot * Quaternion.Euler(swing * maxLegSwing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = rLegBaseRot * Quaternion.Euler(-swing * maxLegSwing, 0f, 0f);

            if (leftArm != null) leftArm.localRotation = lArmBaseRot * Quaternion.Euler(-swing * maxArmSwing, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = rArmBaseRot * Quaternion.Euler(swing * maxArmSwing, 0f, 0f);
        }
    }
}
