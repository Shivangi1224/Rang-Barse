# Rang Barse — Complete Design Bible

> **Shipped-Build Alignment Note:** [Rules.md](Rules.md) overrides this document wherever they differ. In the shipped build: multiplayer, roles, NPC crowd/gossip, per-colour stat effects, dominant-colour transformations, water washing colour off, and mantling are **cut**; drip scoring is `20 / 25 / 30` for `1 / 2 / 3+` surfaces; song phases are `0–45` Dust, `45–135` Water, `135–180` Festival (early Festival at full Joy never before `105 s`, hard end `180 s`); Devanagari uses transparent PNG sprites only.

**Game title:** Rang Barse  
**Festival:** Holi (Festival of Colors)  
**Engine:** Unity (Unity Hub + Unity Editor) + Antigravity  
**Format:** 3D, complete and playable  
**Document purpose:** Design, uniqueness strategy, implementation plan, and competition submission blueprint for **Rang Barse**.

---

## 1. The problem the judges are actually grading

Most Holi games on stores are the same loop:

> Run around. Shoot a water gun. Fill a color bar. Watch people dance.

That will not stand out in judging. A generic Holi shooter defaults to exactly that loop, plus powder particles and a courtyard.

**Design problem to solve:**

> How does the game keep the readable, competitive thrill of a tag/shooter, while the verbs, physics, scoring, and emotion are unmistakably Holi — and while the core system is genuinely original?

Winning formula:

| Pillar | What judges should feel |
|---|---|
| Instant fun | First 30 seconds are colorful and understandable |
| Depth | After 3 minutes they notice a system, not a gimmick |
| Originality | Judges cannot name the game it copied |
| Completeness | Menu, match, score, restart, credits, no broken scene |
| Craft | Code is named, commented where needed, folders make sense |
| Joy | Players laugh, not flinch |

---

## 2. All ideas (full menu)

These are usable ideas, from conventional to strong. Do **not** ship the conventional ones as the whole game. Use them as ingredients.

### A. Arena combat ideas
1. Free-for-all color tag. Coat opponents. Highest paint score wins.
2. Team color wars. Red courtyard vs yellow courtyard. Paint more ground and players.
3. Last clean standing. Everyone tries to stay unpainted while painting others.
4. King of the fountain. Hold the central color fountain by standing in it while painted.
5. Hot potato gulal. A glowing color orb is passed by hits. Holding it scores, but the holder is visible.
6. Balloon volleyball-brawl. Balloons are both weapons and a ball to burst over a zone.
7. Pichkari duel lanes. Narrow streets, long water streams, peeking from balconies.
8. Bucket ambush. Heavy bucket dumps from rooftops. Slow to carry, huge payoff.
9. Color relay. Carry a bowl of gulal across the map without being washed.
10. Infection, but friendly. First fully painted player becomes a “Rang Leader” who paints faster but is worth more points.

### B. Weapon and verb ideas
11. Gulal pouch: short arc, cloud, sticks to cloth and stone.
12. Focused pichkari: long thin stream, good for washing a specific color off.
13. Wide spray pichkari: cone, paints many people lightly.
14. Charged burst pichkari: wind-up, knockback from water pressure (playful, not damage).
15. Water balloon: physics arc, burst radius, mixes whatever colors are already there.
16. Dry gulal bomb: no water, huge pigment, hard to wash off.
17. Sponge: steals a little color from a player and stores it.
18. White cloth / towel: wipes a zone of the player's own body. Limited uses.
19. Bucket chain: two players can pass a bucket by throwing it.
20. Hand smear: melee range, high control, low area. Feels personal and festive.
21. Flower petal blower: soft crowd-control, reveals footprints.
22. Color kite string: a Holi-adjacent spring toy. String leaves a color trail when sprinting.

