# Rang Barse — Progress

Tracking milestones **P01–P18**.

## Status

| ID | Status | Notes |
|---|---|---|
| P01 | Done | Git history cleaned of `Assets/SyntyStudios/`; `.gitignore`, `.gitattributes`, `LICENSE`, `GameDesign.md` updated; `Assets/_RangBarse/` structure, asmdefs, `Courtyard` and `MainMenu` scenes created |
| P02 | Done | Graybox 30×30 m courtyard (walls, North/West balconies, stairs, central well, stage, 8 hanging cloths), `GameTuning`, New Input System map, third-person motor, over-the-shoulder camera with wall collision |
| P03 | Done | Six-zone `ColorBody` with owned white kurta shells, `TestDummy`, pooled arcing `GulalPouch` & puff VFX (`0.45 s` cooldown), 11/11 EditMode tests |
| P04 | Done | `PigmentLayer` grainy matte dry dust, `DripAnchor` chains for all 8 cloths & both balcony lips, pooled `Drip` with ribbon/trail & surface repaint, soft `DripTelegraph` disc (≥ 0.4 s lead), ballistic aim convergence, temporary `DebugWetKey` (`F`) & `DebugCrosshair`, 18/18 EditMode tests |
| P05 | Done | `IPigmentTarget` interface on `ColorBody`/`PigmentLayer`, `PichkariTool` (`4 s` tank, held stream), pooled `WaterBalloon` rigidbody arc/LOS burst (self-splash enabled, `4` carried, `1.1 s` cooldown), `WellRefillZone` (`2 s` refill), `ToolController` (`1–4`, scroll, bumpers), `DebugWetKey` removed |
| P06 | Done | Pure C# `ScoreRules`, `HitEvent`, `ScoreAward`, `CharacterScore`, `JoyMeter` (float half-step, 0–100), `Scoreboard`, temporary `ScoreDebugHud`, 14 new EditMode tests (32/32 passing) |
| P07 | Done | `BucketDumpTool` (`0.7 s` windup cancelled on switch, `4.4×4.4×4.4 m` volume below/front, wakes dusty surfaces + direct-hits characters, `6 s` cooldown), tiny camera tilt on `OverTheShoulderCamera`, wired to `ToolController` slot 4 |
| P08 | Done | Baked `Courtyard_NavMesh.asset` (`PathComplete` over both staircases), `BotPersonality` assets (`Cousin` yellow balloon kiter, `Mira` blue cloth waker, `Uncle` green balcony bucket), `BotBrain` state machine using exact same player tools/cooldowns, multi-visitor `WellRefillZone`, `MatchPhaseProvider` |
| P09 | Done | `GameState`/`GameManager` (clean rematch reset of all pools, surfaces, zones, scores, rain, spawns), `SongDirector` (`0–45–135–180 s`, early Festival ≥ `105 s`, tool locks, `1.5×` drip speed), `ColourRainController`, `ResetPool()` on all pools |
| P10 | Done | `UITheme` (`UIDesign.md §3.1`), `Tools/hindi_sprites.html` (Baloo 2 exporter), `AssetCredits.md`, full `1920×1080` `CanvasScaler` Match HUD (song ring, tool tray, body diagram, Joy dhol, Rang total, aim ring, hint plate, pooled max-2 toasts, bot nameplates), debug readout removed |
| P11 | Done | `PhotoFinaleController` (highest Style / most zones tie-break, locks input, dollies finale camera, captures `960×540` `RenderTexture` without HUD, gold frame, `1 s` white-kurta ghost, skip ≥ `1.5 s`), `ResultsScreenView` (album sheet, 4 rows count-up, bot chips, leader petals, Rematch/Home), Windows 64-bit build packaged |
| P12 | Done | `HomeMenuView`, `SimpleOverlayPanel` (How to Play + Credits), `PauseMenuView` (`Esc`/`P`/`Start`, Music & Effects sliders, restart confirm after `20 s`), desktop-only `QuitConfirmView`, `EmoteController` (`F` / gamepad North, `3 s` forgiveness window, bot answer dances) |
| P13 | Done | Warm haveli palette, 8 Synty visual-only prefabs (`HaveliArtDressing`, colliders stripped), `VisualArtFallback`, owned Indian Holi props (`MarigoldTorans`, `GulalBowls`, `StageDhol`), `ProceduralCharacterAnimator` on all 4 characters, `Documentation/AssetSetup.md` |
| P14 | Done | Warm morning lighting & exponential fog, restrained URP `Bloom` + `ColorAdjustments` (`Courtyard_VolumeProfile.asset`), `AmbientGulalMotes`, 3-layer phase-reactive `AudioManager` + SFX slots (awaiting user-supplied audio files), `UIButtonSquash` on all 16 buttons |
| P15 | Done | `GuidedFirstDrip` (pre-dusted `Cloth_02` + soft pulsing glow), `DripToastBridge` (`"Cloth drip ×2"`, `"Balcony drip ×3"`, `"Style ×2"`), tuned `GameTuning.asset` from 5-match simulation (`pouchSpeed=18`, `pichkariRange=18`, `balloonBurstRadius=3.6`, `bucketHalfExt=2.5`, `secondsPerFloor=0.55`) |
| P16 | Done | Shadow/particle pass trimmed (`112` small casters off, `shadowDistance=28`, rain `260`, motes `48`), custom 16:9 WebGL template `RangBarse16x9` with Fullscreen button, WebGL PlayerSettings (`Gzip`, decompression fallback, `stripEngineCode`, `Medium` stripping) |
| P17 | Done | Code audit & cleanup: fixed comment terms, proper event unsubscribes (`EmoteController`, `BotNameplateManager`, `DripToastBridge`), removed unused field/using, named ribbon constant, reused `StringBuilder` |
| P18 | Done | Final `README.md` (play link slot, Mermaid architecture, Synty licence note, honest Google Antigravity AI disclosure), aligned `GameDesign.md`/`UIDesign.md` shipped notes, finalised `AssetCredits.md` |

## Done

