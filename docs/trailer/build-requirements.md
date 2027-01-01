# Trailer build requirements

Written Jan 1, 2027 (Eastern). Based on `claude-mode` `docs/GDD.md` v0.3 for **Unity URP**. Dates are end of day, **Central Time**; Peter is one hour ahead in Eastern Time. The schedule follows the team roadmap and moves final trailer work early enough to meet the compliance checklist's Jan 25 feature freeze.

Suggested owners follow the team plan: **REX MODE** for systems and **The Nose Knows / art team** for characters and environments. The trailer itself is not assigned to a specific person in the GDD.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** Peter deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Kaede** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Kaede; other character names mentioned here are also working names from GDD v0.3. Make subtitle and nameplate text easy to replace when final names are chosen.

## Milestones

| Needed by | What the game team must have ready | Capture milestone |
| --- | --- | --- |
| **Jan 3** | Unity URP project initialized. Greybox hero with run, jump, dash, air dash, light and heavy attacks, dash strike, parry, posture and deathblow. Orbit camera and lock-on. Basic HUD. | None. |
| **Jan 6** | Connected Sector 1 greybox: the final stretch of Skybridge Causeway, two gaps, a three-Striker squad, printer checkpoint, boss gate and Duelist arena, with no loading screen between them. First Duelist (proposed: Kaede) fighting on foot with her blade combo, red dash charge, two health segments and deathblows. | First internal test capture by Jan 7. |
| **Jan 8** | Measured posture values for each attack and parry against the Duelist. Confirm the practice route can break her posture within the boss section. Dev-only setup to force a lineup, reset the route and restart Sector 1 music on a scheduled downbeat. Scrap drops and pickups. Unity Recorder installed and tested. | Agree on the final practice route. Keep setup tools hidden during the take and excluded or disabled in release builds where appropriate. |
| **Jan 10** | **Vertical slice:** polished hero, one complete Duelist, one polished Striker and Gunner, Sector 1 art along the route, readable white and red telegraphs, parry and deathblow VFX, working HUD. Both SFX sets integrated with hit ducking. | **Rough continuous take** by Jan 11, using SFX only if music is not approved. |
| **Jan 14** | Fix issues found in the rough take. The second Duelist is no longer required for the shortened trailer. Boss intro and phase transition each fit their music timing: 2 bars at 180 BPM. Preload boss audio at the printer. | Second rough continuous take. |
| **Jan 18** | Pairing Lounge selection screen with Astra highlighted, kidnapping sequence and capture drone. 3D printer with Twin Thrusters. **Go/no-go for the optional Sector 3 giant-punch shot.** If ready, provide the growth transition and low side-angle slow-motion parry; otherwise provide Kaede's phase 2 thrust flurry for the fallback. | Rough edit of the hook and montage. Lock the montage version. |
| **Jan 21** | Final approved music integrated into the game: four synchronized Sector 1 stems and Duelist intro, phases, stings and transitions. Any missing story SFX supplied and logged. This depends on Peter's earlier confirmation of the plan and commercial rights. | Full rough cut with final audio where available. |
| **Jan 23** | Shared reunion and mask-slip Timeline for the featured woman: sweet and possessive expressions, red lighting, subtitles, and the distorted ending audio. Capture the mask reveal without the full GDD twist line visible; the trailer subtitle is at most "The masquerade ends." A hidden-subtitle capture with that line added in post is acceptable, since this is outside the unedited take. Heptarch Engine shots are no longer required for this trailer. Stable performance on the RTX 2070 target. | Capture ending and remaining montage shots. |
| **Jan 24** | Polished capture build with debug overlays off, final title supplied if Peter has decided it, and no changes planned to the Sector 1 route. | **Final continuous capture** (31.2 s, placed at 0:06.400–0:37.600) on Jan 24, with Jan 25 as a retake day. |
| **Jan 26** | Only bug fixes after the compliance checklist's Jan 25 feature freeze (the older team roadmap lists Jan 24–26). Report any fix that changes footage already captured. | Finish and upload the trailer to YouTube or Vimeo. Check that the export, including the final title, is 0:53.600 and no longer than 60 seconds. |
| **Jan 27** | Updated `AI_DISCLOSURE.md` covering trailer tools, music, SFX and fonts. | Review the uploaded video, thumbnail and description. Confirm at least 30 seconds of unedited gameplay and no titles, logos or credits over it. |
| **Jan 28, 11:59 PM Central** | Official submission deadline: **Jan 29, 12:59 AM Eastern**. The compliance checklist suggests submitting early on Jan 28. | — |

If music approval slips past Jan 18, the Jan 21 integration date should move with it; keep Jan 24 as the final capture date and raise the conflict with Peter.

## Acceptance test for the continuous-take build

- [ ] A player can run the whole practice route in one uncut take of at least 30 seconds without debug changes during play.
- [ ] Three consecutive practice runs cross the boss gate in the target window and reach a posture-break deathblow.
- [ ] All Duelists fight on foot.
- [ ] Sector 1 music layers respond to dashing and combat, and crossing the boss gate switches cleanly from 150 BPM to the 180 BPM Duelist track.
- [ ] HUD shows normal gameplay information; no debug UI, console text or cursor appears.
- [ ] No placeholder art, removed pre-jam art, or assets from the earlier MMO appear in the route.
- [ ] The route runs at 60 fps on the target PC when not recording, and Unity Recorder produces a synced 1920×1080 file.

## Priority if scope is cut

1. **Required:** continuous Sector 1 route, one polished Duelist, opening parry, kidnapping hook, and the chosen woman's reunion and mask slip.
2. **High:** one Striker and the printer shot.
3. **Optional or removed from this trailer:** Sector 3 giant punch (optional), Sector 2 Brawler, Heptarch Engine, Gunner, second Duelist, wall-runs and rails. Use the fallback shots in `trailer-shot-plan.md` and `trailer-cue-sheet.md`. Cutting a shot from the trailer does not remove that feature from the GDD's game scope.