### C. Map and festival ideas
23. Multi-level haveli courtyard with jharokhas (balconies).
24. Village square with a dry well that becomes a color pool.
25. Rooftop Holi. Throwing down is strong; climbing back is the risk.
26. Narrow gali (lane) with hanging clothes that get painted and can be used as cover.
27. Temporary mandap / music stage. Standing near dhol boosts a “joy” meter.
28. Color market stalls. Refill only one pigment per stall, so routing matters.
29. Pond edge. Falling in washes the player but also paints the water, which then paints anyone who swims.
30. Night Holi with diyas. Colors glow. Visibility is a mechanic.
31. Moving crowd of celebrating NPCs. They are not targets for “kills”; painting them fills the street with joy and opens shortcuts.
32. Rangoli floor puzzle that activates when the correct colors land on it.

### D. Scoring ideas
33. Points per fresh color applied to a player.
34. Bonus for color diversity on one player (rainbow bonus).
35. Bonus for painting architecture, not only people.
36. Penalty for wasting water (empty tank).
37. “Bura na mano” forgiveness: a short window to high-five someone just painted to convert rivalry points into shared joy points.
38. Style score: long balloon arcs, rooftop dumps, and chain reactions are worth more than point-blank sprays.
39. Photo finish: at match end a camera frames the most colorful player. That screenshot is the trophy.

### E. Single-player / bot ideas
40. Bots with personalities: the shy cousin who only throws balloons from far away, the uncle with the bucket, the kid who only wants yellow.
41. A short story mode: the player arrives late to Holi and must paint the whole mohalla before the song ends.
42. Asymmetric mission: protect the rangoli from being washed off by rain clouds while friends paint the player.
43. Practice range: balloons on strings, moving targets, color mixing puzzles.

### F. Presentation ideas
44. UI in Devanagari + English: रंग बरसे.
45. Hit feedback is a color splash and a laugh/cheer, never a blood decal or hit marker from military shooters.
46. End screen is a group photo, not a kill/death table. Call columns “Rang”, “Splash”, “Joy”, “Style”.
47. A “clean white kurta” ghost of the player's start-of-match self fades in at the end so the transformation is visible.

---

## 3. Unique ideas most people will not ship

These are stronger than section 2. A careful student might still reach one of them. Use **one** as a main pillar, not all of them.

### U1. Color is a language, not damage
Each pigment has a meaning, not a DPS number.

| Color | Meaning on a person | Meaning on the ground |
|---|---|---|
| Red | Bold. Shoves water streams slightly farther. | Warm stone. Balloons bounce higher. |
| Yellow | Quick. Sprint bursts. | Bright. Footprints stay visible. |
| Blue | Cool. Slide on wet stone. | Puddles. Streams travel farther. |
| Green | Rooted. Harder to launch with water pressure. | Vines. Short climbable color ropes appear. |
| Magenta | Mischief. Next throw copies a random nearby color. | Confetti gusts that push balloons. |

Players read the festival the way a fighting game reads frame data. Judges see a system.

### U2. Wash and paint are opposite verbs
Almost every Holi shooter only adds color. This concept also **removes** it.

- Dry gulal sticks.
- Water lays a film that can carry pigment or rinse it.
- A pure water stream on a heavily painted player creates a **secondary splash**: the color washed off flies onto whoever is behind them.

This creates betrayal, protection, and skill. Players can save a teammate by washing them, or weaponize their colors.

### U3. The body is a canvas with zones
Head, torso, arms, legs each hold pigment separately.

- Legs painted blue: better slides.
- Arms painted red: stronger throws.
- Torso painted green: harder to launch.
- Face fully painted: the nameplate becomes a rangoli and bots treat the player as “in the festival”, changing their behavior.

A full rainbow body is a build, not a death.

### U4. Dominant color transformation
When one color passes 60% of the body:

- The silhouette gains a soft aura of that color.
- One festival technique unlocks for 20 seconds (not a superhero laser).
- Examples: Red = “Gulal Clap” (a short cone of powder from both hands). Yellow = “Phag” sprint that leaves a paintable ribbon. Blue = “Pichkari Slide”.

