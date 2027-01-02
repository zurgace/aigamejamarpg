# Cinematic Spec — Opening, Kidnapping, Boss Intros and Ending

> **v0.7.8 — REX MODE's decisions (Jan 2, 2027).** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**:
>
> 1. Sector 4 is **cut entirely**: Lantern Ward, Lantern Span, its three squads and the fight. The cut is final.
> 2. Miyako is a **stationary healer at the rest stops and the infirmary, with voiced lines**.
> 3. Her kit is **retired with no replacement**.
> 4. **Ending A:** Miyako stays out, and the bride's mask slip is unchanged.
> 5. **Add the two held final-approach squads now.** `FINAL_P1` and `FINAL_P2` are in every run and every build: 18 robots, about **+2.0 min skilled / +3.2 min first-timer**, **no XP and no scrap**. Total stays **842**.
> 6. The Pairing Lounge is the **engagement setting**; picking a girl means picking the House the hero marries into (`docs/lore.md:117`).
>
> **Run time (skilled / first-timer, min):** MVP **33.3 / 54.4**, Target **33.3 / 54.3**. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own, not jam rules.
>
> **This v0.7.8 block overrides any older line in this document, including the v0.7.7 block.** GDD v0.7.8 is the main reference.

> **v0.7.7 — Miyako companion (Jan 1, 2027).** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`). GDD v0.7.7.
>
> - **Pick:** **pick 1 of 8**. Eight portrait frames P1–P8 on the circle; P9 (G9 Miyako) is removed, and the ninth portrait button is removed. **PROPOSED:** Miyako stands at the lounge edge, off the circle, as the hero's bodyguard, with no portrait and no selection.
> - **Kidnapping:** always seven rivals. The eight-rival picked-Miyako variant, the "The other eight surround {chosen}." card and Operator5 are retired. **PROPOSED:** Miyako does not intervene, because the treaty bars the hero's bodyguards from fighting (`docs/lore.md:52`).
> - **Sweet scene and ending:** Miyako has no sweet scene and no reunion. Her lines in §2 and the ending table are retired. Ending A is final (v0.7.8): Miyako stays out, and the chosen bride's reunion and mask slip are unchanged.
> - **Boss intro:** Miyako's Sector 4 intro and gear-tear are retired. The Heptarch intro always lights **four** operator plinths; plinth 5 stays dark; the picked-G9 intro line is retired.
> - **Rest-stop beats (v0.7.8):** When the hero rests at S1-RC, S2-RC, S3-RC or FINAL-RC, Miyako plays `miyako_heal` (repurposed) and says her voiced line (GDD §6.5). No camera lock, no input lock; the line shows as a subtitle.
> - **Art list:** nine sweet and nine possessive portraits become eight and eight. No Miyako portrait is needed.
> - **Acceptance:** for all eight picks, hair colour persists, only the chosen girl has the magenta accent, and exactly seven unpicked girls appear as rivals.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** Build spec for Unity URP, based on GDD **v0.6.4**, `boss-final-heptarch.md` §7 and §11, the sector boss specs and `parallel-work-breakdown.md`. Originally checked against `claude-mode` at `132d539`. Updated for REX MODE's approved Miyako decision (Jan 1, 2027, 1:37 PM ET) from GDD **v0.6.9** and the approved `sector4-miyako-stretch-spec.md`; that update was checked against `claude-mode` at `ee93c44`. This spec keeps all existing timings.
> **Conventions:** Seconds, 60 FPS reference. Intervals include their start and exclude their end. **Every new timing, camera, line, value and event below is PROPOSED.** Existing event names are kept. Axes: +X right, +Y up, +Z forward.
> **Music is on hold.** Music entries are placeholders only. Every scene plays completely with SFX, ambience and subtitles, and no timing depends on music.

## 1. Rules for all cinematics

- All characters are clearly adult, original archetypes and livestream-safe. Use normal personality outfits (GDD §14). No low camera angles aimed under clothing, no nudity and no sexual content. The capture uses a light field and causes no injury.
- **The protagonist is completely silent.** He has no voiced lines and no dialogue or inner-thought subtitles. He acts through posture, head turns, steps and his astral left hand. Neutral objective text such as "Find {chosen}." is UI, not his speech.
- All other dialogue is subtitled with the speaker's name. MVP ships subtitles only. If recorded voices are added later (open decision, GDD §15), only the women receive them.
- The katana is always on the hero's **left hip**, and he draws it with his **right hand**. His left hand is the translucent cyan astral hand `#00F0FF`, with constellation lines, ending at the wrist cuff. He already has it in the lounge. He does not carry the katana until the cut to T0.
- `{chosen}` is the saved chosen girl's display name. No spoken line names another specific rival.
- Subtitles sit at the bottom centre, maximum two lines, on a dark backing strip. Sector cards go at the upper left.
- Pause freezes the Timeline, subtitles and cinematic audio. Restore `Time.timeScale = 1` at every exit.
- Audio cues marked **new** still need to be made. Other named SFX and ambience cues refer to existing audio files or existing cue names.

**MVP** is the cheap version: UI text cards, portraits (or labelled capsules if a portrait is missing), fixed cameras and simple position lerps. **Target** adds character animation, facial expressions and camera movement. Both use one event dispatcher and the same event times.

| Sequence | Duration | Clock |
|---|---:|---|
| Title and hair colour | Player-paced | 40 s budget for both |
| Arrival | 4.0 s | `TL_Arrival`, from 0 |
| Pick 1 of 9 | Player-paced, 100 s budget | No Timeline; input-driven |
| Sweet scene | 5.0 s | `TL_Sweet`, from confirmation |
| Kidnapping | 26.0 s | `TL_Kidnapping`, restarts at 0 |
| Boss intros | See §5 and §11.3 | Existing per-boss Timelines |
| Ending | 18.5 s to title card; 150 s budget for the whole ending segment | `TL_Ending`, from start of final deathblow |

Scripted opening: 4 + 5 + 26 = **35 s**, as in GDD §6.2.1.

## 2. Title, hair colour and Pairing Lounge

### 2.1 Title and hair colour

| Shot | Time | Camera | Blocking and UI | Audio and events |
|---|---|---|---|---|
| Title | 0–1.0 s fade in, then waits | MVP: title UI over a still image of the tower top. Target: wide shot of the top of the megastructure with a very slow drift, disabled by reduced motion | **[TITLE]**, **Start**, **Quit** | `amb_lounge_air_loop` **new**: high-altitude wind and soft electrical hum. Music: `MUS_TITLE` (placeholder) |
| Enter setup | 0.3 s transition | Cut to **C-Hair** | Start opens hair setup | `ui_confirm` |
| Hair colour | Player-paced | **C-Hair**, fixed full-body three-quarter view, camera 1.6 m high and 3.2 m from the hero. Without a 3D preview, use a hero portrait with recoloured hair | Hero idles without the katana. Heading **"Hair colour"**. One row of **six 48 × 48 px swatches**, with the selected colour's name beneath. Left/right previews instantly | Each change: `ui_hover`; `OnHairPreview(index)` |
| Confirm hair | 0.3 s fade | Fade to `Opening` | Save hair colour and load `Opening` | `ui_confirm`; `OnHairConfirmed(index)` |

