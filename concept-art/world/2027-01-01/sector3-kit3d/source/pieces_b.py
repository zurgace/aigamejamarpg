
# ==============================================================================
# 7. S3-B DOUBLE-JUMP GAP (spec 15): deck 110-116, 12 m level gap 116-128, deck 128-132
# ==============================================================================
def b_b_takeoff(bm, uv, detail=True):
    elane(bm, uv, 4, 6, False, detail)
    lip(bm, uv, 2.0, -5.8)
    if detail:
        chevrons(bm, uv, -5.4, -1, 2)

make_asset("s3_s3b_takeoff_4x6", (0, -40), b_b_takeoff, lambda bm, uv: b_b_takeoff(bm, uv, False), elane_col(4, 6, False),
           meta={"id": "S3-B", "cat": "tile", "dims": "4 x 6 x 0.5 m", "pivot": "Entry centre (route 110), extends -Y; gap edge at route 116", "budget": 700,
                 "role": "S3-B deck 110-116 at Y -24, take-off edge for the 12 m level gap (spec 15)"})

def b_b_landing(bm, uv, detail=True):
    elane(bm, uv, 4, 4, True, detail)
    lip(bm, uv, 2.0, -0.2)

make_asset("s3_s3b_landing_4x4", (10, -40), b_b_landing, lambda bm, uv: b_b_landing(bm, uv, False), elane_col(4, 4),
           meta={"id": "S3-B", "cat": "tile", "dims": "4 x 4 x 0.5 m (+1 m rails)", "pivot": "Entry centre (landing edge, route 128), extends -Y", "budget": 700,
                 "role": "S3-B landing deck 128-132 at Y -24 (spec 15)"})

