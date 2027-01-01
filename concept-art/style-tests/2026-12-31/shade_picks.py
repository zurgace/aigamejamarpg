#!/usr/bin/env python3
"""Klein shade pass: add shadows only. Re-execs through image-run.sh."""
import json, os, subprocess, sys, time
from pathlib import Path

HERE = Path(__file__).resolve().parent
WRAP = str(Path.home() / "entertainerllm/deploy/systemd/image-run.sh")
SD = str(Path.home() / "src/stable-diffusion.cpp/build/bin/sd-cli")
M = str(Path.home() / "models/image")
KLEIN = [
    "--diffusion-model", f"{M}/flux3-image-klein-Q8_0.gguf",
    "--llm", f"{M}/Qwen3VL-4B-Instruct-Q8_0.gguf",
    "--vae", f"{M}/flux2-vae.safetensors",
    "--cfg-scale", "1",
]
SHADE = (
    "Add anime cel shading to the first picture, the way the clothes in the second picture are shaded: flat, clearly darker shadow shapes of the same color with crisp "
    "edges, and a few thin, clean fold lines. {shadows} Everything else stays exactly as in the first picture: the {who}, the pose, the face, the hair, the "
    "lines, the colors and everything the {who} wears and carries. The second picture only shows the shading; its clothes do not appear. No gradients, no hatching, no "
    "scratchy lines. Plain light gray background."
)
REF = str(HERE / "refs/hero-3-clothes.png")
JOBS = [
    dict(
        name="woman-navy",
        front="front_4.png",
        who="woman",
        shadows=(
            "On the navy bodysuit: a shadow under the cream chest panel, one under each arm, and a long shadow down the inner side of each leg. "
            "On the off-white armour panels: a shadow under the tan shoulder straps, one under each upper-arm plate, and a shadow along the lower edge of each forearm plate. "
            "On the tan strap: a shadow along its lower edge where it crosses the chest. "
            "On the brown boots: a shadow under each folded cuff and a shadow along the soles."
        ),
    ),
    dict(
        name="woman-silver",
        front="front_2.png",
        who="woman",
        shadows=(
            "On the black jacket: a shadow under the high collar, one under each arm, a long shadow down its right-hand side, and a shadow under the gold waistband. "
            "On the gold trim: a thin shadow along the lower edge of each gold band. "
            "On the black shorts: a shadow under the gold hem bands and a long shadow down the inner side of each thigh. "
            "On the thigh-high boots: a long shadow down the inner side of each leg and a shadow along the soles. "
            "On the teal cuff: a shadow under the gold band."
        ),
    ),
    dict(
        name="man-vest",
        front="front_3.png",
        who="man",
        shadows=(
            "On the dark sleeveless vest: a shadow under the collar, one under each arm, a long shadow down its right-hand side, and a shadow under the hem. "
            "On the orange shirt: a shadow inside the vest opening at the chest and a small shadow at the waist. "
            "On the dark trousers: a large shadow under the vest hem and a long shadow down the inner side of each leg. "
            "On the dark boots: a shadow under each trouser cuff and a shadow along the soles."
        ),
    ),
]

if "entertainerllm-image" not in Path("/proc/self/cgroup").read_text():
    os.execv(WRAP, [WRAP, sys.executable, str(Path(__file__).resolve()), *sys.argv[1:]])

for job in JOBS:
    src = HERE / job["name"] / job["front"]
    out = HERE / job["name"] / "shade_1.png"
    prompt = SHADE.format(who=job["who"], shadows=job["shadows"])
    (HERE / job["name"] / "shade_prompt.txt").write_text(prompt + "\n")
    if out.exists():
        print(f"skip {out}", flush=True)
        continue
    if subprocess.run(["systemctl", "--user", "is-active", "-q", "entertainerllm-coder"]).returncode == 0:
        sys.exit("coder is up, stopping")
    cmd = [
        SD, *KLEIN, "--steps", "8", "-r", str(src), "-r", REF, "-p", prompt,
        "--sampling-method", "euler", "-W", "832", "-H", "1216", "-s", "1", "-o", str(out),
    ]
    log = HERE / "logs" / f"{job['name']}-shade_1.log"
    t0 = time.time()
    with open(log, "w") as f:
        rc = subprocess.run(cmd, stdout=f, stderr=subprocess.STDOUT).returncode
    rec = {"out": str(out), "seed": 1, "steps": 8, "seconds": round(time.time() - t0), "rc": rc, "prompt": prompt, "source": str(src)}
    with open(HERE / "settings.jsonl", "a") as f:
        f.write(json.dumps(rec) + "\n")
    print(f"{job['name']}/shade_1.png {rec['seconds']}s rc {rc}", flush=True)
    if rc != 0 or not out.exists():
        sys.exit(f"shade failed {job['name']}, see {log}")
print("shade done", flush=True)
