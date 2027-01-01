# AI Game Jam — Team & AI Alignment Plan (Pre-Kickoff Brainstorm)

> **Status:** Broad Planning & Alignment Only (Pre-Kickoff)
> **Hard Start Gate:** **Jan 1, 2027, 12:00 AM CT** — Do **not** initialize/commit to `zurgace/aigamejamarpg`, write game code, or create game-specific assets before midnight CT.
> **Purpose:** Single source of truth so teammates (`REX MODE`, `TheNoseKnows`, playtesters) and all AI agents (Antigravity, Claude Code, local LLMs) stay aligned on scope, style, engine, and rules.

---

## 1. Jam Constraints & Win Conditions ([joinaigamejam.com](https://joinaigamejam.com/))
- **Build Window:** Jan 1, 2027 (12:00 AM CT) – Jan 28, 2027 (11:59 PM CT) — **28 days**
- **Community Voting:** Jan 29–31 (trailer-only gallery; **upvotes & downvotes count** → Top 30 advance)
- **Live Showcase & Finals:** Feb 1 (Asmongold livestream; votes reset → voters pick up to 3 finalists)
- **Required Deliverables:**
  - Free **Windows PC** build hosted on a new public **itch.io** page (watch ZIP/build size; keep assets lean)
  - **15+ minutes of gameplay** with a clear beginning and ending *(internal target: ~45–60 min)*
  - **60 seconds or less gameplay trailer** on YouTube/Vimeo with **at least 30 seconds of unedited gameplay**
  - Full **AI tool disclosure list** + third-party licensed asset credits
  - Clean dated receipts (git history, file timestamps, build screenshots) starting **Jan 1**
- **Content Guardrail (Livestream-Safe):**
  - Stylized anime / ecchi-action tone (**Stellar Blade**, *not* NSFW)
  - **All characters clearly adult** (no school settings/uniforms), **zero nudity or explicit content**
- **Judges' Choice (\$10,000) Weights:**
  - Fun & gameplay: **45%** | Originality & creativity: **20%** | Execution & polish: **15%** | Replayability: **10%** | Visual & audio presentation: **10%**

---

## 2. Game Concept & Core Hook
- **Team Name:** `Green Hills` *(TBD — confirm)*
- **Game Title:** `[TBD]` *(ideas tossed around: Cyberdere, Yandere Warriors, or a conceptual title like Hollow Knight)*
- **Premise:** After quick player setup, you're introduced to **8 distinct super-powered adult women** and asked to pick your waifu. **The other 7 immediately kidnap her.** You race across a desolate future-tech megastructure to defeat the rival bosses and rescue her.
- **The Trailer & Story Twist:** Your "pure" chosen waifu hints subtly early on and **lets her own yandere mask slip** in the final second of the trailer (paying off in the finale).
- **Lore Glue (Draft / TBD):** Cyber-augmented super-powered rivals rule sectors of a shattered future-tech megastructure guarded by automated combat-doll robots.

---

## 3. Core Gameplay Loop
*Pivoted away from Musou / Vampire Survivors hordes to stand out visually and nail trailer spectacle.*

1. **High-Speed Megastructure Traversal (*Motorslice* / *Vector Boost* feel):**
   - Dash, leap, and chain movement across floating/broken future-tech buildings and vertical platforms to reach each boss arena.
2. **Tight Katana & Parry Combat (*Sekiro* × *Vergil* spectacle):**
   - Base weapon: **Katana** (tight deflect/parry window, posture/stagger payoff, flashy finisher moves).
   - Signature spectacle moment: **Slow-mo parry against a giant-form boss punch**.
3. **Threatening Robot-Girl Encounters (Between Bosses):**
   - Small squads of faceless combat-robot girls (not mindless hordes of hundreds) guarding traversal lanes.
   - Defeated robots drop **HP/stamina refills** and **scrap** currency.
4. **Upgrade Loop (3D / Resin Printer + Boss Spoils):**
   - Spend **scrap** at a future-tech **3D / resin printer** (home base / between-sector hub) to upgrade cybertech gear.
   - Defeating a boss lets you **claim her gear/powers** to upgrade your loadout.
   - *(TBD: decide whether to keep or cut Vampire Survivors–style "Pick 1 of 3" level-ups to avoid menu bloat.)*

---

## 4. Cast & Character Plan
- **Protagonist (Hero):** Lightweight self-insert anime MC (hair-over-eyes style + simple hair-color toggle). **No complex character creator** (avoid burnout).
- **8-Girl Roster (1 Kidnapped, 7 Rivals — Replayability Hook):**
  1. **Chinese Warrior** — mounted horse + glaive boss fight (*Kingdom* energy)
  2. **American Powerhouse** — Senator Armstrong / *"nanomachines, son"* energy
  3. **Amazoness Tomboy**
  4. **Japanese Warrior**
  5–8. **`[TBD — 4 remaining archetypes]`** *(at least one boss has a **giant-growth superpower** for the slow-mo punch parry)*
