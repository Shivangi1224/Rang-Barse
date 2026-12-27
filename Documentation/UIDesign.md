# Rang Barse — Complete UI Design

> **Shipped-Build Alignment Note:** [Rules.md](Rules.md) overrides this document wherever they differ. In the shipped build: per-colour stat meanings, roles, NPC crowd, and water washing off are **cut**; Devanagari Hindi is rendered **exclusively** as transparent PNG sprites via `Tools/hindi_sprites.html` (never TextMeshPro); Pause Hindi is locked to `एक साँस`; sensitivity and UI-scale sliders are deferred.

**Product:** Rang Barse  
**Festival:** Holi  
**Platform:** Unity (URP), third-person courtyard, 1 player + 3 bots  
**Document type:** Screen-by-screen UI specification for a complete, playable build  
**Tone:** Festival, not military. Paint, not damage. Photograph, not kill feed.

This document is the UI contract. If a screen, label, or icon does not serve the one-page build contract (drip scoring, four tools, song sections, photo ending), it does not ship.

---

## 1. Design intent

### 1.1 What the UI must make people feel

The first frame should feel like stepping into a sunlit haveli on Holi morning: white cloth, wet stone, gulal already in the air, a dhol somewhere off-screen. The interface is part of the festival, not a layer pasted on top of it.

| Feeling | How the UI earns it |
|---|---|
| Impossible to look away | A living title: pigment drifts across white cloth, the words **रंग बरसे** bloom as if thrown |
| Instantly understandable | One verb per tool, one line of teaching per song section, no jargon |
| Friendly competition | Scores are Rang, Splash, Joy, Style. Never kills, deaths, HP, or damage |
| Depth after the first minute | The body diagram, drip telegraph, and song ring reveal a system without a tutorial dump |
| Closure | The match ends as a photograph of a person who used to be wearing white |

### 1.2 Emotional copy (voice)

- Warm, short, bilingual. Hindi first on ceremonial lines, English beside it.
- Never sarcastic, never military (“eliminated”, “headshot”, “reload”).
- Celebration words: dust, wake, drip, splash, rang, joy, cloth, song.
- Signature line, always available: **Bura na mano, Holi hai.**

### 1.3 UX principles

1. **Something colorful in under 100 ms.** Every press answers with a puff, a stream, a balloon leaving the hand, or a UI pigment burst. Never a silent button.
2. **One idea on screen.** Menu, match, and results never compete. The HUD is quiet until a stylish event wants applause.
3. **Teach by section, not by manual.** Dust, then Water, then Festival. The song is the tutorial.
4. **Missing is funny.** Self-paint and friendly accidents get a tiny Joy pip, not an error.
5. **No one is removed from play.** There is no spectate-after-death layout.
6. **Readable at a glance across a courtyard.** Icons are silhouettes. Color meaning is consistent everywhere.
7. **The building is visible.** UI never covers the balcony lip, hanging cloth, or a drip that is about to land. Safe zones are the corners.
8. **White is sacred.** Empty cloth is not “missing health”. It is the canvas. Do not paint the entire interface; leave white space the way a kurta leaves a collar.

---

## 2. Information architecture

```text
Boot
  └─ Home
       ├─ Play ─────────► Song section: Dust (warmup hints, ~20s of teaching inside the match)
       │                      └─ Water
       │                           └─ Festival
       │                                └─ Photo freeze
       │                                     └─ Results
       │                                          ├─ Rematch ─► Dust
       │                                          └─ Home
       ├─ How to Play (4 cards, one scroll)
       ├─ Credits
       └─ Quit (desktop builds only; hide on WebGL)

From any match section
  └─ Pause
       ├─ Resume
       ├─ How to Play (overlay, same 4 cards)
       ├─ Restart match
       └─ Home
```

There is no lobby, no loadout shop, no class select, no settings maze. Audio and camera sensitivity, if present, live on a single quiet row inside Pause. Roles (Cousin, Uncle, Artist, Musician) are cut from this UI until the drip is perfect.

