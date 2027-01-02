# GDD patch: hero home base (for GDD v0.7.0 → next version)

> **Status:** mixed, same as [home-base-spec.md](home-base-spec.md). Structure approved by REX MODE at 3:55 PM ET, Jan 1, 2027, is **DECIDED**. Tuning is **PROPOSED**.
> **Do not apply while another task is editing GDD.md.** Apply after that edit lands, and re-check each "Old" text still matches.
> Anchors are GDD v0.7.0 headings. Line numbers refer to `(local)` at the time of writing.

## P1. Changelog (add at top, before "## Changelog v0.7.0")

**New:**

```
## Changelog v0.7.1 (Jan 1, 2027)

- **Home base — decided by REX MODE, 3:55 PM ET ("go with your default"):** each collected scrap gives 1 XP and also fills a spendable **scrap wallet**; spending never removes XP. Every post-boss printer has an instant link to the home base, plus a one-button return to where the player left. Each defeated girl adds one base expansion and a trophy of her stolen gear (gear only). The 3D printer and the resin caster each get 3–4 visual tiers, tied to scrap upgrades (§2.1, §10.1, §10.3, §10.6).
- **Flag — change to the 11:37 AM decision:** REX MODE decided at 11:37 AM: "scrap counts as XP, and the printer doesn't charge." The 3:55 PM decision supersedes "the printer doesn't charge" **for the new printer and caster tiers only**. Free refinement charges and free ability switching stay free (§10.1, §10.2, §10.5).
- **PROPOSED tuning:** wallet rules, tier costs (100/160/310 and 90/150/330), tier benefits, travel timings, base layout, growth states, UI, minutes and scope cuts. See [home-base-spec.md](home-base-spec.md).
- AI tools: **Grok Bot**.
```

## P2. §0 Summary of key decisions, "Progression" row (line 194)

**Old:**
```
| Progression | Levels 1–10 plus stolen abilities and slot-based traversal packs (§10.5). Recommended: scrap is XP; decision for REX MODE. No "pick 1 of 3" level-ups. |
```
**New:**
```
| Progression | Levels 1–10 plus stolen abilities and slot-based traversal packs (§10.5). Scrap is XP (REX MODE, 11:37 AM) and also fills a spendable wallet for the home-base printer and resin caster tiers (REX MODE, 3:55 PM; §10.6). No "pick 1 of 3" level-ups. |
```

## P3. §2 Core loop diagram (line 224)

**Old:**
```
3D/RESIN PRINTER (sector checkpoint hub): switch and refine stolen abilities
```
**New:**
```
3D/RESIN PRINTER (sector checkpoint hub): switch and refine stolen abilities; post-boss printers link to the HOME BASE (printer and resin caster tiers, trophies), then return
```

## P4. §2.1 Conflicts table, row 1 (line 278)

**Old:**
```
If REX MODE wants a literal return to base, let each checkpoint offer an instant link back (**PROPOSED**), but do not add return trips on foot: the campaign is a continuous descent and the §11 pacing has no room for them |
```
**New:**
```
**Decided (REX MODE, 3:55 PM):** every post-boss printer offers an instant link back to the home base, plus a one-button return to the spot the player left. No return trips on foot: the campaign is a continuous descent and the §11 pacing has no room for them (§10.6) |
```

## P5. §10.1 Economy, opening paragraph (line 1659)

**Old:**
```
The printer never charges scrap.
```
**New:**
```
The printer never charges scrap for refinements or ability switching. **Decided (REX MODE, 3:55 PM):** each scrap also fills a spendable wallet, which pays only for the new home-base printer and resin caster tiers (§10.6); spending never removes XP.
```

## P6. §10.1, printers bullet (line 1689)

