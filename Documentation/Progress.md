# Rang Barse — Progress

Tracking milestones **P01–P18**.

## Status

| ID | Status | Notes |
|---|---|---|
| P01 | Done | Git history cleaned of `Assets/SyntyStudios/`; `.gitignore`, `.gitattributes`, `LICENSE`, `GameDesign.md` updated; `Assets/_RangBarse/` structure, asmdefs, `Courtyard` and `MainMenu` scenes created |
| P02 | Done | Graybox 30×30 m courtyard (walls, North/West balconies, stairs, central well, stage, 8 hanging cloths), `GameTuning`, New Input System map, third-person motor, over-the-shoulder camera with wall collision |
| P03 | Not started | |
| P04 | Not started | |
| P05 | Not started | |
| P06 | Not started | |
| P07 | Not started | |
| P08 | Not started | |
| P09 | Not started | |
| P10 | Not started | |
| P11 | Not started | |
| P12 | Not started | |
| P13 | Not started | |
| P14 | Not started | |
| P15 | Not started | |
| P16 | Not started | |
| P17 | Not started | |
| P18 | Not started | |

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

## Next

- P02 committed and pushed to `main`. Next: begin P03.

## Known Issues

- None yet.
