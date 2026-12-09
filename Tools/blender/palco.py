"""The stage of the fight (L.2): the ring, its lights and the bleachers, as simple-mesh data.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/palco.py Tools/blender/out "[palco]"
Writes Tools/blender/out/palco_*.json. The layout, sizes and colours are the approved art sheet's (Tools/arte/ficha_arte.py:
`ring`, `lights`, `crowd`'s benches), split by how the game draws them:

- palco_ringue: what carries the ink outline (apron, posts, corner pads, ropes, the lamp truss, the benches);
- palco_lona: the canvas and its centre mark (lit, no outline: the apron's ink frames it);
- palco_poca, palco_lampadas, palco_halos: the pool of light on the canvas, the lamps' faces and the glow around them,
  which the game pulses with the beat (full on the beat, half between beats);
- palco_sombra: the opponent's contact shadow on the canvas (the game moves it with the opponent);
- palco_clarao: the parry's flash, an eight-point star with an ink back, facing the hero (the game shows it for a
  quarter beat where the fist meets the hand; its origin is the star's centre).

World frame (Unity): metres, +Y up; the hero's eyes look +Z from behind the near side, the centre mark at z = 0.75. (The
sheet looked +Y in Blender; the pieces are turned half a turn so the exporter's frame comes out looking +Z.)
"""

import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import pecas  # noqa: E402
from pecas import Piece, hexc, simple_mesh  # noqa: E402

TAG = "palco"

# ---- palette (the art sheet's table, sRGB) ---------------------------------------------------------------------------
(APRON, CANVAS, MARK, POST, PAD, ROPE_LOW, ROPE_MID, ROPE_TOP, TRUSS, LAMP_BODY, BENCH, LAMP, HALO, POOL, SHADOW, SPARK,
 SPARK_INK) = range(17)
PALETTE = [
    simple_mesh.palette_entry("apron", hexc("4b4363"), False),
    simple_mesh.palette_entry("canvas", hexc("c9c0d6"), False),
    simple_mesh.palette_entry("mark", hexc("aea2c2"), False),
    simple_mesh.palette_entry("post", hexc("4f4c66"), False),
    simple_mesh.palette_entry("pad", hexc("8b4552"), False),
    simple_mesh.palette_entry("rope_low", hexc("a24b58"), False),
    simple_mesh.palette_entry("rope_mid", hexc("e6dfd3"), False),
    simple_mesh.palette_entry("rope_top", hexc("4d5d91"), False),
    simple_mesh.palette_entry("truss", hexc("2e2a44"), False),
    simple_mesh.palette_entry("lamp_body", hexc("3b3757"), False),
    simple_mesh.palette_entry("bench", hexc("3a3456"), False),
    # The pulsing pieces are tinted (alpha 255): the game's material gives them their colour on and off the beat.
    simple_mesh.palette_entry("lamp", hexc("ffffff"), True),
    simple_mesh.palette_entry("halo", hexc("ffffff"), True),
    simple_mesh.palette_entry("pool", hexc("ffffff"), True),
    simple_mesh.palette_entry("shadow", hexc("aea7b9"), False),  # the canvas at 90% saturation and 70% light
    simple_mesh.palette_entry("spark", hexc("fff4b0"), False),
    simple_mesh.palette_entry("spark_ink", hexc("261f33"), False),
]
COLOR = {c: c for c in range(len(PALETTE))}

RING_X, RING_NEAR, RING_FAR = 1.7, -1.5, 2.1
ROPE_Z = (0.26, 0.44, 0.62)
ROPES = (ROPE_LOW, ROPE_MID, ROPE_TOP)
LAMPS_X = (-1.2, -0.4, 0.4, 1.2)
BENCH_ROWS = ((2.75, 0.15, 2.9), (3.25, 0.4, 3.4), (3.75, 0.65, 3.9), (4.25, 0.9, 4.4), (4.75, 1.15, 4.9))  # y, z, half
POOL_CENTRE = (0, 0.75, 0.013)
SPARK_CENTRE = (0, -0.36, 0.47)  # concept frame (the hero's eyes at y = -0.95, z = 0.45)
SPARK_RADII = (0.11, 0.045)
SPARK_INK_SCALE = 1.18


