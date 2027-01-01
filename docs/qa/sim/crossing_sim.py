#!/usr/bin/env python3
"""Static trajectory sim for the Sector 2 G2 and Sector 3 wall-run crossings.

Reproduces ThirdPersonPlayerController.Update order at a fixed dt, with the
MovementTuning.asset values at 9674c12, and the placed geometry from
Sector2FoundryBootstrap.BuildRoute and Sector3ApproachBootstrap.WallRunGate.

Player position is the transform position. The CharacterController centre is
(0,0,0), height 1.8, radius 0.35, so the feet are 0.9 m below the position.
"""
import math
import sys

DT = 1.0 / 240.0

# MovementTuning.asset
RUN = 8.0
ACCEL = 40.0
DECEL = 50.0
JUMP_H = 2.2
TTA = 0.38
JUMP_V = 2.0 * JUMP_H / TTA                 # 11.579
G_UP = 2.0 * JUMP_H / (TTA * TTA)           # 30.471
G_DOWN = 45.0
JUMP_CUT = 0.5
COYOTE = 0.12
DASH_SPEED = 5.0 / 0.18
DASH_TIME = 0.18
DJ_V = 9.875
WR_MAX = 1.6
WR_SPEED = 8.5
WR_DRIFT = 1.2
WR_DETECT = 0.6
WJ_AWAY = 6.0
RADIUS = 0.35
HALF_H = 0.9


class Box:
    """Axis-aligned box. solid walls/floors."""
    def __init__(self, name, x0, x1, y0, y1, z0, z1, floor=False, wallrun=False):
        self.name, self.x0, self.x1 = name, x0, x1
        self.y0, self.y1, self.z0, self.z1 = y0, y1, z0, z1
        self.floor, self.wallrun = floor, wallrun


class OBox:
    """Deck rotated about Y by heading degrees, like Sector3ApproachBootstrap.Deck."""
    def __init__(self, name, cx, cy_top, cz, w, l, heading, thick=0.5):
        self.name = name
        self.cx, self.cz = cx, cz
        self.top, self.bottom = cy_top, cy_top - thick
        self.hw, self.hl = w / 2.0, l / 2.0
        a = math.radians(heading)
        self.c, self.s = math.cos(a), math.sin(a)
        self.floor = True
        self.wallrun = False

    def local(self, x, z):
        dx, dz = x - self.cx, z - self.cz
        lx = dx * self.c - dz * self.s
        lz = dx * self.s + dz * self.c
        return lx, lz

    def contains_xz(self, x, z, grow=0.0):
        lx, lz = self.local(x, z)
        return abs(lx) <= self.hw + grow and abs(lz) <= self.hl + grow


def inside_box_xz(b, x, z, grow=0.0):
    return b.x0 - grow <= x <= b.x1 + grow and b.z0 - grow <= z <= b.z1 + grow


