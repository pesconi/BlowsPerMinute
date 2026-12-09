"""The timing ring (L.4b, decision D9), as simple-mesh data.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/anel.py Tools/blender/out "[anel]"
Writes Tools/blender/out/anel_tempo.json: a flat ring standing up and facing the hero, shown over the fist that will
strike and shrinking onto it until it closes on the beat. Read from the outside in: an ink rim, the light band the game
tints (gold for a parry, cold blue for a dodge), an inner ink rim and four ink teeth pointing at the centre, so the ring
reads as a sight, not a plain circle. Ink is the stage's (never pure black). Its origin is the ring's centre; in Unity's
frame it faces -Z (the game turns it to the camera).
"""

import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import pecas  # noqa: E402
from pecas import Piece, hexc, simple_mesh  # noqa: E402

TAG = "anel"
INK, BAND = range(2)
PALETTE = [
    simple_mesh.palette_entry("ink", hexc("261f33"), False),
    simple_mesh.palette_entry("band", hexc("ffffff"), True),  # tint: the game colours the band
]
COLOR = {c: c for c in range(len(PALETTE))}
RADIUS = 0.16  # metres at full size (the game scales it from 3.2x down to 1x on the hit)
SEGMENTS = 48
RIMS = ((INK, 0.94, 1.0), (BAND, 0.8, 0.94), (INK, 0.74, 0.8))
TEETH = 4
TOOTH_TIP, TOOTH_HALF_ANGLE = 0.6, math.radians(7.0)


def band(p, part, r_in, r_out):
    outer, inner = [], []
    for k in range(SEGMENTS):
        a = 2 * math.pi * (k + 0.5) / SEGMENTS
        outer.append(p.bm.verts.new((math.cos(a) * r_out * RADIUS, 0.0, math.sin(a) * r_out * RADIUS)))
        inner.append(p.bm.verts.new((math.cos(a) * r_in * RADIUS, 0.0, math.sin(a) * r_in * RADIUS)))
    for k in range(SEGMENTS):
        j = (k + 1) % SEGMENTS
        p.bm.faces.new((inner[k], outer[k], outer[j], inner[j]))
    return outer + inner


def tooth(p, angle):
    base = RIMS[-1][1]
    tip = (math.cos(angle) * TOOTH_TIP * RADIUS, 0.0, math.sin(angle) * TOOTH_TIP * RADIUS)
    left = (math.cos(angle - TOOTH_HALF_ANGLE) * base * RADIUS, 0.0, math.sin(angle - TOOTH_HALF_ANGLE) * base * RADIUS)
    right = (math.cos(angle + TOOTH_HALF_ANGLE) * base * RADIUS, 0.0, math.sin(angle + TOOTH_HALF_ANGLE) * base * RADIUS)
    verts = [p.bm.verts.new(c) for c in (tip, left, right)]
    p.bm.faces.new(verts)
    return verts


def ring(p):
    for part, r_in, r_out in RIMS:
        verts = band(p, part, r_in, r_out)
        p._place(verts, (0.0, 0.0, 0.0), (0, 0, 0))
        _face(p, verts, part)
    for k in range(TEETH):
        verts = tooth(p, math.pi / 4 + k * math.pi / 2)
        p._place(verts, (0.0, 0.0, 0.0), (0, 0, 0))
        _face(p, verts, INK)


def _face(p, verts, part):
    """Tags the faces with `part` and turns them to Blender's +Y (Unity's -Z: toward the camera)."""
    for f in p._tag(verts, part, outward=False):
        f.normal_update()
        if f.normal.y < 0:
            f.normal_flip()


def main():
    pecas.check_blender()
    scripts = [os.path.join(HERE, "anel.py"), os.path.join(HERE, "pecas.py"), os.path.join(pecas.KIT, "simple_mesh.py")]
    piece = Piece()
    ring(piece)
    total = pecas.export(piece, "AnelTempo", "anel_tempo", PALETTE, COLOR, (200, 400), {}, scripts, TAG)
    print(f"[{TAG}] 1 piece, {total} triangles")


if __name__ == "__main__":
    pecas.run(main, TAG)
