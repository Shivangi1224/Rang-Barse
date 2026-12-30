# Rang Barse — Game Overview, Mechanics & How to Play Guide

> **Branch:** `feature/secret-colour-war`  
> **Scenes:** `Assets/_RangBarse/Scenes/MainMenu.unity` (index `0`) → `Assets/_RangBarse/Scenes/Courtyard.unity` (index `1`)  
> **Spirit of the Game:** *"Bura na mano, Holi hai"* — zero health bars, zero deaths, zero kills, and zero damage.

---

## 1. How the Game Works (Big Picture)

You start in **`MainMenu.unity`** and transition into **`Courtyard.unity`** — a 30×30 m warm sandstone haveli courtyard featuring perimeter walls, **North & West balconies** (`4.0 m` high), **East & South 16-step staircases** (stairs-only traversal, no climbing/mantling), a **Central Well**, a wooden **Stage** with gulal bowls and a dhol, **8 hanging cloths** (`Cloth_01..08`), marigold torans, and **3 NavMesh AI bots**:

* **You** (Local Player) — **Magenta**
* **Bot_Cousin** — **Yellow**
* **Bot_Mira** — **Blue**
* **Bot_Uncle** — **Green**
* *(Plus a stationary `TestDummy` in the courtyard)*

Every character wears a white kurta divided into **6 independently paintable zones** (`ColorBody`):
`Head` · `Torso` · `LeftArm` · `RightArm` · `LeftLeg` · `RightLeg`

At runtime, **`FestivalUIBootstrap`** disables older menu/HUD canvases, constructs the **Midnight Holi Tactical UI**, restores saved settings/loadout choices, and launches whichever of the **5 modes** you chose on the Mode Selection screen.

---

## 2. What the Game Includes

### A. Five Playable Modes (`ModeSelectionView` & `GameModeType`)

Clicking **PLAY** on the Main Menu opens **Select Experience**:

1. **Mode 1 — Secret Colour War (`SecretColourWar`)**  
   Stealth Holi target-hunt ruleset based on `Documentation/newrules.md` and `Documentation/specialrules.txt`.
   * Assigns a closed ring of secret targets (`TargetAssignmentSystem`) and reveals your target + required weapon rule (`WeaponRuleType`) on `MissionIntroCardView`.
   * Creates Safe Zones around `CentralWell` with visible boundary rings (`SafeZoneManager`, `SafeZoneBoundaryVisual`).
   * Spawns an interactable **`Saboteur_ThandaiCup`** prop (`SaboteurProp`) near the well.
   * Implements self-defense freezes, Bounty Alerts (`BountySystem`), Shield Tokens (`ColorStatusSystem`), Double Agents, Safe Zone Lockdowns, Weapon Swaps, and Final-4 Purge (`MissionDirector`, `FestivalEventDirector`).

2. **Mode 2 — Festival Chaos (`ClassicFestival`)**  
   The classic `180 s` three-phase Holi party driven by `SongDirector`:
   * **Dust (`0–10 s`):** Gulal Pouch only (`1`).
   * **Water (`10–60 s`):** Unlocks Pichkari (`2`) and Water Balloons (`3`).
   * **Festival (`60–180 s`):** Unlocks Bucket Dump (`4`), starts `ColourRainController`, and speeds up falling drips by `1.5×` (can start early at `60 s+` if the shared `JoyMeter` reaches `100`).
   * Ends at `180 s` with `PhotoFinaleController` (dolly camera snapshot) → `FestivalResultsView`.

3. **Mode 3 — Colour Challenges (`ColourChallenges`)**  
   5 replayable solo timed trials (`45–75 s`) managed by `ColourChallengeDirector` (click **TRIAL** on the card to cycle before launching):
   * **Balloon Accuracy (`60 s`):** Hit `5` targets with Water Balloons.
   * **Gulal Painting (`60 s`):** Paint `6` cloth or body zones with dry gulal.
   * **Timed Target Tagging (`45 s`):** Land `3` clean target tags within `45 s`.
   * **Colour-Drip Chain (`75 s`):** Wake `3` dusted surfaces to unleash colour drips.
   * **Stealth Courtyard (`75 s`):** Complete `2` rear-approach tags without being spotted.

