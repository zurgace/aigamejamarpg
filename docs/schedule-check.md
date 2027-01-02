# Schedule Check — MVP Boss and Main-Cast Work (GDD v0.6.6)

*Written and revised with Grok Bot, Jan 1, 2027. Milestone dates are **PROPOSED**.*

**Decision: full scope, no cuts (REX MODE, Jan 1).** Keep the full **21 person-day** MVP scope and parallelize across bots and cloud agents instead of cutting. REX MODE accepts that not everything may be finished; every build must still contain a complete run. The v0.6.3 plan to trim to 18 days is dropped. The old cut list remains only in §3 as a late fallback. Work assignments are in [`parallel-work-breakdown.md`](parallel-work-breakdown.md).

This estimate covers bosses and the main cast only; levels, robots, the hero, Sector 2 traversal, UI, audio and the trailer still need separate estimates.

## 1. Breakdown of 21 person-days

From GDD §7.3. No credit has been deducted for existing prototypes, because the remaining effort on those prototypes has not been measured.

| Work item | MVP — full scope |
|---|---:|
| Shared boss framework: controller, posture, deathblow, data | 2.00 |
| Fighting-style archetypes: Duelist, Brawler and Conductor, 2.5 days each; Iris uses the Conductor base | 7.50 |
| Eight girl presentations on one shared rig, 0.5 day each | 4.00 |
| Signature weapons and VFX tints, 0.25 day each × 8 | 2.00 |
| Shared Titan growth and slow-motion giant-punch sequence | 1.50 |
| Banter, fixed lineup resolver, debug override and validation | 1.50 |
| Shared final boss, operator banter and portraits | 2.50 |
| **Total** | **21.00** |

2 + 7.5 + 4 + 2 + 1.5 + 1.5 + 2.5 = **21**.

## 2. Time and team

- **Deadline:** the jam FAQ says submissions are due **"by January 28 at 11:59 PM Central"**. That is **Thursday, Jan 28, 2027, 11:59 PM CT**, or **Friday, Jan 29, 12:59 AM ET**.
- **Time left:** from Jan 1 through Jan 28 inclusive is **28 calendar days**: **20 weekdays and 8 weekend days**.
- **Internal buffer:** content freeze on **Jan 24**; **Jan 25–28** for fixes, the Windows build, trailer and submission.
- Designer, Character Artist, 3D Modeler, World, Audio and the Unity agent work in parallel lanes. REX MODE (REX MODE) owns systems, GitHub and final calls; Elf (The Nose Knows) directs boss and robot-girl art and boss spectacle. Their daily available hours are not recorded.
- The 21 person-days are total effort, not elapsed calendar time. Parallel lanes reduce elapsed time, but integration and human review remain shared bottlenecks.

## 3. Fallback if we fall short, in this order

**Not active.** Use only late in production, one item at a time, after REX MODE approves it, and only if the full scope cannot ship. Leave Target extras unfinished first. Keep the MVP-critical path playable at every step.

| Order | Late fallback | Estimated saving | What remains |
|---:|---|---:|---|
| 1 | **One portrait per girl in MVP.** Reuse the selection portrait for banter and final operators; defer the second portrait or extra facial set | **0.50** presentation day | All eight girls remain selectable and appear in the kidnapping and ending |
| 2 | **Make the Sector 2 substitutes palette and kit swaps.** Rhea uses the shared Brawler kit without unique intro or phase clips. Noa reuses Rhea's fight with her own palette and props; defer Noa's unique gun-kata | **0.75** archetype day | Picking Iris still gives a complete Rhea fight that grants the acrobatics pack |
| 3 | **Disable only Vela's turret module.** Set `enableTurrets = false` in MVP. Vela keeps her own beams, gravity well, wrench strike, misfires and rewards | **Turret-module work only; savings not re-estimated (PROPOSED; formerly 0.75 day for replacing her whole kit)** | Vela keeps her own fight when Astra is picked, including all Titan phases. Drones and the hero's Field Prism have separate flags |
| 4 | **Reduce unique animations.** Take more locomotion, reactions, break, deathblow and defeat clips from Lian's shared adult humanoid rig. Limit Iris to eight new MVP clips | **1.00** archetype day | Each girl keeps her own silhouette, hair, outfit and core kit |
| | **Total if every fallback is used** | **2.25 days + the smaller Vela turret-module saving** | Still only a fallback list, not the current plan. The former 3.00-day saving and 18.00-day total included replacing Vela's whole kit |

Never drop Sector 2, the slot 1 double jump, the slot 2 acrobatics pack, the Titan giant punch, the Heptarch Engine or the ending. Test a complete run after any fallback.

REX MODE also decided on Jan 1 to remove the extra MVP squads now that Sector 2 ships, and to set slot 2 boss health to **2 × 280 HP in MVP** and **2 × 360 HP in Target**.
