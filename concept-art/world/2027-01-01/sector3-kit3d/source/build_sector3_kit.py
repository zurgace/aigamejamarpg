#!/usr/bin/env python3
"""Procedurally build the Sector 3 Crown Spire modular kit in Blender 5.3.1 (headless, on the box).
Run:
  python3 make_textures_s3.py
  blender -b --factory-startup --python-exit-code 1 -P build_sector2_kit.py
Conventions follow the Sector 1 kit: 1 unit = 1 m, 2 m module, shared 1024x512 atlas,
LOD0 / LOD1 / _COL per piece, UV2 lightmap UVs, vertex-colour AO.
Blender (x, y, z) -> Unity (x, z, -y): Blender -Y = Unity +Z (forward), Blender +Z = Unity +Y (up).
Pieces whose pivot is an entry edge extend along Blender -Y (Unity +Z).
Layout authority: docs/design/sector3-greybox-spec.md on claude-mode at 132d539 (blob d8654467), with boss-sector3-astra.md and GDD v0.6.5.
Atlas cells: steel (matte ivory), steel_dk, hex, under = midnight blue #1B2A4A, gold, cyan, purple, lift = lift blue #2878D0.
Bypass green #35A853 uses a second flat material slot (M_S3_BypassGreen).
"""
import math, json
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector, Matrix

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "source"
TEX = SRC / "textures"
BLEND_OUT = SRC / "sector3_crown_spire_kit.blend"

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.name = "Sector3_CrownSpire_Kit"
scene.unit_settings.system = "METRIC"
scene.unit_settings.scale_length = 1.0
scene.unit_settings.length_unit = "METERS"

def load_img(name, colorspace="sRGB"):
    img = bpy.data.images.load(str(TEX / name), check_existing=True)
    img.colorspace_settings.name = colorspace
    img.pack()
    return img

img_alb = load_img("s3_kit_atlas_albedo.png", "sRGB")
img_met = load_img("s3_kit_atlas_metallic.png", "Non-Color")
img_rgh = load_img("s3_kit_atlas_roughness.png", "Non-Color")
img_emi = load_img("s3_kit_atlas_emission.png", "sRGB")

def atlas_material(name, emission_strength):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    uvn = nt.nodes.new("ShaderNodeUVMap"); uvn.uv_map = "UVMap"
    for img, sock, y in ((img_alb, "Base Color", 300), (img_met, "Metallic", 50),
                         (img_rgh, "Roughness", -200), (img_emi, "Emission Color", -450)):
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = img; t.location = (-400, y)
        nt.links.new(uvn.outputs["UV"], t.inputs["Vector"])
        nt.links.new(t.outputs["Color"], bsdf.inputs[sock])
    bsdf.inputs["Emission Strength"].default_value = emission_strength
    return m