4. **Interactive Tutorial (`Tutorial`)**  
   9-step guided onboarding (`InteractiveTutorialDirector`) teaching:
   1. Movement (`WASD` / Arrows)
   2. Aiming (Mouse / `RMB`)
   3. Shooting (`Left Click`)
   4. Refilling (`R` or Central Well)
   5. Weapon Switching (`Q` / `1–4` / Scroll)
   6. Mission Cards (`M` / `Tab`)
   7. Safe Zones (`Central Well` ring / `E`)
   8. Target Tagging
   9. Defensive Tagging (`F` / Shield / Freeze)
   * Includes a manual **`N`** key safeguard to advance any step so you can never get soft-locked.

5. **Equipment Test Range (`EquipmentTestRange`)**  
   Unrestricted sandbox (`EquipmentTestRangeController`) where all **33 items** can be equipped and fired freely with an on-screen `TESTED X/33` tracker and instant **`R`** refill.

---

### B. All 33 Festival Equipment Items (`EquipmentCatalog` — 7 Categories)

You can browse and equip every item from **LOADOUT (33 ITEMS)** on the Main Menu or by pressing **`Tab`** inside `Courtyard`:

#### 1. Water Weapons (`#01–#07`, cycled with `Q` / Mouse Scroll)
| # | Item | Mechanics & Stats |
|---|---|---|
| `01` | **Syringe Pichkari** | Classic plunger raycast burst (`100` water, `18 m` range, `0.45 s` CD, supports charge) |
| `02` | **Pump-Action Water Gun** | Manual pump (`R` / `RMB`) builds pressure for punchy burst streams (`100` water, `100` pressure) |
| `03` | **Pressure-Tank Water Gun** | Pressurized tank sustaining continuous held streams (`140` water, `120` pressure, `0.95×` move speed) |
| `04` | **Backpack-Tank Pichkari** | High-capacity reservoir for sustained courtyard runs (`240` water, slower movement) |
| `05` | **Electric Motorized Gun** | Battery-driven rapid auto-pulses; `RMB` activates short high-output burst (`100%` battery) |
| `06` | **Metal Brass Pichkari** | Hold `LMB` to charge and release a heavy long-range soaking stream (`120` water) |
| `07` | **Character Novelty Pichkari** | Multi-nozzle sprayer firing wide spread patterns (`110` water, multi-stream) |

#### 2. Balloon Weapons (`#08–#10`, cycled with `Q` / Mouse Scroll)
| # | Item | Mechanics & Stats |
|---|---|---|
| `08` | **Water Balloons** | Physics arc balloons bursting in a `3.6 m` splash (`4` carried, `1.1 s` CD, arc preview on `RMB`) |
| `09` | **Quick-Fill Balloon Bunch** | Rapid-deploy cluster of balloons (`6`–`8` batch depending on asset/fallback) |
| `10` | **Water Balloon Slingshot** | Hold `LMB` to charge velocity and launch long-arc balloons across the courtyard |

#### 3. Gulal Weapons (`#12–#18, #24`, cycled with `[` / `]`)
| # | Item | Mechanics & Stats |
|---|---|---|
| `12` | **Gulal Cylinder Extinguisher** | Wide `28°` pressurized powder cone carpeting cloths and walls (`100` powder, `100` pressure) |
| `13` | **Gulal Shot Pyro Burst** | Heavy directional powder burst (`0.45` dust, `60` capacity) |
| `14` | **Gulal Popper Confetti Cannon** | Celebratory confetti + powder fan spread (`6` charges) |
| `15` | **Gulal Spray Bottle** | Fast close-range mist (`80` capacity, `0.30 s` CD) |
| `16` | **Gulal Gun Air Blaster** | Compressed-air mid-range projectile burst (`90` capacity, `12 m` range) |
| `17` | **Gulal Bomb Pod** | Throwable pod expanding into a lingering colour cloud (`4` pods, obscures AI sight) |
| `18` | **Reusable Gulal Ball** | Single bouncy cloth ball (`16 m` throw); press `E` or `LMB` nearby to pick up and reuse |
| `24` | **Herbal Gulal Handful** | Traditional dry powder pouch (`100` capacity, `0.34` dust) |

#### 4. Smoke & Fog (`#19–#21`, cycled with `[` / `]`)
| # | Item | Mechanics & Stats |
|---|---|---|
| `19` | **Color Smoke Stick** | Handheld plume creating a `SmokeVisibilityVolume` that screens AI sightlines (`100` charge) |
| `20` | **Color Smoke Bomb** | Tossable canister generating a wide `4.2 m` tactical smoke veil (`3` bombs) |
| `21` | **Color Fog Gun** | Directional fog stream obscuring balcony/courtyard lanes (`100` charge, `11 m` range) |

