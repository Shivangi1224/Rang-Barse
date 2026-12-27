# Rang Barse

**Bura na mano, Holi hai.**

A sunlit Holi courtyard game built in Unity (URP) where pigment wakes with water and gravity finishes the painting. Dust hanging cloths and balcony lips with dry gulal, wake them with a pichkari stream, water balloons, or a rooftop bucket dump, and watch colour drips cascade down to the ground.

No health bars, no kills, no damage — only **Rang, Splash, Joy, and Style**, ending with a photograph of the courtyard.

## What Works

- Third-person courtyard (30×30 m graybox haveli: ground, walls, North/West balconies, stairs, central well, stage, 8 hanging cloths).
- Six-zone paintable `ColorBody` (`Head`, `Torso`, `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`) for the player (`You`) and 3 bots (`Cousin`, `Mira`, `Uncle`).
- **Signature dust & drip system:**
  - `PigmentLayer` dry grainy matte dust (`0..1`, one colour, latest owner wins).
  - Hand-placed `DripAnchor` chains on all 8 cloths and both balcony lips down to the ground.
  - Pooled `Drip` ribbons/trails repainting crossed surfaces, hitting each `ColorBody` once, and ending in a splash.
  - Soft colour-matched `DripTelegraph` ground disc appearing at least `0.4 s` before arrival.
- **Four tools** sharing one `IPigmentTarget` interface:
  - `1` Gulal Pouch (ballistic aim convergence, `0.45 s` cooldown, `0.34` dust).
  - `2` Pichkari (`4 s` tank, held stream, `2.0/s` wetness).
  - `3` Water Balloon (pooled rigidbody arc, `4` carried, `1.1 s` cooldown, line-of-sight burst including self-splash).
  - `4` Rooftop Bucket Dump (`0.7 s` windup cancelled on switch, `6 s` cooldown, large volume below/front).
  - Central well refills tank and balloons in `2 s`.
- **Three NavMesh bots** using the exact same tool components and cooldowns as the player:
  - **Cousin** (yellow): keeps distance and throws water balloons.
  - **Mira** (blue): dusts hanging cloths, then wakes them when someone walks below.
  - **Uncle** (green): climbs the stairs to the balcony for bucket dumps during Festival.
- **Match flow & scoring:**
  - `SongDirector` (`0–45 s` Dust, `45–135 s` Water, `135–180 s` Festival with colour rain and `1.5×` faster drips; early Festival at full Joy meter never before `105 s`).
  - Pure C# `ScoreRules`, `Scoreboard`, and shared `JoyMeter` (32/32 EditMode tests passing).
  - Full `1920×1080` `CanvasScaler` Match HUD, Photo Finale (`RenderTexture` capture without HUD, gold frame, `1 s` white-kurta ghost), Results album screen, and clean `Rematch` reset without reloading.

## Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | `WASD` / Arrow keys | Left stick |
| Look | Mouse (click to lock cursor) | Right stick |
| Jump | `Space` | South button (`A`/`Cross`) |
| Throw / Spray / Dump | Left click (hold for Pichkari) | Right trigger |
| Switch tool | `1–4` or scroll wheel | Left / Right bumpers |
| Pause | `Escape` / `P` | `Start` |

## Credits & Licenses

- **Engine:** Unity (URP, New Input System, built-in AI Navigation/NavMesh).
- **Fonts (openly licensed, see `Documentation/AssetCredits.md`):**
  - **Baloo 2** (SIL OFL 1.1) — pre-rendered Hindi PNG sprites via `Tools/hindi_sprites.html` (Devanagari is never rendered with TextMeshPro).
  - **Fraunces** (SIL OFL 1.1) — Latin display & numbers.
  - **Source Sans 3** (SIL OFL 1.1) — Latin UI body & labels.
- **Source code:** MIT License (`Copyright (c) 2026 Shivangi Gupta`).

## AI Disclosure

Code scaffolding, documentation edits, and Unity Editor automation were assisted by an AI coding agent (**Antigravity** / Gemini). All design decisions, playtesting, verification, and git approvals were performed by the author.
