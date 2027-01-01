using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace RangBarse.Tools
{
    /// <summary>
    /// Adds unmistakable visual signage to every <see cref="WellRefillZone"/> station:
    /// a glowing cyan ground circle matching the trigger radius, a tall vertical cyan beacon beam
    /// visible across the 100m x 100m neighbourhood, and a camera-facing floating label
    /// (<c>WATER REFILL [R]</c>). Zero colliders are created so combat and navigation stay clean.
    /// </summary>
    public class RefillStationVisual : MonoBehaviour
    {
        private const string VisualRootName = "RefillStationSignage";

        private Transform ringTransform;
        private Transform labelTransform;
        private Camera mainCamera;
        private float pulsePhase;

        private static Material cachedBeaconMat;
        private static Material cachedRingMat;

        private void Awake()
        {
            EnsureVisuals();
        }

        /// <summary>Builds the glowing ring, tall sky beam, and floating text sign once.</summary>
        public void EnsureVisuals()
        {
            Transform existing = transform.Find(VisualRootName);
            if (existing != null)
            {
                ringTransform = existing.Find("StandRing");
                labelTransform = existing.Find("BillboardLabel");
                return;
            }

            float radius = 3.2f;
            SphereCollider sc = GetComponent<SphereCollider>();
            if (sc != null) radius = Mathf.Max(2.2f, sc.radius);

            GameObject root = new GameObject(VisualRootName);
            root.transform.SetParent(transform, false);
            root.transform.localPosition = Vector3.zero;

            Material ringMat = GetOrCreateEmissiveMat(ref cachedRingMat, "Mat_RefillRing", new UnityEngine.Color(0.08f, 0.85f, 1.0f, 0.55f), true);
            Material beamMat = GetOrCreateEmissiveMat(ref cachedBeaconMat, "Mat_RefillBeam", new UnityEngine.Color(0.12f, 0.86f, 1.0f, 0.18f), true);

            // Ground ring marking exact refill stand-here zone.
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "StandRing";
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            ring.transform.localScale = new Vector3(radius * 2f, 0.03f, radius * 2f);
            StripColliderAndShadows(ring);
            if (ringMat != null) ring.GetComponent<Renderer>().sharedMaterial = ringMat;
            ringTransform = ring.transform;

            // Tall translucent cyan vertical beacon visible across the 100m arena.
            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beam.name = "SkyBeaconBeam";
            beam.transform.SetParent(root.transform, false);
            beam.transform.localPosition = new Vector3(0f, 5.8f, 0f);
            beam.transform.localScale = new Vector3(0.45f, 5.6f, 0.45f);
            StripColliderAndShadows(beam);
            if (beamMat != null) beam.GetComponent<Renderer>().sharedMaterial = beamMat;

            // World-space floating label always readable from afar.
            GameObject labelGo = new GameObject("BillboardLabel");
            labelGo.transform.SetParent(root.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 3.85f, 0f);
            TextMeshPro tmp = labelGo.AddComponent<TextMeshPro>();
            tmp.text = "<b><color=#4CE8FF>WATER &amp; COLOUR REFILL</color></b>\n<size=66%><color=#FFF7E6>PRESS R TO REFILL ALL</color></size>";
            tmp.fontSize = 4.2f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(8f, 2f);
            labelTransform = labelGo.transform;
        }

        private void LateUpdate()
        {
            pulsePhase += Time.deltaTime * 2.6f;

            if (ringTransform != null)
            {
                float s = 1f + Mathf.Sin(pulsePhase) * 0.045f;
                Vector3 baseScale = ringTransform.localScale;
                ringTransform.localScale = new Vector3(baseScale.x, baseScale.y, baseScale.z);
                float bobY = 0.08f + Mathf.Sin(pulsePhase) * 0.02f;
                ringTransform.localPosition = new Vector3(0f, bobY, 0f);
                // Keep subtle pulse readable without resizing trigger radius.
                _ = s;
            }

            if (labelTransform != null)
            {
                if (mainCamera == null) mainCamera = Camera.main;
                if (mainCamera != null)
                {
                    Vector3 toCam = labelTransform.position - mainCamera.transform.position;
                    toCam.y = 0f;
                    if (toCam.sqrMagnitude > 0.01f)
                    {
                        labelTransform.rotation = Quaternion.LookRotation(toCam.normalized, Vector3.up);
                    }
                }
                labelTransform.localPosition = new Vector3(0f, 3.85f + Mathf.Sin(pulsePhase * 0.7f) * 0.14f, 0f);
            }
        }

        private static void StripColliderAndShadows(GameObject go)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null)
            {
                if (Application.isPlaying) Destroy(c);
                else DestroyImmediate(c);
            }
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
        }

        private static Material GetOrCreateEmissiveMat(ref Material cache, string name, UnityEngine.Color col, bool transparent)
        {
            if (cache != null) return cache;
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) return null;

            Material mat = new Material(shader);
            mat.name = name;
            mat.SetColor("_BaseColor", col);
            if (transparent)
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.renderQueue = (int)RenderQueue.Transparent;
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            cache = mat;
            return cache;
        }
    }
}