#### 5. Paint & Foam (`#22–#23, #25–#26`, cycled with `[` / `]`)
| # | Item | Mechanics & Stats |
|---|---|---|
| `22` | **Liquid Color Spray Can** | Fast pressurized liquid paint spray (`100` capacity, `0.25 s` CD, `0.28` dust / `0.25` wet) |
| `23` | **Snow Foam Spray Can** | Bright white festive foam coat (`100` capacity, `0.22` dust / `0.18` wet) |
| `25` | **Liquid / Paste Color** | Heavy close-quarters paste smear (`80` capacity, `0.50` dust / `0.15` wet, long persistence) |
| `26` | **UV / Neon Glow Paint** | Luminous body paint (`60` capacity) awarding bonus UV counters inside UV-lit zones |

#### 6. Wearables (`#27, #29–#31, #33`, cycled/unequipped with `G` / `H` or `Tab`)
| # | Item | Slot & Effect |
|---|---|---|
| `27` | **Face Paint / Glitter Gel** | `Face` slot · `+12 Style` |
| `29` | **Holi Wig** | `Head` slot · `+10 Style` · `35%` AI sight-range reduction (min `4.5 m` recognition floor) |
| `30` | **Holi Mask** | `Face` slot · `+8 Style` · `45%` AI sight-range reduction (min `4.0 m` recognition floor) |
| `31` | **Holi Hat / Cap** | `Head` slot · `+8 Style` · `20%` AI sight-range reduction (min `5.0 m` recognition floor) |
| `33` | **Protective Goggles** | `Eyes` slot · `+5 Style` · `65%` screen-splatter reduction + `40%` fog visibility bonus |

*(Equipping 3+ cosmetic items across Head/Face/Eyes adds an extra `+10` complete-look Style bonus in `WearableEquipmentController`.)*

#### 7. Utility Equipment (`#11, #28, #32`)
| # | Item | Mechanics & Effect |
|---|---|---|
| `11` | **Water Balloon Pump Filler** | Cycled via `[` / `]` · Hold/trigger to charge fill bar and refill active Water Weapons (`100` charge) |
| `28` | **Color Magic Water Tablet** | `WaterAdditive` slot (Loadout / `G`) · `+4 Style` · Tints your active water colour **Blue** |
| `32` | **Party Blowout / Whistle** | `SoundTool` slot · `+6 Style` · Press **`V`** to cheer (`14 m` sound radius) and make nearby bots dance |

*(The Classic 4-tool kit via `ToolController` — `1` Gulal Pouch, `2` Pichkari, `3` Water Balloon, `4` Bucket Dump — is also present on `Player`.)*

---

### C. Movement, Camera, AI, Audio, VFX & Progression

* **Third-Person Movement & Camera:**  
  `ThirdPersonMotor` (`5.5 m/s` base walk, `1.42×` sprint, `0.56×` crouch with overhead clearance check, `0.72×` aim walk, jump, smooth turning) paired with `OverTheShoulderCamera` (`C` shoulder swap, `RMB` FOV/distance zoom, sprint FOV pullback, crouch drop, weapon recoil impulse, and dual SphereCast wall collision) plus `ProceduralCharacterAnimator` (14 procedural poses).
* **AI Systems:**  
  * **Live Courtyard Bots (`BotBrain`):** `Bot_Cousin` (kites and throws balloons), `Bot_Mira` (dusts hanging cloths and wakes them with her pichkari when someone walks underneath), and `Bot_Uncle` (climbs stairs to balconies for Festival bucket dumps), using `Courtyard_NavMesh.asset`, well refills, `0.3 s` telegraph evasion, stuck repath, and hop/spin dances.
  * **Modular Secret War AI (`AIStateController`, `AICombatBrain`, `AIStealthBrain`):** 13 `ExpandedAIState`s, 6 `AIArchetype`s, Easy/Normal/Hard profiles, smoke sight occlusion, noise investigation, and disguise range reduction (implemented and EditMode-tested).
