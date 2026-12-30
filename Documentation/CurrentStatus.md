# Rang Barse — Current Game Status

**Updated:** 30 December 2026  
**Branch:** `feature/secret-colour-war` (latest commit `e73b71c` + uncommitted QA fixes & docs)  
**Unity Version:** Unity 6.7 LTS (`6000.7.0f1`), URP (`17.7.0`), New Input System (`6.7.0`), TextMeshPro / uGUI (`2.7.0`)  
**Codebase:** `153` runtime C# scripts (`Assets/_RangBarse/Scripts/{Core,Color,Tools,Player,AI,UI,Audio}`), `2` Editor scripts (`Assets/_RangBarse/Editor/`), `13` EditMode test files (`84` test cases: `74` `[Test]` + `10` `[TestCase]`)  
**Scenes:** `MainMenu.unity` (build index `0`) → `Courtyard.unity` (build index `1`)  
**Latest Builds:** `Builds/` is currently **not present** on `feature/secret-colour-war` (the older `Builds/rang-barse-v6.zip` belonged to `main` commit `3599004`; 1-click build menus exist in `Assets/_RangBarse/Editor/RangBarseQARunner.cs`).

---

## 1. What the Game Includes

**Rang Barse** is a single-player, third-person Holi courtyard action game built in Unity URP with **zero health bars, deaths, kills, or damage** — centered around painting characters and surfaces, triggering falling colour drips, stealth target hunting, and festival celebration.

### A. Five Playable Modes (`ModeSelectionView` & `GameModeType`)
Launching from `MainMenu.unity` → **PLAY** opens **Select Experience**:

1. **Mode 1 — Secret Colour War (`SecretColourWar`):**  
   Stealth Holi target-hunt ruleset (`newrules.md` / `specialrules.txt`) featuring a closed secret-target ring (`TargetAssignmentSystem`), 8 weapon condition cards (`WeaponRuleType`), `MissionIntroCardView` reveal, Safe Zones with ground boundary rings (`SafeZoneManager`, `SafeZoneBoundaryVisual`), an interactable `Saboteur_ThandaiCup` trap prop (`SaboteurProp`), self-defense freeze, Bounty Alerts (`BountySystem`), Shield Tokens (`ColorStatusSystem`), Double Agents, Safe Zone Lockdown, Weapon Swap, and Final-4 Purge (`MissionDirector`, `FestivalEventDirector`).
2. **Mode 2 — Festival Chaos (`ClassicFestival`):**  
   The classic `180 s` three-phase Holi party (`SongDirector`):
   - **Dust (`0–10 s`):** Gulal Pouch only (`1`).
   - **Water (`10–60 s`):** Unlocks Pichkari (`2`) & Water Balloons (`3`).
   - **Festival (`60–180 s`):** Unlocks Bucket Dump (`4`), starts `ColourRainController`, and speeds up falling drips by `1.5×` (can start early at `60 s+` if the shared `JoyMeter` hits `100`).
   - Ends with `PhotoFinaleController` (`3.5–4 s` dolly camera snapshot) → `FestivalResultsView`.
3. **Mode 3 — Colour Challenges (`ColourChallenges`):**  
   5 replayable solo timed trials (`ColourChallengeDirector`, `45–75 s` each):
   - *Balloon Accuracy* (hit 5 targets with Water Balloons)
   - *Gulal Painting* (paint 6 cloth or body zones with dry gulal)
   - *Timed Target Tagging* (3 clean target tags in `45 s`)
   - *Colour-Drip Chain* (wake 3 dusted surfaces to release drips)
   - *Stealth Courtyard* (2 rear-approach tags without being spotted)
4. **Interactive Tutorial (`Tutorial`):**  
   9-step guided onboarding (`InteractiveTutorialDirector`) teaching Movement, Aiming, Shooting, Refilling, Weapon Switching, Mission Cards, Safe Zones, Target Tagging, and Defensive Tagging, with `N` advance safeguard so players never get stuck.
