# 🎨 Rang Barse

**Play now:** _Add your itch.io / Web build URL here once published_ · **Windows 64-bit:** `Builds/rang-barse.zip` (built locally, not committed)

> **Bura na mano, Holi hai.**

---

## 1. 🌟 Overview & Objectives

**Rang Barse** is a sunlit third-person **Holi courtyard game** built in **Unity (URP)**. There are **no health bars, no kills, no deaths, and no damage** — only **Rang, Splash, Joy, and Style**.

Your objective is simple and joyful:
- **Dust** hanging saris and balcony lips with dry **gulal** powder so it sticks and waits.
- **Wake** dusty surfaces with a **pichkari** stream, **water balloons**, or a rooftop **bucket dump**.
- **Chain drips** across multiple surfaces (balcony lip → hanging cloth → ground) so gravity paints the courtyard for bigger **Rang** and **Style** scores.
- **Share the festival** with **3 bots** (`Cousin`, `Mira`, `Uncle`) and end every match with a **framed courtyard photograph** of the player with the highest **Style** (tie-breaker: most painted zones).

---

## 2. 🪔 Festival Theme

Inspired by a **North Indian haveli on Holi morning**:
- Warm ochre sandstone walls, cream lime-plaster courtyard stone, terracotta trim, and rosewood stage.
- **Marigold toran strings** draped along both balconies.
- **Four gulal bowls** (magenta, yellow, blue, green) and a **dhol on a wooden stand** on the stage.
- **White kurtas** as sacred blank canvases that gradually fill with pigment across six body zones.
- **Bilingual festival voice:** Hindi phrases (`रंग बरसे`, `धूल`, `पानी`, `बरसात`, `एक साँस`) are exported as crisp **transparent PNG sprites** using **Baloo 2** via [`Tools/hindi_sprites.html`](Tools/hindi_sprites.html) — Devanagari is **never** rendered with TextMeshPro.

---

## 3. ✨ Features & Mechanics

### 💧 Signature Dust & Drip System (No Fluid Simulation)
- **`PigmentLayer`:** Stores dry dust (`0..1`) with **one colour** and **one owner** (latest thrower wins). Visually grainy and matte, scaling visibly with dust amount. Wakes at **`0.5` wetness**, empties the surface, and releases **one drip**.
- **`DripAnchor`:** Hand-placed ordered links guiding drips from **both balcony lips** (`North`, `West`) down through all **8 hanging cloths** to ground terminal anchors, with directional Scene gizmos.
- **Pooled `Drip`:** Travels the anchor chain with a falling ribbon and trail, records path length and `surfacesCrossed`, repaints every surface it crosses, paints each `ColorBody` it touches **once**, and ends in a ground splash.
- **`DripTelegraph`:** Soft pigment-coloured disc at the predicted landing point shown **at least `0.4 s` before arrival** (lengthens the first segment if a fall is too short). No red warning flashes.
- **`GuidedFirstDrip`:** Pre-dusts `Cloth_02` near spawn at match start (and after Rematch) with a soft pulsing marigold guide glow so a first drip happens within 30 s.

### 🧰 Four Tools & Central Well
All tools share one **`IPigmentTarget`** interface implemented by both `ColorBody` and `PigmentLayer`:

| Key | Tool | Mechanics |
|---|---|---|
| `1` | **Gulal Pouch** | Ballistic aim-converged arc, `0.45 s` cooldown, adds `0.34` dry dust, unlimited |
| `2` | **Pichkari** | Held water stream, `4 s` tank, `2.0` wetness/s, direct-hits characters |
| `3` | **Water Balloon** | Pooled `Rigidbody` arc, `4` carried, `1.1 s` cooldown, `1.0` wetness, line-of-sight burst (**can splash the thrower**) |
| `4` | **Bucket Dump** | `0.7 s` windup (cancelled by switching tools), `6 s` cooldown, `1.0` wetness, `5.0 × 4.8 × 5.0 m` water volume below & in front, tiny camera tilt |
| ⛲ | **Central Well** | Standing inside refills both the pichkari tank and carried balloons in **`2 s`** |

### 👕 Six-Zone Paintable Bodies
Every character (`You`, `Cousin`, `Mira`, `Uncle`) wears six paintable kurta zones:
`Head` · `Torso` · `LeftArm` · `RightArm` · `LeftLeg` · `RightLeg`
All zones start white. Colours carry **no stat effects**.