mat = atlas_material("M_S3_KitAtlas", 2.4)
# Smoke cards: same atlas, alpha-blended, unlit-ish grey. Placeholder for steam/smoke VFX.
mat_smoke = bpy.data.materials.new("M_S3_SmokeCard_Placeholder")
mat_smoke.use_nodes = True
_bs = next(n for n in mat_smoke.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
_bs.inputs["Base Color"].default_value = (0.36, 0.34, 0.33, 1.0)
_bs.inputs["Alpha"].default_value = 0.45
_bs.inputs["Roughness"].default_value = 1.0
try:
    mat_smoke.surface_render_method = "BLENDED"
except Exception:
    pass
mat_smoke.blend_method = "BLEND" if hasattr(mat_smoke, "blend_method") else None

# Swappable per-girl accent: matte jade #4B7A69 default. Runtime swaps colour per girl.
mat_swap = bpy.data.materials.new("M_S3_GirlAccent_Swappable")
mat_swap.use_nodes = True
bsdf_s = next(n for n in mat_swap.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
bsdf_s.inputs["Base Color"].default_value = (0.07036, 0.194618, 0.141263, 1.0)
bsdf_s.inputs["Metallic"].default_value = 0.0
bsdf_s.inputs["Roughness"].default_value = 0.88
bsdf_s.inputs["Emission Color"].default_value = (0.0, 0.0, 0.0, 1.0)
bsdf_s.inputs["Emission Strength"].default_value = 0.0
mat_swap.diffuse_color = (0.07036, 0.194618, 0.141263, 1.0)
mat.diffuse_color = (0.341914, 0.323143, 0.278894, 1.0)

# World: Sector 3 skybox v2 feel (deep midnight above, pale cool haze below)
world = bpy.data.worlds.new("W_Sector3_CrownSpire")
scene.world = world
world.use_nodes = True
wn, wl = world.node_tree.nodes, world.node_tree.links
wn.clear()
w_out = wn.new("ShaderNodeOutputWorld"); w_bg = wn.new("ShaderNodeBackground")
w_tc = wn.new("ShaderNodeTexCoord"); w_sep = wn.new("ShaderNodeSeparateXYZ")
w_ramp = wn.new("ShaderNodeValToRGB"); cr = w_ramp.color_ramp
cr.elements[0].position = 0.0; cr.elements[0].color = (0.30, 0.34, 0.42, 1)
e = cr.elements.new(0.5); e.color = (0.20, 0.25, 0.36, 1)
cr.elements[1].position = 1.0; cr.elements[1].color = (0.08, 0.11, 0.19, 1)
wl.new(w_tc.outputs["Generated"], w_sep.inputs["Vector"])
wl.new(w_sep.outputs["Z"], w_ramp.inputs["Fac"])
wl.new(w_ramp.outputs["Color"], w_bg.inputs["Color"])
wl.new(w_bg.outputs["Background"], w_out.inputs["Surface"])

# Bypass green #35A853 (greybox colour for the safe bypass lanes beside R1/R2)
mat_green = bpy.data.materials.new("M_S3_BypassGreen")
mat_green.use_nodes = True
_bg = next(n for n in mat_green.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
_bg.inputs["Base Color"].default_value = (0.045, 0.39, 0.088, 1.0)
_bg.inputs["Roughness"].default_value = 0.5
mat_green.diffuse_color = (0.035601, 0.391572, 0.0865, 1.0)

CELLS = {
    "steel": (0, 1), "steel_dk": (1, 1), "hex": (2, 1), "under": (3, 1),
    "gold": (0, 0), "cyan": (1, 0), "purple": (2, 0), "lift": (3, 0),
}

def cell_uv_bounds(name):
    col, brow = CELLS[name]
    u0 = col * 0.25 + 0.012; u1 = (col + 1) * 0.25 - 0.012
    v0 = brow * 0.5 + 0.024; v1 = (brow + 1) * 0.5 - 0.024
    return u0, u1, v0, v1

def map_faces_to_cell(faces, uv_layer, cell_name):
    u0, u1, v0, v1 = cell_uv_bounds(cell_name)
    du, dv = u1 - u0, v1 - v0
    for f in faces:
        n = f.normal
        ax = max(range(3), key=lambda i: abs(n[i]))
        coords = []
        for loop in f.loops:
            co = loop.vert.co
            coords.append((co.y, co.z) if ax == 0 else ((co.x, co.z) if ax == 1 else (co.x, co.y)))
        ps = [c[0] for c in coords]; qs = [c[1] for c in coords]
        pmin, qmin = min(ps), min(qs)
        pr = max(max(ps) - pmin, 1e-5); qr = max(max(qs) - qmin, 1e-5)
        for loop, (p, q) in zip(f.loops, coords):
            loop[uv_layer].uv = (u0 + ((p - pmin) / pr) * du, v0 + ((q - qmin) / qr) * dv)

def _finish(bm, faces, uv, cell, mat_idx):
    for f in faces:
        f.material_index = mat_idx
    bmesh.ops.recalc_face_normals(bm, faces=faces)
    if uv is not None:
        map_faces_to_cell(faces, uv, cell)
    return faces

def add_box(bm, uv, x0, x1, y0, y1, z0, z1, cell="steel", mat_idx=0):
    if x1 - x0 < 1e-6 or y1 - y0 < 1e-6 or z1 - z0 < 1e-6:
        return []
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    cx, cy, cz = (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2
    sx, sy, sz = x1 - x0, y1 - y0, z1 - z0
    for v in verts:
        v.co = Vector((cx + v.co.x * sx, cy + v.co.y * sy, cz + v.co.z * sz))
    faces = list({f for v in verts for f in v.link_faces})
    return _finish(bm, faces, uv, cell, mat_idx)

def add_prism(bm, uv, bottom, top, cell="steel", mat_idx=0):
    """Closed solid between two equal-length rings of points (bottom, top), CCW seen from above."""
    n = len(bottom)
    vb = [bm.verts.new(p) for p in bottom]; vt = [bm.verts.new(p) for p in top]
    faces = [bm.faces.new(list(reversed(vb))), bm.faces.new(vt)]
    for i in range(n):
        j = (i + 1) % n
        faces.append(bm.faces.new((vb[i], vb[j], vt[j], vt[i])))
    return _finish(bm, faces, uv, cell, mat_idx)

def add_poly_slab(bm, uv, pts_xy, z0, z1, cell="steel", mat_idx=0):
    return add_prism(bm, uv, [(x, y, z0) for x, y in pts_xy], [(x, y, z1) for x, y in pts_xy], cell, mat_idx)

def add_wedge_y(bm, uv, x0, x1, y_lo, y_hi, z_base, z_lo, z_hi, cell="steel"):
    """Ramp: top surface z_lo at y_lo, z_hi at y_hi."""
    bottom = [(x0, y_lo, z_base), (x1, y_lo, z_base), (x1, y_hi, z_base), (x0, y_hi, z_base)]
    top = [(x0, y_lo, z_lo), (x1, y_lo, z_lo), (x1, y_hi, z_hi), (x0, y_hi, z_hi)]
    return add_prism(bm, uv, bottom, top, cell)

def add_cyl(bm, uv, cx, cy, z0, z1, r0, r1=None, segs=12, cell="steel", mat_idx=0):
    r1 = r0 if r1 is None else r1
    res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r0, radius2=r1,
                                depth=z1 - z0, matrix=Matrix.Translation((cx, cy, (z0 + z1) / 2)))
    faces = list({f for v in res["verts"] for f in v.link_faces})
    return _finish(bm, faces, uv, cell, mat_idx)

def add_tube_y(bm, uv, cx, cz, y0, y1, r, segs=8, cell="steel_dk"):
    """Horizontal cylinder along Y (pipes)."""
    ring0 = [(cx + r * math.cos(2 * math.pi * i / segs), y0, cz + r * math.sin(2 * math.pi * i / segs)) for i in range(segs)]
    ring1 = [(cx + r * math.cos(2 * math.pi * i / segs), y1, cz + r * math.sin(2 * math.pi * i / segs)) for i in range(segs)]
    return add_prism(bm, uv, ring0, ring1, cell)

def arc_pts(cx, cy, r, a0, a1, segs):
    return [(cx + r * math.cos(a0 + (a1 - a0) * i / segs), cy + r * math.sin(a0 + (a1 - a0) * i / segs)) for i in range(segs + 1)]

def add_sector_slab(bm, uv, cx, cy, r_in, r_out, a0, a1, z0, z1, segs, cell="steel"):
    outer = arc_pts(cx, cy, r_out, a0, a1, segs)
    inner = arc_pts(cx, cy, r_in, a0, a1, segs) if r_in > 1e-6 else [(cx, cy)]
    pts = outer + list(reversed(inner))
    # ensure CCW
    area = sum(pts[i][0] * pts[(i + 1) % len(pts)][1] - pts[(i + 1) % len(pts)][0] * pts[i][1] for i in range(len(pts)))
    if area < 0:
        pts = list(reversed(pts))
    return add_poly_slab(bm, uv, pts, z0, z1, cell)

def add_quad_card(bm, uv, pts, cell="steel_dk", mat_idx=0):
    f = bm.faces.new([bm.verts.new(p) for p in pts])
    f.material_index = mat_idx
    if uv is not None:
        map_faces_to_cell([f], uv, cell)
    return [f]

def add_railing(bm, uv, x_pos, y0, y1, z_base=0.0, detail=True):
    add_box(bm, uv, x_pos - 0.08, x_pos + 0.08, y0, y1, z_base + 0.90, z_base + 1.00, "steel")
    if detail:
        add_box(bm, uv, x_pos - 0.04, x_pos + 0.04, y0, y1, z_base + 0.84, z_base + 0.90, "cyan")
        add_box(bm, uv, x_pos - 0.06, x_pos + 0.06, y0, y1, z_base + 0.42, z_base + 0.50, "gold")
    span = y1 - y0
    n = max(2, int(round(span / 4.0)) + 1) if detail else 2
    for i in range(n):
        py = y0 + 0.12 + (span - 0.24) * (i / max(1, n - 1))
        add_box(bm, uv, x_pos - 0.10, x_pos + 0.10, py - 0.10, py + 0.10, z_base, z_base + 0.96, "steel_dk")
    add_box(bm, uv, x_pos - 0.12, x_pos + 0.12, y0, y1, z_base, z_base + 0.16, "hex")

def add_railing_x(bm, uv, y_pos, x0, x1, z_base=0.0, detail=True):
    add_box(bm, uv, x0, x1, y_pos - 0.08, y_pos + 0.08, z_base + 0.90, z_base + 1.00, "steel")
    if detail:
        add_box(bm, uv, x0, x1, y_pos - 0.04, y_pos + 0.04, z_base + 0.84, z_base + 0.90, "cyan")
    span = x1 - x0
    n = max(2, int(round(span / 4.0)) + 1) if detail else 2
    for i in range(n):
        px = x0 + 0.12 + (span - 0.24) * (i / max(1, n - 1))
        add_box(bm, uv, px - 0.10, px + 0.10, y_pos - 0.10, y_pos + 0.10, z_base, z_base + 0.96, "steel_dk")
    add_box(bm, uv, x0, x1, y_pos - 0.12, y_pos + 0.12, z_base, z_base + 0.16, "hex")

def deck(bm, uv, x0, x1, y0, y1, top=0.0, thick=0.5, cell_top="steel"):
    add_box(bm, uv, x0, x1, y0, y1, top - thick, top - 0.14, "under")
    add_box(bm, uv, x0, x1, y0, y1, top - 0.14, top, cell_top)

def lane_strips(bm, uv, half_w, y0, y1, top=0.0, detail=True):
    add_box(bm, uv, -half_w + 0.10, -half_w + 0.28, y0, y1, top - 0.02, top + 0.012, "cyan")
    add_box(bm, uv, half_w - 0.28, half_w - 0.10, y0, y1, top - 0.02, top + 0.012, "cyan")
    if detail:
        add_box(bm, uv, -half_w + 0.50, -half_w + 0.58, y0, y1, top - 0.02, top + 0.010, "gold")
        add_box(bm, uv, half_w - 0.58, half_w - 0.50, y0, y1, top - 0.02, top + 0.010, "gold")


# ---------------- Asset registration ----------------
ASSET_INFO = []

def make_asset(name, slot_xy, build_lod0, build_lod1=None, build_col=None, materials=(mat,), meta=None):
    px, py = slot_xy
    col = bpy.data.collections.new(name)
    scene.collection.children.link(col)
    col["export_pivot"] = [float(px), float(py), 0.0]
    is_bg = "_bg_" in name

    def create_mesh_obj(obj_name, builder, is_col=False):
        bm = bmesh.new()
        uv = None if is_col else bm.loops.layers.uv.new("UVMap")
        builder(bm, uv)
        bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=1e-5)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        if not is_col and obj_name.endswith("_LOD0") and not is_bg and "smoke" not in name:
            sharp = [e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0.0) > 0.9 and e.calc_length() >= 0.6]
            sharp = [e for e in sharp if e.calc_length() >= 2.5][:24]
            if sharp and len(bm.faces) < 900:
                bmesh.ops.bevel(bm, geom=sharp, offset=0.025, offset_type='OFFSET', segments=1,
                                profile=0.5, affect='EDGES', clamp_overlap=True)
                bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        if not is_col:
            cl = bm.loops.layers.color.new("Color")
            zs = [v.co.z for v in bm.verts]
            zmin, zmax = (min(zs), max(zs)) if zs else (0.0, 1.0)
            zspan = max(zmax - zmin, 0.5)
            for f in bm.faces:
                for loop in f.loops:
                    ao = 0.80 + 0.20 * min(1.0, ((loop.vert.co.z - zmin) / zspan) * 1.4)
                    if f.normal.z < -0.3:
                        ao *= 0.86
                    loop[cl] = (ao, ao, ao, 1.0)
            # UV2 lightmap: planar per-face projection, packed without overlap
            bm.loops.layers.uv.new("UVLightmap")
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
        if not is_col:
            unwrap_lightmap(obj)
        return obj

    create_mesh_obj(f"{name}_LOD0", build_lod0)
    if build_lod1:
        create_mesh_obj(f"{name}_LOD1", build_lod1)
    if build_col:
        create_mesh_obj(f"{name}_COL", build_col, is_col=True)
    ASSET_INFO.append((name, slot_xy, meta or {}))

def unwrap_lightmap(obj):
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    me = obj.data
    me.uv_layers.active = me.uv_layers["UVLightmap"]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.02, area_weight=0.0, scale_to_bounds=False)
    bpy.ops.uv.pack_islands(margin=0.02)
    bpy.ops.object.mode_set(mode='OBJECT')
    # normalize into 0..1 if packing left islands outside (keeps non-overlap)
    uvl = me.uv_layers["UVLightmap"].data
    us = [d.uv.x for d in uvl]; vs = [d.uv.y for d in uvl]
    if us:
        lo_u, hi_u, lo_v, hi_v = min(us), max(us), min(vs), max(vs)
        span = max(hi_u - lo_u, hi_v - lo_v, 1e-6)
        if lo_u < 0 or lo_v < 0 or hi_u > 1 or hi_v > 1:
            k = 0.98 / span if span > 0.98 else 1.0
            for d in uvl:
                d.uv.x = 0.01 + (d.uv.x - lo_u) * k
                d.uv.y = 0.01 + (d.uv.y - lo_v) * k
    me.uv_layers.active = me.uv_layers["UVMap"]
    obj.select_set(False)

