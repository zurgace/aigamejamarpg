# Sector 1 Skybridge — Design & Spec Conflicts Check (Part C)

Checked against **GDD v0.6.0** (`claude-mode` @ `3d67d52`), `docs/design/sector1-greybox-spec.md`, the coordinator reference mapping, and REX MODE's January 1, 2027 steering decisions.

## 1. FF13 Hallway-Style Linear Runs vs. Earlier Open/Branching S1 Plans
- **Conflict:** Earlier Sector 1 greybox notes and city-plaza drafts assumed optional branching side detours (`O1`/`O2`) and wide multi-lane traffic plazas (`C1`–`C4`). REX MODE's Jan 1 steering decision locks the structure to **FF13-style linear hallway runs** with discrete mob encounter pockets leading into the Printer Hub (`K1`) and Boss Gate (`K2`/`C23`).
- **Resolution in Kit:** Built strictly for linear hallway assembly (`s1_a1_lane_railed_4x8`, `s1_a6_lane_short_4x4`, `s1_a2_lane_turn90`, `s1_pocket_widen_4to12` 4→12 m combat pocket, `s1_c24_k2_corridor_6x10`). Optional exploration is converted from wide branching detours into compact, ability-gated vertical/side ledges (`s1_optional_ledge_4x4` + elevated `s1_b2_wallrun_panel_8x6`).

## 2. Character-Neutral Boss Arenas & Swappable Per-Girl Dressing
- **Conflict / Alignment:** GDD v0.6.0 §7.1–7.2 randomizes the boss lineup and replaces the chosen girl with the next girl in line. Any girl-specific permanent architecture in a Sector 1 arena, gate, or printer room would break when the lineup swaps.
- **Resolution in Kit:** Every structural mesh (`K1`, `C20`, `C21`, `C23`, `C24`, lanes, barriers) is 100% character-neutral. Per-girl dressing is isolated to `s1_boss_banner_frame` with dedicated material slot `M_S1_GirlAccent_Swappable`, designed for runtime tinting/decal swap via Unity `MaterialPropertyBlock`.

## 3. Miyako Is NOT the Final Boss (Resolved)
- **Clarification:** Earlier notes risked treating Miyako (`G9`) as the finale. Per GDD v0.6.0 and Jan 1 steering, the **Heptarch Engine** in the Cradle Chamber remains the final boss; **Miyako (G9)** stays an optional stretch Sector 4 boss. No Miyako-specific finale motifs appear in the Sector 1 kit.

## 4. Protagonist Customization Scope (Resolved)
- **Clarification:** Per GDD v0.6.0 §2.1 and Jan 1 steering, protagonist customization in the Pairing Lounge is **hair colour swap only (6 swatches, no hairstyle step)**. No hairstyle-station geometry is required in the environment kit.

## 5. Wall-Run & Double-Jump Unlock Timing vs. GDD v0.6.0 Traversal Text
- **Conflict:** GDD v0.6.0 still lists basic wall-run as available from the tutorial and double jump as a target-tier move, while REX MODE's Jan 1 minimal-starter-kit progression (and `mapping.md`) gates Double Jump and Iris's Wall Run behind early boss unlocks, and asks to show unreachable ledges/wall-run spots in Sector 1 that pay off later.
- **Resolution in Kit:** Main-path gaps on `s1_a4`/`s1_a5` are sized for basic jump/dash traversal so the core hallway never soft-locks, while `s1_optional_ledge_4x4` (`[OPT-A]` at +4.5 m) and high `s1_b2_wallrun_panel_8x6` (`[OPT-B]` at +4.5 m) are clearly marked optional payoff spots for post-unlock return or replay.

## 6. Reserved Color Palette (Telegraph & Interactable Safety)
- **Rule:** Red `#E0402F` is **never** used anywhere in the environment kit (reserved strictly for unparryable enemy telegraphs). Purple `#8E5BD8` is restricted strictly to interactables (`s1_c20_printer_4x4` console/ring, `s1_c21_checkpoint_pad_2x2`, `s1_c23_boss_gate_6x6` seal). Magenta is untouched (reserved for the chosen girl).