At 100% of mixed colors, a player becomes a **Rang Avatar** for a short time: beautiful, loud, and a high-score target. Everyone wants to be the avatar. Everyone wants to paint the avatar. That tension is the match.

### U5. Architecture remembers the match
Stone, cloth, and water store pigment differently.

- Cloth (saris on lines) soaks and drips later.
- Stone holds dry gulal until water streaks it downward.
- Water stores a moving average of colors thrown into it.

The map at minute 4 is a painting of how the match was played. Judges remember screenshots like this.

### U6. Joy is a shared resource
There is no health. There is **Joy**.

- Beautiful plays (long arcs, chain drips, rainbow bonuses) raise everyone’s Joy.
- Dull point-blank spraying raises score slowly and does not raise Joy.
- If Joy hits the festival peak, the dhol speeds up, NPCs dance, and a color rain starts. During color rain, mixing is wild and scores are doubled.

The game rewards being impressive, not efficient in a grim way.

### U7. Call-and-response Holi
Players can tap a “Bura na mano, Holi hai” emote.

- Emoting at someone just painted within 3 seconds grants both players Joy and a small clean patch (forgiveness).
- If they emote back, a short alliance forms: their colors stop overwriting each other and instead **outline** each other, making a duo spectacle worth more points.

This is culturally specific and mechanically real. It is not a taunt copied from a hero shooter.

### U8. Balloon physics as the skill ceiling
Balloons are not hitscan reskins.

- Fill level changes arc and burst size.
- Wind from ceiling fans and festival flags bends them.
- A balloon that bursts on a dripping cloth causes a second drip event one second later.
- Banking a balloon off a balcony into a color pool is the clip people replay.

Hitscan pichkari is the beginner tool. Balloons are the mastery tool.

### U9. One-match personal story
At the start, the player picks a **role in the family**, not a class with guns:

- The Cousin (fast, small balloons)
- The Uncle (bucket, slow, huge)
- The Artist (precise hand smear, cares about rainbow bonus)
- The Musician (weaker throw, but presence raises Joy faster near the dhol)

Roles change how players celebrate, not which weapon is statistically best at deleting people.

### U10. Photo trophy instead of kill feed
End of match:

- Freeze everyone.
- A camera dollies to the highest Style score.
- The screenshot is saved in the results UI.
- Rankings are Rang (coverage dealt), Splash (area), Joy (shared), Style (difficulty of shots).

No deaths. No K/D. The sport is visible.

---

## 4. Extreme ideas (the tier a generic AI answer will miss)

These are designed so that a prompt like “Holi 3D game like a friendly shooter in Unity” does **not** produce them. They combine a non-obvious verb, a Holi-specific cultural truth, and a competitive loop. Pick **one** extreme idea as the signature system. Do not stack all four or the game will not ship.

### X1. The Drip Clock (signature recommendation)
**One sentence:** Color does not score when it hits. It scores when it finishes traveling.

Dry gulal sticks where it lands and does nothing yet. Water does not “damage”. Water **wakes pigment up** and gravity finishes the painting.

Loop:
1. Throw dry gulal onto balconies, hanging saris, rooftops, and people. It sits as dust.
2. Later, spray water or burst a balloon above that dust.
3. Pigment liquefies and drips, streaks, or waterfalls onto whoever is below, seconds later.
4. Score is paid on the **arrival** of the drip, with a multiplier based on how far it traveled and how many surfaces it crossed.

Why this is extreme:
- It is not paintball, Splatoon, or a color-bar filler.
- Skill is planning in time, not only aim.
- The map becomes a Rube Goldberg machine made of Holi.
- A generic AI suggests “shoot color, fill bar”. It does not suggest **delayed scoring through architecture**.

