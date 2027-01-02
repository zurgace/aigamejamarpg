# Unity brief: mana and stamina

> **For:** Unity agent. Follow `docs/branch-guideline.md`.
> **Code reference:** `zurgace/aigamejamarpg` `claude-mode` at **`58a5f9b`** (read-only). Paths are relative to `Assets/_Game/Scripts/` unless they start with `Assets/` or `docs/`.
> **Design:** [resources-spec.md](resources-spec.md), GDD v0.7.2. Rest rooms come from [unity-brief-sector-structure.md](unity-brief-sector-structure.md) step 1.
> **Status:** resources **DECIDED (REX MODE, 4:24 PM)**; all numbers and HUD colours **PROPOSED**.
> **Coordinator calls, 4:36 PM, each DECIDED (coordinator), open to change if REX MODE objects:** ground dodge stays free; Reversed Tide cooldown **2.0 s** at every level, level-7 reduction removed; printers refill HP too, with mana and stamina.
> **Coordinator Unity build order (4:36 PM):** resources first, then the sector structure with Sector 4 deferred, then the signature moves. This brief is first.
> **Signature moves:** per-move mana costs live in `signature-moves-spec.md` (separate pass). Use the bands here until it lands.

## Build order (cheapest playable slice first)

| # | Step | Person-days (PROPOSED) | Done when |
|---|---|---:|---|
| 1 | **Stamina bar + soft-lock guard** | 0.8 | Stamina is spent by parkour moves, regenerates on the ground, shows on the HUD, and no jump quest can be blocked by an empty bar |
| 2 | **Mana bar + Reversed Tide cost** | 0.5 | Reversed Tide costs 15 mana and keeps its cooldown; mana shows on the HUD |
| 3 | **Signature move mana costs** (bands, then per-move values from `signature-moves-spec.md`) | 0.4 | Each built signature move spends mana and refuses cleanly when short |
| 4 | **Gains and refills**: perfect parry, deathblow, rest checkpoints, printers, respawn | 0.4 | All refill sources work and never exceed max |
| 5 | **Level growth, save and HUD polish** | 0.3 | Max mana grows +5 per level; values survive reload and base travel |
| | **Total** | **2.4** | |

## Step 1 — Stamina bar + soft-lock guard

### Files
- New `Player/PlayerResources.cs` (stamina now, mana in step 2).
- `Player/ThirdPersonPlayerController.cs` — jump buffer `:201-208`, double jump `:330`, air dash, wall run `:454-528`, cliff dive `:238-302`.
- `Data/MovementTuning.cs` — add stamina fields.
- `UI/CombatHud.cs` — panel `:84`, bars `:92-94`.
- `Greybox/RunCheckpoint.cs` — mark jump-quest starts and landing pads.

### Build
- Stamina max **100**. Costs: double jump **12**, air dash **15**, wall run **6** on attach + **8/s**, wall jump **8**, cliff dive **6**, self-catch **6**. Single jump, ground dodge, ledge grab, rails, lifts: **0**.
- Regeneration: grounded, **0.25 s** delay after landing or last ground spend, **50/s**. None in air or on a wall. Scaled time.
- Ground dodge stays free (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM).
- **Soft-lock guard:**
  1. Jump-quest start checkpoint sets stamina to full.
  2. Landing pads (safe landing decks in jump quests) refill stamina to full after **0.25 s** standing.
  3. A traversal move required by the current gap is never refused for low stamina; it executes and stamina goes to 0. Mark required gaps with a `RequiredTraversal` volume listing the move.
  4. Fall recovery, death and Retry refill stamina to full.
- HUD: stamina bar under the new mana position in the top-left panel, **#FF9F1C**, label "STA", chevron icon, fades to 40% opacity 2 s after full while grounded.

