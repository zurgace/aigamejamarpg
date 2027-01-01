#!/usr/bin/env python3
"""Procedurally build the Sector 1 Skybridge modular kit in Blender 5.3.1.
Run headless:
  blender -b --factory-startup --python-exit-code 1 -P build_sector1_kit.py
All pieces snap to the 2 m module grid (1 Blender unit = 1 m).
Unity URP conversion via export_kit.py: Blender (x, y, z) -> Unity (x, z, -y).
So Blender +X = Unity +X (right), Blender -Y = Unity +Z (forward), Blender +Z = Unity +Y (up).
"""
import math
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector, Matrix

SRC = Path(__file__).resolve().parent
ROOT = SRC.parent
TEX = SRC / "textures"
BLEND_OUT = SRC / "sector1_skybridge_kit.blend"

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.name = "Sector1_Skybridge_Kit"
scene.unit_settings.system = "METRIC"
scene.unit_settings.scale_length = 1.0
scene.unit_settings.length_unit = "METERS"

# ---------------- Shared URP-friendly PBR Material (1 material for entire kit!) ----------------
def load_img(name, colorspace="sRGB"):
    img = bpy.data.images.load(str(TEX / name), check_existing=True)
    img.colorspace_settings.name = colorspace
    img.pack()
    return img

img_alb = load_img("s1_kit_atlas_albedo.png", "sRGB")
img_met = load_img("s1_kit_atlas_metallic.png", "Non-Color")
img_rgh = load_img("s1_kit_atlas_roughness.png", "Non-Color")
img_emi = load_img("s1_kit_atlas_emission.png", "sRGB")

mat = bpy.data.materials.new("M_S1_KitAtlas")
mat.use_nodes = True
nt = mat.node_tree
bsdf = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
uvn = nt.nodes.new("ShaderNodeUVMap")
uvn.uv_map = "UVMap"

def link_tex(img, socket_name, x, y):
    t = nt.nodes.new("ShaderNodeTexImage")
    t.image = img
    t.location = (x, y)
    nt.links.new(uvn.outputs["UV"], t.inputs["Vector"])
    nt.links.new(t.outputs["Color"], bsdf.inputs[socket_name])
    return t

link_tex(img_alb, "Base Color", -400, 300)
link_tex(img_met, "Metallic", -400, 50)
link_tex(img_rgh, "Roughness", -400, -200)
link_tex(img_emi, "Emission Color", -400, -450)
bsdf.inputs["Emission Strength"].default_value = 2.4

# Swappable per-girl accent material for s1_boss_banner_frame (character-neutral default gold/white)
mat_swap = bpy.data.materials.new("M_S1_GirlAccent_Swappable")
mat_swap.use_nodes = True
bsdf_s = next(n for n in mat_swap.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
bsdf_s.inputs["Base Color"].default_value = (0.85, 0.86, 0.88, 1.0)
bsdf_s.inputs["Metallic"].default_value = 0.25
bsdf_s.inputs["Roughness"].default_value = 0.45
bsdf_s.inputs["Emission Color"].default_value = (0.79, 0.64, 0.36, 1.0)
bsdf_s.inputs["Emission Strength"].default_value = 0.6

# ---------------- World Sky Setup matching skybox_sector1_skybridge_v2.jpg ----------------
world = bpy.data.worlds.new("W_Sector1_Skybridge")
scene.world = world
world.use_nodes = True
wn = world.node_tree.nodes
wl = world.node_tree.links
wn.clear()
w_out = wn.new("ShaderNodeOutputWorld")
w_bg = wn.new("ShaderNodeBackground")
w_bg.inputs["Strength"].default_value = 1.0
w_tc = wn.new("ShaderNodeTexCoord")
w_sep = wn.new("ShaderNodeSeparateXYZ")
w_ramp = wn.new("ShaderNodeValToRGB")
cr = w_ramp.color_ramp
cr.elements[0].position = 0.0
cr.elements[0].color = (0.706, 0.384, 0.298, 1.0)  # #B4624C horizon haze
e1 = cr.elements.new(0.25)
e1.color = (0.620, 0.322, 0.259, 1.0)              # #9E5242 mid sky
cr.elements[1].position = 0.75
cr.elements[1].color = (0.494, 0.251, 0.200, 1.0)  # #7E4033 upper sky
wl.new(w_tc.outputs["Generated"], w_sep.inputs["Vector"])
wl.new(w_sep.outputs["Z"], w_ramp.inputs["Fac"])
wl.new(w_ramp.outputs["Color"], w_bg.inputs["Color"])
wl.new(w_bg.outputs["Background"], w_out.inputs["Surface"])

# ---------------- Atlas UV cell lookup (4 cols x 2 rows, Blender V=0 bottom, V=1 top) ----------------
# PIL row 0 -> Blender V 0.5..1.0; PIL row 1 -> Blender V 0.0..0.5
CELLS = {
    "steel":     (0, 1),  # col 0, top row -> V 0.5..1.0
    "steel_dk":  (1, 1),  # col 1, top row
    "hex":       (2, 1),  # col 2, top row
    "under":     (3, 1),  # col 3, top row
    "gold":      (0, 0),  # col 0, bottom row -> V 0.0..0.5
    "cyan":      (1, 0),  # col 1, bottom row
    "purple":    (2, 0),  # col 2, bottom row (ONLY C20, C21, C23!)
    "backdrop":  (3, 0),  # col 3, bottom row
}

# v2 atlas is 1024x768 (4 cols x 3 rows). v1 cells keep their pixel content:
#   v1 top row (PIL 0..256)   -> V 0.6667..1.0
#   v1 bottom row (PIL 256..512) -> V 0.3333..0.6667
#   new filigree trim row (PIL 512..768) -> V 0.0..0.3333
def cell_uv_bounds(name):
    col, brow = CELLS[name]
    pad_u, pad_v = 0.012, 0.016
    u0 = col * 0.25 + pad_u
    u1 = (col + 1) * 0.25 - pad_u
    if brow == 1:
        v0, v1 = 2.0 / 3.0 + pad_v, 1.0 - pad_v
    else:
        v0, v1 = 1.0 / 3.0 + pad_v, 2.0 / 3.0 - pad_v
    return u0, u1, v0, v1

# Filigree trim bands (band 0 = diamond chain ... band 3 = fine seam), tileable along U.
FILI_BANDS = {0: (0.25, 1.0 / 3.0), 1: (1.0 / 6.0, 0.25), 2: (1.0 / 12.0, 1.0 / 6.0), 3: (0.0, 1.0 / 12.0)}
FILI_TILE_M = 1.0  # one 64 px motif repeat per metre

def map_filigree(faces, uv_layer, band, axis):
    """Map trim faces so the motif runs along `axis` ('x' or 'y') at FILI_TILE_M metres per repeat."""
    vb0, vb1 = FILI_BANDS[band]
    pad = 0.004
    vb0, vb1 = vb0 + pad, vb1 - pad
    ai = 0 if axis == 'x' else 1
    for f in faces:
        n = f.normal
        across_is_z = abs(n[2]) < 0.5  # vertical faces: across = z; flat faces: across = other horizontal axis
        vals = []
        for loop in f.loops:
            co = loop.vert.co
            vals.append(co.z if across_is_z else co[1 - ai])
        tmin, tmax = min(vals), max(vals)
        tr = max(tmax - tmin, 1e-6)
        for loop, t in zip(f.loops, vals):
            along = loop.vert.co[ai]
            frac = (t - tmin) / tr
            loop[uv_layer].uv = (along / FILI_TILE_M, vb0 + frac * (vb1 - vb0))

def map_faces_to_cell(faces, uv_layer, cell_name):
    u0, u1, v0, v1 = cell_uv_bounds(cell_name)
    du, dv = u1 - u0, v1 - v0
    for f in faces:
        n = f.normal
        ax = max(range(3), key=lambda i: abs(n[i]))
        coords = []
        for loop in f.loops:
            co = loop.vert.co
            if ax == 0:
                p, q = co.y, co.z
            elif ax == 1:
                p, q = co.x, co.z
            else:
                p, q = co.x, co.y
            coords.append((p, q))
        ps = [c[0] for c in coords]
        qs = [c[1] for c in coords]
        pmin, pmax = min(ps), max(ps)
        qmin, qmax = min(qs), max(qs)
        pr = max(pmax - pmin, 1e-5)
        qr = max(qmax - qmin, 1e-5)
        for loop, (p, q) in zip(f.loops, coords):
            lu = u0 + ((p - pmin) / pr) * du
            lv = v0 + ((q - qmin) / qr) * dv
            loop[uv_layer].uv = (lu, lv)

# ---------------- BMesh Geometry Helpers ----------------
def add_box(bm, uv, x0, x1, y0, y1, z0, z1, cell="steel", mat_idx=0):
    if x1 <= x0 or y1 <= y0 or z1 <= z0:
        return []
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    cx, cy, cz = (x0 + x1) * 0.5, (y0 + y1) * 0.5, (z0 + z1) * 0.5
    sx, sy, sz = (x1 - x0), (y1 - y0), (z1 - z0)
    for v in verts:
        v.co = Vector((cx + v.co.x * sx, cy + v.co.y * sy, cz + v.co.z * sz))
    faces = list({f for v in verts for f in v.link_faces})
    for f in faces:
        f.material_index = mat_idx
    if uv is not None:
        bm.normal_update()
        map_faces_to_cell(faces, uv, cell)
    return faces

def add_prism_y(bm, uv, pts_xz_y0, pts_xz_y1, y0, y1, cell="steel", mat_idx=0):
    """Extrude a closed polygon from y0 to y1 (pts_xz are [(x,z), ...] CCW)."""
    n = len(pts_xz_y0)
    v0 = [bm.verts.new((x, y0, z)) for (x, z) in pts_xz_y0]
    v1 = [bm.verts.new((x, y1, z)) for (x, z) in pts_xz_y1]
    faces = []
    faces.append(bm.faces.new(list(reversed(v0))))
    faces.append(bm.faces.new(v1))
    for i in range(n):
        j = (i + 1) % n
        faces.append(bm.faces.new((v0[i], v0[j], v1[j], v1[i])))
    for f in faces:
        f.material_index = mat_idx
    bmesh.ops.recalc_face_normals(bm, faces=faces)
    if uv is not None:
        map_faces_to_cell(faces, uv, cell)
    return faces

def add_cyl(bm, uv, cx, cy, z0, z1, r0, r1=None, segs=12, cell="steel", mat_idx=0):
    if r1 is None:
        r1 = r0
    res = bmesh.ops.create_cone(
        bm, cap_ends=True, cap_tris=False, segments=segs,
        radius1=r0, radius2=r1, depth=z1 - z0,
        matrix=Matrix.Translation((cx, cy, (z0 + z1) * 0.5)),
    )
    verts = res["verts"]
    faces = list({f for v in verts for f in v.link_faces})
    for f in faces:
        f.material_index = mat_idx
    bmesh.ops.recalc_face_normals(bm, faces=faces)
    if uv is not None:
        map_faces_to_cell(faces, uv, cell)
    return faces

def add_railing_geom(bm, uv, x_pos, y0, y1, z_base=0.0, detail=True):
    """Low sci-fi railing along Y at x_pos, height 1.0 m."""
    # Top rail + cyan strip
    add_box(bm, uv, x_pos - 0.08, x_pos + 0.08, y0, y1, z_base + 0.90, z_base + 1.00, "steel")
    if detail:
        add_box(bm, uv, x_pos - 0.04, x_pos + 0.04, y0, y1, z_base + 0.84, z_base + 0.90, "cyan")
        add_box(bm, uv, x_pos - 0.06, x_pos + 0.06, y0, y1, z_base + 0.42, z_base + 0.50, "gold")
    # Posts every 2 m
    span = y1 - y0
    n_posts = max(2, int(round(span / 2.0)) + 1)
    if not detail:
        n_posts = 2
    for i in range(n_posts):
        py = y0 + 0.12 + (span - 0.24) * (i / max(1, n_posts - 1))
        add_box(bm, uv, x_pos - 0.10, x_pos + 0.10, py - 0.10, py + 0.10, z_base, z_base + 0.96, "steel_dk")
    # Kick curb
    add_box(bm, uv, x_pos - 0.12, x_pos + 0.12, y0, y1, z_base, z_base + 0.16, "hex")


# ==============================================================================
# v2 DETAIL PASS: filigree trim ribbons, panel insets, hex heat-tile relief,
# rail/pillar chamfers, printer & gate greebles. Runs inside each piece builder's
# local coordinates, BEFORE the piece is moved to its layout slot, so pivots,
# snap points and footprints stay identical to v1.
# ==============================================================================
DETAIL = {"lod": 0}

def _tri_count(bm):
    return sum(max(len(f.verts) - 2, 0) for f in bm.faces)

def filigree_ribbon(bm, uv, x0, x1, y0, y1, z0, z1, band=0, axis='y'):
    faces = add_box(bm, uv, x0, x1, y0, y1, z0, z1, "gold")
    if uv is not None and faces:
        bm.normal_update()
        map_filigree(faces, uv, band, axis)
    return faces

def hex_relief(bm, uv, cx, cy, z_base, r=0.42, depth=0.05, cell="steel_dk"):
    """Shallow hexagonal heat-tile boss hanging from an underside (z_base downward)."""
    pts_top = []
    seg = 6
    vb, vt = [], []
    for k in range(seg):
        a = math.radians(60 * k + 30)
        x, y = cx + r * math.cos(a), cy + r * math.sin(a)
        vt.append(bm.verts.new((x, y, z_base + 0.005)))
        vb.append(bm.verts.new((cx + (x - cx) * 0.82, cy + (y - cy) * 0.82, z_base - depth)))
    faces = [bm.faces.new(list(reversed(vb)))]
    for k in range(seg):
        j = (k + 1) % seg
        faces.append(bm.faces.new((vb[k], vb[j], vt[j], vt[k])))
    for f in faces:
        f.material_index = 0
    bmesh.ops.recalc_face_normals(bm, faces=faces)
    if uv is not None:
        map_faces_to_cell(faces, uv, cell)
    return faces

def panel_inset(bm, uv, x0, x1, y0, y1, z0, z1, cell="steel_dk"):
    return add_box(bm, uv, x0, x1, y0, y1, z0, z1, cell)

def chamfer_edges(bm, min_len, offset, zmin=None, zmax=None, limit=40):
    sharp = [e for e in bm.edges
             if len(e.link_faces) == 2 and e.calc_face_angle(0.0) > 0.9 and e.calc_length() >= min_len]
    if zmin is not None:
        sharp = [e for e in sharp if min(e.verts[0].co.z, e.verts[1].co.z) >= zmin]
    if zmax is not None:
        sharp = [e for e in sharp if max(e.verts[0].co.z, e.verts[1].co.z) <= zmax]
    sharp = sharp[:limit]
    if sharp:
        bmesh.ops.bevel(bm, geom=sharp, offset=offset, offset_type='OFFSET', segments=1,
                        profile=0.5, affect='EDGES', clamp_overlap=True)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))


