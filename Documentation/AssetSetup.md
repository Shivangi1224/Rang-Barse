# Third-Party Asset Setup — Rang Barse

Third-party packs are **strictly excluded from Git** (see `.gitignore`). Never commit, copy, open, or export third-party mesh or texture source files. Only place prefabs inside the Unity Editor as **visual children** (`ArtChild`) while keeping graybox colliders, `DripAnchor`s, `NavMesh`, and fallback renderers intact.

## Installed Local Packs (Excluded from Git)

All local Synty packs currently live under `Assets/SyntyStudios/` (git-ignored):

| Pack Folder | Source / Publisher | Version | Used Prefabs (Placed as Visual Children Only) |
|---|---|---|---|
| `Assets/SyntyStudios/PolygonAdventure` | Synty Studios — POLYGON Adventure | As imported locally | `SM_Bld_Well_01`, `SM_Bld_Stall_01`, `SM_Bld_Stall_02`, `SM_Prop_Pot_01..03`, `SM_Item_Lantern_01..02` |
| `Assets/SyntyStudios/PolygonKnights` | Synty Studios — POLYGON Knights | As imported locally | `SM_Bld_Castle_Pillar_01`, `SM_Bld_Castle_Flag_01` |
| `Assets/SyntyStudios/PolygonCity` | Synty Studios — POLYGON City | As imported locally | Optional background dressing |
| `Assets/SyntyStudios/PolygonPrototype` | Synty Studios — POLYGON Prototype | As imported locally | Not required at runtime |
| `Assets/SyntyStudios/PolygonStarter` | Synty Studios — POLYGON Starter | As imported locally | Not required at runtime |
| `Assets/SyntyStudios/PolygonSamples` | Synty Studios — POLYGON Samples | As imported locally | Not required at runtime |

> **Note:** New third-party packages should be placed under `Assets/ThirdParty/` (also git-ignored). If a Synty pack is absent on another machine, `VisualArtFallback` automatically enables the underlying graybox renderer so gameplay remains playable.

## URP Material Conversion Steps

1. In Unity, open **`Window → Rendering → Render Pipeline Converter`**.
2. Select **`Built-in to URP`**.
3. Check **`Material Upgrade`** (only for imported third-party materials under `Assets/SyntyStudios/` or `Assets/ThirdParty/`).
4. Click **`Initialize Converters`**, then **`Convert Assets`**.
5. Verify no pink (missing-shader) materials remain in `Courtyard.unity`.

## Original Indian Holi Props (Owned by Project, Committed in Git)

Built procedurally from simple Unity meshes and stored inside `Courtyard.unity` under `FestivalProps`:

- **Marigold toran strings** draped along North & West balcony railings (`#F2A007` & saffron orange beads).
- **Gulal bowls** (terracotta bowls heaped with magenta, yellow, blue, and green powder) beside the stage and stalls.
- **Dhol on a stand** (double-headed barrel drum with gold rope hoops and two drumsticks) placed on the courtyard stage.
- **Warm North Indian haveli palette** on graybox surfaces (warm ochre sandstone walls, cream lime-plaster courtyard ground, terracotta balcony trim).

## Character Animations & Licensing

No external animation pack was imported. All characters (`Player`, `Bot_Cousin`, `Bot_Mira`, `Bot_Uncle`) use our own **`ProceduralCharacterAnimator`** (`RangBarse.Player`), driving stride, arm swing, head/torso bob, and idle breathing from velocity while keeping all six paintable kurta zones (`ColorBody`) visible and unobstructed.