- Local Git history rewritten to remove `Assets/SyntyStudios/` (`main` head `e09768c`).
- `.gitignore` updated (`/Assets/ThirdParty/`, `/Assets/ThirdParty.meta`, `/Assets/Synty/`, `/Builds/`, `*.unitypackage`; kept `Assets/SyntyStudios/` excluded; `Documentation/` un-ignored).
- `.gitattributes` added (LF for `.cs`, `.md`, `.unity`, `.prefab`, `.asset`; binary for `png`, `wav`, `ogg`, `fbx`).
- Verified Force Text serialization and Visible Meta Files in `ProjectSettings/`.
- `LICENSE` updated to MIT (`Copyright (c) 2026 Shivangi Gupta`), covering source code only.
- `Documentation/GameDesign.md` edited to remove section 0 and conversational wording.
- Created `Assets/_RangBarse/` folders, `RangBarse.asmdef`, `RangBarse.Tests.asmdef`, `Courtyard.unity`, and `MainMenu.unity`.
- Built 30×30 m graybox `Courtyard.unity` (ground, 8 m walls, North/West balconies with 0.72 m railings and pillars, East/South 16-step staircases, central octagonal well, stage + step, 8 hanging cloth planes, URP graybox materials).
- Added `GameTuning` ScriptableObject (`GameTuning.asset`), `RangBarseInput.inputactions` (keyboard/mouse & gamepad, Pause on `Esc`/`P`/`Start`), `PlayerInputReader`, `ThirdPersonMotor` (`5.5 m/s`, small jump, stairs only), and `OverTheShoulderCamera` (spherecast wall collision, `Player` layer excluded).
- Fixed P02 layout: all 8 hanging cloths raised/aligned 2.0 m in front of North/West balconies (`bottom = 2.50 m`, `top = 3.80 m`, balcony floor `4.00 m`) with 16 visible cantilever rod supports and open walkways underneath.
- Added six-zone `ColorBody` (`BodyZone`, `RangColor`, `ZonePaintEvent`), white low-poly kurta shells on `Player` and stationary `TestDummy` (`CapsuleCollider` on root only), pooled `GulalPouch` projectile & `PuffVfx` (`0.45 s` cooldown), and 11 passing EditMode tests (`ColorBodyTests`).
- Extended `GameTuning` with dust/wet/drip/telegraph parameters (`0.34` pouch dust, `0.5` wake threshold, `0.6 s` per `4.0 m` floor, `1.5×` Festival multiplier, `0.4 s` min telegraph lead).
- Added `PigmentLayer`, `PigmentWakeEvent`, `PigmentGrainTexture`, `Tex_PigmentGrain.png`, and `Mat_PigmentDust.mat`; wired `GulalPouchProjectile`/`GulalPouchPool` to deposit `0.34` dust on `PigmentLayer` hits.
- Added `DripAnchor` (with directional gizmos), `DripPath`, pooled `Drip` (ribbon + trail, surface repaint, single-hit `ColorBody` paint, ground splash), and `DripPool`.
- Added pooled `DripTelegraph` and `DripTelegraphPool` (soft colour-matched ground disc, no red flash, first segment lengthened when fall < `0.4 s`).
- Wired all 8 hanging cloths (`Cloth_01..08` → ground, 2 anchors each) and both balcony lips (`NorthBalconyLip_01..04` and `WestBalconyLip_01..04` → cloth → ground, 3 anchors each) plus `DripSystem` in `Courtyard.unity`.
- Fixed pouch aim convergence (ballistic arc solver targeting screen-centre raycast point), set `DebugWetKey` (`F`) to ignore `Player` layer (`45 m` range), and added temporary `DebugCrosshair` dot.
- Added 7 EditMode tests in `PigmentAndDripTests` (18/18 EditMode tests passing).
- Added `IPigmentTarget` interface (`ApplyPigment`, `ApplyWet`) implemented on `ColorBody` and `PigmentLayer`, and switched `GulalPouchProjectile` plus new water tools to use it.
- Extended `GameTuning` with Pichkari, WaterBalloon, and Well parameters.
- Added `PichkariTool` (`4 s` tank, held stream, continuous wetting and direct character hits).
- Added pooled rigidbody `WaterBalloonProjectile`, `WaterBalloonPool`, and `WaterBalloonTool` (`1.1 s` cooldown, `4` carried, line-of-sight `OverlapSphereNonAlloc` burst that can splash the thrower).
- Added `WellRefillZone` on `CentralWell` (`2 s` refill), `ToolType`, and `ToolController` (`1–4` keys, scroll wheel, gamepad bumpers); updated `RangBarseInput.inputactions` and `PlayerInputReader`; removed `DebugWetKey` from scene and scripts.
- Added pure C# `HitEvent`, `ScoreAward`, `CharacterScore`, `ScoreRules` (exact `Rules.md` scoring and `1.0 s` direct-hit cooldown), `JoyMeter` (float half-step, `0..100`), `Scoreboard`, temporary `ScoreDebugHud`, and 14 EditMode tests in `ScoreRulesTests` (32/32 passing).
- Added `BucketDumpTool` (`0.7 s` windup cancelled on tool switch, `6 s` cooldown, `OverlapBoxNonAlloc` volume below/front, gizmo box) and subtle decaying camera tilt on `OverTheShoulderCamera`, wired to `ToolController` slot 4 in `Courtyard.unity`.
- Baked `Courtyard_NavMesh.asset` (`PathComplete` Ground → North & West balconies via stairs) with `NavMeshBootstrap` (`[DefaultExecutionOrder(-500)]`), added `MatchPhase`/`MatchPhaseProvider`, `BotRole`, `BotState`, `BotPersonality` assets, and `BotBrain` state machine driving the exact same tool components as the player for `Cousin`, `Mira`, and `Uncle`.
- Upgraded `WellRefillZone` to support multiple simultaneous visitors and added zero-alloc active registry on `DripTelegraph` for `0.3 s` delayed bot evasion.
- Added `GameState`/`GameManager` (`Menu`, `Dust`, `Water`, `Festival`, `Photo`, `Results`) with clean rematch reset (all pools, `PigmentLayer` surfaces, `ColorBody` zones, tool ammo/windup, scoreboard/Joy meter, rain, cached spawn transforms).
- Added `SongDirector` enforcing `0–45 s` Dust, `45–135 s` Water, `135–180 s` Festival (early Festival at full Joy ≥ `105 s`, hard end `180 s`), `ColourRainController`, `ResetPool()` on all 5 pools, and `SetUnlockedTools(...)` on `ToolController`.
- Added `UITheme` (`Assets/_RangBarse/Data/UITheme.asset`), `Tools/hindi_sprites.html` (Baloo 2 transparent PNG exporter), and `Documentation/AssetCredits.md`.
- Built `1920×1080` `CanvasScaler` (`match=0.5`) Match HUD (`UISpriteFactory`, `SongRingView`, `ToolTrayView`, `BodyDiagramView`, `JoyDholView`, `AimRingView`, `HintPlateView`, `ScoreToastPool`, `BotNameplateManager`); removed `DebugCrosshair` and disabled `ScoreDebugHud` OnGUI output.
- Added `PhotoFinaleController`, `ResultsScreenView`, `HomeMenuView`, `SimpleOverlayPanel` (How to Play + Credits), `PauseMenuView` (Music & Effects sliders, restart confirm ≥ `20 s`), desktop-only `QuitConfirmView`, and `EmoteController` (`F` / gamepad North forgiveness emote).
- Packaged Windows 64-bit build to `Builds/Windows/RangBarse.exe` and `Builds/rang-barse.zip` (excluded from Git). Updated `README.md`.
- Dressed `Courtyard.unity` with warm haveli materials, 8 Synty visual-only prefabs (excluded from Git), `VisualArtFallback`, owned Indian Holi props (`MarigoldTorans`, `GulalBowls`, `StageDhol`), `ProceduralCharacterAnimator` (all 4 characters), and `Documentation/AssetSetup.md`.
- Added warm morning lighting, soft exponential fog, restrained URP `Bloom` + `ColorAdjustments` (`Courtyard_VolumeProfile.asset`), `AmbientGulalMotes`, 3-layer `AudioManager` (wired to Pause Music & Effects sliders, awaiting user-supplied audio clips), and `UIButtonSquash` on all 16 buttons.
- Added `GuidedFirstDrip` (pre-dusted `Cloth_02` with soft pulsing guide glow), `DripToastBridge` (explanatory drip/Festival toasts), and balanced `GameTuning.asset` from 5 simulated full matches.
- Optimized shadow/particle costs (`112` small beads/mounds shadows off, `shadowDistance=28`, rain `260`, motes `48`), added `Assets/WebGLTemplates/RangBarse16x9/index.html`, and configured WebGL Player Settings (`Gzip`, decompression fallback, `stripEngineCode`, `Medium` stripping).
- Completed P17 code cleanup (event unsubscribes, forbidden-term comments, unused field/using, ribbon constant, reused `StringBuilder`) and P18 documentation (`README.md`, `AssetCredits.md`, shipped-build alignment notes in `GameDesign.md` and `UIDesign.md`).

## Next

- All milestones **P01–P18** complete. Remaining manual steps: drop in user-supplied audio clips + Hindi PNG sprites, capture screenshots/GIF into `Documentation/Media/`, and re-run EditMode tests once the WebGL build finishes.

## Known Issues

- None yet.

## Hotfix (WebGL Build)

- Fixed `VisualArtFallback.cs` to verify art children have valid URP materials before hiding graybox renderers.
- Disabled 8 non-URP (`Standard` shader) Synty props under `HaveliArtDressing` in `Courtyard.unity` and re-enabled the 8 graybox renderers.
- Replaced all unprotected `Shader.Find` calls in 9 runtime scripts with serialized real URP material assets under `Assets/_RangBarse/Materials/` (plus `Tex_SoftDisc.png` for `Mat_DripTelegraph.mat`), and wired all 13 references in `Courtyard.unity`.
- Added `HomeSceneLoader.cs` in `MainMenu.unity` and reordered Build Settings (`MainMenu.unity` first, `Courtyard.unity` second).
- Locked WebGL settings in both `ProjectSettings/ProjectSettings.asset` and `Assets/Settings/Build Profiles/Web - Desktop - Release.asset`: WebGL2 (`OpenGLES3`) only, `webWasm2023 = false`, Gzip compression, Decompression Fallback on, `PROJECT:RangBarse16x9` template.
- Rebuilt clean WebGL player into `Builds/Web` (`0` errors, `12.5 MB`, `*.unityweb`) and packaged its contents into `Builds/rang-barse-final.zip` (excluded from Git).