def hex_plate(bm, uv, cx, cy, z, r=0.40, cell="hex"):
    """Flat hexagonal heat-tile plate on an underside plane (zero thickness, faces down)."""
    vs = [bm.verts.new((cx + r * math.cos(math.radians(60 * k + 30)), cy + r * math.sin(math.radians(60 * k + 30)), z)) for k in range(6)]
    f = bm.faces.new(list(reversed(vs)))
    f.material_index = 0
    bmesh.ops.recalc_face_normals(bm, faces=[f])
    if f.normal.z > 0:
        f.normal_flip()
    if uv is not None:
        map_faces_to_cell([f], uv, cell)
    return [f]

LANE_TILES = {"s1_c1_deck_tile_2x2", "s1_c2_lane_open_4x8", "s1_a1_lane_railed_4x8", "s1_a6_lane_short_4x4",
              "s1_a4_lane_broken_end_4x8", "s1_a5_lane_collapse_side_4x8", "s1_c3_ramp_gentle_4x8",
              "s1_c4_ramp_pad_2x3", "s1_pocket_widen_4to12"}

def d_straight_lane(bm, uv, y0, y1, half_w, lod, hex_rows=True, sides=(-1, 1), skip_side_y=None):
    """Filigree seam lines beside the cyan lane strips, side panel insets, underside hex relief."""
    for sgn in (-1, 1):
        xa, xb = sorted((sgn * 1.56, sgn * 1.64))
        filigree_ribbon(bm, uv, xa, xb, y0 + 0.05, y1 - 0.05, -0.004, 0.011, band=0 if lod == 0 else 3, axis='y')
    if lod != 0:
        return
    # Cross seams (break repetition, trick #17) in fine-seam band
    yy = y0 + 2.0
    step = 4.0 if (y1 - y0) > 6.0 else 2.0
    while yy < y1 - 0.5:
        filigree_ribbon(bm, uv, -1.34, 1.34, yy - 0.03, yy + 0.03, -0.003, 0.0105, band=3, axis='x')
        yy += step
    # Side fascia: gold filigree seam line along each long side (flush, 4 mm proud -> kept inside by using the
    # lower fascia band) and dark panel breaks every 2 m.
    for sgn in sides:
        xa, xb = sorted((sgn * (half_w - 0.004), sgn * half_w))
        filigree_ribbon(bm, uv, xa, xb, y0 + 0.05, y1 - 0.05, -0.30, -0.22, band=2, axis='y')
        yy = y0 + 1.9
        while yy < y1 - 0.5:
            panel_inset(bm, uv, xa, xb, yy - 0.03, yy + 0.03, -0.46, -0.16, "hex")
            yy += 4.0
    if hex_rows:
        yy = y0 + 1.0
        xs = (-1.0, 1.0) if sides == () else (-1.0, 0.0, 1.0)
        while yy <= y1 - 0.9:
            for hx in xs:
                hex_relief(bm, uv, hx, yy, -0.50, r=0.40, depth=0.05)
            yy += 2.0

def d_rails(bm, uv, lod):
    # Gold filigree line along the top rail outer faces + chamfer rail tops
    pass

