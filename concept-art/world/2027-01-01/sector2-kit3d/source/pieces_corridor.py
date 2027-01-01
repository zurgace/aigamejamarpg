
# ==============================================================================
# 1. CORRIDOR PIECES (linear FF13-style runs). Pivot: top-centre walking surface Z=0
#    unless noted. Entry-pivot pieces extend along Blender -Y (= Unity +Z).
# ==============================================================================

def b_deck_tile(bm, uv, detail=True):
    deck(bm, uv, -1, 1, -1, 1)
    add_box(bm, uv, -0.75, 0.75, -0.75, 0.75, -0.02, 0.008, "hex")
    if detail:
        add_box(bm, uv, -0.82, 0.82, -0.82, -0.76, -0.02, 0.006, "gold")
        add_box(bm, uv, -0.82, 0.82, 0.76, 0.82, -0.02, 0.006, "gold")

def col_box_2x2(bm, uv):
    add_box(bm, None, -1, 1, -1, 1, -0.5, 0)

make_asset("s2_c1_deck_tile_2x2", (0, 0), b_deck_tile, lambda bm, uv: b_deck_tile(bm, uv, False), col_box_2x2,
           meta={"id": "C1", "cat": "tile", "dims": "2 x 2 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Filler hex deck tile (Foundry re-material of S1 C1)"})