- **Colour only.** Six colours (GDD §2.1): Black `#313035`, Brown `#583D2C`, Blonde `#D1AE80`, Silver-white `#CDCCCF`, Red `#93342F`, Blue `#40547B`. First launch defaults to **Black**; later launches may preselect the last saved colour, as the current picker does. Recolour hair only. No hairstyle, name or other customization.
- Back from hair setup (Esc / gamepad B or Circle) returns to the title without starting a run, with `ui_back`.

### 2.2 Lounge cameras and layout

Use GDD §6.2.1. The lounge is a cutscene set; the player does not walk here.

| Camera | Position | Look at | Vertical FOV at 16:9 | Use |
|---|---|---|---|---|
| **C1** | (0, 1.8, −11.2) | (0, 1.3, 0) | 43.0° | Arrival, pick, sweet scene |
| **C2** | (−7.5, 4, −6.5) | (0, 1, 0) | 36.0° | Surround, sector claims, capture, drone exit |
| **C3** | (6.5, 2, 5) | (11.8, 1.2, 0) | 29.4° | Katana drop |
| **C4 (new)** | (2.2, 1.65, −5.6) | (0, 1.5, −8) | 32° | Target hero reaction; fixed eye-level front three-quarter shot |

- Hero starts at **H (0, 0, −8)**, facing +Z.
- Portrait frames P1–P8 stand on a circle of radius 5 m at 0°, 45°, 90°, 135°, 180°, 225°, 270° and 315°. P1 = G1 Lian through P8 = G8 Mireille. **P9 = G9 Miyako** stands on the same circle at **22.5°**, between P1 and P2 (§11.1). The overlay uses the same stable G1–G9 order. Operator order is different (§3.1).

### 2.3 Arrival — 4.0 s

**Engagement framing — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** the Pairing Lounge is where the hero becomes engaged. Picking a girl means picking the House he marries into (`docs/lore.md:117`). The wording below is **PROPOSED**. Keep the location name "Pairing Lounge" and all timings. All characters are clearly adults; the engagement is shown as a formal alliance.

| Moment | v0.7.8 text |
|---|---|
| Arrival location card, 1.0–2.5 s | **"Pairing Lounge"**, with **"The top of the tower. Tomorrow is the wedding."** beneath |
| Pick screen heading | **"Pick 1 of 8"** |
| Pick prompt | **"Choose the House you will marry into."** |
| Detail panel, in addition to name, style and one-line intro | **"House {name}"** |
| Confirm button | **"Become engaged to {name}"** |
| Sweet scene, small card 0.5–4.5 s, upper left, clear of the subtitle | **"Engaged to {name} of House {name}"** |
| Kidnapping text card, 0.3–2.8 s (MVP text-card version and greybox flow) | **"The seven rival Houses surround your bride, {chosen}."** |
| Kidnapping operator line, 15.0–19.8 s | **"We'll take {chosen} to the cradle. Fight alone; the treaty says so."** |
| Kidnapping final caption, 24.2–26.0 s, MVP and Target | **"Treaty: cross their lands and defeat their champions to win her back."** |
| T0 objective | **"Find your bride, {chosen}."** |

| Time | Camera | Blocking and UI | Audio and events |
|---|---|---|---|
| 0.0–1.0 | C1, fade from black | Hero at H. Eight portrait frames visible | `OnCinematicStarted("arrival")`; `amb_lounge_air_loop`. Music: `MUS_LOUNGE` (placeholder) |
| 1.0–2.5 | C1 | Location card, upper left: **"Pairing Lounge"**, with **"The top of the tower. Tomorrow is the wedding."** beneath. Hero lifts his head toward the display | `lounge_display_on_01` **new**: soft display chime |
| 2.5–4.0 | C1 | Location card fades out; hero stays at H | — |
| 4.0 | C1 | Enable the pick overlay | `OnCinematicEnded("arrival", false)`; `OnLoungePickOpened` |

Target: C1 may begin 0.6 m behind its listed position and settle onto it by 3.0 s. MVP: hold C1 fixed, or show a still portrait collage with the same location card.

### 2.4 Pick 1 of 8 — player-paced

**MVP layout:** eight portrait buttons along the bottom, in one row of eight or two rows of four. Miyako has no button. Each shows her portrait and name. A detail panel on the right shows a larger portrait, name, **"House {name}"**, fighting style and one-line intro. Do not preview the resulting boss lineup.

**Target:** the same overlay. The focused 3D portrait frame brightens, and a girl with a finished model may appear as a portrait projection inside her frame.

Keep the existing two-step confirmation from `FlowScene`, because confirming locks the run.

1. **Focus:** arrows, WASD, D-pad, left stick or mouse hover moves focus. Start on Lian. Focus wraps. Show the one-line intro immediately and scale the focused button to 1.05 over 0.10 s. Fire existing `OnSelectionHover(girlId)` once per change and play `select_hover_01`–`09`, mapped to G1–G9. `select_hover_09` is **new**; until it exists, Miyako uses `select_hover_01`. The focus cue is purple `#8E5BD8`.
2. **Select:** Confirm (Enter, Space, gamepad A / Cross) or a click marks a provisional selection with a purple border and a check mark. The player can still select another girl.
3. **Confirm:** the confirm button is disabled until a girl is selected and reads **"Become engaged to {name}"**.
4. **On confirmation:** resolve the fixed slots **once**, including the interim substitute fallback if needed (GDD §7.2), save `RunLineup`, and fire existing `OnGirlSelected(girlId)`. Play `select_confirm_01` and disable the overlay. Further input cannot reroll the lineup.
5. **Magenta accent:** over the first 0.5 s of the sweet scene, apply magenta **`#E83BD0`** (proposed hex; GDD §14 reserves magenta for the chosen girl but gives no hex). Use a thin rim light on her, a magenta line under her subtitle name and a magenta ring on her portrait. Do not tint her whole outfit or edit shared base materials. Only the confirmed girl receives it. Reset it when a new run starts.

Prompt: **"Choose the House you will marry into."** This replaces the current text saying rivals are drawn from the seed.

| Girl | Style label | One-line intro (UI) | Sweet scene line | Sweet gesture (Target) |
|---|---|---|---|---|
| G1 Lian | Duelist | A proud commander who measures everyone by their character. | "I accept. Tomorrow, you marry into my House. Stand with me." | Formal nod, hand over her chest |
| G2 Rhea | Brawler | A loud, warm forge fighter who treats strangers like future friends. | "Ha! Engaged to me, then. My House will fix whatever you break." | Big grin and an open-handed wave |
| G3 Astra | Conductor | A calm star-navigator who always knows which way is home. | "Of all the alliances here, I'm glad you chose my House." | Small smile; her astrolabe disc settles |
| G4 Noa | Brawler | A blunt, friendly gunfighter who's always up for a fair contest. | "All right, fiancé. Let's see how our Houses get along." | Friendly two-finger salute |
| G5 Kaede | Duelist | A polite, precise swordswoman who listens before she speaks. | "Thank you. My House welcomes you, and I will stand beside you." | Small polite bow |
| G6 Iris | Sky acrobat | A sky acrobat who thinks standing still wastes a perfectly good floor. | "My House! Our wedding view will be the best in the tower." | Quick bounce in place and a wave |
| G7 Vela | Conductor | An inventor with a gadget for everything, and a few things nobody asked about. | "Oh, wonderful! My House has so much to show its newest member." | Pushes up her glasses and smiles |
| G8 Mireille | Duelist | A charming fencer who turns an ordinary hello into a ceremony. | "A lovely union. Save me the first dance tomorrow." | Small ballet step and a curtsy |
| G9 Miyako | Staff healer | A capable healer who complains while she patches you up. | "You picked me? ...Well. Stay close, then." | Looks away, then nods reluctantly |