def apply_v2_detail(bm, uv, name):
    lod = DETAIL["lod"]
    if name.startswith("s1_bg_"):
        return
    if name in ("s1_c2_lane_open_4x8", "s1_a1_lane_railed_4x8"):
        d_straight_lane(bm, uv, -4.0, 4.0, 2.0, lod, sides=() if name.startswith("s1_a1") else (-1, 1))
    elif name == "s1_a6_lane_short_4x4":
        d_straight_lane(bm, uv, -2.0, 2.0, 2.0, lod, hex_rows=False)
        if lod == 0:
            for hx in (-0.9, 0.9):
                hex_plate(bm, uv, hx, 0.0, -0.5)
    elif name == "s1_a4_lane_broken_end_4x8":
        d_straight_lane(bm, uv, -4.0, 1.5, 2.0, lod, hex_rows=False)
        if lod == 0:
            for yy in (-3.0, -1.0):
                for hx in (-1.0, 0.0, 1.0):
                    hex_plate(bm, uv, hx, yy, -0.5)
    elif name == "s1_a5_lane_collapse_side_4x8":
        d_straight_lane(bm, uv, -4.0, 4.0, 2.0, lod, sides=(-1,), hex_rows=False)
        if lod == 0:
            yy = -3.0
            while yy <= 3.0:
                hex_relief(bm, uv, -0.8, yy, -0.50, r=0.38, depth=0.05)
                yy += 2.0
    elif name == "s1_a2_lane_turn90":
        cx, cy = 8.0, 0.0
        segs = 4 if lod == 0 else 3
        for (ra, rb, band) in ((6.40, 6.48, 0), (9.52, 9.60, 0)):
            for i in range(segs):
                a0 = math.pi + (math.pi / 2) * (i / segs)
                a1 = math.pi + (math.pi / 2) * ((i + 1) / segs)
                p = [(cx + ra * math.cos(a0), cy + ra * math.sin(a0)), (cx + rb * math.cos(a0), cy + rb * math.sin(a0)),
                     (cx + rb * math.cos(a1), cy + rb * math.sin(a1)), (cx + ra * math.cos(a1), cy + ra * math.sin(a1))]
                vb = [bm.verts.new((q[0], q[1], -0.003)) for q in p]
                vt = [bm.verts.new((q[0], q[1], 0.011)) for q in p]
                fs = [bm.faces.new(list(reversed(vb))), bm.faces.new(vt)]
                for k in range(4):
                    nk = (k + 1) % 4
                    fs.append(bm.faces.new((vb[k], vb[nk], vt[nk], vt[k])))
                bmesh.ops.recalc_face_normals(bm, faces=fs)
                if uv is not None:
                    map_faces_to_cell(fs, uv, "gold")
                    # arc-length UVs along the curve for the filigree motif
                    vb0, vb1 = FILI_BANDS[band]
                    for f in fs:
                        for loop in f.loops:
                            co = loop.vert.co
                            ang = math.atan2(co.y - cy, co.x - cx) - math.pi
                            rad = math.hypot(co.x - cx, co.y - cy)
                            u = ang * 8.0 / FILI_TILE_M
                            t = (rad - ra) / max(rb - ra, 1e-6) if abs(f.normal.z) > 0.5 else (co.z + 0.003) / 0.014
                            loop[uv].uv = (u, vb0 + 0.004 + max(0.0, min(1.0, t)) * (vb1 - vb0 - 0.008))
        if lod == 0:
            for i in range(4):
                am = math.pi + (math.pi / 2) * ((i + 0.5) / 4)
                hex_plate(bm, uv, cx + 8.0 * math.cos(am), cy + 8.0 * math.sin(am), -0.5, r=0.45)
    elif name == "s1_c1_deck_tile_2x2":
        if lod == 0:
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, -0.7, 0.7, *sorted((sgn * 0.66, sgn * 0.72)), 0.002, 0.008, band=1, axis='x')
            hex_plate(bm, uv, 0.0, 0.0, -0.5, r=0.45)
    elif name == "s1_c3_ramp_gentle_4x8":
        # Ramp descends along -Y: z = 0.15*y (y in -8..0). Lay trim following the slope.
        for sgn in (-1, 1):
            xa, xb = sorted((sgn * 1.56, sgn * 1.64))
            steps = 4
            for i in range(steps):
                ya = -8.0 + 8.0 * i / steps
                yb = -8.0 + 8.0 * (i + 1) / steps
                za, zb = 0.15 * ya, 0.15 * yb
                add_prism_y(bm, uv, [(xa, za - 0.003), (xb, za - 0.003), (xb, za + 0.011), (xa, za + 0.011)],
                            [(xa, zb - 0.003), (xb, zb - 0.003), (xb, zb + 0.011), (xa, zb + 0.011)],
                            ya, yb, "gold")
        if lod == 0:
            for i in range(4):
                yy = -7.0 + 2.0 * i
                for hx in (-1.0, 0.0, 1.0):
                    hex_relief(bm, uv, hx, yy, 0.15 * yy - 0.50, r=0.38, depth=0.05)
    elif name == "s1_c4_ramp_pad_2x3":
        pass  # trim added after chamfering by add_pad_polish()
    elif name == "s1_pocket_widen_4to12":
        if lod == 0:
            for hx, hy in ((-3.2, -4.0), (3.2, -4.0), (0.0, -4.0)):
                hex_plate(bm, uv, hx, hy, -0.5, r=0.45)
    elif name == "s1_c24_k2_corridor_6x10":
        for sgn in (-1, 1):
            xa, xb = sorted((sgn * 2.52, sgn * 2.60))
            filigree_ribbon(bm, uv, xa, xb, -9.95, -0.05, -0.004, 0.011, band=0, axis='y')
        if lod == 0:
            for sgn in (-1, 1):
                # wall panel insets on the inner wall faces (x = +/-3.0), between ribs
                for yc in (-3.0, -7.0):
                    xa, xb = sorted((sgn * 2.985, sgn * 3.0))
                    panel_inset(bm, uv, xa, xb, yc - 1.4, yc + 1.4, 0.6, 2.5, "steel_dk")
                    filigree_ribbon(bm, uv, *sorted((sgn * 2.975, sgn * 2.99)), yc - 1.3, yc + 1.3, 2.52, 2.60, band=1, axis='y')
    elif name == "s1_railing_4m":
        for zc in (0.66,):
            filigree_ribbon(bm, uv, -0.085, 0.085, -1.95, 1.95, zc, zc + 0.05, band=2, axis='y')
        if lod == 0:
            chamfer_edges(bm, 1.5, 0.02, zmin=0.85, limit=8)
    elif name == "s1_pillar_support_2x10":
        if lod == 0:
            for gz in (2.6, 6.6):
                filigree_ribbon(bm, uv, -0.80, 0.80, -0.80, 0.80, gz, gz + 0.16, band=1, axis='x')
            chamfer_edges(bm, 1.2, 0.05, limit=24)
        else:
            filigree_ribbon(bm, uv, -0.80, 0.80, -0.80, 0.80, 4.9, 5.06, band=3, axis='x')
    elif name == "s1_underside_strut_4x6":
        if lod != 0:
            filigree_ribbon(bm, uv, -0.31, 0.31, -0.31, 0.31, -1.6, -1.45, band=3, axis='x')
        if lod == 0:
            filigree_ribbon(bm, uv, -0.31, 0.31, -0.31, 0.31, -1.6, -1.45, band=2, axis='x')
    elif name == "s1_b2_wallrun_panel_8x6":
        if lod != 0:
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, *sorted((sgn * 0.28, sgn * 0.29)), -3.6, 3.6, 5.05, 5.2, band=3, axis='y')
        if lod == 0:
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, *sorted((sgn * 0.28, sgn * 0.29)), -3.6, 3.6, 5.05, 5.2, band=0, axis='y')
                filigree_ribbon(bm, uv, *sorted((sgn * 0.28, sgn * 0.29)), -3.6, 3.6, 0.8, 0.95, band=0, axis='y')
    elif name in ("s1_b4_barrier_low_4x1", "s1_b5_barrier_tall_4x2"):
        if lod != 0:
            zc = 0.46 if "b4" in name else 1.2
            filigree_ribbon(bm, uv, -1.7, 1.7, 0.40, 0.415, zc, zc + 0.09, band=3, axis='x')
        if lod == 0:
            zc = 0.46 if "b4" in name else 1.2
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, -1.7, 1.7, *sorted((sgn * 0.40, sgn * 0.415)), zc, zc + 0.09, band=1, axis='x')
            chamfer_edges(bm, 1.5, 0.03, limit=12)
    elif name == "s1_boss_banner_frame":
        if lod != 0:
            filigree_ribbon(bm, uv, -1.25, 1.25, -0.18, -0.17, 4.76, 4.86, band=3, axis='x')
        if lod == 0:
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, *sorted((sgn * 1.0, sgn * 1.2)), -0.16, -0.15, 0.6, 4.5, band=2, axis='x')
    elif name == "s1_optional_ledge_4x4":
        if lod != 0:
            filigree_ribbon(bm, uv, -1.9, 1.9, -1.99, -1.97, -0.12, -0.04, band=3, axis='x')
        if lod == 0:
            filigree_ribbon(bm, uv, -1.9, 1.9, 1.70, 1.72, 0.30, 0.40, band=1, axis='x')
            for hx in (-1.0, 1.0):
                hex_relief(bm, uv, hx, 0.6, -0.55, r=0.36, depth=0.05)
    elif name == "s1_c21_checkpoint_pad_2x2":
        pass  # trim added after chamfering by add_pad_polish(); keep purple readable
    elif name == "s1_k1_printer_room_14x16":
        if lod != 0:
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, *sorted((sgn * 6.99, sgn * 7.0)), -15.9, -0.1, 4.3, 4.55, band=3, axis='y')
        if lod == 0:
            # Filigree frieze above the existing gold band on both side walls, panel insets, ceiling coffers
            for sgn in (-1, 1):
                filigree_ribbon(bm, uv, *sorted((sgn * 6.99, sgn * 7.0)), -15.9, -0.1, 4.3, 4.55, band=0, axis='y')
                filigree_ribbon(bm, uv, *sorted((sgn * 6.99, sgn * 7.0)), -15.9, -0.1, 0.25, 0.40, band=3, axis='y')
                for yc in (-4.0, -8.0, -12.0):
                    panel_inset(bm, uv, *sorted((sgn * 6.98, sgn * 7.0)), yc - 1.5, yc + 1.5, 4.8, 7.1, "steel_dk")
            for xc in (-4.0, 0.0, 4.0):
                for yc in (-4.0, -8.0, -12.0):
                    panel_inset(bm, uv, xc - 1.4, xc + 1.4, yc - 1.4, yc + 1.4, 7.94, 8.0, "steel_dk")
    elif name == "s1_c20_printer_4x4":
        if lod == 0:
            # Greebles: column panel insets, crown vents, gantry cable trays, base filigree
            for sx in (-1.65, 1.65):
                for sy in (-1.65, 1.65):
                    for zc in (1.6, 3.0, 4.4):
                        panel_inset(bm, uv, sx - 0.16, sx + 0.16, sy + 0.25, sy + 0.27, zc - 0.45, zc + 0.45, "steel")
                        panel_inset(bm, uv, sx + 0.25, sx + 0.27, sy - 0.16, sy + 0.16, zc - 0.45, zc + 0.45, "steel")
            for k in range(5):
                xx = -1.6 + k * 0.7
                panel_inset(bm, uv, xx, xx + 0.4, 2.0, 2.02, 5.5, 5.9, "steel_dk")
            filigree_ribbon(bm, uv, -1.95, 1.95, 2.0, 2.02, 5.22, 5.30, band=1, axis='x')
            filigree_ribbon(bm, uv, -1.84, 1.84, -1.86, -1.84, 0.54, 0.66, band=0, axis='x')
            # cable trays on the back reactor spine
            for sy in (-0.7, 0.7):
                add_box(bm, uv, -1.2, -1.12, sy - 0.08, sy + 0.08, 1.0, 5.0, "steel_dk")
            for zc in (1.8, 3.2, 4.4):
                add_box(bm, uv, -1.2, -1.1, -1.0, 1.0, zc, zc + 0.08, "steel")
            chamfer_edges(bm, 1.0, 0.03, limit=30)
        else:
            filigree_ribbon(bm, uv, -1.84, 1.84, -1.86, -1.84, 0.54, 0.66, band=3, axis='x')
    elif name == "s1_c23_boss_gate_6x6":
        if lod == 0:
            for sgn in (-1, 1):
                # pylon front/back face greebles: inset plates + filigree bands + bolt blocks
                for fy in (-1, 1):
                    yb = fy * 1.25
                    ya, ybb = sorted((yb, yb - fy * 0.015))
                    for zc in (2.6, 4.6):
                        xa, xb = sorted((sgn * 3.5, sgn * 4.5))
                        panel_inset(bm, uv, xa, xb, ya, ybb, zc - 0.6, zc + 0.6, "steel")
                    xa, xb = sorted((sgn * 3.45, sgn * 4.55))
                    filigree_ribbon(bm, uv, xa, xb, ya, ybb, 6.95, 7.2, band=0, axis='x')
                    for bx in (3.35, 4.65):
                        for bz in (2.35, 6.65):
                            add_box(bm, uv, sgn * bx - 0.07, sgn * bx + 0.07, *sorted((fy * 1.19, fy * 1.25)), bz - 0.07, bz + 0.07, "gold")
                # outer side faces
                xa, xb = sorted((sgn * 5.0, sgn * 5.03))
                for zc in (1.8, 4.0, 6.2):
                    panel_inset(bm, uv, xa, xb, -0.7, 0.7, zc - 0.7, zc + 0.7, "steel_dk")
            # lintel filigree frieze on both faces + crown vents
            for fy in (-1, 1):
                ya, ybb = sorted((fy * 1.15, fy * 1.17))
                filigree_ribbon(bm, uv, -4.8, 4.8, ya, ybb, 7.35, 7.65, band=1, axis='x')
            for k in range(6):
                xx = -3.0 + k * 1.05
                panel_inset(bm, uv, xx, xx + 0.6, -0.97, -0.95, 8.1, 8.3, "steel")
            chamfer_edges(bm, 1.8, 0.04, limit=40)
        else:
            for fy in (-1, 1):
                ya, ybb = sorted((fy * 1.15, fy * 1.17))
                filigree_ribbon(bm, uv, -4.8, 4.8, ya, ybb, 7.35, 7.65, band=3, axis='x')

# Polish pass for the two pieces that originally had no v2 trim.
# These inlays are added after chamfering so the original geometry and bounds stay unchanged.
def add_pad_polish(bm, uv, name):
    lod = DETAIL["lod"]

    def inlay(points, normal, band=None, axis='y', cell="steel_dk"):
        vs = [bm.verts.new(p) for p in points]
        f = bm.faces.new(vs)
        f.material_index = 0
        f.normal_update()
        if f.normal.dot(Vector(normal)) < 0:
            f.normal_flip()
        f.normal_update()
        if band is None:
            map_faces_to_cell([f], uv, cell)
        else:
            map_filigree([f], uv, band, axis)
        return f

    up = (0, 0, 1)
    if name == "s1_c4_ramp_pad_2x3":
        def ramp_z(y, lift):
            t = -y / 3.0
            return (0.07 + 0.94 * t + lift) if lod == 0 else (0.06 + 0.94 * t + lift)

        strips = ((0.58, 0.72),) if lod == 0 else ((0.79, 0.91),)
        for sgn in (-1, 1):
            xa, xb = sorted((sgn * strips[0][0], sgn * strips[0][1]))
            ya, yb = -2.88, -0.12
            inlay([(x, y, ramp_z(y, 0.012)) for x, y in
                   ((xa, ya), (xb, ya), (xb, yb), (xa, yb))], up,
                  band=0 if lod == 0 else 3, axis='y')
        if lod == 0:
            for yc in (-2.78, -0.24):
                ya, yb = yc - 0.055, yc + 0.055
                inlay([(x, y, ramp_z(y, 0.012)) for x, y in
                       ((-0.54, ya), (0.54, ya), (0.54, yb), (-0.54, yb))], up,
                      band=1, axis='x')
        if lod == 0:
            # Outer margins beside the cyan strips: dark cross-panel breaks.
            for sgn in (-1, 1):
                xa, xb = sorted((sgn * 0.945, sgn * 0.995))
                for yc in (-2.4, -1.5, -0.6):
                    ya, yb = yc - 0.30, yc + 0.30
                    inlay([(x, y, 0.06 + 0.94 * (-y / 3.0) + 0.006) for x, y in
                           ((xa, ya), (xb, ya), (xb, yb), (xa, yb))], up, cell="steel_dk")

    elif name == "s1_c21_checkpoint_pad_2x2":
        # Frame the existing purple ring without covering it.
        inner, outer = 0.85, 0.98
        inner_half = 0.74
        for sgn in (-1, 1):
            a, b = sorted((sgn * inner, sgn * outer))
            inlay([(x, y, 0.068) for x, y in
                   ((a, -inner_half), (b, -inner_half), (b, inner_half), (a, inner_half))],
                  up, band=1 if lod == 0 else 3, axis='y')
            inlay([(x, y, 0.068) for x, y in
                   ((-inner_half, a), (inner_half, a), (inner_half, b), (-inner_half, b))],
                  up, band=1 if lod == 0 else 3, axis='x')
        if lod == 0:
            # Fine gold lines between the outer purple ring and the central beacon.
            for sgn in (-1, 1):
                a, b = sorted((sgn * 0.50, sgn * 0.55))
                inlay([(x, y, 0.103) for x, y in
                       ((a, -0.44), (b, -0.44), (b, 0.44), (a, 0.44))],
                      up, band=3, axis='y')
                inlay([(x, y, 0.103) for x, y in
                       ((-0.44, a), (0.44, a), (0.44, b), (-0.44, b))],
                      up, band=3, axis='x')


