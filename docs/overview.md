# Game Overview — Current Design (GDD v0.3)
*Unity URP · All characters are clearly adult, and the game is livestream-safe.*

## Hook
You choose one of eight super-powered adult women, and the other seven immediately kidnap her. Fight down through a shattered megastructure to rescue her, only to see her sweet mask slip at the end.

## Core Loop
- **Traversal:** Chain dashes, jumps, air dashes, wall-runs and grind rails through each sector.
- **Katana combat:** Parry white-telegraphed attacks and dodge red ones. Parries and strikes break posture, opening a deathblow.
- **Robot-girl squads:** Fight small squads of 2–6 faceless adult combat robots, which drop scrap and refills.
- **3D printer:** Boss gear unlocks blueprints. Spend scrap at the printer on upgrades and printed boss gear, then enter the next sector.

## New World Ideas (proposed)
- **Floating buildings:** Leap and air-dash between drifting buildings, timing jumps for when they line up.
- **Self-driving cars:** Traffic in city lanes is a hazard to dodge, and car roofs are moving platforms you can ride across.
- **Underground tunnels:** Hop between broken platforms and pipes over underground gaps, with optional scrap caches along the way.

## One Level, Start to Finish (Sector 1)
1. Enter Skybridge Causeway while the sector boss taunts you over the loudspeakers.
2. Leap across floating buildings and wall-run, with an optional detour for scrap.
3. Cross a city traffic lane and fight 2–3 robot-girl squads, collecting scrap along the route.
4. Drop into an underground tunnel and hop across it, eventually reaching the printer checkpoint before the boss gate.
5. Fight the **Sector 1 Duelist**.
6. Claim her gear, print upgrades at the post-boss printer, get a comm message from the kidnapped girl, and move on to Sector 2.

## Boss #1: Sector 1 Duelist
- **Casting:** The seed picks a Duelist the player didn't choose. For example, **Lian**, a disciplined former cavalry commander, fights on foot with a crescent glaive. Her mounted fight is cut; the horse remains only as a stretch-goal entrance.
- **Phase 1:** Parryable three-hit blade combos, a red-glow dash charge to dodge, and a low sweep to jump over.
- **Phase 2:** Adds a five-hit thrust flurry and a leaping overhead cut, with faster chains. Three perfect parries in a row stagger her.
- **Deathblow:** Only a deathblow can kill a boss. A posture break opens a deathblow that removes her current health segment. At 0 HP she is forced into a posture break with a deathblow prompt that never expires.

## Four New Girls (working names from the GDD)
- **Astra:** Cool star-navigator — **Conductor**
- **Iris:** Playful sky acrobat — **Conductor**
- **Vela:** Eccentric inventor and gravity caster — **Conductor**
- **Mireille:** Charming court fencer — **Duelist**

*Note: This list treats Lian, Rhea, Noa and Kaede as adaptations of the team plan's four existing archetypes. The GDD instead says its fifth through eighth entries (Kaede, Iris, Vela, Mireille) fill the remaining slots.*

## The 8-Girl Fix
- **Shared framework:** Three fighting styles cover all eight girls on one shared rig: **Duelist** (Sector 1), **Brawler** (Sector 2) and **Conductor** (Sector 3). Each girl has her own look, weapon, palette and banter.
- **Random lineup:** Each run's seed draws evenly from the unpicked girls of each style, and the lineup stays fixed through retries. Picking Rhea makes Noa the Brawler, and vice versa.
- **Giant punch:** The Sector 3 boss absorbs the Crown Spire core, grows giant, and throws the slow-motion punch you parry.
- **One final fight:** The four unpicked girls who weren't drawn operate the **Heptarch Engine**, so every run has the same final fight.

**Pacing:** ~54.5 min target · ~47 min MVP · 30+ min floor.

**Questions for Elf**
1. Can one shared adult rig support eight distinct looks?
2. Are the four new girls distinct enough, and should the giant form go from ~8 m to ~15 m?
3. Should the Heptarch Engine have four arms, and can robot-girl squads share the same rig?

*Written with Grok Bot, Jan 1, 2027.*