### Acceptance tests
- [ ] Ground dodge never spends stamina.
- [ ] Air dash spends 15; double jump 12.
- [ ] Stamina refills from 0 to 100 in about 2.0 s on the ground after the 0.25 s delay.
- [ ] Each required chain in sector-structure jump quests completes from full stamina (resources spec §3.1).
- [ ] Set stamina to 0 before a required gap: the required move still works.
- [ ] Fall recovery refills stamina.
- [ ] Jump buffer stays 0.12 s (`Data/MovementTuning.cs:23`).

### Placeholder fallback
If required-gap volumes are not ready, layer 3 can be replaced by "any parkour move executes at 0 stamina inside a jump quest".

## Step 2 — Mana bar + Reversed Tide cost

### Files
- `Player/PlayerResources.cs`
- `Player/KatanaCombatController.cs` — quick draw cooldown `:752-758`.
- `UI/CombatHud.cs`

### Build
- Mana max **100 + 5 × (level − 1)**.
- Reversed Tide costs **15**; cooldown **2.0 s** at every level (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). Change `:758` from `run != null && run.Level >= 7 ? 3f : 4f` to `2f`.
- Level 7 replacement (PROPOSED): a Reversed Tide that hits at least one enemy refunds **5 mana**.
- Not enough mana: no start, no cooldown, bar flash and dry click.
- Refund half if cancelled before active frames by hit, stagger or spectacle.
- HUD: mana bar **#4F7CFF**, label "MANA", diamond icon, under posture.

### Acceptance tests
- [ ] Reversed Tide spends 15 and starts a 2.0 s cooldown, at level 1 and at level 7 or higher.
- [ ] With 10 mana, Reversed Tide does not start and the cooldown does not start.
- [ ] Basic attacks, parry, single jump and dodge never spend mana.

## Step 3 — Signature move mana costs

- `Player/KatanaCombatController.cs` — ability entry points `:524-539`, `:1235-1239`.
- Each signature move spends its band cost: light **15**, medium **25**, heavy **35**, or the per-move value from `signature-moves-spec.md` once written.
- Keep each ability's cooldown and the 0.75 s shared gap (GDD §10.2).
- Lantern Exchange: mana cost does not change the **45 HP** heal cap (`:594`); a startup cancelled by a hit refunds all mana.
- [ ] Each built signature move spends mana once per use.
- [ ] Lantern Exchange heal cap unchanged.

## Step 4 — Gains and refills

- `Combat/ParryResolver` / `Player/PlayerVitals.cs` — perfect parry result.
- `Combat/CombatEvents` — `OnDeathblowImpact`.
- `Greybox/RestCheckpoint.cs`, `Flow/PrinterStation.cs`.
- Perfect parry **+6** mana; deathblow **+15**; normal parry 0.
- Rest checkpoints: HP, mana, stamina full, posture 0. Printers: **HP**, mana and stamina full on opening the UI (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). Respawn and Retry: full. Home base arrival: HP, mana and stamina full.
- Printer tier perks P1 and P3 become redundant; do not build their HP heals. Replacement perks are PROPOSED in `home-base-spec.md` §4.2.
- [ ] Gains never exceed max.
- [ ] Rest checkpoint refills all three.
- [ ] Opening any printer, on the route or in the base, refills HP, mana and stamina to full.

## Step 5 — Level growth, save and HUD polish

- `Flow/RunState.cs` — save mana and stamina, or refill on load (PROPOSED: refill on load).
- Level-up adds 5 max mana and 5 mana.
- Focus (`Player/PlayerVitals.cs:39`) stays in saves but is hidden from the HUD.
- [ ] Level 10 max mana 145.
- [ ] Base travel keeps mana and stamina.

## QA checks
- Both routes, MVP and Target.
- No jump quest soft-lock with stamina at 0.
- Red-attack dodges always available.
- HUD bars readable against the Synthwave grid; colours distinct from white, red, astral cyan, purple, chartreuse and magenta.
- Lantern Exchange cap, Miyako curse, 0.12 s buffers unchanged.

## Placeholder fallbacks
- IMGUI bars in `CombatHud`, as the current bars.
- Placeholder click sounds from existing UI sounds.