These lines follow the working personalities in GDD §6.1, which are still unconfirmed.

### 2.5 Engagement scene (formerly sweet scene) — 5.0 s

| Time | Camera | Blocking and UI | Audio and events |
|---|---|---|---|
| 0.0–0.5 | C1 | For C1 only, fade out **P5** and the hero, which block the centre line. Chosen girl appears at **(0, 0, 0)**, facing −Z, in her normal outfit. Apply her magenta accent | `OnCinematicStarted("sweet")`; `OnChosenAccentChanged(girlId, true)`; `lounge_chosen_appear_01` **new** |
| 0.5–1.0 | C1 | She smiles toward the hero. Upper-left card from 0.5 to 4.5 s: **"Engaged to {name} of House {name}"** | `OnCinematicExpression(girlId, sweet)` |
| 1.0–4.5 | C1 | She performs her gesture and speaks | Her sweet line; `OnCinematicSubtitle(girlId, lineKey)` |
| 4.5–5.0 | C1 | Hold her smile. The other seven portraits dim slightly | — |
| 5.0 | Hard cut to C2 | Restore hero visibility and start the kidnapping | `OnCinematicEnded("sweet", false)` |

MVP: her portrait at the centre mark in C1, or a full-screen card with her portrait, magenta border and the same line. Target: C1 may also show a non-interactive portrait inset at the right edge so her smile reads at C1's distance; remove it at 5.0 s.

## 3. Kidnapping — 26.0 s

### 3.1 Bindings

This table applies when a main girl is picked. When Miyako is picked, use the eight rival marks in §11.2.

Read only the saved `RunLineup`. Operators follow the ordered list **Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra, Vela** (GDD §7.2). Rival angles are **180° + (i + 0.5) × 360° / 7**, with X = r sin(angle) and Z = r cos(angle). All face inward.

| Mark | Binding | Angle | Outer position, r = 3.6 m | Speaking position, r = 2.25 m |
|---|---|---:|---|---|
| R1 | Sector 1 boss, `bossIds[0]` | 205.7° | (−1.56, 0, −3.24) | (−0.98, 0, −2.03) |
| R2 | Sector 2 boss, `bossIds[1]` | 257.1° | (−3.51, 0, −0.80) | (−2.19, 0, −0.50) |
| R3 | Sector 3 boss, `bossIds[2]` | 308.6° | (−2.81, 0, 2.24) | (−1.76, 0, 1.40) |
| R4 | `operatorIds[0]`, operator speaker | 0.0° | (0, 0, 3.60) | — |
| R5 | `operatorIds[1]` | 51.4° | (2.81, 0, 2.24) | — |
| R6 | `operatorIds[2]` | 102.9° | (3.51, 0, −0.80) | — |
| R7 | `operatorIds[3]` | 154.3° | (1.56, 0, −3.24) | — |

Chosen girl G stays at **(0, 0, 0)**, facing −Z, with her magenta accent. She never appears in R1–R8. A pick that changes no default boss gives **Lian, Iris, Astra**, then **Miyako in Sector 4**, then the **Heptarch Engine**. Picking Miyako gives **Lian, Iris, Astra**, skips Sector 4 and goes to the **Heptarch Engine**. If the player picks Iris, the bosses are **Lian, Rhea, Astra, Miyako** and the operator speaker is **Kaede**, unless a saved interim fallback changed that lineup.

### 3.2 Shot list

| Time | Camera | Blocking | Dialogue and cards | Audio |
|---|---|---|---|---|
| **0.0–3.0** | C2 | Portrait display fades out during 0.0–1.0 s. Target: seven rivals appear at radius 4.6 m on their radial lines and close in to 3.6 m by 2.0 s. MVP: all seven are at 3.6 m on the cut. G looks from one rival to another; hero at H straightens | MVP text-card version only: **"The seven rival Houses surround your bride, {chosen}."** from 0.3 to 2.8 s | Stop `MUS_LOUNGE`; start `MUS_KIDNAPPING` (placeholders). `lounge_rival_appear_01` **new** at 0.0; footsteps 0.2–2.0 |
| **3.0–7.0** | C2 | R1 steps inward from 3.0 to 3.6 s, to radius 2.25 m, and **stays there** | **3.2–6.8 s:** R1 kidnapping line. Card **3.4–6.6 s**: **"Sector 1 — Skybridge Causeway"** and her name | Her quiet signature cue (GDD §6.6) at 3.0; `lounge_sector_card_01` **new** at 3.4 |
| **7.0–11.0** | C2 | R2 steps inward from 7.0 to 7.6 s and stays | **7.2–10.8 s:** R2 kidnapping line. Card **7.4–10.6 s**: **"Sector 2 — Foundry Stacks"** and her name | Same pattern |
| **11.0–15.0** | C2 | R3 steps inward from 11.0 to 11.6 s and stays. All three bosses are at 2.25 m | **11.2–14.8 s:** R3 kidnapping line. Card **11.4–14.6 s**: **"Sector 3 — Crown Spire"** and her name | Same pattern |
| **15.0–16.0** | C2 | **All three bosses step back together**, 1.35 m, from 2.25 m to 3.6 m. R4 raises a hand toward the ceiling. Drone begins descending from the docking ring at Y = 6 m. Operators stay at 3.6 m | **15.0–19.8 s:** R4: **"We'll take {chosen} to the cradle. Fight alone; the treaty says so."** | `capture_drone_hover_loop` starts at 15.0 |
| **16.0–20.0** | C2 | Bosses are at 3.6 m at **16.0 s**. Drone descends and narrows to radius **1.2 m**, enclosing G in a light field covering Y = 0–2.2 m, fully closed at **20.0 s**. G raises her hands to chest height. Hero takes half a step forward to (0, 0, −7.6) | Same operator line | `capture_drone_tractor_01` at 17.5 |
| **20.0–20.6** | C2 | The 4 m hatch opens. Its two leaves each slide 2 m along ±Z. Disable the floor collider as opening starts | Clear operator subtitle | `lounge_hatch_open_01` **new** |
| **20.6–22.4** | C2 | At **20.6 s** the hatch is fully open. Drone carries G straight down, reaching **(0, −4, 0)** at **22.4 s**. Both fade into the dark near the end of the descent. G looks toward the hero. Hero reaches out with his astral left hand; a few constellation threads stretch toward her and dissolve before reaching her | **20.6–22.4 s:** G's short abduction line | `capture_drone_flyoff_01` at 20.6 |
| **22.4–23.0** | C2 | Hide G and the drone. Hatch closes over 0.6 s and is **fully closed at 23.0 s**. Restore the floor collider | Clear subtitle | `lounge_hatch_close_01` **new** |
| **23.0–24.2** | C3 | Katana, still in its scabbard, slips from the +X wall rack at (11.875, 1.5, 0) and lands at **(10, 0, 0)** by 23.6 s | None | `lounge_rack_release_01` **new** at 23.0; `lounge_katana_drop_01` **new** at 23.6 |
| **24.2–26.0** | Target: **C4**. MVP: hold **C3** | Target: hero lowers his left hand, turns toward the +X wall and closes that hand into a fist. MVP: hold on the katana on the floor | MVP and Target caption: **"Treaty: cross their lands and defeat their champions to win her back."** | Lower ambience by about 6 dB at 24.2. No hero voice |
| **26.0** | **Smash cut**, picture and sound | Cut directly to T0. Hero stands at **(0, 0, 2)**, facing +Z, katana equipped. The pickup happened between shots. He never passes through the hatch | UI objective in T0: **"Find your bride, {chosen}."** for 3.0 s | Hard-stop lounge audio; start T0 ambience. Music: `MUS_T0` (placeholder) |