## Visual Polish (WebGL UI Pass)

- Upgraded all 5 characters (`Player`, `Bot_Cousin`, `Bot_Mira`, `Bot_Uncle`, `TestDummy`) to friendly rounded figures built from own meshes (bigger head, skin face, dark eyes with catchlights, curved smile, hair cap, signature headband, long white kurta, rounded arms/hands, rounded trousers/shoes) with all 6 `ColorBody` paint zones preserved.
- Added shared URP Lit character materials (`Mat_Char_BandYou`, `Mat_Char_Eye`, `Mat_Char_EyeGlint`, `Mat_Char_Hair`, `Mat_Char_Shoes`, `Mat_Char_Skin`, `Mat_Char_Smile`).
- Enlarged HUD labels (64 bumped), solid cream plates (`0.96–0.97` alpha) with dark ink, crisp padlock icon on locked tools (`UISpriteFactory.GetKnotIcon`), larger `36×36` dark-ink crosshair ring (`AimRingView`), and bold one-line phase hints (`HintPlateView`, `1080×74`, `30 pt`).
- Polished Home screen with large `86 pt` title, `340×88` Play button, and solid-cream Controls panel.
- Tuned lighting: lowered `Mat_Graybox_Ground.mat` to warm sandstone, directional light `intensity=1.05` / `shadowStrength=0.60` / soft shadows, warm trilight ambient, and rebuilt `Courtyard_VolumeProfile.asset` (`ColorAdjustments` `postExposure=-0.35`, gentle `Bloom`).
- Rebuilt WebGL (`0` errors, WebGL2/Gzip/Decompression Fallback kept) and packaged `Builds/rang-barse-ui.zip` (leaving `rang-barse-final.zip` untouched; excluded from Git).

## UI Overhaul (v4)

- Fixed cursor lock fighting UI clicks: added `SetCursorLockAllowed(bool)` and `IsPointerOverGameObject()` / `timeScale <= 0` guards in `PlayerInputReader.cs`, wired from `PauseMenuView.cs`, `HomeMenuView.cs`, and `ResultsScreenView.cs`.
- Rebuilt `MainMenu.unity` as a standalone festive Home screen (`MainMenuController.cs`, no auto-load `HomeSceneLoader`): dark maroon panel, pink/yellow splashes, `"RANG BARSE"`, `"Bura na mano, Holi hai"`, one-sentence goal, big marigold pill `PLAY` and `HOW TO PLAY` buttons.
- Added 4-card How to Play panel (`Card_1_Dust`, `Card_2_Wet`, `Card_3_Drips`, `Card_4_Score`) with controls strip, `BACK`, and `PLAY`.
- Fixed `Courtyard.unity`: `EventSystem` with `InputSystemUIInputModule`, `GraphicRaycaster` on all 3 canvases, disabled `128` blocking decorative image raycasts, verified `0` hidden blocking `CanvasGroup`s, restyled solid dark maroon Pause panel + `16/16` marigold pill buttons with hover states + `2` interactable sliders.
- Rebuilt WebGL (`0` errors, `12.5 MB`) and packaged `Builds/rang-barse-v4.zip` (older zips preserved; excluded from Git).

## Menu Hotfix (v5)

- Fixed How to Play `BACK` and `PLAY` (plus Home `PLAY` and `HOW TO PLAY`) to solid un-sliced marigold fills with dark ink text, drawn strictly on top via `SetAsLastSibling()`.
- Removed big square `Splash_*` images and replaced them with small round soft dots (`Sprite_SoftDot.png`), turned off `raycastTarget` on all 21 decorative images and all texts.
- Added New Input System keyboard shortcuts in `MainMenuController.cs`: `Enter` = Play, `Escape` / `Backspace` = Back.
- Fixed dropped en-dash `"14 Switch"` to ASCII `"1-4 Switch"`.
- Verified `Home → How to Play → Back → How to Play` in batchmode, rebuilt WebGL (`0` errors), and packaged `Builds/rang-barse-v5.zip` (older zips preserved; excluded from Git).

## Stability & Phase 3 UI Pass (v6)

- Fixed WebGL match-end risk in `PhotoFinaleController.cs` (removed synchronous `Camera.Render()` inside `Update()`).
- Guarded `Drip.cs` segment loop with `Mathf.Max(0.01f, ...)` and added null guards on `dropHead`/`ribbon`.
- Updated `GameManager.RestartMatch()` to clear `ScoreToastPool` and guard `scoreHud.Scoreboard != null`.
- Added locked-tool toast (`"Unlocks in the next part"`) and `OnLockedToolAttempted` event in `ToolController.cs`.
- Updated match unlock timing in `SongDirector.cs`, `HintPlateView.cs`, `Rules.md`, `README.md`, and added `SongDirectorUnlockTests.cs` (`0–10 s` Dust/Pouch, `10–60 s` Water/+Stream/+Balloon, `60–180 s` Festival/+Bucket).
- Standardized both scenes to `CanvasScaler` `1280×720` (`match = 0.5`), solid cream Pause panel, solid marigold buttons (`≥ 220×60`, dark ink), decorative `raycastTarget = false`, wired `toastPool`, and verified 2 consecutive simulated matches (`Water=True, Festival=True, Photo=True, Results=True`).
- Enabled `FullWithStacktrace` exceptions (`webGLExceptionSupport = 3`), rebuilt WebGL (`0` errors, `14.19 MB`), and packaged `Builds/rang-barse-v6.zip` (older zips preserved; excluded from Git).

## Secret Colour War Architecture (`feature/secret-colour-war`)

### Done
- Branched `feature/secret-colour-war` from `main` (`3599004`) without modifying existing scenes or committing.
- Implemented modular Core, Tools, Color, AI, and UI systems (`20` new runtime scripts + `SecretColourWarTests.cs`) preserving Classic mode and zero forbidden terminology.
- Extended `GameManager` (`ActiveMode`) and `AudioManager` (optional Secret Colour War stingers).
- Verified compilation via Unity 6.7 bundled Roslyn (`csc.dll`): runtime `ExitCode: 0` (fixed `CS0170` in `MissionDirector.cs`), tests `ExitCode: 0`.
- Wrote full development report at `Documentation/SecretColourWar_Report.md`.

### Next
- Wire new Secret Colour War components into a `SecretColourWarSystems` root object in `Courtyard.unity` and add a mode selector toggle in `MainMenu.unity`.
- Author `WeaponDefinition` and `EquipmentDefinition` ScriptableObject assets under `Assets/_RangBarse/Data/`.
- Run EditMode Test Runner (including the 8 new `SecretColourWarTests`) and Play Mode verification inside the licensed Unity Editor.

### Known Issues
- Headless Unity batchmode exited with `198` (no headless license entitlement); runtime and test scripts are Roslyn-compiled with `0` errors but EditMode tests and Play Mode were not executed live yet.

## Third-Person Controller & Camera Upgrade (`feature/secret-colour-war`)