**Old:**
```
- Printers: the home base after T0 and before Sector 1, and one checkpoint before each boss gate (and after each boss). No other printer room has a scrap cache.
```
**New:**
```
- Printers: the home base after T0 and before Sector 1, and one checkpoint before each boss gate (and after each boss). No other printer room has a scrap cache.
- **Home-base link — decided (REX MODE, 3:55 PM):** every post-boss printer links instantly to the home base, with a one-button return to the same spot. PROPOSED: the final-approach printer also links. Details in §10.6.
```

## P7. §10.2 Printer upgrades, first bullet (line 1745)

**Old:**
```
Refinements never cost XP/scrap.
```
**New:**
```
Refinements never cost XP/scrap or wallet scrap. The wallet pays only for the separate printer and resin caster tiers in §10.6.
```

## P8. §10.3 Printer UI, right column bullet (line 1768)

**Old:**
```
- Right: ability name, source girl, description, ability level, **Equip** and **Refine (free charge)** buttons. Refining uses one free refinement charge and does not deduct XP/scrap (§10.2, §10.5).
```
**New:**
```
- Right: ability name, source girl, description, ability level, **Equip** and **Refine (free charge)** buttons. Refining uses one free refinement charge and does not deduct XP/scrap (§10.2, §10.5).
- **Home base only (PROPOSED):** tabs **Printer tiers** and **Resin caster**, each tier showing its wallet cost, benefit and Buy / Locked / Owned. Show the wallet balance top right. Linked route printers add a **Home base** button (§10.6).
```

## P9. §10.4 Former printer upgrades (line 1783)

**Old:**
```
Retired in v0.6.2. Level-ups and stolen abilities replace the former generic purchases, and printer refinements are free (§10.2, §10.5). Do not create purchase data for the retired upgrades.
```
**New:**
```
Retired in v0.6.2. Level-ups and stolen abilities replace the former generic purchases, and printer refinements are free (§10.2, §10.5). Do not create purchase data for the retired upgrades. The home-base printer and resin caster tiers (§10.6) are new purchases paid from the wallet; they are not the retired upgrades.
```

## P10. §10.5 Currency — decided by REX MODE (lines 1793–1795)

**Old:**
```
Rejected: Option 2, which would have kept XP and spendable scrap as separate currencies.
```
**New:**
```
Rejected: Option 2, which would have kept XP and spendable scrap as separate currencies.

**Updated (REX MODE, 3:55 PM):** scrap still gives 1 XP, and the same amount also goes into a spendable **scrap wallet**. The wallet pays only for the home-base printer and resin caster tiers (§10.6). Spending never removes XP or levels, and free refinements stay free. This supersedes the 11:37 AM rule "scrap counts as XP, and the printer doesn't charge" for those new tiers only.
```

## P11. §10.5, last bullet (line 1917)

**Old:**
```
- At level 10, further scrap still triggers the intake VFX but grants no additional level or spendable currency.
```
**New:**
```
- At level 10, further scrap still triggers the intake VFX and grants no additional level, but it still adds to the spendable wallet (§10.6).
```

## P12. New §10.6 (add after §10.5, before "## 11. Pacing: 45–60 min target")

**New:**
```
### 10.6 Home base: growth, scrap wallet, printer and resin caster tiers

Full spec: [home-base-spec.md](home-base-spec.md). Structure **decided by REX MODE, 3:55 PM**; tuning **PROPOSED**.

- **Wallet (decided):** every XP reward, including squad-clear bonuses, caches and boss rewards (80 / 100 / 120 / 120), adds the same amount to the wallet. The wallet ends at **1,129** on the main route and **842** when Miyako is picked, without optional caches. Spending never lowers XP.
- **Tier costs (PROPOSED):** printer 100 / 160 / 310; resin caster 90 / 150 / 330; all six 1,140. A player who skips optional caches can buy 5 of 6 tiers (83%) on either route, but not all six.
- **Printer tiers (PROPOSED):** P1 field repair, 15 HP once per printer visit; P2 one bonus free refinement charge; P3 full HP and posture once per printer visit.
- **Resin caster (PROPOSED):** a separate bench that pours tinted resin coats onto the hero's katana fittings. C1 Grid Cyan, +5% posture damage on basic katana attacks; C2 Sunset Amber, +10 max posture; C3 Deep Chrome, +5% posture damage from parries. No tier changes parry windows or telegraph timing.
- **Travel (decided):** instant link from every post-boss printer to the base and one-button return. PROPOSED: 0.35 s fades, route checkpoint unchanged, Retry unchanged.
- **Growth (decided):** one expansion and one gear trophy per defeated girl. PROPOSED: four slot modules (E1 gallery, E2 caster bay, E3 portrait lounge, E4 lantern annex), per-girl trophy plinths, Synthwave style with no magenta except the chosen girl's portrait ring. States: 0 rooms at start, then 1–4 expansions; the Miyako-picked route ends at 3.
```