Why players love it:
- The plan pays off after the player looks away. That is a laugh-out-loud moment.
- Beginners still have fun spraying people directly (direct hits score small and immediately).
- Masters set up three-story drips and feel like artists.

Target judge reaction:  
“They made the building part of the weapon.”

Implementation sketch (Unity):
- Surfaces have a `PigmentLayer` component: color RGB, dryness 0–1, capacity.
- Dry hits increase pigment and dryness.
- Water hits reduce dryness. When dryness crosses a threshold, spawn a `Drip` projectile downward along a precomputed drip path (cloth edge, balcony lip, wall streak).
- `Drip` carries color and a `travelScore`.
- On player contact, `ColorBody.Apply(color, amount, travelScore)`.
- Use a small fixed set of drip anchors per mesh (hand-placed empty GameObjects). Do not simulate full fluid. Fake it beautifully.

### X2. White is the rarest color
**One sentence:** Everyone starts in white clothes. White is not empty health. White is the only color that can **frame** other colors, and framing is how players score big.

Rules:
- Painting someone is easy and worth little.
- Leaving intentional **white negative space** (a clean collar, a clean dupatta border, a rangoli of unpainted skin between colors) is worth a lot.
- There is a “Read the cloth” button that briefly shows the pattern score of a player: contrast, symmetry, and white canals.
- Washing is how players sculpt, not how they heal. Erasing is part of drawing.

Why this is extreme:
- It inverts the shooter goal. More paint is not always better.
- It uses a real Holi image: white clothes becoming art, not a health bar going down.
- A generic design rarely rewards restraint in a game whose fantasy is covering people.

Player joy:
- Creative players feel seen.
- Aggressive players still score, just less efficiently.
- The end photo looks like design, not noise.

Implementation sketch:
- Body is divided into ~12 zones (easy, not a full 3D paint texture if time is short).
- Each zone: empty (white) or a color id.
- Pattern score runs on the zone graph: adjacent different colors = contrast; symmetric limbs = symmetry; white zones that separate two saturated zones = canals.
- Update the score once per second, not per particle.

### X3. The Song Is the Match Timer
**One sentence:** There is no numeric timer. A Holi song plays, and the rules change on each musical section.

Structure of a 3-minute match:
- **Alaap / intro (0:00–0:30):** only dry gulal. Teaching the dust.
- **Mukhra / chorus (0:30–1:15):** water unlocked. Drips begin. Joy rises.
- **Antara (1:15–2:00):** balloons unlocked. Wind gusts on the beat.
- **Final chorus (2:00–2:40):** color rain. All drips resolve faster. Double style score.
- **Last line:** everyone freezes on the final dhol hit. Photo.

Why this is extreme:
- The festival’s music is the rulebook.
- Players learn by listening, which is how Holi actually feels in a street.
- A generic design uses a 180-second UI timer and a progress bar.

Player joy:
- The match has verses. People remember “the balloon part” the way they remember a song.
- No anxiety countdown until the very end. The last chorus feels like a celebration, not a buzzer.

Implementation sketch:
- `SongDirector` script with a timeline (or a list of timestamps).
- It enables weapon prefabs, wind volumes, and the color-rain particle parent.
- UI shows the current section name in Hindi and English, not a harsh clock. A thin musical progress ring is allowed.

### X4. Scoring the Crowd’s Memory
**One sentence:** Players are not the main scoreboard. The street is. NPCs remember who made them laugh.

Loop:
- Civilian celebrators dance, flinch playfully, and **retell** events.
- A big drip, a rooftop bucket, or a rainbow balloon makes nearby NPCs cheer and store a “story token” pointing at the thrower.
- Stories spread: an NPC who saw the play walks to the well and tells another NPC. That second NPC now cheers when that player is nearby, even if they never saw the play.
- Match score is the size and reach of those stories, not body coverage alone.

Why this is extreme:
- It is a reputation game hiding inside a Holi brawl.
- It uses the social truth of the festival: the best moment is the one the whole lane talks about.
- Generic AI output targets enemy health bars.

