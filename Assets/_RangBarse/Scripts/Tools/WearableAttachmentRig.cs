using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Creates and removes visible URP primitive attachments for all 7 wearable Holi items
    /// (Items 27–33) on <c>Player/RoundedFigure/Head</c> and <c>RightHand</c> (zero <c>Shader.Find</c>).
    /// </summary>
    public class WearableAttachmentRig : MonoBehaviour
    {
        [SerializeField] private Transform headMount;
        [SerializeField] private Transform handMount;
        [SerializeField] private Material fallbackMaterial;

        private readonly Dictionary<WearableSlot, GameObject> attachedBySlot = new Dictionary<WearableSlot, GameObject>();
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        /// <summary>Wires head/hand mounts and shared URP fallback material.</summary>
        public void Configure(Transform head, Transform hand, Material urpMat)
        {
            headMount = head;
            handMount = hand;
            fallbackMaterial = urpMat;
        }

        /// <summary>Re-parents wearable mounts onto a new Humanoid rig without clearing the fallback material.</summary>
        public void RebindMounts(Transform head, Transform hand)
        {
            if (head != null) headMount = head;
            if (hand != null) handMount = hand;
        }

        /// <summary>Attaches the visible cosmetic mesh for <paramref name="def"/> into its slot.</summary>
        public void Attach(WearableItemDefinition def)
        {
            if (def == null) return;
            Detach(def.Slot);

            Transform parent = ResolveMount(def.Slot);
            GameObject visual;
            if (def.AttachmentPrefab != null)
            {
                visual = Instantiate(def.AttachmentPrefab, parent, false);
            }
            else
            {
                visual = new GameObject("Wearable_" + def.ItemType);
                visual.transform.SetParent(parent, false);
                BuildGeometry(visual.transform, def.ItemType, def.AccentColor);
            }

            // Compensate scale safely without exploding size on 1.0x Humanoid bones.
            Vector3 ps = parent != null ? parent.lossyScale : Vector3.one;
            visual.transform.localScale = new Vector3(
                1f / Mathf.Clamp(Mathf.Abs(ps.x), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.y), 0.12f, 2f),
                1f / Mathf.Clamp(Mathf.Abs(ps.z), 0.12f, 2f));
            attachedBySlot[def.Slot] = visual;
        }

        /// <summary>Removes the attached cosmetic mesh in <paramref name="slot"/>.</summary>
        public void Detach(WearableSlot slot)
        {
            if (!attachedBySlot.TryGetValue(slot, out GameObject existing))
            {
                return;
            }

            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing);
                else DestroyImmediate(existing);
            }
            attachedBySlot.Remove(slot);
        }

        /// <summary>Returns whether a visible object is currently attached in <paramref name="slot"/>.</summary>
        public bool HasAttachment(WearableSlot slot)
        {
            return attachedBySlot.TryGetValue(slot, out GameObject go) && go != null;
        }

        /// <summary>Removes all wearable attachments across every slot.</summary>
        public void ClearAll()
        {
            List<WearableSlot> slots = new List<WearableSlot>(attachedBySlot.Keys);
            for (int i = 0; i < slots.Count; i++)
            {
                Detach(slots[i]);
            }
        }

        private Transform ResolveMount(WearableSlot slot)
        {
            if (slot == WearableSlot.SoundTool || slot == WearableSlot.WaterAdditive)
            {
                return handMount != null ? handMount : transform.Find("RoundedFigure/RightArm/RightHand") ?? transform;
            }
            return headMount != null ? headMount : transform.Find("RoundedFigure/Head") ?? transform;
        }

        private void BuildGeometry(Transform root, WearableItemType type, UnityEngine.Color tint)
        {
            UnityEngine.Color dark = new UnityEngine.Color(0.14f, 0.12f, 0.14f, 1f);
            UnityEngine.Color gold = new UnityEngine.Color(0.95f, 0.78f, 0.18f, 1f);

            switch (type)
            {
                case WearableItemType.FacePaintGlitterGel:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(-0.11f, 0.02f, 0.17f), Vector3.zero, new Vector3(0.06f, 0.03f, 0.02f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.11f, 0.02f, 0.17f), Vector3.zero, new Vector3(0.06f, 0.03f, 0.02f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.09f, 0.18f), Vector3.zero, new Vector3(0.04f, 0.04f, 0.02f), gold);
                    break;

                case WearableItemType.ColorMagicWaterTablet:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0.12f), new Vector3(90f, 0f, 0f), new Vector3(0.10f, 0.03f, 0.10f), tint);
                    break;

                case WearableItemType.HoliWig:
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.16f, 0f), Vector3.zero, new Vector3(0.46f, 0.28f, 0.44f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(-0.18f, 0.10f, 0f), Vector3.zero, new Vector3(0.20f, 0.22f, 0.22f), new UnityEngine.Color(0.96f, 0.78f, 0.10f, 1f));
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.18f, 0.10f, 0f), Vector3.zero, new Vector3(0.20f, 0.22f, 0.22f), new UnityEngine.Color(0.18f, 0.65f, 0.95f, 1f));
                    break;

                case WearableItemType.HoliMask:
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0.03f, 0.20f), Vector3.zero, new Vector3(0.30f, 0.16f, 0.04f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(-0.08f, 0.04f, 0.23f), Vector3.zero, new Vector3(0.06f, 0.04f, 0.02f), dark);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0.08f, 0.04f, 0.23f), Vector3.zero, new Vector3(0.06f, 0.04f, 0.02f), dark);
                    break;

                case WearableItemType.HoliHatCap:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.24f, 0f), Vector3.zero, new Vector3(0.48f, 0.02f, 0.48f), tint);
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.30f, 0f), Vector3.zero, new Vector3(0.30f, 0.09f, 0.30f), tint);
                    break;

                case WearableItemType.PartyBlowoutWhistle:
                    AddPart(root, PrimitiveType.Cylinder, new Vector3(0f, 0.02f, 0.18f), new Vector3(90f, 0f, 0f), new Vector3(0.05f, 0.18f, 0.05f), tint);
                    AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0.02f, 0.36f), Vector3.zero, new Vector3(0.08f, 0.08f, 0.08f), gold);
                    break;

                case WearableItemType.ProtectiveGoggles:
                    AddPart(root, PrimitiveType.Cube, new Vector3(-0.08f, 0.06f, 0.21f), Vector3.zero, new Vector3(0.11f, 0.07f, 0.03f), dark);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0.08f, 0.06f, 0.21f), Vector3.zero, new Vector3(0.11f, 0.07f, 0.03f), dark);
                    AddPart(root, PrimitiveType.Cube, new Vector3(0f, 0.06f, 0.21f), Vector3.zero, new Vector3(0.05f, 0.02f, 0.02f), tint);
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
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }

            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (fallbackMaterial != null) r.sharedMaterial = fallbackMaterial;
                if (propBlock == null) propBlock = new MaterialPropertyBlock();
                r.GetPropertyBlock(propBlock);
                propBlock.SetColor(BaseColorId, color);
                r.SetPropertyBlock(propBlock);
            }
        }
    }
}