### 🤖 Three NavMesh Bots (Same Tools & Cooldowns as You)
Single continuous `NavMesh` baked across ground, both staircases, and both balconies (`Courtyard_NavMesh.asset`):
- **Cousin** (Yellow) — keeps distance and throws water balloons.
- **Mira** (Blue) — dusts hanging cloths, then wakes them with her pichkari when someone walks below.
- **Uncle** (Green) — climbs the stairs to a balcony vantage point for bucket dumps during Festival.

All bots use pouches only in Dust phase, refill at the well, step off telegraph discs after a `0.3 s` reaction delay, have human-like aim error, cap chasing at `4 s`, repath if stuck for `2 s`, and do a small hop/spin dance after a good hit.

### 🎵 Match Flow & Song Phases
No numeric countdown clock is ever shown on the HUD.

| Phase | Time | Tools Unlocked | What Happens |
|---|---|---|---|
| **Dust** (`धूल`) | `0–45 s` | Pouch only | Teaching hints; dry dust waits to wake |
| **Water** (`पानी`) | `45–135 s` | + Pichkari, + Balloon | Early Festival allowed if Joy meter is full (**never before `105 s`**) |
| **Festival** (`बरसात`) | `135–180 s` | + Bucket | Colour rain starts; drips travel **`1.5×` faster** |
| **Photo** | `180 s` | Locked | Finale camera dollies toward highest **Style** (tie: most painted zones), captures HUD-free `960×540` `RenderTexture`, gold frame, `1 s` white-kurta ghost (skippable after `1.5 s`) |
| **Results** | Post-photo | — | Album sheet with photo, staggered count-up, bot chips, marigold petals on row leaders, clean **Rematch** reset (no scene reload) |

### 🏆 Scoring Table (`Rules.md` / `ScoreRules.cs`)

| Category | Rule |
|---|---|
| **Rang** | Direct hit: **+10** (max once per `(attacker, target)` per `1.0 s`). Drip hit: **+20 / +25 / +30** for **1 / 2 / 3+** `surfacesCrossed`. |
| **Splash** | **+5** per distinct `(other character, zone)` pair painted, plus **+5** per distinct surface coloured. |
| **Joy** (personal) | Drip hit: **+15** · One drip/burst hitting 2+ characters: **+20** (once) · Waking someone else's dust: **+5** · Forgiveness (`F` / gamepad North within `3 s`): **+10 to both** · Painting yourself: **+2**. |
| **Joy Meter** (shared) | `0–100` (float so odd halves never truncate); rises by **half** of every personal Joy award. |
| **Style** | Rounded metres travelled (throw or drip path) + **5 per surface crossed**. |

---

## 4. 🛠️ Technology Stack

- **Engine:** Unity (Universal Render Pipeline / URP)
- **Language:** C# (pure C# scoring rules, object pooling, New Input System, built-in AI Navigation / NavMesh)
- **UI:** Unity uGUI (`1920×1080` `CanvasScaler`, `match = 0.5`), procedural cut-paper silhouettes, pre-rendered Devanagari PNG sprites (`Tools/hindi_sprites.html`)
- **Testing:** NUnit EditMode tests (`32/32` passing as of P15)
- **Targets:** Windows 64-bit standalone & WebGL (`Gzip` with Decompression Fallback, custom 16:9 template with Fullscreen button)

---

## 5. 🏗️ Architecture & Project Structure

```mermaid
flowchart LR
    T["Tool Hit (Pouch / Pichkari / Balloon / Bucket)"] -->|IPigmentTarget| P["PigmentLayer (Dust 0..1)"]
    P -->|Wet >= 0.5| D["Pooled Drip (DripAnchor Chain)"]
    D -->|Overlaps| B["ColorBody (6 Kurta Zones)"]
    T -->|Direct Hit| B
    D -->|HitEvent| S["ScoreRules -> Scoreboard & JoyMeter"]
    B -->|OnZonePainted| S
    S --> UI["Match HUD / Toasts / Photo Finale / Results"]
```

