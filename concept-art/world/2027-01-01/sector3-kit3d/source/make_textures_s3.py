#!/usr/bin/env python3
"""Generate the 1024x512 4x2 PBR atlas for the Sector 3 Crown Spire modular kit.
Same cell layout as the Sector 1 kit atlas, recoloured to the Crown Spire palette (spec section 12):
matte ivory, steel shadow, black hex panels, midnight-blue printer walls, gold filigree,
cyan routes, purple interactables, lift blue #2878D0. No red anywhere.
Run: python3 make_textures_s3.py
"""
import math, random
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent / "textures"
OUT.mkdir(parents=True, exist_ok=True)
W, H, CW, CH = 1024, 512, 256, 256
random.seed(2027)

albedo = Image.new("RGB", (W, H), (0, 0, 0))
metallic = Image.new("L", (W, H), 0)
roughness = Image.new("L", (W, H), 128)
emission = Image.new("RGB", (W, H), (0, 0, 0))
da, dm, dr, de = (ImageDraw.Draw(i) for i in (albedo, metallic, roughness, emission))

def cell(col, row):
    return col * CW, row * CH, (col + 1) * CW, (row + 1) * CH

def brushed(box, base, met, rgh, amp=5):
    x0, y0, x1, y1 = box
    da.rectangle(box, fill=base); dm.rectangle(box, fill=met); dr.rectangle(box, fill=rgh)
    for y in range(y0, y1):
        d = int(amp * math.sin(y * 1.7) + (amp - 2) * math.sin(y * 0.43))
        da.line((x0, y, x1, y), fill=tuple(max(0, min(255, v + d)) for v in base))

def seams(box, step, col, w=2):
    x0, y0, x1, y1 = box
    for s in range(0, CW, step):
        da.line((x0, y0 + s, x1, y0 + s), fill=col, width=w)
        da.line((x0 + s, y0, x0 + s, y1), fill=col, width=w)

def rivets(box, step, col):
    x0, y0, _, _ = box
    for ry in range(step // 2, CH, step):
        for rx in range(step // 2, CW, step):
            da.ellipse((x0 + rx - 3, y0 + ry - 3, x0 + rx + 3, y0 + ry + 3), fill=col)

# (0,0) matte ivory #9E9A90; maximum channel 172, roughness 224/255 (0.88), no emission
b = cell(0, 0); brushed(b, (158, 154, 144), 0, 224, amp=3); seams(b, 64, (112, 108, 100)); rivets(b, 64, (168, 164, 154))
# (1,0) charcoal shadow #23262C
b = cell(1, 0); brushed(b, (110, 114, 120), 180, 110, 4); seams(b, 64, (70, 73, 78))
# (2,0) black hex heat panels #232429
b = cell(2, 0)
da.rectangle(b, fill=(35, 36, 41)); dm.rectangle(b, fill=90); dr.rectangle(b, fill=115)
x0, y0 = b[0], b[1]
rad = 20; dx = rad * 1.5; dy = rad * math.sqrt(3)
for gy in range(-1, int(CH / dy) + 3):
    for gx in range(-1, int(CW / dx) + 3):
        cx = x0 + gx * dx; cy = y0 + gy * dy + (dy / 2 if gx % 2 else 0)
        pts = [(cx + (rad - 1.8) * math.cos(math.radians(60 * k)), cy + (rad - 1.8) * math.sin(math.radians(60 * k))) for k in range(6)]
        da.polygon(pts, fill=(44, 46, 53), outline=(22, 23, 27)); dr.polygon(pts, fill=102, outline=165)
# (3,0) industrial underside #3A3532 with soot
b = cell(3, 0)
da.rectangle(b, fill=(27, 42, 74)); dm.rectangle(b, fill=120); dr.rectangle(b, fill=140); seams(b, 64, (18, 28, 50)); rivets(b, 64, (44, 62, 100))
# (0,1) gold filigree trim #C9A45C
b = cell(0, 1); x0, y0, x1, y1 = b
da.rectangle(b, fill=(201, 164, 92)); dm.rectangle(b, fill=235); dr.rectangle(b, fill=62)
for bb in (12, 32, 224, 244):
    da.line((x0, y0 + bb, x1, y0 + bb), fill=(154, 120, 58), width=3)
    da.line((x0, y0 + bb + 3, x1, y0 + bb + 3), fill=(228, 198, 130), width=2)
for gx in range(16, 256, 32):
    pts = [(x0 + gx, y0 + 64), (x0 + gx + 12, y0 + 128), (x0 + gx, y0 + 192), (x0 + gx - 12, y0 + 128)]
    da.polygon(pts, fill=(224, 192, 122), outline=(145, 112, 52)); dr.polygon(pts, fill=48, outline=95)
# (1,1) cyan route lane #2E9FAA / #35909C with reduced emission
b = cell(1, 1); x0, y0, x1, y1 = b
da.rectangle(b, fill=(46, 159, 170)); dm.rectangle(b, fill=0); dr.rectangle(b, fill=50); de.rectangle(b, fill=(12, 76, 84))
da.rectangle((x0, y0 + 72, x1, y0 + 184), fill=(53, 144, 156)); de.rectangle((x0, y0 + 72, x1, y0 + 184), fill=(16, 88, 96))
# (2,1) purple interactable #8E5BD8 (checkpoint pad, printer console, boss gate seal only)
b = cell(2, 1); x0, y0, x1, y1 = b
da.rectangle(b, fill=(142, 91, 216)); dm.rectangle(b, fill=0); dr.rectangle(b, fill=55); de.rectangle(b, fill=(142, 91, 216))
for s in range(16, 256, 32):
    da.line((x0, y0 + s, x1, y0 + s), fill=(185, 145, 242), width=2); de.line((x0, y0 + s, x1, y0 + s), fill=(185, 145, 242), width=2)
# (3,1) lift blue #2878D0 (transfer lift, CR2 lifts)
b = cell(3, 1); x0, y0, x1, y1 = b
da.rectangle(b, fill=(40, 120, 208)); dm.rectangle(b, fill=60); dr.rectangle(b, fill=60)
de.rectangle(b, fill=(28, 84, 146))
for sx in range(0, 256, 32):
    da.line((x0 + sx, y0, x0 + sx, y1), fill=(70, 146, 226), width=2)

# Painted neutral edge highlights (Trick #20) on the steel cells, crack seams (Trick #17) on hex
da.rectangle([3, 3, 252, 252], outline=(172, 168, 158), width=3)
da.rectangle([259, 3, 508, 252], outline=(150, 154, 160), width=3)
da.line([(532, 42), (576, 86), (602, 74), (648, 128)], fill=(18, 20, 26), width=2)
da.line([(690, 165), (722, 198), (748, 190)], fill=(18, 20, 26), width=2)
# keep hex bleed off neighbours
da.line((511, 0, 511, 255), fill=(110, 114, 120), width=2)

# Dark steel, hex floor panels and midnight-blue surfaces: suppress glossy white reflections.
# Preserve their albedo colours; gold trim keeps its metallic finish.
for col, met in ((1, 24), (2, 0), (3, 24)):
    box = (col * CW, 0, (col + 1) * CW, 256)
    metallic.paste(met, box)
    roughness.paste(224, box)

for name, img in (("albedo", albedo), ("metallic", metallic), ("roughness", roughness), ("emission", emission)):
    img.save(OUT / f"s3_kit_atlas_{name}.png", optimize=True)
print("Saved 4 S3 atlas textures to", OUT)
