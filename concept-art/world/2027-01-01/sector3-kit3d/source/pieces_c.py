
# ==============================================================================
# 11. TITAN ARENA, 48 m (spec 9, Astra spec 8): neutral, no hazards, no concentric rings
# ==============================================================================
ARENA_R = 24.0

def b_floor_half(bm, uv, detail=True):
    segs = 24 if detail else 12
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.5, -0.12, segs, "under")
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.12, 0.0, segs, "steel_dk")
    add_sector_slab(bm, uv, 0, 0, 0, ARENA_R - 1.0, -math.pi / 2, math.pi / 2, 0.0, 0.006, segs, "hex")
    if detail:
        # straight panel seams on a 4 m grid (no rings, so nothing reads as a hazard)
        for k in range(-5, 6):
            x = 4.0 * k
            if abs(x) >= ARENA_R - 1.2:
                continue
            half = math.sqrt((ARENA_R - 1.2) ** 2 - x * x)
            if x < 0.05:
                xa = max(x - 0.03, 0.0)
                if x + 0.03 <= 0.0:
                    continue
                add_box(bm, uv, xa, x + 0.03, -half, half, 0.006, 0.010, "steel_dk")
            else:
                add_box(bm, uv, x - 0.03, x + 0.03, -half, half, 0.006, 0.010, "steel_dk")
        for k in range(-5, 6):
            y = 4.0 * k
            if abs(y) >= ARENA_R - 1.2:
                continue
            half = math.sqrt((ARENA_R - 1.2) ** 2 - y * y)
            add_box(bm, uv, 0.0, half, y - 0.03, y + 0.03, 0.006, 0.010, "steel_dk")

make_asset("s3_arena_floor_half_48m", (0, -60), b_floor_half, lambda bm, uv: b_floor_half(bm, uv, False),
           lambda bm, uv: add_sector_slab(bm, None, 0, 0, 0, ARENA_R, -math.pi / 2, math.pi / 2, -0.5, 0.0, 24),
           meta={"id": "ARENA", "cat": "arena", "dims": "half disc, radius 24 m, 0.5 m thick", "pivot": "Arena centre", "budget": 2500,
                 "role": "Titan arena floor half (2x = 48 m diameter); neutral, straight panel grid, no rings"})

def b_cr7(bm, uv, detail=True):
    # CR7 perimeter: 30 deg arc, r 24.0..24.8, 4 m tall, centred on +X. Neutral pale steel / midnight.
    a0, a1 = -math.radians(15), math.radians(15)
    segs = 3 if detail else 2
    add_sector_slab(bm, uv, 0, 0, ARENA_R, ARENA_R + 0.8, a0, a1, -0.5, 4.0, segs, "under")
    add_sector_slab(bm, uv, 0, 0, ARENA_R - 0.02, ARENA_R + 0.82, a0, a1, 4.0, 4.2, segs, "steel")
    if detail:
        add_sector_slab(bm, uv, 0, 0, ARENA_R - 0.03, ARENA_R + 0.05, a0, a1, 3.5, 3.62, segs, "gold")
        add_sector_slab(bm, uv, 0, 0, ARENA_R - 0.03, ARENA_R + 0.03, a0, a1, 0.0, 0.3, segs, "steel_dk")

make_asset("s3_cr7_perimeter_30deg", (30, -60), b_cr7, lambda bm, uv: b_cr7(bm, uv, False),
           lambda bm, uv: add_sector_slab(bm, None, 0, 0, ARENA_R, ARENA_R + 0.8, -math.radians(15), math.radians(15), -0.5, 4.2, 3),
           meta={"id": "CR7", "cat": "arena", "dims": "30 deg arc, r 24.0-24.8 m, 4 m tall", "pivot": "Arena centre; segment centred on +X", "budget": 2500,
                 "role": "CR7 arena perimeter, 4 m tall (spec 9); leave gaps at entry (180 deg) and exit (90 deg). Invisible collision to 8 m is a gameplay volume."})

