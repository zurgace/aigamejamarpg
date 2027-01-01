
def b_banner(bm, uv, detail=True):
    add_box(bm, uv, -1.20, -1.00, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, 1.00, 1.20, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 4.75, 5.05, "gold", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 0.0, 0.35, "steel", mat_idx=0)
    add_box(bm, uv, -0.92, 0.92, -0.04, 0.04, 0.55, 4.65, "steel", mat_idx=1)
    if detail:
        add_box(bm, uv, -1.05, 1.05, -0.10, 0.10, 0.45, 0.55, "gold", mat_idx=0)

make_asset("s3_boss_banner_frame", (62, -60), b_banner, lambda bm, uv: b_banner(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -1.20, 1.20, -0.18, 0.18, 0.0, 5.0), materials=(mat, mat_swap),
           meta={"id": "BANNER", "cat": "prop", "dims": "2.4 x 0.36 x 5.0 m", "pivot": "Base-centre", "budget": 1500,
                 "role": "Swappable per-girl accent banner outside the arena rim (character-neutral arena dressing)"})

make_asset("s3_exit_bridge_4x8", (70, -60), lambda bm, uv: elane(bm, uv, 4, 8, True, True),
           lambda bm, uv: elane(bm, uv, 4, 8, True, False), elane_col(4, 8),
           meta={"id": "BRIDGE", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Entry centre, extends -Y", "budget": 700,
                 "role": "Exit bridge, route 398-406, heading 90 deg (spec 4.3)"})

def b_shaft(bm, uv, detail=True):
    # 8 x 8 drop shaft: rim deck with a square opening 6 x 6 (PROPOSED opening), cyan edge, shaft walls down 32 m to Y -80
    outer = 4.0; inner = 3.0
    for (x0, x1, y0, y1) in ((-outer, outer, -outer, -inner), (-outer, outer, inner, outer), (-outer, -inner, -inner, inner), (inner, outer, -inner, inner)):
        deck(bm, uv, x0, x1, y0, y1)
    for s in (-1, 1):
        add_box(bm, uv, s * inner - 0.12, s * inner + 0.12, -inner - 0.12, inner + 0.12, 0.0, 0.03, "cyan")
        add_box(bm, uv, -inner - 0.12, inner + 0.12, s * inner - 0.12, s * inner + 0.12, 0.0, 0.03, "cyan")
    # shaft walls from -0.5 down to -32
    t = 0.4
    add_box(bm, uv, -inner - t, -inner, -inner - t, inner + t, -32.0, -0.5, "under")
    add_box(bm, uv, inner, inner + t, -inner - t, inner + t, -32.0, -0.5, "under")
    add_box(bm, uv, -inner, inner, -inner - t, -inner, -32.0, -0.5, "under")
    add_box(bm, uv, -inner, inner, inner, inner + t, -32.0, -0.5, "under")
    if detail:
        for z in (-6, -12, -18, -24, -30):
            add_box(bm, uv, -inner - 0.02, -inner + 0.02, -inner, inner, z - 0.08, z + 0.08, "steel_dk")
            add_box(bm, uv, inner - 0.02, inner + 0.02, -inner, inner, z - 0.08, z + 0.08, "steel_dk")

def b_shaft_col(bm, uv):
    outer = 4.0; inner = 3.0
    for (x0, x1, y0, y1) in ((-outer, outer, -outer, -inner), (-outer, outer, inner, outer), (-outer, -inner, -inner, inner), (inner, outer, -inner, inner)):
        add_box(bm, None, x0, x1, y0, y1, -0.5, 0.0)

make_asset("s3_drop_shaft_8x8", (80, -60), b_shaft, lambda bm, uv: b_shaft(bm, uv, False), b_shaft_col,
           meta={"id": "SHAFT", "cat": "tile", "dims": "8 x 8 m rim, 6 x 6 m opening (PROPOSED), shaft walls 32 m down", "pivot": "Top-centre of rim", "budget": 700,
                 "role": "Post-boss drop shaft, route 426-434; 32 m controlled drop Y -48 to -80 (spec 9, PROPOSED depth)"})

