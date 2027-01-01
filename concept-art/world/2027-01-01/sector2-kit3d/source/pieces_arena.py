
# ==============================================================================
# 5. FOUNDRY ARENA (spec section 5): 28 m diameter, modular. Arena-local Blender
#    coords: centre (0,0), entry at +Y (Unity -Z, 180 deg), exit at -Y (Unity +Z).
#    Angles in spec increase clockwise from +Z toward +X; Blender angle a_b = 90deg + a_spec.
# ==============================================================================
ARENA_R = 14.0

def b_floor_half(bm, uv, detail=True):
    # half disc, x >= 0, flat side on x = 0 (two halves make the 28 m floor)
    segs = 16 if detail else 10
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.5, -0.12, segs, "under")
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.12, 0.0, segs, "steel")
    # hex floor inside, neutral
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R - 1.2, -math.pi / 2, math.pi / 2, 0.0, 0.006, segs, "hex")
    if detail:
        # radial panel seams every 15 deg, low contrast
        for k in range(-5, 6):
            a = k * math.radians(15)
            if abs(a) > math.pi / 2 - 0.01:
                continue
            c, s = math.cos(a), math.sin(a)
            w = 0.025
            quad = [(2.0 * c - w * s, 2.0 * s + w * c), ((ARENA_R - 1.3) * c - w * s, (ARENA_R - 1.3) * s + w * c),
                    ((ARENA_R - 1.3) * c + w * s, (ARENA_R - 1.3) * s - w * c), (2.0 * c + w * s, 2.0 * s - w * c)]
            add_poly_slab(bm, uv, quad, 0.006, 0.010, "steel_dk")
        # centre ring r = 2 m (gold, subtle)
        add_sector_slab(bm, uv, 0, 0, 1.9, 2.0, -math.pi / 2, math.pi / 2, 0.006, 0.011, segs, "gold")

def b_floor_half_col(bm, uv):
    add_sector_slab(bm, None, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.5, 0.0, 16)

make_asset("s2_arena_floor_half_28m", (0, -50), b_floor_half, lambda bm, uv: b_floor_half(bm, uv, False), b_floor_half_col,
           meta={"id": "FD6", "cat": "arena", "dims": "half disc, radius 14 m, 0.5 m thick", "pivot": "Arena centre", "budget": 2500,
                 "role": "Foundry arena floor half (2x = 28 m diameter); neutral charcoal/hex"})

def b_curb(bm, uv, detail=True):
    # 30 deg curb segment outside the floor edge: r 14.0..14.8, centred on +X, neutral pale-steel top, charcoal body, thin gold inlay
    a0, a1 = -math.radians(15), math.radians(15)
    segs = 3 if detail else 2
    add_sector_slab(bm, uv, 0, 0, ARENA_R, ARENA_R + 0.8, a0, a1, -0.5, 0.30, segs, "steel_dk")
    add_sector_slab(bm, uv, 0, 0, ARENA_R, ARENA_R + 0.8, a0, a1, 0.30, 0.36, segs, "steel")
    if detail:
        add_sector_slab(bm, uv, 0, 0, ARENA_R + 0.34, ARENA_R + 0.46, a0, a1, 0.36, 0.372, segs, "gold")

def b_curb_col(bm, uv):
    add_sector_slab(bm, None, 0, 0, ARENA_R, ARENA_R + 0.8, -math.radians(15), math.radians(15), -0.5, 0.36, 3)

make_asset("s2_arena_curb_30deg", (20, -50), b_curb, lambda bm, uv: b_curb(bm, uv, False), b_curb_col,
           meta={"id": "CURB", "cat": "arena", "dims": "30 deg arc, r 14.0-14.8 m, 0.36 m high", "pivot": "Arena centre; segment centred on +X", "budget": 2500,
                 "role": "Neutral physical boundary curb (gold/charcoal per GDD 8.6, pale steel top; never orange). Leave gaps at entry/exit."})

