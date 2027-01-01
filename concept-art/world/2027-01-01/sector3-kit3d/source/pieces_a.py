
# ==============================================================================
# Helpers for entry-pivot lanes: pivot at the entry edge centre, deck extends -Y (Unity +Z)
# ==============================================================================
def elane(bm, uv, W, L, rails=True, detail=True, top_cell="steel", strips=True):
    hw = W / 2
    deck(bm, uv, -hw, hw, -L, 0.0)
    add_box(bm, uv, -hw + 0.65, hw - 0.65, -L, 0.0, -0.02, 0.008, "hex")
    if strips:
        lane_strips(bm, uv, hw, -L, 0.0, 0.0, detail)
    if rails:
        add_railing(bm, uv, -hw + 0.12, -L, 0.0, 0.0, detail)
        add_railing(bm, uv, hw - 0.12, -L, 0.0, 0.0, detail)

def elane_col(W, L, rails=True):
    def f(bm, uv):
        hw = W / 2
        add_box(bm, None, -hw, hw, -L, 0.0, -0.5, 0.0)
        if rails:
            add_box(bm, None, -hw, -hw + 0.25, -L, 0.0, 0.0, 1.0)
            add_box(bm, None, hw - 0.25, hw, -L, 0.0, 0.0, 1.0)
    return f

def lip(bm, uv, hw, y, detail=True):
    """Cyan edge lip across the lane at y."""
    add_box(bm, uv, -hw + 0.1, hw - 0.1, y - 0.16, y + 0.16, 0.0, 0.03, "cyan")

def chevrons(bm, uv, y_edge, direction=-1, n=3):
    """Flat chevrons pointing toward the edge (direction -1 = toward -Y)."""
    for i in range(n):
        y = y_edge - direction * (0.6 + 0.7 * i)
        pts = [(-0.7, y), (0.7, y), (0.0, y + direction * 0.5)]
        add_poly_slab(bm, uv, pts, 0.01, 0.025, "cyan")

# ==============================================================================
# 1. CROWN ANCHOR AND TRANSFER LIFT (spec 4.1)
# ==============================================================================
def b_transfer_lift(bm, uv, detail=True):
    add_box(bm, uv, -3, 3, -3, 3, -0.5, -0.12, "steel_dk")
    add_box(bm, uv, -3, 3, -3, 3, -0.12, 0.0, "lift")
    add_box(bm, uv, -2.4, 2.4, -2.4, 2.4, 0.0, 0.01, "steel")
    for s in (-1, 1):
        add_box(bm, uv, s * 2.8 - 0.1, s * 2.8 + 0.1, -2.9, 2.9, 0.0, 0.02, "cyan")
        add_box(bm, uv, -2.9, 2.9, s * 2.8 - 0.1, s * 2.8 + 0.1, 0.0, 0.02, "cyan")
    # corner posts (lift frame), PROPOSED 3 m
    for sx in (-1, 1):
        for sy in (-1, 1):
            add_box(bm, uv, sx * 3.0 - 0.15, sx * 3.0 + 0.15, sy * 3.0 - 0.15, sy * 3.0 + 0.15, -0.5, 3.0, "steel_dk")
    if detail:
        add_box(bm, uv, -0.9, 0.9, -0.9, 0.9, 0.01, 0.02, "gold")

make_asset("s3_transfer_lift_6x6", (0, 0), b_transfer_lift, lambda bm, uv: b_transfer_lift(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -3, 3, -0.5, 0.0),
           meta={"id": "CR11", "cat": "tile", "dims": "6 x 6 x 0.5 m platform, corner posts 3 m (PROPOSED)", "pivot": "Top-centre", "budget": 700,
                 "role": "Transfer lift platform, 12 m drop Y +12 to 0 (spec 4.1); lift blue"})