### Done
- Extended `RangBarseInput.inputactions` with `Sprint` (Shift), `Crouch` (Ctrl), `ShoulderSwap` (C), `Aim` (RMB), `Reload` (R), `Interact` (E), `Emote` (F), `QuickEquip` (Q), and `Inventory` (Tab) while keeping all existing bindings intact.
- Upgraded `PlayerInputReader.cs` with all new bindings, strict Pause/UI/pointer-over-UI firing guards, and `ClearQueuedInputs()` recovery.
- Updated `GameTuning.cs` and live `GameTuning.asset` with sprint/crouch/aim speed multipliers, crouch collider height, FOV zoom/sprint response, shoulder offsets, and transition sharpness.
- Upgraded `ThirdPersonMotor.cs` (already attached to `Player` in `Courtyard.unity`) with walk/sprint/crouch + overhead clearance check, jump/land events, strafing, aim-facing turning, and `OnJumped`/`OnLanded`/`OnCrouchChanged`/`OnSprintChanged`/`OnAimChanged`.
- Upgraded `OverTheShoulderCamera.cs` (already attached to `Main Camera` in `Courtyard.unity`) with smooth shoulder swap, aim zoom, sprint FOV pullback, crouch height drop, adjustable sensitivity multipliers, recoil/impulse kick, and dual SphereCast wall-obstruction prevention.
- Upgraded `ProceduralCharacterAnimator.cs` with poses for Idle, Walk, Run, Sprint, Crouch, Jump, Aim, Shoot, Throw, Reload, Refill, Equip, Interact, and Celebrate (zero broken Animator references).
- Upgraded `AimRingView.cs` with dynamic reticle tightening/spread, target highlight tint, and hit-marker flash; wired `EmoteController.cs` to read `PlayerInputReader.ConsumeEmotePressed()` with fallback.
- Added `Assets/_RangBarse/Tests/ThirdPersonControllerTests.cs` and verified runtime + test compilation (`0` errors) via Unity 6.7 bundled Roslyn `csc.dll`.

### Known Issues
- Unity headless license entitlement is unavailable (`ExitCode: 198`); live Play Mode and EditMode Test Runner execution must be verified inside the Unity Editor.

## Modular 10-Weapon Water-Weapon System (`feature/secret-colour-war`)

### Done
- Added `WaterWeaponType.cs` (`WaterWeaponType`, `WeaponFireMode`) and extended `WeaponDefinition.cs` with full resource, pressure, battery, pump, charge, high-output, multi-stream, movement modifier, arc launch, splash, and recoil tuning.
- Added pure C# `WeaponResourceState.cs` managing water, pressure, battery, batch count, cooldown, pump readiness, manual charge, high-output timer, refill, and rematch reset.
- Added `WaterWeaponBehavior.cs` executing all 10 distinct mechanics (raycast streams, multi-stream novelty ring, charge-release brass shot, automatic electric pulse + high-output, pooled physics balloons, rapid bunch deploy, charged slingshot arc, AI `FireAtPoint` compatibility, `IPigmentTarget` / `ColorBody` / `PigmentLayer` impact integration, SFX/VFX/animation/HUD hooks).
- Added `WeaponVisualRig.cs` (recognizable primitive fallback geometry for all 10 weapons using real serialized URP materials; zero `Shader.Find`), `TrajectoryPreviewLine.cs` (reusable arc preview), and `WeaponInventorySelector.cs` (10-slot hotbar, mouse wheel, quick equip).
- Created all 10 `WeaponDefinition` `.asset` files under `Assets/_RangBarse/Data/Weapons/` (`01_SyringePichkari` through `10_WaterBalloonSlingshot`).
- Added `WaterWeaponTests.cs` (`8` NUnit EditMode tests) and verified runtime + test compilation (`ExitCode: 0`) via Unity 6.7 bundled Roslyn `csc.dll`.

### Known Issues
- Scene Inspector wiring of `WaterWeaponBehavior` / `WeaponInventorySelector` / `WeaponVisualRig` / `TrajectoryPreviewLine` to `Player` and live EditMode Test Runner execution remain to be run inside Unity Editor (`ExitCode: 198` headless license limit).

## Holi Colour Weapons 11–26 (`feature/secret-colour-war`)

### Done
- Added `ColourWeaponType.cs` (`ColourWeaponType`, `ColourDeliveryMode`) and `ColourWeaponDefinition.cs` (`ScriptableObject`) covering all 16 Holi colour weapons (items 11–26).
- Added `SmokeVisibilityVolume.cs` (zero-alloc active registry for segment-sphere AI sightline occlusion), wired directly into `AIStealthBrain.IsInsideTargetSightCone()`.
- Added `ReusableGulalBall.cs` (physics bouncing, pigment-applying, collectible/reusable ball), `ColourWeaponEffects.cs` (pooled smoke clouds, puff bursts, zero-alloc cone/radius `OverlapSphereNonAlloc` pigment application), `ColourWeaponVisualRig.cs` (distinct primitive URP geometry at `RightHand` with scale compensation), and `ColourWeaponController.cs` (executes all 16 unique delivery mechanics, refill/fill progress, pressure/charge rules, UV bonuses, and rematch reset).
- Added `ColourWeaponBootstrap.cs` (auto-attaches and wires all 16 items onto `Player` in `Courtyard` with `[` / `]` cycling so it never conflicts with Weapons 1–10 on `Q` / scroll; zero reflection, zero `Shader.Find`).
- Added `ColourWeaponsTests.cs` (`5` NUnit EditMode tests covering smoke occlusion, cylinder pressure/capacity, balloon filler progress, UV bonus, and all 16 delivery modes + reset).
- Verified compilation via Unity 6.7 bundled Roslyn `csc.dll`: `RuntimeCompileExit: 0`, `TestsCompileExit: 0` (`0` errors, `0` warnings).

### Known Issues
- Live EditMode Test Runner execution and Play Mode visual tuning remain to be run inside Unity Editor (`ExitCode: 198` headless license limit).

## Wearable Holi Equipment 27–33 (`feature/secret-colour-war`)

### Done
- Added `WearableItemType.cs` (`WearableItemType`, `WearableSlot`) and `WearableItemDefinition.cs` (`ScriptableObject`) covering all 7 wearable/interactive festival items (27–33).
- Added `WearableAttachmentRig.cs` building distinct visible URP primitive attachments on `Player/RoundedFigure/Head` (face paint, wig, mask, hat/cap, goggles) and `RightHand` (magic water tablet, party blowout/whistle) with scale compensation and zero `Shader.Find`.
- Added `WearableEquipmentController.cs` (slot management, equip/unequip animations, style bonuses + complete look bonus, water-tablet colour mixing, realistic disguise detection floor, whistle sound propagation + bot reactions, goggles splatter/fog mitigation, `PlayerPrefs` persistence, rematch reset).
- Added `WearableEquipmentBootstrap.cs` auto-wiring all 7 items onto `Player` in `Courtyard` (`G` = cycle/equip, `H` = unequip, `V` = trigger whistle).
- Hooked `AIStealthBrain.cs` to respect `GetEffectiveAiSightRange()` so disguises never grant permanent invisibility.
- Added `WearableEquipmentTests.cs` (`5` NUnit EditMode tests) and verified compilation via Unity 6.7 bundled Roslyn `csc.dll`: `RuntimeCompileExit: 0`, `TestsCompileExit: 0` (`0` errors, `0` warnings).

## Secret Colour War Full Loop (`feature/secret-colour-war`)

### Done
- Added `FestivalParticipantRoster.cs` (identity, display name, outfit colour, personality, and awareness state for You, Cousin, Mira, Uncle).
- Added `SafeZoneBoundaryVisual.cs` (soft URP ground boundary rings reflecting active vs lockdown state).
- Added `SaboteurProp.cs` (interactable Thandai Cup prop for **The Saboteur** mission card — coat via `E`, trigger trap when target approaches).
- Added `SecretWarHud.cs` (top-left cream/ink/magenta Mission Card showing target, weapon rule, confirmed tags, safe-zone status, invalid-hit feedback, and Victory/Defeat rematch banner).
- Added `SecretWarBootstrap.cs` (auto-wires all Secret Colour War systems in `Courtyard`: `M` starts a Secret Colour War match, `F9` retries/rematches, `E` coats the saboteur prop; Classic mode preserved untouched).
- Added `SecretWarLoopTests.cs` (`4` deterministic NUnit EditMode tests covering saboteur prop, invalid-hit rejection, victory/defeat + rematch, and time-limit tag leader).
- Verified compilation via Unity 6.7 bundled Roslyn `csc.dll`: `RuntimeCompileExit: 0`, `TestsCompileExit: 0` (`0` errors, `0` warnings).