class Sim:
    def __init__(self, solids, floors, fall_y, double_jump=True, acrobatics=True):
        self.solids = solids          # boxes that block horizontally (walls, dividers)
        self.floors = floors          # walkable tops
        self.fall_y = fall_y
        self.double_jump = double_jump
        self.acrobatics = acrobatics
        self.log = []

    def reset(self, p):
        self.p = list(p)
        self.v = [0.0, 0.0, 0.0]
        self.grounded = True
        self.coyote = COYOTE
        self.dj_used = False
        self.air_dash = 1
        self.dash_cd = 0.0
        self.dashing = False
        self.dash_t = 0.0
        self.reattach_t = 0.0
        self.reattach_block = None
        self.dash_dir = (0.0, 0.0)
        self.pre_dash_vy = 0.0
        self.pre_dash_planar = 0.0
        self.wall = False
        self.wall_t = 0.0
        self.wall_n = (0.0, 0.0)
        self.wall_dir = (0.0, 0.0)
        self.wall_name = None
        self.facing = (0.0, 1.0)
        self.cut = False
        self.dead = False
        self.t = 0.0
        self.events = []

    # ---------- geometry queries ----------
    def feet(self):
        return self.p[1] - HALF_H

    def support(self):
        """Return floor top if the capsule stands on a floor at this xz."""
        x, z = self.p[0], self.p[2]
        best = None
        for f in self.floors:
            if isinstance(f, OBox):
                hit = f.contains_xz(x, z, RADIUS * 0.0)
            else:
                hit = inside_box_xz(f, x, z)
            if hit:
                ft = f.top if isinstance(f, OBox) else f.y1
                if best is None or ft > best:
                    # only count floors not far above the feet
                    if (f.top if isinstance(f, OBox) else f.y1) <= self.feet() + 0.35:
                        best = ft
        return best

    def blocked_horiz(self, x, z, yfeet, yhead):
        for b in self.solids:
            if yhead <= b.y0 or yfeet >= b.y1:
                continue
            # circle vs AABB
            cx = min(max(x, b.x0), b.x1)
            cz = min(max(z, b.z0), b.z1)
            if (x - cx) ** 2 + (z - cz) ** 2 < RADIUS * RADIUS - 1e-9:
                return b
        return None

    def find_wall(self):
        """Side rays along facing right/left, as TryFindWall does."""
        if not self.acrobatics:
            return None
        fx, fz = self.facing
        right = (fz, -fx)  # Unity right of forward (fx, fz) is (fz, -fx)? right = (fz, -fx) yes for y-up
        for d in (right, (-right[0], -right[1])):
            start = (self.p[0] + d[0] * (RADIUS + 0.02), self.p[2] + d[1] * (RADIUS + 0.02))
            hit = self.ray(start, d, WR_DETECT)
            if hit is not None:
                return hit
        return None

    def ray(self, start, d, dist):
        best = None
        for b in self.solids:
            if not b.wallrun:
                continue
            # ray vs AABB in xz, vertical overlap of ray height
            ry = self.p[1] + 1.0
            if ry < b.y0 or ry > b.y1:
                continue
            tmin, tmax = 0.0, dist
            ok = True
            for o, dd, lo, hi in ((start[0], d[0], b.x0, b.x1), (start[1], d[1], b.z0, b.z1)):
                if abs(dd) < 1e-9:
                    if o < lo or o > hi:
                        ok = False
                        break
                else:
                    t1, t2 = (lo - o) / dd, (hi - o) / dd
                    if t1 > t2:
                        t1, t2 = t2, t1
                    tmin = max(tmin, t1)
                    tmax = min(tmax, t2)
                    if tmin > tmax:
                        ok = False
                        break
            if not ok:
                continue
            # normal: axis of entry
            n = self.entry_normal(start, d, b)
            if best is None or tmin < best[0]:
                best = (tmin, n, b.name)
        return best

    def entry_normal(self, start, d, b):
        # choose the face whose plane is hit first
        cands = []
        if abs(d[0]) > 1e-9:
            for plane, nx in ((b.x0, -1.0), (b.x1, 1.0)):
                t = (plane - start[0]) / d[0]
                if t >= -1e-6:
                    z = start[1] + d[1] * t
                    if b.z0 - 1e-6 <= z <= b.z1 + 1e-6 and d[0] * nx < 0:
                        cands.append((t, (nx, 0.0)))
        if abs(d[1]) > 1e-9:
            for plane, nz in ((b.z0, -1.0), (b.z1, 1.0)):
                t = (plane - start[1]) / d[1]
                if t >= -1e-6:
                    x = start[0] + d[0] * t
                    if b.x0 - 1e-6 <= x <= b.x1 + 1e-6 and d[1] * nz < 0:
                        cands.append((t, (0.0, nz)))
        if not cands:
            return (-d[0], -d[1])
        cands.sort(key=lambda c: c[0])
        return cands[0][1]

    def wall_still(self):
        n = self.wall_n
        d = (-n[0], -n[1])
        start = (self.p[0] + d[0] * (RADIUS + 0.02), self.p[2] + d[1] * (RADIUS + 0.02))
        hit = self.ray(start, d, WR_DETECT)
        return hit is not None

    # ---------- step ----------
    def step(self, inp):
        """inp: dict move=(x,z) world wish dir or None, jump_pressed, jump_held, dash_pressed."""
        dt = DT
        self.t += dt
        # grounded update
        if self.grounded:
            self.coyote = COYOTE
            self.dj_used = False
            self.air_dash = 1
            if self.v[1] < 0:
                self.v[1] = -2.0
            self.wall = False
        else:
            self.coyote -= dt
            if self.reattach_t > 0:
                self.reattach_t -= dt
        self.dash_cd -= dt

        wish = inp.get("move")
        if self.dashing:
            self.dash_t += dt
            self.v[0] = self.dash_dir[0] * DASH_SPEED
            self.v[2] = self.dash_dir[1] * DASH_SPEED
            self.v[1] = 0.0
            if self.dash_t >= DASH_TIME:
                self.dashing = False
                if wish is not None:
                    resume = max(self.pre_dash_planar, RUN)
                    self.v[0] = self.dash_dir[0] * resume
                    self.v[2] = self.dash_dir[1] * resume
                else:
                    self.v[0] = self.v[2] = 0.0
                if not self.grounded:
                    self.v[1] = self.pre_dash_vy
            self.move(dt)
            self.after()
            return

        if self.wall:
            self.wall_t += dt
            self.v[0] = self.wall_dir[0] * WR_SPEED
            self.v[2] = self.wall_dir[1] * WR_SPEED
            self.v[1] = -WR_DRIFT
            if (not self.wall_still()) or self.wall_t >= WR_MAX or self.grounded:
                self.wall = False
                self.events.append((round(self.t, 3), "wall detach", self.wall_name, self.pos()))
            if inp.get("jump_pressed"):
                self.wall_jump()
            self.move(dt)
            self.after()
            return

        # dash
        if inp.get("dash_pressed") and self.dash_cd <= 0:
            if self.grounded or self.air_dash > 0:
                d = wish if wish is not None else self.facing
                L = math.hypot(*d)
                d = (d[0] / L, d[1] / L)
                self.dashing = True
                self.dash_t = 0.0
                self.dash_dir = d
                self.dash_cd = 0.45
                self.pre_dash_vy = self.v[1]
                self.pre_dash_planar = math.hypot(self.v[0], self.v[2])
                if not self.grounded:
                    self.air_dash -= 1
                self.v = [d[0] * DASH_SPEED, 0.0, d[1] * DASH_SPEED]
                self.move(dt)
                self.after()
                return

        # jump
        if inp.get("jump_pressed"):
            if self.coyote > 0:
                self.v[1] = JUMP_V
                self.coyote = 0
                self.cut = False
                self.grounded = False
            elif self.double_jump and not self.dj_used:
                self.v[1] = DJ_V
                self.dj_used = True
                self.cut = False

        # air / ground move
        target = (0.0, 0.0) if wish is None else (wish[0] * RUN, wish[1] * RUN)
        planar = (self.v[0], self.v[2])
        rate = ACCEL if (target[0] ** 2 + target[1] ** 2) > (planar[0] ** 2 + planar[1] ** 2) else DECEL
        nx = move_towards(planar[0], target[0], rate * dt)
        nz = move_towards(planar[1], target[1], rate * dt)
        self.v[0], self.v[2] = nx, nz

        # wall run start
        if (not self.grounded) and wish is not None and self.acrobatics:
            hit = self.find_wall()
            if hit is not None and self.reattach_t > 0 and hit[2] == self.reattach_block:
                hit = None
            if hit is not None:
                self.wall = True
                self.wall_t = 0.0
                self.wall_n = hit[1]
                self.wall_name = hit[2]
                along = (-hit[1][1], hit[1][0])  # cross(up, n) in xz: (n.z, -n.x)? 
                # Unity Cross(up, n) = (up.y*n.z - up.z*n.y, ..., up.x*n.y - up.y*n.x) = (n.z, 0, -n.x)
                along = (hit[1][1], -hit[1][0])
                if along[0] * self.facing[0] + along[1] * self.facing[1] < 0:
                    along = (-along[0], -along[1])
                self.wall_dir = along
                self.air_dash = 1
                self.events.append((round(self.t, 3), "wall attach", hit[2], self.pos()))

        # gravity
        if not (self.grounded and self.v[1] <= 0):
            if (not inp.get("jump_held", True)) and self.v[1] > 0 and not self.cut:
                self.v[1] *= JUMP_CUT
                self.cut = True
            g = G_UP if self.v[1] > 0 else G_DOWN
            self.v[1] -= g * dt

        self.move(dt)
        if wish is not None:
            self.facing = wish
        elif math.hypot(self.v[0], self.v[2]) > 0.22:
            L = math.hypot(self.v[0], self.v[2])
            self.facing = (self.v[0] / L, self.v[2] / L)
        self.after()

    def wall_jump(self):
        tx, tz = self.wall_dir
        nx, nz = self.wall_n
        self.v[0] = nx * WJ_AWAY + tx * WR_SPEED
        self.v[2] = nz * WJ_AWAY + tz * WR_SPEED
        self.v[1] = JUMP_V
        self.reattach_block = self.wall_name
        self.reattach_t = 0.25
        self.cut = False
        self.wall = False
        self.events.append((round(self.t, 3), "wall jump", self.wall_name, self.pos(),
                            "v=(%.2f, %.2f, %.2f)" % tuple(self.v)))

    def resolve_xz(self):
        for b in self.solids:
            yfeet = self.p[1] - HALF_H
            yhead = self.p[1] + HALF_H
            if yhead <= b.y0 + 1e-4 or yfeet >= b.y1 - 1e-4:
                continue
            x, z = self.p[0], self.p[2]
            cx = min(max(x, b.x0), b.x1)
            cz = min(max(z, b.z0), b.z1)
            dx, dz = x - cx, z - cz
            d2 = dx * dx + dz * dz
            if d2 >= RADIUS * RADIUS:
                continue
            if d2 > 1e-12:
                d = math.sqrt(d2)
                push = RADIUS - d
                self.p[0] += dx / d * push
                self.p[2] += dz / d * push
                nx, nz = dx / d, dz / d
            else:
                # centre inside the box: push out through the nearest face
                pens = [(x - b.x0, -1, 0), (b.x1 - x, 1, 0), (z - b.z0, 0, -1), (b.z1 - z, 0, 1)]
                pen, nx, nz = min(pens, key=lambda t: t[0])
                self.p[0] += nx * (pen + RADIUS)
                self.p[2] += nz * (pen + RADIUS)
            vn = self.v[0] * nx + self.v[2] * nz
            if vn < 0:
                self.v[0] -= vn * nx
                self.v[2] -= vn * nz

    def move(self, dt):
        prev_feet = self.p[1] - HALF_H
        self.p[0] += self.v[0] * dt
        self.p[2] += self.v[2] * dt
        self.resolve_xz()
        newy = self.p[1] + self.v[1] * dt
        landed = False
        if self.v[1] <= 0.0:
            top = None
            for f in self.floors:
                ft = f.top if isinstance(f, OBox) else f.y1
                hit = f.contains_xz(self.p[0], self.p[2], RADIUS) if isinstance(f, OBox) else inside_box_xz(f, self.p[0], self.p[2], RADIUS)
                if not hit:
                    continue
                new_feet = newy - HALF_H
                if prev_feet >= ft - 0.06 and new_feet <= ft + 0.02:
                    if top is None or ft > top:
                        top = ft
                        self.land_name = f.name
            if top is not None:
                newy = top + HALF_H
                self.v[1] = 0.0
                landed = True
        self.p[1] = newy
        if landed:
            if not self.grounded:
                self.events.append((round(self.t, 3), "land", self.land_name, self.pos()))
            self.grounded = True
        else:
            if self.grounded:
                sup = self.support_here()
                if sup is None or (self.p[1] - HALF_H) - sup > 0.06:
                    self.grounded = False

    def support_here(self):
        best = None
        for f in self.floors:
            ft = f.top if isinstance(f, OBox) else f.y1
            hit = f.contains_xz(self.p[0], self.p[2], RADIUS) if isinstance(f, OBox) else inside_box_xz(f, self.p[0], self.p[2], RADIUS)
            if hit and ft <= self.feet() + 0.08:
                if best is None or ft > best:
                    best = ft
        return best

    def after(self):
        if self.p[1] < self.fall_y:
            self.dead = True

    def pos(self):
        return "(%.2f, %.2f, %.2f)" % tuple(self.p)


