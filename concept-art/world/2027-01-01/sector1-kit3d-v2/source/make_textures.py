#!/usr/bin/env python3
"""Generate 1024x768 4x3 PBR trim/atlas textures (v2: adds a gold filigree trim-sheet row) for the Sector 1 Skybridge modular kit."""
import math
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent / "textures"
OUT.mkdir(parents=True, exist_ok=True)

W, H = 1024, 768
CW, CH = 256, 256  # 4 cols x 2 rows

albedo = Image.new("RGB", (W, H), (200, 203, 208))
metallic = Image.new("L", (W, H), 0)
roughness = Image.new("L", (W, H), 128)
emission = Image.new("RGB", (W, H), (0, 0, 0))

da = ImageDraw.Draw(albedo)
dm = ImageDraw.Draw(metallic)
dr = ImageDraw.Draw(roughness)
de = ImageDraw.Draw(emission)

def cell(col, row):
    # row 0 = top in PIL (V 0.5..1.0 in Blender), row 1 = bottom in PIL (V 0.0..0.5)
    return col * CW, row * CH, (col + 1) * CW, (row + 1) * CH

# 0,0: Brushed stainless steel lit (#C8CBD0)
x0, y0, x1, y1 = cell(0, 0)
da.rectangle((x0, y0, x1, y1), fill=(200, 203, 208))
dm.rectangle((x0, y0, x1, y1), fill=218)
dr.rectangle((x0, y0, x1, y1), fill=78)
for y in range(y0, y1):
    delta = int(6 * math.sin(y * 1.7) + 4 * math.sin(y * 0.43))
    c = tuple(max(0, min(255, v + delta)) for v in (200, 203, 208))
    da.line((x0, y, x1, y), fill=c)
    dr.line((x0, y, x1, y), fill=max(50, min(115, 78 - delta * 2)))
# Panel seam lines
for s in (4, 128, 252):
    da.line((x0, y0 + s, x1, y0 + s), fill=(130, 134, 140), width=2)
    da.line((x0 + s, y0, x0 + s, y1), fill=(130, 134, 140), width=2)

# 1,0: Brushed stainless steel shadow (#7C8086)
x0, y0, x1, y1 = cell(1, 0)
da.rectangle((x0, y0, x1, y1), fill=(124, 128, 134))
dm.rectangle((x0, y0, x1, y1), fill=205)
dr.rectangle((x0, y0, x1, y1), fill=108)
for y in range(y0, y1):
    delta = int(5 * math.sin(y * 1.3) + 3 * math.cos(y * 0.5))
    c = tuple(max(0, min(255, v + delta)) for v in (124, 128, 134))
    da.line((x0, y, x1, y), fill=c)
for s in (0, 64, 128, 192):
    da.line((x0, y0 + s, x1, y0 + s), fill=(88, 92, 98), width=2)
    da.line((x0 + s, y0, x0 + s, y1), fill=(88, 92, 98), width=2)

# 2,0: Black hex heat tiles (#232429)
x0, y0, x1, y1 = cell(2, 0)
da.rectangle((x0, y0, x1, y1), fill=(35, 36, 41))
dm.rectangle((x0, y0, x1, y1), fill=90)
dr.rectangle((x0, y0, x1, y1), fill=115)
rad = 20
dx = rad * 1.5
dy = rad * math.sqrt(3)
for gy in range(-1, int(CH / dy) + 3):
    for gx in range(-1, int(CW / dx) + 3):
        cx = x0 + gx * dx
        cy = y0 + gy * dy + (dy / 2 if gx % 2 else 0)
        pts = [(cx + (rad - 1.8) * math.cos(math.radians(60 * k)),
                cy + (rad - 1.8) * math.sin(math.radians(60 * k))) for k in range(6)]
        if x0 - rad <= cx <= x1 + rad and y0 - rad <= cy <= y1 + rad:
            # Clip implicitly by drawing inside cell via temp or direct (neighbouring cells drawn after)
            da.polygon(pts, fill=(44, 46, 53), outline=(22, 23, 27))
            dr.polygon(pts, fill=102, outline=165)

