"""The warm-up's punching bag (L.3, GDD 9.4: twenty seconds on a bag, sixteen taps to the beat), as simple-mesh data.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/saco.py Tools/blender/out "[saco]"
Writes Tools/blender/out/saco_pancada.json: a heavy bag of red leather with dark caps, two cream bands and a mustard star
patch facing the hero, hung by four straps from a ring and a chain that leaves the top of the view. One rigid piece with
its origin at the chain's top, so the game swings it about there when a tap lands (no skeleton).

Frame: the stage's (palco.py): concept x across, y away from the hero, z up, turned half a turn so the exporter's frame
comes out as Unity's (metres, +Y up, the hero looking +Z). The bag hangs over the canvas where the opponent stands in
the fight, a little nearer the hero.
"""

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import pecas  # noqa: E402
from pecas import Piece, hexc, simple_mesh  # noqa: E402

TAG = "saco"

LEATHER, LEATHER_DARK, BAND, PATCH, PATCH_INK, STEEL = range(6)
PALETTE = [
    simple_mesh.palette_entry("leather", hexc("9a3630"), False),
    simple_mesh.palette_entry("leather_dark", hexc("5e2226"), False),  # the leather x 0.6, toward the ink
    simple_mesh.palette_entry("band", hexc("eadfc8"), False),
    simple_mesh.palette_entry("patch", hexc("e3a93c"), False),
    simple_mesh.palette_entry("patch_ink", hexc("261f33"), False),
    simple_mesh.palette_entry("steel", hexc("56617f"), False),  # Rebite's steel: the gym's metal is the villains'
]
COLOR = {c: c for c in range(len(PALETTE))}

Y = 0.3              # the bag's axis, metres from the stage's origin away from the hero
RADIUS = 0.2
BOTTOM, TOP = 0.1, 0.95
RING_Z = 1.22
PIVOT = (0.0, Y, 2.3)  # the chain's top: the swing's centre
BUDGET = (10, 8000)


def bag(p):
    middle = (BOTTOM + TOP) / 2
    p.cylinder((0, Y, middle), RADIUS, TOP - BOTTOM, LEATHER, segments=28, chamfer=0.32)
    p.cylinder((0, Y, TOP - 0.02), RADIUS + 0.008, 0.06, LEATHER_DARK, segments=28, chamfer=0.3)
    p.cylinder((0, Y, BOTTOM + 0.02), RADIUS + 0.006, 0.05, LEATHER_DARK, segments=28, chamfer=0.3)
    for z in (0.34, 0.72):
        p.cylinder((0, Y, z), RADIUS + 0.006, 0.045, BAND, segments=28, chamfer=0.25)
    front = Y - RADIUS - 0.006
    p.star((0, front, 0.53), (0.075, 0.034), PATCH, facing_y=1.0)
    p.star((0, front + 0.004, 0.53), (0.075 * 1.18, 0.034 * 1.18), PATCH_INK, facing_y=1.0)
    for sx, sy in ((1, 1), (1, -1), (-1, 1), (-1, -1)):
        p.capsule((sx * 0.13, Y + sy * 0.13, TOP + 0.01), (0, Y, RING_Z), 0.011, STEEL, segments=8)
    p.cylinder((0, Y, RING_Z), 0.035, 0.03, STEEL, segments=16, chamfer=0.3)
    p.capsule((0, Y, RING_Z + 0.02), PIVOT, 0.013, STEEL, segments=8)


def main():
    pecas.check_blender()
    scripts = [os.path.join(HERE, "saco.py"), os.path.join(HERE, "pecas.py"), os.path.join(pecas.KIT, "simple_mesh.py")]
    piece = Piece(pivot=PIVOT, turn=True)
    bag(piece)
    total = pecas.export(piece, "SacoPancada", "saco_pancada", PALETTE, COLOR, BUDGET, {}, scripts, TAG)
    print(f"[{TAG}] 1 piece, {total} triangles")


if __name__ == "__main__":
    pecas.run(main, TAG)
