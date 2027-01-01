"""Simulate the G1 12 m level gap with the GDD v0.6.1 §5 / §5.1 jump values (60 Hz and analytic)."""
import math, json
V = 8.0            # run speed
H1, T1 = 2.2, 0.38 # jump height, time to apex
G_UP = 2*H1/T1**2
V1 = 2*H1/T1
G_DN = 45.0
H2, T2 = 1.6, 0.324
V2 = 2*H2/T2
G2_UP = 2*H2/T2**2
DASH = 5.0
GAP = 12.0

def fall_time(h):  # time to fall from height h to 0 under G_DN
    return math.sqrt(2*h/G_DN)

def jump_only():
    return V*(T1 + fall_time(H1))

def jump_dash():
    return jump_only() + DASH  # dash at apex, gravity suspended

def jump_dj():
    # double jump at first apex: rises 1.6 from 2.2 -> 3.8, then falls 3.8
    return V*(T1 + T2 + fall_time(H1+H2))

def jump_dj_dash(dj_time=None, dash_after_dj=0.0):
    # default: double jump at first apex, air dash right after double jump apex
    return jump_dj() + DASH

def numeric(use_dj, use_dash, dt=1/6000):
    t = 0.0; x = 0.0; y = 0.0; vy = V1; g = G_UP
    dj_done = False; dash_left = 0.0; dash_used = False; saved_vy = 0.0
    apex1 = False
    while True:
        # decide actions at step start
        if vy <= 0 and not apex1 and t > 0:
            apex1 = True
        if use_dj and not dj_done and apex1:
            vy = V2; g = G2_UP; dj_done = True; apex2_pending = True
        if use_dash and not dash_used and ((dj_done and vy <= 0) or (not use_dj and apex1)):
            dash_used = True; dash_left = 0.18; saved_vy = vy
        # integrate
        if dash_left > 0:
            x += (V + DASH/0.18) * dt
            dash_left -= dt
            if dash_left <= 1e-12:
                vy = saved_vy
        else:
            x += V * dt
            y += vy * dt
            if vy > 0:
                vy -= g * dt
            else:
                vy -= G_DN * dt
        t += dt
        if y <= 0 and t > 0.05:
            return x, t

res = {
  "constants": {"g_up": round(G_UP,3), "v_launch": round(V1,3), "g_down": G_DN, "dj_launch": round(V2,3), "dj_g_up": round(G2_UP,3)},
  "analytic": {
    "single_jump": round(jump_only(),3),
    "jump_air_dash": round(jump_dash(),3),
    "jump_double_jump": round(jump_dj(),3),
    "jump_double_jump_air_dash": round(jump_dj_dash(),3),
  },
  "numeric_6000hz": {
    "single_jump": round(numeric(False, False)[0],3),
    "jump_air_dash": round(numeric(False, True)[0],3),
    "jump_double_jump": round(numeric(True, False)[0],3),
    "jump_double_jump_air_dash": round(numeric(True, True)[0],3),
  },
}
a = res["analytic"]
res["gap_m"] = GAP
res["shortfall_without_double_jump_m"] = round(GAP - a["jump_air_dash"], 3)
res["margin_with_double_jump_m"] = round(a["jump_double_jump_air_dash"] - GAP, 3)
res["needs_double_jump"] = a["jump_air_dash"] < GAP
res["within_reach_with_double_jump"] = a["jump_double_jump_air_dash"] >= GAP
res["double_jump_without_dash_reaches"] = a["jump_double_jump"] >= GAP
print(json.dumps(res, indent=2))