- The hatch never opens while any boss is inside radius 3.6 m. If a long frame crosses several beats, place every boss at 3.6 m before opening it.
- Do not use `capture_impact_01`; the drone does not strike her.
- Speaker names and sector cards keep each rival identifiable if C2 partially crops her.
- When Miyako is picked, all eight main girls surround her. Use the marks in §11.2 and the MVP text card **"The other eight surround {chosen}."** The timing stays the same.

| Girl | Existing kidnapping line if she is a boss (GDD §6.3) | New line if she is the chosen girl, 20.6–22.4 s |
|---|---|---|
| Lian | "Take {chosen} below. I'll make sure nobody follows." | "Remember this route!" |
| Rhea | "Seize her. I'll warm up the foundry." | "Hey! Let me go!" |
| Astra | "Take {chosen}. Nothing will get past me." | "Follow me down." |
| Noa | "Oh, come on. You picked {chosen}? Really?" | "Come find me, partner!" |
| Kaede | "Forgive us. This is how it must be." | "Please come after me." |
| Iris | "Come on, {chosen}, we're taking you downstairs!" | "I'll be downstairs!" |
| Vela | "Capture prototype, mark seven. Activate!" | "This wasn't my design!" |
| Mireille | "Darling {chosen}, you're coming with us." | "Save me a dance!" |
| Miyako | No boss kidnapping line; when she is not picked, she is first met in Sector 4 (§11.3) | "Well? Are you coming?" |

**Text-card MVP:** if the 3D lounge is unavailable, show one card per interval with the relevant portraits and the same timing: surround (3 s), three boss cards (4 s each), operator (5 s), hatch exit (3 s), katana (3 s). Generate every name from `RunLineup`.

### 3.3 Kidnapping events

| Time | Event |
|---|---|
| 0.0 | `OnCinematicStarted("kidnapping")`; begin async preload of `Tutorial` without activating it |
| 3.0 / 7.0 / 11.0 | `OnKidnappingBossStep(sectorIndex, girlId)`, sectorIndex 1–3 |
| 3.4 / 7.4 / 11.4 | `OnSectorCard(sectorId, girlId)` |
| 15.0 | `OnKidnappingBossesStepBack`; `OnOperatorSpeak(0, operatorIds[0], "kidnapping")`; `OnCaptureDroneStarted(chosenId)` |
| 16.0 | `OnKidnappingBossesCleared` |
| 20.0 | `OnCaptureClosed(chosenId)`, then `OnLoungeHatchOpening` |
| 20.6 | `OnCaptureDroneDescent(chosenId)` |
| 22.4 | `OnCaptureExited(chosenId)`; `OnLoungeHatchClosing` |
| 23.0 | `OnLoungeHatchClosed`; `OnKatanaDropped` |
| 24.2 | `OnHeroKidnappingReaction` |
| 26.0 | `OnCinematicEnded("kidnapping", skipped)`; `OnKidnappingFinished(chosenId, skipped)`; activate `Tutorial` |

### 3.4 T0 hand-off

Normal completion and skipping call the same function, which runs once: stop lounge audio, close the hatch, save the katana as equipped, set the T0 checkpoint and load `Tutorial`. Do not show a second kidnapping summary card. If T0 is still loading, hold the last frame until it is ready, then cut directly. Give control immediately. T0 uses only the starter kit; double jump remains locked until the Sector 1 boss.

## 4. Unity Timeline structure

| Timeline | Scene | Tracks and bindings |
|---|---|---|
| `TL_Arrival` | `Opening` | Cinemachine, location card, audio, signals |
| `TL_Sweet` | `Opening` | C1, chosen girl animation, expression, accent, signals |
| `TL_Kidnapping` | `Opening` | C2/C3/C4; `Hero`, `Chosen`, `Boss1`–`Boss3`, `Operator1`–`Operator4`, and `Operator5` when Miyako is picked; drone, hatch leaves, katana, portrait display; audio, signals |
| Existing boss intro Timelines | Sector arenas | Unchanged; see §5 |
| `TL_Ending` | `Cradle_Chamber` | Deathblow hand-off, engine, cradle, hero, chosen girl, lighting, audio, signals |
| Credits | `Ending` | UI timer or a simple credits Timeline |

- Bind from `RunLineup` before playing. Use role tracks, never one Timeline per girl. One `PlayableDirector` per sequence, wrap mode **None**. The current package manifest does not explicitly list `com.unity.timeline`; until Timeline is available, the existing timer code can drive the same event dispatcher for MVP.
- Animate proxy transforms in local scene coordinates and attach the bound characters to them, so every prefab shares the same motion.
- Dialogue signals send a line key, and the receiver reads the bound girl's data. A short speak gesture is enough; no lip-sync is required.
- Dispatch each signal once per playback. If one frame crosses several signals, dispatch them in time order.
- Add to `GirlData`: `loungeIntro`, `sweetLine`, `abductionLine`, `reunionLine`, `maskSlipLine`, `sweetPortrait`, `possessivePortrait`. Keep existing `kidnapping` and `bossIntro`.

| Shared event (new unless marked) | Payload | Effect |
|---|---|---|
| `OnCinematicStarted` | cinematic id | Lock gameplay input, hide combat HUD, save camera state |
| `OnCinematicSubtitle` | speaker id, line key | Show the subtitle; an empty key clears it |
| `OnCinematicExpression` | girl id, expression | Set sweet or possessive blend shape, or swap portrait |
| `OnChosenAccentChanged` | girl id, enabled | Apply or remove the chosen girl's magenta accent |
| `OnCinematicMusicCue` | cue placeholder id | Start or stop a music cue; no-op while music is on hold |
| `OnCinematicEnded` | cinematic id, skipped | Clear subtitles and cards for that sequence |
| `OnSelectionHover`, `OnGirlSelected` | existing `FlowEvents` | Pick focus and confirmed pick |

## 5. Boss intros and nameplates

**References only. Do not change any timing in this table.** Each boss spec remains authoritative.

| Boss | First intro | First nameplate | Retry intro | Source |
|---|---|---|---|---|
| Lian; Kaede and Mireille as Duelists | 5.33 s (16/3 s) | 2.67 s (8/3 s) | 2.67 s | `boss1-duelist-spec.md` §7.1 |
| Iris | 6.00 s | 3.00 s | 3.00 s | `boss-sector2-iris.md` §7.1 |
| Rhea; Noa until her own intro is specified | 6.00 s | 3.00 s | 3.00 s | `boss-sector2-rhea.md` §7.1 |
| Astra; Vela unless her future doc says otherwise | 6.40 s | 3.20 s | 3.20 s | `boss-sector3-astra.md` §7.1 |
| Heptarch Engine | 6.86 s (48/7 s) | 3.43 s (24/7 s) | 3.43 s (24/7 s) | `boss-final-heptarch.md` §7.1 |
| Miyako, Sector 4 | 6.00 s | 3.00 s | 3.00 s | `sector4-miyako-stretch-spec.md` §4.6; §11.3 below |

