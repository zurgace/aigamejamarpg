# Sector 3 Crown Spire kit — spec gaps, PROPOSED items and wiring fixes

## Source
- `docs/design/sector3-greybox-spec.md`, `zurgace/aigamejamarpg`, branch `claude-mode`.
- Spec commit: **`132d539bc1f83eedb5a12a66ced1a05a4191097e`** (GDD v0.6.4, 2027-01-01 12:48 ET).
- Spec blob: **`d8654467ff5fba5204bc868e732ed19a124c6bbc`**, fetched through the GitHub connector.
- Cross-checked with `docs/GDD.md` v0.6.5 Sector 3 and `docs/design/boss-sector3-astra.md`.
- Spec §15 overrides §§2–4 for the traversal gates in both MVP and Target. Section 15 is itself marked PROPOSED in the spec; the kit follows it.

The assembled route in `source/render_previews_s3.py` is a preview of the spec layout, not a finished Unity scene. Nothing has been imported into or play-tested in Unity.

## Differences from earlier material
- The earlier blockout (`../blockout/`) already had the hanging spire, three 16 m tiers and a 48 m arena beside the spire. The spec keeps that arrangement. The kit follows the later §15 gates rather than the blockout's original lifts and jumps.
- The v2/v3 concept art described the Titan arena at the tip of the inverted spire. In the spec the arena is beside the spire at (23.81, −48, 77), about 80.6 m horizontally from its axis, reached along the level tip route. The kit follows the spec.
- The spec summary says the hero rides the 12 m transfer lift down "from the Crown Anchor". §4.1 puts the lift at Y +12 → 0 and the Crown Anchor at Y 0; the lift arrives from Sector 2's post-boss printer. The kit uses §4.1. This lift is separate from the 48 m descent.
- §1 says lanes are 4 m wide and straight rectangular modules meet at flush 4 m joints, while the §4.2 modules have headings that change by about 12–37° at the joints.

## Spec gaps and conflicts
1. **S3-C is straight, but the older route curves.** §15 asks for straight gate modules. In the preview, the S3-C walls and divider extend from route 238 (−19.22, −42, −14.37) at heading 138.4°, where the straight 22 m point is (−4.61, −42, −30.82). The landing is placed on the older curved route, 2 m into the former route 258–264 segment, at about (−0.21, −46, −23.78). That landing is **8.26 m** from the end of the straight wall run. The preview gap is 21.22 m in a straight line, toward heading 116.3°, instead of 22 m. A straight 26 m run from route 238 through the 4 m landing would end **11.63 m** from the fixed S3 start at route 264 (3.78, −46, −23.70). The spec does not give new coordinates for this replacement.
2. **S3-A also crosses the old joints.** The takeoff (route 0–6) and hard floor (route 6–14, Y −8) continue straight from route 0 at heading 347°. The remaining landing, route 14–18, uses the old route 12–18 line. The hard floor's end and that landing's start are **1.90 m** apart.
3. **Angular joints elsewhere.** The original §4.2 centreline endpoints meet within about 0.02 m, but the headings turn, so the 4 m edges overlap on one side and open on the other. §2 requires straight 4 m gaps; some downward jumps also turn between takeoff and landing. Measured jump distances remain close to nominal (3.99, 7.98 and 12.02 m).
4. **Crown Anchor connector.** §4.1 describes one 4 × 12 m connector "from the spire axis out to route 0". Route 0 is 24 m from the axis. The anchor deck extends only 6 m from its centre to the middle of each side, so a 12 m connector starting there still falls short of route 0.
5. **Bypass connections.** §6 gives a 4 m outer bypass and 3 m connecting wedges but no exact offsets. The built `s3_bypass_wedge_4x3` is a rectangular 4 × 3 m slab despite its name. In the preview both wedges extend the bypass lengthwise, so they do not bridge diagonally back to the main lane.
6. **S3-D access.** The spec puts the optional dive platform at Y −38 beside S3, which is at Y −46. It does not say how the player reaches Y −38, 8 m above S3 and higher than the start of the preceding S3-C gate (Y −42). The preview stacks the dive platform directly above the 4 × 4 m cache platform and adds no access. The 4 m return jump to S3 is specified, but its exact position is not.
7. **S3-E offset.** Only the height is fixed: 5 m above C2, at Y −27. The horizontal offset is not given.
8. **O3 and the choice between O3 and S3-E.** §15 says move O3's access to C2 or to the route 128–132 landing, keeping its 4 m access jump, unless O3 is used as S3-E. The preview does not place a separate O3.
9. **S3-F distance.** A single wall run covers at most 13.6 m (8.5 m/s × 1.6 s). The 16 m level gap is 2.4 m longer. Double jump + air dash reaches 13.92 m. Crossing therefore needs a wall jump or another wall run. §16 does not give wall lengths or say whether the wall-run timer resets.
10. **Run-up distances.** §2 asks for at least 6 m of flat deck before and after each gap, or an 8 m ramp before the first jump. The §15 S3-B landing is only 4 m long (route 128–132, immediately followed by a ramp), and the S3-C landing is 4 m (route 260–264, followed by S3). The kit keeps the §15 lengths.
11. **Counts and superseded hierarchy.** §2 still lists three 4 m jumps and three 8 m jumps; after §15, two of each remain on the main route, plus the optional 4 m jumps. §13 still names `Lifts_L1..L3`, although §15 removes L1.
12. **Unspecified heights and details.** Wall and divider heights, CR8 width and height, backdrop placement, banner colours per character and combat-pad and barricade positions are not fixed.

