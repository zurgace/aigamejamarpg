# Schedule Check — MVP Boss and Main-Cast Work (GDD v0.6.3)

*Written with Grok Bot, Jan 1, 2027. All cuts and internal dates below are **PROPOSED**.*

**Conclusion:** the current **21 person-day** MVP estimate can fit only if Peter and Elf have substantial time available. Adopt the cuts below to return to **18 person-days**. This estimate covers bosses and the main cast only; levels, robots, the hero, Sector 2 traversal, UI, audio and the trailer still need separate estimates.

## 1. Breakdown of 21 person-days

From GDD §7.3. No credit has been deducted for existing prototypes, including the boss work present at commit `18f59f5`, because the remaining effort on those prototypes has not been measured.

| Work item | Current MVP | Cuts | Trimmed MVP |
|---|---:|---:|---:|
| Shared boss framework: controller, posture, deathblow, data | 2.00 | 0 | **2.00** |
| Fighting-style archetypes: Duelist, Brawler and Conductor, 2.5 days each; Iris uses the Conductor base | 7.50 | −2.25 | **5.25** |
| Eight girl presentations on one shared rig, 0.5 day each | 4.00 | −0.50 | **3.50** |
| Signature weapons and VFX tints, 0.25 day each × 8 | 2.00 | −0.25 | **1.75** |
| Shared Titan growth and slow-motion giant-punch sequence | 1.50 | 0 | **1.50** |
| Banter, fixed lineup resolver, debug override and validation | 1.50 | 0 | **1.50** |
| Shared final boss, operator banter and portraits | 2.50 | 0 | **2.50** |
| **Total** | **21.00** | **−3.00** | **18.00** |

Current: 2 + 7.5 + 4 + 2 + 1.5 + 1.5 + 2.5 = **21**. Trimmed: 2 + 5.25 + 3.5 + 1.75 + 1.5 + 1.5 + 2.5 = **18**.

## 2. Time and team

- **Deadline:** the jam FAQ says submissions are due **"by January 28 at 11:59 PM Central"**. That is **Thursday, Jan 28, 2027, 11:59 PM CT**, or **Friday, Jan 29, 12:59 AM ET**.
- **Time left:** from Jan 1 through Jan 28 inclusive is **28 calendar days**, with part of Jan 1 already elapsed. Those 28 days comprise **20 weekdays and 8 weekend days**.
- **Internal buffer:** propose finishing content on **Jan 24**, integrating and fixing on **Jan 25**, and using **Jan 26–28** for the Windows build, trailer and submission. Jan 1–24 is **24 calendar days**.
- **REX MODE (Peter):** systems, combat, Unity integration and GitHub. **Elf (The Nose Knows):** boss and robot-girl art and boss spectacle direction. AI agents can draft code, tests, animation setup and art variations, but Peter and Elf still review and integrate the results.
- Actual hours available per day are **not recorded**. The following converts person-days using an assumed **8 hours per person-day**; it is an illustration, not a commitment.

| Plan | Hours, assuming 8 h/person-day | Combined hours per day over 24 days to Jan 24 | Per human if split evenly between Peter and Elf |
|---|---:|---:|---:|
| Current 21 person-days | 168 h | **7.0 h/day** | **3.5 h/day each** |
| Trimmed 18 person-days | 144 h | **6.0 h/day** | **3.0 h/day each** |

Bosses and the main cast cannot take all of the team's time. If Peter and Elf each have only **2 hours a day** for the whole game, that is **2 × 2 × 24 = 96 hours = 12 person-days** before Jan 25, less than either boss estimate. AI assistance may reduce elapsed time, but count that saving only after measuring it on the first bosses.

**Suggested ownership (PROPOSED):** Elf leads character presentations, weapons and visual effects; Peter leads the shared framework, AI integration, lineup and final boss. AI agents support both. Keep a shared daily integration build so unfinished agent work does not accumulate.

| Proposed checkpoint | Deliverable |
|---|---|
| **Jan 7** | Sector 1 playable from start to Boss #1 ending; Iris greybox fight started |
| **Jan 14** | Sector 2 connected; Iris and Rhea substitute playable; acrobatics grant works in MVP |
| **Jan 21** | Sector 3, Titan sequence and Heptarch Engine connected to the ending |
| **Jan 24** | Content freeze |
| **Jan 25–28** | Fixes, Windows build, trailer and submission before Jan 28, 11:59 PM CT |

## 3. Proposed cuts

| Cut | Saving | What remains |
|---|---:|---|
| **Reuse Lian's adult humanoid rig and shared animations.** Take locomotion, reactions, break, deathblow and defeat clips from the existing shared/Lian framework. Limit Iris to eight new MVP clips | **1.00** archetype day | Each girl keeps her own silhouette, hair, outfit and locked fighting style. Iris keeps her rings, dive kick and kick string |
| **Make the Sector 2 substitutes palette and kit swaps.** Rhea uses the shared Brawler kit without unique intro or phase clips. Noa, needed only for debug override in normal MVP play, reuses Rhea's fight with her own palette and props; defer Noa's unique gun-kata to Target | **0.75** archetype day | Picking Iris still gives a complete Rhea fight that grants the acrobatics pack. Rhea's timing remains readable and fair |
| **Defer Vela's turrets.** In MVP, Vela reuses Astra's Conductor move data with indigo effects; defer her turret move and turret prop | **0.50** archetype day + **0.25** weapon day | Vela remains fightable when Astra is picked and keeps the Titan phase |
| **One portrait per girl in MVP.** Reuse the selection portrait for banter and final operators; defer the second portrait or extra facial set for all eight | **0.50** presentation day | All eight girls remain selectable and appear in the kidnapping and ending |
| **Total** | **3.00 days → 18.00** | |

The substitute-fight cuts temporarily simplify the locked styles of Noa and Vela. If adopted, restore their full kits in the Target build. Rhea remains the normal substitute when Iris is picked.

Do **not** cut Sector 2, Iris, the acrobatics pack, the Titan giant punch, the Heptarch Engine or the ending. Keep the two existing v0.6.2 proposals marked **PROPOSED**: removing the extra MVP squads, and MVP slot 2 health of **2 × 280 HP**.

If the Jan 14 checkpoint slips by more than two days, the next fallback is to simplify substitute-girl presentation further and reuse more shared VFX; do not remove a required traversal unlock. Re-estimate the excluded level and hero work by **Jan 4 (PROPOSED)**.
