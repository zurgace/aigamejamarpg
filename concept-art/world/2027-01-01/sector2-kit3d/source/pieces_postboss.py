
# ==============================================================================
# 7. POST-BOSS ACROBATICS TEACHING ROUTE (spec section 6) and optional cache (4.3)
# ==============================================================================

def b_divider(bm, uv, detail=True):
    # half-width divider: 2 m wide (X 0..2), 0.5 m thick (Y), from -6 to +12 = 18 m tall
    add_box(bm, uv, 0.0, 2.0, -0.25, 0.25, -6.0, 12.0, "steel_dk")
    add_box(bm, uv, 0.0, 2.0, -0.28, 0.28, -6.0, -5.4, "steel")
    add_box(bm, uv, 0.0, 2.0, -0.28, 0.28, 11.4, 12.0, "steel")
    if detail:
        add_box(bm, uv, 0.1, 1.9, -0.29, -0.25, 0.6, 0.8, "gold")
        add_box(bm, uv, 0.1, 1.9, 0.25, 0.29, 0.6, 0.8, "gold")
        add_box(bm, uv, 0.2, 1.8, -0.28, -0.25, -4.0, 10.0, "hex")

make_asset("s2_g2_divider_2m", (60, -70), b_divider, lambda bm, uv: b_divider(bm, uv, False),
           lambda bm, uv: add_box(bm, None, 0.0, 2.0, -0.25, 0.25, -6.0, 12.0),
           meta={"id": "DIV", "cat": "prop", "dims": "2 x 0.5 m, Y -6 to +12", "pivot": "Route centre line at deck level; blocks X 0..+2", "budget": 1500,
                 "role": "G2 divider (2 per gap: d=+2 right half, d=+10 left half mirrored)"})

def b_g2_landing(bm, uv, detail=True):
    deck(bm, uv, -3, 3, -4, 4)
    add_box(bm, uv, -2.2, 2.2, -3.2, 3.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 3.0, -4, 3.4, 0.0, detail)
    add_box(bm, uv, -3.0, 3.0, 3.4, 4.0, -0.02, 0.02, "steel")
    add_box(bm, uv, -3.0, 3.0, 3.80, 3.98, 0.02, 0.035, "cyan")

make_asset("s2_g2_landing_6x8", (66, -70), b_g2_landing, lambda bm, uv: b_g2_landing(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -4, 4, -0.5, 0),
           meta={"id": "G2L", "cat": "tile", "dims": "6 x 8 x 0.5 m", "pivot": "Top-centre; gap edge at Blender y=+4", "budget": 700,
                 "role": "G2 landing with CP-A2"})

def b_g3_edge(bm, uv, detail=True):
    # cliff-dive lip: 6 x 2 m deck at Y 0, dive edge at -Y end; pivot top-centre
    deck(bm, uv, -3, 3, -1, 1)
    add_box(bm, uv, -3.0, 3.0, -1.0, -0.4, -0.02, 0.02, "steel")
    add_box(bm, uv, -3.0, 3.0, -0.98, -0.80, 0.02, 0.035, "cyan")
    if detail:
        for x in (-2.0, 0.0, 2.0):
            add_poly_slab(bm, uv, [(x - 0.4, -0.7), (x + 0.4, -0.7), (x, -0.2)], 0.02, 0.03, "steel")

make_asset("s2_g3_dive_edge_6x2", (76, -70), b_g3_edge, lambda bm, uv: b_g3_edge(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -1, 1, -0.5, 0),
           meta={"id": "G3E", "cat": "tile", "dims": "6 x 2 x 0.5 m", "pivot": "Top-centre; dive edge at Blender y=-1", "budget": 700,
                 "role": "Marked cliff-dive edge lip for G3 (walk off to dive)"})