## PROPOSED items
These are kit decisions where the spec leaves details open, in addition to values the spec itself marks PROPOSED.
- Kit breakdown into 50 pieces, pivots, trim, atlas palette details and per-piece budgets.
- Second 4 × 12 m connector between the spire axis and route 0. The anchor gate stands midway along the connector, 12 m from the axis. Alternative: start a single extended 18 m connector at the edge of the anchor deck.
- Transfer lift corner posts, 3 m tall.
- Energy-ring bypass centred 8 m to the outer side of each ring deck, touching the ring deck's edge; wedge placement as above.
- S3-C wall heights from 2 m below to 8 m above the takeoff; divider from 6 m below to 12 m above; wall thickness 0.5 m.
- S3-D preview positions: both platforms 15 m to the right of S3's centreline, 4 m along S3.
- S3-E preview position: centre 7 m to the right of C2, leaving a 3 m horizontal gap between the 4 m C2 lane and the 4 m cache platform.
- O4 preview position at the far end of the R2 bypass, 12 m to the outer side and 12 m along the ring deck.
- S3-F preview: one 16 m wall along the +Z side of the gap to the right of C3 and one 16 m return wall along the −Z side. Keep S3-F out of MVP, as §16 proposes.
- CR8 Titan Core housing width 8 m and height 12.6 m; drop shaft 6 × 6 m opening within the 8 × 8 m rim. The shaft's 32 m depth to Y −80 is PROPOSED by the spec.
- Spire taper within each tier, underside slab and support fins; banners outside the arena.

