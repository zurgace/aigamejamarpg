#!/usr/bin/env python3
"""Summarize valid-start Sector 4 corner escapes and test a widened candidate barrier."""
import contextlib, io, runpy
import run_s3_crown_spire_rr30 as r

print("\nRe-review 30 follow-up: Sector 4 outer-corner escapes")
with contextlib.redirect_stdout(io.StringIO()):
    edge = runpy.run_path("docs/qa/sim/rr30_check_edge.py")

original = r.sector4_deck
def widened(w, length):
    solids, floors = original(w, length)
    for b in solids:
        if b.name == "exit span":
            b.x0 = -w / 2 - 12
            b.x1 = w / 2 + 12
    return solids, floors

for n, w, length in [(1,20,20),(2,22,22),(3,22,22)]:
    out = edge["check"](w, length)
    valid = [o for o in out if not o[5]]
    print(f"S4_S{n}: {len(valid)} escapes from starts outside the exit barrier; {len(out)-len(valid)} additional results started overlapping it")
    for o in valid[:1]:
        print(f"  start=(x,feet,z) {o[0]}, aim={o[1]}, delay={o[2]}, dash={o[3]}, crossing center={o[6]}, landing center={o[7]}")

print("\nRepresentative trajectories")
runpy.run_path("docs/qa/sim/rr30_trace.py")

print("\nAdditional Sector 3 corner attempts")
runpy.run_path("docs/qa/sim/rr30_s3_corners.py")

print("\nCandidate fix: extend each Sector 4 exit span 12 m beyond both deck edges")
edge["check"].__globals__["r"].sector4_deck = widened
for n, w, length in [(1,20,20),(2,22,22),(3,22,22)]:
    out = edge["check"](w, length)
    valid = [o for o in out if not o[5]]
    print(f"S4_S{n}: {len(valid)} escapes from valid starts")
r.sector4_deck = original