def b_cr8(bm, uv, detail=True):
    # CR8 Titan Core housing behind the back rim, Z 24-28, width 8 m (blockout PROPOSED width). Pivot at front face centre (Z 24).
    add_box(bm, uv, -4.0, 4.0, -4.0, 0.0, -0.5, 1.0, "steel_dk")
    add_box(bm, uv, -3.6, 3.6, -3.6, -0.4, 1.0, 12.0, "under")
    # core cradle on the front face: neutral pale socket with cyan core glow (distinct from white/red telegraphs)
    add_box(bm, uv, -1.8, 1.8, -0.1, 0.05, 4.0, 8.0, "steel")
    sg = 16 if detail else 8
    # cylinder along Y: build vertical then... use boxes for socket ring
    add_cyl(bm, uv, 0, -0.0, 0, 0.01, 0.01, 0.01, 3, "steel")
    add_box(bm, uv, -1.2, 1.2, 0.05, 0.25, 4.8, 7.2, "cyan")
    if detail:
        for gz in (1.6, 3.0, 9.0, 10.6):
            add_box(bm, uv, -3.62, 3.62, -0.1, 0.02, gz - 0.08, gz + 0.08, "gold")
        for sx in (-3.2, 3.2):
            add_box(bm, uv, sx - 0.25, sx + 0.25, -0.2, 0.1, 1.0, 12.0, "steel")
        add_box(bm, uv, -4.0, 4.0, -4.0, 0.0, 12.0, 12.6, "steel")
        add_box(bm, uv, -2.2, 2.2, 0.0, 0.08, 3.6, 3.8, "gold")
        add_box(bm, uv, -2.2, 2.2, 0.0, 0.08, 8.2, 8.4, "gold")

make_asset("s3_cr8_titan_core_housing", (40, -60), b_cr8, lambda bm, uv: b_cr8(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -4, 4, -4, 0, -0.5, 1.0), add_box(bm, None, -3.6, 3.6, -3.6, -0.4, 1.0, 12.0)],
           meta={"id": "CR8", "cat": "arena", "dims": "8 x 4 x 12.6 m (width 8 m PROPOSED by blockout; height PROPOSED)", "pivot": "Front face centre at floor level; housing extends -Y (behind the rim)", "budget": 2500,
                 "role": "CR8 Titan Core housing behind the back rim at 0 deg, local Z 24-28; neutral, cyan core socket"})

def b_cr10(bm, uv, detail=True):
    for s in (-1, 1):
        x0, x1 = sorted((s * 3.0, s * 4.2))
        add_box(bm, uv, x0, x1, -0.8, 0.8, 0.0, 7.4, "under")
        xi0, xi1 = sorted((s * 3.0, s * 3.12))
        add_box(bm, uv, xi0, xi1, -0.82, 0.82, 0.2, 6.0, "cyan")
    add_box(bm, uv, -4.2, 4.2, -0.8, 0.8, 6.0, 7.6, "under")
    if detail:
        add_box(bm, uv, -4.3, 4.3, -0.86, 0.86, 7.6, 7.85, "gold")
        add_box(bm, uv, -3.2, 3.2, -0.86, -0.8, 6.3, 6.55, "gold")

make_asset("s3_cr10_exit_arch_6x6", (52, -60), b_cr10, lambda bm, uv: b_cr10(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -4.2, -3, -0.8, 0.8, 0, 7.6), add_box(bm, None, 3, 4.2, -0.8, 0.8, 0, 7.6), add_box(bm, None, -4.2, 4.2, -0.8, 0.8, 6, 7.6)],
           meta={"id": "CR10", "cat": "prop", "dims": "8.4 x 1.6 x 7.85 m frame, 6 x 6 m clear opening", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "CR10 exit arch, 6 x 6 m, at 90 deg (+X) (spec 9)"})

make_asset("s3_boss_banner_frame", (62, -60), 
           None or (lambda bm, uv: None), None, None)