def b_anchor(bm, uv, detail=True):
    deck(bm, uv, -6, 6, -6, 6)
    add_box(bm, uv, -5.2, 5.2, -5.2, 5.2, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 5.7 - 0.09, s * 5.7 + 0.09, -6, 6, -0.02, 0.012, "cyan")
        add_box(bm, uv, -6, 6, s * 5.7 - 0.09, s * 5.7 + 0.09, -0.02, 0.012, "cyan")
    # railings on the sides, openings left for lift and gate (PROPOSED)
    add_railing(bm, uv, -5.88, -6, 6, 0.0, detail)
    add_railing(bm, uv, 5.88, -6, 6, 0.0, detail)
    if detail:
        add_cyl(bm, uv, 0, 0, 0.008, 0.02, 2.2, 2.2, 16, "gold")
        add_cyl(bm, uv, 0, 0, 0.02, 0.03, 1.8, 1.8, 16, "hex")

make_asset("s3_crown_anchor_deck_12x12", (10, 0), b_anchor, lambda bm, uv: b_anchor(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -6, 6, -6, 6, -0.5, 0), add_box(bm, None, -6, -5.75, -6, 6, 0, 1), add_box(bm, None, 5.75, 6, -6, 6, 0, 1)],
           meta={"id": "CR11", "cat": "tile", "dims": "12 x 12 x 0.5 m", "pivot": "Top-centre (spire axis, Y 0)", "budget": 700,
                 "role": "Crown Anchor deck 12 x 12 at Y 0; exit through the 6 x 6 m gate (spec 4.1)"})

def b_anchor_gate(bm, uv, detail=True):
    # 6 x 6 m clear opening, neutral frame (not a boss gate: no purple)
    for s in (-1, 1):
        x0, x1 = sorted((s * 3.0, s * 4.0))
        add_box(bm, uv, x0, x1, -0.6, 0.6, 0.0, 7.0, "under")
        xi0, xi1 = sorted((s * 3.0, s * 3.12))
        add_box(bm, uv, xi0, xi1, -0.62, 0.62, 0.2, 6.0, "cyan")
    add_box(bm, uv, -4.0, 4.0, -0.6, 0.6, 6.0, 7.2, "under")
    if detail:
        add_box(bm, uv, -4.1, 4.1, -0.66, 0.66, 7.2, 7.4, "gold")
        for s in (-1, 1):
            x0, x1 = sorted((s * 3.3, s * 3.7))
            add_box(bm, uv, x0, x1, -0.7, 0.7, 0.0, 6.0, "steel_dk")

make_asset("s3_anchor_gate_6x6", (20, 0), b_anchor_gate, lambda bm, uv: b_anchor_gate(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -4, -3, -0.6, 0.6, 0, 7.2), add_box(bm, None, 3, 4, -0.6, 0.6, 0, 7.2), add_box(bm, None, -4, 4, -0.6, 0.6, 6, 7.2)],
           meta={"id": "CR11", "cat": "prop", "dims": "8 x 1.2 x 7.4 m frame, 6 x 6 m clear opening", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "Crown Anchor exit gate, 6 x 6 m (spec 4.1); neutral, no seal"})

make_asset("s3_connector_4x12", (30, 0), lambda bm, uv: elane(bm, uv, 4, 12, True, True),
           lambda bm, uv: elane(bm, uv, 4, 12, True, False), elane_col(4, 12),
           meta={"id": "CONN", "cat": "tile", "dims": "4 x 12 x 0.5 m (+1 m rails)", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700,
                 "role": "Connector from the spire axis out to route 0 (spec 4.1)"})

# ==============================================================================
# 2. SPIRAL LANES, RAMPS, LIFTS (spec 4.2)
# ==============================================================================
for (nm, L, slot, role) in (("s3_lane_4x4", 4, 0, "4 x 4 lane: merge, link, short landing"),
                            ("s3_lane_4x6", 6, 8, "4 x 6 lane: lift landings, checkpoint decks C1-C3, jump landings"),
                            ("s3_lane_4x8", 8, 16, "4 x 8 lane: start deck, jump landings, exit bridge"),
                            ("s3_lane_4x16", 16, 24, "4 x 16 lane: Target tier 2 lane (replaced by S3-B in both builds)")):
    make_asset(nm, (slot, -10), (lambda L: (lambda bm, uv: elane(bm, uv, 4, L, True, True)))(L),
               (lambda L: (lambda bm, uv: elane(bm, uv, 4, L, True, False)))(L), elane_col(4, L),
               meta={"id": "LANE", "cat": "tile", "dims": f"4 x {L} x 0.5 m (+1 m rails)", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700,
                     "role": role})

