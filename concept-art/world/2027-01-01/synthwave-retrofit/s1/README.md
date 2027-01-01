# Sector 1 Skybridge — Synthwave Retrofit (2027-01-01)

Drop-in Synthwave texture & material retrofit for Sector 1 Skybridge v2.
**Zero FBX re-exports needed**: mesh names, UVs, pivots, tri counts, and all Unity GUIDs are preserved identically.

## Files Overwriting Existing Repo Paths (GUID-Preserving)

| Staged file | Overwrites repo path | Change |
|---|---|---|
| `Assets/_Game/Environment/Sector1/Skybridge/M_S1_KitAtlas.mat` | Same | Same GUIDs; `_EmissionColor` tuned `1.8 → 1.2` for controlled low bloom & crisp Low fallback. |
| `Assets/_Game/Environment/Sector1/Skybridge/Textures/s1_kit_atlas_albedo.png` | Same | Recoloured 1024×768 4×3 atlas to Synthwave dark indigo-chrome + electric cyan + locked `#8E5BD8`. |
| `Assets/_Game/Environment/Sector1/Skybridge/Textures/s1_kit_atlas_emission.png` | Same | Cyan strip emission + modest wall-trim magenta + locked `#8E5BD8` interactables. Zero floor emission. |
| `Assets/_Game/Environment/Sector1/Skybridge/Textures/s1_kit_atlas_metallic.png` | Same | Matte combat floors, chrome-gold trim metallic preserved. |
| `Assets/_Game/Environment/Sector1/Skybridge/Textures/s1_kit_atlas_metallic_smoothness.png` | Same | Unity URP packed RGBA (R=Metallic, A=Smoothness). |
| `Assets/_Game/Environment/Sector1/Skybridge/Textures/s1_kit_atlas_roughness.png` | Same | High roughness on combat hex floors to prevent glare. |

## Palette Before → After (Hex)

| Atlas Cell | Before (Future-Tech v2) | After (Synthwave) | Floor / Wall Rule |
|---|---|---|---|
| `(0,0)` Steel Lit | `#C8CBD0` | `#2C3454` | Dark indigo-chrome; zero magenta |
| `(1,0)` Steel Shadow | `#7C8086` | `#1A1E34` | Deep shadow indigo; zero magenta |
| `(2,0)` Hex Floor | `#232429` | `#101426` / `#161C32` (cyan seam `#18526C`) | Combat floor; matte, zero magenta |
| `(3,0)` Underside | `#3A3532` | `#1A162A` | Undersides only |
| `(0,1)` Gold Trim | `#C9A45C` | `#D09E48` + modest `#B8328E` hairline | Walls/trims only (off combat floors) |
| `(1,1)` Cyan Strip | `#3CDFE7` / `#62F9FA` | `#14A8C4` / `#2AE8F8` | High albedo contrast for bloom-OFF |
| `(2,1)` Interactable | `#8E5BD8` | `#8E5BD8` (**UNCHANGED**) | Locked to CP pad, printer, gate seal |
| `(3,1)` Backdrop | `#5A332A` | `#1A1336` + `#8C2D78` rim + cyan slits | Distant skyline silhouettes only |
| Row 2 Filigree Bands | Gold on grey | Gold `#D6A44E` + cyan `#20C6DC` + modest `#B8328E` on dark `#181A30` | Wall/cornice trims only |

## Telegraph Readability Verification (White `#FFFFFF` + Red `#E0402F`)

| View | Floor Median | White vs Floor WCAG | Red vs Floor WCAG | Red vs Floor ΔE | Floor Magenta % |
|---|---|---|---|---|---|
| Pocket BEFORE | `#484A52` | 8.70 | 2.08 | 80.5 | 0.01% |
| **Pocket AFTER (High/Med Bloom)** | `#140F1A` | **18.72** | **5.47** | **96.7** | **0.13%** |
| **Pocket AFTER (Low Bloom OFF)** | `#130E19` | **18.73** | **4.48** | **89.5** | **0.13%** |
| Boss Gate BEFORE | `#64617B` | 5.88 | 1.40 | 80.6 | — (gate seal in ROI) |
| **Boss Gate AFTER** | `#1F1B32` | **16.52** | **4.95** | **96.4** | — (gate seal in ROI) |

## Previews & Lighting Preset
- `concept-art/world/2027-01-01/synthwave-retrofit/s1/previews/01_s1_pocket_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s1/previews/02_s1_gate_before_after.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s1/previews/03_s1_low_nobloom_fallback.png`
- `concept-art/world/2027-01-01/synthwave-retrofit/s1/s1_lighting_synthwave.json`
