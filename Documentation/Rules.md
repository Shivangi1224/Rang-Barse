# Rang Barse — Locked Rules

> **Authority:** This document **OVERRIDES** both [GameDesign.md](GameDesign.md) and [UIDesign.md](UIDesign.md) wherever they differ. If a mechanic, number, name, or constraint conflicts with either design doc, follow this file.

## Players

- Local player: `"You"` — **magenta**
- Bots:
  - `"Cousin"` — **yellow**
  - `"Mira"` — **blue**
  - `"Uncle"` — **green**
- Colour has **no stat effects**.
- **No health, death, kills, or damage anywhere**, including in code names, variable names, comments, UI copy, or logs.

## Body

- **6 zones:** `Head`, `Torso`, `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`.
- All zones start **white**.

## Match

- Total duration: **180 s**.
- **Dust (0–45 s):** pouch only.
- **Water (45–135 s):** +pichkari, +balloon.
- **Festival (135–180 s):** +bucket, colour rain, drips travel **1.5× faster**.
- A full Joy meter may start Festival **early**, but **never before 105 s**.
- The match still **ends at 180 s**.
- The **UI never shows numeric time**.

## Dust

- A surface holds dust in the range `0..1` with **one colour** and **one owner** (latest thrower wins).
- A pouch hit adds **0.34** dust.
- Wetness needed to wake a dusty surface is **0.5**.
- Wetness rates / amounts:
  - **Pichkari:** `2.0` wetness per second
  - **Balloon:** `1.0` wetness
  - **Bucket:** `1.0` wetness
- Waking **empties the surface** and releases **one Drip**.

## Drip

- Follows hand-placed `DripAnchor` points downward (e.g. balcony lip, sari, ground), about **0.6 s per floor** (1.5× faster during Festival).
- `surfacesCrossed` = number of anchors passed, **including the source**.
- A ground disc in the drip's colour appears **at least 0.4 s before arrival**.

## Scoring

### Rang
- Direct hit: **10**, at most **once per target per second per attacker**.
- Drip hit: **20 / 25 / 30** for **1 / 2 / 3+** `surfacesCrossed`.

### Splash
- **5** per distinct `(other character, zone)` pair painted.
- Plus **5** per distinct surface you have coloured.

### Joy (personal)
- Drip hit: **+15**
- One drip or burst reaching 2+ characters: **+20**
- Waking someone else's dust: **+5**
- Forgiveness: **+10 to both**
- Painting yourself: **+2**

### Joy Meter (shared, 0–100)
- Rises by **half** of every personal Joy award.

### Style
- Per hit: **metres travelled** (throw or drip path), rounded, plus **5 per surface crossed**.

## Tools

| Tool | Rule |
|---|---|
| **Pouch** | Cooldown `0.45 s`, unlimited |
| **Pichkari** | Tank `4 s` |
| **Balloon** | Cooldown `1.1 s`, `4` carried |
| **Bucket** | Cooldown `6 s`, windup `0.7 s` |
| **Well** | Standing in the well refills pichkari tank and balloons in `2 s` |

## Movement

- Third-person controller, **5.5 m/s**, small jump.
- Balcony is reached by **stairs**.
- **No mantling.**

## Input

- Use the **New Input System**.
- Pause binds to: `Escape`, `P`, and gamepad `Start` (browsers reserve `Escape` for pointer lock).

## Hindi Text

- **Never render Devanagari with TextMeshPro**, because it shapes Hindi incorrectly.
- Every Hindi string is a **pre-rendered transparent PNG sprite**.

## Pause Hindi String

- `एक साँस`

## Cut

The following are cut from this build (do not implement):

- Multiplayer
- Roles
- NPC crowd (and gossip)
- Per-colour powers / stat effects
- Dominant-colour transformations
- Water washing colour off
- Sensitivity and UI-scale extras (deferred until final polish)

## Notable Overrides of Design Docs

- **Drip scoring** (`GameDesign.md §7.9`): overridden to `20 / 25 / 30` for `1 / 2 / 3+` surfaces.
- **Song / match timing** (`GameDesign.md §4 X3`): overridden to `0–45` Dust, `45–135` Water, `135–180` Festival (early Festival at full Joy no earlier than `105 s`, hard end `180 s`).
- **Devanagari rendering** (`GameDesign.md §7.7`, `UIDesign.md §3.2, §10`): overridden — no TMP Devanagari fonts; use transparent PNG sprites only.
- **Colour meaning table** (`GameDesign.md §3 U1`, `UIDesign.md §3.1`): overridden — colours have no stat effects.
- **Movement** (`GameDesign.md §5, §7.3`): mantling cut; stairs only.
- **Pause extras** (`UIDesign.md §5.5, §8.4`): sensitivity and UI-scale deferred until final polish; Pause Hindi locked to `एक साँस`.