5. **Equipment Test Range (`EquipmentTestRange`):**  
   Unrestricted sandbox (`EquipmentTestRangeController`) with all **33 items** accessible, live tested counter (`Tested X/33`), and instant `R` refill.

### B. Courtyard Arena & Characters (`Courtyard.unity`)
- **30×30 m Sandstone Haveli Courtyard:** Ground plaza, perimeter walls, **North & West balconies** (`4.0 m` high), **East & South 16-step stairs** (stairs-only traversal, no mantling), **Central Well** (`WellRefillZone`: `2 s` refill + Safe Zone ring), wooden **Stage** with dhol & gulal bowls, marigold torans, `8` hanging cloths (`Cloth_01..08`), `DripAnchor` chains on cloths and balcony lips, and `GuidedFirstDrip` pre-dusting `Cloth_02` near spawn.
- **4 Active Characters + Dummy:** `You` (Magenta), `Bot_Cousin` (Yellow), `Bot_Mira` (Blue), `Bot_Uncle` (Green), plus `TestDummy` — custom rounded white-kurta figures (zero Synty character dependencies) with **6 independently paintable zones** (`ColorBody`: `Head`, `Torso`, `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`).

### C. All 33 Festival Equipment Items (`EquipmentCatalog` — 7 Categories)

| Category | # | Items Included |
|---|---|---|
| **Water Weapons (7)** | `01–07` | Syringe Pichkari, Pump-Action Water Gun, Pressure-Tank Water Gun, Backpack-Tank Pichkari, Electric Motorized Gun, Metal Brass Pichkari, Character Novelty Pichkari (`WaterWeaponBehavior`, `WeaponInventorySelector`) |
| **Balloon Weapons (3)** | `08–10` | Water Balloons, Quick-Fill Balloon Bunch, Water Balloon Slingshot (with `TrajectoryPreviewLine` arc) |
| **Gulal Weapons (8)** | `12–18, 24` | Gulal Cylinder Extinguisher, Gulal Shot Pyro Burst, Gulal Popper Confetti Cannon, Gulal Spray Bottle, Gulal Gun Air Blaster, Gulal Bomb Pod, Reusable Gulal Ball (`ReusableGulalBall`, throw & retrieve), Herbal Gulal Handful (`ColourWeaponController`) |
| **Smoke & Fog (3)** | `19–21` | Color Smoke Stick, Color Smoke Bomb, Color Fog Gun (`SmokeVisibilityVolume` obscures AI sightlines) |
| **Paint & Foam (4)** | `22–23, 25–26` | Liquid Color Spray Can, Snow Foam Spray Can, Liquid / Paste Color, UV / Neon Glow Paint |
| **Wearables (5)** | `27, 29–31, 33` | Face Paint / Glitter Gel, Holi Wig, Holi Mask, Holi Hat / Cap, Protective Goggles (`WearableEquipmentController`, `WearableAttachmentRig`) |
| **Utility Equipment (3)** | `11, 28, 32` | Water Balloon Pump Filler, Color Magic Water Tablet (tints water blue), Party Blowout / Whistle (`V` cheer & bot reaction) |

*(Classic 4-tool kit via `ToolController` also lives on `Player`: `1` Gulal Pouch, `2` Pichkari, `3` Water Balloon, `4` Bucket Dump.)*

### D. Player Movement, Camera, AI, Audio, VFX, UI & Save
- **Third-Person Controller & Camera:** `ThirdPersonMotor` (`5.5 m/s` base walk, `Shift` sprint, `Ctrl` crouch with ceiling check, `Space` jump, `RMB` strafe/aim-facing) + `OverTheShoulderCamera` (`C` shoulder swap, `RMB` FOV/distance zoom, sprint FOV pullback, crouch drop, recoil impulse, dual SphereCast wall collision) + `ProceduralCharacterAnimator` (14 procedural poses).
- **AI Systems:**
  - **Live Courtyard Bots (`BotBrain`):** `Bot_Cousin` (balloon kiter), `Bot_Mira` (dusts cloths then wakes them with pichkari when someone walks underneath), `Bot_Uncle` (climbs stairs to balconies for Festival bucket dumps), running on baked `Courtyard_NavMesh.asset` with well refills, `0.3 s` telegraph evasion, stuck repath, and hop/spin dances.
  - **Modular Secret War AI (`AIStateController`, `AICombatBrain`, `AIStealthBrain`):** 13 `ExpandedAIState`s, 6 `AIArchetype`s, Easy/Normal/Hard profiles, smoke occlusion, noise investigation, and disguise range reduction (implemented & unit-tested; not yet attached by `SecretWarBootstrap`).