| Time | Camera | Blocking | UI and events |
|---|---|---|---|
| Existing first half | Target: camera direction from that boss spec; if none is given, a fixed eye-level medium-wide shot of the boss. MVP: fixed camera on the boss, or her portrait card | Existing per-boss intro animation. MVP: idle, or portrait with a small slide-in | `OnBossIntroStarted(bossId, isRetry)`. Hero waits silently at the entrance marker |
| Existing nameplate time | Same per-boss shot | Existing intro animation continues | `OnBossNameplate(bossId)`. Lower-left plate: **"{Girl} — Sector {n}"**, with an optional smaller sector-name line. Final: **"Heptarch Engine"**. Use her own palette, never the chosen girl's magenta |
| Existing second half | Same per-boss shot | Existing per-boss gesture | `bossIntro` from GDD §6.3. Iris starts her line at 0.0 s, as her doc specifies; other girls keep their own doc's timing. Sector 3 adds **"The Titan Core answers to whoever guards this spire."** |
| Last 0.4 s | Blend to lock-on | Both face each other | At the end: `OnBossCombatStarted`. Intro subtitles may continue over gameplay |

- Audio: per-boss signature cue, `nameplate_slam_01` on the nameplate, and arena ambience. Music remains the existing per-boss intro placeholder.
- The final intro lights operator holograms in plinth order. Operator 1 says **"All seven of us built this. Let's see you break it."** at 3.43 s. Four plinths light when a main girl is picked; plinth 5 stays dark. When Miyako is picked, five plinths light, and Operator 1 says **"We built this together. Let's see you break it."** at the same time (§11.2).
- The picked girl never appears as a boss.
- **Defeat continuity:** after a sector boss's final deathblow, including Miyako's (§11.4), play the existing 2.5 s gear-tear beat unchanged (GDD §2.2), framed on the hero's astral hand and her armor or weapon gear. She remains fully clothed in her plug suit. The **Heptarch Engine has no gear-tear** and goes directly to §6.

## 6. Ending

**Ending A — final — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** Miyako stays out of the ending. Do not place her in the Cradle Chamber during the ending, and play none of her lines there. The chosen bride's reunion and mask slip, including every personal line, shot and timing below, are unchanged.

### 6.1 Staging

The Cradle Chamber has a radius of 20 m; the cradle is at the back, Z = 20, on a 1 m dais. Play the final deathblow wherever it happens. On the **0.90 s cut** to the wide shot, move the inert engine to a background position such as **(8, 0, −2)** and place the hero at **(0, 0, 12)**, facing +Z, with his katana sheathed on his left hip. Remove adds and projectiles.

The chosen girl steps onto the dais at **(0, 1, 20)**, unharmed, in her **normal personality outfit** with her magenta accent. She was never a boss and is never shown gear-stripped. She runs to **(0, 0, 13.2)**, stopping **1.2 m** from the hero, and faces −Z.

| Camera | Position | Look at | Vertical FOV |
|---|---|---|---|
| **E0** deathblow | Existing side shot, 4 m from the core, 1.8 m high | Hero and mechanical core | Existing |
| **E1** wide | (−6, 4.5, 3) | (0, 2, 17) | 50° |
| **E2** cradle push | Start (−1.5, 2.0, 10); end (−1.5, 2.0, 12.5) | (0, 2.2, 20) | 40° |
| **E3** reunion two-shot | (−3, 1.55, 12.6) | (0, 1.45, 12.6) | 50° |
| **E4** mask slip | **Fixed** (0.65, 1.60, 11.8) | (0, 1.58, 13.2) | 32° |

E4 is offset beside the hero so his head does not block her face. Frame her face and shoulders only. In MVP and Target, E4 is one **fixed face-and-shoulders shot** from 13.00 to 18.00 s, with no push-in, pan, tilt or roll: **DECIDED (coordinator), open to change if REX MODE objects**. Set a fixed height offset per character to match her face. MVP uses fixed cameras: E1 for the wide and cradle shots, E3 for the reunion and E4 at (0.65, 1.60, 11.8), or portrait cards throughout.

### 6.2 Shot list

The clock starts when the **final deathblow starts**, matching the row values in `boss-final-heptarch.md` §11. Keep the 0.12 s hit-stop at impact; pause the cinematic clock during that hit-stop and resume afterward.

| Time | Camera | Blocking | Dialogue | Audio and events |
|---|---|---|---|---|
| **0.0–0.40** | E0 | Hero strikes the engine's mechanical core | None | Existing deathblow start |
| **0.40–0.90** | E0 | Core opens with sparks and light; engine begins shutting down | None | `OnDeathblowImpact(3, true)` at 0.40; hit-stop 0.12 s; existing `deathblow_final` |
| **0.90–2.50** | Cut to E1 | Lock ends. Engine kneels and collapses; lights dim. Operator holograms flicker out in plinth order over 1.5 s, ending at 2.40 s. Adds shut down | **0.90–2.40 s:** chosen girl's portrait and existing line: **"You did it..."** | `OnBossShutdown` at 0.90; `boss_shutdown_01`; `ambience_cradle_chamber_loop`. Stop fight music |
| **2.50–4.50** | E2 slow push | Cradle doors split and open over 2.0 s; warm light spills out | None | `OnCradleOpened` at 2.50; `ending_cradle_open_01` **new** |
| **4.50–5.00** | E2 hold at end position | Chosen girl steps onto the dais, sweet expression | None | `OnEndingStarted(chosenId)` at 4.50 |
| **5.00–7.00** | Cut to E3 at eye level, 3 m | She runs down from the dais and stops 1.2 m from the hero, gentle smile. Hero turns slightly toward her | None | `OnEndingReunion(chosenId)` at 5.00; `M13` placeholder; softened `footstep_run_01`–`04` |
| **7.00–11.00** | E3 | She performs her warm gesture. Hero gives one small nod at 10.0 s | Her **personal reunion line** | `OnCinematicSubtitle` |
| **11.00–12.00** | E3 hold | Both remain still; she keeps smiling | Reunion subtitle remains until **11.8 s**, then clears | Thin out `M13`; lower ambience slightly |
| **12.00–13.00** | E3 | Chamber lights shift to red over **1.0 s**. Her magenta accent remains visible | None | `OnEndingRedShift` at 12.00; `ending_red_shift_01`; `M14` detuned motif placeholder |
| **13.00–16.60** | Hard cut to **fixed E4**; face and shoulders only | From 13.0 to 13.6 s, her smile changes to a calm, possessive one | **13.2–16.8 s:** her **personal mask-slip line** | `OnCinematicExpression(chosenId, possessive)` at 13.00 |
| **16.60–17.00** | Fixed E4 | She tilts her head a little too neatly and holds perfectly still, still smiling pleasantly | Clear subtitle at 16.80 s | Mute ambience at 16.80 |
| **17.00–18.00** | Fixed E4 hold | Hold her face. Optional Target effect: one thin hairline appears in a faint translucent sheen **beside** her head, like cracked porcelain. No mark on her skin and no blood | None | **17.00 s** `OnEndingMaskSlip`; `ending_ceramic_crack_01` |
| **18.00–18.50** | **Hard cut to black** at 18.00 | — | Clear subtitles | Stop ambience and `M14`; `OnEndingBlackout` |
| **18.50–21.50** | Title card on black | — | **[TITLE]**, with small text **"End"** | `OnEndingTitleCard`; `M15` credits placeholder |
| **21.50 onward** | Credits | See §6.4 | See §6.4 | `M15`; reuse lounge ambience at low volume |