# ==============================================================================
# 12. SPIRE AND BACKDROPS (decorative)
# ==============================================================================
def b_spire(bm, uv, r_top, r_bot, detail=True):
    segs = 12 if detail else 8
    add_cyl(bm, uv, 0, 0, -16.0, 0.0, r_bot, r_top, segs, "under")
    add_cyl(bm, uv, 0, 0, -0.6, 0.0, r_top + 0.15, r_top + 0.15, segs, "steel_dk")
    add_cyl(bm, uv, 0, 0, -16.0, -15.4, r_bot + 0.15, r_bot + 0.15, segs, "steel_dk")
    if detail:
        for k in range(4):
            a = k * math.pi / 2
            # vertical cyan seam approximated by thin boxes on axis-aligned sides
        for (sx, sy) in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            rr = (r_top + r_bot) / 2
            add_box(bm, uv, sx * rr - 0.08 + (0 if sx else -0.0), sx * rr + 0.08, sy * rr - 0.08, sy * rr + 0.08, -15.4, -0.6, "cyan")

make_asset("s3_cr1_spire_segment_t1", (0, -70), lambda bm, uv: b_spire(bm, uv, 9.0, 8.3, True), lambda bm, uv: b_spire(bm, uv, 9.0, 8.3, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 8.3, 9.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 9.0 to 8.3 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 1 (radius 9 m, spec 3); decorative"})
make_asset("s3_cr1_spire_segment_t2", (24, -70), lambda bm, uv: b_spire(bm, uv, 7.0, 6.3, True), lambda bm, uv: b_spire(bm, uv, 7.0, 6.3, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 6.3, 7.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 7.0 to 6.3 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 2 (radius 7 m); decorative"})
make_asset("s3_cr1_spire_segment_t3", (44, -70), lambda bm, uv: b_spire(bm, uv, 5.0, 4.0, True), lambda bm, uv: b_spire(bm, uv, 5.0, 4.0, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 4.0, 5.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 5.0 to 4.0 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 3 to the tip (radius 5 m); decorative"})

def b_bg_underside(bm, uv):
    # underside of the megastructure the spire hangs from: slab above the anchor
    add_cyl(bm, uv, 0, 0, 0.0, 3.0, 40.0, 38.0, 16, "under")
    add_cyl(bm, uv, 0, 0, -0.4, 0.0, 40.0, 40.0, 16, "steel_dk")

make_asset("s3_bg_underside_slab", (64, -70), b_bg_underside, None, None,
           meta={"id": "BG1", "cat": "backdrop", "dims": "radius 40 m, 3 m thick", "pivot": "Bottom-centre", "budget": 400,
                 "role": "Megastructure underside slab above the Crown Anchor (backdrop)"})

def b_bg_fins(bm, uv):
    for k in range(6):
        a = k * math.pi / 3
        c, s = math.cos(a), math.sin(a)
        r0, r1 = 12.0, 30.0
        w = 0.6
        pts = [(r0 * c - w * s, r0 * s + w * c), (r1 * c - w * s, r1 * s + w * c), (r1 * c + w * s, r1 * s - w * c), (r0 * c + w * s, r0 * s - w * c)]
        add_poly_slab(bm, uv, pts, -10.0, 0.0, "under")

make_asset("s3_bg_support_fins", (80, -70), b_bg_fins, None, None,
           meta={"id": "BG2", "cat": "backdrop", "dims": "radius 30 m, 10 m tall", "pivot": "Top-centre", "budget": 400,
                 "role": "Radial support fins under the underside slab (backdrop, PROPOSED)"})

(SRC / "kit_meta.json").write_text(json.dumps(
    [{"name": n, "slot": list(s), **m} for (n, s, m) in ASSET_INFO], indent=2))
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
print(f"Built {len(ASSET_INFO)} modular kit pieces -> {BLEND_OUT}")