## P13. §11 pacing table, row 2a (line 1931)

**Old:**
```
| 2a | Home-base printer room | Collect 30 XP/scrap, inspect printer, lift down to Sector 1 | 1 |
```
**New:**
```
| 2a | Home-base printer room | Collect 30 XP/scrap, inspect printer and resin caster, lift down to Sector 1 | 1 |
```

**Add after the robot arsenal run estimates table (after line 2003):**
```
**Home base (PROPOSED estimates):** base visits add about **+1.6 min skilled / +2.8 first-timer** on the main route and **+1.2 / +2.1** when Miyako is picked, giving **35.7 / 57.5** and **29.8 / 48.4**. With a visit from the final-approach printer: **36.0 / 58.0** and **30.1 / 48.9**. See [home-base-spec.md](home-base-spec.md) §5.2.
```

## P14. §12 Scope

**Add under MVP (after line 2055):**
```
- **Home base (decided structure, REX MODE 3:55 PM; MVP cut PROPOSED, about 3.6 person-days):** scrap wallet, base link and return on post-boss printers, greybox expansions with gear trophies, printer and resin caster tiers (§10.6).
```
**Add under Target (after line 2076):**
```
- **Home base Target cut (PROPOSED, about +3.2 person-days):** Synthwave base kit, detailed trophy props, portrait art, animated printer and caster tiers, dedicated upgrade screen (§10.6).
```

## P15. §14 Art direction, home base (add after line 2269)

**New:**
```
- **Home base (REX MODE picked Synthwave, 3:50 PM):** cyan-dominant grid, sunset skybox, chrome, low bloom. The base is not a combat floor, but it uses no magenta except the chosen girl's portrait ring `#E83BD0`. Trophies show stolen gear only, never a girl. Placeholder art; Elf owns the final look (§10.6).
```

## P16. §15 Open questions, row 12 (line 2301)

**Old:**
```
| 12 | Scrap was previously spent at the printer | Level-up progression | **Closed — decided (v0.6.2): Option 1.** Scrap is XP; printer refinements are free. Option 2, separate XP and scrap, was rejected. `OnScrapIntake` feeds XP except for `BossGear` |
```
**New:**
```
| 12 | Scrap was previously spent at the printer | Level-up progression | **Closed — decided (v0.6.2): Option 1.** Scrap is XP; printer refinements are free. Option 2, separate XP and scrap, was rejected. `OnScrapIntake` feeds XP except for `BossGear`. **Updated (REX MODE, 3:55 PM):** scrap also fills a spendable wallet for the new home-base printer and resin caster tiers only; refinements stay free (§10.6) |
```

**Add under "For REX MODE (REX MODE)":**
```
- Home base (PROPOSED tuning): approve tier costs and benefits, the final-approach printer link, caster only in the base, refunds, and whether the resin caster is separate from the "3D/resin printer" ([home-base-spec.md](home-base-spec.md) §7).
```

## P17. §16 AI tools used (add at end)

```
| Grok Bot (Jam Game & Boss Designer) | Hero home base spec and GDD patch: scrap wallet, base link, growth and trophies, printer and resin caster tiers, based on a read-only check of commit 71fb5d9 | Jan 1, 2027 (America/Detroit) |
```