def b_wall_panel(bm, uv, detail=True):
    # 8 m long (Y) x 6 m high x 0.5 m thick, cyan wall-run markings on the inner face (-X)
    add_box(bm, uv, -0.25, 0.25, -4.0, 4.0, 0.0, 6.0, "hex")
    add_box(bm, uv, -0.28, 0.28, -4.0, 4.0, 0.0, 0.45, "steel")
    add_box(bm, uv, -0.28, 0.28, -4.0, 4.0, 5.55, 6.0, "steel")
    add_box(bm, uv, -0.28, 0.28, -4.0, -3.65, 0.45, 5.55, "steel")
    add_box(bm, uv, -0.28, 0.28, 3.65, 4.0, 0.45, 5.55, "steel")
    for cz in (1.6, 3.0, 4.4):
        add_box(bm, uv, -0.29, 0.29, -3.7, 3.7, cz - 0.12, cz + 0.12, "cyan")
    if detail:
        add_box(bm, uv, -0.30, 0.30, -3.7, 3.7, 0.45, 0.56, "gold")
        add_box(bm, uv, -0.30, 0.30, -3.7, 3.7, 5.44, 5.55, "gold")
        for py in (-1.33, 1.33):
            add_box(bm, uv, -0.27, 0.27, py - 0.08, py + 0.08, 0.45, 5.55, "steel_dk")

make_asset("s2_arena_wall_panel_8x6", (30, -50), b_wall_panel, lambda bm, uv: b_wall_panel(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -0.25, 0.25, -4.0, 4.0, 0.0, 6.0),
           meta={"id": "B2", "cat": "arena", "dims": "0.5 x 8 x 6 m", "pivot": "Base-centre; inner (marked) face -X", "budget": 2500,
                 "role": "Marked perimeter wall panel (4 per arena at 30/150/210/330 deg) and G2 wall-run walls"})

def b_apron(bm, uv, detail=True):
    # flush floor apron between circle and a tangent wall: chord 8 m, max depth 0.57 m. Flat side faces -X (toward centre).
    depth = ARENA_R - math.sqrt(ARENA_R ** 2 - 16.0)
    pts = [(0, -4), (0, 4)]
    segs = 6
    for i in range(segs + 1):
        y = 4 - 8 * i / segs
        pts.append((ARENA_R - math.sqrt(ARENA_R ** 2 - y * y), y))
    add_poly_slab(bm, uv, pts, -0.5, 0.0, "steel")
    if detail:
        add_box(bm, uv, depth - 0.12, depth - 0.02, -3.8, 3.8, 0.0, 0.01, "gold")

make_asset("s2_arena_wall_apron", (40, -50), b_apron, lambda bm, uv: b_apron(bm, uv, False),
           lambda bm, uv: add_box(bm, None, 0.0, 0.58, -4.0, 4.0, -0.5, 0.0),
           meta={"id": "APRON", "cat": "arena", "dims": "8 m chord x 0.57 m max depth, flush", "pivot": "Chord midpoint at circle edge; extends +X", "budget": 2500,
                 "role": "Flush floor apron between the circular floor and each tangent wall panel (spec: max 0.57 m deep)"})

def b_platform(bm, uv, detail=True):
    add_box(bm, uv, -2, 2, -2, 2, 0.0, 0.86, "steel_dk")
    add_box(bm, uv, -2, 2, -2, 2, 0.86, 1.0, "steel")
    add_box(bm, uv, -1.6, 1.6, -1.6, 1.6, 0.98, 1.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.07, s * 1.85 + 0.07, -1.9, 1.9, 0.98, 1.02, "cyan")
        add_box(bm, uv, -1.9, 1.9, s * 1.85 - 0.07, s * 1.85 + 0.07, 0.98, 1.02, "cyan")
    if detail:
        add_box(bm, uv, -2.02, 2.02, -2.02, 2.02, 0.70, 0.80, "gold")

make_asset("s2_arena_platform_4x4x1", (48, -50), b_platform, lambda bm, uv: b_platform(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, 0.0, 1.0),
           meta={"id": "PLAT", "cat": "arena", "dims": "4 x 4 x 1 m", "pivot": "Base-centre (floor level)", "budget": 2500,
                 "role": "Low acrobatics side platform (2 per arena at 55/235 deg, radius 11 m)"})