# ==============================================================================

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


def b_banner(bm, uv, detail=True):
    add_box(bm, uv, -1.20, -1.00, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, 1.00, 1.20, -0.15, 0.15, 0.0, 5.0, "steel_dk", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 4.75, 5.05, "gold", mat_idx=0)
    add_box(bm, uv, -1.25, 1.25, -0.18, 0.18, 0.0, 0.35, "steel", mat_idx=0)
    add_box(bm, uv, -0.92, 0.92, -0.04, 0.04, 0.55, 4.65, "steel", mat_idx=1)
    if detail:
        add_box(bm, uv, -1.05, 1.05, -0.10, 0.10, 0.45, 0.55, "gold", mat_idx=0)

make_asset("s3_boss_banner_frame", (62, -60), b_banner, lambda bm, uv: b_banner(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -1.20, 1.20, -0.18, 0.18, 0.0, 5.0), materials=(mat, mat_swap),
           meta={"id": "BANNER", "cat": "prop", "dims": "2.4 x 0.36 x 5.0 m", "pivot": "Base-centre", "budget": 1500,
                 "role": "Swappable per-girl accent banner outside the arena rim (character-neutral arena dressing)"})

make_asset("s3_exit_bridge_4x8", (70, -60), lambda bm, uv: elane(bm, uv, 4, 8, True, True),
           lambda bm, uv: elane(bm, uv, 4, 8, True, False), elane_col(4, 8),
           meta={"id": "BRIDGE", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Entry centre, extends -Y", "budget": 700,
                 "role": "Exit bridge, route 398-406, heading 90 deg (spec 4.3)"})

