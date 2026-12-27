# Rang Barse

> **Bura na mano, Holi hai.**

A sunlit third-person Holi courtyard game built in **Unity (URP)**. No health bars, no kills, no damage — only **Rang, Splash, Joy, and Style**, ending with a framed photograph of the courtyard.

Dust hanging saris and balcony lips with dry gulal. Wake them with a pichkari stream, water balloons, or a rooftop bucket dump. Watch the pigment cascade down through hand-placed anchors to the ground and turn a white-kurta courtyard into a festival.

---

## Core Features

### 1. Signature Dust & Drip System (No Fluid Simulation)
- **`PigmentLayer`:** Holds dry dust (`0..1`) with one colour and one owner (latest thrower wins). Visually grainy and matte, scaling visibly as dust builds up.
- **`DripAnchor` Chains:** Hand-placed ordered links down from both balcony lips (`North`, `West`) through all **8 hanging cloths** to ground terminal anchors, with directional Scene gizmos.
- **Pooled `Drip`:** Travels the anchor chain with a falling ribbon and trail, records path length and `surfacesCrossed`, repaints every surface it crosses, paints each `ColorBody` it touches **at most once**, and ends in a ground splash.
- **`DripTelegraph`:** Soft pigment-coloured disc at the predicted landing point shown **at least `0.4 s` before arrival** (lengthens the first segment if a fall is too short). No red warning flashes.

### 2. Four Tools & Central Well
All tools share one `IPigmentTarget` interface implemented by both `ColorBody` and `PigmentLayer`:

| Slot | Tool | Behaviour |
|---|---|---|
| `1` | **Gulal Pouch** | Ballistic aim-converged arc, `0.45 s` cooldown, adds `0.34` dry dust, unlimited |
| `2` | **Pichkari** | Held stream, `4 s` tank, `2.0` wetness/s, direct-hits characters |
| `3` | **Water Balloon** | Pooled `Rigidbody` arc, `4` carried, `1.1 s` cooldown, `1.0` wetness, line-of-sight burst radius (can splash the thrower) |
| `4` | **Bucket Dump** | `0.7 s` windup (cancelled on tool switch), `6 s` cooldown, `1.0` wetness, `4.4 × 4.4 × 4.4 m` volume below & in front, subtle camera tilt |

Standing inside the **central well** refills both the pichkari tank and carried water balloons in **`2 s`**.

### 3. Six-Zone Paintable Bodies
Every character (`You`, `Cousin`, `Mira`, `Uncle`) wears six paintable white kurta zones:
`Head` · `Torso` · `LeftArm` · `RightArm` · `LeftLeg` · `RightLeg`

### 4. Three NavMesh Bots (Same Tools & Cooldowns as the Player)
Baked across the ground, both staircases, and both balconies (`Courtyard_NavMesh.asset`):
- **Cousin** (Yellow) — keeps distance and throws water balloons.
- **Mira** (Blue) — dusts hanging cloths, then wakes them with her pichkari when someone walks below.
- **Uncle** (Green) — climbs the stairs to a balcony vantage point for bucket dumps during Festival.

All bots use pouch-only in Dust phase, refill at the well, step off landing telegraph discs after a `0.3 s` reaction delay, have human-like aim error, never chase one target for more than `4 s`, repath if stuck for `2 s`, and do a small celebration dance after a good hit.

### 5. Match Flow & Song Phases
Driven by `GameManager` (`Menu`, `Dust`, `Water`, `Festival`, `Photo`, `Results`) and `SongDirector`:

| Phase | Time | Tools Unlocked | Notes |
|---|---|---|---|
| **Dust** (`धूल`) | `0–45 s` | Pouch only | Teaching hints; dry dust waits to wake |
| **Water** (`पानी`) | `45–135 s` | + Pichkari, + Balloon | Early Festival triggers if Joy meter is full (**never before `105 s`**) |
| **Festival** (`बरसात`) | `135–180 s` | + Bucket | Colour rain starts; drips travel **`1.5×` faster** |
| **Photo** | `180 s` | Locked | Finale camera dollies toward highest **Style** (tie: most painted zones), captures HUD-free `RenderTexture`, gold frame, `1 s` white-kurta ghost (skippable after `1.5 s`) |
| **Results** | Post-photo | — | Album sheet with captured photo, staggered count-up, bot chips, marigold petals on row leaders, clean **Rematch** reset (no scene reload) |

The UI never displays a numeric countdown clock.

---

## Scoring Rules

Implemented in pure C# (`RangBarse.Core.ScoreRules`, `Scoreboard`, `JoyMeter`):