Player joy:
- Players feel famous inside the match, not merely numerically ahead.
- Quiet clever plays can outscore loud spam if the crowd carries them.

Implementation sketch:
- 8–12 simple NavMesh NPCs.
- Each has a list of `Story { playerId, impressiveness, hops }`.
- On cheer, they path toward a gossip point (well, stage).
- On arrival they copy the story to one other NPC and increment hops (max 3).
- Score = sum of impressiveness × hops.

**If only one extreme system is built, build X1 (The Drip Clock).** It is the most visible, the most clip-friendly, and the most feasible in Unity without a research project.

---

## 5. What makes a player happy and satisfied

Satisfaction is designed, not hoped for. These are non-negotiable feel rules.

### Moment-to-moment
- Throw on mouse / right trigger. Something colorful happens in under 100 ms: a puff, a stream, or a balloon leaving the hand.
- Direct hits always do **something** immediately, even if the big score is delayed. Never make the player wonder if the game heard them.
- Impacts are readable at a glance: dry = dust puff, water = streak, balloon = radial splash, drip = a falling ribbon.
- Camera is stable. No violent shake. A tiny tilt on bucket dumps is enough.
- Movement is slightly playful: a short hop, a slide on blue puddles, mantling onto a courtyard ledge. Not a military sprint.

### Mastery without punishment
- Missing is funny, not humiliating. A balloon that hits the thrower's own foot paints them and a nearby friend, and both get a tiny Joy pip for the accident.
- No one is eliminated and forced to watch. A full Rang Avatar is powerful and targetable, and stays in play.
- Bots tease. They do not spawn-camp. They celebrate when they land a shot (a small dance) so losses feel social.

### Emotional target
The player should finish a match and say one of these:

- “Did you see the balcony drip onto all three of them?”
- “I looked like a painting.”
- “The song’s last chorus was chaos in the best way.”

They should never say:

- “I died and waited.”
- “It was paintball with pink textures.”
- “I did not know what to do.”

### Session shape (so it feels complete)
1. Main menu with the name **Rang Barse**, a short line “Bura na mano, Holi hai”, and a Play button.
2. 20-second courtyard warmup with floating hints: Dry dust. Then water. Then watch it fall.
3. One full match of about 3 minutes.
4. Photo + four scores.
5. Rematch and Quit.

That loop, polished, beats a huge unfinished mode list.

---

## 6. The winning concept (build this, not a pile of ideas)

### Title
**Rang Barse**

### Logline
A 3D Holi courtyard brawl where dry color waits on cloth and stone, and water decides when the painting falls. The song changes the rules. The match ends as a photograph, not a kill feed.

### Implemented pillars
1. **The Drip Clock (X1)** — signature originality.
2. **Four readable tools** — gulal pouch (dry), pichkari stream (water), water balloon (arc + burst), bucket (heavy dump from height).
3. **Body zones (simplified U3)** — 6 zones, not 12, if time is tight: head, torso, arms, legs. Each zone shows color. Direct paints score small. Drip paints score big.
4. **The Song Is the Match (X3, simplified)** — three sections only: Dust, Water, Festival Rain. A real timer may exist in the code; the UI speaks in sections.
5. **Photo ending (U10)** — freeze, dolly, show Rang / Splash / Joy / Style.
6. **One map** — a two-level courtyard: ground, balcony, hanging cloth, a well, a small stage. This is enough for drips to matter.
7. **Bots** — 3 bots so the game is playable alone. Personalities can be simple (near, far, balcony camper).

### Out of scope
- Online multiplayer. Local player + bots is complete. Netcode is a risk to completeness.
- Full fluid simulation.
- Ten weapons.
- A story campaign.
- Realistic violence, ragdoll “deaths”, or military UI.