def b_vent(bm, uv, detail=True):
    # flush 4 x 4 grate socket, idle = dark black-hex housing, NO red (red only appears as runtime telegraph decal)
    add_box(bm, uv, -2, 2, -2, 2, -0.06, 0.004, "steel_dk")
    add_box(bm, uv, -1.8, 1.8, -1.8, 1.8, 0.004, 0.012, "hex")
    if detail:
        for i in range(-3, 4):
            add_box(bm, uv, -1.7, 1.7, i * 0.45 - 0.05, i * 0.45 + 0.05, 0.012, 0.03, "steel_dk")
        for s in (-1, 1):
            add_box(bm, uv, s * 1.9 - 0.08, s * 1.9 + 0.08, -2, 2, 0.004, 0.02, "steel")
            add_box(bm, uv, -2, 2, s * 1.9 - 0.08, s * 1.9 + 0.08, 0.004, 0.02, "steel")

make_asset("s2_fd2_vent_socket_4x4", (56, -50), b_vent, lambda bm, uv: b_vent(bm, uv, False), None,
           meta={"id": "FD2", "cat": "arena", "dims": "4 x 4 m flush grate", "pivot": "Floor-centre", "budget": 2500,
                 "role": "Steam-vent socket at (+/-10, 0, 0); idle dark hex, no red; damage trigger separate in Unity"})

def b_connector(bm, uv, detail=True):
    # 6 m wide x 2 m long connector, pivot entry centre, extends -Y
    deck(bm, uv, -3, 3, -2, 0)
    lane_strips(bm, uv, 3.0, -2, 0, 0.0, detail)

make_asset("s2_arena_connector_6x2", (64, -50), b_connector, lambda bm, uv: b_connector(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -2, 0, -0.5, 0),
           meta={"id": "CONN", "cat": "arena", "dims": "6 x 2 x 0.5 m", "pivot": "Entry centre, extends -Y", "budget": 2500,
                 "role": "Arena entry and exit connector (6 x 2 m, spec section 2)"})

def b_furnace_wall(bm, uv, detail=True):
    # background furnace wall segment, 8 m wide, 12 m tall, furnace mouth with muted amber glow; outside walkable area
    add_box(bm, uv, -4, 4, -0.6, 0.6, 0.0, 12.0, "steel_dk")
    add_box(bm, uv, -3.4, 3.4, -0.66, -0.6, 1.0, 10.5, "hex")
    # furnace mouth (arched opening) recessed, amber glow
    add_box(bm, uv, -1.6, 1.6, -0.70, -0.62, 0.6, 3.6, "molten")
    add_box(bm, uv, -2.0, 2.0, -0.9, -0.6, 3.6, 4.0, "steel")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.8 - 0.2, s * 1.8 + 0.2, -0.9, -0.6, 0.4, 3.8, "steel")
    if detail:
        for gz in (5.2, 7.4, 9.6):
            add_box(bm, uv, -3.6, 3.6, -0.72, -0.64, gz - 0.08, gz + 0.08, "gold")
        for s in (-1, 1):
            add_box(bm, uv, s * 3.8 - 0.2, s * 3.8 + 0.2, -0.8, 0.8, 0.0, 12.0, "steel")
        add_box(bm, uv, -4.1, 4.1, -0.8, 0.8, 11.6, 12.0, "gold")

make_asset("s2_fd7_furnace_wall_8x12", (72, -50), b_furnace_wall, lambda bm, uv: b_furnace_wall(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -4, 4, -0.6, 0.6, 0.0, 12.0),
           meta={"id": "FD7", "cat": "arena", "dims": "8 x 1.2 x 12 m", "pivot": "Base-centre; furnace face -Y", "budget": 2500,
                 "role": "Background furnace wall segment ringing the arena (outside the floor, no damage)"})

def b_banner(bm, uv, detail=True):
    add_box(bm, uv, -1.20, -1.00, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, 1.00, 1.20, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 4.75, 5.05, "gold", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 0.0, 0.35, "steel", mat_idx=0)
    add_box(bm, uv, -0.92, 0.92, -0.04, 0.04, 0.55, 4.65, "steel", mat_idx=1)
    if detail:
        add_box(bm, uv, -1.05, 1.05, -0.10, 0.10, 0.45, 0.55, "gold", mat_idx=0)