### 2.1 Session shape the screens must support

1. Home, name **Rang Barse**, line “Bura na mano, Holi hai”, one Play button.
2. About 20 seconds of courtyard warmup with floating hints.
3. One match of about 3 minutes.
4. Photo and four scores.
5. Rematch and Home.

---

## 3. Visual language

### 3.1 Color tokens

Pigment is the brand. UI chrome is warm paper and dark wood so the pigments stay loud.

| Token | Hex | Use |
|---|---|---|
| Cloth | `#F7F1E6` | Panels, kurta, empty body zones |
| Paper | `#FFF8EE` | Cards, results sheet |
| Ink | `#2A1812` | Primary text |
| Ink soft | `#5C463C` | Secondary text |
| Wood | `#6B2D3C` | Deep buttons, pause scrim mix |
| Marigold | `#F2A007` | Primary action, Joy, yellow meaning |
| Gulal red | `#E23B3B` | Red meaning, emphasis, not “damage” |
| Festival pink | `#E8468A` | Title bloom, magenta mischief |
| Indigo | `#2E4C9A` | Blue meaning, water, links |
| Leaf | `#1F8A4C` | Green meaning, confirm |
| Gold line | `#E7C27A` | Hairlines, photo frame, dhol icon |
| Dust | `#C9B8A6` | Empty pips, disabled, unpainted stone |
| Wet | `#7EC8E3` | Water streams, well refill |

**Never use** pure black HUD bars, neon esports cyan, or a red health bar. Danger red is not a concept in this game.

**Color meanings (must match gameplay, repeated in How to Play and the HUD legend):**

| Color | On a person | On the ground |
|---|---|---|
| Red | Throws shove water a little farther | Balloons bounce higher |
| Yellow | A short sprint burst | Footprints stay bright |
| Blue | Slide on wet stone | Streams travel farther |
| Green | Harder to push with water | Short climbable color ropes |
| Magenta | Next throw copies a nearby color | Confetti gusts nudge balloons |

The full five-color language can be shown as a quiet legend. The match itself may ship with fewer active effects; the UI must not invent a sixth meaning.

### 3.2 Type

| Role | Face | Notes |
|---|---|---|
| Ceremony | A real Devanagari display face (e.g. Tiro Devanagari, Baloo 2, or a licensed equivalent) | Must render **रंग बरसे** correctly. Test the glyphs. Do not use a Latin font and hope. |
| Latin display | A warm serif or soft display (Fraunces, or a similar licensed face) | Titles, score numbers |
| UI | A humanist sans (Source Sans 3, or similar) | Buttons, hints, numbers under 24px |

Scale (1080p reference; scale uniformly, do not invent a second type system for 4K):

| Style | Size | Weight | Tracking |
|---|---|---|---|
| Hero Hindi | 92–120 px | 700 | tight |
| Hero Latin | 64–84 px | 600 | -1% |
| Screen title | 40 px | 650 | 0 |
| Section name | 28 px | 650 | 0 |
| Body | 18 px | 450 | 0 |
| Hint | 20 px | 550 | 0 |
| Micro label | 13 px | 600 | +6% uppercase Latin only |

Hindi is never set in all-caps. Latin micro labels may be small-caps. Do not outline text with a thick esports stroke. If type sits on the courtyard, use a soft cloth-colored plate behind it, 88% opacity, 16 px radius.

### 3.3 Shape, elevation, material

- Radius: 18 px cards, 999 px pills, 12 px tool icons.
- Borders: 1.5 px gold line at 55% opacity, never a hard 1 px black stroke.
- Shadow: a warm drop, `0 18px 40px rgba(42, 24, 18, 0.18)`. No grey Material shadows.
- Panels look like handmade paper laid on wood, with a faint fiber noise (opacity under 6%).
- Icons are cut-paper silhouettes: pouch, pichkari, balloon, bucket, dhol, well, cloth, camera.
- Corners of the screen may have a few drifting gulal motes. They must not reduce contrast of text below WCAG AA (4.5:1 for body, 3:1 for large type).

