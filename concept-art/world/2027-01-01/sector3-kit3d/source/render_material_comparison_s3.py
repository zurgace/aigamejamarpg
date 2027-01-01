"""Render a three-view before/after material comparison with test telegraphs.
Run for each version, then compose the resulting images:
  blender -b --factory-startup <kit.blend> -P render_material_comparison_s3.py -- --output <dir> --tag before
  blender -b --factory-startup <kit.blend> -P render_material_comparison_s3.py -- --output <dir> --tag after
  python3 render_material_comparison_s3.py --compose <dir>
Test telegraphs exist only in these preview scenes; the .blend is never saved.
"""
import sys, math
from pathlib import Path

HERE=Path(__file__).resolve().parent
VIEWS=[
 ("01_squad_deck","Squad deck and banners"),
 ("02_boss_approach","Printer, checkpoint and boss gate"),
 ("03_arena","Astra arena"),
]

def compose(folder):
 from PIL import Image,ImageDraw,ImageFont
 def font(size,bold=False):
  names=["DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf"]
  for n in names:
   try:return ImageFont.truetype(n,size)
   except OSError:return ImageFont.load_default()
 for key,title in VIEWS:
  a=Image.open(folder/f"{key}_before.png").convert("RGB")
  b=Image.open(folder/f"{key}_after.png").convert("RGB")
  w,h=a.size
  out=Image.new("RGB",(w*2,h+86),(25,28,33))
  out.paste(a,(0,44));out.paste(b,(w,44))
  d=ImageDraw.Draw(out)
  d.line((w,0,w,h+44),fill=(25,28,33),width=3)
  d.text((16,10),f"BEFORE  |  {title}",font=font(22,True),fill=(225,225,225))
  d.text((w+16,10),f"AFTER  |  {title}",font=font(22,True),fill=(225,225,225))
  d.text((16,h+54),"Same camera and lighting. Preview-only telegraphs: white #FFFFFF and red #E0402F.",font=font(19),fill=(210,210,210))
  dest=HERE.parent/"previews"/f"15_material_before_after_{key}.png"
  out.save(dest,optimize=True)
  print(dest)

if "--compose" in sys.argv:
 compose(Path(sys.argv[sys.argv.index("--compose")+1]).resolve())
else:
 import bpy, argparse
 from mathutils import Vector
 args=sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
 ap=argparse.ArgumentParser()
 ap.add_argument("--output",required=True)
 ap.add_argument("--tag",required=True,choices=["before","after"])
 opt=ap.parse_args(args)
 out=Path(opt.output).resolve();out.mkdir(parents=True,exist_ok=True)

 # Reuse the existing preview placement, lights and camera helpers.
 existing=(HERE/"render_previews_s3.py").read_text()
 prefix=existing.split("# ---------------- route table")[0]
 exec(compile(prefix,str(HERE/"render_previews_s3.py"),"exec"))
 arena_code=existing[existing.index("def arena(C):"):existing.index("# ---------------- preview renders")]
 exec(compile(arena_code,str(HERE/"render_previews_s3.py"),"exec"))
 scene.cycles.samples=20
 scene.cycles.seed=7

 def lin(h):
  c=[int(h[i:i+2],16)/255 for i in (0,2,4)]
  return tuple(x/12.92 if x<=.04045 else ((x+.055)/1.055)**2.4 for x in c)+(1,)

 def unlit(name,h):
  m=bpy.data.materials.new(name);m.use_nodes=True
  nt=m.node_tree;nt.nodes.clear()
  e=nt.nodes.new("ShaderNodeEmission");e.inputs["Color"].default_value=lin(h)
  e.inputs["Strength"].default_value=1
  o=nt.nodes.new("ShaderNodeOutputMaterial")
  nt.links.new(e.outputs[0],o.inputs["Surface"])
  return m

 white=unlit("_preview_telegraph_white","FFFFFF")
 red=unlit("_preview_telegraph_red","E0402F")

 def mesh(verts,faces,m):
  me=bpy.data.meshes.new("_preview_telegraph")
  me.from_pydata([U(*v) for v in verts],[],faces);me.update()
  o=bpy.data.objects.new("_preview_telegraph",me);preview_col.objects.link(o)
  me.materials.append(m)
  return o

 def ring(x,z,inner,outer,y,m):
  n=96;verts=[];faces=[]
  for i in range(n):
   a=2*math.pi*i/n
   for r in (inner,outer):
    verts.append((x+r*math.cos(a),y,z+r*math.sin(a)))
  for i in range(n):
   j=(i+1)%n
   faces.append((2*i,2*i+1,2*j+1,2*j))
  mesh(verts,faces,m)

 def poly(points,y,m):
  mesh([(x,y,z) for x,z in points],[tuple(range(len(points)))],m)

 def telegraph(x,z,r,y=.06):
  ring(x,z,r*.88,r,y,white)
  ring(x,z,r*.72,r*.81,y,red)
  ring(x,z,0,r*.70,y,red)
  # White chevrons inside the red danger area.
  for dz in (-.28,.16):
   pts=[(-.36,.12),(0,-.16),(.36,.12),(.36,.30),(0,.02),(-.36,.30)]
   poly([(x+px*r,z+(dz+.30-pz)*r) for px,pz in pts],y+.01,white)

 def shot(key):
  render(out/f"{key}_{opt.tag}.png",960,640)

 clear_preview()
 place("s3_squad_deck_18x18",(0,0,0))
 place("s3_boss_banner_frame",(-6,0,2))
 place("s3_boss_banner_frame",(6,0,2))
 place("s3_cr10_exit_arch_6x6",(0,0,1.5))
 place("s3_cache_platform_4x4",(6.3,0,12))
 place("s3_b5_barricade_4x2",(-6,0,10))
 telegraph(1.0,10.0,3.6)
 telegraph(-5.0,14.0,2.2)
 camera((13,17,29),(0,1,9.0),lens=38)
 shot(VIEWS[0][0])

 clear_preview()
 place("s3_squad_deck_18x18",(0,0,0))
 place("s3_c23_boss_gate_6x6",(0,0,2))
 place("s3_printer_4x4",(-5.5,0,5),90)
 place("s3_checkpoint_pad_2x2",(-5.5,.01,13))
 place("s3_cr2_lift_4x4",(6,.51,3))
 place("s3_boss_banner_frame",(6.5,0,1))
 telegraph(1.5,11.0,3.5)
 camera((15,14,28),(0,2.5,8.5),lens=37)
 shot(VIEWS[1][0])

 clear_preview()
 arena((0,0,0))
 telegraph(-9,-6,6.0)
 telegraph(9,5,6.0)
 telegraph(-7,12,3.5)
 camera((27,39,40),(0,0,-1),lens=36)
 shot(VIEWS[2][0])