# ---------------- Asset Registration Helper ----------------
ASSET_INFO = []

def make_asset(name, slot_xy, build_lod0, build_lod1=None, build_col=None,
               materials=(mat,), meta=None):
    px, py = slot_xy
    col = bpy.data.collections.new(name)
    scene.collection.children.link(col)
    col["export_pivot"] = [float(px), float(py), 0.0]

    def create_mesh_obj(obj_name, builder, is_col=False):
        bm = bmesh.new()
        uv = None if is_col else bm.loops.layers.uv.new("UVMap")
        builder(bm, uv)
        if not is_col:
            DETAIL["lod"] = 0 if obj_name.endswith("_LOD0") else 1
            apply_v2_detail(bm, uv, name)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        # Trick #20 (Round Every Edge): selective 1-segment chamfer on primary LOD0 structural edges
        # (long curb/deck/frame edges catch highlights without blowing the <500-tri tile budget)
        if not is_col and obj_name.endswith("_LOD0") and not name.startswith("s1_bg_"):
            is_tile = any(k in name for k in ["deck", "lane", "ramp", "pocket", "corridor"])
            min_len = 1.6 if is_tile else 0.35
            sharp_edges = [
                e for e in bm.edges
                if len(e.link_faces) == 2 and e.calc_face_angle(0.0) > 0.9 and e.calc_length() >= min_len
            ]
            # For complex railed tiles, cap bevel to top/deck structural edges (z >= -0.05) so tris stay <500
            if is_tile and len(sharp_edges) > 28:
                sharp_edges = [e for e in sharp_edges if max(e.verts[0].co.z, e.verts[1].co.z) <= 0.15][:24]
            if sharp_edges and len(bm.faces) < 420:
                bmesh.ops.bevel(
                    bm, geom=sharp_edges, offset=0.025, offset_type='OFFSET',
                    segments=1, profile=0.5, affect='EDGES', clamp_overlap=True
                )
                bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        if not is_col and name in ("s1_c4_ramp_pad_2x3", "s1_c21_checkpoint_pad_2x2"):
            DETAIL["lod"] = 0 if obj_name.endswith("_LOD0") else 1
            add_pad_polish(bm, uv, name)
        # Trick #14 & #8 (Darken the Corners / subtle grounding): bake subtle vertical/crevice AO into vertex Color
        if not is_col and not name.startswith("s1_bg_"):
            col_layer = bm.loops.layers.color.new("Color")
            zs = [v.co.z for v in bm.verts]
            zmin, zmax = (min(zs), max(zs)) if zs else (0.0, 1.0)
            zspan = max(zmax - zmin, 0.5)
            for f in bm.faces:
                nz = f.normal.z
                for loop in f.loops:
                    # Slight darkening at bottom seams and downward-facing crevices
                    tz = (loop.vert.co.z - zmin) / zspan
                    ao = 0.82 + 0.18 * min(1.0, tz * 1.4)
                    if nz < -0.3:
                        ao *= 0.88
                    loop[col_layer] = (ao, ao, ao, 1.0)
        me = bpy.data.meshes.new(obj_name)
        bm.to_mesh(me)
        bm.free()
        me.update()
        if not is_col:
            for m in materials:
                me.materials.append(m)
        obj = bpy.data.objects.new(obj_name, me)
        obj.location = (px, py, 0.0)
        col.objects.link(obj)
        return obj

    o0 = create_mesh_obj(f"{name}_LOD0", build_lod0, is_col=False)
    o1 = create_mesh_obj(f"{name}_LOD1", build_lod1, is_col=False) if build_lod1 else None
    oc = create_mesh_obj(f"{name}_COL", build_col, is_col=True) if build_col else None
    ASSET_INFO.append((name, slot_xy, meta or {}))
    return o0, o1, oc

# ==============================================================================
# 1. DECK & PLATFORM TILES (Pivot: top-centre walking surface Z=0, unless noted)
# ==============================================================================

# 1.1 C1 Deck filler tile (2 x 2 x 0.5 m)
def b_c1_lod0(bm, uv):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, -0.50, -0.10, "under")
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, -0.10, 0.00, "steel")
    add_box(bm, uv, -0.75, 0.75, -0.75, 0.75, -0.02, 0.008, "hex")
    add_box(bm, uv, -0.82, 0.82, -0.82, -0.76, -0.02, 0.006, "gold")
    add_box(bm, uv, -0.82, 0.82, 0.76, 0.82, -0.02, 0.006, "gold")

def b_c1_col(bm, uv):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, -0.50, 0.00)

make_asset("s1_c1_deck_tile_2x2", (0, 0), b_c1_lod0, None, b_c1_col,
           meta={"id": "C1", "dims": "2 x 2 x 0.5 m", "pivot": "Top-centre (walking surface Y=0)"})

# 1.2 C2 Lane straight, rail-free (4 x 8 x 0.5 m)
def b_c2(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -4.0, 4.0, -0.50, -0.14, "under")
    add_box(bm, uv, -2.0, 2.0, -4.0, 4.0, -0.14, 0.00, "steel")
    # Black hex centre track
    add_box(bm, uv, -1.35, 1.35, -4.0, 4.0, -0.02, 0.008, "hex")
    # Cyan emissive lane edge strips
    add_box(bm, uv, -1.90, -1.72, -4.0, 4.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.72, 1.90, -4.0, 4.0, -0.02, 0.012, "cyan")
    if detail:
        # Gold trim seams + underside cross ribs
        add_box(bm, uv, -1.50, -1.42, -4.0, 4.0, -0.02, 0.010, "gold")
        add_box(bm, uv, 1.42, 1.50, -4.0, 4.0, -0.02, 0.010, "gold")
        for ry in (-3.0, -1.0, 1.0, 3.0):
            add_box(bm, uv, -1.95, 1.95, ry - 0.14, ry + 0.14, -0.62, -0.48, "steel_dk")

def b_lane4x8_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -4.0, 4.0, -0.50, 0.00)

make_asset("s1_c2_lane_open_4x8", (8, 0), lambda bm, uv: b_c2(bm, uv, True),
           lambda bm, uv: b_c2(bm, uv, False), b_lane4x8_col,
           meta={"id": "C2", "dims": "4 x 8 x 0.5 m", "pivot": "Top-centre"})

# 1.3 A1 Lane straight, long with rails (4 x 8 x 0.5 m + 1 m rails)
def b_a1(bm, uv, detail=True):
    b_c2(bm, uv, detail)
    add_railing_geom(bm, uv, -1.88, -4.0, 4.0, 0.0, detail)
    add_railing_geom(bm, uv, 1.88, -4.0, 4.0, 0.0, detail)

def b_a1_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -4.0, 4.0, -0.50, 0.00)
    add_box(bm, uv, -2.0, -1.75, -4.0, 4.0, 0.00, 1.00)
    add_box(bm, uv, 1.75, 2.0, -4.0, 4.0, 0.00, 1.00)

make_asset("s1_a1_lane_railed_4x8", (16, 0), lambda bm, uv: b_a1(bm, uv, True),
           lambda bm, uv: b_a1(bm, uv, False), b_a1_col,
           meta={"id": "A1", "dims": "4 x 8 x 0.5 m (+1.0 m rails)", "pivot": "Top-centre"})

# 1.4 A6 Lane straight, short with rails (4 x 4 x 0.5 m)
def b_a6(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, -0.50, -0.14, "under")
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, -0.14, 0.00, "steel")
    add_box(bm, uv, -1.35, 1.35, -2.0, 2.0, -0.02, 0.008, "hex")
    add_box(bm, uv, -1.90, -1.72, -2.0, 2.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.72, 1.90, -2.0, 2.0, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -1.50, -1.42, -2.0, 2.0, -0.02, 0.010, "gold")
        add_box(bm, uv, 1.42, 1.50, -2.0, 2.0, -0.02, 0.010, "gold")
    add_railing_geom(bm, uv, -1.88, -2.0, 2.0, 0.0, detail)
    add_railing_geom(bm, uv, 1.88, -2.0, 2.0, 0.0, detail)

def b_a6_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, -0.50, 0.00)
    add_box(bm, uv, -2.0, -1.75, -2.0, 2.0, 0.00, 1.00)
    add_box(bm, uv, 1.75, 2.0, -2.0, 2.0, 0.00, 1.00)

make_asset("s1_a6_lane_short_4x4", (24, 0), lambda bm, uv: b_a6(bm, uv, True),
           lambda bm, uv: b_a6(bm, uv, False), b_a6_col,
           meta={"id": "A6", "dims": "4 x 4 x 0.5 m (+1.0 m rails)", "pivot": "Top-centre"})

# 1.5 A2 Lane 90-degree curve (FF13 corridor turn: 4 m wide, 8 m centre radius)
def b_a2_turn(bm, uv, detail=True):
    # Pivot at inner-corner reference (0,0,0); arc from angle 0 (y=0, x=6..10) to 90 deg (x=0, y=6..10)
    # Better: centre of curvature at (8, 0, 0), starts at (0, 0, 0) heading -Y, turns 90 deg to (8, -8, 0) heading +X!
    # Wait: keep it super grid-friendly: centre at (8, 0, 0), entry at (0, 0) facing -Y, exit at (8, -8) facing +X.
    segs = 4 if detail else 3
    r_in, r_out = 6.0, 10.0
    cx, cy = 8.0, 0.0
    for i in range(segs):
        a0 = math.pi + (math.pi / 2) * (i / segs)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / segs)
        for (ra, rb, z0, z1, cell) in [
            (r_in, r_out, -0.50, -0.12, "under"),
            (r_in, r_out, -0.12, 0.00, "steel"),
            (r_in + 0.65, r_out - 0.65, -0.02, 0.008, "hex"),
            (r_in + 0.12, r_in + 0.28, -0.02, 0.012, "cyan"),
            (r_out - 0.28, r_out - 0.12, -0.02, 0.012, "cyan"),
        ]:
            p00 = (cx + ra * math.cos(a0), cy + ra * math.sin(a0))
            p01 = (cx + rb * math.cos(a0), cy + rb * math.sin(a0))
            p11 = (cx + rb * math.cos(a1), cy + rb * math.sin(a1))
            p10 = (cx + ra * math.cos(a1), cy + ra * math.sin(a1))
            vs_b = [bm.verts.new((p[0], p[1], z0)) for p in (p00, p01, p11, p10)]
            vs_t = [bm.verts.new((p[0], p[1], z1)) for p in (p00, p01, p11, p10)]
            fs = [
                bm.faces.new(list(reversed(vs_b))),
                bm.faces.new(vs_t),
                bm.faces.new((vs_b[0], vs_b[1], vs_t[1], vs_t[0])),
                bm.faces.new((vs_b[1], vs_b[2], vs_t[2], vs_t[1])),
                bm.faces.new((vs_b[2], vs_b[3], vs_t[3], vs_t[2])),
                bm.faces.new((vs_b[3], vs_b[0], vs_t[0], vs_t[3])),
            ]
            bmesh.ops.recalc_face_normals(bm, faces=fs)
            if uv is not None:
                map_faces_to_cell(fs, uv, cell)
        if detail:
            # Outer & inner low rail curb
            for (ra, rb) in ((r_in, r_in + 0.18), (r_out - 0.18, r_out)):
                p00 = (cx + ra * math.cos(a0), cy + ra * math.sin(a0))
                p01 = (cx + rb * math.cos(a0), cy + rb * math.sin(a0))
                p11 = (cx + rb * math.cos(a1), cy + rb * math.sin(a1))
                p10 = (cx + ra * math.cos(a1), cy + ra * math.sin(a1))
                vs_b = [bm.verts.new((p[0], p[1], 0.0)) for p in (p00, p01, p11, p10)]
                vs_t = [bm.verts.new((p[0], p[1], 0.92)) for p in (p00, p01, p11, p10)]
                fs = [
                    bm.faces.new(list(reversed(vs_b))),
                    bm.faces.new(vs_t),
                    bm.faces.new((vs_b[0], vs_b[1], vs_t[1], vs_t[0])),
                    bm.faces.new((vs_b[1], vs_b[2], vs_t[2], vs_t[1])),
                    bm.faces.new((vs_b[2], vs_b[3], vs_t[3], vs_t[2])),
                    bm.faces.new((vs_b[3], vs_b[0], vs_t[0], vs_t[3])),
                ]
                bmesh.ops.recalc_face_normals(bm, faces=fs)
                if uv is not None:
                    map_faces_to_cell(fs, uv, "steel_dk")