make_asset("s2_boss_banner_frame", (82, -50), b_banner, lambda bm, uv: b_banner(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -1.20, 1.20, -0.18, 0.18, 0.0, 5.0), materials=(mat, mat_swap),
           meta={"id": "BANNER", "cat": "prop", "dims": "2.4 x 0.36 x 5.0 m", "pivot": "Base-centre", "budget": 1500,
                 "role": "Swappable per-girl accent banner (character-neutral arena dressing)"})

# ==============================================================================
# 6. PRINTER CHECKPOINT, K2, BOSS GATE (Foundry re-material of the S1 K1 set)
# ==============================================================================

def b_k1(bm, uv, detail=True):
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, -0.50, 0.00, "steel")
    add_box(bm, uv, -6.5, 6.5, -15.5, -0.5, -0.02, 0.008, "hex")
    add_box(bm, uv, -2.0, -1.85, -16.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.85, 2.0, -16.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, 8.0, 8.5, "under")
    add_box(bm, uv, -7.5, -7.0, -16.5, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, 7.0, 7.5, -16.5, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, -7.0, -2.0, 0.0, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, 2.0, 7.0, 0.0, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0, "steel_dk")
    add_box(bm, uv, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0, "steel")
    add_box(bm, uv, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0, "steel")
    add_box(bm, uv, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0, "steel_dk")
    if detail:
        for ry in (-2.0, -6.0, -10.0, -14.0):
            add_box(bm, uv, -7.0, -6.6, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, 6.6, 7.0, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, -7.0, 7.0, ry - 0.25, ry + 0.25, 7.4, 8.0, "steel_dk")
        add_box(bm, uv, -7.02, -6.92, -16.0, 0.0, 3.6, 3.85, "gold")
        add_box(bm, uv, 6.92, 7.02, -16.0, 0.0, 3.6, 3.85, "gold")
        # hex wall panels between ribs
        for ry in (-4.0, -8.0, -12.0):
            add_box(bm, uv, -7.02, -6.98, ry - 1.4, ry + 1.4, 0.8, 3.3, "hex")
            add_box(bm, uv, 6.98, 7.02, ry - 1.4, ry + 1.4, 0.8, 3.3, "hex")
        add_box(bm, uv, -2.15, -1.98, -0.05, 0.55, 0.0, 4.15, "steel_dk")
        add_box(bm, uv, 1.98, 2.15, -0.05, 0.55, 0.0, 4.15, "steel_dk")
        add_box(bm, uv, -2.15, 2.15, -0.05, 0.55, 4.0, 4.2, "gold")
        add_box(bm, uv, -3.15, 3.15, -16.55, -15.95, 6.0, 6.22, "gold")

def b_k1_col(bm, uv):
    add_box(bm, None, -7.5, 7.5, -16.5, 0.5, -0.5, 0.0)
    add_box(bm, None, -7.5, 7.5, -16.5, 0.5, 8.0, 8.5)
    add_box(bm, None, -7.5, -7.0, -16.5, 0.5, 0.0, 8.0)
    add_box(bm, None, 7.0, 7.5, -16.5, 0.5, 0.0, 8.0)
    add_box(bm, None, -7.0, -2.0, 0.0, 0.5, 0.0, 8.0)
    add_box(bm, None, 2.0, 7.0, 0.0, 0.5, 0.0, 8.0)
    add_box(bm, None, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0)
    add_box(bm, None, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, None, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, None, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0)

make_asset("s2_k1_printer_room_14x16", (0, -70), b_k1, lambda bm, uv: b_k1(bm, uv, False), b_k1_col,
           meta={"id": "K1", "cat": "room", "dims": "14 x 16 m interior (15 x 17 m shell), 8 m ceiling", "pivot": "Entry floor centre (0,0,0), extends -Y", "budget": 2500,
                 "role": "Printer checkpoint room, Foundry palette (pre-boss CP1 and post-boss CP3)"})

