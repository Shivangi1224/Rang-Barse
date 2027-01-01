using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Attaches expressive, animated stylized-humanoid facial features directly onto a Synty
    /// Humanoid's <c>Head</c>/<c>Eyes</c> socket (aligned in character-root space so it never
    /// twists on rotated bone axes): glossy white sclera, warm irises, dark pupils, specular
    /// eye catchlights, sculpted eyebrows, warm smile, rosy cheeks, subtle Holi gulal cheek
    /// streaks, optional tilak/bindi, natural blinking, and aiming/celebration expressions.
    /// Zero colliders are created so hitboxes and face-water blocking stay unaffected.
    /// </summary>
    public class SyntyFaceFeatures : MonoBehaviour
    {
        private const string FaceRootName = "HoliFaceFeatures";

        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private ColorSaturationController saturation;

        private Transform faceRoot;
        private Transform leftEye;
        private Transform rightEye;
        private Transform leftBrow;
        private Transform rightBrow;
        private Transform smileCenter;

        private Vector3 leftEyeBaseScale = Vector3.one;
        private Vector3 rightEyeBaseScale = Vector3.one;
        private Vector3 leftBrowBasePos;
        private Vector3 rightBrowBasePos;
        private Quaternion leftBrowBaseRot;
        private Quaternion rightBrowBaseRot;
        private Vector3 smileBaseScale = Vector3.one;

        private float blinkTimer;
        private float blinkProgress;
        private bool isBlinking;
        private bool isConfigured;
        private bool isFemaleStyle;

        /// <summary>Builds and aligns expressive facial features on the character's head.</summary>
        public void Configure(
            Animator humanoidAnimator,
            Transform characterRoot,
            Material urpMaterial,
            UnityEngine.Color browColor,
            UnityEngine.Color gulalStreakColor,
            bool femaleStyle,
            bool includeTilak,
            ThirdPersonMotor playerMotor = null,
            ColorSaturationController sat = null)
        {
            motor = playerMotor;
            saturation = sat;
            isFemaleStyle = femaleStyle;

            if (humanoidAnimator == null || !humanoidAnimator.isHuman || characterRoot == null || urpMaterial == null)
            {
                return;
            }

            Transform headBone = humanoidAnimator.GetBoneTransform(HumanBodyBones.Head);
            if (headBone == null)
            {
                return;
            }

            // Rebuild cleanly if already present (idempotent).
            Transform existing = FindDeepChild(headBone, FaceRootName);
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
            }

            // Synty PolygonCity/Starter/Adventure rigs include exact 'Eyes' / 'Eyebrows' transforms on the face surface.
            Transform eyesAnchor = FindDeepChild(headBone, "Eyes");
            Vector3 anchorWorld = eyesAnchor != null
                ? eyesAnchor.position
                : headBone.position + Vector3.up * 0.095f + characterRoot.forward * 0.122f;

            // Nudge cleanly forward (+0.011m) so features sit crisply on the face mesh with zero clipping/z-fighting.
            GameObject rootGo = new GameObject(FaceRootName);
            rootGo.transform.position = anchorWorld + characterRoot.forward * 0.011f;
            rootGo.transform.rotation = Quaternion.LookRotation(characterRoot.forward, Vector3.up);
            rootGo.transform.SetParent(headBone, true);
            faceRoot = rootGo.transform;

            MaterialPropertyBlock mpb = new MaterialPropertyBlock();

            UnityEngine.Color scleraCol = new UnityEngine.Color(0.97f, 0.96f, 0.94f, 1f);
            UnityEngine.Color irisCol = new UnityEngine.Color(0.24f, 0.14f, 0.09f, 1f);
            UnityEngine.Color pupilCol = new UnityEngine.Color(0.05f, 0.04f, 0.04f, 1f);
            UnityEngine.Color glintCol = UnityEngine.Color.white;
            UnityEngine.Color blushCol = new UnityEngine.Color(0.92f, 0.46f, 0.42f, 1f);
            UnityEngine.Color lipCol = femaleStyle
                ? new UnityEngine.Color(0.76f, 0.28f, 0.30f, 1f)
                : new UnityEngine.Color(0.66f, 0.34f, 0.28f, 1f);
            UnityEngine.Color tilakCol = new UnityEngine.Color(0.94f, 0.24f, 0.14f, 1f);

            // Expressive left & right eyes (sclera + iris + pupil + bright catchlight glints).
            leftEye = BuildEye(faceRoot, "Eye_L", new Vector3(-0.036f, 0.002f, 0.002f), urpMaterial, mpb, scleraCol, irisCol, pupilCol, glintCol, femaleStyle);
            rightEye = BuildEye(faceRoot, "Eye_R", new Vector3(0.036f, 0.002f, 0.002f), urpMaterial, mpb, scleraCol, irisCol, pupilCol, glintCol, femaleStyle);
            leftEyeBaseScale = leftEye.localScale;
            rightEyeBaseScale = rightEye.localScale;

            // Sculpted eyebrows matching hair tone.
            float browY = femaleStyle ? 0.032f : 0.030f;
            float browTilt = femaleStyle ? 7f : 3f;
            float browThickness = femaleStyle ? 0.0085f : 0.012f;

            leftBrow = AddFeature(faceRoot, "Brow_L", PrimitiveType.Cube, new Vector3(-0.037f, browY, 0.004f), new Vector3(0f, 0f, browTilt), new Vector3(0.042f, browThickness, 0.009f), urpMaterial, mpb, browColor);
            rightBrow = AddFeature(faceRoot, "Brow_R", PrimitiveType.Cube, new Vector3(0.037f, browY, 0.004f), new Vector3(0f, 0f, -browTilt), new Vector3(0.042f, browThickness, 0.009f), urpMaterial, mpb, browColor);
            leftBrowBasePos = leftBrow.localPosition;
            rightBrowBasePos = rightBrow.localPosition;
            leftBrowBaseRot = leftBrow.localRotation;
            rightBrowBaseRot = rightBrow.localRotation;

            // Warm subtle cheek blush + vibrant Holi gulal cheek smear on each cheek.
            AddFeature(faceRoot, "Blush_L", PrimitiveType.Sphere, new Vector3(-0.056f, -0.022f, -0.012f), Vector3.zero, new Vector3(0.028f, 0.016f, 0.008f), urpMaterial, mpb, blushCol);
            AddFeature(faceRoot, "Blush_R", PrimitiveType.Sphere, new Vector3(0.056f, -0.022f, -0.012f), Vector3.zero, new Vector3(0.028f, 0.016f, 0.008f), urpMaterial, mpb, blushCol);
            AddFeature(faceRoot, "GulalStreak_L", PrimitiveType.Cube, new Vector3(-0.056f, -0.024f, -0.009f), new Vector3(0f, -24f, -14f), new Vector3(0.036f, 0.010f, 0.006f), urpMaterial, mpb, gulalStreakColor);
            AddFeature(faceRoot, "GulalStreak_R", PrimitiveType.Cube, new Vector3(0.056f, -0.024f, -0.009f), new Vector3(0f, 24f, 14f), new Vector3(0.036f, 0.010f, 0.006f), urpMaterial, mpb, gulalStreakColor);

            // Friendly curved smile (3 soft segments).
            GameObject smileGo = new GameObject("Smile");
            smileGo.transform.SetParent(faceRoot, false);
            smileGo.transform.localPosition = new Vector3(0f, -0.056f, -0.003f);
            smileCenter = smileGo.transform;
            AddFeature(smileCenter, "Lip_Mid", PrimitiveType.Cube, new Vector3(0f, -0.003f, 0.002f), Vector3.zero, new Vector3(0.034f, 0.009f, 0.007f), urpMaterial, mpb, lipCol);
            AddFeature(smileCenter, "Lip_L", PrimitiveType.Cube, new Vector3(-0.022f, 0.002f, -0.001f), new Vector3(0f, 0f, -22f), new Vector3(0.018f, 0.008f, 0.007f), urpMaterial, mpb, lipCol);
            AddFeature(smileCenter, "Lip_R", PrimitiveType.Cube, new Vector3(0.022f, 0.002f, -0.001f), new Vector3(0f, 0f, 22f), new Vector3(0.018f, 0.008f, 0.007f), urpMaterial, mpb, lipCol);
            smileBaseScale = smileCenter.localScale;

            // Optional traditional festive tilak / bindi on forehead.
            if (includeTilak)
            {
                Vector3 tilakScale = femaleStyle ? new Vector3(0.012f, 0.012f, 0.006f) : new Vector3(0.009f, 0.026f, 0.006f);
                AddFeature(faceRoot, "Festival_Tilak", PrimitiveType.Sphere, new Vector3(0f, 0.044f, 0.005f), Vector3.zero, tilakScale, urpMaterial, mpb, tilakCol);
            }

            blinkTimer = Random.Range(1.8f, 4.4f);
            isConfigured = true;
        }

        private void Update()
        {
            if (!isConfigured || leftEye == null || rightEye == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.0001f)
            {
                return;
            }

            // Natural random blinking.
            if (!isBlinking)
            {
                blinkTimer -= dt;
                if (blinkTimer <= 0f)
                {
                    isBlinking = true;
                    blinkProgress = 0f;
                }
            }
            else
            {
                blinkProgress += dt * 7.5f;
                float eyeOpen = blinkProgress < 1f
                    ? Mathf.Lerp(1f, 0.12f, blinkProgress)
                    : Mathf.Lerp(0.12f, 1f, blinkProgress - 1f);

                if (blinkProgress >= 2f)
                {
                    eyeOpen = 1f;
                    isBlinking = false;
                    blinkTimer = Random.Range(2.1f, 4.1f);
                }

                leftEye.localScale = new Vector3(leftEyeBaseScale.x, leftEyeBaseScale.y * eyeOpen, leftEyeBaseScale.z);
                rightEye.localScale = new Vector3(rightEyeBaseScale.x, rightEyeBaseScale.y * eyeOpen, rightEyeBaseScale.z);
            }

            // Expressive eyebrows & smile reflecting aiming or joyful celebration state.
            bool isAiming = motor != null && motor.IsAiming;
            bool isCelebrating = saturation != null && saturation.IsEliminated;

            if (leftBrow != null && rightBrow != null)
            {
                float browLift = isCelebrating ? 0.010f : (isAiming ? -0.005f : 0f);
                float browAngle = isCelebrating ? 10f : (isAiming ? -12f : 0f);
                leftBrow.localPosition = leftBrowBasePos + Vector3.up * browLift;
                rightBrow.localPosition = rightBrowBasePos + Vector3.up * browLift;
                leftBrow.localRotation = leftBrowBaseRot * Quaternion.Euler(0f, 0f, browAngle);
                rightBrow.localRotation = rightBrowBaseRot * Quaternion.Euler(0f, 0f, -browAngle);
            }

            if (smileCenter != null)
            {
                float smileX = isCelebrating ? 1.28f : (isAiming ? 0.85f : 1.0f);
                float smileY = isCelebrating ? 1.45f : (isAiming ? 0.72f : 1.0f);
                smileCenter.localScale = new Vector3(smileBaseScale.x * smileX, smileBaseScale.y * smileY, smileBaseScale.z);
            }
        }

        private static Transform BuildEye(
            Transform parent,
            string name,
            Vector3 localPos,
            Material mat,
            MaterialPropertyBlock mpb,
            UnityEngine.Color scleraCol,
            UnityEngine.Color irisCol,
            UnityEngine.Color pupilCol,
            UnityEngine.Color glintCol,
            bool femaleStyle)
        {
            GameObject eyeGo = new GameObject(name);
            eyeGo.transform.SetParent(parent, false);
            eyeGo.transform.localPosition = localPos;

            float w = femaleStyle ? 0.038f : 0.035f;
            float h = femaleStyle ? 0.031f : 0.027f;

            AddFeature(eyeGo.transform, "Sclera", PrimitiveType.Sphere, Vector3.zero, Vector3.zero, new Vector3(w, h, 0.012f), mat, mpb, scleraCol);
            AddFeature(eyeGo.transform, "Iris", PrimitiveType.Sphere, new Vector3(0f, -0.001f, 0.0048f), Vector3.zero, new Vector3(0.021f, 0.021f, 0.007f), mat, mpb, irisCol);
            AddFeature(eyeGo.transform, "Pupil", PrimitiveType.Sphere, new Vector3(0f, -0.001f, 0.0072f), Vector3.zero, new Vector3(0.0125f, 0.0125f, 0.005f), mat, mpb, pupilCol);
            AddFeature(eyeGo.transform, "Glint", PrimitiveType.Sphere, new Vector3(0.0055f, 0.0055f, 0.0094f), Vector3.zero, new Vector3(0.0068f, 0.0068f, 0.0035f), mat, mpb, glintCol);

            // Soft upper lash line makes eyes crisp and expressive from third-person camera distance.
            UnityEngine.Color lashCol = new UnityEngine.Color(0.09f, 0.06f, 0.05f, 1f);
            AddFeature(eyeGo.transform, "LashLine", PrimitiveType.Cube, new Vector3(0f, h * 0.48f, 0.002f), Vector3.zero, new Vector3(w * 1.06f, femaleStyle ? 0.0055f : 0.004f, 0.007f), mat, mpb, lashCol);

            return eyeGo.transform;
        }

        private static Transform AddFeature(
            Transform parent,
            string name,
            PrimitiveType primitive,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale,
            Material mat,
            MaterialPropertyBlock mpb,
            UnityEngine.Color color)
        {
            GameObject go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;

            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }

            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mpb.Clear();
                mpb.SetColor("_BaseColor", color);
                mpb.SetColor("_Color", color);
                r.SetPropertyBlock(mpb);
            }

            return go.transform;
        }

        private static Transform FindDeepChild(Transform root, string targetName)
        {
            for (int i = 0; i < root.childCount; i++)
            {
                Transform c = root.GetChild(i);
                if (c.name == targetName) return c;
                Transform found = FindDeepChild(c, targetName);
                if (found != null) return found;
            }
            return null;
        }
    }
}
