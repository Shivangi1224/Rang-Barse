using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Displays the equipped weapon geometry attached to the character's right hand/mount point.
    /// Uses a custom prefab from <see cref="WeaponDefinition.WeaponPrefab"/> when assigned, or
    /// builds a recognizable primitive fallback for each of the 10 water weapons using a real
    /// serialized URP material (zero <c>Shader.Find</c> calls).
    /// </summary>
    public class WeaponVisualRig : MonoBehaviour
    {
        [SerializeField] private Transform mountPoint;
        [SerializeField] private Material fallbackMaterial;

        private GameObject activeVisual;
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>Wires mount transform and URP fallback material in code.</summary>
        public void Configure(Transform mount, Material urpMaterial)
        {
            mountPoint = mount;
            fallbackMaterial = urpMaterial;
        }

        /// <summary>Re-parents any active weapon visual onto a new hand mount (e.g., after swapping to a Humanoid rig).</summary>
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

        /// <summary>Builds or swaps the visible geometry for <paramref name="def"/>.</summary>
        public void ShowWeapon(WeaponDefinition def)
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

            activeVisual = new GameObject("WeaponVisual_" + def.WaterWeaponType);
            activeVisual.transform.SetParent(parent, false);
            ApplyHandAlignment(activeVisual.transform, parent);
            BuildFallbackGeometry(activeVisual.transform, def.WaterWeaponType, def.AccentColor);
        }

        private void ApplyHandAlignment(Transform visual, Transform parent)
        {
            visual.localPosition = Vector3.zero;
            visual.localRotation = Quaternion.Euler(0f, 0f, -10f);

            // Compensate scaled bones (e.g. RoundedFigure RightHand ~0.13) safely without exploding size on 1.0x Humanoid bones.
            Vector3 ps = parent != null ? parent.lossyScale : Vector3.one;
            visual.localScale = new Vector3(
                1f / Mathf.Clamp(Mathf.Abs(ps.x), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.y), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.z), 0.12f, 2f));
        }

        private Transform ResolveDefaultMount()
        {
            Transform rightHand = transform.Find("RoundedFigure/RightArm/RightHand");
            if (rightHand != null) return rightHand;
            Transform rightArm = transform.Find("RoundedFigure/RightArm");
            return rightArm != null ? rightArm : transform;
        }

        /// <summary>Removes the currently displayed weapon geometry.</summary>
        public void ClearVisual()
        {
            if (activeVisual != null)
            {
                Destroy(activeVisual);
                activeVisual = null;
            }
        }

        private void BuildFallbackGeometry(Transform root, WaterWeaponType type, UnityEngine.Color tint)
        {
            UnityEngine.Color brass = new UnityEngine.Color(0.84f, 0.65f, 0.22f, 1f);
            UnityEngine.Color dark = new UnityEngine.Color(0.18f, 0.16f, 0.18f, 1f);

            switch (type)
            {
                case WaterWeaponType.SyringePichkari:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.22f), new Vector3(90f, 0f, 0f), new Vector3(0.08f, 0.20f, 0.08f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, -0.05f), new Vector3(90f, 0f, 0f), new Vector3(0.04f, 0.12f, 0.04f), dark);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.44f), new Vector3(90f, 0f, 0f), new Vector3(0.03f, 0.05f, 0.03f), brass);
                    break;

                case WaterWeaponType.PumpActionWaterGun:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0f, 0.22f), Vector3.zero, new Vector3(0.09f, 0.14f, 0.46f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, -0.07f, 0.28f), new Vector3(90f, 0f, 0f), new Vector3(0.07f, 0.14f, 0.07f), dark);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, -0.11f, 0.05f), new Vector3(15f, 0f, 0f), new Vector3(0.06f, 0.16f, 0.07f), dark);
                    break;

                case WaterWeaponType.PressureTankWaterGun:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0f, 0.24f), Vector3.zero, new Vector3(0.09f, 0.12f, 0.48f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.14f, 0.14f), new Vector3(90f, 0f, 0f), new Vector3(0.14f, 0.18f, 0.14f), new UnityEngine.Color(0.95f, 0.96f, 1f, 1f));
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.14f, 0.34f), Vector3.zero, Vector3.one * 0.10f, brass);
                    break;

                case WaterWeaponType.BackpackTankPichkari:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.26f), new Vector3(90f, 0f, 0f), new Vector3(0.07f, 0.28f, 0.07f), tint);
                    AddPart(root, PrimitiveType.Cube, new Vector3(-0.22f, 0.15f, -0.35f), Vector3.zero, new Vector3(0.28f, 0.42f, 0.22f), tint);
                    break;

                case WaterWeaponType.ElectricMotorizedGun:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.20f), Vector3.zero, new Vector3(0.12f, 0.16f, 0.40f), tint);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, -0.10f, 0.10f), Vector3.zero, new Vector3(0.08f, 0.14f, 0.10f), new UnityEngine.Color(0.98f, 0.80f, 0.10f, 1f));
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0.44f), new Vector3(90f, 0f, 0f), new Vector3(0.05f, 0.08f, 0.05f), dark);
                    break;

                case WaterWeaponType.MetalBrassPichkari:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.30f), new Vector3(90f, 0f, 0f), new Vector3(0.09f, 0.34f, 0.09f), brass);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, -0.06f), new Vector3(90f, 0f, 0f), new Vector3(0.05f, 0.14f, 0.05f), brass);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.66f), Vector3.zero, Vector3.one * 0.10f, brass);
                    break;

                case WaterWeaponType.CharacterNoveltyPichkari:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.22f), new Vector3(90f, 0f, 0f), new Vector3(0.10f, 0.20f, 0.10f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.11f, 0.36f), Vector3.zero, Vector3.one * 0.14f, new UnityEngine.Color(0.98f, 0.72f, 0.18f, 1f));
                    AddPart(root, PrimitiveType.Sphere, new Vector3(-0.08f, 0.18f, 0.38f), Vector3.zero, Vector3.one * 0.07f, tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.08f, 0.18f, 0.38f), Vector3.zero, Vector3.one * 0.07f, tint);
                    break;

                case WaterWeaponType.WaterBalloons:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.18f), Vector3.zero, Vector3.one * 0.18f, tint);
                    break;

                case WaterWeaponType.QuickFillBalloonBunch:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(-0.07f, 0.02f, 0.16f), Vector3.zero, Vector3.one * 0.13f, tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.07f, 0.02f, 0.16f), Vector3.zero, Vector3.one * 0.13f, new UnityEngine.Color(0.98f, 0.76f, 0.12f, 1f));
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.10f, 0.22f), Vector3.zero, Vector3.one * 0.13f, new UnityEngine.Color(0.92f, 0.28f, 0.56f, 1f));
                    break;

                case WaterWeaponType.WaterBalloonSlingshot:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, -0.06f, 0.14f), Vector3.zero, new Vector3(0.05f, 0.22f, 0.05f), dark);
                    AddPart(root, PrimitiveType.Cube, new Vector3(-0.09f, 0.09f, 0.16f), new Vector3(0f, 0f, -24f), new Vector3(0.04f, 0.18f, 0.04f), dark);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0.09f, 0.09f, 0.16f), new Vector3(0f, 0f, 24f), new Vector3(0.04f, 0.18f, 0.04f), dark);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.09f, 0.20f), Vector3.zero, Vector3.one * 0.14f, tint);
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