* **UI (`FestivalUIBootstrap`):**  
  TextMeshPro + uGUI Midnight Holi Tactical UI with animated `FestivalMainMenuView`, `ModeSelectionView`, 7-category 33-item `InventoryLoadoutView`, `FestivalOverlayViews` (How to Play, Settings with Master/Music/SFX/Sensitivity/Graphics Quality/Fullscreen/UI Scale/Reduced Screen FX, Credits, Quit), `MissionIntroCardView`, `FestivalGameplayHud`, `ExperienceBannerView`, `FestivalPauseMenuView`, and `FestivalResultsView` + `PhotoFinaleController` snapshot capture.
* **Adaptive Procedural Audio & Pooled VFX:**  
  `ProceduralFestivalAudioLibrary` synthesizes 5 synchronized 116 BPM loops (`Dhol`, `Percussion`, `Melody`, `CrowdAmbience`, `IntensityPulse`) + 17 SFX cues at runtime when Inspector clip slots are unassigned. `AudioManager` crossfades across phases & `MusicIntensityState`s and ducks audio on Pause (`0.32×`). `FestivalVfxPool` manages 20 capped pooled particle emitters across 10 `FestivalVfxType`s and halves particle counts when **Reduced Screen FX** is enabled.
* **Local Save (`ProgressionStore` & `UISettingsStore`):**  
  WebGL-safe `PlayerPrefs` + JSON persistence with corruption recovery tracking match counts, victories, confirmed tags, best scores, achievements, cosmetic trims, 1–33 weapon mastery counts, and tutorial completion.

---

## 3. Core Mechanics Explained