```text
Assets/
  WebGLTemplates/RangBarse16x9/  # Custom 16:9 template with Fullscreen button
  _RangBarse/
    Data/         # GameTuning, BotPersonality assets, RangBarseInput, Courtyard_NavMesh, UITheme, Courtyard_VolumeProfile
    Materials/    # Haveli courtyard, kurta, dust grain, Holi props, bot headbands
    Scenes/       # Courtyard.unity (first build scene), MainMenu.unity
    Scripts/
      AI/         # BotBrain, BotPersonality, BotRole, BotState, NavMeshBootstrap
      Audio/      # AudioManager (3 music layers + 7 SFX slots, awaiting user audio)
      Color/      # IPigmentTarget, ColorBody, PigmentLayer, DripAnchor, Drip, DripPath, DripTelegraph, ColourRainController, AmbientGulalMotes, GuidedFirstDrip, VisualArtFallback
      Core/       # GameManager, SongDirector, GameTuning, ScoreRules, Scoreboard, JoyMeter, HitEvent, MatchPhase
      Player/     # PlayerInputReader, ThirdPersonMotor, OverTheShoulderCamera, ProceduralCharacterAnimator
      Tools/      # ToolController, GulalPouch*, PichkariTool, WaterBalloon*, BucketDumpTool, WellRefillZone, EmoteController
      UI/         # UITheme, UISpriteFactory, SongRingView, ToolTrayView, BodyDiagramView, JoyDholView, AimRingView, HintPlateView, ScoreToastPool, BotNameplateManager, DripToastBridge, PhotoFinaleController, ResultsScreenView, HomeMenuView, PauseMenuView, SimpleOverlayPanel, QuitConfirmView, UIButtonSquash
    Tests/        # EditMode NUnit tests (ColorBodyTests, PigmentAndDripTests, ScoreRulesTests)
Documentation/    # Rules.md (locked authority), GameDesign.md, UIDesign.md, Progress.md, AssetCredits.md, AssetSetup.md
Tools/
  hindi_sprites.html  # Baloo 2 HTML5 canvas exporter for transparent Hindi PNG sprites
```

---

## 6. 🚀 Installation & Execution

### Playing
- **Windows:** Extract `Builds/rang-barse.zip` and run `RangBarse.exe`.
- **Web:** Open the hosted WebGL build (or serve `Builds/Web/` over a local HTTP server). Click **Fullscreen** for best experience.

### Controls
| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | `WASD` / Arrow keys | Left stick |
| Look | Mouse (click to lock cursor) | Right stick |
| Jump | `Space` | South button (`A` / Cross) |
| Throw / Spray / Dump | Left click (hold for Pichkari) | Right trigger |
| Switch tool | `1–4` or scroll wheel | Left / Right bumpers |
| "Bura na mano" emote | `F` | North button (`Y` / Triangle) |
| Pause | `Escape` / `P` | `Start` |
| Skip Photo finale (after `1.5 s`) | `Space` / `Enter` / Left click | — |

### Building from Source
1. Clone this repository and open the root folder in **Unity Hub**.
2. _(Optional)_ Import licensed third-party packs listed in [`Documentation/AssetSetup.md`](Documentation/AssetSetup.md) into `Assets/ThirdParty/`. Without them, the game runs cleanly with graybox visuals via `VisualArtFallback`.
3. Open `Assets/_RangBarse/Scenes/Courtyard.unity` and press **Play**.
4. To export Hindi PNG sprites, open [`Tools/hindi_sprites.html`](Tools/hindi_sprites.html) in a browser, click **Download All PNGs**, and place them in `Assets/_RangBarse/Sprites/Hindi/`.
5. To run tests: **`Window → General → Test Runner → EditMode → Run All`**.

---

## 7. 📸 Screenshots & Drip Recording

> _Screenshots and a GIF of a balcony-to-cloth drip chain go in `Documentation/Media/` (not yet captured in this automated session):_
> - `Documentation/Media/courtyard_overview.png` — sunlit haveli courtyard with marigold torans & gulal bowls
> - `Documentation/Media/drip_chain.gif` — balcony dust waking into a ribbon drip with soft landing disc
> - `Documentation/Media/photo_finale_results.png` — framed courtyard photograph & Results album page

---

## 8. 🙏 Credits, Licences & AI Disclosure

- **3D Art Notice:**
  > 3D art uses Synty Studios assets under licence. They are not included in this repository and are not covered by the MIT licence. To build from source, obtain the packs listed in Documentation/AssetSetup.md and import them into Assets/ThirdParty. Without them the game runs with graybox visuals.
- **Fonts** (SIL Open Font License 1.1 — see [`Documentation/AssetCredits.md`](Documentation/AssetCredits.md)):
  - **Baloo 2** — pre-rendered Hindi PNG sprites (`Tools/hindi_sprites.html`)
  - **Fraunces** — Latin display & score numbers
  - **Source Sans 3** — Latin UI body & labels
- **Audio:** Clip slots are wired on `AudioSystem → AudioManager` and awaiting user-supplied openly licensed files (no sources, authors, or licences were invented).
- **Source Code:** MIT License (`Copyright (c) 2026 Shivangi Gupta`).
- **AI Assistance:** This project honestly used AI assistance (**Google Antigravity**) for C# code scaffolding, refactoring, documentation drafting, and Unity Editor automation. All creative direction, rules, testing, and git commits were directed and approved by the author.
