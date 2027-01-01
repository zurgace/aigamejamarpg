# Sector 2 Foundry — Synthwave Retrofit (2027-01-01)

Drop-in Synthwave texture & material retrofit for Sector 2 Foundry.
**Zero FBX re-exports needed**: all 50 mesh names, UVs, pivots, tri counts, and Unity GUIDs are preserved identically.

## Files Overwriting Existing Repo Paths (GUID-Preserving)

| Staged file | Overwrites repo path | Change |
|---|---|---|
| `Assets/_Game/Environment/Sector2/Foundry/M_S2_KitAtlas.mat` | Same | Same GUIDs; `_EmissionColor` tuned `1.8 → 1.2` for controlled low bloom & crisp Low fallback. |
| `Assets/_Game/Environment/Sector2/Foundry/Textures/s2_kit_atlas_albedo.png` | Same | Recoloured 1024×512 4×2 atlas to Synthwave dark foundry indigo-slate + cyan strips + muted below-decks amber + locked `#8E5BD8`. |
| `Assets/_Game/Environment/Sector2/Foundry/Textures/s2_kit_atlas_emission.png` | Same | Cyan lane emission + modest wall-trim magenta + below-decks amber glow + locked `#8E5BD8`. Zero floor emission. |
| `Assets/_Game/Environment/Sector2/Foundry/Textures/s2_kit_atlas_metallic.png` | Same | Matte combat arena floor, chrome-gold trim metallic preserved. |
| `Assets/_Game/Environment/Sector2/Foundry/Textures/s2_kit_atlas_metallic_smoothness.png` | Same | Unity URP packed RGBA (R=Metallic, A=Smoothness). |
| `Assets/_Game/Environment/Sector2/Foundry/Textures/s2_kit_atlas_roughness.png` | Same | High roughness on combat hex floor to prevent glare. |

## Palette Before → After (Hex)

| Atlas Cell | Before (Foundry) | After (Synthwave) | Floor / Wall Rule |
|---|---|---|---|
| `(0,0)` Charcoal Lit | `#3A3E47` | `#21263D` | Dark foundry indigo-slate; zero magenta |
| `(1,0)` Charcoal Shadow | `#23262C` | `#14182A` | Deep indigo shadow; zero magenta |
| `(2,0)` Hex Arena Floor | `#232429` | `#0E1222` / `#14192E` (cyan seam `#165672`) | 28 m arena combat floor; matte, zero magenta |
| `(3,0)` Underside | `#3A3532` | `#1A162A` | Undersides only |
| `(0,1)` Gold Trim | `#C9A45C` | `#D09E48` + modest `#B8328E` hairline | Wall panels/trims only (off combat floors) |
| `(1,1)` Cyan Strip | `#3CDFE7` / `#62F9FA` | `#14A8C4` / `#2AE8F8` | High albedo contrast for bloom-OFF |
| `(2,1)` Interactable | `#8E5BD8` | `#8E5BD8` (**UNCHANGED**) | Locked to CP pad, printer, gate seal |
| `(3,1)` Molten Trough | `#D98A2B` / `#3A3532` | `#C67E2A` / `#E8A842` on `#1A1428` | Below decks only; zero telegraph red |

## Telegraph Readability Verification (White `#FFFFFF` + Red `#E0402F`)

| View | Floor Median | White vs Floor WCAG | Red vs Floor WCAG | Red vs Floor ΔE | Floor Magenta % |
|---|---|---|---|---|---|
| 28 m Arena BEFORE | `#57524E` | 7.49 | 1.82 | 74.8 | 0.00% |
| **28 m Arena AFTER (High/Med Bloom)** | `#201E30` | **16.08** | **4.50** | **94.4** | **0.04%** |
| **28 m Arena AFTER (Low Bloom OFF)** | `#1F1D2E` | **15.98** | **3.88** | **88.3** | **0.03%** |
| Approach BEFORE | `#605652` | 7.02 | 1.68 | 72.0 | 0.00% |
| **Approach AFTER** | `#0F0F29` | **18.61** | **5.55** | **102.2** | **0.00%** |

## Previews & Lighting Preset
- `concept-art/world/2027-01-01/synthwave-retrofit/s2/previews/01_s2_arena_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s2/previews/02_s2_approach_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s2/previews/03_s2_low_nobloom_fallback.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s2/s2_lighting_synthwave.json`
