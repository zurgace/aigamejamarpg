#!/usr/bin/env python3
"""Procedurally build the Sector 2 Foundry modular kit in Blender 5.3.1 (headless, on the box).
Run:
  python3 make_textures_s2.py
  blender -b --factory-startup --python-exit-code 1 -P build_sector2_kit.py
Conventions follow the Sector 1 kit: 1 unit = 1 m, 2 m module, shared 1024x512 atlas,
LOD0 / LOD1 / _COL per piece, UV2 lightmap UVs, vertex-colour AO.
Blender (x, y, z) -> Unity (x, z, -y): Blender -Y = Unity +Z (forward), Blender +Z = Unity +Y (up).
Pieces whose pivot is an entry edge extend along Blender -Y (Unity +Z).
Layout authority: docs/design/sector2-greybox-spec.md (GDD v0.6.2 Sector 2 spec).
"""
import math, json
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector, Matrix

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "source"
TEX = SRC / "textures"
BLEND_OUT = SRC / "sector2_foundry_kit.blend"

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.name = "Sector2_Foundry_Kit"
scene.unit_settings.system = "METRIC"
scene.unit_settings.scale_length = 1.0
scene.unit_settings.length_unit = "METERS"

def load_img(name, colorspace="sRGB"):
    img = bpy.data.images.load(str(TEX / name), check_existing=True)
    img.colorspace_settings.name = colorspace
    img.pack()
    return img

img_alb = load_img("s2_kit_atlas_albedo.png", "sRGB")
img_met = load_img("s2_kit_atlas_metallic.png", "Non-Color")
img_rgh = load_img("s2_kit_atlas_roughness.png", "Non-Color")
img_emi = load_img("s2_kit_atlas_emission.png", "sRGB")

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

mat = atlas_material("M_S2_KitAtlas", 2.4)
# Smoke cards: same atlas, alpha-blended, unlit-ish grey. Placeholder for steam/smoke VFX.
mat_smoke = bpy.data.materials.new("M_S2_SmokeCard_Placeholder")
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