### 3.4 Motion

| Moment | Motion | Duration |
|---|---|---|
| Home title | Pigment wipe left-to-right, then a soft settle | 900 ms, once per visit |
| Play hover | Button lifts 2 px, a marigold mote | 160 ms |
| Press | Squash to 0.97, pigment puff | 90 ms |
| Screen change | Paper card rises 12 px and fades | 280 ms ease-out |
| Song section change | Ring fills, name crossfades, a dhol pulse on the icon | 400 ms |
| Tool unlock | Icon unseals with a watercolor bloom | 500 ms |
| Drip warning | Faint colored circle on the world, UI does not flash red | world-space |
| Score pip | Number rolls, a tiny petal | 240 ms |
| Photo | World desaturates 10% except pigments, frame draws on | 1.2 s |
| Results | Scores count up in order: Rang, Splash, Joy, Style | 1.6 s total |

Reduced motion: if the OS requests it, skip drifts and wipes; fade opacity only (150 ms). Gameplay telegraphs (drip circles) stay, because they are fairness, not decoration.

### 3.5 Iconography

Draw these once, reuse everywhere. 48 px grid, 2.5 px stroke, round caps, filled silhouette optional at 24 px HUD size.

1. **Gulal pouch** — soft sack, a puff escaping the mouth.
2. **Pichkari** — classic pump water gun, a thin stream.
3. **Water balloon** — round, tied neck, a highlight (not a cartoon bomb).
4. **Bucket** — pail with a handle, a sheet of water under it.
5. **Dhol** — drum on its side, two sticks. This is Joy, not a timer of doom.
6. **Well** — circular stone mouth. Refill.
7. **Cloth** — a hanging sari with one drip.
8. **Camera** — a simple rangefinder. The ending, not a photo mode menu.
9. **Hands** — “Bura na mano” emote. Two palms, open.
10. **Body** — front silhouette, six zones (see HUD).

No crosshairs copied from military shooters. The aim hint is a small soft ring, cloth-colored, 18 px, with a pigment dot in the equipped color. It sits at screen center and never grows into a sniper scope.

---

## 4. Global components

### 4.1 Primary button

- Height 56 px (64 px on home Play). Min width 180 px. Pill.
- Fill marigold `#F2A007`. Label ink `#2A1812`, 18 px semibold.
- Hover: fill lightens toward `#FFC44D`. Press: squash.
- One primary per screen. Never two marigold pills side by side.

### 4.2 Secondary button

- Same height, cloth fill, ink label, gold hairline.
- Use for How to Play, Credits, Rematch, Resume.

### 4.3 Ghost / text button

- No fill. Ink soft. For Quit, Back, Restart.
- Quit is absent on WebGL (there is no window to close).

### 4.4 Paper card

- Background `#FFF8EE`, radius 18, gold hairline, warm shadow.
- Title top-left. Optional Hindi eyebrow above it in festival pink, 14 px.

### 4.5 Hint plate

- Bottom-center, 24 px above the safe zone.
- Max width 640 px. One sentence. Cloth plate.
- Example: “Dust the hanging cloth. It is only sleeping.”
- Auto-hides after 6 s or when the section changes. Never stacks.

### 4.6 Song ring

- 72 px ring, top-center of the HUD.
- Track is dust `#C9B8A6`. Fill is the section color: marigold (Dust), wet blue (Water), festival pink (Festival).
- Center label is the section name, not a numeric clock.
- A thin tick marks “you are here” in the song. A harsh `02:17` countdown is forbidden. The code may keep a timer; the UI speaks in verses.

Section names (locked):

| Code state | Hindi | English | Tools live |
|---|---|---|---|
| Dust | धूल | Dust | Gulal pouch |
| Water | पानी | Water | Pouch + pichkari + balloon |
| Festival | बरसात | Festival | All four, color rain, drips resolve faster |