def b_ramp(bm, uv, detail=True):
    # 4 x 8 ramp descending 2 m toward -Y (14.0 deg). Pivot entry (high) centre.
    add_wedge_y(bm, uv, -2, 2, 0.0, -8.0, -0.5 - 2.0, 0.0, -2.0, "steel")
    for s in (-1, 1):
        add_wedge_strip = None
    # cyan edge strips following the slope
    for s in (-1, 1):
        x0, x1 = sorted((s * 1.72, s * 1.9))
        bottom = [(x0, 0, -0.01), (x1, 0, -0.01), (x1, -8, -2.01), (x0, -8, -2.01)]
        add_prism(bm, uv, bottom, [(x, y, z + 0.03) for x, y, z in bottom], "cyan")
    # railings along slope
    for s in (-1, 1):
        x0, x1 = sorted((s * 1.8, s * 1.96))
        bottom = [(x0, 0, 0.9), (x1, 0, 0.9), (x1, -8, -1.1), (x0, -8, -1.1)]
        add_prism(bm, uv, bottom, [(x, y, z + 0.1) for x, y, z in bottom], "steel")
        n = 5 if detail else 2
        for i in range(n):
            t = i / (n - 1)
            y = -8 * t; z = -2 * t
            add_box(bm, uv, x0 - 0.02, x1 + 0.02, y - 0.08 if y > -7.9 else y, y + 0.08 if y < -0.1 else y, z, z + 0.95, "steel_dk")

make_asset("s3_ramp_descend_4x8", (34, -10), b_ramp, lambda bm, uv: b_ramp(bm, uv, False),
           lambda bm, uv: add_wedge_y(bm, None, -2, 2, 0.0, -8.0, -2.5, 0.0, -2.0),
           meta={"id": "RAMP", "cat": "tile", "dims": "4 x 8 m, drop 2 m (14.0 deg)", "pivot": "Entry (high) centre, descends toward -Y (Unity +Z)", "budget": 700,
                 "role": "Descending ramp, 2 m drop over 8 m (spec 3, 4.2)"})