After the reunion, she does not touch, restrain or hurt the hero. The comedy comes from how calmly and practically she describes keeping him.

### 6.3 Variants

| Chosen girl | Personal reunion line, 7.00–11.80 s | Warm gesture | Mask-slip line, 13.20–16.80 s |
|---|---|---|---|
| Lian | "You came all the way down for me. Stand at ease; you've earned it." | Relaxes a formal salute into an open hand | "Excellent discipline. From now on, you answer only to me." |
| Rhea | "You came all the way down for me! Knew you were tough." | Raises a fist for a cheerful bump, then lowers it, grinning | "I'm welding the doors shut. I'll make us matching chairs." |
| Astra | "You came all the way down for me. I watched for you." | Touches her astrolabe; it stops spinning | "I erased every other route. Isn't that peaceful?" |
| Noa | "You came all the way down for me. Took you long enough, partner." | The same two-finger salute as in the lounge | "Permanent partners, remember? Sorry, no returns." |
| Kaede | "You came all the way down for me. Please, rest now." | A small bow, softer than her opening bow | "Please stay. I've planned your schedule for next year." |
| Iris | "You came all the way down for me! Best entrance ever!" | A small happy bounce in place | "I checked every window. No flying off without me!" |
| Vela | "You came all the way down for me! Just as I calculated." | Adjusts her glasses, smiling | "I built you a room with no exits. Very efficient!" |
| Mireille | "You came all the way down for me. Right on time for our dance." | Repeats her small opening curtsy | "The others have left. We'll keep dancing forever." |
| Miyako | "You came all the way down for me. Now hold still; let me look." | Taps her staff once and checks him from arm's length | "Doctor's orders. You're under my care indefinitely." |

If a personal line is missing, use the shared lines from GDD §6.2: **"You came all the way down for me."** and **"Now nobody else gets to choose. Not them. Not you."** All variants use the same timing.

### 6.4 Credits and results

| Time | Presentation | Events |
|---|---|---|
| **21.5–51.5 MVP** (30 s) | Three static credit cards, 10 s each | `OnCreditsStarted` at 21.5 |
| **21.5–81.5 Target** (60 s) | Continuous scroll, readable at 1080p | Same |
| After credits | **Results screen**, player-paced: chosen girl's portrait with magenta accent, her name, roster version, clear time and final level. Buttons: **Play again**, **Back to title** | `OnCreditsEnded(skipped)`; fire `OnEndingFinished(chosenId, rosterVersion)` **once**, when results open |
| Leave results | **Play again** starts at hair setup with the previous colour preselected; the player can pick the same or another girl. **Back to title** loads `Title` | Clear the completed run |

- Credit contents: game title; creator credit, left as a placeholder until REX MODE supplies it; team roles; asset and font licences; **AI tools used**, taken from `AI_DISCLOSURE.md`.
- GDD §7.2 replaces the lineup seed with fixed slots. Show the **chosen girl and roster version**, not the old "Run seed" line. A combat random seed may appear in development builds only.
- The Target ending reaches results at 81.5 s, within the 150 s ending budget.
- **Early milestone builds:** a temporary ending after an earlier boss uses the same lines, credits and results for the chosen girl. It does not mark the full ending as seen. Remove temporary endings from the normal run once the full route exists.

## 7. Skip rules

Skip by **holding Enter / gamepad A (Cross) for 0.8 s**. Releasing early cancels the hold. Do not use Space or mouse buttons, which are jump and attack inputs. Show the prompt only when skipping is allowed.

Store seen flags in **profile settings**, across runs. Set a flag only when that segment ends, through full playback or a permitted skip. Quitting mid-segment does not set it.

| Segment | First view | Repeat view | Where a skip goes |
|---|---|---|---|
| Title and hair setup | Player-paced | Same | — |
| Arrival | Play in full | Skippable after 0.5 s | Pairing Lounge pick |
| Pick | Never skipped | Same | The player must confirm a girl |
| Sweet scene | Play in full for each chosen girl | Skippable after 0.5 s if that girl's scene was seen | Start of kidnapping; lineup stays locked |
| Kidnapping | Play in full once, for any girl | Skippable after 0.5 s | T0 with katana, hair, chosen girl and saved lineup |
| Boss intro | Play in full, per existing boss rules | Existing retry intros are skippable after 0.5 s. Instant retry follows GDD §4.8 and the per-boss spec | Existing final poses and combat start |
| Gear-tear | Existing GDD §2.2 rule | Existing GDD §2.2 rule | Existing gear-tear end state |
| Ending, 0.0–4.5 s | Cannot skip | Cannot skip; deathblow and cradle opening always complete | — |
| Reunion and mask slip | Play in full for each chosen girl | Skippable from 5.0 s onward | End title card at 18.5 s |
| End title card | Shows for 3.0 s | Same | — |
| Credits | Skippable after 1.0 s | Same | Results screen |
| Results | Player-paced | Same | — |

- A skip ends **only the current segment**. Require the button to be released before another segment accepts a skip or gameplay accepts input.
- On a skip, stop that segment's loops and subtitles and apply its final state. Fire any required **state** events that have not fired, in order, exactly once. Do not replay skipped audio, VFX or dialogue. These story cinematics grant no combat rewards.
- If the player quits after the final deathblow and before results, save the final victory. Resume at 4.5 s if that girl's ending was not completed, or at the end title card if it was.
- Retrying a boss never replays the opening or the ending.
- Miyako's intro, gear-tear, sweet scene and ending follow the same skip rules. Her Sector 4 comm lines play over gameplay and do not lock input. Skipping the kidnapping keeps the saved Sector 4 route.

## 8. Changes needed from the current Unity build

Checked at `132d539`.

1. `PairingLoungeBootstrap.TickKidnapping()` still runs the old **22 s, two-boss** kidnapping: bosses at 3–11 s, operator at 11 s, hatch at 16 s, katana at 19 s. Replace it with the **26 s, three-boss** timing in §3.
2. `PairingLoungeBootstrap.PlaceKidnapping()` places rivals in general roster order. Bind R1–R3 from `bossIds` and R4 onward from `operatorIds`, including R8 when Miyako is picked. `StepBossesBack()` moves only two bosses.
3. `PairingLoungeBootstrap.Finish()` shows another kidnapping card. Go directly to `Tutorial`. That card also hardcodes Lian for Sector 1.
4. The current opening can be skipped immediately. Apply §7.
5. The sweet scene uses one shared line, "Come back to me." Replace it with the per-girl lines.
6. `FlowScene` still says rivals are drawn from the seed and shows a run seed. Replace these with the new prompt and results data.
7. `EndingBeat` starts when `HeptarchBossController.EndingReady` becomes true, at the end of the deathblow lock (about 0.90 s). Its beats are therefore late. Start the ending clock with the final deathblow.
8. `EndingBeat.ShiftRed()` has no defined 1.0 s curve, and `OnGUI()` fades toward black from 17.6 s. Use a red shift from 12.0 to 13.0 s and a hard cut at 18.0 s. Split the current combined ending card into title card, credits and results.