## Advanced AI & Dynamic Festival Events (`feature/secret-colour-war`)

### Done
- Added `AIDifficulty.cs` (`Easy`, `Normal`, `Hard` profiles scaling reaction time, aim error, detection range, and aggression).
- Added `AIArchetypeState.cs` (`ExpandedAIState` with all 13 states + `AIArchetype` with all 6 distinct personalities).
- Added `AIStateController.cs` (realistic non-omniscient state machine handling noise investigation, safe-zone lockdown retreat, hiding, refilling, opportunism, recovery, and marked-out halt).
- Added `FestivalEventType.cs` and `FestivalEventDirector.cs` orchestrating **Bounty Alert**, **Double Agent** (survival victory at final 3), **Safe Zone Lockdown**, **Weapon Swap**, and **The Purge** (final-4 free-for-all + testable `HasCleanForeheadOrBack(ColorBody)` cleanliness threshold), clamping every event duration to remaining match time and preventing contradictory simultaneous events, with `AudioManager`/`UIManager` cues.
- Added `AdvancedAIAndEventsTests.cs` (`6` deterministic NUnit EditMode tests) and verified compilation via Unity 6.7 bundled Roslyn `csc.dll`: `RuntimeCompileExit: 0`, `TestsCompileExit: 0` (`0` errors, `0` warnings).

## Festival-Tactical UI Redesign (`feature/secret-colour-war`)

### Done
- Added `"Unity.TextMeshPro"` reference in `Assets/_RangBarse/Scripts/RangBarse.asmdef` and imported official TMP Essential Resources (`Assets/TextMesh Pro/` + `.meta` files) plus Play Mode-safe `TMPEssentialsAutoImporter.cs`.
- Created Midnight Holi Tactical UI suite (`FestivalUIPalette`, `UISettingsStore`, `FestivalUIBuilder`, `EquipmentCatalog`, `FestivalOverlayViews`, `InventoryLoadoutView`, `MissionIntroCardView`, `FestivalMainMenuView`, `FestivalGameplayHud`, `FestivalPauseMenuView`, `FestivalResultsView`, `FestivalTooltipView`, `FestivalUIBootstrap`).
- Catalogued all 33 equipment items across all 7 categories (Water, Balloon, Gulal, Smoke & Fog, Paint & Foam, Wearables, Utility) with live equip wiring and `PlayerPrefs` persistence.
- Replaced missing-in-TTF Unicode symbols with geometric uGUI shape icons and clean ASCII labels (`GlyphCheck: CLEAN`), guarded TMP outline calls, and disabled overlapping legacy Courtyard HUD/Pause/Results overlays while preserving `PhotoFinaleController`.
- Connected `UISettingsStore` live to `OverTheShoulderCamera` (mouse/gamepad sensitivity), `AudioManager` (Music/Effects volume), `AudioListener.volume` (Master volume), and `CanvasScaler` (accessible UI Scale).
- Verified Roslyn compile (`RuntimeExit: 0`, `EditorExit: 0`, `TestsExit: 0`, 0 errors, 0 warnings) and user passed Play Mode testing (`Pass, commit`).

### Next
- Optionally capture competition screenshots/GIFs at `1280×720`, `1920×1080`, and `2560×1440` and import custom licensed music/Hindi PNG sprites when ready.

### Known Issues
- None reported after user Pass.

## Adaptive Festival Audio & Pooled VFX (`feature/secret-colour-war`)

### Done
- Added `MusicIntensityState.cs`, `ProceduralFestivalAudioLibrary.cs` (100% original royalty-free 116 BPM procedural 5-layer festival stems + all 15 SFX synthesized via `AudioClip.Create`), and extended `AudioManager.cs` (preserving all existing clip slots while adding adaptive intensity crossfading, pause ducking, and rematch reset).
- Added `FestivalVfxType.cs` and `FestivalVfxPool.cs` (20 pooled capped particle emitters covering all 10 VFX types, comfort-safe alpha, zero `Shader.Find`, `ReducedScreenEffects` support, and clean rematch reset).
- Added `FestivalAudioVfxBridge.cs` wiring menu clicks, footsteps, weapon firing/impact/switch/refill, camera recoil impulses, hit markers, mission/bounty/purge stingers, victory/defeat fanfare, and rematch resets across both scenes.
- Wired `ColourWeaponController.cs` (items 11–26 matching VFX + SFX; cleared `CS0414`) and `WaterWeaponBehavior.cs` (`PlayRefill()`).
- Verified Roslyn compile (`RuntimeExit: 0`, `TestsExit: 0`, 0 errors, 0 warnings), forbidden-term scan clean, and user passed Play Mode testing (`Pass, commit`).

### Next
- Optionally replace any procedural stem/SFX slot with recorded acoustic clips in `AudioManager` Inspector.

### Known Issues
- None reported after user Pass.

## Complete Game Experience, Modes, Progression & Photo/Colour Polish (`feature/secret-colour-war`)

### Done
- Extended `GameModeType.cs` (`ColourChallenges`, `Tutorial`, `EquipmentTestRange`) and added `ProgressionStore.cs` (WebGL-safe `PlayerPrefs` JSON save with corruption recovery, stats, achievements, cosmetics, weapon mastery, personal bests; essential weapons never locked).
- Added `ColourChallengeType.cs` + `ColourChallengeDirector.cs` (5 replayable trials: Balloon Accuracy, Gulal Painting, Timed Target Tagging, Colour-Drip Chain, Stealth Courtyard with win/lose/timeout).
- Added `InteractiveTutorialDirector.cs` (9 guided steps with live detection + `N` advance safeguard), `EquipmentTestRangeController.cs` (all 33 items testable with instant `R` refill), and `GameExperienceFlowController.cs` (anti-soft-lock match lifecycle).
- Added `ModeSelectionView.cs`, `ExperienceBannerView.cs`, and `ExperienceAndSaveTests.cs` (`5` EditMode tests).
- Fixed multi-mode clarity across `ModeSelectionView` and `FestivalGameplayHud`, isolated `SongDirector` to Classic mode, switched neutral fallback URP materials in bootstraps + added `X` pigment colour cycling (`Magenta / Yellow / Blue / Green`), and fixed `PhotoFinaleController` + `FestivalResultsView` so every mode renders a real URP snapshot into the Photo Finale frame.
- Verified Roslyn compile (`RuntimeExit: 0`, `TestsExit: 0`, 0 errors, 0 warnings), forbidden-term scan clean, and user passed Play Mode testing (`pass commit`).

### Next
- All core systems, UI, adaptive audio/VFX, modes, progression, tutorial, and test range are complete and pushed on `feature/secret-colour-war`.

### Known Issues
- None reported after user Pass.


## Holi Battlegrounds Redesign (People Colouring People, 12 Competitors)

