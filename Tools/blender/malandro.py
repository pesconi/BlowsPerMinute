"""The fourth opponent, "Malandro" (working name; L.5c, technical decision T37): the sly one.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/malandro.py Tools/blender/out "[malandro]"
Writes Tools/blender/out/malandro_*.json (one per piece) and malandro_rig.json.

Read at 1 cm against the three before it (bucket, cylinder head, spinning top): a thin street swindler. A long flared coat on
two stick legs, a slim chest, a scarf with a tail, and a wide-brim hat tipped over half-lidded eyes; the only round, soft
gloves of the roster. Charcoal and plum with a mustard scarf and hat band; what hits is orange, as on every opponent (red
and white stay for the signals, D11). Same skeleton and strikes as the sheet's, with a loose guard: elbows low, the gloves
close in front of the chest, ready to fake.

Damage looks: below 80% the hat brim is bent and the coat torn at the hem; below 60% it gets angry (heavy lids, a cracked
visor); below 35% the chest is torn open with wires and sparks.

Unity frame of every piece: metres, +Y up, the figure looking +Z, its right hand on +X; each piece's origin is its pivot.
"""

import math
import os
import sys

from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import pecas  # noqa: E402
from lutador import (NECK, SHEET_ARMS, SHEET_STAND_AT, SHEET_TORSO_TURN, SHOULDER, WAIST,  # noqa: E402
                     Figure)
from pecas import hexc, simple_mesh  # noqa: E402

TAG = "malandro"
S = 0.5

(COAT, COAT_DARK, STEEL, STEEL_LIGHT, HAT, SCARF, VISOR, GLOVE, GLOVE_DARK, GLINT, EYE, HALO, SMOKE, WIRE_RED, WIRE_YELLOW,
 SPARK, FIST_GLOW, FIST_GLOW_RIDGE) = range(18)