def b_shaft(bm, uv, detail=True):
    # 8 x 8 drop shaft: rim deck with a square opening 6 x 6 (PROPOSED opening), cyan edge, shaft walls down 32 m to Y -80
    outer = 4.0; inner = 3.0
    for (x0, x1, y0, y1) in ((-outer, outer, -outer, -inner), (-outer, outer, inner, outer), (-outer, -inner, -inner, inner), (inner, outer, -inner, inner)):
        deck(bm, uv, x0, x1, y0, y1)
    for s in (-1, 1):
        add_box(bm, uv, s * inner - 0.12, s * inner + 0.12, -inner - 0.12, inner + 0.12, 0.0, 0.03, "cyan")
        add_box(bm, uv, -inner - 0.12, inner + 0.12, s * inner - 0.12, s * inner + 0.12, 0.0, 0.03, "cyan")
    # shaft walls from -0.5 down to -32
    t = 0.4
    add_box(bm, uv, -inner - t, -inner, -inner - t, inner + t, -32.0, -0.5, "under")
    add_box(bm, uv, inner, inner + t, -inner - t, inner + t, -32.0, -0.5, "under")
    add_box(bm, uv, -inner, inner, -inner - t, -inner, -32.0, -0.5, "under")
    add_box(bm, uv, -inner, inner, inner, inner + t, -32.0, -0.5, "under")
    if detail:
        for z in (-6, -12, -18, -24, -30):
            add_box(bm, uv, -inner - 0.02, -inner + 0.02, -inner, inner, z - 0.08, z + 0.08, "steel_dk")
            add_box(bm, uv, inner - 0.02, inner + 0.02, -inner, inner, z - 0.08, z + 0.08, "steel_dk")