### Player fantasy in one match
The player dusts the hanging saris with magenta, climbs, waits for the chorus, and cuts the cloth with a water stream. Three bots walk underneath. The color falls in ribbons. The crowd cheers. The song’s last hit freezes the courtyard and the camera finds the player, covered in the same magenta, smiling in a white kurta that is no longer white.

---

## 7. How it should be implemented in Unity

### 7.1 Project setup
- Unity 6 LTS with **URP** (Universal Render Pipeline) for bright colors and bloom.
- New project name: `Rang Barse`.
- Use the **New Input System** consistently across all controls.
- Target a **WebGL** build for the deployed link, plus a Windows build if WebGL is too heavy. Test WebGL early. Particles and realtime lights are the usual cost.

### 7.2 Suggested folder structure

```text
Assets/
  Art/
    Materials/
    Models/
    Textures/
    Animations/
  Audio/
    Music/
    SFX/
  Prefabs/
    Players/
    Tools/
    Drips/
    Environment/
    UI/
  Scenes/
    MainMenu.unity
    Courtyard.unity
  Scripts/
    Core/
    Player/
    Color/
    Tools/
    AI/
    UI/
    Audio/
  Settings/
  ThirdParty/          (store or free packs, untouched)
```

Third-party assets stay in `ThirdParty` so credits stay honest and project code stays readable.

### 7.3 Core scripts (keep them small and named clearly)

| Script | Responsibility |
|---|---|
| `GameManager` | Match state: Menu, Dust, Water, Festival, Photo, Results |
| `SongDirector` | Section timestamps, enables tools, starts color rain |
| `PlayerController` | Move, look, jump, short mantle |
| `ToolController` | Equip and fire the four tools, ammo/refill |
| `GulalPouch` | Arc toss, dry pigment on hit |
| `Pichkari` | Short ray or capsule stream of water |
| `WaterBalloon` | Rigidbody projectile, burst radius |
| `BucketDump` | Slow windup, large water volume below and in front |
| `PigmentLayer` | Stores color and dryness on a surface anchor |
| `Drip` | Moves along a path, carries score, paints on contact |
| `ColorBody` | 6 zones, applies color, computes coverage |
| `Scoreboard` | Rang, Splash, Joy, Style per player |
| `BotBrain` | Simple states: Wander, SeekBalcony, Throw, FleeCrowd |
| `PhotoFinale` | Disables control, moves camera, shows results |
| `JoyMeter` | Rises on stylish events, triggers rain earlier if high |
| `HintUI` | One line of teaching text per section |

Rules for code quality (judges read this):
- One class, one job.
- Public fields that designers must tune use `[SerializeField]`.
- No giant `Player.cs` that throws, paints, scores, and plays music.
- Names say what they are: `dryness`, `travelScore`, `zoneId`. Not `val1`.
- Comments only where the drip rule is not obvious.

### 7.4 Data flow

```text
Tool hit
  -> if dry: PigmentLayer.AddDust(color)
  -> if water: PigmentLayer.Wet()
       -> if wet enough: spawn Drip(color, travelScore)
            -> Drip hits ColorBody zone
                 -> Scoreboard.Add Rang + Style
                 -> JoyMeter.Add
                 -> VFX + cheer SFX
```

Direct body hits skip the surface and call `ColorBody.Apply` with a small style multiplier (1.0). A drip that crossed 2 or more anchors uses a multiplier (1.5, 2.0, 2.5 capped).

### 7.5 Visual rules (URP)
- White cloth albedo, then a second material or mesh overlay per zone that lerps toward the zone color. Do not try a full dynamic paint shader on day one.
- Bloom slightly high so pigments glow. Keep the courtyard geometry simple and readable.
- Dry VFX: short-lived particle puff, no collision.
- Wet VFX: stretched ribbon mesh or particle trail moving along the anchor chain.
- Hang 6–10 cloth planes. They sell the fantasy more than a detailed city.