def b_a2_col(bm, uv):
    segs = 4
    r_in, r_out, cx, cy = 6.0, 10.0, 8.0, 0.0
    for i in range(segs):
        a0 = math.pi + (math.pi / 2) * (i / segs)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / segs)
        p00 = (cx + r_in * math.cos(a0), cy + r_in * math.sin(a0))
        p01 = (cx + r_out * math.cos(a0), cy + r_out * math.sin(a0))
        p11 = (cx + r_out * math.cos(a1), cy + r_out * math.sin(a1))
        p10 = (cx + r_in * math.cos(a1), cy + r_in * math.sin(a1))
        vs_b = [bm.verts.new((p[0], p[1], -0.50)) for p in (p00, p01, p11, p10)]
        vs_t = [bm.verts.new((p[0], p[1], 0.00)) for p in (p00, p01, p11, p10)]
        bm.faces.new(list(reversed(vs_b)))
        bm.faces.new(vs_t)
        for k in range(4):
            nk = (k + 1) % 4
            bm.faces.new((vs_b[k], vs_b[nk], vs_t[nk], vs_t[k]))

make_asset("s1_a2_lane_turn90", (34, 4), lambda bm, uv: b_a2_turn(bm, uv, True),
           lambda bm, uv: b_a2_turn(bm, uv, False), b_a2_col,
           meta={"id": "A2", "dims": "4 m wide, 8 m centre radius, 90 deg turn", "pivot": "Entry centre (0,0,0); exits at (+8, 0, +8) in Unity"})

# 1.6 A4 Broken-edge lane, end snap (4 x 8 x 0.5 m)
def b_a4(bm, uv, detail=True):
    # Intact rear half (-4..+1.5), jagged broken far end (+1.5..+4.0)
    add_box(bm, uv, -2.0, 2.0, -4.0, 1.8, -0.50, -0.14, "under")
    add_box(bm, uv, -2.0, 2.0, -4.0, 1.8, -0.14, 0.00, "steel")
    add_box(bm, uv, -1.35, 1.35, -4.0, 1.6, -0.02, 0.008, "hex")
    add_box(bm, uv, -1.90, -1.72, -4.0, 1.9, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.72, 1.90, -4.0, 1.4, -0.02, 0.012, "cyan")
    # Stepped broken slab tongues
    add_box(bm, uv, -2.0, -0.4, 1.8, 3.3, -0.45, 0.00, "steel")
    add_box(bm, uv, -0.4, 0.9, 1.8, 2.6, -0.48, -0.04, "steel_dk")
    add_box(bm, uv, 0.9, 2.0, 1.8, 3.6, -0.42, 0.00, "steel")
    if detail:
        # Exposed underside girders sticking out to Y=+4.0
        for gx in (-1.5, -0.5, 0.5, 1.5):
            add_box(bm, uv, gx - 0.09, gx + 0.09, 1.5, 3.95, -0.52, -0.32, "under")
        add_box(bm, uv, -1.50, -1.42, -4.0, 1.5, -0.02, 0.010, "gold")
        add_box(bm, uv, 1.42, 1.50, -4.0, 1.5, -0.02, 0.010, "gold")
        add_railing_geom(bm, uv, -1.88, -4.0, 2.0, 0.0, True)
        add_railing_geom(bm, uv, 1.88, -4.0, 1.2, 0.0, True)

def b_a4_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -4.0, 2.6, -0.50, 0.00)

make_asset("s1_a4_lane_broken_end_4x8", (0, -12), lambda bm, uv: b_a4(bm, uv, True),
           lambda bm, uv: b_a4(bm, uv, False), b_a4_col,
           meta={"id": "A4", "dims": "4 x 8 x 0.5 m (fractured far end)", "pivot": "Top-centre"})

# 1.7 A5 Broken-edge lane, side collapse (4 x 8 x 0.5 m)
def b_a5(bm, uv, detail=True):
    # Intact -X half (-2.0..+0.6), collapsed +X middle section
    add_box(bm, uv, -2.0, 0.6, -4.0, 4.0, -0.50, -0.14, "under")
    add_box(bm, uv, -2.0, 0.6, -4.0, 4.0, -0.14, 0.00, "steel")
    add_box(bm, uv, 0.6, 2.0, -4.0, -1.6, -0.50, 0.00, "steel")
    add_box(bm, uv, 0.6, 2.0, 1.6, 4.0, -0.50, 0.00, "steel")
    add_box(bm, uv, 0.6, 1.35, -1.6, 1.6, -0.55, -0.12, "under")
    add_box(bm, uv, -1.35, 0.55, -4.0, 4.0, -0.02, 0.008, "hex")
    add_box(bm, uv, -1.90, -1.72, -4.0, 4.0, -0.02, 0.012, "cyan")
    if detail:
        add_railing_geom(bm, uv, -1.88, -4.0, 4.0, 0.0, True)
        add_railing_geom(bm, uv, 1.88, -4.0, -1.8, 0.0, True)
        add_railing_geom(bm, uv, 1.88, 1.8, 4.0, 0.0, True)
        # Exposed broken trusses along collapsed side
        for gy in (-1.2, 0.0, 1.2):
            add_box(bm, uv, 0.5, 1.85, gy - 0.10, gy + 0.10, -0.54, -0.34, "steel_dk")

def b_a5_col(bm, uv):
    add_box(bm, uv, -2.0, 0.6, -4.0, 4.0, -0.50, 0.00)
    add_box(bm, uv, 0.6, 2.0, -4.0, -1.6, -0.50, 0.00)
    add_box(bm, uv, 0.6, 2.0, 1.6, 4.0, -0.50, 0.00)

make_asset("s1_a5_lane_collapse_side_4x8", (8, -12), lambda bm, uv: b_a5(bm, uv, True),
           lambda bm, uv: b_a5(bm, uv, False), b_a5_col,
           meta={"id": "A5", "dims": "4 x 8 x 0.5 m (collapsed +X side)", "pivot": "Top-centre"})

# 1.8 C3 Gentle descent ramp R1 (4 x 8 m, 8.53 deg -> exact 1.2 m drop per 8 m; 5x = 40 m x -6 m!)
def b_c3_ramp(bm, uv, detail=True):
    # Pivot at top-end walking surface centre (0, 0, 0) at y=0, descends along -Y to y=-8, z=-1.2
    # Wait: match Unity +Z forward = Blender -Y! So entry (high end) is at y=0, z=0; exit (low end) is at y=-8, z=-1.2.
    h = -1.2
    pts_hi = [(-2.0, -0.5), (2.0, -0.5), (2.0, 0.0), (-2.0, 0.0)]
    pts_lo = [(-2.0, h - 0.5), (2.0, h - 0.5), (2.0, h), (-2.0, h)]
    add_prism_y(bm, uv, pts_lo, pts_hi, -8.0, 0.0, "steel")
    # Black hex centre overlay
    hi_h = [(-1.35, -0.02), (1.35, -0.02), (1.35, 0.01), (-1.35, 0.01)]
    lo_h = [(-1.35, h - 0.02), (1.35, h - 0.02), (1.35, h + 0.01), (-1.35, h + 0.01)]
    add_prism_y(bm, uv, lo_h, hi_h, -8.0, 0.0, "hex")
    # Cyan edge strips
    for sx in (-1.82, 1.82):
        hi_c = [(sx - 0.09, -0.02), (sx + 0.09, -0.02), (sx + 0.09, 0.015), (sx - 0.09, 0.015)]
        lo_c = [(sx - 0.09, h - 0.02), (sx + 0.09, h - 0.02), (sx + 0.09, h + 0.015), (sx - 0.09, h + 0.015)]
        add_prism_y(bm, uv, lo_c, hi_c, -8.0, 0.0, "cyan")
    if detail:
        for sx in (-1.46, 1.46):
            hi_g = [(sx - 0.04, -0.02), (sx + 0.04, -0.02), (sx + 0.04, 0.012), (sx - 0.04, 0.012)]
            lo_g = [(sx - 0.04, h - 0.02), (sx + 0.04, h - 0.02), (sx + 0.04, h + 0.012), (sx - 0.04, h + 0.012)]
            add_prism_y(bm, uv, lo_g, hi_g, -8.0, 0.0, "gold")

def b_c3_col(bm, uv):
    h = -1.2
    add_prism_y(bm, uv, [(-2.0, h - 0.5), (2.0, h - 0.5), (2.0, h), (-2.0, h)],
                [(-2.0, -0.5), (2.0, -0.5), (2.0, 0.0), (-2.0, 0.0)], -8.0, 0.0)

make_asset("s1_c3_ramp_gentle_4x8", (16, -8), lambda bm, uv: b_c3_ramp(bm, uv, True),
           lambda bm, uv: b_c3_ramp(bm, uv, False), b_c3_col,
           meta={"id": "C3", "dims": "4 x 8 m, 8.53 deg (1.2 m drop; 5x = R1 40 m x -6 m)", "pivot": "High-end top-centre"})

# 1.9 C4 Squad pad ramp, 1 m rise (2 m wide x 3 m run -> 18.4 deg <= 20 deg)
def b_c4_ramp(bm, uv, detail=True):
    # Pivot at low-end bottom-centre (0,0,0), rises along -Y to y=-3, z=+1.0
    pts_lo = [(-1.0, 0.0), (1.0, 0.0), (1.0, 0.06), (-1.0, 0.06)]
    pts_hi = [(-1.0, 0.0), (1.0, 0.0), (1.0, 1.0), (-1.0, 1.0)]
    add_prism_y(bm, uv, pts_hi, pts_lo, -3.0, 0.0, "steel")
    if detail:
        for sx in (-0.88, 0.88):
            add_prism_y(bm, uv, [(sx - 0.06, 0.96), (sx + 0.06, 0.96), (sx + 0.06, 1.02), (sx - 0.06, 1.02)],
                        [(sx - 0.06, 0.02), (sx + 0.06, 0.02), (sx + 0.06, 0.08), (sx - 0.06, 0.08)], -3.0, 0.0, "cyan")
        add_prism_y(bm, uv, [(-0.7, 0.96), (0.7, 0.96), (0.7, 1.01), (-0.7, 1.01)],
                    [(-0.7, 0.03), (0.7, 0.03), (0.7, 0.07), (-0.7, 0.07)], -3.0, 0.0, "hex")

def b_c4_col(bm, uv):
    add_prism_y(bm, uv, [(-1.0, 0.0), (1.0, 0.0), (1.0, 1.0), (-1.0, 1.0)],
                [(-1.0, 0.0), (1.0, 0.0), (1.0, 0.06), (-1.0, 0.06)], -3.0, 0.0)

make_asset("s1_c4_ramp_pad_2x3", (24, -10), lambda bm, uv: b_c4_ramp(bm, uv, True),
           lambda bm, uv: b_c4_ramp(bm, uv, False), b_c4_col,
           meta={"id": "C4", "dims": "2 x 3 m, 1.0 m rise (18.4 deg)", "pivot": "Low-end bottom-centre"})