def b_shaft_col(bm, uv):
    outer = 4.0; inner = 3.0
    for (x0, x1, y0, y1) in ((-outer, outer, -outer, -inner), (-outer, outer, inner, outer), (-outer, -inner, -inner, inner), (inner, outer, -inner, inner)):
        add_box(bm, None, x0, x1, y0, y1, -0.5, 0.0)

make_asset("s3_drop_shaft_8x8", (80, -60), b_shaft, lambda bm, uv: b_shaft(bm, uv, False), b_shaft_col,
           meta={"id": "SHAFT", "cat": "tile", "dims": "8 x 8 m rim, 6 x 6 m opening (PROPOSED), shaft walls 32 m down", "pivot": "Top-centre of rim", "budget": 700,
                 "role": "Post-boss drop shaft, route 426-434; 32 m controlled drop Y -48 to -80 (spec 9, PROPOSED depth)"})

# ==============================================================================
# 12. SPIRE AND BACKDROPS (decorative)
# ==============================================================================
def b_spire(bm, uv, r_top, r_bot, detail=True):
    segs = 12 if detail else 8
    add_cyl(bm, uv, 0, 0, -16.0, 0.0, r_bot, r_top, segs, "under")
    add_cyl(bm, uv, 0, 0, -0.6, 0.0, r_top + 0.15, r_top + 0.15, segs, "steel_dk")
    add_cyl(bm, uv, 0, 0, -16.0, -15.4, r_bot + 0.15, r_bot + 0.15, segs, "steel_dk")
    if detail:
        for k in range(4):
            a = k * math.pi / 2
            # vertical cyan seam approximated by thin boxes on axis-aligned sides
        for (sx, sy) in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            rr = (r_top + r_bot) / 2
            add_box(bm, uv, sx * rr - 0.08 + (0 if sx else -0.0), sx * rr + 0.08, sy * rr - 0.08, sy * rr + 0.08, -15.4, -0.6, "cyan")