def b_printer(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 0.0, 0.50, "hex")
    add_box(bm, uv, -1.85, 1.85, -1.85, 1.85, 0.50, 0.70, "steel")
    for sx in (-1.65, 1.65):
        for sy in (-1.65, 1.65):
            add_box(bm, uv, sx - 0.25, sx + 0.25, sy - 0.25, sy + 0.25, 0.50, 5.40, "steel_dk")
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 5.20, 6.00, "steel")
    add_box(bm, uv, -2.05, 2.05, -2.05, 2.05, 5.30, 5.46, "gold")
    sg = 12 if detail else 6
    add_cyl(bm, uv, -0.1, 0.0, 0.70, 1.15, 1.25, 1.15, sg, "steel")
    add_cyl(bm, uv, -0.1, 0.0, 1.15, 4.65, 0.92, 0.92, sg, "cyan")
    add_cyl(bm, uv, -0.1, 0.0, 4.65, 5.20, 1.15, 1.25, sg, "steel")
    add_box(bm, uv, -1.95, -1.15, -1.10, 1.10, 0.70, 5.20, "under")
    add_box(bm, uv, 1.35, 1.98, -0.65, 0.65, 0.50, 1.45, "steel_dk")
    add_box(bm, uv, 1.92, 2.02, -0.52, 0.52, 1.05, 1.42, "purple")
    if detail:
        add_box(bm, uv, -1.35, 1.35, -1.35, -1.10, 3.0, 3.35, "gold")
        add_box(bm, uv, -1.35, 1.35, 1.10, 1.35, 3.0, 3.35, "gold")
        for sy in (-1.45, 1.45):
            add_cyl(bm, uv, -1.1, sy, 0.7, 4.5, 0.28, 0.28, 8, "steel")
        add_box(bm, uv, 1.92, 2.04, -0.80, 0.80, 0.0, 0.08, "purple")

make_asset("s2_c20_printer_4x4", (20, -70), b_printer, lambda bm, uv: b_printer(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2.0, 2.0, -2.0, 2.0, 0.0, 6.0),
           meta={"id": "C20", "cat": "prop", "dims": "4 x 4 x 6 m (faces +X)", "pivot": "Bottom-centre", "budget": 1500,
                 "role": "3D printer, Foundry palette; purple only on the interactable console"})

def b_cp(bm, uv, detail=True):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 0.06, "steel_dk")
    add_box(bm, uv, -0.82, 0.82, -0.82, 0.82, 0.06, 0.09, "purple")
    add_box(bm, uv, -0.58, 0.58, -0.58, 0.58, 0.08, 0.10, "hex")
    if detail:
        for sx in (-0.90, 0.90):
            for sy in (-0.90, 0.90):
                add_box(bm, uv, sx - 0.12, sx + 0.12, sy - 0.12, sy + 0.12, 0.04, 0.11, "gold")
        add_cyl(bm, uv, 0, 0, 0.09, 0.12, 0.30, 0.25, 8, "purple")

make_asset("s2_c21_checkpoint_pad_2x2", (28, -70), b_cp, lambda bm, uv: b_cp(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -1.0, 1.0, -1.0, 1.0, 0.0, 0.10),
           meta={"id": "C21", "cat": "prop", "dims": "2 x 2 x 0.12 m", "pivot": "Bottom-centre", "budget": 1500,
                 "role": "Purple interactable checkpoint pad"})

def b_k2(bm, uv, detail=True):
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, -0.50, 0.00, "steel")
    add_box(bm, uv, -2.5, 2.5, -10.0, 0.0, -0.02, 0.008, "hex")
    add_box(bm, uv, -2.85, -2.65, -10.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 2.65, 2.85, -10.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, -3.5, -3.0, -10.0, 0.0, 0.0, 6.0, "steel")
    add_box(bm, uv, 3.0, 3.5, -10.0, 0.0, 0.0, 6.0, "steel")
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, 6.0, 6.5, "under")
    if detail:
        for ry in (-1.0, -5.0, -9.0):
            add_box(bm, uv, -3.0, -2.72, ry - 0.22, ry + 0.22, 0.0, 6.0, "steel_dk")
            add_box(bm, uv, 2.72, 3.0, ry - 0.22, ry + 0.22, 0.0, 6.0, "steel_dk")
            add_box(bm, uv, -3.0, 3.0, ry - 0.22, ry + 0.22, 5.55, 6.0, "steel_dk")
        add_box(bm, uv, -3.02, -2.92, -10.0, 0.0, 2.8, 3.0, "gold")
        add_box(bm, uv, 2.92, 3.02, -10.0, 0.0, 2.8, 3.0, "gold")