# 1.10 FF13 Corridor-to-Encounter-Pocket Widening (4 m -> 12 m wide over 8 m length)
def b_pocket_widen(bm, uv, detail=True):
    # Pivot at narrow entry top-centre (0,0,0), widens along -Y to y=-8 (width 12 m, x=-6..+6)
    pts_in = [(-2.0, -0.5), (2.0, -0.5), (2.0, 0.0), (-2.0, 0.0)]
    pts_out = [(-6.0, -0.5), (6.0, -0.5), (6.0, 0.0), (-6.0, 0.0)]
    add_prism_y(bm, uv, pts_out, pts_in, -8.0, 0.0, "steel")
    add_prism_y(bm, uv, [(-5.1, -0.02), (5.1, -0.02), (5.1, 0.008), (-5.1, 0.008)],
                [(-1.35, -0.02), (1.35, -0.02), (1.35, 0.008), (-1.35, 0.008)], -8.0, 0.0, "hex")
    # Flared cyan guide strips
    for sign in (-1, 1):
        add_prism_y(bm, uv,
                    [(sign * 5.65, -0.02), (sign * 5.85, -0.02), (sign * 5.85, 0.014), (sign * 5.65, 0.014)],
                    [(sign * 1.72, -0.02), (sign * 1.90, -0.02), (sign * 1.90, 0.014), (sign * 1.72, 0.014)],
                    -8.0, 0.0, "cyan")
        if detail:
            # Angled side barrier walls (1 m tall)
            add_prism_y(bm, uv,
                        [(sign * 5.80, 0.0), (sign * 6.00, 0.0), (sign * 6.00, 1.0), (sign * 5.80, 1.0)],
                        [(sign * 1.80, 0.0), (sign * 2.00, 0.0), (sign * 2.00, 1.0), (sign * 1.80, 1.0)],
                        -8.0, 0.0, "steel_dk")
            add_prism_y(bm, uv,
                        [(sign * 5.40, -0.02), (sign * 5.50, -0.02), (sign * 5.50, 0.012), (sign * 5.40, 0.012)],
                        [(sign * 1.45, -0.02), (sign * 1.55, -0.02), (sign * 1.55, 0.012), (sign * 1.45, 0.012)],
                        -8.0, 0.0, "gold")

def b_pocket_col(bm, uv):
    add_prism_y(bm, uv, [(-6.0, -0.5), (6.0, -0.5), (6.0, 0.0), (-6.0, 0.0)],
                [(-2.0, -0.5), (2.0, -0.5), (2.0, 0.0), (-2.0, 0.0)], -8.0, 0.0)

make_asset("s1_pocket_widen_4to12", (36, -8), lambda bm, uv: b_pocket_widen(bm, uv, True),
           lambda bm, uv: b_pocket_widen(bm, uv, False), b_pocket_col,
           meta={"id": "POCKET", "dims": "4 m -> 12 m widening x 8 m long (FF13 mob pocket transition)", "pivot": "Narrow entry top-centre"})

# ==============================================================================
# 2. RAILINGS, PILLARS, SUPPORTS, WALL-RUN PANEL & BARRIERS
# ==============================================================================

# 2.1 Standalone 4 m railing
def b_rail4(bm, uv, detail=True):
    add_railing_geom(bm, uv, 0.0, -2.0, 2.0, 0.0, detail)

def b_rail4_col(bm, uv):
    add_box(bm, uv, -0.12, 0.12, -2.0, 2.0, 0.0, 1.0)

make_asset("s1_railing_4m", (0, -24), lambda bm, uv: b_rail4(bm, uv, True),
           lambda bm, uv: b_rail4(bm, uv, False), b_rail4_col,
           meta={"id": "RAIL", "dims": "0.24 x 4.0 x 1.0 m", "pivot": "Bottom-centre"})

# 2.2 Support pillar (2 x 2 x 10 m)
def b_pillar(bm, uv, detail=True):
    # Base plinth
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 1.2, "hex")
    # Main octagonal shaft
    add_cyl(bm, uv, 0, 0, 1.2, 8.8, 0.78, 0.68, 8 if detail else 4, "steel_dk")
    # Capital
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 8.8, 10.0, "steel")
    if detail:
        # Gold collar rings + vertical flange ribs
        for gz in (1.25, 5.0, 8.70):
            add_box(bm, uv, -0.88, 0.88, -0.88, 0.88, gz - 0.10, gz + 0.10, "gold")
        for ang in (0, 90, 180, 270):
            a = math.radians(ang)
            rx, ry = 0.76 * math.cos(a), 0.76 * math.sin(a)
            add_box(bm, uv, rx - 0.12, rx + 0.12, ry - 0.12, ry + 0.12, 1.2, 8.8, "steel")

def b_pillar_col(bm, uv):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 10.0)

make_asset("s1_pillar_support_2x10", (6, -24), lambda bm, uv: b_pillar(bm, uv, True),
           lambda bm, uv: b_pillar(bm, uv, False), b_pillar_col,
           meta={"id": "PILLAR", "dims": "2 x 2 x 10 m", "pivot": "Bottom-centre"})

# 2.3 Underside support strut/bracket (4 m span x 6 m drop)
def b_strut(bm, uv, detail=True):
    # Top mounting plate at Z=0, vertical spine at Y=0, diagonal brace down to Z=-6
    add_box(bm, uv, -0.35, 0.35, -2.0, 2.0, -0.40, 0.00, "under")
    add_box(bm, uv, -0.30, 0.30, -0.30, 0.30, -6.0, -0.40, "steel_dk")
    # Diagonal braces on +Y and -Y
    for sgn in (-1, 1):
        add_prism_y(bm, uv,
                    [(-0.24, -5.8), (0.24, -5.8), (0.24, -5.2), (-0.24, -5.2)],
                    [(-0.24, -0.4), (0.24, -0.4), (0.24, 0.0), (-0.24, 0.0)],
                    0.0 if sgn > 0 else -2.0, 2.0 if sgn > 0 else 0.0, "steel")
    if detail:
        add_box(bm, uv, -0.38, 0.38, -0.40, 0.40, -3.2, -2.8, "gold")
        add_box(bm, uv, -0.38, 0.38, -0.40, 0.40, -6.0, -5.6, "hex")

def b_strut_col(bm, uv):
    add_box(bm, uv, -0.35, 0.35, -2.0, 2.0, -6.0, 0.0)

make_asset("s1_underside_strut_4x6", (12, -24), lambda bm, uv: b_strut(bm, uv, True),
           lambda bm, uv: b_strut(bm, uv, False), b_strut_col,
           meta={"id": "STRUT", "dims": "0.7 x 4.0 x 6.0 m drop", "pivot": "Top-centre (deck underside)"})

# 2.4 B2 Wall-run panel (8 m long x 6 m tall x 0.5 m thick)
def b_b2_wallrun(bm, uv, detail=True):
    # Faces -X and +X; length along Y (-4..+4), height Z (0..6)
    add_box(bm, uv, -0.25, 0.25, -4.0, 4.0, 0.0, 6.0, "hex")
    # Steel frame border
    add_box(bm, uv, -0.28, 0.28, -4.0, 4.0, 0.0, 0.45, "steel")
    add_box(bm, uv, -0.28, 0.28, -4.0, 4.0, 5.55, 6.0, "steel")
    add_box(bm, uv, -0.28, 0.28, -4.0, -3.65, 0.45, 5.55, "steel")
    add_box(bm, uv, -0.28, 0.28, 3.65, 4.0, 0.45, 5.55, "steel")
    # Three horizontal cyan wall-run strips on both faces
    for cz in (1.6, 3.0, 4.4):
        add_box(bm, uv, -0.29, 0.29, -3.7, 3.7, cz - 0.12, cz + 0.12, "cyan")
    if detail:
        add_box(bm, uv, -0.30, 0.30, -3.7, 3.7, 0.45, 0.56, "gold")
        add_box(bm, uv, -0.30, 0.30, -3.7, 3.7, 5.44, 5.55, "gold")
        for py in (-1.33, 1.33):
            add_box(bm, uv, -0.27, 0.27, py - 0.08, py + 0.08, 0.45, 5.55, "steel_dk")

def b_b2_col(bm, uv):
    add_box(bm, uv, -0.25, 0.25, -4.0, 4.0, 0.0, 6.0)

make_asset("s1_b2_wallrun_panel_8x6", (20, -24), lambda bm, uv: b_b2_wallrun(bm, uv, True),
           lambda bm, uv: b_b2_wallrun(bm, uv, False), b_b2_col,
           meta={"id": "B2", "dims": "0.5 x 8.0 x 6.0 m", "pivot": "Bottom-centre"})

# 2.5 B4 Barrier, low traffic block (4 m wide x 1 m tall x 1 m deep)
def b_b4(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -0.50, 0.50, 0.0, 0.30, "hex")
    add_box(bm, uv, -1.92, 1.92, -0.36, 0.36, 0.30, 1.00, "steel")
    if detail:
        add_box(bm, uv, -1.96, 1.96, -0.40, 0.40, 0.62, 0.72, "gold")
        for bx in (-1.4, 0.0, 1.4):
            add_box(bm, uv, bx - 0.14, bx + 0.14, -0.42, 0.42, 0.28, 1.02, "steel_dk")

def b_b4_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -0.50, 0.50, 0.0, 1.0)

make_asset("s1_b4_barrier_low_4x1", (28, -22), lambda bm, uv: b_b4(bm, uv, True),
           lambda bm, uv: b_b4(bm, uv, False), b_b4_col,
           meta={"id": "B4", "dims": "4.0 x 1.0 x 1.0 m", "pivot": "Bottom-centre"})

# 2.6 B5 Barrier, tall barricade / squad cover (4 m wide x 2 m tall x 1 m deep)
def b_b5(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -0.50, 0.50, 0.0, 0.40, "under")
    add_box(bm, uv, -1.95, 1.95, -0.40, 0.40, 0.40, 2.00, "steel")
    add_box(bm, uv, -1.55, 1.55, -0.43, 0.43, 0.55, 1.75, "hex")
    if detail:
        add_box(bm, uv, -1.98, 1.98, -0.44, 0.44, 1.82, 1.94, "gold")
        for bx in (-1.85, 0.0, 1.85):
            add_box(bm, uv, bx - 0.16, bx + 0.16, -0.48, 0.48, 0.0, 2.04, "steel_dk")

def b_b5_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -0.50, 0.50, 0.0, 2.0)

make_asset("s1_b5_barrier_tall_4x2", (36, -22), lambda bm, uv: b_b5(bm, uv, True),
           lambda bm, uv: b_b5(bm, uv, False), b_b5_col,
           meta={"id": "B5", "dims": "4.0 x 1.0 x 2.0 m", "pivot": "Bottom-centre"})

# 2.7 Swappable Per-Girl Boss Arena Banner Frame (character-neutral geometry + swappable accent slot)
def b_banner(bm, uv, detail=True):
    # Frame: 2.4 m wide x 5.0 m tall x 0.3 m deep; inner banner panel uses mat_idx=1 (M_S1_GirlAccent_Swappable)
    add_box(bm, uv, -1.20, -1.00, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, 1.00, 1.20, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 4.75, 5.05, "gold", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 0.0, 0.35, "steel", mat_idx=0)
    # Swappable banner cloth/hologram panel
    add_box(bm, uv, -0.92, 0.92, -0.04, 0.04, 0.55, 4.65, "steel", mat_idx=1)
    if detail:
        add_box(bm, uv, -1.05, 1.05, -0.10, 0.10, 0.45, 0.55, "gold", mat_idx=0)

def b_banner_col(bm, uv):
    add_box(bm, uv, -1.20, 1.20, -0.18, 0.18, 0.0, 5.0)

make_asset("s1_boss_banner_frame", (44, -22), lambda bm, uv: b_banner(bm, uv, True),
           lambda bm, uv: b_banner(bm, uv, False), b_banner_col,
           materials=(mat, mat_swap),
           meta={"id": "BANNER", "dims": "2.4 x 0.36 x 5.0 m (swappable per-girl accent material)", "pivot": "Bottom-centre"})

# ==============================================================================
# 3. PRINTER CHECKPOINT & UNDERGROUND BOSS GATE
# ==============================================================================