### 7.6 AI (good enough, readable)
`BotBrain` states:
- **Wander** the ground.
- **SeekBalcony** if the bot’s role is “uncle” and the bucket is ready.
- **Throw** if a player or a dusty cloth is in range.
- **StepAside** if a drip warning decal appears on the ground (big drips are telegraphed with a faint colored circle for fairness).

Telegraphing is important. A brilliant drip that the victim could not see feels like a bug. A faint shadow of the coming color feels like festival mischief.

### 7.7 UI
- Menu: title, Play, How to Play (4 icons), Credits, Quit.
- HUD: current song section, four tool icons with refill pips, a small body diagram of the player's 6 zones, Joy as a dhol icon filling up. No red health bar.
- Results: photo, four numbers, Rematch, Menu.
- Font: a clear Latin font plus a Devanagari font that actually supports the title. Test the glyph for रंग बरसे. Do not assume a default font can draw it.

### 7.8 Audio
- One looping percussion bed that adds layers per section, or one edited track with the sections baked in.
- SFX: cloth puff, water stream, balloon pop, drip tick, cheer, dhol hit.
- Use only audio licensed for shipping. Note every source in `Documentation/AssetCredits.md`.

### 7.9 Fairness and feel numbers (starting values, then tune)
- Move speed: 5.5 m/s
- Jump: enough to catch a low ledge, not to skip the courtyard
- Gulal cooldown: 0.45 s
- Pichkari: continuous, empties a small tank in 4 s, refills at the well in 2 s
- Balloon cooldown: 1.1 s
- Bucket cooldown: 6 s, windup 0.7 s
- Drip travel time per floor: about 0.6 s so the cause stays readable
- Match length: 3 minutes
- Direct hit score: 10
- Drip score: 10 × surfaces crossed (max ×3) + small Joy

### 7.10 AI-assisted coding guidelines
When using code-generation tools:
- Always enforce the Drip Clock rule with separate classes (`PigmentLayer`, `Drip`, `ColorBody`). Reject any implementation that introduces health, kills, or a single `float colorBar`.
- After every generated script:
  - Read it.
  - Rename vague fields.
  - Delete unused usings and dead code.
  - Ensure every script is clear enough to explain out loud.

### 7.11 Build order (do not skip ahead)
1. White capsule character moves in a grey courtyard.
2. Gulal pouch paints a cube’s `PigmentLayer` (debug color on the cube).
3. Water creates a drip that falls to a second cube.
4. Drip paints a second character’s zone and adds score.
5. Replace cubes with balcony, cloth, and well.
6. Add balloon and bucket using the same `PigmentLayer` API.
7. Add 3 bots.
8. Add song sections that unlock tools.
9. Add menu, results photo, credits.
10. Only then: beauty, bloom, music, extra VFX.
11. WebGL build. If performance lags, reduce particles and realtime lights before adding features.

A playable grey version at step 6 is worth more than a beautiful menu and no drip.

### 7.12 Performance budget for WebGL
- One directional light plus a few baked or mixed lights.
- Particle systems capped. No per-frame `Instantiate` storms. Pool balloons, puffs, and drips.
- Low-poly courtyard. Texture atlases where possible.
- Test in a browser, not only in the Editor.

---

## 8. GitHub, README, LICENSE, and the deployed link

### Repository
- Name: `Rang-Barse`
- Public.
- Unity `.gitignore` committed **before** the Library folder. Never commit `Library/`, `Temp/`, `Obj/`, `Logs/`, or `UserSettings/`.
- `main` branch. Small commits with plain messages:
  - `Add pigment layer and drip scoring`
  - `Unlock balloon during water section`
  - `Add results photo and credits`

### LICENSE
MIT is the default for original project code if third-party assets remain separated. Write in the README: “Code is MIT. Third-party assets remain under their own licenses listed in Documentation/AssetCredits.md.”

### README sections (compulsory, in this order)
1. Project overview and objectives  
2. Festival theme and concept  
3. Game features and gameplay mechanics  
4. Technology stack and tools  
5. System architecture and project structure  
6. Installation, setup, and execution  
7. Screenshots and/or screen recordings  
8. Credits and references  