If the bucket is cut for time, the Festival section still exists; the bucket slot shows a locked cloth knot with the label “later”, not an empty hole.

### 4.7 Body diagram

- 64 × 88 px front silhouette, cloth colored.
- Six zones: head, torso, left arm, right arm, left leg, right leg.
- Each zone fills with the color currently stored. Empty stays `#F7F1E6`.
- A 2 px gold edge on the zone that was just painted, fading over 1 s.
- No percentage text on the diagram during play. Coverage belongs to results.

### 4.8 Tool tray

Four slots, bottom-center, horizontal. Slot size 76 × 76, gap 12.

Each slot:

- Icon.
- Micro label under it: Dust, Stream, Balloon, Bucket.
- Refill pips: 4 small drops. Empty drops are dust-colored. Full drops are wet blue (water tools) or pigment (gulal).
- Equipped slot: gold ring and a 2 px lift.
- Locked slot (tool not yet unlocked by the song): desaturated, a small knot icon, no pips.
- Cooldown: a cloth veil wipes from top to bottom. Not a red radial.

Keyboard hints (desktop) sit under the label in 12 px ink-soft: `1 2 3 4`. Hidden on touch / gamepad; a shoulder-button glyph replaces them.

Direct mouse-wheel or bumper cycles tools. The equipped pigment color tints the center aim ring.

### 4.9 Joy dhol

- Bottom-left, 56 px dhol icon.
- A gold arc fills clockwise as Joy rises.
- It is not a health bar. It never turns red. It never empties because you were “hit”.
- At the festival peak the dhol pulses twice and the section may advance early into color rain. The UI announces this with one line: “The courtyard is singing.”

### 4.10 Score toasts

Stylish events only. Top-left stack, max two visible.

- “Balcony drip ×2”
- “Rainbow on the cloth”
- “Bura na mano” (shared joy)
- “The well remembers you”

Cloth chip, pigment pip, no damage numbers flying off bodies. Direct hits may tick the Rang total quietly; they do not spawn a hit-marker.

### 4.11 Drip telegraph (world, specified here because it is UX)

- 0.4 s before a drip arrives, a faint disc of that pigment appears on the ground, 70% transparent, soft edge.
- No skull, no alarm, no screen flash.
- Fairness rule: a brilliant drip the victim could not see is a bug.

### 4.12 Emote

- Hold a face button or `F` to raise both hands: “Bura na mano, Holi hai”.
- If used within 3 seconds of painting someone, both players gain a Joy pip and a small clean patch. The UI shows two palms meeting, then a white brush stroke on the body diagram.
- This is not a taunt wheel. One emote only.

---

## 5. Screens

### 5.1 Home

**Purpose:** make the title unforgettable and offer exactly one next step.

**Layout (16:9):**

- Full-bleed courtyard, slightly defocused, morning light. White kurtas, hanging saris, a well, gulal suspended in sunbeams. No characters aiming at camera.
- Center column, vertically centered, max width 720 px:
  - Eyebrow, gold, tracking wide: `HOLI`
  - Hindi hero: `रंग बरसे`
  - Latin hero under it, smaller: `Rang Barse`
  - One line, ink soft: `Bura na mano, Holi hai.`
  - Primary: `Play`
  - Row of secondary: `How to Play` · `Credits`
- Bottom-left, micro: a single credit line such as `A Holi courtyard, not a battlefield.`
- Bottom-right: a tiny build tag if needed (`WebGL`), cloth chip. Do not show engine logos.

**Motion on arrive:**

1. Cloth-white veil lifts (400 ms).
2. Gulal strokes the Hindi title as if a hand threw pink and marigold across it (900 ms).
3. Play button fades up last, so the eye lands on the words first and the action second.

**States:**

- Pointer hover on Play: mote + lift.
- Keyboard: Enter activates Play. Esc does nothing on Home.
- First visit: no modal. Do not block the title with a cookie banner, a “press any key” gate, or a lore dump.

**Empty / error:**