### Done
- Created recoverable working-tree backup (`working_tree.diff` + 10 untracked files) in scratch `pre_redesign_backup` prior to edits (`git stash create` blocked by `.git/index.lock` sandbox permission).
- Added Colour Saturation Core (`ColorHitCategory.cs` + `WeaponSaturationTable`, `ColorCoverageRenderer.cs`, `ColorSaturationController.cs`, `ColorEliminationController.cs`, `ColorHitResolver.cs`) with distinct per-weapon saturation profiles, temporary Snow Foam fade, zero-saturation smoke screens, strict water-on-face blocking, cooldown/self-hit filtering, and joyful colourful elimination (no blood, no health/death/kill/damage terminology).
- Added authoritative `CombatInputRouter.cs` unifying `ToolController`, `WaterWeaponBehavior`, `ColourWeaponController`, and `WeaponInventorySelector` so only one offensive item reads fire input at a time.
- Routed character hits from `WaterWeaponBehavior`, `ColourWeaponController`/`ColourWeaponEffects`, `GulalPouchProjectile`, `WaterBalloonProjectile`, `BucketDumpTool`, and `PichkariTool` through `ColorHitResolver` (no environmental surface scoring).
- Added `HoliBattlegroundsBootstrap.cs` retiring active cloth/drip/environmental objects (`HangingCloths`, `BalconyLipPigments`, `DripSystem`, `DripPool`, `DripTelegraphPool`, `DripGroundAnchors`, `GuidedFirstDrip`, `DripToastBridge`, `PigmentLayer`), cloning 8 extra AI bots so total competitors = `12` (`1` human + `11` AI), wiring `ColorHitResolver` + `CombatInputRouter`, and tracking eliminations & match victory.
- Updated `BotBrain.cs` (`ConfigureBattleTargets`, retired cloth-dusting behaviour in `UpdateMira`, skip eliminated targets), `FestivalGameplayHud.cs` (live `ALIVE X/12`, `SATURATION X/100`, elimination & face-water notifications), `FestivalResultsView.cs` (`ResetBattle()` on rematch), `FestivalUIBootstrap.cs` (`OnBattleEnded`), `ModeSelectionView.cs`, `FestivalMainMenuView.cs`, `FestivalOverlayViews.cs`, `HintPlateView.cs`, `ColourChallengeDirector.cs`, and `InteractiveTutorialDirector.cs`.
- Added `Assets/_RangBarse/Tests/HoliBattlegroundsTests.cs` (`5` EditMode tests).
- Verified runtime compilation via Unity 6.7 Roslyn `csc.dll`: `RUNTIME_COMPILE_EXIT=0` (`0` errors, `0` warnings).

### Next
- Open Unity Editor (`6000.7.0f1`), verify Console & `Window → General → Test Runner → EditMode → Run All` (including `HoliBattlegroundsTests`), and enter Play Mode to test all 12 competitors, combat routing, weapon saturation/foam/smoke/face-water rules, and colourful eliminations.
- Author optional URP Shader Graph mask texture support for even finer per-splatter coverage on character meshes if desired.

### Known Issues
- Unity Editor Play Mode and EditMode Test Runner execution could not be run headlessly in this environment (`ExitCode: 198` / active Editor lock).


## Humanoid Character Technical-Art & Multi-Pigment Pipeline

### Done
- Audited local Synty packs (`PolygonCity` 18, `PolygonAdventure` 15, `PolygonKnights` 40, `PolygonPrototype` 16, `PolygonStarter` 6), animation clips (`0` `.anim`), and DCC tools (none installed). Declined forcing low-poly flat-shaded Synty prefabs as 75% realistic.
- Authored `Assets/_RangBarse/Shaders/HoliCharacterCoverage.shader` (URP ForwardLit/ShadowCaster/DepthOnly): preserves `_BaseMap` albedo, `_BumpMap` normal folds, and fabric detail while blending up to 4 simultaneous object-space pigment splats (`_SplatCenter0..3`, `_SplatRadii`, `_PigmentColor0..3`) that deform with character animation, plus temporary `_FoamAmount` Snow Foam fading.
- Upgraded `ColorCoverageRenderer.cs` (`ApplyCoverageAtLocalPoint`, `ActiveSplatCount`) to drive multi-pigment object-space splats on both `SkinnedMeshRenderer` and 6-zone `ColorBody` renderers; wired `ColorHitResolver.cs` to pass exact local impact points.
- Created `CharacterVisualProfile.cs` + `CompetitorVisualRoster.cs` (`1` player + `11` visually distinct AI opponents with varied outfits, hair, accessories, footwear, silhouette scale, movement style, and combat personality) and wired into `HoliBattlegroundsBootstrap.cs`.
- Created `HumanoidAnimationBridge.cs` covering all 18 states (`Idle`, `Walk`, `Jog`, `Sprint`, `Strafe`, `Crouch`, `Jump`, `Land`, `Aim`, `Shoot`, `Throw`, `Reload`, `Refill`, `Equip`, `HitReaction`, `Dodge`, `Celebrate`, `Elimination`), smooth damped parameters, foot-slide-safe playback speed matching, `RightHand` weapon socket alignment, and automatic fallback to `ProceduralCharacterAnimator`.
- Created `Assets/_RangBarse/Editor/HoliCharacterImporterWindow.cs` (`Rang Barse → Art → Character Rig & Coverage Importer`) to validate Humanoid avatars/sockets/shaders, upgrade materials to `RangBarse/HoliCharacterCoverage` preserving albedo/normal maps, and attach gameplay components.
- Added 3 EditMode tests to `HoliBattlegroundsTests.cs` (`CompetitorVisualRoster_Defines12UniqueCompetitors`, `ColorCoverageRenderer_AccumulatesMultiplePigmentSplatsAndResets`, `HumanoidAnimationBridge_TriggersStatesSafelyWithoutAnimator`).
- Verified Roslyn compilation: `RUNTIME_EXIT=0`, `EDITOR_EXIT=0`, `TESTS_EXIT=0` (`0` errors, `0` warnings). Forbidden-term scan clean (`0` hits).

### Next
- Import licensed 75%-realistic humanoid FBX models (e.g. Mixamo, Ready Player Me, CC4, or Asset Store packs) and humanoid `.anim` clips into `Assets/ThirdParty/`.
- Run `Rang Barse → Art → Character Rig & Coverage Importer` on each imported character to validate Humanoid rigs, upgrade materials to `RangBarse/HoliCharacterCoverage`, and bind the `AnimatorController`.

### Known Issues
- Current characters in `Courtyard.unity` remain the existing rounded kurta meshes until external semi-realistic humanoid FBX assets and motion-capture clips are imported (procedural primitives are **not** claimed equivalent to detailed human models).
- Unity Editor live Shader compilation, Play Mode visual inspection (front/side/rear views), and EditMode Test Runner execution remain pending in the interactive Unity Editor.


## Intelligent 11-AI Colour Combat & Final Rang Duel (`main`)

### Done
- Added `BattleAIPersonality.cs` defining all 11 distinct AI personalities (`AggressiveSprayer`, `BalloonSniper`, `GulalSpecialist`, `StealthHunter`, `DefensiveCompetitor`, `FastFlanker`, `SmokeTactician`, `WaterGunSpecialist`, `OpportunisticHunter`, `BalancedCompetitor`, `EliteFinalChallenger`), `BattleAIState`, `AIWeaponChoice`, and fair `Easy`/`Normal`/`Hard` difficulty scaling (generous reaction windows, aim error, zero instant-hits).
- Added `HoliBattleAI.cs` (NavMesh-driven fair combat controller replacing legacy `BotBrain` on all 11 opponents): valid distance/cone + `Physics.Linecast` wall LOS + `SmokeVisibilityVolume` occlusion, equal AI-vs-AI & AI-vs-player target scoring (no player-only bias), real weapon resources & cooldowns, cover selection, dodging, well refilling, weapon switching, hit reactions, retreat, torso-aiming (no water on face), smoke deployment, and complete halt upon elimination at `100` saturation. Never paints cloths.
- Added `FinalRangDuelController.cs` triggering **FINAL RANG DUEL** when exactly `2` active competitors remain: escalates `AudioManager` to `MusicIntensityState.FinalDuel`, fires HUD banner/countdown, boosts AI aggression (zero extra saturation resistance), and ends on elimination or timer expiry (lowest saturation wins).
- Wired all 11 personalities, `HoliBattleAI`, `FinalRangDuelController`, and `ArenaCoverPoints` into `HoliBattlegroundsBootstrap.cs`, disabled `HoliBattleAI` inside `ColorEliminationController.cs` on elimination, and added live **FINAL RANG DUEL** banner & timer readout in `FestivalGameplayHud.cs`.
- Added `Assets/_RangBarse/Tests/HoliBattleAITests.cs` (`4` EditMode tests).
- Verified Roslyn compilation: `RUNTIME_EXIT=0` (`0` errors, `0` warnings). Forbidden-term scan clean (`0` hits).

### Next
- Re-run `Window → General → Test Runner → EditMode → Run All` (now `96` tests total) and playtest a full 12-competitor match through to **FINAL RANG DUEL** inside Unity Editor (`6000.7.0f1`).