def move_towards(cur, tgt, d):
    if abs(tgt - cur) <= d:
        return tgt
    return cur + math.copysign(d, tgt - cur)


# ---------------- geometry ----------------

def g2_world():
    solids = [
        # left wall: inner face x=-2, extends +X to -1.5, z 186..198, y -2..8
        Box("G2_left", -2.0, -1.5, -2.0, 8.0, 186.0, 198.0, wallrun=True),
        # right wall: inner face x=+2, extends +X to 2.5, z 194..208
        Box("G2_right", 2.0, 2.5, -2.0, 8.0, 194.0, 208.0, wallrun=True),
        # dividers, collider x 0..2 from pivot, y -6..12, z +/-0.25
        Box("G2_div1", 1.0, 3.0, -6.0, 12.0, 189.75, 190.25),
        Box("G2_div2", -1.0, 1.0, -6.0, 12.0, 197.75, 198.25),
    ]
    floors = [
        Box("arrival", -4.0, 4.0, -0.5, 0.0, 180.0, 188.0, floor=True),
        Box("G2_landing", -3.75, 3.75, -0.5, 0.0, 208.0, 216.0, floor=True),
    ]
    return solids, floors


def s3_world():
    solids = [
        Box("S3_left", -15.45, -14.95, -37.0, -27.0, 13.4, 21.4, wallrun=True),
        Box("S3_right", -18.95, -18.45, -39.0, -29.0, 11.2, 19.2, wallrun=True),
    ]
    floors = [
        OBox("C2", -8.69, -32.0, 22.37, 4, 6, 241.6),
        OBox("T3_Lane", -13.97, -32.0, 19.52, 4, 4, 229.6),
        OBox("T3_Land", -19.59, -40.0, 13.87, 4, 6, 208.1),
        OBox("S3_C_Land", -19.59, -40.0, 13.87, 4, 6, 208.1),
        OBox("R2_Deck", -22.42, -40.0, 8.57, 12, 12, 186.5),
    ]
    return solids, floors