- If the courtyard scene fails to load, the same type lockup sits on a paper field with a slow pigment gradient. The button still works. Never a raw engine error as the first impression.

### 5.2 How to Play

**Purpose:** four tools and one rule, in one minute of reading.

**Layout:**

- Paper sheet centered, 960 × 640, over a dimmed courtyard (scrim `rgba(42,24,18,0.45)`).
- Title: `How the color falls`
- Hindi eyebrow: `रंग कैसे गिरता है`
- Four cards in a row (wrap to 2×2 under 800 px):

| Card | Title | Line |
|---|---|---|
| Pouch | Dry gulal | It sticks and waits. It does not score yet. |
| Pichkari | Water | Water wakes the dust. Gravity finishes the painting. |
| Balloon | Arc | A burst wets a circle. Wind and cloth can bend the story. |
| Bucket | From above | Slow, heavy, honest. Best from a balcony. |

- Under the cards, one rule in a gold-edged strip:  
  **Score arrives when the drip arrives.** A direct splash counts a little. A color that crosses cloth, stone, and air counts more.
- Three beats, small, in a row: `Dust` → `Water` → `Festival`. Caption: `The song unlocks the tools.`
- Footer buttons: `Back` (ghost) and `Play` (primary).

**Do not include:** damage numbers, control dumps longer than one line, or a diagram of every color meaning unless it fits as a second quiet row under the rule. If included, use the five-color table from section 3.1 at micro size.

**Controls line (one, at the very bottom of the sheet):**  
`Move, look, jump. Throw with the action button. Stand in the well to refill. 1–4 choose a tool.`

### 5.3 Loading into the courtyard

**Purpose:** a breath, not a progress bar with a percentage unless loading can actually stall.

- Same title lockup, small, top-center.
- A sari stripe fills left to right in marigold, then pink, then indigo. If you must show progress, the stripe is the bar. No numeric percent unless load exceeds 3 seconds.
- Tip, one rotating line from this set only:
  - “Dust first. Water later.”
  - “Hang color on the saris.”
  - “The well refills you.”
  - “Nobody leaves the courtyard.”

### 5.4 Match HUD (all three song sections)

**Purpose:** play without reading. The courtyard owns the center 70% of the screen.

**Safe frame (16:9):**

```text
[ Joy dhol ]                         [ Song ring + section name ]
[ tiny Rang total ]

                    (soft aim ring only)



[ hint plate, when teaching ]


              [ 1 Dust ] [ 2 Stream ] [ 3 Balloon ] [ 4 Bucket ]
[ body diagram ]                                          [ emote hint ]
```

**Top-left**

- Joy dhol with gold arc.
- Under it, one number labeled `Rang`, tabular figures. This is the running score of color you have landed. It updates with a roll, not a shake.
- Do not show Splash, Joy, and Style as four competing counters during play. They bloom at the photo. Joy is felt through the dhol.

**Top-center**

- Song ring and the current name in Hindi + English: `पानी · Water`.

**Center**

- Soft aim ring only. Hide it while the pause menu or photo frame is up.

**Bottom-center**

- Tool tray.

**Bottom-left**

- Body diagram of *you*. Label micro: `Your cloth`.

**Bottom-right**

- Emote hint: palms icon + `Bura na mano`.

**What is deliberately absent**

- Minimap (the courtyard is one readable place).
- Kill feed.
- Ammo as bullets. Pips are water and powder.
- Hit direction damage indicator.
- Level, XP, currency.
- Other players’ full stat blocks. Bots may have a name in Devanagari or a simple English family name (`Cousin`, `Uncle`, `Mira`) floating only when you look at them, cloth chip, no health.

**Nameplates**

- Appear within 12 m, fade by 18 m.
- Name + a six-dot strip of their zone colors. No bar.
- When a zone is freshly painted, that dot pulses once.

**Section teaching (hint plate, each once per match)**