9. At `ee93c44`, `Sector4LanternWardBootstrap` shows some Sector 4 comm lines by corridor position. Apply the remaining comm changes in §11.6.

## 9. Owners

| Owner | Work |
|---|---|
| Designer | This spec and dialogue |
| Character Artist | Nine sweet portraits and nine possessive portraits, including Miyako; her ninth pick portrait and mark. Elf owns final art; earlier assets are placeholders |
| 3D Modeler | Shared idle, walk and run clips, sweet and possessive expressions, simple gestures |
| World | Pairing Lounge, hatch, capture drone, katana rack, Cradle Chamber ending lighting |
| Audio | New SFX and ambience listed above; music remains on hold |
| Unity agent | MVP cards first so the run is complete, then shared Timelines and an end-to-end smoke test |

## 10. Acceptance checks

- [ ] The arrival, pick screen and engagement scene use the v0.7.8 engagement text in §2.3, and each of the eight brides says her v0.7.8 engagement line.
- [ ] For every pick, Miyako is absent from the ending, and the bride's mask slip is unchanged.
- [ ] Miyako's rest-stop and infirmary lines play as voiced lines with subtitles, without locking input.

- [ ] For all nine picks: hair colour persists, only the chosen girl has the magenta accent, and only unpicked main girls appear as rivals: seven rivals when a main girl is picked, eight when Miyako is picked.
- [ ] Picking a main girl plays the Sector 4 intro, banter and Miyako's gear-tear. Picking Miyako skips Sector 4, lights plinths 1–5 in the finale and plays her reunion and mask-slip ending.
- [ ] Picking Lian, Iris and Astra shows the saved replacement boss and its sector card.
- [ ] Kidnapping lasts 26.0 s: bosses step back at 15.0–16.0 s, hatch opens at 20.0 s, drone descends at 20.6–22.4 s, hatch closes at 23.0 s, smash cut to T0 at 26.0 s.
- [ ] The hero never speaks and never enters the hatch.
- [ ] Boss intro timings match the per-boss specs.
- [ ] Ending: reunion 5–11 s, red light at 12 s, mask slip 13–17 s, crack at 17 s, black at 18 s, title card at 18.5 s, then credits and results.
- [ ] First and repeat views follow §7; pause works; no duplicate scene loads or events.
- [ ] Everything works with music disabled.

## 11. Miyako — history only (superseded; she is the hero's bodyguard and healer)

**APPROVED — REX MODE, relayed by coordinator, Jan 1, 2027, 1:37 PM ET.** Miyako is added and pickable. The pick screen is **1 of 9**. Sector 4, the **Lantern Ward**, sits between the **Sector 3 post-boss printer** and the **drop shaft**. Picking Miyako skips Sector 4 and lights **plinth 5** in the finale. Her curse damage **can kill**. The **Heptarch Engine remains the final boss**. Sector 4 is still built as the stretch sector after Target, but the lounge shows all nine girls. If Sector 4 is not ready when a run starts, the saved run skips it and keeps the normal Sector 3 end comm and final-approach comms.

Source: `sector4-miyako-stretch-spec.md` §1.2–§1.5 and §4.6–§4.7, and GDD v0.6.9 §2.2. The routing and casting decisions are approved. Individual new lines and camera choices remain PROPOSED under the convention at the top of this doc. **The hero is completely silent throughout**, including Sector 4. All dialogue below is subtitled and spoken by the women. Miyako is clearly adult; her gear-stripped state is her opaque, full-coverage plug suit.

### 11.1 Lounge and pick screen

- Show nine portraits in G1–G9 order. **Miyako is the ninth portrait**, G9. Her frame **P9** is at **(1.91, 0, 4.62)** on the existing 5 m circle, at 22.5°. P1–P8 keep their positions, including P5, which still fades out during the sweet scene.
- If the MVP layout uses two rows, put G1–G5 on the first row and G6–G9 on the second. Focus order still runs G1 → G9 and wraps to G1. Keep the 100 s player-paced budget.
- Use Miyako's rows in §2.4. During the sweet scene, 1.0–4.5 s, she says **"You picked me? ...Well. Stay close, then."**, looks away and nods reluctantly (`miyako_sweet`). Her magenta accent applies only if she is the chosen girl.

### 11.2 Kidnapping variants

Both variants use the same **26.0 s** `TL_Kidnapping`, the same three boss speaking slots and the same events in §3.3. There is no fourth kidnapping card; the Sector 4 card appears when the player enters Sector 4.

**Main girl picked:** keep the seven rivals, R1–R7, from §3.1 unchanged. Miyako does not appear as a rival in the kidnapping. She holds the Lantern Ward, which the player encounters after Sector 3. Use **"The other seven surround {chosen}."**

**Miyako picked:** all eight main girls kidnap her. **Lian, Iris, Astra** are the default bosses, and **Kaede, Mireille, Rhea, Noa, Vela** are the default operators. If a saved interim fallback changed the lineup, use the saved lineup. Angles are **180° + (i + 0.5) × 360° / 8**, with the axes of §3.1.

| Mark | Binding | Angle | Outer position, r = 3.6 m |
|---|---|---:|---|
| R1 | Sector 1 boss, default Lian | 202.5° | (−1.38, 0, −3.33) |
| R2 | Sector 2 boss, default Iris | 247.5° | (−3.33, 0, −1.38) |
| R3 | Sector 3 boss, default Astra | 292.5° | (−3.33, 0, 1.38) |
| R4 | `operatorIds[0]`, default Kaede, operator speaker | 337.5° | (−1.38, 0, 3.33) |
| R5 | `operatorIds[1]`, default Mireille | 22.5° | (1.38, 0, 3.33) |
| R6 | `operatorIds[2]`, default Rhea | 67.5° | (3.33, 0, 1.38) |
| R7 | `operatorIds[3]`, default Noa | 112.5° | (3.33, 0, −1.38) |
| R8 | `operatorIds[4]`, default Vela | 157.5° | (1.38, 0, −3.33) |

- **0.0–3.0 s:** eight rivals close in. MVP text card, 0.3–2.8 s: **"The other eight surround {chosen}."**
- **3.0–15.0 s:** R1–R3 claim their sectors as in §3.2.
- **15.0–19.8 s:** R4, the first operator, says **"We'll take {chosen} down to the cradle. The rest of you, hold your sectors."**
- **20.6–22.4 s:** Miyako says **"Well? Are you coming?"** as the drone carries her down. The hero reaches toward her with his astral left hand and says nothing.
- **Confirmation saves the skipped route.** Kidnapping completion or skip loads T0 as usual. After the Sector 3 post-boss printer, the route goes **directly to the drop shaft**. Load none of the Lantern Ward content: no Sector 4 card, corridor, squads, Miyako fight or Miyako gear-tear. Keep the current Sector 3 end comm and final-approach comms.

**Finale when Miyako is picked:** light all five plinths in order: **P1 Kaede, P2 Mireille, P3 Rhea, P4 Noa, P5 Vela**. **Plinth 5, Vela, lights** in the Heptarch intro. At **3.43 s**, Kaede says **"We built this together. Let's see you break it."** The ending remains the shared fight against the Heptarch Engine.