def b_k2_col(bm, uv):
    add_box(bm, None, -3.5, 3.5, -10.0, 0.0, -0.5, 0.0)
    add_box(bm, None, -3.5, -3.0, -10.0, 0.0, 0.0, 6.0)
    add_box(bm, None, 3.0, 3.5, -10.0, 0.0, 0.0, 6.0)
    add_box(bm, None, -3.5, 3.5, -10.0, 0.0, 6.0, 6.5)

make_asset("s2_c24_k2_corridor_6x10", (36, -70), b_k2, lambda bm, uv: b_k2(bm, uv, False), b_k2_col,
           meta={"id": "C24", "cat": "room", "dims": "6 x 10 m clear (7 x 10 x 6.5 m shell)", "pivot": "Entry floor centre, extends -Y", "budget": 2500,
                 "role": "K2 approach (6 m) + boss vestibule (last 4 m, CP2)"})

def b_gate(bm, uv, detail=True):
    for sgn in (-1, 1):
        x0, x1 = (3.0, 5.0) if sgn > 0 else (-5.0, -3.0)
        add_box(bm, uv, x0, x1, -1.0, 1.0, 0.0, 8.0, "steel")
        ix0, ix1 = (2.92, 3.05) if sgn > 0 else (-3.05, -2.92)
        add_box(bm, uv, ix0, ix1, -0.75, 0.75, 0.0, 6.0, "hex")
        if detail:
            bx0, bx1 = (3.4, 4.6) if sgn > 0 else (-4.6, -3.4)
            add_box(bm, uv, bx0, bx1, -1.25, 1.25, 0.0, 2.2, "steel_dk")
            add_box(bm, uv, bx0, bx1, -1.18, 1.18, 2.2, 6.8, "steel_dk")
            for gz in (1.2, 3.5, 5.8, 7.6):
                add_box(bm, uv, x0 - 0.06, x1 + 0.06, -1.08, 1.08, gz - 0.12, gz + 0.12, "gold")
    add_box(bm, uv, -5.2, 5.2, -1.15, 1.15, 6.0, 8.0, "steel")
    add_box(bm, uv, -3.4, 3.4, -1.22, 1.22, 6.1, 6.45, "gold")
    if detail:
        add_box(bm, uv, -3.6, 3.6, -0.95, 0.95, 8.0, 8.75, "steel_dk")
        add_box(bm, uv, -2.2, 2.2, -1.02, 1.02, 8.35, 8.58, "gold")
    add_box(bm, uv, -3.2, 3.2, -1.0, 1.0, -0.15, 0.02, "hex")
    add_box(bm, uv, -2.96, 2.96, -0.10, 0.10, 0.04, 5.96, "purple")
    if detail:
        for sz in (1.95, 4.05):
            add_box(bm, uv, -3.0, 3.0, -0.18, 0.18, sz - 0.08, sz + 0.08, "steel_dk")
        add_box(bm, uv, -0.12, 0.12, -0.18, 0.18, 0.04, 5.96, "steel_dk")

def b_gate_col(bm, uv):
    add_box(bm, None, -5.0, -3.0, -1.0, 1.0, 0.0, 8.0)
    add_box(bm, None, 3.0, 5.0, -1.0, 1.0, 0.0, 8.0)
    add_box(bm, None, -5.0, 5.0, -1.0, 1.0, 6.0, 8.0)

make_asset("s2_c23_boss_gate_6x6", (48, -70), b_gate, lambda bm, uv: b_gate(bm, uv, False), b_gate_col,
           meta={"id": "C23", "cat": "prop", "dims": "10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "Character-neutral boss gate with purple seal (separate seal object in Unity)"})
