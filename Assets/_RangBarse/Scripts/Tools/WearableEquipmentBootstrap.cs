using System.Collections.Generic;
using RangBarse.AI;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RangBarse.Tools
{
    /// <summary>
    /// Automatically attaches and wires all 7 wearable Holi items (27–33) onto
    /// <c>Player</c> in <c>Courtyard</c>. Controls: <c>G</c> cycle/equip, <c>H</c> unequip,
    /// <c>V</c> trigger party blowout/whistle.
    /// </summary>
    public static class WearableEquipmentBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttach(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttach(scene);
        }

        private static void TryAttach(Scene scene)
        {
            if (!scene.IsValid() || scene.name != "Courtyard")
            {
                return;
            }

            ThirdPersonMotor motor = Object.FindAnyObjectByType<ThirdPersonMotor>();
            if (motor == null)
            {
                return;
            }

            GameObject player = motor.gameObject;
            if (player.GetComponent<WearableEquipmentController>() != null)
            {
                return;
            }

            Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);
            Material urpMat = null;
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i] != null ? renderers[i].sharedMaterial : null;
                if (m != null && m.name.IndexOf("Kurta", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    urpMat = m;
                    break;
                }
            }
            if (urpMat == null && renderers.Length > 0 && renderers[0] != null) urpMat = renderers[0].sharedMaterial;

            Transform head = player.transform.Find("RoundedFigure/Head") ?? player.transform;
            Transform hand = player.transform.Find("RoundedFigure/RightArm/RightHand")
                             ?? player.transform.Find("RoundedFigure/RightArm")
                             ?? player.transform;

            WearableAttachmentRig rig = player.AddComponent<WearableAttachmentRig>();
            rig.Configure(head, hand, urpMat);

            WearableEquipmentController controller = player.AddComponent<WearableEquipmentController>();
            controller.ConfigureReferences(
                rig,
                player.GetComponent<ProceduralCharacterAnimator>(),
                Object.FindAnyObjectByType<AudioManager>(),
                Object.FindObjectsByType<BotBrain>());

            controller.SetCatalog(BuildSevenWearables());
            controller.LoadPersistedEquipment();
        }

        private static List<WearableItemDefinition> BuildSevenWearables()
        {
            return new List<WearableItemDefinition>
            {
                Make("27_face_paint", "Face Paint / Glitter Gel", "Bright festival cheek patterns (+12 Style).", WearableItemType.FacePaintGlitterGel, WearableSlot.Face, 12, 0f, 3f, 0f, 0f, 0f, RangColor.Magenta, new UnityEngine.Color(0.95f, 0.25f, 0.65f, 1f)),
                Make("28_magic_water_tablet", "Color Magic Water Tablet", "Tints water supply blue for colour missions.", WearableItemType.ColorMagicWaterTablet, WearableSlot.WaterAdditive, 4, 0f, 3f, 0f, 0f, 0f, RangColor.Blue, new UnityEngine.Color(0.18f, 0.56f, 0.95f, 1f), false),
                Make("29_holi_wig", "Holi Wig", "Colourful disguise wig. Reduces AI sight range.", WearableItemType.HoliWig, WearableSlot.Head, 10, 0.35f, 4.5f, 0f, 0f, 0f, RangColor.Yellow, new UnityEngine.Color(0.96f, 0.30f, 0.60f, 1f)),
                Make("30_holi_mask", "Holi Mask", "Festival mask. Harder to spot from afar (spotted close).", WearableItemType.HoliMask, WearableSlot.Face, 8, 0.45f, 4.0f, 0f, 0f, 0f, RangColor.Green, new UnityEngine.Color(0.95f, 0.63f, 0.03f, 1f)),
                Make("31_holi_hat", "Holi Hat / Cap", "Festival hat (+8 Style, slight disguise bonus).", WearableItemType.HoliHatCap, WearableSlot.Head, 8, 0.20f, 5.0f, 0f, 0f, 0f, RangColor.Yellow, new UnityEngine.Color(0.95f, 0.63f, 0.03f, 1f)),
                Make("32_party_whistle", "Party Blowout / Whistle", "Press V to distract & cheer nearby bots.", WearableItemType.PartyBlowoutWhistle, WearableSlot.SoundTool, 6, 0f, 3f, 14f, 0f, 0f, RangColor.Yellow, new UnityEngine.Color(0.96f, 0.80f, 0.12f, 1f)),
                Make("33_protective_goggles", "Protective Goggles", "Reduces screen splatter & improves fog visibility.", WearableItemType.ProtectiveGoggles, WearableSlot.Eyes, 5, 0f, 3f, 0f, 0.65f, 0.40f, RangColor.Blue, new UnityEngine.Color(0.18f, 0.72f, 0.90f, 1f))
            };
        }

        private static WearableItemDefinition Make(
            string id, string title, string tip, WearableItemType type, WearableSlot slot,
            int style, float disguise, float minRecog, float soundRadius, float splatter, float fog,
            RangColor tint, UnityEngine.Color accent, bool persists = true)
        {
            WearableItemDefinition def = ScriptableObject.CreateInstance<WearableItemDefinition>();
            def.name = id;
            def.InitializeData(id, title, tip, type, slot, style, disguise, minRecog, soundRadius, splatter, fog, tint, accent, persists);
            return def;
        }
    }
}