# 3.1 K1 Printer room shell (14 m wide X -7..+7, 16 m long Unity Z 0..16 -> Blender Y 0..-16, ceiling 8 m)
def b_k1_shell(bm, uv, detail=True):
    # Floor (-7..7, Y -16..0, Z -0.5..0)
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, -0.50, 0.00, "steel")
    add_box(bm, uv, -6.5, 6.5, -15.5, -0.5, -0.02, 0.008, "hex")
    # Cyan floor guide strips along bypass (+X) and centre
    add_box(bm, uv, -2.0, -1.85, -16.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 1.85, 2.0, -16.0, 0.0, -0.02, 0.012, "cyan")
    # Ceiling (Z 8.0..8.5)
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, 8.0, 8.5, "under")
    # Side walls (X -7.5..-7.0 and +7.0..+7.5)
    add_box(bm, uv, -7.5, -7.0, -16.5, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, 7.0, 7.5, -16.5, 0.5, 0.0, 8.0, "steel")
    # Entry wall at Y=0..0.5 with 4 m wide x 4 m tall opening (X -2..+2, Z 0..4)
    add_box(bm, uv, -7.0, -2.0, 0.0, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, 2.0, 7.0, 0.0, 0.5, 0.0, 8.0, "steel")
    add_box(bm, uv, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0, "steel_dk")
    # Exit wall at Y=-16.5..-16.0 with 6 m wide x 6 m tall opening (X -3..+3, Z 0..6)
    add_box(bm, uv, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0, "steel")
    add_box(bm, uv, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0, "steel")
    add_box(bm, uv, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0, "steel_dk")
    if detail:
        # Interior structural ribs every 4 m + gold trim band along walls
        for ry in (-2.0, -6.0, -10.0, -14.0):
            add_box(bm, uv, -7.0, -6.6, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, 6.6, 7.0, ry - 0.25, ry + 0.25, 0.0, 8.0, "steel_dk")
            add_box(bm, uv, -7.0, 7.0, ry - 0.25, ry + 0.25, 7.4, 8.0, "steel_dk")
        add_box(bm, uv, -7.02, -6.92, -16.0, 0.0, 3.6, 3.85, "gold")
        add_box(bm, uv, 6.92, 7.02, -16.0, 0.0, 3.6, 3.85, "gold")
        # Entry & exit door frames with cyan accent
        add_box(bm, uv, -2.15, -1.98, -0.05, 0.55, 0.0, 4.15, "steel_dk")
        add_box(bm, uv, 1.98, 2.15, -0.05, 0.55, 0.0, 4.15, "steel_dk")
        add_box(bm, uv, -2.15, 2.15, -0.05, 0.55, 4.0, 4.2, "gold")
        add_box(bm, uv, -3.15, 3.15, -16.55, -15.95, 6.0, 6.22, "gold")

def b_k1_col(bm, uv):
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, -0.5, 0.0)
    add_box(bm, uv, -7.5, 7.5, -16.5, 0.5, 8.0, 8.5)
    add_box(bm, uv, -7.5, -7.0, -16.5, 0.5, 0.0, 8.0)
    add_box(bm, uv, 7.0, 7.5, -16.5, 0.5, 0.0, 8.0)
    add_box(bm, uv, -7.0, -2.0, 0.0, 0.5, 0.0, 8.0)
    add_box(bm, uv, 2.0, 7.0, 0.0, 0.5, 0.0, 8.0)
    add_box(bm, uv, -2.0, 2.0, 0.0, 0.5, 4.0, 8.0)
    add_box(bm, uv, -7.0, -3.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, uv, 3.0, 7.0, -16.5, -16.0, 0.0, 8.0)
    add_box(bm, uv, -3.0, 3.0, -16.5, -16.0, 6.0, 8.0)

make_asset("s1_k1_printer_room_14x16", (0, -40), lambda bm, uv: b_k1_shell(bm, uv, True),
           lambda bm, uv: b_k1_shell(bm, uv, False), b_k1_col,
           meta={"id": "K1", "dims": "14 x 16 m interior (15 x 17 m shell), 8 m ceiling", "pivot": "Entry floor centre (0,0,0)"})

# 3.2 C20 3D / Resin Printer (4 x 4 m footprint, 6 m tall, faces +X; purple ONLY on interactable console)
def b_c20_printer(bm, uv, detail=True):
    # Base plinth (4x4x0.5 m)
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 0.0, 0.50, "hex")
    add_box(bm, uv, -1.85, 1.85, -1.85, 1.85, 0.50, 0.70, "steel")
    # Four corner gantry columns
    for sx in (-1.65, 1.65):
        for sy in (-1.65, 1.65):
            add_box(bm, uv, sx - 0.25, sx + 0.25, sy - 0.25, sy + 0.25, 0.50, 5.40, "steel_dk")
    # Upper gantry crown (Z 5.2..6.0)
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 5.20, 6.00, "steel")
    add_box(bm, uv, -2.05, 2.05, -2.05, 2.05, 5.30, 5.46, "gold")
    # Central print chamber cylinder + cyan resin/hologram core
    add_cyl(bm, uv, -0.1, 0.0, 0.70, 1.15, 1.25, 1.15, 12 if detail else 6, "steel")
    add_cyl(bm, uv, -0.1, 0.0, 1.15, 4.65, 0.92, 0.92, 12 if detail else 6, "cyan")
    add_cyl(bm, uv, -0.1, 0.0, 4.65, 5.20, 1.15, 1.25, 12 if detail else 6, "steel")
    # Back reactor spine (-X side)
    add_box(bm, uv, -1.95, -1.15, -1.10, 1.10, 0.70, 5.20, "under")
    # Front (+X) interactable console pedestal with PURPLE #8E5BD8 interactable screen
    add_box(bm, uv, 1.35, 1.98, -0.65, 0.65, 0.50, 1.45, "steel_dk")
    add_box(bm, uv, 1.92, 2.02, -0.52, 0.52, 1.05, 1.42, "purple")
    if detail:
        # Print gantry arm + gold rings + side coolant tanks
        add_box(bm, uv, -1.35, 1.35, -1.35, -1.10, 3.0, 3.35, "gold")
        add_box(bm, uv, -1.35, 1.35, 1.10, 1.35, 3.0, 3.35, "gold")
        for sy in (-1.45, 1.45):
            add_cyl(bm, uv, -1.1, sy, 0.7, 4.5, 0.28, 0.28, 8, "steel")
        # Purple floor interaction strip directly in front of console (+X)
        add_box(bm, uv, 1.92, 2.04, -0.80, 0.80, 0.0, 0.08, "purple")

def b_c20_col(bm, uv):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, 0.0, 6.0)

make_asset("s1_c20_printer_4x4", (16, -44), lambda bm, uv: b_c20_printer(bm, uv, True),
           lambda bm, uv: b_c20_printer(bm, uv, False), b_c20_col,
           meta={"id": "C20", "dims": "4.0 x 4.0 x 6.0 m (faces +X; purple console)", "pivot": "Bottom-centre"})

# 3.3 C21 Checkpoint pad (2 x 2 m flush pad with purple #8E5BD8 interactable core)
def b_c21_cp(bm, uv, detail=True):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 0.06, "steel_dk")
    add_box(bm, uv, -0.82, 0.82, -0.82, 0.82, 0.06, 0.09, "purple")
    add_box(bm, uv, -0.58, 0.58, -0.58, 0.58, 0.08, 0.10, "hex")
    if detail:
        # Four corner gold tabs + central purple beacon disc
        for sx in (-0.90, 0.90):
            for sy in (-0.90, 0.90):
                add_box(bm, uv, sx - 0.12, sx + 0.12, sy - 0.12, sy + 0.12, 0.04, 0.11, "gold")
        add_cyl(bm, uv, 0, 0, 0.09, 0.12, 0.30, 0.25, 8, "purple")

def b_c21_col(bm, uv):
    add_box(bm, uv, -1.0, 1.0, -1.0, 1.0, 0.0, 0.10)

make_asset("s1_c21_checkpoint_pad_2x2", (24, -44), lambda bm, uv: b_c21_cp(bm, uv, True),
           lambda bm, uv: b_c21_cp(bm, uv, False), b_c21_col,
           meta={"id": "C21", "dims": "2.0 x 2.0 x 0.12 m (purple interactable pad)", "pivot": "Bottom-centre"})

# 3.4 C24 K2 Approach Corridor (6 m clear width x 10 m length x 6 m clear height)
def b_c24_k2(bm, uv, detail=True):
    # Pivot at entry floor centre (0,0,0), extends along -Y to y=-10 (Unity Z 0..10)
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, -0.50, 0.00, "steel")
    add_box(bm, uv, -2.5, 2.5, -10.0, 0.0, -0.02, 0.008, "hex")
    add_box(bm, uv, -2.85, -2.65, -10.0, 0.0, -0.02, 0.012, "cyan")
    add_box(bm, uv, 2.65, 2.85, -10.0, 0.0, -0.02, 0.012, "cyan")
    # Walls & ceiling (0.5 m outside clear interior)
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

def b_c24_col(bm, uv):
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, -0.5, 0.0)
    add_box(bm, uv, -3.5, -3.0, -10.0, 0.0, 0.0, 6.0)
    add_box(bm, uv, 3.0, 3.5, -10.0, 0.0, 0.0, 6.0)
    add_box(bm, uv, -3.5, 3.5, -10.0, 0.0, 6.0, 6.5)

make_asset("s1_c24_k2_corridor_6x10", (34, -40), lambda bm, uv: b_c24_k2(bm, uv, True),
           lambda bm, uv: b_c24_k2(bm, uv, False), b_c24_col,
           meta={"id": "C24", "dims": "6 x 10 m clear (7 x 10 x 6.5 m shell)", "pivot": "Entry floor centre (0,0,0)"})

# 3.5 C23 Underground Boss Gate with Purple Seal (6 x 6 m opening, 10 x 8 x 2 m monumental frame)
def b_c23_gate(bm, uv, detail=True):
    # Left & right armoured pylons (X -5..-3 and +3..+5, Y -1..+1, Z 0..8)
    for sgn in (-1, 1):
        x0, x1 = (3.0, 5.0) if sgn > 0 else (-5.0, -3.0)
        add_box(bm, uv, x0, x1, -1.0, 1.0, 0.0, 8.0, "steel")
        # Inner recessed hex face
        ix0, ix1 = (2.92, 3.05) if sgn > 0 else (-3.05, -2.92)
        add_box(bm, uv, ix0, ix1, -0.75, 0.75, 0.0, 6.0, "hex")
        if detail:
            # Stepped buttress ribs & gold filigree bands
            bx0, bx1 = (3.4, 4.6) if sgn > 0 else (-4.6, -3.4)
            add_box(bm, uv, bx0, bx1, -1.25, 1.25, 0.0, 2.2, "steel_dk")
            add_box(bm, uv, bx0, bx1, -1.18, 1.18, 2.2, 6.8, "steel_dk")
            for gz in (1.2, 3.5, 5.8, 7.6):
                add_box(bm, uv, x0 - 0.06, x1 + 0.06, -1.08, 1.08, gz - 0.12, gz + 0.12, "gold")
    # Heavy lintel beam (Z 6.0..8.0)
    add_box(bm, uv, -5.2, 5.2, -1.15, 1.15, 6.0, 8.0, "steel")
    add_box(bm, uv, -3.4, 3.4, -1.22, 1.22, 6.1, 6.45, "gold")
    if detail:
        # Crest crown
        add_box(bm, uv, -3.6, 3.6, -0.95, 0.95, 8.0, 8.75, "steel_dk")
        add_box(bm, uv, -2.2, 2.2, -1.02, 1.02, 8.35, 8.58, "gold")
    # Threshold sill
    add_box(bm, uv, -3.2, 3.2, -1.0, 1.0, -0.15, 0.02, "hex")
    # PURPLE #8E5BD8 Boss Gate Seal across the 6 x 6 m opening (NO RED!)
    add_box(bm, uv, -2.96, 2.96, -0.10, 0.10, 0.04, 5.96, "purple")
    if detail:
        # Structural lock bars framing the purple seal
        for sz in (1.95, 4.05):
            add_box(bm, uv, -3.0, 3.0, -0.18, 0.18, sz - 0.08, sz + 0.08, "steel_dk")
        add_box(bm, uv, -0.12, 0.12, -0.18, 0.18, 0.04, 5.96, "steel_dk")