Put the **play link at the top**, above the fold, so an evaluator does not hunt.

Also include `Documentation/GameDesign.md` (trimmed to what actually shipped) and `Documentation/AssetCredits.md`.

### Deployed link
Best path for a Unity game:
- Build **WebGL**.
- Upload to **itch.io** as a public HTML5 game.
- Put that itch.io URL in the README and in the submission form.

If WebGL is not stable in time:
- Upload a Windows build to itch.io.
- Make the page public.
- Write one sentence in the README: how to download and play.
- Keep trying WebGL, because “click and play in the browser” is kinder to judges.

The public link must work on any device, not only a local development machine.

### Definition of “complete” for this competition
- Main menu works.
- A new player can finish one match unassisted.
- Scoring is visible and correct.
- Rematch works.
- Credits name all external assets.
- No console errors in the happy path.
- README matches the shipped game. Cut features are not documented as implemented.

---

## 9. How this maps to the six marks

| Criterion | What Rang Barse shows |
|---|---|
| Creativity and Innovation | Score happens when color finishes dripping, on the beat of a song |
| Uniqueness and Originality | Not paintball, not Splatoon, not “fill the color bar” |
| Gameplay and UX | Four tools, telegraphed drips, no death-waiting, 3-minute match |
| UI/UX and Visual Design | White cloth turning into a painting, Hindi title, photo ending, no military HUD |
| Technical Implementation | Pigment layers, pooled projectiles, bots, WebGL build |
| Code quality | Small scripts, clear names, ThirdParty separated, design doc matches code |

---

## 10. Originality guardrails

Do not:
- Copy a commercial game’s characters, maps, or UI layout.
- Use “Holi” assets that include someone else’s logo or unlicensed music.
- Describe the game in the README as “like [famous shooter] but Holi”.
- Ship a template arena and only recolor the bullets.

Do:
- Credit every pack with author and URL.
- Keep the drip, song, and photo systems in dedicated project scripts even if the character controller started from a template.
- Show a before/after in the README: the template baseline, and the original systems added. Judges trust honesty plus a visible original system.

---

## 11. Shortlist pitch (use a tightened version of this in the README)

Rang Barse is a complete 3D Holi game about patience and celebration. Players dust balconies and hanging cloth with gulal, then wake that color with water so it falls onto the courtyard below. A Holi song changes the tools as the match goes on. Nobody is eliminated. The match ends on a photograph and four scores: Rang, Splash, Joy, and Style. The building is part of the weapon, and the festival is the rulebook.

---

## 12. Cut priority (never cut the drip)

Cut first, never cut the drip:
1. Cut roles (Cousin / Uncle / Artist). Everyone shares the same four tools.
2. Cut Joy as a separate meter. Keep Style on the scoreboard only.
3. Cut the bucket. Three tools still read as Holi.
4. Cut NPC gossip entirely.
5. Cut the third song section’s special rules and just intensify VFX.

Never cut:
- One original scoring rule (the drip).
- A finishable match.
- Menu, credits, and a public play link.

---

## 13. One-page build contract

**Name:** Rang Barse  
**Fantasy:** Friendly competitive Holi. Paint with powder, water, balloons, and buckets.  
**Signature:** Dry color waits. Water makes it fall. Score arrives with the drip.  
**Match:** About 3 minutes, guided by song sections (Dust, Water, Festival).  
**Map:** Two-level courtyard, cloth, balcony, well.  
**Opponents:** 1 local player + 3 bots.  
**End:** Photo and four scores. No deaths.  
**Engine:** Unity + URP + C#. Antigravity may draft boilerplate only.  
**Ship:** Public GitHub (`README`, `LICENSE`, credits) + itch.io play link.  

If a feature does not serve this page, it waits until after the build is playable.