def lift_platform(bm, uv, detail=True, W=4.0):
    hw = W / 2
    add_box(bm, uv, -hw, hw, -W, 0.0, -0.5, -0.12, "steel_dk")
    add_box(bm, uv, -hw, hw, -W, 0.0, -0.12, 0.0, "lift")
    add_box(bm, uv, -hw + 0.5, hw - 0.5, -W + 0.5, -0.5, 0.0, 0.01, "steel")
    for s in (-1, 1):
        add_box(bm, uv, s * (hw - 0.2) - 0.08, s * (hw - 0.2) + 0.08, -W + 0.1, -0.1, 0.0, 0.02, "cyan")
    if detail:
        for i in range(1, int(W // 1)):
            y = -i * 1.0
            if y > -W + 0.3:
                add_box(bm, uv, -hw + 0.6, hw - 0.6, y - 0.03, y + 0.03, 0.01, 0.016, "steel_dk")

make_asset("s3_cr2_lift_4x4", (44, -10), lift_platform, lambda bm, uv: lift_platform(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -4, 0, -0.5, 0),
           meta={"id": "CR2", "cat": "tile", "dims": "4 x 4 x 0.5 m", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700,
                 "role": "CR2 lift platform, drops 8 m in 2.0 s (L2 tier 2, L3 tier 3; L1 removed by S3-A); lift blue"})

# ==============================================================================
# 3. S3-A CLIFF DIVE (spec 15): takeoff ends route 6, hard floor route 6-14 at Y -8, landing 14-18
# ==============================================================================
def b_a_takeoff(bm, uv, detail=True):
    elane(bm, uv, 4, 6, True, detail)
    lip(bm, uv, 2.0, -5.8, detail)
    if detail:
        chevrons(bm, uv, -5.4, -1, 2)

make_asset("s3_s3a_dive_takeoff_4x6", (0, -20), b_a_takeoff, lambda bm, uv: b_a_takeoff(bm, uv, False), elane_col(4, 6),
           meta={"id": "S3-A", "cat": "tile", "dims": "4 x 6 x 0.5 m (+1 m rails)", "pivot": "Entry centre (route 0), extends -Y; dive edge at route 6", "budget": 700,
                 "role": "S3-A takeoff deck, route 0-6, Y 0; marked dive edge (spec 15)"})

def b_hard_floor(bm, uv, W, L, detail=True):
    hw = W / 2
    deck(bm, uv, -hw, hw, -L, 0.0)
    add_box(bm, uv, -hw + 0.6, hw - 0.6, -L + 0.6, -0.6, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * (hw - 0.3) - 0.08, s * (hw - 0.3) + 0.08, -L, 0, -0.02, 0.012, "gold")
    if detail:
        for i in range(int(L // 2)):
            y = -1.0 - 2.0 * i
            add_box(bm, uv, -hw + 0.4, hw - 0.4, y - 0.03, y + 0.03, 0.008, 0.012, "steel_dk")

make_asset("s3_s3a_hard_floor_6x8", (10, -20), lambda bm, uv: b_hard_floor(bm, uv, 6, 8, True),
           lambda bm, uv: b_hard_floor(bm, uv, 6, 8, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -8, 0, -0.5, 0),
           meta={"id": "S3-A", "cat": "tile", "dims": "6 x 8 x 0.5 m", "pivot": "Entry centre (route 6), extends -Y; placed 8 m below the dive edge", "budget": 700,
                 "role": "S3-A marked hard-landing floor, 6 m wide, route 6-14 at Y -8 (spec 15)"})

# ==============================================================================
# 4. ENERGY RINGS R1 / R2 AND BYPASS (spec 6)
# ==============================================================================
def b_ring_deck(bm, uv, detail=True):
    deck(bm, uv, -6, 6, -12, 0)
    add_box(bm, uv, -5.2, 5.2, -11.2, -0.8, -0.02, 0.008, "hex")
    # lane strips along the 4 m centre lane
    lane_strips(bm, uv, 2.0, -12, 0, 0.0, detail)
    # neutral ring socket: dark hex disc r 4 m, pale rim. The red telegraph is a runtime decal, not modelled.
    add_cyl(bm, uv, 0, -6, 0.008, 0.014, 4.0, 4.0, 32 if detail else 16, "steel_dk")
    add_cyl(bm, uv, 0, -6, 0.014, 0.02, 3.8, 3.8, 32 if detail else 16, "hex")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, s * 5.8 - 0.1, s * 5.8 + 0.1, -12, 0, 0.0, 1.0, "steel_dk")

make_asset("s3_ring_deck_12x12", (20, -20), b_ring_deck, lambda bm, uv: b_ring_deck(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -6, 6, -12, 0, -0.5, 0),
           meta={"id": "R1/R2", "cat": "tile", "dims": "12 x 12 x 0.5 m", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700,
                 "role": "Energy-ring deck (R1 tier 1 route 18-30, R2 tier 3 route 214-226); neutral socket r 4 m, no red"})

def b_bypass(bm, uv, detail=True):
    # 4 m wide bypass lane, 12 m long, green edge strips
    deck(bm, uv, -2, 2, -12, 0)
    add_box(bm, uv, -1.3, 1.3, -12, 0, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.8 - 0.1, s * 1.8 + 0.1, -12, 0, -0.02, 0.012, "hex", mat_idx=1)
    add_railing(bm, uv, -1.88, -12, 0, 0.0, detail)
    add_railing(bm, uv, 1.88, -12, 0, 0.0, detail)

make_asset("s3_ring_bypass_4x12", (30, -20), b_bypass, lambda bm, uv: b_bypass(bm, uv, False), elane_col(4, 12),
           materials=(mat, mat_green),
           meta={"id": "BYP", "cat": "tile", "dims": "4 x 12 x 0.5 m (+1 m rails)", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700,
                 "role": "Safe 4 m bypass lane on the outer side of each energy ring (spec 6); green #35A853 strips"})

def b_wedge(bm, uv, detail=True):
    # 3 m connecting wedge between ring deck and bypass. PROPOSED shape: trapezoid from 4 m lane to the bypass.
    pts = [(-2, 0), (2, 0), (2, -3), (-2, -3)]
    add_poly_slab(bm, uv, pts, -0.5, -0.12, "under")
    add_poly_slab(bm, uv, pts, -0.12, 0.0, "steel")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.8 - 0.1, s * 1.8 + 0.1, -3, 0, -0.02, 0.012, "hex", mat_idx=1)

make_asset("s3_bypass_wedge_4x3", (40, -20), b_wedge, lambda bm, uv: b_wedge(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -3, 0, -0.5, 0), materials=(mat, mat_green),
           meta={"id": "BYP", "cat": "tile", "dims": "4 x 3 x 0.5 m", "pivot": "Entry centre, extends -Y", "budget": 700,
                 "role": "3 m connecting wedge at each end of a ring bypass (spec 6, shape PROPOSED)"})

# ==============================================================================
# 5. DOWNWARD JUMPS (spec 2 / 4.2): 4 m and 8 m gaps, landing 2 m lower
# ==============================================================================
def b_jump_takeoff(bm, uv, detail=True):
    elane(bm, uv, 4, 8, False, detail)
    lip(bm, uv, 2.0, -7.8)
    add_railing(bm, uv, -1.88, -6.5, 0, 0.0, detail)
    add_railing(bm, uv, 1.88, -6.5, 0, 0.0, detail)
    if detail:
        chevrons(bm, uv, -7.4, -1, 2)

make_asset("s3_jump_takeoff_4x8", (0, -30), b_jump_takeoff, lambda bm, uv: b_jump_takeoff(bm, uv, False), elane_col(4, 8, False),
           meta={"id": "JUMP", "cat": "tile", "dims": "4 x 8 x 0.5 m", "pivot": "Entry centre, extends -Y; take-off edge at the far end", "budget": 700,
                 "role": "Take-off deck before a downward jump (ramp pieces double as run-up); cyan lip"})

def b_jump_landing(bm, uv, L, detail=True):
    elane(bm, uv, 4, L, True, detail)
    lip(bm, uv, 2.0, -0.2)

make_asset("s3_jump_landing_4x8", (10, -30), lambda bm, uv: b_jump_landing(bm, uv, 8, True), lambda bm, uv: b_jump_landing(bm, uv, 8, False), elane_col(4, 8),
           meta={"id": "JUMP", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Entry centre (landing edge), extends -Y", "budget": 700,
                 "role": "Landing after the 4 m downward jump (route 46-54, 144-152), 2 m lower"})
make_asset("s3_jump_landing_4x6", (20, -30), lambda bm, uv: b_jump_landing(bm, uv, 6, True), lambda bm, uv: b_jump_landing(bm, uv, 6, False), elane_col(4, 6),
           meta={"id": "JUMP", "cat": "tile", "dims": "4 x 6 x 0.5 m (+1 m rails)", "pivot": "Entry centre (landing edge), extends -Y", "budget": 700,
                 "role": "Landing after the 8 m downward jump (route 62-68, 160-166), 2 m lower; also lift landings"})

# ==============================================================================
# 6. SQUAD DECKS, CHECKPOINTS, BARRICADES
# ==============================================================================
def squad_deck(bm, uv, S, detail=True):
    h = S / 2
    deck(bm, uv, -h, h, -S, 0.0)
    add_box(bm, uv, -h + 0.8, h - 0.8, -S + 0.8, -0.8, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * (h - 0.3) - 0.09, s * (h - 0.3) + 0.09, -S, 0, -0.02, 0.012, "cyan")
    for yy in (-0.3, -S + 0.3):
        add_box(bm, uv, -h, h, yy - 0.09, yy + 0.09, -0.02, 0.012, "cyan")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, s * (h - 0.6) - 0.04, s * (h - 0.6) + 0.04, -S + 0.4, -0.4, -0.02, 0.010, "gold")
        for i in range(1, int(S // 2)):
            p = -2.0 * i
            add_box(bm, uv, -h + 0.8, h - 0.8, p - 0.02, p + 0.02, 0.008, 0.012, "steel_dk")

for (nm, S, slot, role) in (("s3_squad_deck_18x18", 18, 30, "S1 squad deck, tier 1 (route 68-86)"),
                            ("s3_squad_deck_20x20", 20, 52, "S2 squad deck, tier 2 (route 166-186); also former S4 deck, open passage (route 300-320)"),
                            ("s3_squad_deck_22x22", 22, 76, "S3 squad deck, tier 3 (route 264-286)")):
    make_asset(nm, (slot, -30), (lambda S: (lambda bm, uv: squad_deck(bm, uv, S, True)))(S),
               (lambda S: (lambda bm, uv: squad_deck(bm, uv, S, False)))(S),
               (lambda S: (lambda bm, uv: add_box(bm, None, -S / 2, S / 2, -S, 0, -0.5, 0)))(S),
               meta={"id": "SDECK", "cat": "tile", "dims": f"{S} x {S} x 0.5 m", "pivot": "Entry centre, extends -Y (Unity +Z)", "budget": 700, "role": role})

def b_pad(bm, uv, W, D, detail=True):
    add_box(bm, uv, -W / 2, W / 2, -D, 0, 0.0, 0.86, "steel_dk")
    add_box(bm, uv, -W / 2, W / 2, -D, 0, 0.86, 1.0, "steel")
    add_box(bm, uv, -W / 2 + 0.4, W / 2 - 0.4, -D + 0.4, -0.4, 0.98, 1.008, "hex")
    if detail:
        add_box(bm, uv, -W / 2, W / 2, -D, 0, 0.70, 0.80, "gold")

make_asset("s3_combat_pad_6x4x1", (100, -30), lambda bm, uv: b_pad(bm, uv, 6, 4, True), lambda bm, uv: b_pad(bm, uv, 6, 4, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -4, 0, 0, 1),
           meta={"id": "PAD", "cat": "prop", "dims": "6 x 4 x 1 m", "pivot": "Base entry centre, extends -Y", "budget": 1500,
                 "role": "+1 m raised combat pad for the S2 Gunner (spec 5, PROPOSED placement)"})

def b_b5(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -0.5, 0.5, 0.0, 2.0, "steel_dk")
    add_box(bm, uv, -2.0, 2.0, -0.53, 0.53, 1.8, 2.0, "steel")
    add_box(bm, uv, -1.7, 1.7, -0.52, -0.5, 0.3, 1.6, "hex")
    add_box(bm, uv, -1.7, 1.7, 0.5, 0.52, 0.3, 1.6, "hex")
    if detail:
        add_box(bm, uv, -1.9, 1.9, -0.54, 0.54, 1.0, 1.08, "gold")

make_asset("s3_b5_barricade_4x2", (108, -30), b_b5, lambda bm, uv: b_b5(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2.0, 2.0, -0.5, 0.5, 0.0, 2.0),
           meta={"id": "B5", "cat": "prop", "dims": "4 x 1 x 2 m", "pivot": "Base-centre", "budget": 1500,
                 "role": "Squad barricade (spec 5 cover)"})

def b_cp(bm, uv, detail=True):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 0.06, "steel_dk")
    add_box(bm, uv, -0.82, 0.82, -0.82, 0.82, 0.06, 0.09, "purple")
    add_box(bm, uv, -0.58, 0.58, -0.58, 0.58, 0.08, 0.10, "hex")
    if detail:
        for sx in (-0.90, 0.90):
            for sy in (-0.90, 0.90):
                add_box(bm, uv, sx - 0.12, sx + 0.12, sy - 0.12, sy + 0.12, 0.04, 0.11, "gold")
        add_cyl(bm, uv, 0, 0, 0.09, 0.12, 0.30, 0.25, 8, "purple")

make_asset("s3_checkpoint_pad_2x2", (116, -30), b_cp, lambda bm, uv: b_cp(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -1.0, 1.0, -1.0, 1.0, 0.0, 0.10),
           meta={"id": "C21", "cat": "prop", "dims": "2 x 2 x 0.12 m", "pivot": "Bottom-centre", "budget": 1500,
                 "role": "Purple checkpoint pad (CP0, C1-C3, CP1-CP3)"})