| Section | Hint |
|---|---|
| Dust, on start | Throw dry color onto cloth and stone. It is only sleeping. |
| Dust, +8 s | Painting a person now is a small splash. The big score falls later. |
| Water, on unlock | Wake the dust. Spray above people, not only at them. |
| Water, balloon unlock | Balloons love balconies. The well refills your stream. |
| Festival, on start | The last chorus. Drips fall faster. Be beautiful, not busy. |

Hints never overlap the tool tray. If the player throws successfully, dismiss the current hint early.

**Tool feedback (UI side)**

- Gulal: a dry puff at the aim ring, 120 ms.
- Pichkari: the aim ring stretches into a short streak while the stream is held.
- Balloon: the ring hops up as the balloon leaves, suggesting arc. No predicted grenade line that looks like a tactical shooter; a soft dotted cloth arc is allowed for the first 30 seconds of Water only, then it fades forever.
- Bucket: a 0.7 s windup ring around the bucket slot, gold filling. Cancel by switching tools.

**Well**

- When standing in the well, the water pips refill visibly and a micro label `The well` appears above the tray for as long as you stand there. Refill time target: about 2 seconds for an empty stream tank.

**Color rain**

- No extra modal. The song name becomes `बरसात · Festival`. A few extra motes cross the HUD. Style toasts are allowed to read `Style ×2` in gold, once, when the section starts.

### 5.5 Pause

**Purpose:** rest without leaving the festival.

- Scrim over a frozen frame, `rgba(247,241,230,0.72)`. The courtyard should still read.
- Center paper card, 420 px wide:
  - Title: `A breath`
  - Hindi eyebrow: `रuko नहीं` is wrong — use `एक साँस`
  - Buttons stacked, full width: `Resume` (primary), `How to Play` (secondary), `Restart match` (secondary), `Home` (ghost).
- Bottom of card, one row: Music, Effects, Look sensitivity. Three compact sliders, cloth track, marigold thumb. Labels 13 px. This is the entire settings surface.
- Esc or the menu button resumes if the How to Play sheet is not open. If it is open, Esc closes the sheet first.

Restart asks nothing if the match is under 20 seconds. After that, one line: `Leave this painting?` with `Keep playing` and `Start again`. No “Are you sure?” loops.

### 5.6 Photo finale

**Purpose:** the trophy is a picture.

**Sequence (about 4 seconds, skippable after 1.5 s with the action button):**

1. Input locks. Hint: `Hold still.`
2. A camera frame, gold, draws in from the corners over the player with the highest Style. If tied, the most painted cloth wins.
3. Everyone else remains in the courtyard, in pose, not hidden.
4. A white kurta ghost of the start-of-match self fades in at 30% beside or over the player for 1 second, then fades, so the transformation is obvious.
5. The frame holds. A shutter sound. Then the results sheet rises.

No leaderboard screams. No confetti cannon that hides the person.

### 5.7 Results

**Purpose:** four scores, one photo, a way back in.

**Layout:**

- Left 46%: the photograph inside a gold frame on a paper album page. Caption under it in italic: the winner’s name and `most style` or, if the local player lost style but the photo is still someone else, do not shame. Caption is always admiring: `The courtyard kept this.`
- If the local player is the subject, caption: `This is your cloth now.`
- Right 54%: title `The song ends`.
- Four score rows, large tabular numbers, each with a one-line definition:

| Name | Hindi | Means |
|---|---|---|
| Rang | रंग | Color that reached cloth and people |
| Splash | छींटे | How wide the painting spread |
| Joy | आनंद | Shared beauty: drips, accidents, forgiveness |
| Style | अंदाज़ | How far the color traveled, and how hard the shot was |

- Each row shows the local player’s number. Under it, three small bot chips with their numbers so the match feels social, not solitary. The highest in each row gets a tiny marigold petal, not a crown of spikes.
- No K/D, no “you died”, no MVP skull.
- Buttons: `Rematch` (primary), `Home` (secondary).
- Micro line: `Direct splashes are real. Drips are how you are remembered.`

**Count-up:** Rang first (400 ms), then the others staggered by 200 ms. Reduced motion: show finals immediately.