### 11.3 Sector 4 entry, intro and banter — main girl picked

Comms play over gameplay without locking input. Show only one subtitle at a time; queue lines that overlap.

| Beat | Clock and timing | Blocking and UI | Audio and animation |
|---|---|---|---|
| Sector 3 post-boss printer | 0.0 s when the player reaches the printer, or when Astra's or Vela's gear-tear ends if the printer is absent. Play the two lines in sequence, up to 4.0 s each | The next operator in the saved roster order: **"She patches up everyone we break. Turn back while you still can."** Then the chosen girl's portrait: **"Don't let her touch you. Please."** | Gameplay; no control lock |
| Sector 4 entry | 0.0–2.5 s from first control in Sector 4 | Upper-left card: **"Sector 4 — Lantern Ward"**. Objective stays **"Find {chosen}."** | Sector 4 ambience: `ambience_lantern_ward_loop` **new**; fallback `ambience_foundry_loop` or `ambience_crown_spire_loop` |
| Sector 4 entry comm | 0.5–4.5 s, over the card and after it | Chosen girl, with her portrait: **"She's only helping them. That's what she says."** Clear the card at 2.5 s | Gameplay continues through the corridor |
| First intro | 0.0–3.0 s | Fixed eye-level medium-wide shot of Miyako among the lantern posts. She taps her staff once at **1.0 s**. Hero waits silently at the entrance marker, 8 m inside the arena entry | `OnBossIntroStarted(bossId, false)` at 0.0; `miyako_intro`, or `girl_shared_idle_combat`; `miyako_staff_knock_01` at 1.0 s |
| First intro | 3.0–5.6 s | **3.0–6.0 s** nameplate: **"Miyako — Sector 4"**, smaller line **"Lantern Ward"**, in pale jade. **3.2–7.2 s:** **"You look terrible. Let me fix that. Permanently."** The subtitle continues over the start of combat | `OnBossNameplate` and `nameplate_slam_01` at 3.0 s |
| First intro end | 5.6–6.0 s | Blend to lock-on | `OnBossCombatStarted` at **6.0 s** |
| Retry intro | 0.0–3.0 s | Short staff tap; nameplate from **0.0 s**; no repeated intro line. Skippable after 0.5 s | Match `MiyakoBossController`, which shows the retry nameplate from the start |
| Phase 1 → Phase 2 | **3.00 s** from the start of the non-final deathblow. Line at 0.9–3.0 s; it may continue for up to 1.0 s after combat resumes | One lantern post dims. Miyako: **"Stop squirming. This is for your own good."** | `girl_shared_phase_transition`, retimed; no gear-tear |
| Phase 2 → Phase 3 | **3.00 s** from the start of the non-final deathblow; same line timing | A second lantern post dims. Optional line: **"You're still standing? How annoying. Hold still."** | Same transition clip; no gear-tear |

Curse warnings during the fight use the §4.10 cue of `sector4-miyako-stretch-spec.md`, which remains proposed. No cinematic interrupts a heal or delays that warning. The chosen girl's comm lines never name a rival.

### 11.4 Final deathblow and gear-tear

Miyako has **3 × 340 HP** and dies only by her third deathblow. | Time from start of final deathblow | Time in gear-tear | Content |
|---|---|---|
| **0.00 s** | — | Hero starts the final deathblow |
| **0.40 s** | — | `OnDeathblowImpact`; 0.12 s hit-stop pauses the cinematic clock |
| **0.90 s** | **0.00 s** | Deathblow lock ends. Third lantern post dims. Start the shared gear-tear, `OnBossGearTearStarted`. Cut to the fixed close-up of the cyan astral left hand and the **armored staff housing** |
| **1.40 s** | **0.50 s** | Astral hand closes around the housing |
| **1.80 s** | **0.90 s** | Hand tears the armored housing free. Swap Miyako to her full-coverage plug suit. `OnBossGearTear`, then `OnBossStrippedState` |
| **1.90 s** | **1.00 s** | Miyako: **"Hey, that's mine! It's also medical equipment."** |
| **2.20 s** | **1.30 s** | Grant **Lantern Exchange**, then **120 XP/scrap**, then `OnBossGearAcquired` and `OnBossRewardsGranted`, once |
| **2.70 s** | **1.80 s** | Miyako: **"Fine. Go get {chosen}. Don't come crying to me when it hurts."** This replaces the previous subtitle and may continue over gameplay |
| **2.90–3.40 s** | **2.00–2.50 s** | Blend back to the gameplay camera |
| **3.40 s** | **2.50 s** | `OnBossGearTearEnded`; release control and open the arena exit |

Keep the camera on the hand and the mechanical housing. Only the armored housing and outer gear come away; her plug suit remains fully worn. Her 2.5 s shutdown sound starts with the gear-tear and is ducked under it.

After the gear-tear ends, play the operator comm: **"That's the last one before us. You'll find us at the bottom."** This line moves here from after the Sector 3 boss. At the drop shaft, the chosen girl says **"Almost here. I've kept your seat warm."** as foreshadowing. In the finale, the four operators from the saved lineup light **P1–P4**; **P5 stays dark**. The final intro line remains **"All seven of us built this. Let's see you break it."**

### 11.5 Ending — Miyako picked

Use the shared `TL_Ending` in §6 without changing any time or camera. Miyako is freed unharmed, in her **normal outfit** with her magenta accent; because she was picked, she was never a boss and is never shown gear-stripped.

| Time | Content |
|---|---|
| **0.90–2.40 s** | All five operator holograms flicker out in plinth order. Her portrait: **"You did it..."** |
| **4.50–7.00 s** | She steps onto the dais and runs to the hero, stopping 1.2 m from him |
| **7.00–11.00 s** | She taps her staff once and checks him from arm's length (`miyako_reunion`): **"You came all the way down for me. Now hold still; let me look."** Subtitle clears at 11.80 s. Hero gives one small nod at 10.00 s |
| **12.00–13.00 s** | Chamber lights shift to red |
| **13.00–16.80 s** | From 13.00 to 13.60 s her smile becomes calm and possessive (`girl_shared_mask_slip`). **13.20–16.80 s:** **"Doctor's orders. You're under my care indefinitely."** |
| **16.60–18.50 s** | Neat head tilt and hold; crack at **17.00 s**; hard cut to black at **18.00 s**; title card at **18.50 s**, then credits and results with her portrait |

She does not touch, restrain or hurt the hero. Her sweet scene and ending save their own seen flags, as for every other girl. The capture option in GDD §3 hides her subtitle only when enabled for capture. If any of Miyako's lines is missing, use the shared ending fallback lines in §6.3. When another girl is picked, that girl's ending is unchanged.

### 11.6 Unity notes at `ee93c44`

- The pick screen already shows nine girls (`6ed59e6`). Picking Miyako already skips Sector 4 and lights plinth 5 (`b47671f`), and her final deathblow plays the shared gear-tear (`f5df3a4`).
- `Sector4LanternWardBootstrap` shows placeholder comm lines by position: the chosen girl's **"Don't let her touch you. Please."** before Z 8, and the post-boss operator line from Z 200 after the gear-tear. Move the first to the Sector 3 post-boss printer. Add the operator line at that printer and the chosen girl's line at the drop shaft.

Written with Grok Bot, Jan 1, 2027; Miyako revision the same day with Grok Bot. Log Grok Bot in AI_DISCLOSURE.md.