make_asset("s3_cr1_spire_segment_t1", (0, -70), lambda bm, uv: b_spire(bm, uv, 9.0, 8.3, True), lambda bm, uv: b_spire(bm, uv, 9.0, 8.3, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 8.3, 9.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 9.0 to 8.3 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 1 (radius 9 m, spec 3); decorative"})
make_asset("s3_cr1_spire_segment_t2", (24, -70), lambda bm, uv: b_spire(bm, uv, 7.0, 6.3, True), lambda bm, uv: b_spire(bm, uv, 7.0, 6.3, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 6.3, 7.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 7.0 to 6.3 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 2 (radius 7 m); decorative"})
make_asset("s3_cr1_spire_segment_t3", (44, -70), lambda bm, uv: b_spire(bm, uv, 5.0, 4.0, True), lambda bm, uv: b_spire(bm, uv, 5.0, 4.0, False),
           lambda bm, uv: add_cyl(bm, None, 0, 0, -16.0, 0.0, 4.0, 5.0, 12),
           meta={"id": "CR1", "cat": "prop", "dims": "16 m tall, radius 5.0 to 4.0 m", "pivot": "Top-centre", "budget": 1500,
                 "role": "Inverted spire shaft segment, tier 3 to the tip (radius 5 m); decorative"})

def b_bg_underside(bm, uv):
    # underside of the megastructure the spire hangs from: slab above the anchor
    add_cyl(bm, uv, 0, 0, 0.0, 3.0, 40.0, 38.0, 16, "under")
    add_cyl(bm, uv, 0, 0, -0.4, 0.0, 40.0, 40.0, 16, "steel_dk")

make_asset("s3_bg_underside_slab", (64, -70), b_bg_underside, None, None,
           meta={"id": "BG1", "cat": "backdrop", "dims": "radius 40 m, 3 m thick", "pivot": "Bottom-centre", "budget": 400,
                 "role": "Megastructure underside slab above the Crown Anchor (backdrop)"})

def b_bg_fins(bm, uv):
    for k in range(6):
        a = k * math.pi / 3
        c, s = math.cos(a), math.sin(a)
        r0, r1 = 12.0, 30.0
        w = 0.6
        pts = [(r0 * c - w * s, r0 * s + w * c), (r1 * c - w * s, r1 * s + w * c), (r1 * c + w * s, r1 * s - w * c), (r0 * c + w * s, r0 * s - w * c)]
        add_poly_slab(bm, uv, pts, -10.0, 0.0, "under")

make_asset("s3_bg_support_fins", (80, -70), b_bg_fins, None, None,
           meta={"id": "BG2", "cat": "backdrop", "dims": "radius 30 m, 10 m tall", "pivot": "Top-centre", "budget": 400,
                 "role": "Radial support fins under the underside slab (backdrop, PROPOSED)"})

(SRC / "kit_meta.json").write_text(json.dumps(
    [{"name": n, "slot": list(s), **m} for (n, s, m) in ASSET_INFO], indent=2))
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
print(f"Built {len(ASSET_INFO)} modular kit pieces -> {BLEND_OUT}")
