
"""Sector 3 traversal checks against the GDD 5 / 5.1 movement values used for Sector 2.
Analytic ballistic model (same as sector2 gap_check.py), extended to a landing height dy relative to take-off."""
import math, json
V = 8.0
H1, T1 = 2.2, 0.38
H2, T2 = 1.6, 0.324
G_DN = 45.0
DASH = 5.0
WR_SPEED, WR_TIME = 8.5, 1.6
WR_MAX = WR_SPEED * WR_TIME
WJ_UP = 2.2          # wall jump height
WJ_AWAY = 6.0        # wall jump speed away from wall
WJ_TANGENT = 8.0     # extra tangent speed with along-wall input
DIVE_SPEED = 10.0
DIVE_FWD = 4.0
DIVE_TUCK = 0.10

def fall(h):
    return math.sqrt(2 * h / G_DN) if h > 0 else 0.0

def reach(dy, dj=False, dash=False):
    # dy: landing height relative to take-off (negative = lower)
    if not dj:
        top = H1
        t = T1 + fall(top - dy)
    else:
        top = H1 + H2
        t = T1 + T2 + fall(top - dy)
    # if landing is above the apex the move cannot land on it
    if dy > top:
        return None
    return V * t + (DASH if dash else 0.0)

def r3(x):
    return None if x is None else round(x, 3)

checks = []
def gap(name, dist, dy, required, note=""):
    moves = {
        "single_jump": reach(dy),
        "jump_air_dash": reach(dy, dash=True),
        "jump_double_jump": reach(dy, dj=True),
        "jump_double_jump_air_dash": reach(dy, dj=True, dash=True),
    }
    req = moves[required]
    checks.append({"name": name, "distance_m": dist, "landing_dy_m": dy, "required_moves": required,
                   "reach_m": {k: r3(v) for k, v in moves.items()},
                   "reach_with_required_m": r3(req), "margin_m": r3(req - dist),
                   "pass": req >= dist, "note": note})

gap("Tier 1 downward jump, route 42-46", 4.0, -2.0, "single_jump", "spec 2: plain jump reach 6.50 m")
gap("Tier 1 downward jump, route 54-62", 8.0, -2.0, "jump_air_dash", "spec 2: jump + air dash reach 11.50 m")
gap("Tier 2 downward jump, route 140-144", 4.0, -2.0, "single_jump")
gap("Tier 2 downward jump, route 152-160", 8.0, -2.0, "jump_air_dash")
gap("S3-B double-jump gap, route 116-128", 12.0, 0.0, "jump_double_jump_air_dash", "must fail without double jump")
checks[-1]["fails_without_double_jump"] = checks[-1]["reach_m"]["jump_air_dash"] < 12.0
checks[-1]["fails_without_air_dash"] = checks[-1]["reach_m"]["jump_double_jump"] < 12.0

# S3-C wall-run gate: 22 m gap, route 238 (Y -42) to route 260 (Y -46)
s3c = {
    "name": "S3-C wall-run / wall-jump gate, route 238-260",
    "gap_m": 22.0, "landing_dy_m": -4.0,
    "jump_reach_m": {k: r3(v) for k, v in {
        "single_jump": reach(-4.0), "jump_air_dash": reach(-4.0, dash=True),
        "jump_double_jump": reach(-4.0, dj=True), "jump_double_jump_air_dash": reach(-4.0, dj=True, dash=True)}.items()},
    "spec_dj_dash_reach_m": 15.34,
    "wall_run_max_m": round(WR_MAX, 2),
    "left_wall_route": [239, 249], "left_wall_length_m": 10.0,
    "right_wall_route": [245, 260], "right_wall_length_m": 15.0,
    "divider_route": 249,
    "wall_separation_m": 4.0,
}
s3c["jump_only_shortfall_m"] = round(22.0 - reach(-4.0, dj=True, dash=True), 3)
s3c["cannot_cross_by_jumping"] = reach(-4.0, dj=True, dash=True) < 22.0
# left wall run: from gap start 238 the hero jumps to the left wall; contact within ~1 m (PROPOSED assumption)
left_run = 249 - 239
s3c["left_wall_run_needed_m"] = left_run
s3c["left_wall_run_time_s"] = round(left_run / WR_SPEED, 3)
s3c["left_wall_within_limit"] = left_run <= WR_MAX
# wall jump from left wall at route 249 to right wall 4 m across; with along-wall input tangent 8 m/s
# wall jump vertical: launch velocity for 2.2 m with g_up; use jump launch 11.579 and g_up 30.47, g_down 45
V1 = 2 * H1 / T1; G_UP = 2 * H1 / T1 ** 2
t_cross = 4.0 / WJ_AWAY
# height change during t_cross
if t_cross < T1:
    dz = V1 * t_cross - 0.5 * G_UP * t_cross ** 2