def ring(p):
    p.box((0, (RING_NEAR + RING_FAR) / 2, -0.06), (2 * RING_X + 0.5, RING_FAR - RING_NEAR + 0.5, 0.12), APRON, bevel=0.03)
    corners = [(-RING_X, RING_FAR), (RING_X, RING_FAR), (-RING_X, RING_NEAR), (RING_X, RING_NEAR)]
    for x, y in corners:
        p.cylinder((x, y, 0.36), 0.045, 0.72, POST, segments=16)
        p.box((x - math.copysign(0.03, x), y - math.copysign(0.03, y), 0.44), (0.1, 0.1, 0.42), PAD, bevel=0.03)
    sides = [((-RING_X, RING_FAR), (RING_X, RING_FAR)), ((-RING_X, RING_NEAR), (-RING_X, RING_FAR)),
             ((RING_X, RING_NEAR), (RING_X, RING_FAR))]
    for a, b in sides:
        for z, part in zip(ROPE_Z, ROPES):
            mid = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, z)
            rot = (math.pi / 2, 0, math.atan2(b[0] - a[0], -(b[1] - a[1])))
            p.cylinder(mid, 0.018, math.dist(a, b), part, rot=rot, segments=12)
    p.box((0, 0.9, 2.35), (3.6, 0.08, 0.08), TRUSS, bevel=0.01)
    for x in LAMPS_X:
        p.cylinder((x, 0.9, 2.24), 0.09, 0.16, LAMP_BODY, segments=20)
    for y, z, half in BENCH_ROWS:
        p.box((0, y + 0.1, z - 0.08), (2 * half + 0.6, 0.5, 0.16), BENCH, bevel=0.02)


def canvas(p):
    p.box((0, (RING_NEAR + RING_FAR) / 2, 0.0), (2 * RING_X + 0.2, RING_FAR - RING_NEAR + 0.2, 0.02), CANVAS, bevel=0.005,
          segments=1)
    p.ring_mark((0, 0.75, 0.0), 0.55, 0.08, MARK, height=0.0115)


def pool(p):
    p.disc(POOL_CENTRE, (1.45, 1.25), POOL, height=0.0)


def lamps(p):
    for x in LAMPS_X:
        p.cylinder((x, 0.9, 2.155), 0.075, 0.01, LAMP, segments=20, chamfer=0.1)


def halos(p):
    for x in LAMPS_X:
        p.cylinder((x, 0.9, 2.149), 0.13, 0.004, HALO, segments=24, chamfer=0.1)


def shadow(p):
    p.disc((0, 0, 0.016), (0.42, 0.25), SHADOW, height=0.0)


def flash(p):
    # Facing the hero once the piece is turned: +Y in Blender's frame after the turn is Unity's -Z.
    p.star(SPARK_CENTRE, SPARK_RADII, SPARK, facing_y=1.0)
    ink = tuple(r * SPARK_INK_SCALE for r in SPARK_RADII)
    p.star((SPARK_CENTRE[0], SPARK_CENTRE[1] + 0.004, SPARK_CENTRE[2]), ink, SPARK_INK, facing_y=1.0)


PIECES = [
    ("PalcoRingue", "palco_ringue", ring, (20, 20000)),
    ("PalcoLona", "palco_lona", canvas, (10, 2000)),
    ("PalcoPoca", "palco_poca", pool, (10, 200)),
    ("PalcoLampadas", "palco_lampadas", lamps, (10, 2000)),
    ("PalcoHalos", "palco_halos", halos, (10, 2000)),
    ("PalcoSombra", "palco_sombra", shadow, (10, 200)),
    ("PalcoClarao", "palco_clarao", flash, (32, 32)),
]


def main():
    pecas.check_blender()
    scripts = [os.path.join(HERE, "palco.py"), os.path.join(HERE, "pecas.py"), os.path.join(pecas.KIT, "simple_mesh.py")]
    total = 0
    for name, file_name, build, budget in PIECES:
        piece = Piece(pivot=SPARK_CENTRE, turn=True) if build is flash else Piece(turn=True)
        build(piece)
        total += pecas.export(piece, name, file_name, PALETTE, COLOR, budget, {}, scripts, TAG)
    print(f"[{TAG}] {len(PIECES)} pieces, {total} triangles in all")


if __name__ == "__main__":
    pecas.run(main, TAG)
