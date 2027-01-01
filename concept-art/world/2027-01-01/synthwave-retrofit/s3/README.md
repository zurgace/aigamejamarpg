# Sector 3 Crown Spire — Synthwave Retrofit (2027-01-01)

Drop-in Synthwave texture & material retrofit for Sector 3 Crown Spire, plus S3's own dedicated URP packed Metallic/Smoothness map.
**Zero FBX re-exports needed**: all 50 mesh names, UVs, pivots, tri counts, and Unity GUIDs are preserved identically.

## Files Overwriting / Adding to Repo Paths

| Staged file | Repo target path | Action |
|---|---|---|
| `Assets/_Game/Environment/Sector3/CrownSpire/M_S3_KitAtlas.mat` | Overwrites existing | Keeps existing GUIDs; `_EmissionColor` tuned `1.8 → 1.2`. **See Unity Wiring Note below for `_MetallicGlossMap`.** |
| `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_albedo.png` | Overwrites existing | Recoloured 1024×512 4×2 atlas from ivory/jade to Synthwave dark twilight-indigo + cyan + cobalt lift + locked `#8E5BD8`. |
| `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_emission.png` | Overwrites existing | Cyan route strips + cobalt lift glow + modest wall-trim magenta + locked `#8E5BD8`. Zero floor emission. |
| `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_metallic.png` | Overwrites existing | Matte floors/panels, chrome-gold trim metallic preserved. |
| `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_roughness.png` | Overwrites existing | High roughness on combat floors to prevent glare. |
| `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_metallic_smoothness.png` | **NEW FILE** | Dedicated Unity URP packed RGBA (R=Metallic, G=0, B=0, A=Smoothness=255-Roughness) for S3. |

## Important Unity Wiring Note — S3 Dedicated Metallic/Smoothness Slot
- Currently `M_S3_KitAtlas.mat` has `_MetallicGlossMap` pointing at GUID `0fe3c6c9aa174571980ff3544e5a5157` (which is **Sector 2's** `s2_kit_atlas_metallic_smoothness.png`).
- Because we do not hand-edit `.meta` GUIDs, after Unity imports the new `Assets/_Game/Environment/Sector3/CrownSpire/Textures/s3_kit_atlas_metallic_smoothness.png` (set **sRGB: OFF**, **Alpha Source: Input Texture Alpha**), assign it to `M_S3_KitAtlas.mat`'s **Metallic Map (`_MetallicGlossMap`)** slot so S3 no longer depends on Sector 2's packed map.

## Palette Before → After (Hex)

| Atlas Cell | Before (Crown Spire Ivory/Jade) | After (Synthwave) | Floor / Wall Rule |
|---|---|---|---|
| `(0,0)` Primary Steel | `#9E9A90` (matte ivory) | `#2A304E` (matte twilight-indigo) | Matte, zero white glare, zero magenta |
| `(1,0)` Shadow Steel | `#23262C` | `#161A2E` | Deep spire indigo; zero magenta |
| `(2,0)` Hex Arena Floor | `#232429` | `#0F1324` / `#151B31` (cyan seam `#185876`) | 48 m arena & combat decks; matte, zero magenta |
| `(3,0)` Underside | `#3A3532` | `#1A162A` | Undersides only |
| `(0,1)` Gold Trim | `#C9A45C` | `#D09E48` + modest `#B8328E` hairline | Wall/spire trims only (off combat floors) |
| `(1,1)` Cyan Route | `#2E9FAA` / `#35909C` | `#1294AE` / `#20D0E2` | High albedo contrast for bloom-OFF |
| `(2,1)` Interactable | `#8E5BD8` | `#8E5BD8` (**UNCHANGED**) | Locked to CP pad, printer, gate seal |
| `(3,1)` Lift Blue | `#2878D0` | `#2080E0` / `#3EACF4` | Electric synthwave cobalt-cyan lifts |

## Telegraph Readability Verification (White `#FFFFFF` + Red `#E0402F`)

| View | Floor Median | White vs Floor WCAG | Red vs Floor WCAG | Red vs Floor ΔE | Floor Magenta % |
|---|---|---|---|---|---|
| 48 m Arena BEFORE | `#44474F` | 8.84 | 2.21 | 80.5 | 0.00% |
| **48 m Arena AFTER (High/Med Bloom)** | `#201E30` | **15.73** | **4.27** | **91.9** | **0.00%** |
| **48 m Arena AFTER (Low Bloom OFF)** | `#201D2F` | **15.64** | **3.90** | **87.3** | **0.00%** |
| Squad Deck BEFORE | `#40424C` | 9.84 | 2.36 | 81.9 | — (gate seal in ROI) |
| **Squad Deck AFTER** | `#1D1B32` | **16.59** | **4.96** | **98.2** | — (gate seal in ROI) |

## Previews & Lighting Preset
- `concept-art/world/2027-01-01/synthwave-retrofit/s3/previews/01_s3_arena48_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s3/previews/02_s3_deck_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s3/previews/03_s3_low_nobloom_fallback.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s3/s3_lighting_synthwave.json`