## Wiring fixes for Unity
1. **Replace the prototype scene.** The current `Sector3_Approach` is a short flat prototype. Build `Sector3_CrownSpire` from the spec with §15 applied, and keep the main route identical in MVP and Target. Do not copy the preview transforms for S3-A and S3-C until their joints are resolved.
2. **Resolve S3-C layout (PROPOSED).** Pick either (a) a straight wall run whose start and end are reconnected with adjusted neighbouring segments, or (b) author the gate along a new straight line and shift the approach. If the walls are rotated to point from route 238 toward the preview landing, the heading is 116.3° and the distance is only 21.22 m, so that alone does not preserve the 22 m gap. Keep the gate straight, 22 m long, with a 4 m drop, and preserve Y −48 at the tip. Do not add intermediate platforms.
3. **Resolve S3-A and the other joints.** Align the S3-A takeoff, hard floor and route 14–18 landing, then connect the landing to R1 at route 18. Add flush collider transitions at angled joints and remove side rails or collider lips that block the openings. Keep S3-B clear of walls on both sides.
4. **Lifts.** Remove L1 from `Lifts_L1..L3`, and remove the former MVP acrobatics bypass. Wire only L2 (route 106–110) and L3 (route 204–208): 8 m drops in 2.0 s, carry player, one way. Wire the transfer lift from Sector 2 at Y +12 to the Crown Anchor at Y 0, 4 m/s. Cut or provide an opening in the Crown Anchor deck if the arriving transfer lift needs to sit flush; the two meshes overlap at the axis in the preview arrival position.
5. **Connector.** Choose the connector arrangement and connect it fully to route 0. Put the 6 × 6 m anchor gate at the chosen exit.
6. **S3-A and S3-D triggers.** Mark both cliffs as dive edges. Walking off starts the dive; Jump before impact self-catches. Keep the post-boss drop shaft as a separate controlled drop with no self-catch and no fall damage.
7. **Wall runs.** Place `s3_s3c_wall_left_10m` with Unity X scale −1, or bake a mirrored prefab, and check collider winding. Inner faces are at local X ±2. Enable wall runs only on the marked inner faces. Disable ledge grabbing on the divider and on all gate side walls.
8. **Optional branches.** Supply access to S3-D and offset its cache platform so the dive lands on it rather than starting directly above it; keep S3-D clear of O4's R2 bypass access. Decide whether O3 is separate or becomes S3-E. Enable S3-F in Target only (PROPOSED) and test its 16 m crossing in both directions before approving it.
9. **Energy rings.** Add runtime `EnergyRing` only to R1 (route 18–30, Y −8) and R2 (route 214–226, Y −40), with IDs `S3_R1` and `S3_R2`. Use red #E0402F only for the runtime warning. Keep the green #35A853 bypasses and replace or supplement the rectangular wedges with diagonal connectors. Open the outer rails of the ring decks where the bypass connects. No sweeping beams, tilting platforms, hazard consoles or Titan-arena rings.
10. **Squads.** Wire S1–S3 triggers, barriers and spawn layouts; place the +1 m combat pad and B5 barricades (neither is placed in the route preview). Add invisible collision to 4 m above the 1 m squad-deck perimeter barriers. Reuse the 20 × 20 m deck for S4 at (23.81, −48, 3.00) and disable S4 enemies and barriers in both builds.
11. **Checkpoints and printers.** Wire CP0, C1–C3 and CP1–CP3. Boss retries always start at CP2 in the last 4 m of K2. CP1's trigger is at local Z 2; the preview pad for CP1 is at the respawn point, local Z 4.
12. **Printer orientation.** `s3_printer_4x4` faces its own +X. The spec requires the printer to face room-local +X. The preview rotates the pre-boss printer by −90°, which turns its front toward +Z; use yaw **0**. Use yaw **90** for the post-boss printer in the room turned to heading 90°; the preview uses 0 there. Interaction radius is 2 m around room-local (−1, 0, 8). No scrap cache in K1.
13. **Arena.** Join two `s3_arena_floor_half_48m` at (23.81, −48, 77), one rotated 180°. Set player start (0, 0, −18), boss start (0, 0, 0), growth marker (0, 0, 12), lock-on 52 m. Add invisible perimeter collision up to 8 m. The preview omits two 30° CR7 segments at both the entry and the exit, leaving 60° openings (about 24 m chords) around 6 m doors. Close the extra space with invisible collision or additional perimeter barriers, leaving only the 6 m openings. Check that CR7 at the back rim does not hide CR8; CR8 sits behind CR7 at local Z 24–28. Wire C23 and open CR10 after the boss is defeated. Keep banners outside the rim.
14. **Fall volumes and end of sector.** Add fall volumes at tier 1 Y −28, tier 2 Y −44, tier 3 and tip Y −60. Limit each volume to its own tier so tier 1's volume at −28 does not catch players on lower tiers if the volumes overlap in X/Z; exclude lifts while riding and the arena. Make the drop shaft's opening clear, exclude it from the tier 3 fall volume, and wire fade, braking and landing at Y −80.
15. **Materials.** Create and remap URP materials for `M_S3_KitAtlas`, `M_S3_BypassGreen` and `M_S3_GirlAccent_Swappable`. Bind the atlas albedo and emission maps. Pack metallic (R) and smoothness (A, inverted roughness) into a metallic/smoothness texture as Sector 2 does; the kit supplies separate metallic and roughness maps. Decide whether a shader reads vertex colour `Color` for AO.
16. **Import, LODs and lighting.** Import at scale 1. Configure LOD Groups for the 48 playable pieces. Convert `_COL` meshes to non-convex MeshColliders and remove or disable their renderers. Mark static geometry for baked lighting and use UV2; lifts move, so do not bake them as static. Keep the two backdrop pieces non-colliding and make sure the underside and spire do not enter the arena's 30 m open headroom.
17. **Legacy piece.** `s3_lane_4x16` represents the old tier 2 lane at route 116–132, which S3-B replaces in both builds. Do not place it on the main route.

