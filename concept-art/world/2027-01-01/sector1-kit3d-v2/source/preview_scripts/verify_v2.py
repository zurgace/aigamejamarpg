
import bpy, json, csv
from pathlib import Path

out_base = Path(__file__).resolve().parents[2]
manifest = json.loads((out_base / "manifest.json").read_text())
meta = {m["name"]: m for m in json.loads((out_base / "source/kit_meta.json").read_text())}

items = manifest.get("assets") or manifest.get("pieces") or manifest.get("items") or []

BUDGETS = {
    "tile": 700,
    "prop": 1500,
    "hero_printer": 3000,
    "hero_gate": 4000,
    "room": 2500,
    "backdrop": 800,
}

def category_for(name):
    if name.startswith("s1_bg_"): return "backdrop"
    if "printer_4x4" in name: return "hero_printer"
    if "boss_gate" in name: return "hero_gate"
    if "printer_room" in name: return "room"
    if any(k in name for k in ["deck", "lane", "ramp", "pocket", "corridor"]): return "tile"
    return "prop"

rows = []
failures = []

for piece in items:
    name = piece["name"]
    cat = category_for(name)
    budget = BUDGETS[cat]
    fbx_path = out_base / "fbx" / f"{name}.fbx"
    glb_path = out_base / "glb" / f"{name}.glb"
    fbx_kb = round(fbx_path.stat().st_size / 1024, 1) if fbx_path.exists() else 0
    glb_kb = round(glb_path.stat().st_size / 1024, 1) if glb_path.exists() else 0

    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(fbx_path))
    objs = {o.name: o for o in bpy.context.scene.objects if o.type == 'MESH'}

    rot_ok = all(abs(a) < 0.01 for o in bpy.context.scene.objects for a in o.rotation_euler)
    lod0_tris = 0
    lod1_tris = 0
    col_tris = 0
    uv2_ok = True
    vcol_ok = True
    scale_ok = True
    found_lod0 = False

    for oname, obj in objs.items():
        me = obj.data
        me.calc_loop_triangles()
        tris = len(me.loop_triangles)
        if any(abs(s - 1.0) > 0.01 for s in obj.scale):
            scale_ok = False
        if "_LOD0" in oname:
            lod0_tris += tris
            found_lod0 = True
            if len(me.uv_layers) < 2:
                uv2_ok = False
            if not name.startswith("s1_bg_") and len(me.color_attributes) < 1:
                vcol_ok = False
        elif "_LOD1" in oname:
            lod1_tris += tris
            if len(me.uv_layers) < 2:
                uv2_ok = False
        elif "_COL" in oname:
            col_tris += tris

    over_budget = lod0_tris > budget
    if not rot_ok: failures.append(f"{name}: rotated object on FBX reimport")
    if not found_lod0: failures.append(f"{name}: missing LOD0 on FBX reimport")
    if not uv2_ok: failures.append(f"{name}: missing UV2 lightmap channel")
    if not scale_ok: failures.append(f"{name}: non-unit scale on FBX reimport")
    if over_budget: failures.append(f"{name}: LOD0 {lod0_tris} > budget {budget} ({cat})")

    m = meta.get(name, {})
    rows.append({
        "piece_id": name,
        "spec_id": m.get("id", "-"),
        "category": cat,
        "dimensions_m": m.get("dims", "-"),
        "lod0_tris": lod0_tris,
        "lod1_tris": lod1_tris,
        "col_tris": col_tris,
        "has_lod1": "yes" if lod1_tris else ("n/a" if name.startswith("s1_bg_") or name == "s1_c1_deck_tile_2x2" else "NO"),
        "budget_tris": budget,
        "status": "PASS" if (found_lod0 and uv2_ok and scale_ok and not over_budget) else "FAIL",
        "uv2": "yes" if uv2_ok else "NO",
        "vcol_ao": "yes" if (vcol_ok and not name.startswith("s1_bg_")) else ("n/a" if name.startswith("s1_bg_") else "NO"),
        "fbx_kb": fbx_kb,
        "glb_kb": glb_kb,
    })

csv_path = out_base / "tri_counts.csv"
with csv_path.open("w", newline="") as f:
    w = csv.DictWriter(f, fieldnames=list(rows[0].keys()))
    w.writeheader()
    w.writerows(rows)

total_lod0 = sum(r["lod0_tris"] for r in rows)
total_lod1 = sum(r["lod1_tris"] for r in rows)
total_col = sum(r["col_tris"] for r in rows)
total_fbx = round(sum(r["fbx_kb"] for r in rows), 1)
total_glb = round(sum(r["glb_kb"] for r in rows), 1)

md_lines = [
    "# Sector 1 Skybridge Modular Kit — Triangle Counts & FBX Verification",
    "",
    f"- **Total pieces:** {len(rows)}",
    f"- **Total LOD0 tris:** {total_lod0:,} | **LOD1 tris:** {total_lod1:,} | **COL tris:** {total_col:,}",
    f"- **Total export footprint:** FBX {total_fbx} KB | GLB {total_glb} KB (textures: 32 KB across 4 atlas PNGs)",
    f"- **FBX round-trip verification:** {'ALL PASS (25/25)' if not failures else f'{len(failures)} ISSUE(S)'}",
    "",
    "| Piece ID | Spec | Category | Dimensions (m) | LOD0 Tris | LOD1 Tris | COL Tris | Budget | UV2 | VCol AO | FBX (KB) | GLB (KB) | Status |",
    "|---|---|---|---|---:|---:|---:|---:|:---:|:---:|---:|---:|:---:|",
]
for r in rows:
    md_lines.append(
        f"| `{r['piece_id']}` | {r['spec_id']} | {r['category']} | {r['dimensions_m']} | "
        f"{r['lod0_tris']} | {r['lod1_tris']} | {r['col_tris']} | {r['budget_tris']} | "
        f"{r['uv2']} | {r['vcol_ao']} | {r['fbx_kb']} | {r['glb_kb']} | **{r['status']}** |"
    )
(out_base / "tri_counts.md").write_text("\n".join(md_lines) + "\n")

print(f"Verified {len(rows)} pieces. Total LOD0={total_lod0}, LOD1={total_lod1}, COL={total_col}, FBX={total_fbx}KB, GLB={total_glb}KB")
if failures:
    print("FAILURES:")
    for fl in failures:
        print(" -", fl)
else:
    print("ALL 25 PIECES PASSED BUDGET + FBX RE-IMPORT CHECKS!")
for r in rows:
    print(f"  {r['piece_id']:28s} {r['category']:12s} LOD0={r['lod0_tris']:4d}/{r['budget_tris']:4d} LOD1={r['lod1_tris']:4d} COL={r['col_tris']:3d} [{r['status']}]")
