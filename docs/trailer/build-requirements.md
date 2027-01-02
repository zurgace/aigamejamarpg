# Trailer build requirements

Written Jan 1, 2027 (Eastern). Based on `claude-mode` `docs/GDD.md` v0.5 for **Unity URP**. Dates are end of day, **Central Time**; REX MODE is one hour ahead in Eastern Time. The schedule follows the team roadmap and moves final trailer work early enough to meet the compliance checklist's Jan 25 feature freeze.

Suggested owners follow the team plan: **REX MODE** for systems and **The Nose Knows / art team** for characters and environments. The trailer itself is not assigned to a specific person in the GDD.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** REX MODE deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Lian** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Lian; other character names mentioned here are also working names from GDD v0.5. Make subtitle and nameplate text easy to replace when final names are chosen.

**Music production:** on hold while REX MODE and Elf decide who handles it. Generate nothing. Sector 1 exploration and combat and the Lian/Duelist fight all use 180 BPM, per REX MODE's decision. Sector 2 (Rhea, 160 BPM) and Sector 3 (Titan, 150 BPM half-time) are proposed but undecided.

**Version B — alternative pending REX MODE:** use two unedited clips, about 25.7 s of Sector 1 beginning with the Striker fight and about 6 s of the Titan punch, for about 31.7 s of unedited gameplay. The continuous take remains the current plan.

## Milestones

| Needed by | What the game team must have ready | Capture milestone |
| --- | --- | --- |
| **Jan 3** | Unity URP project initialized. Greybox hero with run, jump, dash, air dash, light and heavy attacks, dash strike, parry, posture and deathblow. Orbit camera and lock-on. Basic HUD. | None. |
| **Jan 6** | Connected Sector 1 greybox: the final stretch of Skybridge Causeway, two gaps, a three-Striker squad, printer checkpoint, boss gate and Duelist arena, with no loading screen between them. First Duelist (proposed: Lian) fighting on foot with her blade combo, red dash charge, two health segments and deathblows. | First internal test capture by Jan 7. |
| **Jan 8** | Implement and verify GDD v0.5 §4.6 posture values. Implement and verify the corrected timing in GDD v0.5 §4.6 on `claude-mode` and `docs/design/boss1-duelist-spec.md` §4–§4.1: blade combo hit 3 is a delayed cut. Those spec times exclude hit-stop: Boss #1 spec line 65 says hit-stop pauses gameplay time, and line 182 says to add 0.30 s for the three earlier perfect parries. Fresh-posture four-parry break takes 4.30 s of gameplay time in Phase 1 and 3.90 s in Phase 2, plus 0.30 s for hit-stop in each (4.60 s and 4.20 s recorded). Provide a pre-recording capture preset that selects normal attack order only: red dash charge, red low sweep, blade combo, blade combo. It must not change timing, damage or posture. Dev-only setup to force a lineup, reset the route and restart Sector 1 music at 180 BPM on a scheduled downbeat. Scrap drops and pickups. Unity Recorder installed and tested. | Agree on the final practice route. Keep setup tools hidden during the take and excluded or disabled in release builds where appropriate. |
| **Jan 10** | **Vertical slice:** polished hero, one complete Duelist, one polished Striker and Gunner, Sector 1 art along the route, readable white and red telegraphs, parry and deathblow VFX, working HUD. Both SFX sets integrated with hit ducking. | **Rough continuous take** by Jan 11, using SFX only if music is not approved. |
| **Jan 14** | Fix issues found in the rough take. The second Duelist is no longer required for the shortened trailer. Boss intros match GDD v0.5 at 180 BPM: first encounter 4 bars (5.33 s), with the nameplate slam and music hit at 2.67 s (bar 3); retry 2 bars (2.67 s), reusing the existing 2-bar sting and skippable after 0.5 s. Capture the first encounter for the trailer. Preload boss audio at the printer. | Second rough continuous take. |
| **Jan 18** | Pairing Lounge selection screen with Astra highlighted, kidnapping sequence and capture drone. 3D printer with Twin Thrusters. **Go/no-go for the optional Sector 3 giant-punch shot.** If ready, provide the growth transition and low side-angle slow-motion parry; otherwise provide one complete Lian Phase 2 recording for the fallback, showing the delayed third cut, the 1.5 s stagger after parry 3 and the posture break on the fourth perfect parry. Capture at 1920×1080 with both fighters centered enough for a 1.5× crop of the second excerpt. | Rough edit of the hook and montage. Lock the montage version. |
| **Jan 21** | Final approved music integrated into the game: four synchronized 180 BPM Sector 1 stems and both 180 BPM Duelist intros (4-bar first encounter and 2-bar retry), phases, stings and transitions. Any missing story SFX supplied and logged. Music production is on hold while REX MODE and Elf decide who handles it; this also depends on REX MODE's confirmation of the plan and commercial rights. | Full rough cut with final audio where available. |
| **Jan 23** | Shared reunion and mask-slip Timeline for the featured woman: sweet and possessive expressions, red lighting, subtitles, and the distorted ending audio. Capture the mask reveal without the full GDD twist line visible; the trailer subtitle is at most "The masquerade ends." A hidden-subtitle capture with that line added in post is acceptable, since this is outside the unedited take. Heptarch Engine shots are no longer required for this trailer. Stable performance on the RTX 2070 target. | Capture ending and remaining montage shots. |
| **Jan 24** | Polished capture build with debug overlays off, final title supplied if REX MODE has decided it, and no changes planned to the Sector 1 route. | **Final continuous capture** (30.533 s, placed at 0:06.400–0:36.933, ending just after the first deathblow) on Jan 24, with Jan 25 as a retake day. |
| **Jan 26** | Only bug fixes after the compliance checklist's Jan 25 feature freeze (the older team roadmap lists Jan 24–26). Report any fix that changes footage already captured. | Finish and upload the trailer to YouTube or Vimeo. Check that the export, including the final title, is 0:54.200 and no longer than 60 seconds. |
| **Jan 27** | Updated `AI_DISCLOSURE.md` covering trailer tools, music, SFX and fonts. | Review the uploaded video, thumbnail and description. Confirm at least 30 seconds of unedited gameplay and no titles, logos or credits over it. |
| **Jan 28, 11:59 PM Central** | Official submission deadline: **Jan 29, 12:59 AM Eastern**. The compliance checklist suggests submitting early on Jan 28. | — |