# 3,0: Industrial underside (#3A3532)
x0, y0, x1, y1 = cell(3, 0)
da.rectangle((x0, y0, x1, y1), fill=(58, 53, 50))
dm.rectangle((x0, y0, x1, y1), fill=140)
dr.rectangle((x0, y0, x1, y1), fill=168)
for s in range(0, 256, 32):
    da.line((x0, y0 + s, x1, y0 + s), fill=(42, 38, 36), width=2)
    da.line((x0 + s, y0, x0 + s, y1), fill=(42, 38, 36), width=2)
for ry in range(16, 256, 32):
    for rx in range(16, 256, 32):
        da.ellipse((x0 + rx - 3, y0 + ry - 3, x0 + rx + 3, y0 + ry + 3), fill=(76, 70, 66))

# 0,1: Gold filigree trim (#C9A45C)
x0, y0, x1, y1 = cell(0, 1)
da.rectangle((x0, y0, x1, y1), fill=(201, 164, 92))
dm.rectangle((x0, y0, x1, y1), fill=235)
dr.rectangle((x0, y0, x1, y1), fill=62)
# Geometric filigree bands
for b in (12, 32, 224, 244):
    da.line((x0, y0 + b, x1, y0 + b), fill=(154, 120, 58), width=3)
    da.line((x0, y0 + b + 3, x1, y0 + b + 3), fill=(228, 198, 130), width=2)
for gx in range(16, 256, 32):
    pts = [(x0 + gx, y0 + 64), (x0 + gx + 12, y0 + 128), (x0 + gx, y0 + 192), (x0 + gx - 12, y0 + 128)]
    da.polygon(pts, fill=(224, 192, 122), outline=(145, 112, 52))
    dr.polygon(pts, fill=48, outline=95)

# 1,1: Cyan emissive lane strip (#3CDFE7 / #62F9FA)
x0, y0, x1, y1 = cell(1, 1)
da.rectangle((x0, y0, x1, y1), fill=(60, 223, 231))
dm.rectangle((x0, y0, x1, y1), fill=0)
dr.rectangle((x0, y0, x1, y1), fill=50)
de.rectangle((x0, y0, x1, y1), fill=(60, 223, 231))
# Bright core strip
da.rectangle((x0, y0 + 72, x1, y0 + 184), fill=(98, 249, 250))
de.rectangle((x0, y0 + 72, x1, y0 + 184), fill=(98, 249, 250))

# 2,1: Purple interactable (#8E5BD8) — ONLY for CP pads, printer interactable, boss gate seal
x0, y0, x1, y1 = cell(2, 1)
da.rectangle((x0, y0, x1, y1), fill=(142, 91, 216))
dm.rectangle((x0, y0, x1, y1), fill=0)
dr.rectangle((x0, y0, x1, y1), fill=55)
de.rectangle((x0, y0, x1, y1), fill=(142, 91, 216))
for s in range(16, 256, 32):
    da.line((x0, y0 + s, x1, y0 + s), fill=(185, 145, 242), width=2)
    de.line((x0, y0 + s, x1, y0 + s), fill=(185, 145, 242), width=2)

# 3,1: Warm backdrop silhouette (#5A332A)
x0, y0, x1, y1 = cell(3, 1)
da.rectangle((x0, y0, x1, y1), fill=(90, 51, 42))
dm.rectangle((x0, y0, x1, y1), fill=15)
dr.rectangle((x0, y0, x1, y1), fill=235)
for y in range(y0, y1):
    t = (y - y0) / CH
    c = (int(78 + 38 * t), int(44 + 24 * t), int(36 + 18 * t))
    da.line((x0, y, x1, y), fill=c)

# Re-clip cell (2,0) borders cleanly so hexes never bleed into (1,0) or (3,0) or (2,1)
# (Already overwritten by cells 3,0 and 2,1; restore 1,0 right edge just in case)
da.line((511, 0, 511, 255), fill=(124, 128, 134), width=2)

# PAINTED_EDGE_HIGHLIGHT (Trick #20) & subtle floor panel crack seams (Trick #17)
# Kept neutral/cool and low saturation so nothing competes with white/red telegraphs or magenta/purple cues.
_da = ImageDraw.Draw(albedo)
_da.rectangle([3, 3, 252, 252], outline=(224, 230, 236), width=3)
_da.rectangle([8, 8, 247, 247], outline=(168, 174, 182), width=1)
_da.rectangle([259, 3, 508, 252], outline=(162, 170, 180), width=3)
_da.line([(532, 42), (576, 86), (602, 74), (648, 128)], fill=(18, 20, 26), width=2)
_da.line([(533, 43), (577, 87), (603, 75), (649, 129)], fill=(62, 68, 76), width=1)
_da.line([(690, 165), (722, 198), (748, 190)], fill=(18, 20, 26), width=2)
_da.rectangle([514, 2, 765, 253], outline=(58, 64, 74), width=2)