# ==============================================================================
# 8. S3-C WALL RUN / WALL JUMP GATE (spec 15), route 238-264
# ==============================================================================
def wallrun_wall(bm, uv, L, detail=True):
    # marked wall-run wall, L long, Y -2..+8 relative to the take-off deck (PROPOSED, as Sector 2 G2), 0.5 m thick.
    # pivot at the start, inner face at local x = 0, body extends +X, length extends -Y.
    add_box(bm, uv, 0.0, 0.5, -L, 0.0, -2.0, 8.0, "hex")
    add_box(bm, uv, -0.03, 0.53, -L, 0.0, -2.0, -1.6, "steel")
    add_box(bm, uv, -0.03, 0.53, -L, 0.0, 7.6, 8.0, "steel")
    for cz in (1.0, 3.0, 5.0):
        add_box(bm, uv, -0.04, 0.54, -(L - 0.3), -0.3, cz - 0.12, cz + 0.12, "cyan")
    if detail:
        add_box(bm, uv, -0.05, 0.55, -(L - 0.3), -0.3, -1.6, -1.48, "gold")
        for i in range(1, int(L // 4) + 1):
            d = 4.0 * i
            if d < L - 0.5:
                add_box(bm, uv, -0.02, 0.52, -d - 0.08, -d + 0.08, -1.6, 7.6, "steel_dk")

def wallrun_col(L):
    def f(bm, uv):
        add_box(bm, None, 0.0, 0.5, -L, 0.0, -2.0, 8.0)
    return f

make_asset("s3_s3c_wall_left_10m", (20, -40), lambda bm, uv: wallrun_wall(bm, uv, 10, True), lambda bm, uv: wallrun_wall(bm, uv, 10, False), wallrun_col(10),
           meta={"id": "S3-C", "cat": "prop", "dims": "10 m long x 10 m tall (Y -2 to +8, PROPOSED) x 0.5 m", "pivot": "Start (route 239), inner face x=0, extends -Y and +X; mirror X for the left side", "budget": 1500,
                 "role": "S3-C first marked wall on the left, beside route 239-249 (spec 15)"})
make_asset("s3_s3c_wall_right_15m", (26, -40), lambda bm, uv: wallrun_wall(bm, uv, 15, True), lambda bm, uv: wallrun_wall(bm, uv, 15, False), wallrun_col(15),
           meta={"id": "S3-C", "cat": "prop", "dims": "15 m long x 10 m tall (Y -2 to +8, PROPOSED) x 0.5 m", "pivot": "Start (route 245), inner face x=0, extends -Y and +X", "budget": 1500,
                 "role": "S3-C opposing right marked wall, 4 m across, beside route 245-260 (spec 15)"})

def b_c_divider(bm, uv, detail=True):
    # left-half divider, 2 m wide (X -2..0), 0.5 m thick, Y -6..+12 (PROPOSED, as Sector 2 G2)
    add_box(bm, uv, -2.0, 0.0, -0.25, 0.25, -6.0, 12.0, "steel_dk")
    add_box(bm, uv, -2.0, 0.0, -0.28, 0.28, -6.0, -5.4, "steel")
    add_box(bm, uv, -2.0, 0.0, -0.28, 0.28, 11.4, 12.0, "steel")
    if detail:
        add_box(bm, uv, -1.9, -0.1, -0.29, -0.25, 0.6, 0.8, "gold")
        add_box(bm, uv, -1.9, -0.1, 0.25, 0.29, 0.6, 0.8, "gold")
        add_box(bm, uv, -1.8, -0.2, -0.28, -0.25, -4.0, 10.0, "hex")

make_asset("s3_s3c_divider_left_2m", (32, -40), b_c_divider, lambda bm, uv: b_c_divider(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2.0, 0.0, -0.25, 0.25, -6.0, 12.0),
           meta={"id": "S3-C", "cat": "prop", "dims": "2 x 0.5 m, Y -6 to +12 (PROPOSED)", "pivot": "Route centre line at take-off level; blocks X -2..0", "budget": 1500,
                 "role": "S3-C divider at route 249 covering the left half (spec 15)"})

def b_c_takeoff(bm, uv, detail=True):
    # ramp 230-238 descends 2 m to Y -42 and ends at the gap; add cyan lip at far end
    b_ramp(bm, uv, detail)
    add_box(bm, uv, -1.9, 1.9, -7.95, -7.75, -2.0, -1.97, "cyan")

make_asset("s3_s3c_takeoff_ramp_4x8", (40, -40), b_c_takeoff, lambda bm, uv: b_c_takeoff(bm, uv, False),
           lambda bm, uv: add_wedge_y(bm, None, -2, 2, 0.0, -8.0, -2.5, 0.0, -2.0),
           meta={"id": "S3-C", "cat": "tile", "dims": "4 x 8 m, drop 2 m", "pivot": "Entry (high) centre (route 230), descends toward -Y; gap starts at route 238", "budget": 700,
                 "role": "Tier 3 ramp 230-238 ending at the S3-C gap start, Y -42 (spec 4.2, 15)"})

def b_c_landing(bm, uv, detail=True):
    elane(bm, uv, 4, 4, True, detail)
    lip(bm, uv, 2.0, -0.2)

make_asset("s3_s3c_landing_4x4", (50, -40), b_c_landing, lambda bm, uv: b_c_landing(bm, uv, False), elane_col(4, 4),
           meta={"id": "S3-C", "cat": "tile", "dims": "4 x 4 x 0.5 m (+1 m rails)", "pivot": "Entry centre (landing edge, route 260), extends -Y", "budget": 700,
                 "role": "S3-C landing deck 260-264 at Y -46 (spec 15)"})

# ==============================================================================
# 9. OPTIONAL BRANCHES: S3-D dive, S3-E / O3 caches, S3-F wall-run cache, O4
# ==============================================================================
def b_cache(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.08, s * 1.85 + 0.08, -1.9, 1.9, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -0.6, 0.6, -0.6, 0.6, 0.0, 0.12, "gold")
        add_box(bm, uv, -0.35, 0.35, -0.35, 0.35, 0.12, 0.7, "gold")

make_asset("s3_cache_platform_4x4", (60, -40), b_cache, lambda bm, uv: b_cache(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0),
           meta={"id": "CACHE", "cat": "tile", "dims": "4 x 4 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Optional cache platform: S3-D landing (Y -46), S3-E (Y -27), S3-F (Target), O3, O4; gold cache marker"})

def b_d_side(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    lip(bm, uv, 2.0, -1.8)
    if detail:
        chevrons(bm, uv, -1.5, -1, 1)

make_asset("s3_s3d_dive_platform_4x4", (68, -40), b_d_side, lambda bm, uv: b_d_side(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0),
           meta={"id": "S3-D", "cat": "tile", "dims": "4 x 4 x 0.5 m", "pivot": "Top-centre; dive edge at -Y", "budget": 700,
                 "role": "S3-D optional side platform at Y -38 for the 8 m marked dive (spec 15)"})

make_asset("s3_s3f_wall_16m", (76, -40), lambda bm, uv: wallrun_wall(bm, uv, 16, True), lambda bm, uv: wallrun_wall(bm, uv, 16, False), wallrun_col(16),
           meta={"id": "S3-F", "cat": "prop", "dims": "16 m long x 10 m tall (PROPOSED) x 0.5 m", "pivot": "Start, inner face x=0, extends -Y and +X", "budget": 1500,
                 "role": "S3-F optional wall-run cache wall along the 16 m gap off C3 (spec 16, Target; PROPOSED omitted from MVP)"})

# ==============================================================================
# 10. PRINTER ROOMS, K2, BOSS GATE (spec 4.3, 8)
# ==============================================================================
def b_k1(bm, uv, detail=True):
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, -0.50, 0.00, "steel")
    add_box(bm, uv, -6.5, 6.5, -15.5, -0.5, -0.02, 0.008, "hex")
    add_box(bm, uv, -2.0, -1.85, -16.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.85, 2.0, -16.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, 8.0, 8.5, "under")
    add_box(bm, uv, -7.5, -7.0, -16.5, 0.5, 0.0, 8.0, "under")
    add_box(bm, uv, 7.0, 7.5, -16.5, 0.5, 0.0, 8.0, "under")
    add_box(bm, uv, -7.0, -2.0, 0.0, 0.5, 0.0, 8.0, "under")
    add_box(bm, uv, 2.0, 7.0, 0.0, 0.5, 0.0, 8.0, "under")
    add_box(bm, uv, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0, "steel_dk")
    add_box(bm, uv, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0, "under")
    add_box(bm, uv, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0, "under")
    add_box(bm, uv, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0, "steel_dk")
    if detail:
        for ry in (-2.0, -6.0, -10.0, -14.0):
            add_box(bm, uv, -7.0, -6.6, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, 6.6, 7.0, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, -7.0, 7.0, ry - 0.25, ry + 0.25, 7.4, 8.0, "steel_dk")
        add_box(bm, uv, -7.02, -6.92, -16.0, 0.0, 3.6, 3.85, "gold")
        add_box(bm, uv, 6.92, 7.02, -16.0, 0.0, 3.6, 3.85, "gold")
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
    add_box(bm, None, 2.0, 7.0, 0.0, 0.5, 4.0, 8.0)
    add_box(bm, None, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0)
    add_box(bm, None, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, None, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, None, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0)

make_asset("s3_k1_printer_room_14x16", (0, -50), b_k1, lambda bm, uv: b_k1(bm, uv, False), b_k1_col,
           meta={"id": "K1", "cat": "room", "dims": "14 x 16 m interior (15 x 17 m shell), 8 m ceiling", "pivot": "Entry floor centre, extends -Y", "budget": 2500,
                 "role": "K1 printer room, midnight-blue Sector 3 swap (pre-boss CP1 route 324-340, post-boss CP3 route 406-422)"})

def b_printer(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 0.0, 0.50, "hex")
    add_box(bm, uv, -1.85, 1.85, -1.85, 1.85, 0.50, 0.70, "steel")
    for sx in (-1.65, 1.65):
        for sy in (-1.65, 1.65):
            add_box(bm, uv, sx - 0.25, sx + 0.25, sy - 0.25, sy + 0.25, 0.50, 5.40, "under")
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 5.20, 6.00, "under")
    add_box(bm, uv, -2.05, 2.05, -2.05, 2.05, 5.30, 5.46, "gold")
    sg = 12 if detail else 6
    add_cyl(bm, uv, -0.1, 0.0, 0.70, 1.15, 1.25, 1.15, sg, "steel")
    add_cyl(bm, uv, -0.1, 0.0, 1.15, 4.65, 0.92, 0.92, sg, "cyan")
    add_cyl(bm, uv, -0.1, 0.0, 4.65, 5.20, 1.15, 1.25, sg, "steel")
    add_box(bm, uv, -1.95, -1.15, -1.10, 1.10, 0.70, 5.20, "steel_dk")
    add_box(bm, uv, 1.35, 1.98, -0.65, 0.65, 0.50, 1.45, "steel_dk")
    add_box(bm, uv, 1.92, 2.02, -0.52, 0.52, 1.05, 1.42, "purple")
    if detail:
        add_box(bm, uv, -1.35, 1.35, -1.35, -1.10, 3.0, 3.35, "gold")
        add_box(bm, uv, -1.35, 1.35, 1.10, 1.35, 3.0, 3.35, "gold")
        for sy in (-1.45, 1.45):
            add_cyl(bm, uv, -1.1, sy, 0.7, 4.5, 0.28, 0.28, 8, "steel")
        add_box(bm, uv, 1.92, 2.04, -0.80, 0.80, 0.0, 0.08, "purple")

make_asset("s3_printer_4x4", (20, -50), b_printer, lambda bm, uv: b_printer(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2.0, 2.0, -2.0, 2.0, 0.0, 6.0),
           meta={"id": "C20", "cat": "prop", "dims": "4 x 4 x 6 m (faces +X)", "pivot": "Bottom-centre", "budget": 1500,
                 "role": "3D printer, midnight-blue Sector 3 swap; purple only on the interactable console"})

def b_k2(bm, uv, detail=True):
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, -0.50, 0.00, "steel")
    add_box(bm, uv, -2.5, 2.5, -10.0, 0.0, -0.02, 0.008, "hex")
    add_box(bm, uv, -2.85, -2.65, -10.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 2.65, 2.85, -10.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, -3.5, -3.0, -10.0, 0.0, 0.0, 6.0, "under")
    add_box(bm, uv, 3.0, 3.5, -10.0, 0.0, 0.0, 6.0, "under")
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