def lane(bm, uv, L, rails=True, detail=True):
    h = L / 2
    deck(bm, uv, -2, 2, -h, h)
    add_box(bm, uv, -1.35, 1.35, -h, h, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -h, h, 0.0, detail)
    if detail:
        for i in range(int(L // 2)):
            ry = -h + 1.0 + 2.0 * i
            add_box(bm, uv, -1.95, 1.95, ry - 0.14, ry + 0.14, -0.62, -0.48, "steel_dk")
    if rails:
        add_railing(bm, uv, -1.88, -h, h, 0.0, detail)
        add_railing(bm, uv, 1.88, -h, h, 0.0, detail)

def lane_col(L, rails=True):
    def f(bm, uv):
        h = L / 2
        add_box(bm, None, -2, 2, -h, h, -0.5, 0)
        if rails:
            add_box(bm, None, -2.0, -1.75, -h, h, 0, 1.0)
            add_box(bm, None, 1.75, 2.0, -h, h, 0, 1.0)
    return f

make_asset("s2_a1_corridor_railed_4x8", (8, 0), lambda bm, uv: lane(bm, uv, 8, True, True),
           lambda bm, uv: lane(bm, uv, 8, True, False), lane_col(8),
           meta={"id": "A1", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Standard hallway straight (breathers, entry lane)"})
make_asset("s2_a6_corridor_short_4x4", (16, 0), lambda bm, uv: lane(bm, uv, 4, True, True),
           lambda bm, uv: lane(bm, uv, 4, True, False), lane_col(4),
           meta={"id": "A6", "cat": "tile", "dims": "4 x 4 x 0.5 m (+1 m rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Short hallway straight / filler"})
make_asset("s2_c2_lane_open_4x8", (24, 0), lambda bm, uv: lane(bm, uv, 8, False, True),
           lambda bm, uv: lane(bm, uv, 8, False, False), lane_col(8, False),
           meta={"id": "C2", "cat": "tile", "dims": "4 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Rail-free lane; combine for wide decks"})

# 90 degree turn, same convention as S1 A2: entry (0,0) heading -Y, exit (8,-8) heading +X
def b_turn(bm, uv, detail=True):
    segs = 4 if detail else 3
    r_in, r_out, cx, cy = 6.0, 10.0, 8.0, 0.0
    for i in range(segs):
        a0 = math.pi + (math.pi / 2) * (i / segs)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / segs)
        for (ra, rb, z0, z1, cell) in [(r_in, r_out, -0.5, -0.12, "under"), (r_in, r_out, -0.12, 0, "steel"),
                                      (r_in + 0.65, r_out - 0.65, -0.02, 0.008, "hex"),
                                      (r_in + 0.12, r_in + 0.28, -0.02, 0.012, "cyan"),
                                      (r_out - 0.28, r_out - 0.12, -0.02, 0.012, "cyan")]:
            quad = [(cx + ra * math.cos(a0), cy + ra * math.sin(a0)), (cx + rb * math.cos(a0), cy + rb * math.sin(a0)),
                    (cx + rb * math.cos(a1), cy + rb * math.sin(a1)), (cx + ra * math.cos(a1), cy + ra * math.sin(a1))]
            add_poly_slab(bm, uv, quad, z0, z1, cell)
        for (ra, rb) in ((r_in, r_in + 0.18), (r_out - 0.18, r_out)):
            quad = [(cx + ra * math.cos(a0), cy + ra * math.sin(a0)), (cx + rb * math.cos(a0), cy + rb * math.sin(a0)),
                    (cx + rb * math.cos(a1), cy + rb * math.sin(a1)), (cx + ra * math.cos(a1), cy + ra * math.sin(a1))]
            add_poly_slab(bm, uv, quad, 0.0, 0.92, "steel_dk")
            if detail:
                q2 = [(cx + (ra + 0.05) * math.cos(a0), cy + (ra + 0.05) * math.sin(a0)), (cx + (rb - 0.05) * math.cos(a0), cy + (rb - 0.05) * math.sin(a0)),
                      (cx + (rb - 0.05) * math.cos(a1), cy + (rb - 0.05) * math.sin(a1)), (cx + (ra + 0.05) * math.cos(a1), cy + (ra + 0.05) * math.sin(a1))]
                add_poly_slab(bm, uv, q2, 0.92, 1.0, "gold")

def b_turn_col(bm, uv):
    for i in range(4):
        a0 = math.pi + (math.pi / 2) * (i / 4)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / 4)
        outer = arc_pts(8.0, 0.0, 10.0, a0, a1, 1); inner = arc_pts(8.0, 0.0, 6.0, a0, a1, 1)
        add_poly_slab(bm, None, outer + list(reversed(inner)), -0.5, 0.0)
        for rr0, rr1 in ((6.0, 6.18), (9.82, 10.0)):
            o = arc_pts(8.0, 0.0, rr1, a0, a1, 1); n = arc_pts(8.0, 0.0, rr0, a0, a1, 1)
            add_poly_slab(bm, None, o + list(reversed(n)), 0.0, 1.0)

make_asset("s2_a2_corridor_turn90", (34, 4), b_turn, lambda bm, uv: b_turn(bm, uv, False), b_turn_col,
           meta={"id": "A2", "cat": "tile", "dims": "4 m wide, 8 m centre radius, 90 deg", "pivot": "Entry centre; exit at (+8,-8) Blender = (+8,+8) Unity", "budget": 700,
                 "role": "Optional hallway turn (v0.6.2 Sector 2 route is straight; kit completeness)"})

def b_arrival(bm, uv, detail=True):
    deck(bm, uv, -4, 4, -4, 4)
    add_box(bm, uv, -3.2, 3.2, -3.2, 3.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 4.0, -4, 4, 0.0, detail)
    add_railing(bm, uv, -3.88, -4, 4, 0, detail)
    add_railing(bm, uv, 3.88, -4, 4, 0, detail)

def b_arrival_col(bm, uv):
    add_box(bm, None, -4, 4, -4, 4, -0.5, 0)
    add_box(bm, None, -4, -3.75, -4, 4, 0, 1); add_box(bm, None, 3.75, 4, -4, 4, 0, 1)

make_asset("s2_deck_arrival_8x8", (48, 0), b_arrival, lambda bm, uv: b_arrival(bm, uv, False), b_arrival_col,
           meta={"id": "ARR", "cat": "tile", "dims": "8 x 8 x 0.5 m (+1 m side rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Entry arrival deck (CP0) and acrobatics teaching deck (CP-A1), both 8 x 8 in spec"})

def widen(bm, uv, detail=True):
    hw, L = 9.0, 8.0
    add_prism(bm, uv, [(-2, 0, -0.5), (2, 0, -0.5), (hw, -L, -0.5), (-hw, -L, -0.5)],
              [(-2, 0, 0), (2, 0, 0), (hw, -L, 0), (-hw, -L, 0)], "steel")
    add_poly_slab(bm, uv, [(-1.3, 0), (1.3, 0), (hw - 0.9, -L), (-(hw - 0.9), -L)], -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_poly_slab(bm, uv, [(s * 1.8, 0), (s * (hw - 0.2), -L), (s * (hw - 0.4), -L), (s * 1.6, 0)], -0.02, 0.012, "cyan")
        if detail:
            add_poly_slab(bm, uv, [(s * 1.45, 0), (s * (hw - 0.55), -L), (s * (hw - 0.63), -L), (s * 1.37, 0)], -0.02, 0.010, "gold")

def widen_col(bm, uv):
    add_prism(bm, None, [(-2, 0, -0.5), (2, 0, -0.5), (9, -8, -0.5), (-9, -8, -0.5)],
              [(-2, 0, 0), (2, 0, 0), (9, -8, 0), (-9, -8, 0)])

make_asset("s2_pocket_widen_4to18", (0, -12), widen, lambda bm, uv: widen(bm, uv, False), widen_col,
           meta={"id": "POCKET", "cat": "tile", "dims": "4 -> 18 m wide x 8 m long x 0.5 m", "pivot": "Narrow entry centre (0,0,0), widens along -Y", "budget": 700,
                 "role": "Hallway-to-mob-pocket flare into the 18 x 18 S1 squad deck"})

def narrow(bm, uv, detail=True):
    hw, L = 9.0, 8.0
    add_prism(bm, uv, [(-hw, 0, -0.5), (hw, 0, -0.5), (2, -L, -0.5), (-2, -L, -0.5)],
              [(-hw, 0, 0), (hw, 0, 0), (2, -L, 0), (-2, -L, 0)], "steel")
    add_poly_slab(bm, uv, [(-(hw - 0.9), 0), (hw - 0.9, 0), (1.3, -L), (-1.3, -L)], -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_poly_slab(bm, uv, [(s * (hw - 0.2), 0), (s * 1.8, -L), (s * 1.6, -L), (s * (hw - 0.4), 0)], -0.02, 0.012, "cyan")

def narrow_col(bm, uv):
    add_prism(bm, None, [(-9, 0, -0.5), (9, 0, -0.5), (2, -8, -0.5), (-2, -8, -0.5)],
              [(-9, 0, 0), (9, 0, 0), (2, -8, 0), (-2, -8, 0)])

make_asset("s2_pocket_narrow_18to4", (22, -12), narrow, lambda bm, uv: narrow(bm, uv, False), narrow_col,
           meta={"id": "POCKET_OUT", "cat": "tile", "dims": "18 -> 4 m wide x 8 m long x 0.5 m", "pivot": "Wide entry centre, narrows along -Y", "budget": 700,
                 "role": "Mob-pocket exit flare back to the 4 m hallway"})

def squad_deck(bm, uv, S, detail=True):
    h = S / 2
    deck(bm, uv, -h, h, -h, h)
    add_box(bm, uv, -h + 0.8, h - 0.8, -h + 0.8, h - 0.8, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * (h - 0.3) - 0.09, s * (h - 0.3) + 0.09, -h, h, -0.02, 0.012, "cyan")
        add_box(bm, uv, -h, h, s * (h - 0.3) - 0.09, s * (h - 0.3) + 0.09, -0.02, 0.012, "cyan")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, s * (h - 0.6) - 0.04, s * (h - 0.6) + 0.04, -h + 0.4, h - 0.4, -0.02, 0.010, "gold")
            add_box(bm, uv, -h + 0.4, h - 0.4, s * (h - 0.6) - 0.04, s * (h - 0.6) + 0.04, -0.02, 0.010, "gold")
        for i in range(1, int(S // 2)):
            p = -h + 2.0 * i
            add_box(bm, uv, p - 0.02, p + 0.02, -h + 0.8, h - 0.8, 0.008, 0.012, "steel_dk")
        for ry in (-h + 2, h - 2):
            add_box(bm, uv, -h + 0.1, h - 0.1, ry - 0.15, ry + 0.15, -0.66, -0.48, "steel_dk")

def squad_col(S):
    def f(bm, uv):
        h = S / 2
        add_box(bm, None, -h, h, -h, h, -0.5, 0)
    return f

make_asset("s2_squad_deck_18x18", (44, -16), lambda bm, uv: squad_deck(bm, uv, 18, True),
           lambda bm, uv: squad_deck(bm, uv, 18, False), squad_col(18),
           meta={"id": "S1DECK", "cat": "tile", "dims": "18 x 18 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "S1 squad deck (18 x 18, spec section 2)"})
make_asset("s2_squad_deck_20x20", (66, -16), lambda bm, uv: squad_deck(bm, uv, 20, True),
           lambda bm, uv: squad_deck(bm, uv, 20, False), squad_col(20),
           meta={"id": "S2DECK", "cat": "tile", "dims": "20 x 20 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "S2 squad deck (20 x 20, spec section 2)"})

def b_step(bm, uv, detail=True):
    add_box(bm, uv, -2, 2, -2, 2, -1.0, -0.12, "steel_dk")
    add_box(bm, uv, -2, 2, -2, 2, -0.12, 0.0, "steel")
    add_box(bm, uv, -1.6, 1.6, -1.6, 1.6, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.08, s * 1.85 + 0.08, -1.9, 1.9, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -2.02, 2.02, -2.02, 2.02, -0.30, -0.20, "gold")

make_asset("s2_step_block_4x4x1", (0, -26), b_step, lambda bm, uv: b_step(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -1.0, 0),
           meta={"id": "STEP", "cat": "tile", "dims": "4 x 4 x 1 m", "pivot": "Top-centre of the step top", "budget": 700,
                 "role": "Step / low block (1 m rise)"})

def b_ramp(bm, uv, detail=True):
    add_wedge_y(bm, uv, -1, 1, 0, -4, -0.3, 0.0, 1.0, "steel")
    if detail:
        for s in (-1, 1):
            bottom = [(s * 0.9 - 0.06, 0, 0.0), (s * 0.9 + 0.06, 0, 0.0), (s * 0.9 + 0.06, -4, 1.0), (s * 0.9 - 0.06, -4, 1.0)]
            add_prism(bm, uv, bottom, [(x, y, z + 0.012) for x, y, z in bottom], "cyan")

make_asset("s2_ramp_platform_2x4", (10, -26), b_ramp, lambda bm, uv: b_ramp(bm, uv, False),
           lambda bm, uv: add_wedge_y(bm, None, -1, 1, 0, -4, -0.3, 0.0, 1.0),
           meta={"id": "RAMP", "cat": "tile", "dims": "2 x 4 m, rise 1 m (14 deg)", "pivot": "Low-end centre; rises toward -Y", "budget": 700,
                 "role": "Ramp onto the arena side platforms (spec: 2 x 4 m, Y 0 to +1)"})

# ==============================================================================
# 2. G1 DOUBLE-JUMP GAP (spec 4.1): takeoff 4 x 12, gap 12 m, landing 4 x 8, dY = 0
# ==============================================================================

def b_takeoff(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -6, 6)
    add_box(bm, uv, -1.35, 1.35, -6, 6, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -5.4, 6, 0.0, detail)
    # clear readable take-off edge: pale lip band + cyan line across the lip
    add_box(bm, uv, -2.0, 2.0, -6.0, -5.4, -0.02, 0.02, "steel")
    add_box(bm, uv, -2.0, 2.0, -5.98, -5.80, 0.02, 0.035, "cyan")
    add_box(bm, uv, -2.0, 2.0, -6.0, -5.7, -0.9, -0.5, "steel_dk")
    add_railing(bm, uv, -1.88, -5.4, 6, 0, detail)
    add_railing(bm, uv, 1.88, -5.4, 6, 0, detail)

def b_takeoff_col(bm, uv):
    add_box(bm, None, -2, 2, -6, 6, -0.5, 0)
    add_box(bm, None, -2, -1.75, -5.4, 6, 0, 1); add_box(bm, None, 1.75, 2, -5.4, 6, 0, 1)

make_asset("s2_g1_takeoff_4x12", (20, -28), b_takeoff, lambda bm, uv: b_takeoff(bm, uv, False), b_takeoff_col,
           meta={"id": "G1T", "cat": "tile", "dims": "4 x 12 x 0.5 m (+1 m rails)", "pivot": "Top-centre; gap edge at Blender y=-6 (Unity z=+6)", "budget": 700,
                 "role": "G1 breather and take-off runway with CP-G1; clear cyan take-off lip"})

def b_landing(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -4, 4)
    add_box(bm, uv, -1.35, 1.35, -4, 3.4, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -4, 3.4, 0.0, detail)
    add_box(bm, uv, -2.0, 2.0, 3.4, 4.0, -0.02, 0.02, "steel")
    add_box(bm, uv, -2.0, 2.0, 3.80, 3.98, 0.02, 0.035, "cyan")
    add_box(bm, uv, -2.0, 2.0, 3.98, 4.0, -0.5, -0.1, "steel")
    add_railing(bm, uv, -1.88, -4, 3.4, 0, detail)
    add_railing(bm, uv, 1.88, -4, 3.4, 0, detail)

def b_landing_col(bm, uv):
    add_box(bm, None, -2, 2, -4, 4, -0.5, 0)
    add_box(bm, None, -2, -1.75, -4, 3.4, 0, 1); add_box(bm, None, 1.75, 2, -4, 3.4, 0, 1)

make_asset("s2_g1_landing_4x8", (30, -28), b_landing, lambda bm, uv: b_landing(bm, uv, False), b_landing_col,
           meta={"id": "G1L", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Top-centre; gap edge at Blender y=+4 (Unity z=-4)", "budget": 700,
                 "role": "G1 landing, 8 m long (full landing for double jump + air dash)"})

# ==============================================================================
# 3. TUNNEL HOP (optional legacy beat; not on the v0.6.2 route) + molten surfaces
# ==============================================================================

def b_hop(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.9 - 0.1, s * 1.9 + 0.1, -2, 2, -0.02, 0.10, "steel")
        add_box(bm, uv, -2, 2, s * 1.9 - 0.1, s * 1.9 + 0.1, -0.02, 0.10, "steel")
        add_box(bm, uv, s * 1.7 - 0.06, s * 1.7 + 0.06, -1.8, 1.8, 0.008, 0.02, "cyan")
    if detail:
        add_cyl(bm, uv, 0, 0, -2.2, -0.5, 0.45, 0.6, 8, "steel_dk")

make_asset("s2_tunnel_hop_platform_4x4", (40, -30), b_hop, lambda bm, uv: b_hop(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0.10),
           meta={"id": "HOP", "cat": "tile", "dims": "4 x 4 x 0.5 m (+0.1 m lips)", "pivot": "Top-centre", "budget": 700,
                 "role": "OPTIONAL tunnel-hop platform (legacy beat; not placed by the v0.6.2 spec)"})

def b_molten(bm, uv, detail=True):
    add_box(bm, uv, -4, 4, -4, 4, -0.3, 0.0, "molten")
    if detail:
        for (x, y, s) in ((-2.2, 1.4, 0.9), (1.6, -1.8, 1.2), (2.4, 2.2, 0.6), (-1.0, -2.6, 0.7)):
            pts = [(x + s * math.cos(k * math.pi / 3 + 0.3), y + s * 0.8 * math.sin(k * math.pi / 3 + 0.3)) for k in range(6)]
            add_poly_slab(bm, uv, pts, 0.0, 0.03, "under")

make_asset("s2_fd3_molten_surface_8x8", (50, -30), b_molten, lambda bm, uv: b_molten(bm, uv, False), None,
           meta={"id": "FD3", "cat": "tile", "dims": "8 x 8 x 0.3 m", "pivot": "Top-centre of molten surface", "budget": 700,
                 "role": "Molten surface tile placed BELOW decks (spec: decorative molten at Y=-10, no damage; no collision)"})

def b_tunnel_arch(bm, uv, detail=True):
    segs = 8 if detail else 5
    R_in, R_out = 6.0, 7.0
    for i in range(segs):
        a0 = math.pi * i / segs; a1 = math.pi * (i + 1) / segs
        quad = [(R_out * math.cos(a0), R_out * math.sin(a0)), (R_out * math.cos(a1), R_out * math.sin(a1)),
                (R_in * math.cos(a1), R_in * math.sin(a1)), (R_in * math.cos(a0), R_in * math.sin(a0))]
        add_prism(bm, uv, [(x, -2.0, z) for x, z in quad], [(x, 2.0, z) for x, z in quad], "steel_dk" if i % 2 else "steel")
    for s in (-1, 1):
        x0, x1 = sorted((s * 6.0, s * 7.0))
        add_box(bm, uv, x0, x1, -2, 2, -0.5, 0.0, "steel_dk")
    if detail:
        add_box(bm, uv, -0.6, 0.6, -2.0, 2.0, 5.9, 6.0, "molten")
        for s in (-1, 1):
            add_tube_y(bm, uv, s * 6.6, 1.2, -2.0, 2.0, 0.22, 6, "steel")

make_asset("s2_tunnel_arch_12x4", (62, -30), b_tunnel_arch, lambda bm, uv: b_tunnel_arch(bm, uv, False), None,
           meta={"id": "TUN", "cat": "prop", "dims": "14 m wide x 4 m long, inner radius 6 m", "pivot": "Floor centre", "budget": 1500,
                 "role": "OPTIONAL tunnel-hop arch ring (legacy beat; decorative, no collision)"})

# ==============================================================================
# 4. GRIND RAILS (optional; Target tier, not placed by the v0.6.2 spec)
# ==============================================================================

def b_grind(bm, uv, detail=True, drop=0.0):
    n = 4 if detail else 1
    for i in range(n):
        y0 = -4 + 8 * i / n; y1 = -4 + 8 * (i + 1) / n
        z0 = 1.0 - drop * (i / n); z1 = 1.0 - drop * ((i + 1) / n)
        add_prism(bm, uv, [(-0.09, y0, z0 - 0.16), (0.09, y0, z0 - 0.16), (0.09, y1, z1 - 0.16), (-0.09, y1, z1 - 0.16)],
                  [(-0.09, y0, z0), (0.09, y0, z0), (0.09, y1, z1), (-0.09, y1, z1)], "steel")
        add_prism(bm, uv, [(-0.04, y0, z0), (0.04, y0, z0), (0.04, y1, z1), (-0.04, y1, z1)],
                  [(-0.04, y0, z0 + 0.012), (0.04, y0, z0 + 0.012), (0.04, y1, z1 + 0.012), (-0.04, y1, z1 + 0.012)], "cyan")
    for k, y in enumerate((-3.0, 3.0)):
        zt = 1.0 - drop * ((y + 4) / 8) - 0.16
        add_box(bm, uv, -0.18, 0.18, y - 0.18, y + 0.18, min(-0.2, zt - 0.3), zt, "steel_dk")

make_asset("s2_b3_grind_rail_8m", (74, -30), b_grind, lambda bm, uv: b_grind(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -0.12, 0.12, -4, 4, 0.8, 1.0),
           meta={"id": "B3", "cat": "prop", "dims": "0.36 x 8 x 1.0 m (rail top)", "pivot": "Deck level centre under rail", "budget": 1500,
                 "role": "OPTIONAL grind rail, cyan strip (Target tier; spec places no rails)"})
make_asset("s2_fd4_grind_rail_descend_8m", (78, -30), lambda bm, uv: b_grind(bm, uv, True, 2.0),
           lambda bm, uv: b_grind(bm, uv, False, 2.0), None,
           meta={"id": "FD4", "cat": "prop", "dims": "8 m long, drops 2 m, rail top 1 m at start", "pivot": "Deck level centre at start", "budget": 1500,
                 "role": "OPTIONAL descending grind rail (Target tier; spec places no rails)"})

def b_rail_landing(bm, uv, detail=True):
    deck(bm, uv, -4, 4, -4, 4)
    add_box(bm, uv, -3.2, 3.2, -3.2, 3.2, -0.02, 0.008, "hex")
    add_box(bm, uv, -0.6, 0.6, -3.6, 3.6, -0.02, 0.012, "cyan")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, -3.6, 3.6, s * 3.6 - 0.04, s * 3.6 + 0.04, -0.02, 0.010, "gold")

make_asset("s2_fd5_rail_landing_8x8", (88, -30), b_rail_landing, lambda bm, uv: b_rail_landing(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -4, 4, -4, 4, -0.5, 0),
           meta={"id": "FD5", "cat": "tile", "dims": "8 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "OPTIONAL rail transfer landing (Target tier)"})
