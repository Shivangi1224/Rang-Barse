# Rang Barse: The Secret Colour War — Development Report

**Branch:** `feature/secret-colour-war` (branched from `main` at `3599004`)  
**Unity Version:** Unity 6.7 LTS (`6000.7.0f1`), URP (`17.7.0`), New Input System (`6.7.0`)  
**Status:** Architecture implemented and Roslyn-compiled (`0` errors, `0` warnings). Live Unity Editor Play Mode / EditMode Test Runner execution awaits interactive Unity license.

---

## 1. Existing Architecture (Audit Summary)

- **Scenes & Build Settings:**
  - `0`: `Assets/_RangBarse/Scenes/MainMenu.unity`
  - `1`: `Assets/_RangBarse/Scenes/Courtyard.unity`
  - Legacy sample scene `Assets/Scenes/SampleScene.unity` remains untouched outside build settings.
- **Working Systems (Preserved):**
  - 30×30 m warm sandstone courtyard with balconies, stairs, well (`WellRefillZone`), hanging cloths (`PigmentLayer`), and `DripAnchor` chains.
  - 6-zone `ColorBody` painting via `MaterialPropertyBlock` (`Head`, `Torso`, `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`).
  - Pooled projectiles/VFX/UI (`GulalPouchPool`, `WaterBalloonPool`, `PuffPool`, `DripPool`, `DripTelegraphPool`, `ScoreToastPool`).
  - Pure C# scoring (`ScoreRules`, `Scoreboard`, `JoyMeter`), `SongDirector` (`0–10–60–180 s`), `PhotoFinaleController`, `ResultsScreenView`, `PauseMenuView`.
  - Baked `Courtyard_NavMesh.asset` and `BotBrain` state machine (`Cousin`, `Mira`, `Uncle`) driving the exact same tool components as the player.
  - WebGL2 build configuration (`gles3`, `webWasm2023 = 0`, Gzip, Decompression Fallback, `FullWithStacktrace`).
- **Known Gaps / Issues Found in Audit:**
  - `Assets/Scripts/PlayerController.cs` and `ThirdPersonCamera.cs` are legacy prototype scripts outside `Assets/_RangBarse/`. Left untouched to avoid breaking references.
  - `Assets/SyntyStudios/` is excluded by `.gitignore`, and 8 Synty props under `HaveliArtDressing` remain disabled because they use the Built-in `Standard` shader (magenta in URP).
  - `AudioManager` clip slots are still unassigned (awaiting user-supplied audio).
  - Dirty unrelated working-tree files (`Assets/Settings/*.asset`, `Mat_*.mat`, `GraphicsSettings.asset`, `MultiplayerManager.asset`, `Rang Barse.slnx`) were left unstaged and untouched.

---

## 2. Proposed & Implemented Architecture

All new systems live under `Assets/_RangBarse/Scripts/{Core,Tools,Color,AI,UI}` in matching `RangBarse.<Folder>` namespaces, strictly following `AGENTS.md`:
- One class per file, `[SerializeField]` private fields, XML `<summary>` docs, zero forbidden terminology (`health`, `death`, `kill`, `damage`), zero `Shader.Find`, zero `System.IO`, zero `FindObjectOfType`, zero per-shot `Instantiate`/`Destroy`.
- Existing Classic Festival systems are **preserved untouched**; new mode systems compose cleanly around them.

| System | Layer | Responsibility |
|---|---|---|
| `GameManager` | `Core` (extended) | Existing top-level state machine + `ActiveMode` (`ClassicFestival` / `SecretColourWar`) |
| `MatchDirector` | `Core` | Delegates Classic matches to `SongDirector` and Secret Colour War matches to `MissionDirector` |
| `MissionDirector` | `Core` | Orchestrates secret target rules, No-Face-Spray, self-defense freeze, Double Agent, Bounty, Lockdown, Weapon Swap, Final-4 Purge, and win detection |
| `TargetAssignmentSystem` | `Core` | Closed secret-target ring (no self-targets), inherit-on-tag chain, Double Agent support, nearest-neighbour Weapon Swap |
| `SafeZoneManager` | `Core` | Tracks Courtyard safe zone volumes and timed Safe Zone Lockdown |
| `BountySystem` | `Core` | Random active Bounty Alert timer, any-weapon claim, Shield Token reward trigger |
| `ScoreManager` | `Core` | Facade wrapping existing `Scoreboard` + Secret Colour War confirmed tags, bounty claims, and self-defense freezes |
| `SaveSystem` | `Core` | WebGL-safe `PlayerPrefs` + `JsonUtility` persistence (volumes, preferred mode, best scores/tags) |
| `WeaponRuleType` | `Tools` | Enum of `newrules.md` and `specialrules.txt` weapon cards |
| `WeaponDefinition` | `Tools` | `ScriptableObject` for weapon cards, cooldowns, range, stealth angle, No-Face-Spray, and trap flags |
| `EquipmentDefinition` | `Tools` | `ScriptableObject` for Shield Tokens, Coated Palm, Saboteur Cup, Pocket Sprayer, Herbal Pouch Pack |
| `WeaponManager` | `Tools` | Catalog lookup and sync bridge over existing `ToolController` |
| `ProjectileSystem` | `Tools` | Pooling facade over `GulalPouchPool`, `WaterBalloonPool`, `PuffPool`, `DripPool`, `DripTelegraphPool` |
| `InventorySystem` | `Tools` | Per-participant item/token charge tracking without per-frame allocations |
| `EquipmentSystem` | `Tools` | Per-participant equipped `EquipmentDefinition` management backed by `InventorySystem` |
| `ColorStatusSystem` | `Color` | Tracks active/marked-out state, self-defense freeze timers, and Shield Tokens |
| `ColorImpactSystem` | `Color` | Computes hit zone, travel distance, and rear-approach cone before delegating paint to `ColorBody` |
| `AICombatBrain` | `AI` | Tactical intent evaluator for Secret Colour War (pursue, evade hunter, self-defense freeze, bounty hunt, Purge duel) |
| `AIStealthBrain` | `AI` | Sight-cone check, rear-approach stealth window check, and ambush waypoint helper |
| `AudioManager` | `Audio` (extended) | Existing 3-layer music & SFX controller + optional Secret Colour War stingers |
| `UIManager` | `UI` | Routes `MissionDirector`, `BountySystem`, and `SafeZoneManager` events into existing `ScoreToastPool` |