### 1. Dust → Wet → Drip ("Holi Chemistry")
1. **Dust (`PigmentLayer`):** Throw dry gulal onto any of the 8 hanging cloths or balcony edges (`0..1` capacity; latest thrower's colour and owner overwrite the surface). At match start, `GuidedFirstDrip` pre-dusts `Cloth_02` near spawn with a pulsing guide ring.
2. **Wake with Water:** Spray water or burst a water balloon on a dusty surface until wetness reaches **`0.5`**. Waking empties the cloth/balcony and releases **one pooled `Drip`**.
3. **Falling Drip & Telegraph (`Drip`, `DripAnchor`, `DripTelegraph`):** The drip follows hand-placed `DripAnchor` chains downward (e.g., Balcony Lip → Hanging Cloth → Ground), repaints every crossed surface, paints any character it hits once per body, and displays a soft colour-matched landing disc on the ground at least **`0.4 s`** before impact.

### 2. Well Refilling & Reloading
* Standing inside the **Central Well** refills your Classic pichkari tank and carried water balloons in **`2.0 s`**.
* Pressing **`R`** pumps pressure on Pump-Action/Pressure-Tank guns, reloads Syringe Pichkari (`+50%`), or refills active Water Weapons (`1–10`) and Colour Weapons (`11–26`).

### 3. "Bura na mano" Forgiveness Emote (`F`)
* Pressing **`F`** (or Gamepad North) within **`3.0 s`** of painting someone triggers `"Bura na mano"`, awards **`+10` Joy to both** characters via `HitKind.Forgiveness`, and makes nearby bots sometimes respond with a dance.

### 4. Secret Colour War Rules (`MissionDirector`)
* **Secret Target Ring:** Everyone is assigned 1 secret target (`TargetAssignmentSystem`); when you tag your target out, you inherit their next target and weapon card.
* **Weapon Rule Cards (`WeaponRuleType`):**
  * *Dry Gulal on Cheek* — Gulal Pouch hitting `Head`.
  * *Water Spray on Back* — Pichkari hitting `Torso`.
  * *Water Balloon Splash / The Splash Zone* — Water Balloon hitting below `Head`.
  * *The Whisper (Stealth)* — Gulal Pouch from behind target.
  * *The Handshake (Deception)* — Gulal Pouch within `2.2 m`.
  * *The Sniper (Range)* — Pichkari hitting `Torso` from `≥ 3.05 m`.
  * *The Saboteur (Trap)* — Target triggers your coated `Saboteur_ThandaiCup` prop (`E`).
* **Strict No-Face-Spray Rule:** Water tools (`Pichkari`, `WaterBalloon`, `Bucket`) hitting `Head` are blocked (`BlockedByNoFaceSpray`).
* **Safe Zones:** Players inside the `Central Well` ring (`3.2 m` radius) are shielded (`BlockedBySafeZone`) unless a **Safe Zone Lockdown** event is active.
* **Self-Defense Freeze:** Splashing your own assigned hunter freezes them (`30 s` default in `MissionDirector`) so you can escape without eliminating them.
* **Dynamic Events (`FestivalEventDirector`):** **Bounty Alert** (random target taggable with any weapon for a Shield Token), **Double Agent** (win by surviving into the final 3), **Safe Zone Lockdown**, **Weapon Swap** (trade cards with closest rival), and **The Purge** (final 4 free-for-all; `HasCleanForeheadOrBack` checks `Head` or `Torso` cleanliness).

### 5. Classic Scoring Rules (`ScoreRules` & `Rules.md`)
* **Rang:** `+10` direct hit (max once per `(attacker, target)` per `1.0 s`); `+20 / +25 / +30` drip hit for `1 / 2 / 3+` surfaces crossed.
* **Splash:** `+5` per distinct `(other character, body zone)` painted + `+5` per distinct surface coloured.
* **Joy (Personal):** `+15` drip hit · `+20` one burst/drip hitting 2+ characters (once) · `+5` waking someone else's dust · `+10` both on Forgiveness (`F` within `3 s`) · `+2` painting yourself.
* **Joy Meter (Shared `0–100`):** Rises by **half** of every personal Joy award.
* **Style:** Rounded metres travelled (throw or drip path) + `+5` per surface crossed. Photo Finale frames the highest-Style contestant (tie-breaker: most painted zones).

---

## 4. How to Play — Step by Step

### Step 1: Main Menu Setup
1. Launch **`MainMenu.unity`**.
2. *(Optional)* Click **LOADOUT (33 ITEMS)** to browse the 7 categories and click **EQUIP** on any Water Weapon (`1–10`) or Colour Weapon (`11–26`) you want to start with.
3. *(Optional)* Open **SETTINGS** to adjust Master/Music/Effects volume, Mouse Sensitivity, UI Scale (`85%–125%`), Graphics Quality, Fullscreen, or **Reduced Screen FX**.
4. Click **PLAY** (or press `Enter`) to open **Select Experience**.

### Step 2: Pick Your Starting Experience
* **To learn the controls first:** Choose **INTERACTIVE TUTORIAL (9 STEPS)** or **EQUIPMENT TEST RANGE (ALL 33 ITEMS)**.
* **To play short focused goals:** Click **TRIAL: ...** on the **MODE 3: COLOUR CHALLENGES** card to pick a trial, then click **START CHALLENGE**.
* **To play the courtyard dust/drip Holi game:** Click **PLAY FESTIVAL CHAOS** (**Mode 2**).
* **To play the stealth ruleset:** Click **PLAY SECRET WAR** (**Mode 1**).

### Step 3: Playing Inside Courtyard
1. **Click once inside the game window** to lock the mouse cursor so mouse movement rotates the camera and Left Click fires (`Esc` or `P` opens Pause and frees the cursor).
2. **Switch your ink colour** anytime with **`X`** (`Magenta → Yellow → Blue → Green`).
3. **Fire & Swap Weapons:**
   * **Left Click** uses your active Water Weapon (`1–10`) or Colour Weapon (`11–26`).
   * Hold **`RMB`** to zoom/aim carefully (and preview balloon throw arcs).
   * Press **`Q`** or **Mouse Scroll** to cycle Water Weapons (`1–10`).
   * Press **`[` / `]`** to cycle Colour Weapons (`11–26`).
   * Press **`Tab`** to open the full 33-item Loadout menu mid-match.
   * Press **`1`–`4`** to switch Classic tools (Gulal Pouch, Pichkari, Water Balloon, Bucket Dump).
4. **Watch `Cloth_02` (Festival Chaos):** Look for the glowing pre-dusted cloth near spawn and spray it with water to trigger your first falling colour drip.
5. **Saboteur Cup (`Secret Colour War`):** Walk up to the **`Saboteur_ThandaiCup`** cylinder near the Central Well (`x=2.8, z=-3.5`) and press **`E`** to coat it with gulal; press **`M`** or **`F9`** to start/restart Secret Colour War.

### Complete Controls Reference

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| **Move** | `W A S D` / Arrow Keys | Left Stick |
| **Look / Aim Camera** | Mouse Move *(click viewport once to lock)* | Right Stick |
| **Aim Zoom / Pump / High-Output** | Hold `Right Mouse Button` | `Left Trigger` |
| **Fire / Throw / Spray** | `Left Mouse Button` | `Right Trigger` |
| **Sprint / Crouch / Jump** | `Left Shift` / `Left Ctrl` / `Space` | Left Stick Press / `East (B)` / `South (A)` |
| **Swap Camera Shoulder** | `C` | Right Stick Press |
| **Pump / Reload / Refill** | `R` *(or stand in Central Well for `2 s`)* | `West (X)` |
| **Cycle Water Weapons (`1–10`)** | `Q` or Mouse Scroll Wheel | — |
| **Cycle Colour Weapons (`11–26`)** | `[` and `]` | — |
| **Switch Classic Tools (`1–4`)** | `1`, `2`, `3`, `4` | `LB` / `RB` |
| **Open 33-Item Loadout** | `Tab` | — |
| **Switch Active Ink Colour** | `X` *(Magenta / Yellow / Blue / Green)* | — |
| **Wearables Cycle / Unequip / Whistle** | `G` / `H` / `V` | — |
| **Emote ("Bura na mano")** | `F` | `North (Y)` |
| **Start/Restart Secret War / Coat Cup / Pickup Ball** | `M` or `F9` / `E` | — |
| **Advance Tutorial Step (Safeguard)** | `N` | — |
| **Pause** | `Escape` or `P` | `Start` |

---

## 5. Honest Caveats & Current Wiring Gaps (Observed in Code)

If something feels unresponsive or confusing when testing right now, these are the exact code-level reasons verified directly in the scripts:

1. **Three overlapping weapon/tool controllers run on `Player` in `Courtyard`:**
   * `ToolController` (`1–4`), `WaterWeaponBehavior` (`Q` / Scroll), and `ColourWeaponController` (`[` / `]`) all attach to `Player`.
   * `WaterWeaponBehavior` properly defers `LMB` when `ColourWeaponController.IsActive` is true, **but** `ToolController`'s active Classic slot (`GulalPouchThrower` by default) also reads `ConsumeThrowPressed()` and `ConsumeToolCycleDelta()` in `Update()`. As a result, `1–4` Classic tools and Weapons `1–26` can double-trigger on `LMB` / Mouse Scroll.
2. **Hits paint visually without yet bridging into `Scoreboard` or `MissionDirector` automatically:**
   * Weapon streams, pouches, balloons, buckets, and drips call `IPigmentTarget` (`ColorBody` / `PigmentLayer`), so kurtas and cloths visibly paint and drips fall.
   * `ColourChallengeDirector` tracks `WaterWeaponBehavior.OnStreamImpact` & `MissionDirector.OnTagEvaluated`, and `EmoteController` (`F`) records `HitKind.Forgiveness` into `Scoreboard`.
   * However, normal direct/drip hits do **not** yet emit `HitEvent`s to `Scoreboard` (for classic Rang/Splash/Joy/Style numbers) or automatically call `MissionDirector.ProcessTagAttempt(...)` (currently called only by `SaboteurProp.TryTrigger` and unit tests).
3. **Modular Secret War & Expanded AI scripts are not yet attached by `SecretWarBootstrap`:**
   * `MatchDirector`, `FestivalEventDirector` (Bounty/Lockdown/Weapon Swap/Purge/Double Agent scheduler), `AIStateController`, `AICombatBrain`, `AIStealthBrain`, and `ColorImpactSystem` are implemented and EditMode-tested, but `SecretWarBootstrap.WireSystems()` does not yet spawn or wire them onto `Courtyard` objects (Courtyard bots currently run `BotBrain`).
4. **Main Menu Loadout Wearables (`27–33`):**
   * `FestivalUIBootstrap.SetupMainMenu` passes `null` for `WearableEquipmentController` (since the player rig only exists in `Courtyard`). Water (`1–10`) and Colour (`11–26`) choices persist via `PlayerPrefs` into `Courtyard`, whereas Wearables (`27–33`) must be equipped inside `Courtyard` (`Tab` or `G`) to persist.
5. **Working Tree & Live Verification State:**
   * There are `30` modified files and `7` untracked files/folders currently uncommitted (`feature/secret-colour-war`), and `Builds/` does not currently exist on this branch.
   * Live Unity Editor compilation, Unity Console check, Play Mode across all 5 modes/33 items, Profiler metrics, and EditMode Test Runner execution (`84` test cases across `13` files) remain to be run inside the interactive Unity Editor (`ExitCode: 198` blocks headless batchmode).