else:
    dz = H1 - 0.5 * G_DN * (t_cross - T1) ** 2
s3c["wall_jump_time_to_right_wall_s"] = round(t_cross, 3)
s3c["wall_jump_height_change_at_right_wall_m"] = round(dz, 3)
s3c["wall_jump_forward_with_input_m"] = round(WJ_TANGENT * t_cross, 3)
arrive = 249 + WJ_TANGENT * t_cross
s3c["right_wall_contact_route_estimate"] = round(arrive, 2)
right_run = 260 - arrive
s3c["right_wall_run_needed_m"] = round(right_run, 2)
s3c["right_wall_run_time_s"] = round(right_run / WR_SPEED, 3)
s3c["right_wall_within_limit"] = right_run <= WR_MAX
# without along-wall input the wall jump goes straight across and contacts near route 249; remaining 11 m
s3c["right_wall_run_needed_without_input_m"] = 11.0
s3c["right_wall_without_input_within_limit"] = 11.0 <= WR_MAX
s3c["pass"] = s3c["cannot_cross_by_jumping"] and s3c["left_wall_within_limit"] and s3c["right_wall_within_limit"]

# S3-F optional wall-run cache: 16 m level gap with a marked wall along the side
s3f = {"name": "S3-F optional wall-run cache, 16 m level gap off C3", "gap_m": 16.0,
       "wall_run_max_m": round(WR_MAX, 2),
       "shortfall_single_wall_run_m": round(16.0 - WR_MAX, 2),
       "jump_double_jump_air_dash_m": r3(reach(0.0, dj=True, dash=True)),
       "note": "One wall run covers 13.6 m, 2.4 m short of 16 m. Crossing needs a wall jump onward (along-wall input keeps 8 m/s tangent) or a second wall run after re-contact. Spec 16 says the gap requires wall run and asks for return wall segments, but gives no wall lengths. PROPOSED: wall runs the full 16 m plus return segments."}
s3f["crossable_with_wall_run_plus_wall_jump"] = True

# Cliff dives
def dive(name, drop, floor_len, floor_w):
    t = DIVE_TUCK + drop / DIVE_SPEED
    fwd = DIVE_FWD * (drop / DIVE_SPEED)
    return {"name": name, "drop_m": drop, "hard_floor_length_m": floor_len, "hard_floor_width_m": floor_w,
            "dive_time_to_floor_s": round(t, 3), "max_forward_travel_before_floor_m": round(fwd, 2),
            "floor_covers_forward_travel": fwd <= floor_len,
            "min_marked_cliff_height_m": 8.0, "meets_min_height": drop >= 8.0,
            "self_catch_forward_m": 3.0}

dives = [dive("S3-A cliff dive, route 6-14, Y 0 to -8", 8.0, 8.0, 6.0),
         dive("S3-D optional dive, Y -38 to -46 onto 4 x 4 m cache platform", 8.0, 4.0, 4.0)]
dives[1]["note"] = "Landing platform is 4 x 4 m; max forward travel 3.2 m fits, but the target is smaller than S3-A. Optional."

out = {"movement": {"run_m_s": V, "jump_height_m": H1, "apex_s": T1, "g_down": G_DN, "double_jump_extra_m": H2,
                    "double_jump_apex_s": T2, "air_dash_m": DASH, "wall_run_m_s": WR_SPEED, "wall_run_max_s": WR_TIME,
                    "wall_run_max_m": round(WR_MAX, 2), "wall_jump_away_m_s": WJ_AWAY, "wall_jump_height_m": WJ_UP,
                    "cliff_dive_down_m_s": DIVE_SPEED, "cliff_dive_forward_m_s": DIVE_FWD},
       "level_reference_reaches_dy0": {"single_jump": r3(reach(0)), "jump_air_dash": r3(reach(0, dash=True)),
                                      "jump_double_jump": r3(reach(0, dj=True)), "jump_double_jump_air_dash": r3(reach(0, dj=True, dash=True))},
       "gaps": checks, "s3c_wall_run_gate": s3c, "s3f_optional_wall_run": s3f, "cliff_dives": dives}
json.dump(out, open(str(__import__("pathlib").Path(__file__).resolve().parent.parent / "gap_check.json"), "w"), indent=2)
print(json.dumps(out, indent=1))