def b_c23_col(bm, uv):
    # Collision for frame pylons & lintel (seal collider toggled separately in Unity)
    add_box(bm, uv, -5.0, -3.0, -1.0, 1.0, 0.0, 8.0)
    add_box(bm, uv, 3.0, 5.0, -1.0, 1.0, 0.0, 8.0)
    add_box(bm, uv, -5.0, 5.0, -1.0, 1.0, 6.0, 8.0)

make_asset("s1_c23_boss_gate_6x6", (48, -44), lambda bm, uv: b_c23_gate(bm, uv, True),
           lambda bm, uv: b_c23_gate(bm, uv, False), b_c23_col,
           meta={"id": "C23", "dims": "10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal", "pivot": "Doorway bottom-centre"})

# ==============================================================================
# 4. SKYLINE BACKDROP SILHOUETTES (very cheap, distant, matching skybox_sector1_skybridge_v2)
# ==============================================================================

# 4.1 Floating megastructure fragments cluster (~80 m span)
def _bg_card(bm, uv, cx, cy, z0, z1, w, profile):
    """Vertical silhouette card in the XZ plane at depth cy. profile: list of (x_frac -0.5..0.5, top_frac 0..1)."""
    pts = [(-0.5, 0.0)] + list(profile) + [(0.5, 0.0)]
    faces = []
    for i in range(1, len(pts) - 1):
        tri = [pts[0], pts[i], pts[i + 1]]
        vs = [bm.verts.new((cx + px * w, cy, z0 + (z1 - z0) * pz)) for px, pz in tri]
        faces.append(bm.faces.new(vs))
        faces.append(bm.faces.new([bm.verts.new(v.co) for v in reversed(vs)]))
    for fc in faces:
        fc.material_index = 0
    if uv is not None:
        map_faces_to_cell(faces, uv, "backdrop")
    return faces

def b_bg_frags(bm, uv):
    # v2: floating fragments at 3 depth layers (near y -6, mid y +4, far y +16) plus skyline silhouette cards.
    blocks = [
        # near layer
        (-30, -6, 6, 12, 8, 16), (-14, -6, -14, 5, 5, 20),
        (18, -6, 10, 10, 7, 14), (30, -6, -10, 4, 4, 16),
        # mid layer
        (-36, 4, 10, 12, 10, 18), (-20, 4, 16, 10, 8, 14), (-6, 4, 6, 16, 12, 26),
        (14, 4, 14, 11, 9, 20), (30, 4, 10, 14, 10, 16),
        (-24, 4, -16, 5, 5, 22), (4, 4, -22, 6, 6, 28), (26, 4, -14, 4, 4, 18),
        # far layer (smaller, higher, hazier placement)
        (-44, 16, 22, 8, 6, 10), (-10, 16, 28, 10, 6, 12), (22, 16, 26, 7, 5, 9), (40, 16, 18, 9, 6, 12),
        (6, 16, -30, 3, 3, 14),
    ]
    for (cx, cy, cz, sx, sy, sz) in blocks:
        add_box(bm, uv, cx - sx / 2, cx + sx / 2, cy - sy / 2, cy + sy / 2, cz - sz / 2, cz + sz / 2, "backdrop")
    # Skyline silhouette cards: stepped megastructure skyline behind the fragments (far layer)
    sky = [(-0.5, 0.35), (-0.42, 0.35), (-0.42, 0.62), (-0.34, 0.62), (-0.34, 0.48), (-0.22, 0.48),
           (-0.22, 0.85), (-0.18, 1.0), (-0.15, 0.85), (-0.15, 0.55), (-0.02, 0.55), (-0.02, 0.7),
           (0.08, 0.7), (0.08, 0.42), (0.2, 0.42), (0.2, 0.78), (0.27, 0.78), (0.27, 0.5),
           (0.38, 0.5), (0.38, 0.66), (0.46, 0.66), (0.46, 0.3)]
    _bg_card(bm, uv, -20, 26, -6, 40, 70, sky)
    _bg_card(bm, uv, 42, 30, -4, 30, 56, sky)
    sky2 = [(-0.5, 0.5), (-0.36, 0.5), (-0.36, 0.9), (-0.3, 0.9), (-0.3, 0.6), (-0.1, 0.6), (-0.1, 0.75),
            (0.05, 0.75), (0.05, 0.45), (0.25, 0.45), (0.25, 1.0), (0.3, 1.0), (0.3, 0.55), (0.5, 0.55)]
    _bg_card(bm, uv, 8, 34, -8, 34, 64, sky2)

make_asset("s1_bg_floating_fragments", (0, -72), b_bg_frags, None, None,
           meta={"id": "BG1", "dims": "~80 x 16 x 56 m distant silhouette cluster", "pivot": "Centre (non-colliding backdrop)"})

# 4.2 Distant Launch Tower & Gantry Crane Silhouette (matching skybox_sector1_skybridge_v2)
def b_bg_tower(bm, uv):
    # v2: launch tower with paired catcher arms, service gantries and a tapered crown.
    add_box(bm, uv, -4.5, 4.5, -4.5, 4.5, 0.0, 56.0, "backdrop")
    add_box(bm, uv, -7.5, 7.5, -6.5, 6.5, 0.0, 14.0, "backdrop")
    add_box(bm, uv, -3.0, 3.0, -3.0, 3.0, 56.0, 64.0, "backdrop")
    add_cyl(bm, uv, 0, 0, 64.0, 70.0, 2.2, 0.3, 6, "backdrop")
    # Catcher arms: two pairs of angled arms reaching inward toward the tower at two heights
    for sgn in (-1, 1):
        for (zc, reach, thick) in ((44.0, 22.0, 2.2), (30.0, 17.0, 1.8)):
            x_out = sgn * (4.5 + reach)
            x_in = sgn * 4.5
            xa, xb = sorted((x_out, x_in))
            add_box(bm, uv, xa, xb, -thick, thick, zc, zc + thick, "backdrop")
            # angled tip block (chopstick catcher)
            tip_a, tip_b = sorted((x_in, x_in + sgn * 3.0))
            add_box(bm, uv, tip_a, tip_b, -thick * 1.3, thick * 1.3, zc - 2.6, zc + thick, "backdrop")
            # vertical hinge column at the arm root
            col_a, col_b = sorted((x_out, x_out - sgn * 3.0))
            add_box(bm, uv, col_a, col_b, -thick * 1.4, thick * 1.4, zc - 9.0, zc + thick + 1.0, "backdrop")
    # Side service gantries
    add_box(bm, uv, -34.0, -4.5, -1.5, 1.5, 18.0, 20.5, "backdrop")
    add_box(bm, uv, 4.5, 26.0, -1.4, 1.4, 12.0, 14.2, "backdrop")
    # Stepped shoulders
    add_box(bm, uv, -6.0, 6.0, -5.5, 5.5, 14.0, 20.0, "backdrop")
    # Hanging foundation spire below horizon
    add_cyl(bm, uv, 0, 0, -28.0, 0.0, 1.2, 6.5, 6, "backdrop")

make_asset("s1_bg_launch_tower", (48, -72), b_bg_tower, None, None,
           meta={"id": "BG2", "dims": "61 x 13 x 94 m distant launch tower silhouette", "pivot": "Horizon base centre (non-colliding backdrop)"})

# 4.3 Broken Orbital Ring Arc Segment (~200 m span)
def b_bg_ring(bm, uv):
    # v2: broken orbital ring with a thicker band, inner rail, and station nodes at intervals.
    segs = 14
    r_in, r_out = 96.0, 102.0
    for i in range(segs):
        if i in (4, 10):  # shattered gaps matching skybox
            continue
        a0 = math.radians(-65 + 130 * (i / segs))
        a1 = math.radians(-65 + 130 * ((i + 1) / segs) - 1.0)
        for (ra, rb, zb, zt) in ((r_in, r_out, -1.8, 1.8), (r_in - 2.2, r_in - 1.2, -0.7, 0.7)):
            p00 = (ra * math.sin(a0), ra * math.cos(a0) - 96.0)
            p01 = (rb * math.sin(a0), rb * math.cos(a0) - 96.0)
            p11 = (rb * math.sin(a1), rb * math.cos(a1) - 96.0)
            p10 = (ra * math.sin(a1), ra * math.cos(a1) - 96.0)
            vs_b = [bm.verts.new((p[0], p[1], zb)) for p in (p00, p01, p11, p10)]
            vs_t = [bm.verts.new((p[0], p[1], zt)) for p in (p00, p01, p11, p10)]
            fs = [
                bm.faces.new(list(reversed(vs_b))),
                bm.faces.new(vs_t),
                bm.faces.new((vs_b[0], vs_b[1], vs_t[1], vs_t[0])),
                bm.faces.new((vs_b[1], vs_b[2], vs_t[2], vs_t[1])),
                bm.faces.new((vs_b[2], vs_b[3], vs_t[3], vs_t[2])),
                bm.faces.new((vs_b[3], vs_b[0], vs_t[0], vs_t[3])),
            ]
            bmesh.ops.recalc_face_normals(bm, faces=fs)
            map_faces_to_cell(fs, uv, "backdrop")
        if i in (1, 6, 12):
            am = (a0 + a1) * 0.5
            nx, ny = 99.0 * math.sin(am), 99.0 * math.cos(am) - 96.0
            add_box(bm, uv, nx - 3.2, nx + 3.2, ny - 3.2, ny + 3.2, -4.2, 4.2, "backdrop")
            add_cyl(bm, uv, nx, ny, 4.2, 9.0, 0.6, 0.2, 4, "backdrop")

make_asset("s1_bg_orbital_ring_arc", (24, -105), b_bg_ring, None, None,
           meta={"id": "BG3", "dims": "~185 m broken orbital ring arc", "pivot": "Arc apex centre (non-colliding backdrop)"})

# Save metadata for README/tri tables
import json
# 26. Early unreachable optional ledge (4 x 4 x 0.8 m) — Thread 2 #19 / #01 (double-jump & Iris wall-run payoff)
def b_opt_ledge(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, -0.55, -0.14, "under")
    add_box(bm, uv, -2.0, 2.0, -2.0, 2.0, -0.14, 0.00, "steel")
    add_box(bm, uv, -1.55, 1.55, -1.55, 1.55, -0.02, 0.01, "hex")
    add_box(bm, uv, -1.6, 1.6, -1.96, -1.80, -0.02, 0.015, "cyan")
    if detail:
        add_box(bm, uv, -2.0, 2.0, 1.72, 2.0, 0.0, 0.65, "steel_dk")
        add_box(bm, uv, -1.6, -1.2, -0.4, 2.0, -0.95, -0.55, "under")
        add_box(bm, uv, 1.2, 1.6, -0.4, 2.0, -0.95, -0.55, "under")
        add_box(bm, uv, -0.55, 0.55, 0.25, 1.35, 0.0, 0.14, "steel_dk")  # v2: was gold; gold = scrap cache, S1 preview ledges carry none

def b_opt_ledge_col(bm, uv):
    add_box(bm, None, -2.0, 2.0, -2.0, 2.0, -0.55, 0.00, "steel")

make_asset("s1_optional_ledge_4x4", (36, -14), lambda bm, uv: b_opt_ledge(bm, uv, True),
           lambda bm, uv: b_opt_ledge(bm, uv, False), b_opt_ledge_col,
           meta={"id": "OPT1", "dims": "4 x 4 x 0.8 m (cantilever ledge)", "pivot": "Top-centre (walking surface Y=0); place +5.0 m above lane; Sector 1 preview ledge (double jump unlocks after boss slot 1)"})

(SRC / "kit_meta.json").write_text(json.dumps(
    [{"name": n, "slot": list(s), **m} for (n, s, m) in ASSET_INFO], indent=2
))

bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
print(f"Built {len(ASSET_INFO)} modular kit pieces -> {BLEND_OUT}")
