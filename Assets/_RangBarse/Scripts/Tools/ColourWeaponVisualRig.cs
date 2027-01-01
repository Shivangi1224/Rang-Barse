using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Builds recognizable URP primitive fallback geometry for each of the 16 Holi colour weapons
    /// (items 11–26), aligned cleanly at <c>RoundedFigure/RightArm/RightHand</c> with scale compensation.
    /// </summary>
    public class ColourWeaponVisualRig : MonoBehaviour
    {
        [SerializeField] private Transform mountPoint;
        [SerializeField] private Material fallbackMaterial;

        private GameObject activeVisual;
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>Wires the hand mount transform and URP fallback material.</summary>
        public void Configure(Transform mount, Material urpMaterial)
        {
            mountPoint = mount;
            fallbackMaterial = urpMaterial;
        }

        /// <summary>Re-parents any active colour weapon visual onto a new hand mount (e.g., after swapping to a Humanoid rig).</summary>
        public void RebindMount(Transform newMount)
        {
            if (newMount == null)
            {
                return;
            }

            mountPoint = newMount;
            if (activeVisual != null)
            {
                activeVisual.transform.SetParent(newMount, false);
                ApplyHandAlignment(activeVisual.transform, newMount);
            }
        }

        /// <summary>Displays the geometry for <paramref name="def"/>.</summary>
        public void ShowWeapon(ColourWeaponDefinition def)
        {
            ClearVisual();
            if (def == null)
            {
                return;
            }

            Transform parent = mountPoint != null ? mountPoint : ResolveDefaultMount();
            if (def.WeaponPrefab != null)
            {
                activeVisual = Instantiate(def.WeaponPrefab, parent, false);
                ApplyHandAlignment(activeVisual.transform, parent);
                return;
            }

            activeVisual = new GameObject("ColourWeaponVisual_" + def.WeaponType);
            activeVisual.transform.SetParent(parent, false);
            ApplyHandAlignment(activeVisual.transform, parent);
            BuildGeometry(activeVisual.transform, def.WeaponType, def.AccentColor);
        }

        /// <summary>Removes the currently displayed colour weapon geometry.</summary>
        public void ClearVisual()
        {
            if (activeVisual != null)
            {
                Destroy(activeVisual);
                activeVisual = null;
            }
        }

        private Transform ResolveDefaultMount()
        {
            Transform rightHand = transform.Find("RoundedFigure/RightArm/RightHand");
            if (rightHand != null) return rightHand;
            Transform rightArm = transform.Find("RoundedFigure/RightArm");
            return rightArm != null ? rightArm : transform;
        }

        private void ApplyHandAlignment(Transform visual, Transform parent)
        {
            visual.localPosition = Vector3.zero;
            visual.localRotation = Quaternion.Euler(0f, 0f, -10f);

            Vector3 ps = parent != null ? parent.lossyScale : Vector3.one;
            visual.localScale = new Vector3(
                1f / Mathf.Clamp(Mathf.Abs(ps.x), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.y), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.z), 0.12f, 2f));
        }

        private void BuildGeometry(Transform root, ColourWeaponType type, UnityEngine.Color tint)
        {
            UnityEngine.Color dark = new UnityEngine.Color(0.20f, 0.16f, 0.18f, 1f);
            UnityEngine.Color white = new UnityEngine.Color(0.96f, 0.96f, 0.98f, 1f);
            UnityEngine.Color brass = new UnityEngine.Color(0.84f, 0.65f, 0.22f, 1f);

            switch (type)
            {
                case ColourWeaponType.WaterBalloonPumpFiller:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0.16f), Vector3.zero, new Vector3(0.14f, 0.20f, 0.14f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.24f, 0.16f), Vector3.zero, new Vector3(0.05f, 0.10f, 0.05f), dark);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.10f, 0.02f, 0.22f), Vector3.zero, Vector3.one * 0.12f, white);
                    break;

                case ColourWeaponType.GulalCylinderExtinguisher:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, -0.02f, 0.18f), Vector3.zero, new Vector3(0.16f, 0.26f, 0.16f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.12f, 0.34f), new Vector3(90f, 0f, 0f), new Vector3(0.09f, 0.12f, 0.09f), dark);
                    break;

                case ColourWeaponType.GulalShotPyroBurst:
                case ColourWeaponType.GulalPopperConfettiCannon:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.24f), new Vector3(90f, 0f, 0f), new Vector3(0.11f, 0.24f, 0.11f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.44f), new Vector3(90f, 0f, 0f), new Vector3(0.14f, 0.05f, 0.14f), brass);
                    break;

                case ColourWeaponType.GulalSprayBottle:
                case ColourWeaponType.LiquidColorSprayCan:
                case ColourWeaponType.SnowFoamSprayCan:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.16f), Vector3.zero, new Vector3(0.09f, 0.16f, 0.09f), type == ColourWeaponType.SnowFoamSprayCan ? white : tint);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0.18f, 0.18f), Vector3.zero, new Vector3(0.06f, 0.06f, 0.09f), dark);
                    break;

                case ColourWeaponType.GulalGunAirBlaster:
                case ColourWeaponType.ColorFogGun:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0f, 0.22f), Vector3.zero, new Vector3(0.12f, 0.15f, 0.42f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.02f, 0.46f), new Vector3(90f, 0f, 0f), new Vector3(0.13f, 0.07f, 0.13f), dark);
                    break;

                case ColourWeaponType.GulalBombPod:
                case ColourWeaponType.ColorSmokeBomb:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.16f), Vector3.zero, Vector3.one * 0.18f, tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.11f, 0.16f), Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), dark);
                    break;

                case ColourWeaponType.ReusableGulalBall:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.16f), Vector3.zero, Vector3.one * 0.20f, tint);
                    break;

                case ColourWeaponType.ColorFogSmokeStick:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0.18f), new Vector3(70f, 0f, 0f), new Vector3(0.06f, 0.24f, 0.06f), tint);
                    break;

                case ColourWeaponType.HerbalGulalDryColor:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.14f), Vector3.zero, new Vector3(0.18f, 0.11f, 0.18f), tint);
                    break;

                case ColourWeaponType.LiquidPasteColor:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, -0.02f, 0.16f), Vector3.zero, new Vector3(0.16f, 0.09f, 0.16f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.06f, 0.16f), Vector3.zero, new Vector3(0.14f, 0.05f, 0.14f), brass);
                    break;

                case ColourWeaponType.UvNeonGlowBodyPaint:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.16f), Vector3.zero, new Vector3(0.09f, 0.15f, 0.09f), new UnityEngine.Color(0.32f, 1.0f, 0.72f, 1f));
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.16f, 0.16f), Vector3.zero, Vector3.one * 0.09f, new UnityEngine.Color(0.85f, 0.25f, 1.0f, 1f));
                    break;
            }
        }

        private void AddPart(
            Transform parent,
            PrimitiveType primitive,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale,
            UnityEngine.Color color)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localEulerAngles = localEuler;
            part.transform.localScale = localScale;

            Collider col = part.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (fallbackMaterial != null)
                {
                    r.sharedMaterial = fallbackMaterial;
                }

                if (propBlock == null) propBlock = new MaterialPropertyBlock();
                r.GetPropertyBlock(propBlock);
                propBlock.SetColor(BaseColorId, color);
                r.SetPropertyBlock(propBlock);
            }
        }
    }
}
