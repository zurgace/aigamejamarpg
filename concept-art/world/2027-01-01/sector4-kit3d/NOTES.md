# Sector 4 Lantern Ward Kit — Spec Gaps, PROPOSED Items & Unity Wiring Notes

## 1. Wiring Catch — Exit Drop Shaft Height (30 m vs 32 m)
- **Spec §3.1 & §3.2:** Arrival deck is at `Y = -48`, `S4-G1` drops `-2 m` to `Y = -50`, so the corridor, arena, post-boss K1, and drop shaft lip (`Z = 218-220`) all sit at **`Y = -50`**. However, §3.1 and §3.2 also describe the exit drop shaft as **"32 m to the Bottom at Y = -80"** (matching Sector 3's drop from `Y = -48` to `Y = -80`).
- **Math:** `Y = -50` to `Y = -80` is **30.0 m**, not 32.0 m (a 32.0 m drop from `Y = -50` lands at `Y = -82`).
- **Kit handling:** `s4_drop_shaft.fbx` builds the full 32 m vertical shaft housing so it never leaves a gap below `Y = -80`; modular `s4_drop_shaft_8x8.fbx` (12 m collar) and `s4_drop_shaft_lip_8x2.fbx` are also included so Unity can trim the shaft to 30 m (landing at `Y = -80`) or keep `S4-G1` flat if desired.

## 2. Unity Component Wiring Notes
- **`s4_ward_lantern` (2 placed in arena, e.g. `X = ±10, Y = -50, Z = 182`):** Set `s4_ward_lantern_COL` to **`Is Trigger = true`** so the player can dodge smoothly through the lantern to cleanse 1 curse stack. Swap/toggle `M_S4_WardLantern_Chartreuse` emission off when the player has 0 curse stacks or during the 8 s post-cleanse cooldown.
- **`s4_lantern_post` (4 placed outside the 36 m floor edge at `R = 20.6 m`, 45°/135°/225°/315°):** Cosmetic only. Dim one post's warm ochre lantern material/light as each of Miyako's 3 HP segments falls (keep 4th as ward anchor). Never use white, red, or purple light.
- **`s4_lock_barrier_4x5`:** Separate toggleable mesh inside `s4_lock_gate_frame_4x6` at entry and exit of `S4-S1` (`Z=20, 40`), `S4-S2` (`Z=68, 90`), and `S4-S3` (`Z=102, 124`). Wire to `SquadTrigger` / `SquadDirector` (full-width trigger 2 m inside entrance, up to +6 m tall).
- **`s4_sector3_link`:** Level 6×8 m bridge at `Y = -48` connecting Sector 3's post-boss K1 printer exit to `s4_arrival_deck` (`Z = 0`). Disable/bypass when the Sector 4 flag is off or when Miyako is picked (G9 skip rule).
- **`s4_arena_lantern_ward`:** Set `lockOnReleaseDistance = 40f` in `Resources/Boss/Sector4.asset`. `s4_arena_lockon_ring_40m` provides an optional subtle outer cornice at `R = 20.0 m` matching that 40 m release diameter.
- **`s4_lighting_lantern_ward.json`:** Apply as the URP baked lighting pass (jade directional key `#C7D2C8`, cool jade-slate ambient, dark-wood ground bounce `#1E1914`, linear fog `45-165 m`, max 2 realtime point lights for `s4_ward_lantern`).

## 3. PROPOSED Items (Not Fixed by Spec)
- **`S4-O1` optional cache offset & elevation (PROPOSED):** Placed at `X = +13 m, Y = -47 m, Z = 46 m` (9.0 m horizontal gap from `S4-C1` lane edge at `X = +2 m`, `+1.0 m` step-up). Verified in `gap_check.json`: single jump fails (4.35 m), jump + double jump + air dash clears cleanly (13.11 m analytic / 14.55 m numeric).
- **`s4_ward_lantern` placement & colour (PROPOSED):** Placed symmetrically at `(±10, -50, 182)` inside the 36 m arena, clear of Hero Start `(0, -50, 172)` and Miyako Start `(0, -50, 182)`. Curse chartreuse `#B6FF3B` awaits REX MODE's confirmation and Elf's colour check per `sector4-handoff.md`.
- **Corridor framing & backdrops (PROPOSED):** `s4_corridor_arch_4x6`, `s4_corridor_wall_4x6`, `s4_lantern_sconce_1x2`, `s4_squad_corner_lantern_2x5`, `s4_arena_colonnade_arc_60deg` (12.4 m clear ceiling ≥ 12 m spec floor), `s4_bg_ward_pagoda_tower`, and `s4_bg_support_pylon`.
- **`s4_sector3_link` length (PROPOSED):** 6×8 m level bridge on the 2 m grid at `Y = -48`.
