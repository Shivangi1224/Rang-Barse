# AGENTS.md — Working Rules for Rang Barse

Follow these rules on every task. [Documentation/Rules.md](Documentation/Rules.md) overrides both `Documentation/GameDesign.md` and `Documentation/UIDesign.md` wherever they differ.

## Scope & Planning

- Work **only** on the current task. Do not start the next one.
- Before coding, reply with a plan of **at most 8 lines**.

## Folder Structure

- All project content lives in `Assets/_RangBarse/`:
  - `Scripts/{Core,Color,Tools,Player,AI,UI,Audio}`
  - `Scenes`
  - `Prefabs`
  - `Materials`
  - `Data`
  - `Tests`
- Third-party content lives **only** in `Assets/ThirdParty/`.

## C# Code Standards

- Namespace: `RangBarse.<Folder>` (matching the folder under `Scripts/`).
- One class per file; one clear responsibility per class.
- Use `[SerializeField]` private fields for inspector-exposed references and values.
- Put tunable numbers in a `GameTuning` `ScriptableObject`.
- Prefer events over singletons where practical.
- No `FindObjectOfType` in `Update`.
- No per-frame allocations.
- Pool projectiles, drips, VFX, and UI toasts.
- Add XML `<summary>` documentation on all public classes.
- No commented-out code.
- Never use health, death, kill, or damage terminology in code names.

## Verification & Reporting

- After every change:
  1. Recompile.
  2. Read the Unity Console and fix all errors and new warnings.
  3. Enter Play Mode and report **exactly** what you observed.
- Never claim something works if you did not run it.
- Explicitly state anything you could not verify.
- Then **STOP** and provide a numbered test checklist for the user.

## Git & Progress

- Commit **only** after the user writes `"PASS, commit"`.
- Run `git status` first before staging.
- Use the **exact** commit messages listed in the task, one logical change per commit.
- Stage **only** the related files and their `.meta` files.
- **Never** commit `Library`, `Temp`, `Logs`, `UserSettings`, builds, secrets, or anything under `Assets/ThirdParty`.
- **Never** amend, squash, force-push, or change commit dates.
- Push after committing.
- After each task, update `Documentation/Progress.md` (done, next, known issues) and include it in the last commit.