## 18-State AnimatorController Builder & Temporary Synty Humanoid Rigs (`main`)

### Done
- Verified workspace asset audit: `Assets/ThirdParty/` does not exist, `0` non-Synty FBX/GLB/OBJ/anim files, all `6` motion GUIDs in `PolygonAdventure/Models/Characters/Character.controller` are missing, and no Blender/DCC tool is installed.
- Built `Assets/_RangBarse/Editor/HoliAnimatorControllerBuilder.cs` (`Rang Barse → Art → Build 18-State Humanoid AnimatorController`) generating `Assets/_RangBarse/Data/HoliHumanoid.controller` with all `18` states (`Idle`, `Walk`, `Jog`, `Sprint`, `Strafe`, `Crouch`, `Jump`, `Land`, `Aim`, `Shoot`, `Throw`, `Reload`, `Refill`, `Equip`, `HitReaction`, `Dodge`, `Celebrate`, `Elimination`) and exact parameters matching `HumanoidAnimationBridge.cs`.
- Built `Assets/_RangBarse/Scripts/Player/SimpleHumanoidBoneMotion.cs` to relax arms from T-pose and drive smooth idle/walk/run/crouch/aim/celebration bone motion until real Mixamo / Asset Store `.anim` clips are dropped into `HoliHumanoid.controller` (automatically yields once clips exist).
- Built `Assets/_RangBarse/Editor/HoliSyntyRigWiring.cs` (`[InitializeOnLoad]` + menus `Apply Temporary Synty Rigs to Open Scene` / `Revert to Fallback Rounded Rigs`) wiring all `12` distinct local Synty Humanoid prefabs (`PolygonCity` 8, `PolygonStarter` 2, `PolygonAdventure` 2) with distinct palette atlases upgraded to `RangBarse/HoliCharacterCoverage` (zero pink shaders, zero Synty files committed, safe fallback to `RoundedFigure`).
- Added minimal clean hooks: `ColorEliminationController.SetVisualRoot(...)`, `ColorCoverageRenderer.RefreshSkinnedMeshes()`, and `HoliBattlegroundsBootstrap.ExternalRigSwapHandler` (plus immediate detachment of cloned `SyntyHumanoidVisual` before spawning unique AI rigs).

### Next
- In Unity Editor (`6000.7.0f1`), run **`Rang Barse → Art → Build 18-State Humanoid AnimatorController`**, then enter **Play Mode** in `Courtyard.unity` to inspect all 12 rigged Synty Humanoids shaded with `HoliCharacterCoverage`.
- Replace temporary low-poly Synty rigs with licensed 75%-realistic semi-realistic humanoid FBXs + Mixamo/Asset Store `.anim` clips inside `Assets/ThirdParty/` when ready.

### Known Issues
- Temporary Synty rigs are low-poly flat-shaded style (not 75% realistic) and have `0` `.anim` clips on disk until external animation packs are imported; `SimpleHumanoidBoneMotion` provides clean arms-down stride/aim/celebration motion in the interim.


## 100m x 100m Indian Holi Festival Neighbourhood (`main`)

### Done
- Added `Assets/_RangBarse/Scripts/Core/HoliArenaLayout.cs` defining the interconnected `100m x 100m` arena layout across all `10` named districts (`Main Holi Festival Square`, `Indian Residential Streets`, `Colour Bazaar`, `Haveli Complex`, `Rooftop Routes`, `Festival Performance Stage`, `Water Refill Stations`, `Garden Area`, `Food Street`, `Narrow Tactical Alleys`), `12` well-separated spawns, `24` tactical cover points, and `4` water refill stations.
- Added `Assets/_RangBarse/Editor/HoliNeighbourhoodTextures.cs` generating crisp new decorative PNG textures in `Assets/_RangBarse/Materials/` (`Tex_HoliSandstonePlaza.png`, `Tex_HoliStreetCobble.png`, `Tex_HoliGardenGrass.png`, `Tex_HoliTerracottaRoof.png`, `Tex_HoliRangoli.png`, `Tex_HoliToranBanner.png`) without touching any existing dirty materials.
- Added `Assets/_RangBarse/Editor/HoliNeighbourhoodBuilder.cs` (`Rang Barse → Art → Build 100m Holi Festival Neighbourhood` and `Restore Legacy Courtyard`): hides legacy `Graybox_Courtyard`/cloth-drip props, assembles `114` verified local Synty prefabs (buildings, shops, stalls, doors, windows, stairs, rooftop decks, trees, bushes, flowers, planters, benches, umbrellas, carts, barrels, baskets, pots, braziers, lamps, wells — zero primitive cube buildings, zero Synty files committed), upgrades all spawned materials to **URP Lit** with original albedo/normal maps + **GPU Instancing** + `StaticEditorFlags.BatchingStatic | ContributeGI` + `LODGroup` distance culling, adds purely decorative rangoli decals, toran banners, dhol stage drums, and pooled ambient gulal/petal particles, configures golden-hour daylight + soft shadows + `ReflectionProbe` + `LightProbeGroup` + restrained Bloom on `Courtyard_VolumeProfile.asset`, and bakes `Courtyard_100m_NavMesh.asset`.
- Updated `HoliBattlegroundsBootstrap.cs` and `HoliBattleAI.cs` so when `HoliNeighbourhood_100m` is active, competitors use all `12` spawns, `24` cover points, nearest-of-`4` refill stations, and wider `36m` patrol radius.
- Added `Assets/_RangBarse/Tests/HoliArenaLayoutTests.cs` (`4` EditMode tests).
- Verified Roslyn compilation: `RUNTIME_EXIT=0`, `EDITOR_EXIT=0` (`0` errors, `0` warnings — fixed 3 Unity 6.7 `CS0618` deprecation warnings on `OccluderStatic`/`OccludeeStatic`), `TESTS_EXIT=0` (`0` errors, `0` warnings), prefab audit `114/114` found, forbidden-term scan `0` hits.

### Next
- In Unity Editor (`6000.7.0f1`), run `Window → General → Test Runner → EditMode → Run All` (now `100` tests total) if not yet re-run since adding `HoliArenaLayoutTests`.

### Known Issues
- Local `Assets/SyntyStudios/` packs are stylized low-poly rather than 75%-realistic photogrammetry; no non-Synty Indian architecture packs are installed locally.

## Rooftop Stairs, Humanoid Pose/Grounding, Face Features & AI NavMesh Polish (`main`)

### Done
- Rebuilt `BuildRooftopRoutes` / `BuildElevatedTerrace` in `HoliNeighbourhoodBuilder.cs` with full-height continuous `14`-step sandstone staircases (`Y = 0..4.2m`), solid under-step bases, terracotta nosing lips, sloped side parapet handrails with coping caps, corner newel posts, smooth flush `NavRamp` colliders, `4` grounded terrace masonry pillars, rear pavilion wall, grounded skybridge columns/parapets, unblocked stair entries, and shifted NW alley props clear of `Rooftop_West`.
- Rewrote `SimpleHumanoidBoneMotion.cs` using rig-independent character-root-space `Quaternion.FromToRotation` / `Quaternion.AngleAxis` (fixes Synty right arm pointing straight up and `90°`-swapped leg bone axes) plus bind-pose restore and ankle-to-ground clamping.
- Added `SyntyFaceFeatures.cs` mounted cleanly on Synty `Eyes`/`Head` sockets (glossy sclera, iris, pupil, specular catchlight glints, upper lash lines, sculpted eyebrows, curved smile, rosy cheek blush, signature Holi gulal cheek streaks, optional tilak/bindi, natural blinking, and aiming/celebration expressions; zero colliders).
- Updated `HoliSyntyRigWiring.cs` (removed early-return skip on existing `SyntyHumanoidVisual`, recursively hides `Visor_Visual`/`KurtaShells`/`HeadBand`/`ID_Headband`/`RoundedFigure`, snaps bounds flush to `Y = 0`, sets `agent.baseOffset = 0f` & `CharacterController.center`, rebinds `WeaponVisualRig`/`ColourWeaponVisualRig`/`WearableAttachmentRig`, and configures `SyntyFaceFeatures`).
- Updated `WeaponVisualRig.cs`, `ColourWeaponVisualRig.cs`, and `WearableAttachmentRig.cs` with `RebindMount`/`RebindMounts` and clamped `lossyScale` compensation.
- Updated `HoliBattlegroundsBootstrap.cs` (runtime `HideLegacyShellsRuntime`, keeps cloned `Visor_Visual`/`KurtaShells` hidden, logs active AI & on-NavMesh count) and `HoliBattleAI.cs` (automatic `NavMesh.SamplePosition` + `agent.Warp` recovery, wider `12m` destination sampling, and `60%` central Festival Square patrol bias).
- Verified Roslyn compilation: `RUNTIME_EXIT=0`, `EDITOR_EXIT=0` (`0` errors, `0` warnings), `TESTS_EXIT=0` (`0` errors, `0` warnings). User verified in Play Mode (`PASS. commit`).

