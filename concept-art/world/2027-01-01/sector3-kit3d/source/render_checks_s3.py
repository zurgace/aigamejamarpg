"""Isolated, side-on dimension previews for each Sector 3 traversal check.
Pieces are placed on a straight +Z axis so the dimension bars read clearly.
Run: S3_SKIP_TILES=1 blender -b --factory-startup sector3_crown_spire_kit.blend -P render_checks_s3.py
"""
import os
os.environ["S3_SKIP_TILES"] = "1"
src = open("render_previews_s3.py").read()
src = src.split("# ---------------- preview renders ----------------")[0]
exec(src)

def vbar(x, y0, y1, z, tick=0.7):
    bar((x, y0, z), (x, y1, z), 0.08)
    bar((x - tick, y0, z), (x + tick, y0, z), 0.06)
    bar((x - tick, y1, z), (x + tick, y1, z), 0.06)

def hbar(z0, z1, y, x, tick=0.7):
    bar((x, y, z0), (x, y, z1), 0.08)
    bar((x, y - tick, z0), (x, y + tick, z0), 0.06)
    bar((x, y - tick, z1), (x, y + tick, z1), 0.06)

# ---- S3-A cliff dive: takeoff ends z 6 at Y 0, hard floor z 6-14 at Y -8, landing z 14-18
clear_preview()
place("s3_s3a_dive_takeoff_4x6", (0, 0, 0))
place("s3_s3a_hard_floor_6x8", (0, -8, 6))
place("s3_lane_4x4", (0, -8, 14))
vbar(4.2, -8, 0, 6.0)
hbar(6, 14, -7.2, 3.6)
camera((26, -1, 10), (0, -4, 10), lens=40)
render(PREV / "02_s3a_cliff_dive_8m.png", 1920, 1080)

def downward(path, gap2):
    clear_preview()
    place("s3_ramp_descend_4x8", (0, 0, 0))          # ends z 8, Y -2
    place("s3_jump_landing_4x8", (0, -4, 12))        # z 12-20, Y -4
    place("s3_jump_landing_4x6", (0, -6, 28))        # z 28-34, Y -6
    hbar(8, 12, -0.6, 2.6)
    hbar(20, 28, -2.6, 2.6)
    vbar(3.2, -4, -2, 12.0)
    camera((30, 9, 4), (0, -3, 16), lens=36)
    render(PREV / path, 1920, 1080)

downward("03_tier1_downward_jumps_4m_8m.png", True)
downward("05_tier2_downward_jumps_4m_8m.png", True)

# ---- S3-B 12 m level gap
clear_preview()
place("s3_s3b_takeoff_4x6", (0, 0, 0))
place("s3_s3b_landing_4x4", (0, 0, 18))
place("s3_ramp_descend_4x8", (0, 0, 22))
hbar(6, 18, 1.6, 0)
camera((24, 10, -6), (0, 0, 11), lens=36)
render(PREV / "04_s3b_double_jump_gap_12m.png", 1920, 1080)

# ---- S3-C wall-run gate, straight reconstruction of spec 15
clear_preview()
place("s3_s3c_takeoff_ramp_4x8", (0, 0, 0))          # route 230-238, ends Y -2
place("s3_s3c_wall_left_10m", (-2.0, -2, 1), 0, mirror_x=True)   # route 239-249
place("s3_s3c_wall_right_15m", (2.0, -2, 7))          # route 245-260
place("s3_s3c_divider_left_2m", (0, -2, 11))          # route 249
place("s3_s3c_landing_4x4", (0, -6, 22))             # route 260-264
place("s3_squad_deck_22x22", (0, -6, 26))
hbar(8, 30, 9.5, 0)
hbar(1, 11, 7.2, -2.3)
hbar(7, 22, 7.2, 2.3)
camera((26, 16, -10), (0, -2, 15), lens=34)
render(PREV / "06_s3c_wall_run_gate_22m.png", 1920, 1080)
camera((0, 30, 15), (0, -3, 15), ortho=40)
scene.camera.rotation_euler = (0, 0, 0)
render(PREV / "06b_s3c_wall_run_gate_top.png", 1600, 1200)

# ---- S3-D optional dive
clear_preview()
place("s3_squad_deck_22x22", (0, -6, 0))
place("s3_s3d_dive_platform_4x4", (15, 2, 6))
place("s3_cache_platform_4x4", (15, -6, 6))
vbar(18.2, -6, 2, 6)
camera((34, 10, -14), (8, -3, 8), lens=36)
render(PREV / "07_s3d_optional_dive_8m.png", 1920, 1080)

# ---- S3-E optional cache 5 m above C2
clear_preview()
place("s3_lane_4x6", (0, 0, 0))
place("s3_cache_platform_4x4", (7, 5, 3))
vbar(9.8, 0, 5, 3)
camera((20, 9, -10), (3, 2, 3), lens=38)
render(PREV / "08_s3e_optional_cache_5m_above_c2.png", 1920, 1080)

# ---- S3-F optional wall-run cache
clear_preview()
place("s3_lane_4x6", (0, 0, 0), 0)
place("s3_s3f_wall_16m", (2.0, 0, 2.3), 90)
place("s3_s3f_wall_16m", (18.0, 0, -2.3), -90)
place("s3_cache_platform_4x4", (20, 0, 0))
hbar(2, 18, 1.6, 0)
camera((10, 34, -16), (10, -2, 0), lens=36)
render(PREV / "09_s3f_optional_wall_run_16m.png", 1920, 1080)
print("DONE checks")