# ---- v2 row 2 (PIL y 512..768; Blender V 0.0..0.333): gold filigree trim sheet ----
# Four horizontal trim bands, each 64 px tall, tileable along U (motifs repeat every 64 px).
# Band 0 (top of row): double rail + diamond chain. Band 1: stepped meander.
# Band 2: rivet/boss line between fine rails. Band 3: fine seam line with corner ticks.
FY = 512
def band(i):
    return FY + i * 64

for img, fill in ((albedo, (150, 120, 66)), (metallic, 225), (roughness, 70)):
    ImageDraw.Draw(img).rectangle((0, FY, W, H), fill=fill)

GOLD = (201, 164, 92)
GOLD_HI = (232, 202, 136)
GOLD_DK = (132, 100, 46)
DARKSEAM = (74, 58, 32)

# Band 0: double rail + diamond chain
b = band(0)
da.rectangle((0, b, W, b + 64), fill=(120, 92, 44))
da.rectangle((0, b + 4, W, b + 9), fill=GOLD_HI)
da.rectangle((0, b + 55, W, b + 60), fill=GOLD_HI)
da.rectangle((0, b + 10, W, b + 12), fill=DARKSEAM)
da.rectangle((0, b + 52, W, b + 54), fill=DARKSEAM)
for gx in range(0, W + 64, 64):
    da.polygon([(gx, b + 32), (gx + 22, b + 16), (gx + 44, b + 32), (gx + 22, b + 48)], fill=GOLD, outline=GOLD_DK)
    da.polygon([(gx + 22, b + 26), (gx + 30, b + 32), (gx + 22, b + 38), (gx + 14, b + 32)], fill=GOLD_HI)
    da.line((gx + 44, b + 32, gx + 64, b + 32), fill=GOLD, width=3)

# Band 1: stepped meander
b = band(1)
da.rectangle((0, b, W, b + 64), fill=(112, 86, 42))
da.rectangle((0, b + 2, W, b + 6), fill=GOLD)
da.rectangle((0, b + 58, W, b + 62), fill=GOLD)
for gx in range(0, W + 64, 64):
    pts = [(gx + 4, b + 48), (gx + 4, b + 16), (gx + 40, b + 16), (gx + 40, b + 40),
           (gx + 18, b + 40), (gx + 18, b + 28), (gx + 30, b + 28)]
    da.line(pts, fill=GOLD_HI, width=4)
    da.line((gx + 44, b + 16, gx + 60, b + 16), fill=GOLD, width=4)
    da.line((gx + 52, b + 16, gx + 52, b + 48), fill=GOLD, width=4)
    da.line((gx + 44, b + 48, gx + 60, b + 48), fill=GOLD, width=4)

# Band 2: rivet / boss line between fine rails
b = band(2)
da.rectangle((0, b, W, b + 64), fill=GOLD)
da.rectangle((0, b + 8, W, b + 11), fill=GOLD_DK)
da.rectangle((0, b + 53, W, b + 56), fill=GOLD_DK)
for gx in range(16, W + 32, 32):
    da.ellipse((gx - 9, b + 23, gx + 9, b + 41), fill=GOLD_DK)
    da.ellipse((gx - 6, b + 26, gx + 6, b + 38), fill=GOLD_HI)

# Band 3: fine seam line with corner ticks (panel seams)
b = band(3)
da.rectangle((0, b, W, b + 64), fill=(176, 142, 78))
da.rectangle((0, b + 28, W, b + 36), fill=GOLD_HI)
da.rectangle((0, b + 36, W, b + 39), fill=DARKSEAM)
for gx in range(0, W + 64, 64):
    da.rectangle((gx + 2, b + 14, gx + 8, b + 50), fill=GOLD_DK)

albedo.save(OUT / "s1_kit_atlas_albedo.png")
metallic.save(OUT / "s1_kit_atlas_metallic.png")
roughness.save(OUT / "s1_kit_atlas_roughness.png")
emission.save(OUT / "s1_kit_atlas_emission.png")
print("Saved 4 atlas textures (1024x768, filigree trim row) to", OUT)