- **Mob Enemies:** Faceless robot girls (1–3 distinct combat variants so they're fast to model/rig and visually readable).

---

## 5. Playtime & Scope Reality Check (30–60 Min Target)
**Verdict: Yes — 45 to 60 minutes is very achievable without padding, provided you scope to 3–4 bosses for the jam.**

| Segment | Estimated Playtime (First Run) |
| :--- | :--- |
| Intro, quick hero setup, pick 1 of 8 waifus + kidnapping cutscene + movement/parry intro | 4–6 min |
| **Per Sector (×3–4):** Megastructure traversal + 2–3 robot squads + 3D printer stop | 6–9 min each |
| **Per Boss Fight (×3–4):** Multi-phase Sekiro-style duel (incl. learning patterns & retries) | 8–12 min each |
| Finale confrontation + yandere mask-slip ending | 3–5 min |
| **Total (3–4 Boss Jam Build)** | **~45–75 min** *(30+ min even for fast players)* |

- **Scope Strategy:**
  - **Milestone 1 (Vertical Slice):** Nail **1 ultra-polished signature boss** + core katana parry + 1 traversal lane + 1 robot-girl variant first.
  - **Jam Ship Target:** Expand to **3–4 distinct bosses** + clean beginning/ending + trailer capture.
  - **Post-Jam Expansion:** Keep the full 8-girl cast structure ready if the game gets noticed in Top 30 / Finals.

---

## 6. Tech Stack, Art Style & Hardware Budget
- **Engine:** **Unity (URP — Universal Render Pipeline)** — locked in (free license under \$200k revenue; best fit for anime toon shaders, humanoid animation retargeting, and low-spec scalability).
  - **Exact Unity LTS Version:** `[TBD — match across all dev PCs before Jan 1]`
- **Visual Style:** **Stylized 3D Anime** (no chibi; not hyper-realistic UE5). Clean silhouettes, readable telegraphs, stylized anime/toon lighting.
- **Hardware & Performance Baseline:**
  - `REX MODE` main test PC: **Ryzen 7 2700X, RTX 2070 (8 GB VRAM), 32 GB RAM** (also has 32 GB / 128 GB AMD ROCm machines for local AI).
  - `TheNoseKnows` PC: **12 GB VRAM, 32 GB RAM**.
  - **Target:** Smooth 60 FPS on Low/Medium settings on an RTX 2070 (lightweight toon shaders, reasonable polycounts, baked lighting where possible, no heavy raytracing/volumetrics).
- **Art & Audio Pipeline (Flexible / Tooling Available):**
  - **3D Models:** Tripo Pro & Meshy Pro (cloud MCP credits), Blender (+ MCP), and exploring open-source tools like Mazat 1.4 — final workflow per asset type to be confirmed on Jan 1.
  - **Animations:** Mixamo / shared humanoid rigs to reuse animations across characters.
  - **Music & SFX:** Suno (heavy metal / recurring leitmotif) + royalty-free licensed SFX packs.

---

## 7. Team Roles & Playtesters
- **`REX MODE`:** Gameplay systems, combat/parry controller, Unity architecture, hero mockup, project & GitHub coordination (`zurgace/aigamejamarpg`).
- **`TheNoseKnows`:** Boss girls & robot-girl 3D design/touch-up, combat spectacle & boss design direction.
- **Unassigned / Shared (`[TBD]`):** Megastructure level layout, UI/3D-printer menus, SFX/music curation, trailer capture & editing.
- **Playtesters:** `Michał` (follow up Jan 1), `Yomiki`, `xXGoonlord69Xx`.

---

## 8. High-Level 28-Day Roadmap (Starts Jan 1, 12:00 AM CT)
- **Days 1–3 (Jan 1–3):** Init Unity URP repo, lock movement + katana combat + parry feel in a greybox arena, finalize GDD & Boss #1 spec.
- **Days 4–10 (Jan 4–10):** **Vertical Slice** — Boss #1 fully playable (with slow-mo parry/spectacle), 1 robot-girl enemy, 1 megastructure traversal lane, basic 3D printer upgrade.
- **Days 11–18 (Jan 11–18):** Build Bosses #2–#3 (and #4 if ahead of schedule), wire 8-girl selection + kidnapping intro + progression balance.
- **Days 19–23 (Jan 19–23):** Ending & yandere twist sequence, audio/music/VFX polish, low-spec performance pass, external playtesting (`Michał`, `Yomiki`, `xXGoonlord69Xx`).
- **Days 24–26 (Jan 24–26):** Feature freeze, bug fixes, **capture & edit 60 sec or less trailer** (30+ sec unedited gameplay + mask-slip ending).
- **Days 27–28 (Jan 27–28):** Final Windows PC build test, itch.io upload, AI & asset disclosure verification, submit before **Jan 28, 11:59 PM CT**.

---

## 9. Open Decisions (`[TBD]` to Finalize on Discord)
- [ ] **Final Team Name & Game Title**
- [ ] **Exact Unity LTS Version** (both devs on identical version)
- [ ] **Boss #1 Vertical Slice Pick** (Chinese horse+glaive vs. giant-punch parry boss vs. Armstrong powerhouse)
- [ ] **Remaining 4 Girl Archetypes** (for the 8-girl intro/selection screen)
- [ ] **Progression Trim:** Confirm `Scrap + Boss Drops → 3D Printer` only, or also include `Pick 1 of 3` level-ups
- [ ] **Ownership of UI, Megastructure Level Art, Music/SFX, and Trailer Editing**

---

## 10. Shared Guardrails for All AI Agents (Antigravity, Claude Code, Local LLMs)
- **No pre-Jan 1 commits/assets:** Do not write game code, Unity project files, or game-specific assets before **Jan 1, 2027, 12:00 AM CT**.
- **No copying from `placeholder-mmo`:** Never port code, scenes, shaders, or game assets from prior projects.
- **Target Unity URP + Low-Spec PC:** Optimize for **Ryzen 2700X / RTX 2070 (8 GB VRAM)** at 60 FPS on Low/Medium settings; keep Windows build ZIP lean.
- **Track every AI tool & licensed asset:** Log every model/service/asset pack used into `AI_DISCLOSURE.md` starting Day 1.
- **Livestream-safe content only:** Adult stylized anime aesthetics only; zero nudity or explicit material.

_Rules corrected 2027-01-01 against the official jam FAQ at joinaigamejam.com._