**Rematch:** same courtyard, pigments cleared, song back to Dust, bots renamed only if you want freshness; default is the same three family names so the courtyard feels inhabited.

### 5.8 Credits

**Purpose:** honesty, which the brief requires.

- Paper page, scroll if needed, max width 720 px.
- Title: `Who brought the color`
- Sections, in order:
  1. Rang Barse — one sentence logline (the shortlist pitch).
  2. Made by — your name.
  3. Tools — Unity, URP, and any AI assistant used for boilerplate, stated plainly.
  4. Audio — every track and SFX with author, license, URL.
  5. Art — every pack with author, license, URL. Third-party stays under its own license.
  6. Type — font names and licenses.
  7. Thanks — one human line, optional.
- Button: `Back`.

Do not write “like a famous shooter, but Holi”.

### 5.9 Quit confirmation (desktop only)

- Small card: `Leave the courtyard?`
- `Stay` (primary), `Quit` (ghost).

---

## 6. In-world UI (part of the interface, not extra modes)

These are not menus. They are the festival talking.

| Object | UI behavior |
|---|---|
| Hanging saris | No label. When dusty, the cloth itself is the icon. When dripping, a faint ribbon. |
| Well | A soft ring of wet blue on the ground when you are close. The word `Well` only while refilling. |
| Stage / dhol | A quiet gold pulse on the beat during Festival. No interaction prompt unless Joy is local to the musician role, which is cut. |
| Drip disc | Pigment-colored, soft, on the floor. See section 4.11. |
| Stall pigments | If a stall exists, a single hanging color swatch. No shop UI. Walking in refills that pigment. |

---

## 7. Copy deck (locked strings)

Use these. Do not freelance military synonyms.

**Home**

- रंग बरसे
- Rang Barse
- Bura na mano, Holi hai.
- Play
- How to Play
- Credits

**How to Play**

- How the color falls
- रंग कैसे गिरता है
- Dry gulal. It sticks and waits.
- Water wakes the dust.
- Score arrives when the drip arrives.
- The song unlocks the tools.

**Hints**

- Throw dry color onto cloth and stone. It is only sleeping.
- Painting a person now is a small splash. The big score falls later.
- Wake the dust. Spray above people, not only at them.
- Balloons love balconies. The well refills your stream.
- The last chorus. Drips fall faster. Be beautiful, not busy.
- The courtyard is singing.

**Pause**

- एक साँस
- A breath
- Resume
- Restart match
- Home
- Leave this painting?

**Photo and results**

- Hold still.
- The song ends
- The courtyard kept this.
- This is your cloth now.
- Rang — color that reached
- Splash — how wide it spread
- Joy — beauty you shared
- Style — how far it traveled
- Rematch

**Emote**

- Bura na mano, Holi hai.

**Empty and edge**

- The well
- Later (locked tool)
- Stay
- Quit

---

## 8. Responsive and platform

### 8.1 Aspect ratios

| Ratio | Rule |
|---|---|
| 16:9 | Reference layout above |
| 16:10 / 3:2 | Same anchors; extra space is courtyard, not stretched panels |
| 21:9 | Tool tray stays clustered at center, max 520 px. Do not spread tools to the far corners |
| 4:3 | Hint plate moves up; body diagram scales to 80% |
| Portrait | Not a target. If WebGL is rotated, show a cloth card: `Turn the screen. The courtyard is wide.` with the Hindi title. Do not reflow the whole HUD into a phone game |

### 8.2 Gamepad

- Play is the default focus on Home, gold focus ring (3 px, offset 3 px), not a browser outline.
- Shoulders switch tools. South button throws. East pauses. North is the emote.
- Focus never traps on a disabled tool; it skips locked slots.

### 8.3 Touch (only if a touch build exists)

- Tool tray becomes the thumb zone, slots 88 px minimum.
- Throw is a right-side press, not a tiny center reticle tap.
- Look is drag on the right half. Move is a cloth joystick on the left, 120 px, low opacity until touched.
- This spec prefers mouse and gamepad. Do not delay the drip to invent a mobile HUD.