| Category | Rule |
|---|---|
| **Rang** | Direct hit: **+10** (max once per `(attacker, target)` per `1.0 s`). Drip hit: **+20 / +25 / +30** for **1 / 2 / 3+** `surfacesCrossed`. |
| **Splash** | **+5** per distinct `(other character, zone)` pair painted, plus **+5** per distinct surface coloured. |
| **Joy** (personal) | Drip hit: **+15** · One drip/burst hitting 2+ characters: **+20** (once) · Waking someone else's dust: **+5** · Forgiveness: **+10 to both** · Painting yourself: **+2**. |
| **Joy Meter** (shared) | `0–100`; rises by **half** of every personal Joy award. |
| **Style** | Rounded metres travelled (throw or drip path) + **5 per surface crossed**. |

---

## Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | `WASD` / Arrow keys | Left stick |
| Look | Mouse (click to lock cursor) | Right stick |
| Jump | `Space` | South button (`A` / Cross) |
| Throw / Spray / Dump | Left click (hold for Pichkari) | Right trigger |
| Switch tool | `1–4` or scroll wheel | Left / Right bumpers |
| Pause | `Escape` / `P` | `Start` |
| Skip Photo finale (after `1.5 s`) | `Space` / `Enter` / Left click | — |

---

## Project Structure

```text
Assets/_RangBarse/
  Data/        # GameTuning, BotPersonality assets, RangBarseInput, Courtyard_NavMesh, UITheme
  Materials/   # Graybox courtyard, kurta, dust grain, and bot headband materials
  Prefabs/
  Scenes/      # Courtyard.unity (first build scene), MainMenu.unity
  Scripts/
    AI/        # BotBrain, BotPersonality, BotRole, BotState, NavMeshBootstrap
    Audio/
    Color/     # ColorBody, PigmentLayer, DripAnchor, Drip, DripPath, DripTelegraph, ColourRainController, IPigmentTarget
    Core/      # GameManager, SongDirector, GameTuning, ScoreRules, Scoreboard, JoyMeter, HitEvent
    Player/    # PlayerInputReader, ThirdPersonMotor, OverTheShoulderCamera
    Tools/     # ToolController, GulalPouch*, PichkariTool, WaterBalloon*, BucketDumpTool, WellRefillZone
    UI/        # UITheme, UISpriteFactory, SongRingView, ToolTrayView, BodyDiagramView, JoyDholView, AimRingView, HintPlateView, ScoreToastPool, BotNameplateManager, PhotoFinaleController, ResultsScreenView
  Tests/       # EditMode NUnit tests (32/32 passing)
Documentation/ # Rules.md (locked authority), GameDesign.md, UIDesign.md, Progress.md, AssetCredits.md
Tools/
  hindi_sprites.html  # Baloo 2 HTML5 canvas exporter for transparent Hindi PNG sprites
```

---

## Testing & Verification

- **EditMode Tests:** Open `Window → General → Test Runner → EditMode` and run all tests:
  - `ColorBodyTests` (11 tests) — six zones, initial white state, local/world hit mapping, paint/repaint events, reset.
  - `PigmentAndDripTests` (7 tests) — dust clamping, owner replacement, wake threshold (`0.5`), emptying after wake, `surfacesCrossed`, cycle safety, minimum `0.4 s` telegraph lead time.
  - `ScoreRulesTests` (14 tests) — every scoring line, `1.0 s` direct-hit cooldown, self-hits, drip woken by someone else, multi-hit bonus once, forgiveness, Style, and shared Joy meter halving/clamping.
- **Total:** `32 / 32` EditMode tests passing.

---

## Hindi Typography

Devanagari is **never rendered with TextMeshPro** to avoid broken Hindi shaping. Every Hindi string (`रंग बरसे`, `धूल`, `पानी`, `बरसात`, `एक साँस`, etc.) is exported as a transparent PNG sprite using **Baloo 2** via [`Tools/hindi_sprites.html`](Tools/hindi_sprites.html) and assigned to UI sprite slots.

---

## Current Status & Known Limitations

- Graybox courtyard geometry (no final environment art pass yet).
- Audio clips for dhol, splashes, and camera shutter are not yet populated (event hooks such as `PhotoFinaleController.OnShutterFired` are wired and ready).
- Hindi PNG sprites can be exported via `Tools/hindi_sprites.html` and dropped into `Assets/_RangBarse/Sprites/Hindi/`.
- First-time Windows 64-bit standalone builds compile compute shaders from `com.unity.ai.inference`, which takes several minutes.

---

## Credits & Licenses

- **Engine:** Unity (Universal Render Pipeline, New Input System, AI Navigation / NavMesh).
- **Fonts** (SIL Open Font License 1.1 — see [`Documentation/AssetCredits.md`](Documentation/AssetCredits.md)):
  - **Baloo 2** — pre-rendered Hindi PNG sprites (`Tools/hindi_sprites.html`).
  - **Fraunces** — Latin display & score numbers.
  - **Source Sans 3** — Latin UI body & labels.
- **Source code:** MIT License (`Copyright (c) 2026 Shivangi Gupta`).

---

## AI Disclosure

Code scaffolding, documentation updates, and Unity Editor automation were assisted by an AI coding agent (**Antigravity** / Gemini). All design decisions, playtesting, verification, and git commits were directed and approved by the author.