PALETTE = [
    simple_mesh.palette_entry("coat", hexc("4a2c52"), False),
    simple_mesh.palette_entry("coat_dark", hexc("2c1a33"), False),
    simple_mesh.palette_entry("steel", hexc("5d6470"), False),
    simple_mesh.palette_entry("steel_light", hexc("a9b1bd"), False),
    simple_mesh.palette_entry("hat", hexc("262229"), False),
    simple_mesh.palette_entry("scarf", hexc("d9a93a"), False),
    simple_mesh.palette_entry("visor", hexc("13242b"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),        # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),           # tint: the game colours the eyes
    simple_mesh.palette_entry("halo", hexc("bc9636"), False),
    simple_mesh.palette_entry("smoke", hexc("9d9db4"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),
]

# Its own guard (the sheet's strikes): elbows low and close, the gloves near the chest, ready to fake.
GUARD = {1: ((0.74, -0.1, 1.2), (0.4, -0.7, 1.52)), -1: ((-0.74, -0.1, 1.2), (-0.4, -0.7, 1.52))}
FIGURE = Figure("Malandro", S, SHOULDER, {**SHEET_ARMS, "guard": GUARD}, SHEET_TORSO_TURN, SHEET_STAND_AT)

EYES_CENTRE = (0.0, -0.3, 1.99)
BUDGET = (60, 6000)


def along_y():
    return (math.pi / 2, 0, 0)


def body(p):
    for sx in (-1, 1):  # two stick legs and pointed shoes under the coat
        p.capsule((sx * 0.13, 0, 0.1), (sx * 0.13, 0, 0.36), 0.045, STEEL, segments=10)
        p.sphere((sx * 0.13, -0.06, 0.04), (0.07, 0.12, 0.045), HAT, segments=12, rings=8)
    p.cylinder((0, 0, 0.7), 0.5, 0.86, COAT, segments=28, radius_top=0.26, chamfer=0.04)  # the long flared coat
    p.cylinder((0, 0, 0.29), 0.51, 0.05, COAT_DARK, segments=28)  # its hem
    p.box((0, -0.255, 0.74), (0.03, 0.03, 0.8), COAT_DARK, bevel=0.008)  # the seam down the front
    for z in (0.62, 0.84, 1.04):
        p.sphere((0.05, -0.27 + 0.06 * (z - 0.62), z), 0.025, STEEL_LIGHT, segments=10, rings=6)  # buttons


def torso(p):
    p.sphere((0, 0, 1.38), (0.34, 0.27, 0.4), COAT, segments=26, rings=14)  # the slim chest in the coat
    p.cylinder((0, 0, 1.22), 0.27, 0.07, COAT_DARK, segments=24, chamfer=0.3)  # the belt
    p.sphere((0, 0, 1.58), (0.4, 0.3, 0.16), COAT_DARK, segments=24, rings=10)  # the coat's shoulders
    for sx in (-1, 1):  # the lapels
        p.box((sx * 0.1, -0.265, 1.5), (0.07, 0.025, 0.34), COAT_DARK, bevel=0.01, rot=(0, -sx * 0.35, 0))
    p.cylinder((0, 0, 1.76), 0.12, 0.12, STEEL, segments=14)  # neck
    p.cylinder((0, 0, 1.73), 0.2, 0.1, SCARF, segments=20, chamfer=0.4)  # the scarf, wound twice
    p.cylinder((0, 0, 1.64), 0.22, 0.08, SCARF, segments=20, chamfer=0.4)
    p.box((0.16, -0.22, 1.44), (0.1, 0.03, 0.4), SCARF, bevel=0.012, rot=(0.2, 0.15, -0.1))  # the tail
    p.box((0.2, -0.235, 1.2), (0.1, 0.03, 0.14), SCARF, bevel=0.012, rot=(0.25, 0.15, -0.1))
    for sx in (-1, 1):
        p.sphere((sx * 0.5, 0, 1.54), 0.16, COAT_DARK, segments=16, rings=10)  # the shoulder ball
        p.capsule((sx * 0.28, 0, 1.56), (sx * 0.48, 0, 1.54), 0.08, COAT, segments=12)


def head(p):
    p.cylinder((0, 0, 1.95), 0.26, 0.28, STEEL, segments=24, chamfer=0.2)  # a narrow head
    p.sphere((0, 0, 2.04), (0.26, 0.26, 0.17), STEEL, segments=24, rings=12)
    p.box((0, -0.24, 1.99), (0.4, 0.08, 0.16), VISOR, bevel=0.04)
    p.cylinder((0.0, 0.0, 2.15), 0.46, 0.035, HAT, segments=32, chamfer=0.4)  # the wide brim
    p.cylinder((0.0, 0.0, 2.29), 0.27, 0.26, HAT, segments=28, radius_top=0.23, chamfer=0.25)  # the crown
    p.cylinder((0.0, 0.0, 2.2), 0.275, 0.07, SCARF, segments=28)  # the hat band
    for sx in (-1, 1):
        p.sphere((sx * 0.1 - 0.03, -0.287, 1.995), (0.024, 0.01, 0.02), GLINT, segments=10, rings=6)
    p.box((0.0, -0.27, 1.88), (0.1, 0.02, 0.02), STEEL_LIGHT, bevel=0.006, segments=1)  # a thin, crooked mouth plate


def eyes(p):
    # half-lidded and sly: narrow slits, the left one a little wider
    p.sphere((-0.1, -0.275, 1.995), (0.075, 0.03, 0.034), EYE, segments=20, rings=10)
    p.sphere((0.1, -0.275, 1.995), (0.062, 0.03, 0.03), EYE, segments=20, rings=10)


def halo(p):
    for sx, r in ((-1, 0.115), (1, 0.1)):
        p.sphere((sx * 0.1, -0.268, 1.995), (r, 0.02, r * 0.7), HALO, segments=20, rings=8)


def steam(p):
    for x, z, r in ((0.3, 1.22, 0.07), (0.38, 1.36, 0.1), (0.32, 1.52, 0.075)):  # a cigar's worth of smoke by the hat
        p.sphere((x, 0.1, z + 1.0), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    shoulder = Vector(SHOULDER[sx])
    p.capsule(tuple(shoulder), tuple(elbow), 0.075, COAT, segments=14)
    d = (elbow - shoulder).normalized()
    p.cylinder(tuple(shoulder.lerp(elbow, 0.6)), 0.105, 0.07, COAT_DARK, rot=tuple(d.to_track_quat('Z', 'Y').to_euler()),
               segments=16)


def fist_frame(sx):
    """(fist, direction of the forearm, its rotation): the frame the glove is built in."""
    elbow, fist = (Vector(c) for c in FIGURE.guard(sx))
    d = (fist - elbow).normalized()
    return fist, d, tuple(d.to_track_quat('Z', 'Y').to_euler())


def forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist), 0.085, COAT, radius_end=0.075, segments=16)
    p.sphere(tuple(elbow), 0.095, COAT_DARK, segments=16, rings=10)
    p.cylinder(tuple(fist - d * 0.12), 0.115, 0.07, STEEL_LIGHT, rot=rot, segments=16)  # cuff
    p.sphere(tuple(fist + d * 0.06), 0.215, GLOVE, segments=24, rings=14)  # the round boxing glove
    p.sphere(tuple(fist + d * 0.0 + Vector((sx * 0.13, -0.04, 0.08))), 0.085, GLOVE_DARK, segments=12, rings=8)  # thumb
    p.cylinder(tuple(fist - d * 0.04), 0.17, 0.035, GLOVE_DARK, rot=rot, segments=20)  # the lacing band


def fist_glow(p, sx):
    """The rehearsal's light on a glove (L.4b, D9); hidden until the opponent shows a phrase."""
    fist, d, rot = fist_frame(sx)
    p.sphere(tuple(fist + d * 0.06), 0.255, FIST_GLOW, segments=24, rings=14)
    p.cylinder(tuple(fist - d * 0.04), 0.205, 0.04, FIST_GLOW_RIDGE, rot=rot, segments=20)
    p.sphere(tuple(fist + d * 0.0 + Vector((sx * 0.13, -0.04, 0.08))), 0.1, FIST_GLOW_RIDGE, segments=12, rings=8)


# ---- the damage looks ----------------------------------------------------------------------------------------------------
WIRE_TIP = (-0.3, -0.3, 1.14)


def dented(p):
    """Below 80%: a rip at the hem of the coat, a flap of cloth hanging."""
    p.box((0.3, -0.38, 0.4), (0.2, 0.05, 0.18), VISOR, bevel=0.012, segments=1, rot=(0.1, 0.1, 0.5))
    p.box((0.36, -0.42, 0.34), (0.2, 0.03, 0.12), COAT_DARK, bevel=0.012, rot=(0.6, 0.0, 0.5))


def dented_head(p):
    """Below 80%: the hat brim bent down on one side, a dent in the crown."""
    p.box((-0.4, -0.05, 2.1), (0.26, 0.4, 0.035), HAT, bevel=0.012, rot=(0.0, 0.5, 0.0))
    p.sphere((0.1, -0.05, 2.41), (0.1, 0.1, 0.04), VISOR, segments=12, rings=6)


def angry(p):
    """Below 60%: heavy lids slanting down to the middle over the eyes, and a crack across the visor."""
    for sx in (-1, 1):
        p.box((sx * 0.1, -0.31, 2.035), (0.2, 0.03, 0.06), STEEL, bevel=0.015, rot=(0, -sx * 0.5, 0))
    for (x0, z0), (x1, z1) in (((-0.2, 1.92), (-0.1, 1.96)), ((-0.1, 1.96), (-0.03, 1.91)), ((-0.03, 1.91), (0.06, 1.94))):
        length = ((x1 - x0) ** 2 + (z1 - z0) ** 2) ** 0.5
        p.box(((x0 + x1) / 2, -0.285, (z0 + z1) / 2), (length + 0.01, 0.012, 0.012), GLINT, bevel=0.004, segments=1,
              rot=(0, -math.atan2(z1 - z0, x1 - x0), 0))


def torn(p):
    """Below 35%: the chest torn open on the coat, two wires hanging out."""
    p.box((-0.18, -0.3, 1.3), (0.2, 0.05, 0.18), VISOR, bevel=0.012, segments=1, rot=(-0.3, 0, -0.5))
    p.box((-0.2, -0.33, 1.2), (0.2, 0.03, 0.1), COAT_DARK, bevel=0.015, rot=(0.5, 0, -0.5))
    p.capsule((-0.22, -0.3, 1.27), WIRE_TIP, 0.016, WIRE_RED, segments=10)
    p.capsule((-0.14, -0.32, 1.27), (-0.15, -0.46, 1.1), 0.016, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.15, -0.46, 1.1)):
        p.sphere(tip, 0.022, STEEL_LIGHT, segments=10, rings=6)


