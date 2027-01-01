#!/usr/bin/env python3
"""Draw the three style-test fronts with Anima. Re-execs through image-run.sh."""
import json, os, subprocess, sys, time
from pathlib import Path

HERE = Path(__file__).resolve().parent
WRAP = str(Path.home() / "entertainerllm/deploy/systemd/image-run.sh")
SD = str(Path.home() / "src/stable-diffusion.cpp/build/bin/sd-cli")
M = str(Path.home() / "models/image")
ANIMA = [
    "--diffusion-model", f"{M}/anima-aesthetic-v1.1.safetensors",
    "--llm", f"{M}/qwen_3_06b_base.safetensors",
    "--vae", f"{M}/qwen_image_vae.safetensors",
    "--cfg-scale", "4.5",
]
NOT = "worst quality, low quality, artist name, blurry, jpeg artifacts, chromatic aberration, text, watermark, realistic, photorealistic"
FRONT = (
    "masterpiece, best quality, safe, {sex}, solo, full body, standing, front view, looking at viewer, smile, {tags}, colonial, 18th century, "
    "simple background, grey background, 3d, anime coloring, cel shading, flat color, outline, clean lineart. A 3D game character render of {looks} in "
    "1700s colonial American clothing: {clothes}. Anime-style 3D game character: big expressive anime eyes, small simple nose and mouth, slightly large "
    "head, about {heads} heads tall, {build}. Smooth rounded shapes, flat colors with one crisp shadow tone (cel shading), clean crisp dark outlines, "
    "simple flat textures with no painterly brush strokes. Looks like a 2D anime illustration but is a 3D model. Natural, balanced colors that are "
    "neither oversaturated nor dull. Full body, standing, front view, plain light gray background."
)

# Only looks, clothes, build, and tags change. Sex changes with the person. Heads is the requested 5.75.
CARDS = {
    "woman-navy": dict(
        sex="1girl",
        tags="woman, adult, long hair, black hair, straight hair, bodysuit, navy bodysuit, armor, white armor, tan straps, brown boots, red ribbon, empty hands",
        looks="a young adult Japanese woman in her mid-20s with long straight black hair, no hat, empty hands",
        clothes="a fitted navy bodysuit with off-white armour panels, tan straps, brown boots, a small red ribbon",
        build="clear hourglass figure, narrow waist, fuller hips and chest",
        heads="5.75",
    ),
    "woman-silver": dict(
        sex="1girl",
        tags="woman, adult, short hair, silver hair, bob cut, black clothes, gold trim, high collar, thigh boots, teal accent, empty hands",
        looks="a young adult woman in her late 20s with a short silver bob, no hat, empty hands",
        clothes="a fitted black-and-gold combat outfit with a high collar and thigh-high boots, a small teal accent",
        build="clear hourglass figure, narrow waist, fuller hips and chest",
        heads="5.75",
    ),
    "man-vest": dict(
        sex="1boy",
        tags="man, adult, short hair, dark hair, sleeveless, vest, muscular, orange accent, empty hands",
        looks="a young adult man in his late 20s with short dark hair, no hat, empty hands",
        clothes="a sleeveless dark combat vest and fitted trousers, a small orange accent",
        build="jacked V-shaped build, broad shoulders and chest, narrow waist, muscular arms",
        heads="5.75",
    ),
}

if "entertainerllm-image" not in Path("/proc/self/cgroup").read_text():
    os.execv(WRAP, [WRAP, sys.executable, str(Path(__file__).resolve()), *sys.argv[1:]])

prompts = HERE / "prompts.txt"
lines = []
for name, card in CARDS.items():
    prompt = FRONT.format(**card)
    lines.append(f"## {name}\n{prompt}\n")
    (HERE / name).mkdir(exist_ok=True)
    for seed in (1, 2, 3, 4):
        out = HERE / name / f"front_{seed}.png"
        if out.exists():
            print(f"skip {out.name}", flush=True)
            continue
        if subprocess.run(["systemctl", "--user", "is-active", "-q", "entertainerllm-coder"]).returncode == 0:
            sys.exit("coder is up, stopping")
        cmd = [
            SD, *ANIMA, "--steps", "30", "-p", prompt, "-n", NOT,
            "--sampling-method", "euler", "-W", "832", "-H", "1216", "-s", str(seed), "-o", str(out),
        ]
        log = HERE / "logs" / f"{name}-front_{seed}.log"
        t0 = time.time()
        with open(log, "w") as f:
            rc = subprocess.run(cmd, stdout=f, stderr=subprocess.STDOUT).returncode
        rec = {"out": str(out), "seed": seed, "seconds": round(time.time() - t0), "rc": rc, "prompt": prompt}
        with open(HERE / "settings.jsonl", "a") as f:
            f.write(json.dumps(rec) + "\n")
        print(f"{name}/front_{seed}.png {rec['seconds']}s rc {rc}", flush=True)
        if rc != 0 or not out.exists():
            sys.exit(f"failed {name} seed {seed}, see {log}")
prompts.write_text("\n".join(lines))
print("fronts done", flush=True)