### 8.4 Accessibility

- All text contrast meets the ratios in section 3.3’s motion note.
- Color is never the only signal: tools have distinct silhouettes; zones have shapes; the song section has a name, not only a ring color.
- UI scale: 100 / 125 / 150 in the pause sliders row if time allows. Default 100.
- Screen reader is not required for the 3D match. Menu buttons must be real Unity UI buttons with accessible names equal to their labels.
- Photosensitive: no full-screen strobe. Color rain is particles in the world, not a white flash. Dhol pulse is scale 1.0 → 1.06, twice.

---

## 9. UI states matrix

| Surface | Default | Hover / focus | Pressed | Disabled | Locked by song |
|---|---|---|---|---|---|
| Primary button | Marigold fill | Lighter fill, lift | Squash 0.97 | Dust fill, ink soft | n/a |
| Tool slot | Cloth tile | Gold hairline | Squash | Veil + cooldown wipe | Knot, no pips, skipped by focus |
| Song ring | Section fill | n/a | n/a | n/a | Dust section shows upcoming tools as knots |
| Body zone | Cloth or pigment | n/a | Gold flash 1 s when painted | n/a | n/a |
| Joy dhol | Gold arc | n/a | Pulse at peak | n/a | n/a |
| Hint | Shown 6 s | n/a | n/a | Hidden after action | Replaced on section change |

---

## 10. Unity implementation notes (UI only)

Recommended structure:

```text
Canvas (Screen Space - Camera)
  HomeView
  HowToPlayView
  CreditsView
  HudView
  PauseView
  PhotoView
  ResultsView
EventSystem
```

- One `UiRouter` listens to `GameManager` states: Menu, Dust, Water, Festival, Photo, Results. Views enable and disable. They do not own match rules.
- HUD binds to read-only snapshots: section name, tool index, pip counts, zone colors, Rang total, Joy 0–1, hint id.
- Do not query gameplay singletons from buttons except `Play`, `Rematch`, `Restart`, `Home`.
- Font assets: one Devanagari TMP font, one Latin TMP font. Fallback chain tested with the string `रंग बरसे`.
- Pool floating toasts. No Instantiate on every drip.
- The photo is a RenderTexture from the finale camera, shown raw inside the gold frame. Do not screenshot the HUD.

**Widget names (for code readability):** `TitleLockup`, `PlayButton`, `SongRing`, `ToolTray`, `BodyDiagram`, `JoyDhol`, `HintPlate`, `ScoreToast`, `PhotoFrame`, `ScoreRow`.

---

## 11. What “done” looks like

A new player can:

1. Read the title and the line under it without instruction.
2. Press Play and, within the Dust section, understand that powder waits.
3. See water unlock, follow one hint, and witness a drip that was telegraphed.
4. Finish on a photograph and understand four words: Rang, Splash, Joy, Style.
5. Rematch without asking what button does it.

The UI is complete when those five moments are beautiful and none of them look like a shooter.

---

## 12. Pitch line for the README

Rang Barse’s interface is a Holi morning, not a combat HUD. White cloth, a song that unlocks the tools, and a match that ends as a photograph. Score arrives when the color finishes falling.

---

## 13. Cut order (UI follows the build contract)

If time runs short, cut UI in this order. Never cut the first item that remains.

1. Remove sensitivity and UI scale from Pause. Keep music and effects.
2. Remove bot score chips on Results. Keep the four local numbers and the photo.
3. Remove the start-of-match kurta ghost.
4. Remove the emote button and forgiveness toast.
5. Remove the bucket slot entirely rather than showing a dead icon.

Never cut:

- The Hindi title and the line `Bura na mano, Holi hai.`
- The song section name.
- The four-tool language, minus bucket if the weapon itself was cut.
- The hint that says dust sleeps until water wakes it.
- The drip telegraph.
- The results photo and the four score names.
- Credits with real asset attribution.
