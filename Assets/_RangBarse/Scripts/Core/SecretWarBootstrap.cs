using RangBarse.AI;
using RangBarse.Color;
using RangBarse.Player;
using RangBarse.Tools;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RangBarse.Core
{
    /// <summary>
    /// Automatically wires the complete Secret Colour War mission loop into <c>Courtyard</c>
    /// (roster, target chain, safe zones with visible boundary rings, saboteur prop, bounty,
    /// status system, score manager, and Mission Card HUD). Press <c>M</c> to start a match and
    /// <c>F9</c> to retry/rematch. Preserves Classic Festival mode untouched.
    /// </summary>
    public class SecretWarBootstrap : MonoBehaviour
    {
        private FestivalParticipantRoster roster;
        private MissionDirector missionDirector;
        private SafeZoneManager safeZoneManager;
        private SaboteurProp saboteurProp;
        private Transform playerTransform;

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

            if (Object.FindAnyObjectByType<SecretWarBootstrap>() != null)
            {
                return;
            }

            GameObject root = new GameObject("SecretColourWarSystems");
            SecretWarBootstrap bootstrap = root.AddComponent<SecretWarBootstrap>();
            bootstrap.WireSystems(root);
        }

        private void WireSystems(GameObject root)
        {
            ThirdPersonMotor motor = Object.FindAnyObjectByType<ThirdPersonMotor>();
            playerTransform = motor != null ? motor.transform : null;

            Material urpMat = null;
            if (playerTransform != null)
            {
                Renderer r = playerTransform.GetComponentInChildren<Renderer>();
                if (r != null) urpMat = r.sharedMaterial;
            }

            roster = root.AddComponent<FestivalParticipantRoster>();
            if (playerTransform != null)
            {
                roster.Register("You", "You", RangColor.Magenta, "Player", true, playerTransform);
            }

            BotBrain[] bots = Object.FindObjectsByType<BotBrain>();
            for (int i = 0; i < bots.Length; i++)
            {
                BotBrain bot = bots[i];
                if (bot == null) continue;
                string id = bot.name.Replace("Bot_", string.Empty);
                RangColor color = id == "Cousin" ? RangColor.Yellow : (id == "Mira" ? RangColor.Blue : RangColor.Green);
                roster.Register(id, id, color, bot.Personality != null ? bot.Personality.Role.ToString() : "Bot", false, bot.transform);
            }

            TargetAssignmentSystem assignments = root.AddComponent<TargetAssignmentSystem>();
            safeZoneManager = root.AddComponent<SafeZoneManager>();
            BountySystem bounty = root.AddComponent<BountySystem>();
            ColorStatusSystem statuses = root.AddComponent<ColorStatusSystem>();
            ScoreManager scores = root.AddComponent<ScoreManager>();
            WeaponManager weapons = root.AddComponent<WeaponManager>();
            missionDirector = root.AddComponent<MissionDirector>();
            missionDirector.ConfigureReferences(assignments, safeZoneManager, bounty, statuses, scores, weapons);

            // Register Courtyard Safe Zones with visible URP ground boundary rings.
            GameObject well = GameObject.Find("CentralWell");
            if (well != null)
            {
                safeZoneManager.RegisterZone("Central Well", well.transform, 3.2f);
                AttachBoundaryRing(well.transform.position, 3.2f, urpMat);
            }
            else
            {
                GameObject fallbackZone = new GameObject("SafeZone_FoodStall");
                fallbackZone.transform.SetParent(root.transform, false);
                fallbackZone.transform.position = new Vector3(0f, 0f, 0f);
                safeZoneManager.RegisterZone("Food Stall", fallbackZone.transform, 3.2f);
                AttachBoundaryRing(fallbackZone.transform.position, 3.2f, urpMat);
            }

            // Spawn an interactable Saboteur prop (Thandai Cup) near the Courtyard well.
            GameObject propGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            propGo.name = "Saboteur_ThandaiCup";
            propGo.transform.SetParent(root.transform, false);
            propGo.transform.position = new Vector3(2.8f, 0.35f, -3.5f);
            propGo.transform.localScale = new Vector3(0.45f, 0.35f, 0.45f);
            Renderer propRenderer = propGo.GetComponent<Renderer>();
            if (propRenderer != null && urpMat != null) propRenderer.sharedMaterial = urpMat;
            saboteurProp = propGo.AddComponent<SaboteurProp>();
            saboteurProp.Configure(missionDirector, propRenderer);

            // Spawn compact top-left Mission Card HUD.
            GameObject hudGo = new GameObject(
                "SecretWarHUD_Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler));
            SecretWarHud hud = hudGo.AddComponent<SecretWarHud>();
            hud.Initialize(missionDirector, assignments, safeZoneManager, scores);
        }

        private void AttachBoundaryRing(Vector3 pos, float radius, Material urpMat)
        {
            GameObject ringGo = new GameObject("SafeZoneRing");
            ringGo.transform.SetParent(transform, false);
            ringGo.transform.position = pos;
            SafeZoneBoundaryVisual ring = ringGo.AddComponent<SafeZoneBoundaryVisual>();
            ring.Configure(safeZoneManager, radius, urpMat);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null || Time.timeScale <= 0f)
            {
                return;
            }

            if (kb.mKey.wasPressedThisFrame || kb.f9Key.wasPressedThisFrame)
            {
                if (missionDirector != null && roster != null && roster.GetAllIds().Count >= 2)
                {
                    if (saboteurProp != null) saboteurProp.ResetProp();
                    roster.ResetAwareness();
                    missionDirector.StartMission(roster.GetAllIds());
                }
            }
            else if (kb.eKey.wasPressedThisFrame && saboteurProp != null && playerTransform != null)
            {
                saboteurProp.CoatProp("You", playerTransform.position);
            }
        }
    }
}