## Environment Integration & Git Safety Audit (`main`)

### Done
- Audited `Courtyard.unity`: confirmed `HoliNeighbourhood_100m` is integrated with all `10` districts (`00_Ground_And_Streets` through `12_Ambient_Gulal_Petals`), `Rooftop_East`/`Rooftop_West`/`Rooftop_Bridge`, all `4` refill stations (new `CentralWell` active, legacy `CentralWell` inactive), `ReflectionProbe_Neighbourhood`, `LightProbeGroup_Neighbourhood`, `Courtyard_100m_NavMesh.asset` wired on `NavMeshBootstrap`, and all `6` legacy graybox/cloth-drip roots disabled (`Graybox_Courtyard`, `HaveliArtDressing`, `FestivalProps`, `BalconyLipPigments`, `DripSystem`, `DripGroundAnchors`).
- Verified `63/63` unique script GUIDs in `Courtyard.unity` resolve (`0` missing scripts) and `43/43` `Mat_NB_*.mat` materials use `Universal Render Pipeline/Lit` (`0` missing BaseMap GUIDs, `0` pink shaders).
- Separated `Assets/_RangBarse/Materials/Neighbourhood/`: committed only the `11` self-contained URP materials (`Tex_Holi*` textures or color-only, `0` Synty references) + `Neighbourhood.meta`; preserved the `32` Synty-textured `Mat_NB_*.mat` materials and mixed `Courtyard.unity` locally without deleting, resetting, or force-adding third-party assets.

### Known Issues
- `Courtyard.unity` contains mixed pre-existing changes + local Synty prefab references (`+79,201 / -28,171` lines) and `Visor_Visual` (`1x`) / `KurtaShells` (`2x`) remain saved active inside the scene file (automatically hidden at runtime/Play Mode by `HoliBattlegroundsBootstrap.HideLegacyShellsRuntime` and `HoliSyntyRigWiring.HideLegacyPlaceholders`).
- Local `Assets/SyntyStudios/` remains stylized low-poly rather than 75% photogrammetry.

## PBR Normal Maps, Combat/Input/Refill Repair & Play Mode Pass (`main`)

### Done
- **PBR Normal-Map Pipeline:** Added Sobel tangent-space normal-map generation in `HoliNeighbourhoodTextures.cs` (`Tex_HoliSandstonePlaza_N.png`, `Tex_HoliStreetCobble_N.png`, `Tex_HoliGardenGrass_N.png`, `Tex_HoliTerracottaRoof_N.png`) and auto-wired `_BumpMap`/`_BumpScale`/`_NORMALMAP` in `HoliNeighbourhoodBuilder.cs` (`Rang Barse → Art → Upgrade Neighbourhood Normal Maps`).
- **Input, Camera & Cursor Lock:** Added `Shift`/`C`/`LeftCtrl` and `Mouse.current.delta` fallbacks in `PlayerInputReader.cs`, restricted UI click blocking to interactive `Selectable`/`ScrollRect` controls, added fail-safe `LMB` cursor lock/fire queueing, allowed `Shift` sprint in any move direction in `ThirdPersonMotor.cs`, excluded player self-colliders in `OverTheShoulderCamera.cs`, and enabled cursor lock in `FestivalUIBootstrap.cs`.
- **Water & Colour Weapon Shooting Fix:**
  - `WaterWeaponBehavior.cs`: auto-wires null scene references, auto-primes `RequiresPumpBeforeShot` weapons when water/pressure remain, uses a `0.22m` self-excluding `SphereCastAll` (still blocked by walls), displays an active URP Unlit coloured `LineRenderer` stream (`0.14m -> 0.08m`, `0.20s` hold) with muzzle/impact puffs, adds direct `R` well refill, `LastFireResult`/`F9` telemetry, and `[WaterShot]` logging.
  - `ColourWeaponController.cs`: auto-wires null references and `hitMask = ~0`, consumes both click and hold-to-spray `LMB` input via `CombatInputRouter`, adds camera-center aim convergence excluding self-colliders, active-in-hierarchy muzzle guard, direct `R` well refill, and `[ColourShot]` logging.
  - `ColourWeaponEffects.cs`: excludes the thrower's own collider inside `ApplyAreaPigment(...)`.
  - `WaterWeaponBootstrap.cs`: repairs null serialized references even when `WeaponInventorySelector` already exists.
- **Refill Stations, Clones, Rematch & Visual Cleanup:**
  - `WellRefillZone.cs` + new `RefillStationVisual.cs`: deliberate `[R]` refill for player restoring water, pressure, balloons, and all 16 colour weapons (AI still auto-refills), with glowing cyan ground ring, `11m` sky beacon, and floating billboard prompt.
  - `PichkariTool.cs`, `GulalPouchThrower.cs`, `WaterBalloonTool.cs`: added `SetOwner(id, color)` so cloned bots no longer share `"Cousin"` identity/cooldowns.
  - `HoliBattlegroundsBootstrap.cs` + `ColorEliminationController.cs`: keeps `SyntyHumanoidVisual` (never `RoundedFigure`) across `Play Again` rematches, guards `BotBrain` re-enable when `HoliBattleAI` is present, re-warps `NavMeshAgent` after reset, refills all weapons on rematch, hides legacy shells and `TestDummy`/`QA_TestDummy_5m` at runtime.
  - `ColorCoverageRenderer.cs`: converts splat hit points to `smr.transform.InverseTransformPoint(worldPt)` in `ApplySkinnedMeshSplats()`.
  - `SmokeVisibilityVolume.cs`: replaced giant opaque sphere mesh with soft translucent drifting `ParticleSystem` cloud (`maxParticles = 28`).
  - `FestivalGameplayHud.cs`: added compact `CONTROLS` card and dynamic refill / empty / fire-result prompts.
- **Diagnostics & Tests:** Added `#if UNITY_EDITOR || DEVELOPMENT_BUILD` `F9` `CombatDiagnosticsOverlay.cs`, `ControlledShootingTestSetup.cs` (`Rang Barse → QA → Spawn Controlled Shooting Test (5m AI)`), and `20` EditMode regression tests in `CombatRepairRegressionTests.cs`.
- Verified Roslyn compilation: `RUNTIME_EXIT=0`, `EDITOR_EXIT=0` (`0` errors, `0` warnings), `TESTS_EXIT=0` (`0` errors, `0` warnings). User verified in Play Mode (`PASS, commit`).

### Next
- Optionally re-run `Window → General → Test Runner → EditMode → Run All` (now including `CombatRepairRegressionTests`) to keep test-runner results current.
- Resolve remaining local-only mixed changes (`Courtyard.unity` and Synty-textured `Mat_NB_*.mat`) separately if/when replacing temporary Synty assets.

### Known Issues
- `Courtyard.unity` remains uncommitted locally because it mixes pre-existing dirty changes with local Synty prefab references (includes disabling `TestDummy` and 11 visual-only placeholders; `HoliBattlegroundsBootstrap` also hides them at runtime).
- Local `Assets/SyntyStudios/` remains stylized low-poly rather than 75% photogrammetry.
