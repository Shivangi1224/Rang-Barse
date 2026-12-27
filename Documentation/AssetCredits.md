# Asset Credits — Rang Barse

All fonts, tools, and procedural assets referenced by this repository are listed honestly below. No third-party mesh, texture, or audio source file is committed to Git, and no audio source/author/licence has been invented.

## 3D Art (Excluded from Git)

> 3D art uses Synty Studios assets under licence. They are not included in this repository and are not covered by the MIT licence. To build from source, obtain the packs listed in `Documentation/AssetSetup.md` and import them into `Assets/ThirdParty`. Without them the game runs with graybox visuals.

See [`Documentation/AssetSetup.md`](AssetSetup.md) for pack names, import folders, and URP conversion steps.

## Fonts (Openly Licensed)

| Font | Role | Licence | Source |
|---|---|---|---|
| **Baloo 2** | Devanagari (Hindi) pre-rendered transparent PNG sprites exported via `Tools/hindi_sprites.html` (never rendered with TextMeshPro) | SIL Open Font License 1.1 (OFL-1.1) | https://fonts.google.com/specimen/Baloo+2 |
| **Fraunces** | Latin display & score numbers | SIL Open Font License 1.1 (OFL-1.1) | https://fonts.google.com/specimen/Fraunces |
| **Source Sans 3** | Latin UI body, hints, and micro labels | SIL Open Font License 1.1 (OFL-1.1) | https://fonts.google.com/specimen/Source+Sans+3 |

## Audio (Awaiting User-Supplied Clips)

`AudioSystem → AudioManager` exposes three music layer slots (`dustMusicClip`, `waterMusicClip`, `festivalMusicClip`) and seven SFX slots (`throwClip`, `streamLoopClip`, `burstClip`, `dripTickClip`, `cheerClip`, `shutterClip`, `dholClip`). Record the exact **author, source URL, and licence** for every file you assign here:

| Slot | Role | Author | Source URL | Licence |
|---|---|---|---|---|
| `dustMusicClip` | Dust phase music | _TBD_ | _TBD_ | _TBD_ |
| `waterMusicClip` | Water phase music | _TBD_ | _TBD_ | _TBD_ |
| `festivalMusicClip` | Festival phase music | _TBD_ | _TBD_ | _TBD_ |
| `throwClip` | Pouch / balloon throw SFX | _TBD_ | _TBD_ | _TBD_ |
| `streamLoopClip` | Pichkari held stream SFX | _TBD_ | _TBD_ | _TBD_ |
| `burstClip` | Balloon / bucket burst SFX | _TBD_ | _TBD_ | _TBD_ |
| `dripTickClip` | Drip anchor crossing tick SFX | _TBD_ | _TBD_ | _TBD_ |
| `cheerClip` | Bot cheer / good hit SFX | _TBD_ | _TBD_ | _TBD_ |
| `shutterClip` | Photo finale shutter SFX | _TBD_ | _TBD_ | _TBD_ |
| `dholClip` | Dhol accent / Festival pulse SFX | _TBD_ | _TBD_ | _TBD_ |

## Procedural & Owned Assets (MIT License)

- Courtyard graybox geometry, marigold toran strings, gulal bowls, and stage dhol meshes (`Courtyard.unity`).
- Procedural pigment grain texture (`Tex_PigmentGrain.png`), soft landing telegraph disc, HUD rings, cut-paper tool silhouettes, dhol icon, and lock knot.
- Procedural six-zone character animations (`ProceduralCharacterAnimator.cs`).
- Source code: MIT License (`Copyright (c) 2026 Shivangi Gupta`).

## AI Assistance

Google Antigravity was used to assist with C# scaffolding, refactoring, documentation drafting, and Unity Editor automation.
