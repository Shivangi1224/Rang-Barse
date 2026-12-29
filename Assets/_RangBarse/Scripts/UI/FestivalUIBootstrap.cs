using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using RangBarse.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Bootstraps the redesigned Rang Barse festival-tactical interface across both
    /// <c>MainMenu</c> and <c>Courtyard</c> scenes, ensuring a single <see cref="EventSystem"/>
    /// with <see cref="InputSystemUIInputModule"/>, proper <see cref="CanvasScaler"/> scaling,
    /// accessible UI scale updates, and cursor lock rules.
    /// </summary>
    public class FestivalUIBootstrap : MonoBehaviour
    {
        private CanvasScaler rootScaler;
        private Canvas rootCanvas;
        private MissionIntroCardView missionIntro;
        private MissionDirector boundMission;
        private TargetAssignmentSystem boundAssignments;
        private InventoryLoadoutView boundInventory;
        private AudioManager boundAudio;
        private OverTheShoulderCamera boundCamera;
        private bool isCourtyard;
        private bool postLoadCleanupDone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeHook()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            InstallForScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InstallForScene(scene);
        }

        private static void InstallForScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            if (Object.FindAnyObjectByType<FestivalUIBootstrap>() != null)
            {
                return;
            }

            UISettingsStore.EnsureLoaded();
            EnsureInputSystemEventSystem();

            if (scene.name == "MainMenu")
            {
                DisableLegacyMainMenuCanvases();
                GameObject host = new GameObject("FestivalUI_MainMenu");
                FestivalUIBootstrap boot = host.AddComponent<FestivalUIBootstrap>();
                boot.SetupMainMenu(host);
            }
            else if (scene.name == "Courtyard")
            {
                GameObject host = new GameObject("FestivalUI_Courtyard");
                FestivalUIBootstrap boot = host.AddComponent<FestivalUIBootstrap>();
                boot.SetupCourtyard(host);
            }
        }

        private void SetupMainMenu(GameObject host)
        {
            isCourtyard = false;
            Transform root = CreateRootCanvas(host, 100);

            boundAudio = FindAnyObjectByType<AudioManager>();
            FestivalOverlayViews overlays = host.AddComponent<FestivalOverlayViews>();
            overlays.Build(root, boundAudio);

            InventoryLoadoutView inventory = host.AddComponent<InventoryLoadoutView>();
            inventory.Build(root, null, null, null, null);
            boundInventory = inventory;

            FestivalMainMenuView menu = host.AddComponent<FestivalMainMenuView>();
            menu.Build(root, overlays, inventory);

            FestivalTooltipView tooltip = host.AddComponent<FestivalTooltipView>();
            tooltip.Build(root);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UISettingsStore.OnSettingsChanged += ApplySettingsToScene;
            ApplySettingsToScene();
        }

        private void SetupCourtyard(GameObject host)
        {
            isCourtyard = true;
            Transform root = CreateRootCanvas(host, 90);

            DisableLegacyCourtyardUI();

            GameManager gm = FindAnyObjectByType<GameManager>();
            boundAudio = FindAnyObjectByType<AudioManager>();
            boundCamera = FindAnyObjectByType<OverTheShoulderCamera>();
            MissionDirector mission = FindAnyObjectByType<MissionDirector>();
            TargetAssignmentSystem assignments = FindAnyObjectByType<TargetAssignmentSystem>();
            SafeZoneManager safeZones = FindAnyObjectByType<SafeZoneManager>();
            ScoreManager scores = FindAnyObjectByType<ScoreManager>();
            ScoreDebugHud classicScore = FindAnyObjectByType<ScoreDebugHud>();
            BountySystem bounty = FindAnyObjectByType<BountySystem>();
            SongDirector song = FindAnyObjectByType<SongDirector>();
            PhotoFinaleController photo = FindAnyObjectByType<PhotoFinaleController>();
            PlayerInputReader reader = FindAnyObjectByType<PlayerInputReader>();
            ThirdPersonMotor motor = FindAnyObjectByType<ThirdPersonMotor>();
            ColorBody playerBody = motor != null ? motor.GetComponent<ColorBody>() : null;
            ToolController tools = motor != null ? motor.GetComponent<ToolController>() : null;
            WaterWeaponBehavior water = motor != null ? motor.GetComponent<WaterWeaponBehavior>() : null;
            WeaponInventorySelector waterSelector = motor != null ? motor.GetComponent<WeaponInventorySelector>() : null;
            ColourWeaponController colour = motor != null ? motor.GetComponent<ColourWeaponController>() : null;
            WearableEquipmentController wearables = motor != null ? motor.GetComponent<WearableEquipmentController>() : null;

            FestivalGameplayHud hud = host.AddComponent<FestivalGameplayHud>();
            hud.Build(root, gm, mission, assignments, safeZones, scores, classicScore, water, tools, playerBody, bounty);

            missionIntro = host.AddComponent<MissionIntroCardView>();
            missionIntro.Build(root);

            FestivalOverlayViews overlays = host.AddComponent<FestivalOverlayViews>();
            overlays.Build(root, boundAudio);

            InventoryLoadoutView inventory = host.AddComponent<InventoryLoadoutView>();
            inventory.Build(root, water, waterSelector, colour, wearables);
            boundInventory = inventory;

            FestivalPauseMenuView pause = host.AddComponent<FestivalPauseMenuView>();
            pause.Build(root, gm, reader, overlays, inventory);

            FestivalResultsView results = host.AddComponent<FestivalResultsView>();
            results.Build(root, gm, mission, scores, classicScore, photo, playerBody, song);

            FestivalTooltipView tooltip = host.AddComponent<FestivalTooltipView>();
            tooltip.Build(root);

            boundMission = mission;
            boundAssignments = assignments;
            if (boundMission != null)
            {
                boundMission.OnMissionStarted += HandleMissionStarted;
            }

            UISettingsStore.OnSettingsChanged += ApplySettingsToScene;
            ApplySettingsToScene();
        }

        private void Start()
        {
            if (isCourtyard && !postLoadCleanupDone)
            {
                postLoadCleanupDone = true;
                DisableLegacyCourtyardUI();
                if (boundInventory != null)
                {
                    ThirdPersonMotor motor = FindAnyObjectByType<ThirdPersonMotor>();
                    WeaponInventorySelector selector = motor != null ? motor.GetComponent<WeaponInventorySelector>() : null;
                    ColourWeaponController colour = motor != null ? motor.GetComponent<ColourWeaponController>() : null;
                    boundInventory.ApplyPersistedToGameplay(selector, colour);
                }
                ApplySettingsToScene();
            }
        }

        private void OnDestroy()
        {
            UISettingsStore.OnSettingsChanged -= ApplySettingsToScene;
            if (boundMission != null)
            {
                boundMission.OnMissionStarted -= HandleMissionStarted;
            }
        }

        private void HandleMissionStarted()
        {
            if (missionIntro == null)
            {
                return;
            }

            string targetName = "Mystery Guest";
            WeaponRuleType rule = WeaponRuleType.Any;
            if (boundAssignments != null && boundAssignments.TryGetAssignment("You", out AssignmentRecord rec))
            {
                targetName = rec.IsDoubleAgent ? "Double Agent (Survive)" : rec.TargetId;
                rule = rec.WeaponRule;
            }

            missionIntro.ShowReveal(targetName, rule, "Festival Standard");
        }

        private Transform CreateRootCanvas(GameObject host, int sortOrder)
        {
            rootCanvas = host.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.overrideSorting = true;
            rootCanvas.sortingOrder = sortOrder;

            rootScaler = host.AddComponent<CanvasScaler>();
            rootScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            rootScaler.referenceResolution = new Vector2(FestivalUIPalette.ReferenceWidth, FestivalUIPalette.ReferenceHeight);
            rootScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            rootScaler.matchWidthOrHeight = 0.5f;

            host.AddComponent<GraphicRaycaster>();
            return rootCanvas.transform;
        }

        private void ApplySettingsToScene()
        {
            if (rootScaler != null)
            {
                float scale = Mathf.Clamp(UISettingsStore.UiScale, 0.85f, 1.25f);
                rootScaler.referenceResolution = new Vector2(
                    FestivalUIPalette.ReferenceWidth / scale,
                    FestivalUIPalette.ReferenceHeight / scale);
            }

            AudioListener.volume = UISettingsStore.MasterVolume;

            if (boundAudio == null)
            {
                boundAudio = FindAnyObjectByType<AudioManager>();
            }
            if (boundAudio != null)
            {
                boundAudio.SetMusicVolume(UISettingsStore.MusicVolume);
                boundAudio.SetEffectsVolume(UISettingsStore.EffectsVolume);
            }

            if (boundCamera == null)
            {
                boundCamera = FindAnyObjectByType<OverTheShoulderCamera>();
            }
            if (boundCamera != null)
            {
                boundCamera.SetMouseSensitivityMultiplier(UISettingsStore.MouseSensitivity);
                boundCamera.SetGamepadSensitivityMultiplier(UISettingsStore.MouseSensitivity);
            }
        }

        private static void EnsureInputSystemEventSystem()
        {
            EventSystem[] systems = FindObjectsByType<EventSystem>();
            EventSystem primary = systems.Length > 0 ? systems[0] : null;
            for (int i = 1; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    Destroy(systems[i].gameObject);
                }
            }

            if (primary == null)
            {
                GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                primary = esGo.GetComponent<EventSystem>();
            }
            else if (primary.GetComponent<InputSystemUIInputModule>() == null)
            {
                primary.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            StandaloneInputModule legacy = primary.GetComponent<StandaloneInputModule>();
            if (legacy != null)
            {
                Destroy(legacy);
            }
        }

        private static void DisableLegacyMainMenuCanvases()
        {
            MainMenuController[] legacyMenus = FindObjectsByType<MainMenuController>();
            for (int i = 0; i < legacyMenus.Length; i++)
            {
                if (legacyMenus[i] != null)
                {
                    legacyMenus[i].gameObject.SetActive(false);
                }
            }

            GameObject legacyCanvas = GameObject.Find("MainMenuCanvas");
            if (legacyCanvas != null)
            {
                legacyCanvas.SetActive(false);
            }
        }

        private static void DisableLegacyCourtyardUI()
        {
            // Disable duplicate legacy overlays & Pause listener so only one Pause/HUD/Results stack runs.
            // PhotoFinaleController and ScoreDebugHud remain active to preserve the Photo Finale keepsake.
            SecretWarHud[] secretHuds = FindObjectsByType<SecretWarHud>();
            for (int i = 0; i < secretHuds.Length; i++)
            {
                if (secretHuds[i] != null) secretHuds[i].gameObject.SetActive(false);
            }

            WaterWeaponHud[] waterHuds = FindObjectsByType<WaterWeaponHud>();
            for (int i = 0; i < waterHuds.Length; i++)
            {
                if (waterHuds[i] != null) waterHuds[i].gameObject.SetActive(false);
            }

            PauseMenuView[] legacyPauses = FindObjectsByType<PauseMenuView>();
            for (int i = 0; i < legacyPauses.Length; i++)
            {
                if (legacyPauses[i] != null) legacyPauses[i].enabled = false;
            }

            HomeMenuView[] legacyHomes = FindObjectsByType<HomeMenuView>();
            for (int i = 0; i < legacyHomes.Length; i++)
            {
                if (legacyHomes[i] != null) legacyHomes[i].enabled = false;
            }

            ResultsScreenView[] legacyResults = FindObjectsByType<ResultsScreenView>();
            for (int i = 0; i < legacyResults.Length; i++)
            {
                if (legacyResults[i] != null)
                {
                    legacyResults[i].Hide();
                    legacyResults[i].enabled = false;
                }
            }

            string[] legacyCanvasNames = { "MatchHUD_Canvas", "MenuUI_Canvas", "WaterWeaponHUD_Canvas", "SecretWarHUD_Canvas", "ResultsScreen_Overlay" };
            for (int i = 0; i < legacyCanvasNames.Length; i++)
            {
                GameObject go = GameObject.Find(legacyCanvasNames[i]);
                if (go != null)
                {
                    go.SetActive(false);
                }
            }
        }
    }
}