make_asset("s3_k2_corridor_6x10", (30, -50), b_k2, lambda bm, uv: b_k2(bm, uv, False), b_k2_col,
           meta={"id": "C24", "cat": "room", "dims": "6 x 10 m clear (7 x 10 x 6.5 m shell)", "pivot": "Entry floor centre, extends -Y", "budget": 2500,
                 "role": "K2 approach (route 340-350); last 4 m = F9 vestibule with CP2 (spec 8)"})

def b_gate(bm, uv, detail=True):
    for sgn in (-1, 1):
        x0, x1 = (3.0, 5.0) if sgn > 0 else (-5.0, -3.0)
        add_box(bm, uv, x0, x1, -1.0, 1.0, 0.0, 8.0, "under")
        ix0, ix1 = (2.92, 3.05) if sgn > 0 else (-3.05, -2.92)
        add_box(bm, uv, ix0, ix1, -0.75, 0.75, 0.0, 6.0, "hex")
        if detail:
            bx0, bx1 = (3.4, 4.6) if sgn > 0 else (-4.6, -3.4)
            add_box(bm, uv, bx0, bx1, -1.25, 1.25, 0.0, 2.2, "steel_dk")
            add_box(bm, uv, bx0, bx1, -1.18, 1.18, 2.2, 6.8, "steel_dk")
            for gz in (1.2, 3.5, 5.8, 7.6):
                add_box(bm, uv, x0 - 0.06, x1 + 0.06, -1.08, 1.08, gz - 0.12, gz + 0.12, "gold")
    add_box(bm, uv, -5.2, 5.2, -1.15, 1.15, 6.0, 8.0, "under")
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

make_asset("s3_c23_boss_gate_6x6", (40, -50), b_gate, lambda bm, uv: b_gate(bm, uv, False), b_gate_col,
           meta={"id": "C23", "cat": "prop", "dims": "10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "Boss gate C23 at route 350, purple seal (spec 8)"})