- **Midnight Holi Tactical UI (`FestivalUIBootstrap`):** TextMeshPro + uGUI (`1920×1080` reference with accessible `UI Scale`), animated `FestivalMainMenuView`, `ModeSelectionView`, 33-item `InventoryLoadoutView`, `FestivalOverlayViews` (How to Play, Settings, Credits, Quit), `MissionIntroCardView`, `FestivalGameplayHud`, `ExperienceBannerView`, `FestivalPauseMenuView`, and `FestivalResultsView` + `PhotoFinaleController` (`RenderTexture` keepsake capture).
- **Adaptive Procedural Audio & Pooled VFX:** `ProceduralFestivalAudioLibrary` synthesizes 5 synchronized 116 BPM music stems (`Dhol`, `Percussion`, `Melody`, `CrowdAmbience`, `IntensityPulse`) + 17 SFX cues at runtime whenever Inspector clip slots are empty; `AudioManager` crossfades across phases & `MusicIntensityState`s and ducks on Pause; `FestivalVfxPool` provides 20 capped pooled emitters across 10 `FestivalVfxType`s respecting `ReducedScreenEffects`.
- **Persistence (`ProgressionStore` & `UISettingsStore`):** WebGL-safe `PlayerPrefs` + JSON save storing selected mode/challenge, match totals, victories, confirmed tags, personal bests, achievements, cosmetic trims, 1–33 weapon mastery counts, tutorial completion, audio/sensitivity/quality/fullscreen/UI-scale/reduced-FX settings.

---

## 2. Core Game Mechanics