# Swappable per-girl accent: neutral default (pale steel + faint gold). Runtime swaps colour per girl.
mat_swap = bpy.data.materials.new("M_S2_GirlAccent_Swappable")
mat_swap.use_nodes = True
bsdf_s = next(n for n in mat_swap.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
bsdf_s.inputs["Base Color"].default_value = (0.72, 0.74, 0.77, 1.0)
bsdf_s.inputs["Metallic"].default_value = 0.25
bsdf_s.inputs["Roughness"].default_value = 0.45
bsdf_s.inputs["Emission Color"].default_value = (0.79, 0.64, 0.36, 1.0)
bsdf_s.inputs["Emission Strength"].default_value = 0.4

# World: Sector 2 skybox v2 gradient (upper smoke, amber horizon, blue-grey lower haze)
world = bpy.data.worlds.new("W_Sector2_Foundry")
scene.world = world
world.use_nodes = True
wn, wl = world.node_tree.nodes, world.node_tree.links
wn.clear()
w_out = wn.new("ShaderNodeOutputWorld"); w_bg = wn.new("ShaderNodeBackground")
w_tc = wn.new("ShaderNodeTexCoord"); w_sep = wn.new("ShaderNodeSeparateXYZ")
w_ramp = wn.new("ShaderNodeValToRGB"); cr = w_ramp.color_ramp
cr.elements[0].position = 0.0; cr.elements[0].color = (0.173, 0.212, 0.271, 1)   # #2C3645
e = cr.elements.new(0.45); e.color = (0.380, 0.267, 0.231, 1)                     # #61443B
e = cr.elements.new(0.6); e.color = (0.306, 0.200, 0.176, 1)                      # #4E332D
cr.elements[1].position = 1.0; cr.elements[1].color = (0.192, 0.165, 0.169, 1)    # #312A2B
wl.new(w_tc.outputs["Generated"], w_sep.inputs["Vector"])
wl.new(w_sep.outputs["Z"], w_ramp.inputs["Fac"])
wl.new(w_ramp.outputs["Color"], w_bg.inputs["Color"])
wl.new(w_bg.outputs["Background"], w_out.inputs["Surface"])

CELLS = {
    "steel": (0, 1), "steel_dk": (1, 1), "hex": (2, 1), "under": (3, 1),
    "gold": (0, 0), "cyan": (1, 0), "purple": (2, 0), "molten": (3, 0),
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
    n = max(2, int(round(span / 2.0)) + 1) if detail else 2
    for i in range(n):
        py = y0 + 0.12 + (span - 0.24) * (i / max(1, n - 1))
        add_box(bm, uv, x_pos - 0.10, x_pos + 0.10, py - 0.10, py + 0.10, z_base, z_base + 0.96, "steel_dk")
    add_box(bm, uv, x_pos - 0.12, x_pos + 0.12, y0, y1, z_base, z_base + 0.16, "hex")

def add_railing_x(bm, uv, y_pos, x0, x1, z_base=0.0, detail=True):
    add_box(bm, uv, x0, x1, y_pos - 0.08, y_pos + 0.08, z_base + 0.90, z_base + 1.00, "steel")
    if detail:
        add_box(bm, uv, x0, x1, y_pos - 0.04, y_pos + 0.04, z_base + 0.84, z_base + 0.90, "cyan")
    span = x1 - x0
    n = max(2, int(round(span / 2.0)) + 1) if detail else 2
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
            sharp = [e for e in sharp if e.calc_length() >= 1.5][:40]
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
# 1. CORRIDOR PIECES (linear FF13-style runs). Pivot: top-centre walking surface Z=0
#    unless noted. Entry-pivot pieces extend along Blender -Y (= Unity +Z).
# ==============================================================================

def b_deck_tile(bm, uv, detail=True):
    deck(bm, uv, -1, 1, -1, 1)
    add_box(bm, uv, -0.75, 0.75, -0.75, 0.75, -0.02, 0.008, "hex")
    if detail:
        add_box(bm, uv, -0.82, 0.82, -0.82, -0.76, -0.02, 0.006, "gold")
        add_box(bm, uv, -0.82, 0.82, 0.76, 0.82, -0.02, 0.006, "gold")

def col_box_2x2(bm, uv):
    add_box(bm, None, -1, 1, -1, 1, -0.5, 0)

make_asset("s2_c1_deck_tile_2x2", (0, 0), b_deck_tile, lambda bm, uv: b_deck_tile(bm, uv, False), col_box_2x2,
           meta={"id": "C1", "cat": "tile", "dims": "2 x 2 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Filler hex deck tile (Foundry re-material of S1 C1)"})

def lane(bm, uv, L, rails=True, detail=True):
    h = L / 2
    deck(bm, uv, -2, 2, -h, h)
    add_box(bm, uv, -1.35, 1.35, -h, h, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -h, h, 0.0, detail)
    if detail:
        for i in range(int(L // 2)):
            ry = -h + 1.0 + 2.0 * i
            add_box(bm, uv, -1.95, 1.95, ry - 0.14, ry + 0.14, -0.62, -0.48, "steel_dk")
    if rails:
        add_railing(bm, uv, -1.88, -h, h, 0.0, detail)
        add_railing(bm, uv, 1.88, -h, h, 0.0, detail)

def lane_col(L, rails=True):
    def f(bm, uv):
        h = L / 2
        add_box(bm, None, -2, 2, -h, h, -0.5, 0)
        if rails:
            add_box(bm, None, -2.0, -1.75, -h, h, 0, 1.0)
            add_box(bm, None, 1.75, 2.0, -h, h, 0, 1.0)
    return f

make_asset("s2_a1_corridor_railed_4x8", (8, 0), lambda bm, uv: lane(bm, uv, 8, True, True),
           lambda bm, uv: lane(bm, uv, 8, True, False), lane_col(8),
           meta={"id": "A1", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Standard hallway straight (breathers, entry lane)"})
make_asset("s2_a6_corridor_short_4x4", (16, 0), lambda bm, uv: lane(bm, uv, 4, True, True),
           lambda bm, uv: lane(bm, uv, 4, True, False), lane_col(4),
           meta={"id": "A6", "cat": "tile", "dims": "4 x 4 x 0.5 m (+1 m rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Short hallway straight / filler"})
make_asset("s2_c2_lane_open_4x8", (24, 0), lambda bm, uv: lane(bm, uv, 8, False, True),
           lambda bm, uv: lane(bm, uv, 8, False, False), lane_col(8, False),
           meta={"id": "C2", "cat": "tile", "dims": "4 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Rail-free lane; combine for wide decks"})

# 90 degree turn, same convention as S1 A2: entry (0,0) heading -Y, exit (8,-8) heading +X
def b_turn(bm, uv, detail=True):
    segs = 4 if detail else 3
    r_in, r_out, cx, cy = 6.0, 10.0, 8.0, 0.0
    for i in range(segs):
        a0 = math.pi + (math.pi / 2) * (i / segs)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / segs)
        for (ra, rb, z0, z1, cell) in [(r_in, r_out, -0.5, -0.12, "under"), (r_in, r_out, -0.12, 0, "steel"),
                                      (r_in + 0.65, r_out - 0.65, -0.02, 0.008, "hex"),
                                      (r_in + 0.12, r_in + 0.28, -0.02, 0.012, "cyan"),
                                      (r_out - 0.28, r_out - 0.12, -0.02, 0.012, "cyan")]:
            quad = [(cx + ra * math.cos(a0), cy + ra * math.sin(a0)), (cx + rb * math.cos(a0), cy + rb * math.sin(a0)),
                    (cx + rb * math.cos(a1), cy + rb * math.sin(a1)), (cx + ra * math.cos(a1), cy + ra * math.sin(a1))]
            add_poly_slab(bm, uv, quad, z0, z1, cell)
        for (ra, rb) in ((r_in, r_in + 0.18), (r_out - 0.18, r_out)):
            quad = [(cx + ra * math.cos(a0), cy + ra * math.sin(a0)), (cx + rb * math.cos(a0), cy + rb * math.sin(a0)),
                    (cx + rb * math.cos(a1), cy + rb * math.sin(a1)), (cx + ra * math.cos(a1), cy + ra * math.sin(a1))]
            add_poly_slab(bm, uv, quad, 0.0, 0.92, "steel_dk")
            if detail:
                q2 = [(cx + (ra + 0.05) * math.cos(a0), cy + (ra + 0.05) * math.sin(a0)), (cx + (rb - 0.05) * math.cos(a0), cy + (rb - 0.05) * math.sin(a0)),
                      (cx + (rb - 0.05) * math.cos(a1), cy + (rb - 0.05) * math.sin(a1)), (cx + (ra + 0.05) * math.cos(a1), cy + (ra + 0.05) * math.sin(a1))]
                add_poly_slab(bm, uv, q2, 0.92, 1.0, "gold")

def b_turn_col(bm, uv):
    for i in range(4):
        a0 = math.pi + (math.pi / 2) * (i / 4)
        a1 = math.pi + (math.pi / 2) * ((i + 1) / 4)
        outer = arc_pts(8.0, 0.0, 10.0, a0, a1, 1); inner = arc_pts(8.0, 0.0, 6.0, a0, a1, 1)
        add_poly_slab(bm, None, outer + list(reversed(inner)), -0.5, 0.0)
        for rr0, rr1 in ((6.0, 6.18), (9.82, 10.0)):
            o = arc_pts(8.0, 0.0, rr1, a0, a1, 1); n = arc_pts(8.0, 0.0, rr0, a0, a1, 1)
            add_poly_slab(bm, None, o + list(reversed(n)), 0.0, 1.0)

make_asset("s2_a2_corridor_turn90", (34, 4), b_turn, lambda bm, uv: b_turn(bm, uv, False), b_turn_col,
           meta={"id": "A2", "cat": "tile", "dims": "4 m wide, 8 m centre radius, 90 deg", "pivot": "Entry centre; exit at (+8,-8) Blender = (+8,+8) Unity", "budget": 700,
                 "role": "Optional hallway turn (v0.6.2 Sector 2 route is straight; kit completeness)"})

def b_arrival(bm, uv, detail=True):
    deck(bm, uv, -4, 4, -4, 4)
    add_box(bm, uv, -3.2, 3.2, -3.2, 3.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 4.0, -4, 4, 0.0, detail)
    add_railing(bm, uv, -3.88, -4, 4, 0, detail)
    add_railing(bm, uv, 3.88, -4, 4, 0, detail)

def b_arrival_col(bm, uv):
    add_box(bm, None, -4, 4, -4, 4, -0.5, 0)
    add_box(bm, None, -4, -3.75, -4, 4, 0, 1); add_box(bm, None, 3.75, 4, -4, 4, 0, 1)

make_asset("s2_deck_arrival_8x8", (48, 0), b_arrival, lambda bm, uv: b_arrival(bm, uv, False), b_arrival_col,
           meta={"id": "ARR", "cat": "tile", "dims": "8 x 8 x 0.5 m (+1 m side rails)", "pivot": "Top-centre", "budget": 700,
                 "role": "Entry arrival deck (CP0) and acrobatics teaching deck (CP-A1), both 8 x 8 in spec"})

def widen(bm, uv, detail=True):
    hw, L = 9.0, 8.0
    add_prism(bm, uv, [(-2, 0, -0.5), (2, 0, -0.5), (hw, -L, -0.5), (-hw, -L, -0.5)],
              [(-2, 0, 0), (2, 0, 0), (hw, -L, 0), (-hw, -L, 0)], "steel")
    add_poly_slab(bm, uv, [(-1.3, 0), (1.3, 0), (hw - 0.9, -L), (-(hw - 0.9), -L)], -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_poly_slab(bm, uv, [(s * 1.8, 0), (s * (hw - 0.2), -L), (s * (hw - 0.4), -L), (s * 1.6, 0)], -0.02, 0.012, "cyan")
        if detail:
            add_poly_slab(bm, uv, [(s * 1.45, 0), (s * (hw - 0.55), -L), (s * (hw - 0.63), -L), (s * 1.37, 0)], -0.02, 0.010, "gold")

def widen_col(bm, uv):
    add_prism(bm, None, [(-2, 0, -0.5), (2, 0, -0.5), (9, -8, -0.5), (-9, -8, -0.5)],
              [(-2, 0, 0), (2, 0, 0), (9, -8, 0), (-9, -8, 0)])

make_asset("s2_pocket_widen_4to18", (0, -12), widen, lambda bm, uv: widen(bm, uv, False), widen_col,
           meta={"id": "POCKET", "cat": "tile", "dims": "4 -> 18 m wide x 8 m long x 0.5 m", "pivot": "Narrow entry centre (0,0,0), widens along -Y", "budget": 700,
                 "role": "Hallway-to-mob-pocket flare into the 18 x 18 S1 squad deck"})

def narrow(bm, uv, detail=True):
    hw, L = 9.0, 8.0
    add_prism(bm, uv, [(-hw, 0, -0.5), (hw, 0, -0.5), (2, -L, -0.5), (-2, -L, -0.5)],
              [(-hw, 0, 0), (hw, 0, 0), (2, -L, 0), (-2, -L, 0)], "steel")
    add_poly_slab(bm, uv, [(-(hw - 0.9), 0), (hw - 0.9, 0), (1.3, -L), (-1.3, -L)], -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_poly_slab(bm, uv, [(s * (hw - 0.2), 0), (s * 1.8, -L), (s * 1.6, -L), (s * (hw - 0.4), 0)], -0.02, 0.012, "cyan")

def narrow_col(bm, uv):
    add_prism(bm, None, [(-9, 0, -0.5), (9, 0, -0.5), (2, -8, -0.5), (-2, -8, -0.5)],
              [(-9, 0, 0), (9, 0, 0), (2, -8, 0), (-2, -8, 0)])

make_asset("s2_pocket_narrow_18to4", (22, -12), narrow, lambda bm, uv: narrow(bm, uv, False), narrow_col,
           meta={"id": "POCKET_OUT", "cat": "tile", "dims": "18 -> 4 m wide x 8 m long x 0.5 m", "pivot": "Wide entry centre, narrows along -Y", "budget": 700,
                 "role": "Mob-pocket exit flare back to the 4 m hallway"})

def squad_deck(bm, uv, S, detail=True):
    h = S / 2
    deck(bm, uv, -h, h, -h, h)
    add_box(bm, uv, -h + 0.8, h - 0.8, -h + 0.8, h - 0.8, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * (h - 0.3) - 0.09, s * (h - 0.3) + 0.09, -h, h, -0.02, 0.012, "cyan")
        add_box(bm, uv, -h, h, s * (h - 0.3) - 0.09, s * (h - 0.3) + 0.09, -0.02, 0.012, "cyan")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, s * (h - 0.6) - 0.04, s * (h - 0.6) + 0.04, -h + 0.4, h - 0.4, -0.02, 0.010, "gold")
            add_box(bm, uv, -h + 0.4, h - 0.4, s * (h - 0.6) - 0.04, s * (h - 0.6) + 0.04, -0.02, 0.010, "gold")
        for i in range(1, int(S // 2)):
            p = -h + 2.0 * i
            add_box(bm, uv, p - 0.02, p + 0.02, -h + 0.8, h - 0.8, 0.008, 0.012, "steel_dk")
        for ry in (-h + 2, h - 2):
            add_box(bm, uv, -h + 0.1, h - 0.1, ry - 0.15, ry + 0.15, -0.66, -0.48, "steel_dk")

def squad_col(S):
    def f(bm, uv):
        h = S / 2
        add_box(bm, None, -h, h, -h, h, -0.5, 0)
    return f

make_asset("s2_squad_deck_18x18", (44, -16), lambda bm, uv: squad_deck(bm, uv, 18, True),
           lambda bm, uv: squad_deck(bm, uv, 18, False), squad_col(18),
           meta={"id": "S1DECK", "cat": "tile", "dims": "18 x 18 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "S1 squad deck (18 x 18, spec section 2)"})
make_asset("s2_squad_deck_20x20", (66, -16), lambda bm, uv: squad_deck(bm, uv, 20, True),
           lambda bm, uv: squad_deck(bm, uv, 20, False), squad_col(20),
           meta={"id": "S2DECK", "cat": "tile", "dims": "20 x 20 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "S2 squad deck (20 x 20, spec section 2)"})

def b_step(bm, uv, detail=True):
    add_box(bm, uv, -2, 2, -2, 2, -1.0, -0.12, "steel_dk")
    add_box(bm, uv, -2, 2, -2, 2, -0.12, 0.0, "steel")
    add_box(bm, uv, -1.6, 1.6, -1.6, 1.6, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.08, s * 1.85 + 0.08, -1.9, 1.9, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -2.02, 2.02, -2.02, 2.02, -0.30, -0.20, "gold")

make_asset("s2_step_block_4x4x1", (0, -26), b_step, lambda bm, uv: b_step(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -1.0, 0),
           meta={"id": "STEP", "cat": "tile", "dims": "4 x 4 x 1 m", "pivot": "Top-centre of the step top", "budget": 700,
                 "role": "Step / low block (1 m rise)"})

def b_ramp(bm, uv, detail=True):
    add_wedge_y(bm, uv, -1, 1, 0, -4, -0.3, 0.0, 1.0, "steel")
    if detail:
        for s in (-1, 1):
            bottom = [(s * 0.9 - 0.06, 0, 0.0), (s * 0.9 + 0.06, 0, 0.0), (s * 0.9 + 0.06, -4, 1.0), (s * 0.9 - 0.06, -4, 1.0)]
            add_prism(bm, uv, bottom, [(x, y, z + 0.012) for x, y, z in bottom], "cyan")

make_asset("s2_ramp_platform_2x4", (10, -26), b_ramp, lambda bm, uv: b_ramp(bm, uv, False),
           lambda bm, uv: add_wedge_y(bm, None, -1, 1, 0, -4, -0.3, 0.0, 1.0),
           meta={"id": "RAMP", "cat": "tile", "dims": "2 x 4 m, rise 1 m (14 deg)", "pivot": "Low-end centre; rises toward -Y", "budget": 700,
                 "role": "Ramp onto the arena side platforms (spec: 2 x 4 m, Y 0 to +1)"})

# ==============================================================================
# 2. G1 DOUBLE-JUMP GAP (spec 4.1): takeoff 4 x 12, gap 12 m, landing 4 x 8, dY = 0
# ==============================================================================

def b_takeoff(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -6, 6)
    add_box(bm, uv, -1.35, 1.35, -6, 6, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -5.4, 6, 0.0, detail)
    # clear readable take-off edge: pale lip band + cyan line across the lip
    add_box(bm, uv, -2.0, 2.0, -6.0, -5.4, -0.02, 0.02, "steel")
    add_box(bm, uv, -2.0, 2.0, -5.98, -5.80, 0.02, 0.035, "cyan")
    add_box(bm, uv, -2.0, 2.0, -6.0, -5.7, -0.9, -0.5, "steel_dk")
    add_railing(bm, uv, -1.88, -5.4, 6, 0, detail)
    add_railing(bm, uv, 1.88, -5.4, 6, 0, detail)

def b_takeoff_col(bm, uv):
    add_box(bm, None, -2, 2, -6, 6, -0.5, 0)
    add_box(bm, None, -2, -1.75, -5.4, 6, 0, 1); add_box(bm, None, 1.75, 2, -5.4, 6, 0, 1)

make_asset("s2_g1_takeoff_4x12", (20, -28), b_takeoff, lambda bm, uv: b_takeoff(bm, uv, False), b_takeoff_col,
           meta={"id": "G1T", "cat": "tile", "dims": "4 x 12 x 0.5 m (+1 m rails)", "pivot": "Top-centre; gap edge at Blender y=-6 (Unity z=+6)", "budget": 700,
                 "role": "G1 breather and take-off runway with CP-G1; clear cyan take-off lip"})

def b_landing(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -4, 4)
    add_box(bm, uv, -1.35, 1.35, -4, 3.4, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 2.0, -4, 3.4, 0.0, detail)
    add_box(bm, uv, -2.0, 2.0, 3.4, 4.0, -0.02, 0.02, "steel")
    add_box(bm, uv, -2.0, 2.0, 3.80, 3.98, 0.02, 0.035, "cyan")
    add_box(bm, uv, -2.0, 2.0, 3.98, 4.0, -0.5, -0.1, "steel")
    add_railing(bm, uv, -1.88, -4, 3.4, 0, detail)
    add_railing(bm, uv, 1.88, -4, 3.4, 0, detail)

def b_landing_col(bm, uv):
    add_box(bm, None, -2, 2, -4, 4, -0.5, 0)
    add_box(bm, None, -2, -1.75, -4, 3.4, 0, 1); add_box(bm, None, 1.75, 2, -4, 3.4, 0, 1)

make_asset("s2_g1_landing_4x8", (30, -28), b_landing, lambda bm, uv: b_landing(bm, uv, False), b_landing_col,
           meta={"id": "G1L", "cat": "tile", "dims": "4 x 8 x 0.5 m (+1 m rails)", "pivot": "Top-centre; gap edge at Blender y=+4 (Unity z=-4)", "budget": 700,
                 "role": "G1 landing, 8 m long (full landing for double jump + air dash)"})

# ==============================================================================
# 3. TUNNEL HOP (optional legacy beat; not on the v0.6.2 route) + molten surfaces
# ==============================================================================

def b_hop(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.9 - 0.1, s * 1.9 + 0.1, -2, 2, -0.02, 0.10, "steel")
        add_box(bm, uv, -2, 2, s * 1.9 - 0.1, s * 1.9 + 0.1, -0.02, 0.10, "steel")
        add_box(bm, uv, s * 1.7 - 0.06, s * 1.7 + 0.06, -1.8, 1.8, 0.008, 0.02, "cyan")
    if detail:
        add_cyl(bm, uv, 0, 0, -2.2, -0.5, 0.45, 0.6, 8, "steel_dk")

make_asset("s2_tunnel_hop_platform_4x4", (40, -30), b_hop, lambda bm, uv: b_hop(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0.10),
           meta={"id": "HOP", "cat": "tile", "dims": "4 x 4 x 0.5 m (+0.1 m lips)", "pivot": "Top-centre", "budget": 700,
                 "role": "OPTIONAL tunnel-hop platform (legacy beat; not placed by the v0.6.2 spec)"})

def b_molten(bm, uv, detail=True):
    add_box(bm, uv, -4, 4, -4, 4, -0.3, 0.0, "molten")
    if detail:
        for (x, y, s) in ((-2.2, 1.4, 0.9), (1.6, -1.8, 1.2), (2.4, 2.2, 0.6), (-1.0, -2.6, 0.7)):
            pts = [(x + s * math.cos(k * math.pi / 3 + 0.3), y + s * 0.8 * math.sin(k * math.pi / 3 + 0.3)) for k in range(6)]
            add_poly_slab(bm, uv, pts, 0.0, 0.03, "under")

make_asset("s2_fd3_molten_surface_8x8", (50, -30), b_molten, lambda bm, uv: b_molten(bm, uv, False), None,
           meta={"id": "FD3", "cat": "tile", "dims": "8 x 8 x 0.3 m", "pivot": "Top-centre of molten surface", "budget": 700,
                 "role": "Molten surface tile placed BELOW decks (spec: decorative molten at Y=-10, no damage; no collision)"})

def b_tunnel_arch(bm, uv, detail=True):
    segs = 8 if detail else 5
    R_in, R_out = 6.0, 7.0
    for i in range(segs):
        a0 = math.pi * i / segs; a1 = math.pi * (i + 1) / segs
        quad = [(R_out * math.cos(a0), R_out * math.sin(a0)), (R_out * math.cos(a1), R_out * math.sin(a1)),
                (R_in * math.cos(a1), R_in * math.sin(a1)), (R_in * math.cos(a0), R_in * math.sin(a0))]
        add_prism(bm, uv, [(x, -2.0, z) for x, z in quad], [(x, 2.0, z) for x, z in quad], "steel_dk" if i % 2 else "steel")
    for s in (-1, 1):
        x0, x1 = sorted((s * 6.0, s * 7.0))
        add_box(bm, uv, x0, x1, -2, 2, -0.5, 0.0, "steel_dk")
    if detail:
        add_box(bm, uv, -0.6, 0.6, -2.0, 2.0, 5.9, 6.0, "molten")
        for s in (-1, 1):
            add_tube_y(bm, uv, s * 6.6, 1.2, -2.0, 2.0, 0.22, 6, "steel")

make_asset("s2_tunnel_arch_12x4", (62, -30), b_tunnel_arch, lambda bm, uv: b_tunnel_arch(bm, uv, False), None,
           meta={"id": "TUN", "cat": "prop", "dims": "14 m wide x 4 m long, inner radius 6 m", "pivot": "Floor centre", "budget": 1500,
                 "role": "OPTIONAL tunnel-hop arch ring (legacy beat; decorative, no collision)"})

# ==============================================================================
# 4. GRIND RAILS (optional; Target tier, not placed by the v0.6.2 spec)
# ==============================================================================

def b_grind(bm, uv, detail=True, drop=0.0):
    n = 4 if detail else 1
    for i in range(n):
        y0 = -4 + 8 * i / n; y1 = -4 + 8 * (i + 1) / n
        z0 = 1.0 - drop * (i / n); z1 = 1.0 - drop * ((i + 1) / n)
        add_prism(bm, uv, [(-0.09, y0, z0 - 0.16), (0.09, y0, z0 - 0.16), (0.09, y1, z1 - 0.16), (-0.09, y1, z1 - 0.16)],
                  [(-0.09, y0, z0), (0.09, y0, z0), (0.09, y1, z1), (-0.09, y1, z1)], "steel")
        add_prism(bm, uv, [(-0.04, y0, z0), (0.04, y0, z0), (0.04, y1, z1), (-0.04, y1, z1)],
                  [(-0.04, y0, z0 + 0.012), (0.04, y0, z0 + 0.012), (0.04, y1, z1 + 0.012), (-0.04, y1, z1 + 0.012)], "cyan")
    for k, y in enumerate((-3.0, 3.0)):
        zt = 1.0 - drop * ((y + 4) / 8) - 0.16
        add_box(bm, uv, -0.18, 0.18, y - 0.18, y + 0.18, min(-0.2, zt - 0.3), zt, "steel_dk")

make_asset("s2_b3_grind_rail_8m", (74, -30), b_grind, lambda bm, uv: b_grind(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -0.12, 0.12, -4, 4, 0.8, 1.0),
           meta={"id": "B3", "cat": "prop", "dims": "0.36 x 8 x 1.0 m (rail top)", "pivot": "Deck level centre under rail", "budget": 1500,
                 "role": "OPTIONAL grind rail, cyan strip (Target tier; spec places no rails)"})
make_asset("s2_fd4_grind_rail_descend_8m", (78, -30), lambda bm, uv: b_grind(bm, uv, True, 2.0),
           lambda bm, uv: b_grind(bm, uv, False, 2.0), None,
           meta={"id": "FD4", "cat": "prop", "dims": "8 m long, drops 2 m, rail top 1 m at start", "pivot": "Deck level centre at start", "budget": 1500,
                 "role": "OPTIONAL descending grind rail (Target tier; spec places no rails)"})

def b_rail_landing(bm, uv, detail=True):
    deck(bm, uv, -4, 4, -4, 4)
    add_box(bm, uv, -3.2, 3.2, -3.2, 3.2, -0.02, 0.008, "hex")
    add_box(bm, uv, -0.6, 0.6, -3.6, 3.6, -0.02, 0.012, "cyan")
    if detail:
        for s in (-1, 1):
            add_box(bm, uv, -3.6, 3.6, s * 3.6 - 0.04, s * 3.6 + 0.04, -0.02, 0.010, "gold")

make_asset("s2_fd5_rail_landing_8x8", (88, -30), b_rail_landing, lambda bm, uv: b_rail_landing(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -4, 4, -4, 4, -0.5, 0),
           meta={"id": "FD5", "cat": "tile", "dims": "8 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "OPTIONAL rail transfer landing (Target tier)"})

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

# ==============================================================================
# 7. POST-BOSS ACROBATICS TEACHING ROUTE (spec section 6) and optional cache (4.3)
# ==============================================================================

def b_divider(bm, uv, detail=True):
    # half-width divider: 2 m wide (X 0..2), 0.5 m thick (Y), from -6 to +12 = 18 m tall
    add_box(bm, uv, 0.0, 2.0, -0.25, 0.25, -6.0, 12.0, "steel_dk")
    add_box(bm, uv, 0.0, 2.0, -0.28, 0.28, -6.0, -5.4, "steel")
    add_box(bm, uv, 0.0, 2.0, -0.28, 0.28, 11.4, 12.0, "steel")
    if detail:
        add_box(bm, uv, 0.1, 1.9, -0.29, -0.25, 0.6, 0.8, "gold")
        add_box(bm, uv, 0.1, 1.9, 0.25, 0.29, 0.6, 0.8, "gold")
        add_box(bm, uv, 0.2, 1.8, -0.28, -0.25, -4.0, 10.0, "hex")

make_asset("s2_g2_divider_2m", (60, -70), b_divider, lambda bm, uv: b_divider(bm, uv, False),
           lambda bm, uv: add_box(bm, None, 0.0, 2.0, -0.25, 0.25, -6.0, 12.0),
           meta={"id": "DIV", "cat": "prop", "dims": "2 x 0.5 m, Y -6 to +12", "pivot": "Route centre line at deck level; blocks X 0..+2", "budget": 1500,
                 "role": "G2 divider (2 per gap: d=+2 right half, d=+10 left half mirrored)"})

def b_g2_landing(bm, uv, detail=True):
    deck(bm, uv, -3, 3, -4, 4)
    add_box(bm, uv, -2.2, 2.2, -3.2, 3.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 3.0, -4, 3.4, 0.0, detail)
    add_box(bm, uv, -3.0, 3.0, 3.4, 4.0, -0.02, 0.02, "steel")
    add_box(bm, uv, -3.0, 3.0, 3.80, 3.98, 0.02, 0.035, "cyan")

make_asset("s2_g2_landing_6x8", (66, -70), b_g2_landing, lambda bm, uv: b_g2_landing(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -4, 4, -0.5, 0),
           meta={"id": "G2L", "cat": "tile", "dims": "6 x 8 x 0.5 m", "pivot": "Top-centre; gap edge at Blender y=+4", "budget": 700,
                 "role": "G2 landing with CP-A2"})

def b_g3_edge(bm, uv, detail=True):
    # cliff-dive lip: 6 x 2 m deck at Y 0, dive edge at -Y end; pivot top-centre
    deck(bm, uv, -3, 3, -1, 1)
    add_box(bm, uv, -3.0, 3.0, -1.0, -0.4, -0.02, 0.02, "steel")
    add_box(bm, uv, -3.0, 3.0, -0.98, -0.80, 0.02, 0.035, "cyan")
    if detail:
        for x in (-2.0, 0.0, 2.0):
            add_poly_slab(bm, uv, [(x - 0.4, -0.7), (x + 0.4, -0.7), (x, -0.2)], 0.02, 0.03, "steel")

make_asset("s2_g3_dive_edge_6x2", (76, -70), b_g3_edge, lambda bm, uv: b_g3_edge(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -1, 1, -0.5, 0),
           meta={"id": "G3E", "cat": "tile", "dims": "6 x 2 x 0.5 m", "pivot": "Top-centre; dive edge at Blender y=-1", "budget": 700,
                 "role": "Marked cliff-dive edge lip for G3 (walk off to dive)"})

def b_hard_floor(bm, uv, detail=True):
    # G3 lower hard-landing floor 6 x 8, placed at Y -8
    deck(bm, uv, -3, 3, -4, 4)
    add_box(bm, uv, -2.4, 2.4, -3.4, 3.4, -0.02, 0.008, "hex")
    if detail:
        for i in range(4):
            y = -3 + 2 * i
            add_box(bm, uv, -2.8, 2.8, y - 0.03, y + 0.03, 0.008, 0.012, "steel_dk")
        for s in (-1, 1):
            add_box(bm, uv, s * 2.8 - 0.06, s * 2.8 + 0.06, -3.8, 3.8, -0.02, 0.012, "gold")

make_asset("s2_g3_hard_floor_6x8", (84, -70), b_hard_floor, lambda bm, uv: b_hard_floor(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -4, 4, -0.5, 0),
           meta={"id": "G3F", "cat": "tile", "dims": "6 x 8 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "G3 marked hard-landing floor, placed 8 m below the dive edge"})

def b_exit_deck(bm, uv, detail=True):
    deck(bm, uv, -3, 3, -3, 3)
    add_box(bm, uv, -2.2, 2.2, -2.2, 2.2, -0.02, 0.008, "hex")
    lane_strips(bm, uv, 3.0, -3, 3, 0.0, detail)
    add_railing_x(bm, uv, 2.88, -3, 3, 0, detail)

make_asset("s2_exit_deck_6x6", (92, -70), b_exit_deck, lambda bm, uv: b_exit_deck(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -3, 3, -3, 3, -0.5, 0),
           meta={"id": "EXIT", "cat": "tile", "dims": "6 x 6 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Lower exit deck (CP4) before the Sector 3 portal"})

def b_portal(bm, uv, detail=True):
    # 4 x 4 m doorway frame in the end wall; portal surface uses moving-platform blue? Keep neutral frame; portal VFX is runtime.
    for s in (-1, 1):
        x0, x1 = sorted((s * 2.0, s * 2.6))
        add_box(bm, uv, x0, x1, -0.4, 0.4, 0.0, 4.6, "steel")
    add_box(bm, uv, -2.6, 2.6, -0.4, 0.4, 4.0, 4.6, "steel")
    if detail:
        add_box(bm, uv, -2.7, 2.7, -0.45, 0.45, 4.6, 4.8, "gold")
        for s in (-1, 1):
            x0, x1 = sorted((s * 2.0, s * 2.1))
            add_box(bm, uv, x0, x1, -0.42, 0.42, 0.0, 4.0, "cyan")

make_asset("s2_exit_portal_frame_4x4", (100, -70), b_portal, lambda bm, uv: b_portal(bm, uv, False),
           lambda bm, uv: [add_box(bm, None, -2.6, -2.0, -0.4, 0.4, 0, 4.6), add_box(bm, None, 2.0, 2.6, -0.4, 0.4, 0, 4.6), add_box(bm, None, -2.6, 2.6, -0.4, 0.4, 4.0, 4.6)],
           meta={"id": "PORTAL", "cat": "prop", "dims": "5.2 x 0.8 x 4.8 m frame, 4 x 4 m opening", "pivot": "Doorway bottom-centre", "budget": 1500,
                 "role": "Sector 3 portal frame at the end wall (portal surface is a runtime blue #2878D0 VFX, not modelled)"})

def b_cache_platform(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    for s in (-1, 1):
        add_box(bm, uv, s * 1.85 - 0.08, s * 1.85 + 0.08, -1.9, 1.9, -0.02, 0.012, "cyan")
    if detail:
        add_box(bm, uv, -0.6, 0.6, -0.6, 0.6, 0.0, 0.12, "gold")

make_asset("s2_cache_platform_4x4", (108, -70), b_cache_platform, lambda bm, uv: b_cache_platform(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.5, 0),
           meta={"id": "O1", "cat": "tile", "dims": "4 x 4 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "O1 staging platform (Y 0) and cache platform (Y +5), spec 4.3"})

def b_preview_ledge(bm, uv, detail=True):
    deck(bm, uv, -2, 2, -2, 2, thick=0.6)
    add_box(bm, uv, -1.5, 1.5, -1.5, 1.5, -0.02, 0.008, "hex")
    if detail:
        add_box(bm, uv, -2.02, 2.02, -2.02, 2.02, -0.45, -0.35, "gold")
        add_box(bm, uv, -1.0, 1.0, 1.7, 1.9, -0.02, 0.012, "cyan")

make_asset("s2_preview_ledge_4x4", (116, -70), b_preview_ledge, lambda bm, uv: b_preview_ledge(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2, 2, -2, 2, -0.6, 0),
           meta={"id": "P1", "cat": "tile", "dims": "4 x 4 x 0.6 m", "pivot": "Top-centre", "budget": 700,
                 "role": "Unreachable wall-run preview ledges P1/P2 at Y +8 (spec 4.2), with a wall panel between"})

# ==============================================================================
# 8. BACKDROPS (cheap silhouettes, no collision)
# ==============================================================================

def b_bg_stack(bm, uv):
    add_cyl(bm, uv, 0, 0, 0, 6, 5.0, 4.4, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 6, 18, 4.4, 3.2, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 18, 24, 3.2, 2.6, 8, "steel_dk")
    add_cyl(bm, uv, 0, 0, 24, 25, 2.9, 2.9, 8, "under")
    add_box(bm, uv, -1.6, 1.6, -5.1, -4.6, 1.0, 4.2, "molten")
    add_cyl(bm, uv, 0, 0, 11.5, 12.1, 4.0, 4.0, 8, "under")

make_asset("s2_bg_foundry_stack_24m", (0, -90), b_bg_stack, None, None,
           meta={"id": "BG1", "cat": "backdrop", "dims": "10 m base, 25 m tall", "pivot": "Base-centre", "budget": 400,
                 "role": "Foundry stack silhouette with amber furnace mouth (FD1 reduced)"})

def b_bg_cluster(bm, uv):
    for (x, y, h, r) in ((0, 0, 30, 5), (12, 4, 22, 4), (-11, 6, 26, 4.5), (5, -10, 18, 3.5), (-6, -9, 20, 3.5)):
        add_cyl(bm, uv, x, y, 0, h * 0.3, r, r * 0.85, 6, "steel_dk")
        add_cyl(bm, uv, x, y, h * 0.3, h, r * 0.85, r * 0.55, 6, "steel_dk")
        add_box(bm, uv, x - 1.2, x + 1.2, y - r - 0.3, y - r + 0.1, 1.0, 3.6, "molten")
    add_box(bm, uv, -18, 18, -12, 10, -3.0, 0.0, "under")

make_asset("s2_bg_stack_cluster", (30, -90), b_bg_cluster, None, None,
           meta={"id": "BG2", "cat": "backdrop", "dims": "~36 x 22 x 30 m", "pivot": "Base-centre", "budget": 400,
                 "role": "Grouped foundry stacks silhouette (SK2)"})

def b_smoke(bm, uv):
    # crossed vertical cards, placeholder for steam/smoke plumes
    for k in range(3):
        a = k * math.pi / 3
        c, s = math.cos(a), math.sin(a)
        w = 5.0
        x0, y0 = -w * c + k * 1.5, -w * s
        x1, y1 = w * c + k * 1.5, w * s
        add_quad_card(bm, uv, [(x0, y0, 0), (x1, y1, 0), (x1 * 1.0 + 1.0, y1, 22), (x0 + 1.0, y0, 22)], "steel_dk", mat_idx=0)

make_asset("s2_bg_smoke_cards", (60, -90), b_smoke, None, None, materials=(mat_smoke,),
           meta={"id": "BG3", "cat": "backdrop", "dims": "~12 x 10 x 22 m cards", "pivot": "Base-centre", "budget": 400,
                 "role": "Placeholder smoke/steam cards (alpha material, no collision)"})

def b_bg_fragments(bm, uv):
    for (x, y, z, sx, sy, sz) in ((0, 0, 0, 14, 10, 6), (18, 6, -4, 9, 7, 5), (-16, 4, -6, 11, 8, 4), (6, -12, -9, 8, 6, 4)):
        add_box(bm, uv, x - sx / 2, x + sx / 2, y - sy / 2, y + sy / 2, z - sz, z, "under")
        add_box(bm, uv, x - sx / 2 + 1, x + sx / 2 - 1, y - sy / 2 + 1, y + sy / 2 - 1, z, z + 1.5, "steel_dk")

make_asset("s2_bg_lower_fragments", (80, -90), b_bg_fragments, None, None,
           meta={"id": "BG4", "cat": "backdrop", "dims": "~45 x 30 x 12 m", "pivot": "Cluster top-centre", "budget": 400,
                 "role": "Floating lower fragments below the foundry level (SK2)"})


# ==============================================================================
# 9. G2 WALL-RUN WALLS (spec section 6), S3 deck (Target only), B5 barricade
# ==============================================================================

def g2_wall(bm, uv, d0, d1, detail=True):
    # marked wall-run wall along route d, from Y -2 to +8 (10 m tall), 0.5 m thick; pivot at d0, inner face at local x=0, wall extends +X
    L = d1 - d0
    add_box(bm, uv, 0.0, 0.5, -L, 0.0, -2.0, 8.0, "hex")
    add_box(bm, uv, -0.03, 0.53, -L, 0.0, -2.0, -1.6, "steel")
    add_box(bm, uv, -0.03, 0.53, -L, 0.0, 7.6, 8.0, "steel")
    for cz in (1.0, 3.0, 5.0):
        add_box(bm, uv, -0.04, 0.54, -(L - 0.3), -0.3, cz - 0.12, cz + 0.12, "cyan")
    if detail:
        add_box(bm, uv, -0.05, 0.55, -(L - 0.3), -0.3, -1.6, -1.48, "gold")
        n = int(L // 4)
        for i in range(1, n + 1):
            d = 4.0 * i
            if d < L - 0.5:
                add_box(bm, uv, -0.02, 0.52, -d - 0.08, -d + 0.08, -1.6, 7.6, "steel_dk")

def g2_wall_col(d0, d1):
    def f(bm, uv):
        add_box(bm, None, 0.0, 0.5, -(d1 - d0), 0.0, -2.0, 8.0)
    return f

make_asset("s2_g2_wall_left_12x10", (0, -110), lambda bm, uv: g2_wall(bm, uv, -2, 10, True),
           lambda bm, uv: g2_wall(bm, uv, -2, 10, False), g2_wall_col(-2, 10),
           meta={"id": "G2L_WALL", "cat": "prop", "dims": "12 m long x 10 m tall (Y -2 to +8) x 0.5 m", "pivot": "Inner face at x=0, start d=-2; extends -Y (Unity +Z) and +X", "budget": 1500,
                 "role": "G2 left marked wall, inner face X -2, d -2 to 10 (spec section 6)"})
make_asset("s2_g2_wall_right_14x10", (6, -110), lambda bm, uv: g2_wall(bm, uv, 6, 20, True),
           lambda bm, uv: g2_wall(bm, uv, 6, 20, False), g2_wall_col(6, 20),
           meta={"id": "G2R_WALL", "cat": "prop", "dims": "14 m long x 10 m tall (Y -2 to +8) x 0.5 m", "pivot": "Inner face at x=0, start d=+6; extends -Y; mirror in X for the right side", "budget": 1500,
                 "role": "G2 right marked wall, inner face X +2, d +6 to 20 (spec section 6)"})

make_asset("s2_squad_deck_22x22", (16, -110), lambda bm, uv: squad_deck(bm, uv, 22, True),
           lambda bm, uv: squad_deck(bm, uv, 22, False), squad_col(22),
           meta={"id": "S3DECK", "cat": "tile", "dims": "22 x 22 x 0.5 m", "pivot": "Top-centre", "budget": 700,
                 "role": "S3 squad deck (22 x 22), Target only (spec section 2)"})

def b_b5(bm, uv, detail=True):
    add_box(bm, uv, -2.0, 2.0, -0.5, 0.5, 0.0, 2.0, "steel_dk")
    add_box(bm, uv, -2.0, 2.0, -0.53, 0.53, 1.8, 2.0, "steel")
    add_box(bm, uv, -1.7, 1.7, -0.52, -0.5, 0.3, 1.6, "hex")
    add_box(bm, uv, -1.7, 1.7, 0.5, 0.52, 0.3, 1.6, "hex")
    if detail:
        add_box(bm, uv, -1.9, 1.9, -0.54, 0.54, 1.0, 1.08, "gold")

make_asset("s2_b5_barrier_tall_4x2", (30, -110), b_b5, lambda bm, uv: b_b5(bm, uv, False),
           lambda bm, uv: add_box(bm, None, -2.0, 2.0, -0.5, 0.5, 0.0, 2.0),
           meta={"id": "B5", "cat": "prop", "dims": "4 x 1 x 2 m", "pivot": "Base-centre", "budget": 1500,
                 "role": "Squad barricade, two per squad deck at (+/-6, -4) (spec section 3); Foundry re-material of S1 B5"})

(SRC / "kit_meta.json").write_text(json.dumps(
    [{"name": n, "slot": list(s), **m} for (n, s, m) in ASSET_INFO], indent=2))
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
print(f"Built {len(ASSET_INFO)} modular kit pieces -> {BLEND_OUT}")