If music approval slips past Jan 18, the Jan 21 integration date should move with it; keep Jan 24 as the final capture date and raise the conflict with REX MODE.

## Acceptance test for the continuous-take build

- [ ] A player can run the whole practice route in one uncut take of at least 30 seconds without debug changes during play.
- [ ] Three consecutive practice runs cross the boss gate in the target window and reach a posture-break deathblow.
- [ ] With no katana hits on Lian before the deathblow, the two avoided red attacks leave her posture at 0. Four perfect blade-combo parries give 30 → 60 → 90 → 100. Hit 3 is the delayed cut: 0.90 s after hit 2 in Phase 1 and 0.85 s after hit 2 in Phase 2, in gameplay time. The third parry staggers her for 1.5 s; only the fourth breaks posture. Phase 1 parries occur at 0.00, 0.50, 1.40 and 4.30 s of gameplay time. Repeat the four-parry check from fresh posture in Phase 2: parries at 0.00, 0.45, 1.30 and 3.90 s. In both phases, add 0.10 s of recorded time for each of the first three perfect-parry hit-stops.
- [ ] The same check distinguishes the separate stagger from a posture break, and the normal deathblow prompt appears only on the break.
- [ ] The deathblow approach dash takes 0.12 s and stops 1.0 m from Lian, within the 0.90 s deathblow. `OnDeathblowImpact` at 0.40 s fires the cut, segment removal, hit-stop and music sting once. Both fighters stay locked until 0.90 s of animation ends. In the trailer: E at **0:35.533**, approach ends **0:35.653**, impact **0:35.933 (B14.4)**, unlock **0:36.553 (about B15.1 +17f)** including hit-stop.
- [ ] The phase transition ends and Phase 2 music starts **2.67 s (8/3 s) after the deathblow starts**, absorbing the deathblow hit-stop into the transition. In game this is scheduled from the music clock. The unedited trailer take ends at 0:36.933; both montage versions hold transition music until **0:38.200 (C1.1)** and then enter Phase 2.
- [ ] Parry audio for boss and enemy attacks hooks only to the player-side `ParryResolver` event `OnParryResolved`.
- [ ] The first-encounter intro lasts 5.33 s, with nameplate and music accent at 2.67 s. Trailer: intro **0:17.600 (B1.1)**, nameplate **0:20.267 (B3.1)**, control and Phase 1 music **0:22.933 (B5.1)**. Retry intro lasts 2.67 s and can be skipped after 0.5 s.
- [ ] If the Phase 2 fallback is used, its edited montage shows the first three parries in a wide shot, then a visible hard cut at **0:38.867 (C1.3)** to a closer crop with **FIGHT YOUR WAY DOWN.** The break occurs only on the visible fourth perfect parry at **0:39.533 (C2.1)**. Both excerpts play at normal speed.
- [ ] All Duelists fight on foot.
- [ ] Sector 1 music layers respond to dashing and combat, and crossing the boss gate switches directly on the next bar to the Duelist intro. Sector 1 exploration and combat and the Duelist fight are all **180 BPM** (1 bar = 1.333 s; each 16-bar loop = 21.333 s), with no tempo change or tempo crossfade. In the trailer, the switch occurs at **0:17.600 (B1.1)**; cross the gate after trailer time 0:16.267 (A13.1) and by 0:17.200, ideally at 0:16.800.
- [ ] HUD shows normal gameplay information; no debug UI, console text or cursor appears.
- [ ] No placeholder art, removed pre-jam art, or assets from the earlier MMO appear in the route.
- [ ] The route runs at 60 fps on the target PC when not recording, and Unity Recorder produces a synced 1920×1080 file.

## Priority if scope is cut

1. **Required:** continuous Sector 1 route, one polished Duelist, opening parry, kidnapping hook, and the chosen woman's reunion and mask slip.
2. **High:** one Striker and the printer shot.
3. **Optional or removed from this trailer:** Sector 3 giant punch (optional), Sector 2 Brawler, Heptarch Engine, Gunner, second Duelist, wall-runs and rails. Use the fallback shots in `trailer-shot-plan.md` and `trailer-cue-sheet.md`. Cutting a shot from the trailer does not remove that feature from the GDD's game scope.