def b_hard_floor(bm, uv, detail=True):
    # G3 lower hard-landing floor 6 x 8, placed at Y -8
    deck(bm, uv, -3, 3, -4, 4)
    add_box(bm, uv, -2.4, 2.4, -3.4, 3.4, -0.02, 0.008, "hex")
    if detail:
        for i in range(4):
            y = -3 + 2 * i
            add_box(bm, uv, -2.8, 2.8, y - 0.03, y + 0.03, 0.008, 0.012, "steel_dk")
        for s in (-1, 1):
            add_box(bm, uv, s * 2.8 - 0.06, s * 2.8 + 0.06, -3.8, 3.8, -0.02, 0.012, "gold")

make_asset("s2_g3_hard_floor_6x8", (84, -70), b_hard_floor, lambda bm, uv: b_hard_floor(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -4, 4, -0.5, 0),
           meta={"id": "G3F", "cat": "tile", "dims": "6 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "G3 marked hard-landing floor, placed 8 m below the dive edge"})

def b_exit_deck(bm, uv, detail=True):
    deck(bm, uv, -3, 3, -3, 3)
    add_box(bm, uv, -2.2, 2.2, -2.2, 2.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 3.0, -3, 3, 0.0, detail)
    add_railing_x(bm, uv, 2.88, -3, 3, 0, detail)

make_asset("s2_exit_deck_6x6", (92, -70), b_exit_deck, lambda bm, uv: b_exit_deck(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -3, 3, -0.5, 0),
           meta={"id": "EXIT", "cat": "tile", "dims": "6 x 6 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Lower exit deck (CP4) before the Sector 3 portal"})

def b_portal(bm, uv, detail=True):
    # 4 x 4 m doorway frame in the end wall; portal surface uses moving-platform blue? Keep neutral frame; portal VFX is runtime.
    for s in (-1, 1):
        x0, x1 = sorted((s * 2.0, s * 2.6))
        add_box(bm, uv, x0, x1, -0.4, 0.4, 0.0, 4.6, "steel")
    add_box(bm, uv, -2.6, 2.6, -0.4, 0.4, 4.0, 4.6, "steel")
    if detail:
        add_box(bm, uv, -2.7, 2.7, -0.45, 0.45, 4.6, 4.8, "gold")
        for s in (-1, 1):
            x0, x1 = sorted((s * 2.0, s * 2.1))
            add_box(bm, uv, x0, x1, -0.42, 0.42, 0.0, 4.0, "cyan")

make_asset("s2_exit_portal_frame_4x4", (100, -70), b_portal, lambda bm, uv: b_portal(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -2.6, -2.0, -0.4, 0.4, 0, 4.6), add_box(bm, None, 2.0, 2.6, -0.4, 0.4, 0, 4.6), add_box(bm, None, -2.6, 2.6, -0.4, 0.4, 4.0, 4.6)],
           meta={"id": "PORTAL", "cat": "prop", "dims": "5.2 x 0.8 x 4.8 m frame, 4 x 4 m opening", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "Sector 3 portal frame at the end wall (portal surface is a runtime blue #2878D0 VFX, not modelled)"})

def b_cache_platform(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.08, s * 1.85 + 0.08, -1.9, 1.9, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -0.6, 0.6, -0.6, 0.6, 0.0, 0.12, "gold")

make_asset("s2_cache_platform_4x4", (108, -70), b_cache_platform, lambda bm, uv: b_cache_platform(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0),
           meta={"id": "O1", "cat": "tile", "dims": "4 x 4 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "O1 staging platform (Y 0) and cache platform (Y +5), spec 4.3"})

def b_preview_ledge(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2, thick=0.6)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    if detail:
        add_box(bm, uv, -2.02, 2.02, -2.02, 2.02, -0.45, -0.35, "gold")
        add_box(bm, uv, -1.0, 1.0, 1.7, 1.9, -0.02, 0.012, "cyan")

make_asset("s2_preview_ledge_4x4", (116, -70), b_preview_ledge, lambda bm, uv: b_preview_ledge(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.6, 0),
           meta={"id": "P1", "cat": "tile", "dims": "4 x 4 x 0.6 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Unreachable wall-run preview ledges P1/P2 at Y +8 (spec 4.2), with a wall panel between"})

# ==============================================================================
# 8. BACKDROPS (cheap silhouettes, no collision)
# ==============================================================================

def b_bg_stack(bm, uv):
    add_cyl(bm, uv, 0, 0, 0, 6, 5.0, 4.4, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 6, 18, 4.4, 3.2, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 18, 24, 3.2, 2.6, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 24, 25, 2.9, 2.9, 8, "under")
    add_box(bm, uv, -1.6, 1.6, -5.1, -4.6, 1.0, 4.2, "molten")
    add_cyl(bm, uv, 0, 0, 11.5, 12.1, 4.0, 4.0, 8, "under")

make_asset("s2_bg_foundry_stack_24m", (0, -90), b_bg_stack, None, None,
           meta={"id": "BG1", "cat": "backdrop", "dims": "10 m base, 25 m tall", "pivot": "Base-centre", "budget": 400,
                 "role": "Foundry stack silhouette with amber furnace mouth (FD1 reduced)"})

def b_bg_cluster(bm, uv):
    for (x, y, h, r) in ((0, 0, 30, 5), (12, 4, 22, 4), (-11, 6, 26, 4.5), (5, -10, 18, 3.5), (-6, -9, 20, 3.5)):
        add_cyl(bm, uv, x, y, 0, h * 0.3, r, r * 0.85, 6, "steel_dk")
        add_cyl(bm, uv, x, y, h * 0.3, h, r * 0.85, r * 0.55, 6, "steel_dk")
        add_box(bm, uv, x - 1.2, x + 1.2, y - r - 0.3, y - r + 0.1, 1.0, 3.6, "molten")
    add_box(bm, uv, -18, 18, -12, 10, -3.0, 0.0, "under")

make_asset("s2_bg_stack_cluster", (30, -90), b_bg_cluster, None, None,
           meta={"id": "BG2", "cat": "backdrop", "dims": "~36 x 22 x 30 m", "pivot": "Base-centre", "budget": 400,
                 "role": "Grouped foundry stacks silhouette (SK2)"})

def b_smoke(bm, uv):
    # crossed vertical cards, placeholder for steam/smoke plumes
    for k in range(3):
        a = k * math.pi / 3
        c, s = math.cos(a), math.sin(a)
        w = 5.0
        x0, y0 = -w * c + k * 1.5, -w * s
        x1, y1 = w * c + k * 1.5, w * s
        add_quad_card(bm, uv, [(x0, y0, 0), (x1, y1, 0), (x1 * 1.0 + 1.0, y1, 22), (x0 + 1.0, y0, 22)], "steel_dk", mat_idx=0)

make_asset("s2_bg_smoke_cards", (60, -90), b_smoke, None, None, materials=(mat_smoke,),
           meta={"id": "BG3", "cat": "backdrop", "dims": "~12 x 10 x 22 m cards", "pivot": "Base-centre", "budget": 400,
                 "role": "Placeholder smoke/steam cards (alpha material, no collision)"})

def b_bg_fragments(bm, uv):
    for (x, y, z, sx, sy, sz) in ((0, 0, 0, 14, 10, 6), (18, 6, -4, 9, 7, 5), (-16, 4, -6, 11, 8, 4), (6, -12, -9, 8, 6, 4)):
        add_box(bm, uv, x - sx / 2, x + sx / 2, y - sy / 2, y + sy / 2, z - sz, z, "under")
        add_box(bm, uv, x - sx / 2 + 1, x + sx / 2 - 1, y - sy / 2 + 1, y + sy / 2 - 1, z, z + 1.5, "steel_dk")

make_asset("s2_bg_lower_fragments", (80, -90), b_bg_fragments, None, None,
           meta={"id": "BG4", "cat": "backdrop", "dims": "~45 x 30 x 12 m", "pivot": "Cluster top-centre", "budget": 400,
                 "role": "Floating lower fragments below the foundry level (SK2)"})

(SRC / "kit_meta.json").write_text(json.dumps(
    [{"name": n, "slot": list(s), **m} for (n, s, m) in ASSET_INFO], indent=2))
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
print(f"Built {len(ASSET_INFO)} modular kit pieces -> {BLEND_OUT}")