---

## 3. Files Modified

- [GameManager.cs](file:///c:/Users/Shivangi/Desktop/Hackathons/Rang%20Barse/Assets/_RangBarse/Scripts/Core/GameManager.cs) — added `activeMode`, `ActiveMode`, `OnModeChanged`, and `SetActiveMode(GameModeType)`.
- [AudioManager.cs](file:///c:/Users/Shivangi/Desktop/Hackathons/Rang%20Barse/Assets/_RangBarse/Scripts/Audio/AudioManager.cs) — added optional `bountyAlertClip`, `tagConfirmedClip`, `freezeClip`, `purgeStartClip` and matching `Play*()` methods.
- [Progress.md](file:///c:/Users/Shivangi/Desktop/Hackathons/Rang%20Barse/Documentation/Progress.md) — appended Secret Colour War architecture entry.

---

## 4. Files Created

### `Assets/_RangBarse/Scripts/Core/`
- `GameModeType.cs`
- `SafeZoneManager.cs`
- `BountySystem.cs`
- `SaveSystem.cs`
- `ScoreManager.cs`
- `TargetAssignmentSystem.cs`
- `MissionDirector.cs`
- `MatchDirector.cs`

### `Assets/_RangBarse/Scripts/Tools/`
- `WeaponRuleType.cs`
- `WeaponDefinition.cs`
- `EquipmentDefinition.cs`
- `WeaponManager.cs`
- `ProjectileSystem.cs`
- `InventorySystem.cs`
- `EquipmentSystem.cs`

### `Assets/_RangBarse/Scripts/Color/`
- `ColorStatusSystem.cs`
- `ColorImpactSystem.cs`

### `Assets/_RangBarse/Scripts/AI/`
- `AICombatBrain.cs`
- `AIStealthBrain.cs`

### `Assets/_RangBarse/Scripts/UI/`
- `UIManager.cs`

### `Assets/_RangBarse/Tests/`
- `SecretColourWarTests.cs` (8 NUnit EditMode tests)

### `Documentation/`
- `SecretColourWar_Report.md`

---

## 5. Dependencies

- No new third-party packages or plugins were added.
- Reuses existing project packages: `com.unity.inputsystem` (`6.7.0`), `com.unity.render-pipelines.universal` (`17.7.0`), `com.unity.ugui` (`2.7.0`), `UnityEngine.AI`.
- `RangBarse` runtime code remains 100% WebGL-safe (`PlayerPrefs` + `JsonUtility`, zero `System.IO`, zero `Shader.Find`).

---

## 6. Risks & Open Items

1. **Unity Editor wiring pending:** New MonoBehaviours are implemented and compiled, but **not yet attached/wired** as GameObjects in `MainMenu.unity` or `Courtyard.unity` (safe so existing scenes remain untouched and working). Next step: add a `SecretColourWarSystems` GameObject prefab/root and mode toggle button on `MainMenu`.
2. **ScriptableObject data assets pending:** `WeaponDefinition` and `EquipmentDefinition` asset instances should be authored under `Assets/_RangBarse/Data/` via the `Rang Barse/` Create menu.
3. **Headless Unity license unavailable:** Batchmode test execution returned `ExitCode: 198` (`No valid Unity Editor license found`). Tests were compiled with Roslyn (`csc.dll`), **not executed** inside Unity Test Runner.
4. **Audio clips & Hindi PNG sprites:** Still awaiting user-supplied assets as documented in `CurrentStatus.md`.
5. **Pre-existing dirty working tree:** Unrelated Unity asset modifications remain unstaged.

---

## 7. Test & Compilation Results

- **Roslyn Runtime Compilation (`Assets/_RangBarse/Scripts/**/*.cs`):** `ExitCode: 0` (caught and fixed `MissionDirector.cs(196)` `CS0170` definite-assignment error on `attackerRec.WeaponRule`).
- **Roslyn Test Compilation (`Assets/_RangBarse/Tests/**/*.cs`):** `ExitCode: 0` (including all 8 new tests in `SecretColourWarTests.cs`).
- **Forbidden Terminology & WebGL-Safety Scan (all 21 new `.cs` files):** `0` code hits for `health`, `death`, `kill`, `damage`, `Shader.Find`, `System.IO`, `FindObjectOfType`, `Instantiate`, or `Destroy(`.
- **Unity EditMode Test Runner Execution:** Not run (Unity headless returned `ExitCode: 198` — no headless license entitlement).
- **Unity Play Mode Check:** Not run (must be run interactively in Unity Editor).