## Previews
All 15 preview images are readable. Previews 02–06 were rendered within the full spiral, and other tiers partly obscure some of those checks; 06b shows S3-C from above as a straight reconstruction. Use `gap_check.json` for the numeric values.


## Telegraph-safe material pass (2027-01-01, PROPOSED palette adjustment)

White #FFFFFF and red #E0402F are reserved for gameplay telegraphs. This pass supersedes the earlier pale-steel and bright-cyan atlas colours. All hex values below are sRGB.

- **Audit:** albedo contained pale steel up to #D6DAE0, and the default banner material was #DDDFE3 with gold emission. Cyan albedo and emission reached #62F9FA, rendered with the shared atlas emission strength of 2.4. The three Blender materials also had a default viewport colour of #E7E7E7.
- **Red:** none found in the albedo or emission textures, either before or after this pass. The only warm albedo colours are the existing gold trim.
- **Vertex colours:** all 98 render meshes use the greyscale `Color` attribute as an ambient-occlusion multiplier, ranging from #AFAFAF to #FFFFFF in sRGB. White means unoccluded; it is not a surface colour, and the current materials do not connect this attribute to the shader. These values were left unchanged. Colliders have no vertex colours.

| Element | Before | After |
|---|---|---|
| Main atlas panels (cell 0,0) | pale steel #B0B5BC | matte ivory #9E9A90 |
| Panel seams | #7C8086 | #706C64 |
| Panel rivets | #C8CBD0 | #A8A49A |
| Panel edge highlight | #D6DAE0 | #ACA89E |
| Cyan route albedo, outer / centre | #3CDFE7 / #62F9FA | #2E9FAA / #35909C |
| Cyan route emission, outer / centre | #3CDFE7 / #62F9FA | #0C4C54 / #105860 |
| Banner default `M_S3_GirlAccent_Swappable` | #DDDFE3 | matte jade #4B7A69 |
| Banner emission | #E6D1A2 at strength 0.4 | #000000 at strength 0 |

The ivory panels and default banner are non-metallic, have roughness 0.88 and no emission, matching the Sector 4 limits. Ivory atlas pixels are at or below RGB (172, 168, 158). Blender viewport colours now show ivory #9E9A90 for the atlas, jade #4B7A69 for the banner and green #35A853 for the bypass; the bypass shader colour itself is unchanged.

The dark steel, hex floor panels and midnight-blue surfaces retain their albedo colours, but their reflections previously produced bright white patches under the preview lighting. They now use roughness 0.88. Metallic values changed from 180/255 to 24/255 for dark steel, from 90/255 to 0 for hex panels, and from 120/255 to 24/255 for midnight-blue surfaces.

Gold trim, lift blue #2878D0 and purple #8E5BD8 are unchanged to retain the Crown Spire identity. Purple remains only on `s3_checkpoint_pad_2x2`, `s3_printer_4x4` and `s3_c23_boss_gate_6x6`. The shared atlas emission strength remains 2.4 so those retained signals keep their existing glow; the cyan emission texture itself was reduced. Runtime swaps of the banner material should also use dark or saturated colours and avoid white and red.

Geometry, object and material names, UVs, material assignments, triangle counts and vertex colours are unchanged.

**Re-export completed:** all 50 FBX and 50 GLB files were re-exported from the updated Blender source with the kit export pipeline. The FBX round-trip check passed 50/50. Names, pivots, bounds and triangle counts are unchanged: 13,568 LOD0, 5,124 LOD1 and 1,350 collider triangles. All 50 FBX and all 50 GLB files were checked for the updated atlas, and both formats of `s3_boss_banner_frame` contain the matte jade #4B7A69 banner with no emission. The restaged FBX files replace the previous versions. Unity materials that were created separately should still bind the updated external atlas and repack metallic/smoothness if needed.

Comparisons: `previews/15_material_before_after_01_squad_deck.png`, `previews/15_material_before_after_02_boss_approach.png` and `previews/15_material_before_after_03_arena.png`. Each includes white and red test telegraphs that exist only in the preview. The script is `source/render_material_comparison_s3.py`. Earlier previews 01–14 still show the previous materials. Not imported or play-tested in Unity.