def sparks(p):
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)


DAMAGE = [
    {"lifeBelow": 0.8, "pieces": ["MalandroDamageDent", "MalandroDamageDentHead"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["MalandroDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["MalandroDamageTorn", "MalandroSparks"], "angry": True},
]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("MalandroBody", "malandro_body", body, (0.0, 0.0, 0.0), None),
    ("MalandroTorso", "malandro_torso", torso, WAIST, "MalandroBody"),
    ("MalandroHead", "malandro_head", head, NECK, "MalandroTorso"),
    ("MalandroEyes", "malandro_eyes", eyes, NECK, "MalandroHead"),
    ("MalandroHalo", "malandro_halo", halo, EYES_CENTRE, "MalandroHead"),
    ("MalandroSteam", "malandro_steam", steam, (0.0, 0.1, 2.5), "MalandroTorso"),
] + FIGURE.arm_pieces(upper_arm, forearm, fist_glow) + [
    ("MalandroDamageDent", "malandro_dano_barra", dented, WAIST, "MalandroTorso"),
    ("MalandroDamageDentHead", "malandro_dano_chapeu", dented_head, NECK, "MalandroHead"),
    ("MalandroDamageAngry", "malandro_dano_raiva", angry, NECK, "MalandroHead"),
    ("MalandroDamageTorn", "malandro_dano_fios", torn, WAIST, "MalandroTorso"),
    ("MalandroSparks", "malandro_faiscas", sparks, WIRE_TIP, "MalandroTorso"),
]


def main():
    FIGURE.export(os.path.join(HERE, "malandro.py"), PIECES, PALETTE, BUDGET, DAMAGE)


if __name__ == "__main__":
    pecas.run(main, TAG)