1. **6-Zone White Kurta Canvas (`ColorBody`):** Every hit maps world impact height/offset to `Head`, `Torso`, `LeftArm`, `RightArm`, `LeftLeg`, or `RightLeg` and paints that zone via `MaterialPropertyBlock`.
2. **Dust → Wet → Drip (`PigmentLayer`, `Drip`, `DripAnchor`, `DripTelegraph`):**
   - Dry gulal adds dust (`0..1`) to hanging cloths and balcony edges (latest thrower's colour/owner wins).
   - Applying water past `0.5` wetness wakes and empties the surface, launching a pooled `Drip` down `DripAnchor` chains (e.g., Balcony → Cloth → Ground).
   - A soft pigment-matched `DripTelegraph` disc appears on the ground at least `0.4 s` before landing so players and bots can dodge or bait rivals underneath.
3. **33-Item Arsenal & Ink Cycling:**
   - Water Weapons (`1–10`) use water tanks, manual pumps (`R`/`RMB`), battery pulses, charged brass streams, balloon batches, and slingshot arcs.
   - Colour Weapons (`11–26`) add pressurized powder cones, smoke screens (`SmokeVisibilityVolume` hides targets from `AIStealthBrain`), foam, retrievable `ReusableGulalBall`, and UV paint.
   - Press **`X`** in `Courtyard` to cycle your active ink colour (`Magenta → Yellow → Blue → Green`).
4. **Secret Colour War Rules (`MissionDirector`):**
   - Closed ring of secret targets; you must hit your target **outside Safe Zones** (`Central Well`), obey **No-Face-Spray** (water tools on `Head` are blocked), and match your assigned `WeaponRuleType` (*The Whisper* rear gulal, *The Handshake* close gulal, *The Sniper* long-range pichkari, *The Splash Zone* balloon, *The Saboteur* coated Thandai Cup trap, etc.).
   - **Self-Defense:** Splashing your own hunter freezes them (`30 s` default in `MissionDirector`) without eliminating them.
   - **Dynamic Events:** Bounty Alert (any weapon, grants Shield Token), Double Agent (survive to final 3), Safe Zone Lockdown, Weapon Swap, and Final-4 Purge free-for-all (`HasCleanForeheadOrBack`).
5. **Classic Scoring (`ScoreRules` & `Rules.md`) & Forgiveness (`EmoteController`):**
   - **Rang:** `+10` direct hit (`1 s` per-attacker/target cooldown), `+20 / +25 / +30` drip hit (`1 / 2 / 3+` surfaces crossed).
   - **Splash:** `+5` per distinct `(other character, zone)` painted + `+5` per distinct surface coloured.
   - **Joy:** `+15` drip hit, `+20` multi-character burst/drip, `+5` waking someone else's dust, `+10` each on `"Bura na mano"` emote (`F` within `3 s`), `+2` self-paint; shared `JoyMeter` (`0–100`) rises at half rate.
   - **Style:** Rounded metres travelled + `+5` per surface crossed. Photo Finale frames the highest-Style contestant.

---

## 3. How to Play (Step-by-Step)

1. **Main Menu (`MainMenu.unity`):**
   - Click **LOADOUT (33 ITEMS)** if you want to browse all 7 categories and pick your starting Water Weapon (`1–10`) or Colour Weapon (`11–26`).
   - Click **PLAY** (or press `Enter`) → choose one of the **5 Experiences** (start with **Interactive Tutorial** or **Equipment Test Range** to learn controls, **Mode 2: Festival Chaos** for sandbox dust/wet/drip play, or **Mode 3: Colour Challenges** for quick timed trials).
2. **In Courtyard (`Courtyard.unity`):**
   - **Click once inside the game view** to lock the mouse cursor for aiming/camera look.
   - Move with **`WASD` / Arrows**, **`Shift`** Sprint, **`Ctrl`** Crouch, **`Space`** Jump, **`RMB`** Aim/Zoom, **`C`** Swap Shoulder.
   - **Left Click** fires your currently equipped Water Weapon (`1–10`) or Colour Weapon (`11–26`).
   - **Switch Gear:** **`Q`** / **Mouse Scroll** cycles Water Weapons `1–10`; **`[` / `]`** cycles Colour Weapons `11–26`; **`Tab`** opens the full 33-item Loadout menu; **`1–4`** switches Classic tools; **`G` / `H` / `V`** cycles/unequips Wearables & blows the Party Whistle; **`X`** switches ink colour; **`R`** pumps/reloads (or stand inside the **Central Well** for `2 s`); **`F`** triggers the *"Bura na mano"* emote; **`M`** starts/restarts Secret War, **`E`** coats the `Saboteur_ThandaiCup` prop near the well (and collects a thrown Reusable Gulal Ball); **`N`** advances Tutorial steps if needed; **`Esc` / `P`** pauses.

---

## 4. What Is Working & Verified vs. Current Gaps / Unverified

### Verified in Code & Automated Audits
- **Compilation & Static Audit (`ReleaseQA_Report.md`):** Unity `6000.7.0f1` Roslyn `csc.dll` reported **`0` errors, `0` warnings** across runtime, editor, and test assemblies prior to/during the QA pass; `0` missing scripts, `0` `Shader.Find`, `0` forbidden terminology (`health`, `death`, `kill`, `damage`), `0` `Update()` hot-path allocations.
- **Recent QA Bugfixes (Currently Uncommitted in Working Tree):**
  - Attached fallback `AudioListener` in `FestivalAudioVfxBridge.cs` (`MainMenu` warning fix).
  - Added `ColourWeaponController.ClearActiveSlot()` + `WeaponInventorySelector.SelectSlot()` sync so Water Weapons (`1–10`) work cleanly after equipping Colour Weapons (`11–26`), plus persisted Loadout toggle fixes.
  - Updated `FestivalGameplayHud.cs` to show active Colour Weapon (`11–26`) name, charge, and pressure meters.
  - Added `All33EquipmentTests.cs` (`3` tests) and `RangBarseQARunner.cs` (`Rang Barse → QA / Build` menus).
- **Prior Baseline:** `main` (`3599004`) previously passed WebGL2 (`v6`) compilation (`0` errors) and batchmode UI/2-match timeline checks before `feature/secret-colour-war` diverged.

### Honest Runtime Wiring Gaps & Known Issues (Observed Directly in Code)
1. **Uncommitted Working Tree:** `30` modified files and `7` untracked files/folders are currently unstaged (`Feature` QA fixes + Unity-touched `Assets/Settings/*`, `Mat_*.mat`, `LiberationSans SDF.asset`, `Courtyard.unity`, `ProjectSettings/*`). Do not commit until `"PASS, commit"`.
2. **Overlapping Classic vs. New Weapon Input (`ToolController` vs. `WaterWeaponBehavior` / `ColourWeaponController`):** All three components are active on `Player` in `Courtyard`. `WaterWeaponBehavior` yields Left Click when `ColourWeaponController.IsActive` is true, but `ToolController` (keys `1–4`, starting on `GulalPouchThrower`) also consumes `Throw` / `ScrollTool` in `Update()`, so switching between Classic `1–4` tools and Weapons `1–33` can overlap on LMB / Scroll Wheel.
3. **Hit-to-Scoreboard & Hit-to-MissionDirector Bridge Incomplete:** Weapon streams, pouches, balloons, buckets, and drips paint `ColorBody` zones visually (`IPigmentTarget`), `ColourChallengeDirector` tracks `WaterWeaponBehavior.OnStreamImpact` & `MissionDirector.OnTagEvaluated`, and `EmoteController` (`F`) records `HitKind.Forgiveness` — **however**, normal weapon/drip impacts do **not** yet automatically submit `HitEvent`s into `Scoreboard` or automatically invoke `MissionDirector.ProcessTagAttempt(...)` (currently called only by `SaboteurProp.TryTrigger` and unit tests).
4. **Modular Secret War & Expanded AI Scripts Not Auto-Attached:** `MatchDirector`, `FestivalEventDirector`, `AIStateController`, `AICombatBrain`, `AIStealthBrain`, and `ColorImpactSystem` are implemented and EditMode-tested, but `SecretWarBootstrap.WireSystems()` does not yet instantiate/wire them onto Courtyard characters (Courtyard bots run `BotBrain`).
5. **Main Menu Loadout Wearables:** Opening Loadout from `MainMenu` passes `null` for gameplay controllers (`FestivalUIBootstrap.SetupMainMenu`), so Water (`1–10`) and Colour (`11–26`) choices persist via `PlayerPrefs` into `Courtyard`, whereas Wearables (`27–33`) must be equipped inside `Courtyard` (`Tab` Loadout or `G`) to save to `WearableEquipmentController` prefs.
6. **Optional Assets Still Using Fallbacks:** `AudioManager` plays synthesized 116 BPM procedural stems/SFX until acoustic clips are dropped in; `Tools/hindi_sprites.html` PNGs are optional; `8` Built-in-shader Synty props under `HaveliArtDressing` remain disabled in `Courtyard.unity`.

### Unverified (Must Run Inside Interactive Unity Editor)
- **Live NUnit EditMode Test Runner (`84` test cases across `13` files):** Headless Unity batchmode fails with `ExitCode: 198` (no headless license), so `Window → General → Test Runner → EditMode → Run All` has **not** been executed live on `feature/secret-colour-war`.
- **Live Play Mode Verification & Profiling:** End-to-end manual playthrough across all 5 modes, all 33 items in the Equipment Test Range, multi-resolution UI visual check (`1280×720`, `1920×1080`, `2560×1440`), and Unity Profiler FPS / GC / draw-call capture remain unverified.
- **Standalone & WebGL Builds (`feature/secret-colour-war`):** `Builds/` does not exist yet on this branch; run `Rang Barse → Build → Build Windows 64-bit Standalone` and `Build WebGL Player`, then test the live executables/browser build.
