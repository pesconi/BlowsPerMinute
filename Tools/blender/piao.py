"""The third opponent, "Pião" (working name; L.5b, technical decision T28): the spinning one.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/piao.py Tools/blender/out "[piao]"
Writes Tools/blender/out/piao_*.json (one per piece) and piao_rig.json.

Read at 1 cm against the two before it (a bucket on a V torso, a cylinder head on a barrel): a spinning top. No legs — the
whole figure stands on one point; a fat round belly with a wide flat disc around it, a small domed head with a three-blade
rotor on top, and toothed wheels for gloves. Dark sea-green steel; what hits is orange, as on every opponent. Same skeleton
and strikes as the sheet's, with its own guard: elbows wide, the wheels far apart, ready to swing round.

Damage looks: below 80% of its life the disc is notched and a rotor blade is bent; below 60% it gets angry (heavy lids, a
cracked visor); below 35% the belly is torn open with wires and sparks.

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

TAG = "piao"
S = 0.5

(STEEL_DARK, STEEL, STEEL_LIGHT, BRASS, VISOR, GLOVE, GLOVE_DARK, BELT, GLINT, EYE, HALO, SMOKE, WIRE_RED, WIRE_YELLOW,
 SPARK, FIST_GLOW, FIST_GLOW_RIDGE) = range(17)
PALETTE = [
    simple_mesh.palette_entry("steel_dark", hexc("1f4a52"), False),
    simple_mesh.palette_entry("steel", hexc("2f7376"), False),
    simple_mesh.palette_entry("steel_light", hexc("7fb9ae"), False),
    simple_mesh.palette_entry("brass", hexc("c99a3e"), False),
    simple_mesh.palette_entry("visor", hexc("13242b"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),        # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),
    simple_mesh.palette_entry("belt", hexc("a63d2c"), False),
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),           # tint: the game colours the eyes
    simple_mesh.palette_entry("halo", hexc("bc9636"), False),
    simple_mesh.palette_entry("smoke", hexc("9db4b4"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),
]

# Its own guard (the sheet's strikes): elbows wide, the wheels far apart at chest height.
GUARD = {1: ((0.92, -0.18, 1.34), (0.54, -0.68, 1.56)), -1: ((-0.92, -0.18, 1.34), (-0.54, -0.68, 1.56))}
FIGURE = Figure("Piao", S, SHOULDER, {**SHEET_ARMS, "guard": GUARD}, SHEET_TORSO_TURN, SHEET_STAND_AT)

EYES_CENTRE = (0.0, -0.3, 1.99)
ROTOR_Z = 2.42
BLADE_TURNS = tuple(math.radians(a) for a in (90, 210, 330))  # one blade points away from the hero, two forward
BUDGET = (60, 6000)


def along_y():
    return (math.pi / 2, 0, 0)


def body(p):
    p.cylinder((0, 0, 0.07), 0.015, 0.14, STEEL_LIGHT, segments=16, radius_top=0.08)  # the point it spins on
    p.cylinder((0, 0, 0.52), 0.08, 0.76, STEEL_DARK, segments=24, radius_top=0.42, chamfer=0.05)  # the top's cone
    for z, r in ((0.42, 0.23), (0.66, 0.34)):
        p.cylinder((0, 0, z), r, 0.055, BRASS, segments=24, chamfer=0.35)  # the painted rings of a toy top
    p.cylinder((0, 0, 0.93), 0.44, 0.09, BELT, segments=24, chamfer=0.3)


def torso(p):
    p.sphere((0, 0, 1.34), (0.5, 0.47, 0.42), STEEL_DARK, segments=28, rings=16)  # the belly
    p.cylinder((0, 0, 1.3), 0.66, 0.07, STEEL_LIGHT, segments=32, chamfer=0.4)  # the wide disc round it
    p.cylinder((0, 0, 1.3), 0.675, 0.028, BRASS, segments=32)
    p.sphere((0, 0, 1.56), (0.43, 0.4, 0.22), STEEL, segments=26, rings=12)  # the shoulders' yoke
    p.cylinder((0, -0.45, 1.5), 0.13, 0.07, BRASS, rot=along_y(), segments=20)  # a boss on the chest
    p.star((0, -0.49, 1.5), (0.1, 0.04), GLINT, points=6)
    p.cylinder((0, 0, 1.75), 0.14, 0.14, STEEL, segments=16)  # neck
    for sx in (-1, 1):
        p.sphere((sx * 0.6, 0, 1.55), 0.18, STEEL, segments=18, rings=12)  # the shoulder ball
        p.capsule((sx * 0.3, 0, 1.56), (sx * 0.56, 0, 1.55), 0.09, STEEL_DARK, segments=12)


def head(p):
    p.cylinder((0, 0, 1.95), 0.3, 0.26, STEEL, segments=24, chamfer=0.15)
    p.sphere((0, 0, 2.06), (0.3, 0.3, 0.22), STEEL, segments=24, rings=12)  # the dome
    p.cylinder((0, 0, 1.83), 0.32, 0.05, BRASS, segments=24)  # the collar
    p.cylinder((0, 0, 2.33), 0.045, 0.16, STEEL_LIGHT, segments=12)  # the rotor's mast
    p.sphere((0, 0, ROTOR_Z), 0.08, BRASS, segments=14, rings=8)
    for a in BLADE_TURNS:  # the rotor: three flat blades
        p.box((math.cos(a) * 0.27, math.sin(a) * 0.27, ROTOR_Z), (0.42, 0.13, 0.04), STEEL_LIGHT, bevel=0.018, rot=(0, 0, a))
        p.sphere((math.cos(a) * 0.47, math.sin(a) * 0.47, ROTOR_Z), (0.06, 0.06, 0.035), GLOVE, segments=12, rings=8)
    p.box((0, -0.27, 1.99), (0.44, 0.08, 0.2), VISOR, bevel=0.04)
    for sx in (-1, 1):
        p.sphere((sx * 0.11 - 0.03, -0.347, 2.015), (0.026, 0.01, 0.022), GLINT, segments=10, rings=6)
    for x in (-0.05, 0.05):
        p.box((x, -0.305, 1.865), (0.045, 0.02, 0.025), STEEL_LIGHT, bevel=0.006, segments=1)


def eyes(p):
    p.sphere((-0.11, -0.315, 1.99), (0.085, 0.03, 0.085), EYE, segments=20, rings=10)  # round, dizzy: one bigger
    p.sphere((0.11, -0.315, 1.99), (0.065, 0.03, 0.065), EYE, segments=20, rings=10)
    p.sphere((0, 0, ROTOR_Z + 0.09), 0.04, EYE, segments=12, rings=8)  # the rotor's lamp


def halo(p):
    for sx, r in ((-1, 0.125), (1, 0.105)):
        p.sphere((sx * 0.11, -0.305, 1.99), (r, 0.02, r), HALO, segments=20, rings=8)


def steam(p):
    for sx in (-1, 1):
        for x, z, r in ((0.3, 2.6, 0.08), (0.4, 2.74, 0.11), (0.32, 2.9, 0.085)):
            p.sphere((sx * x, 0.1, z), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    shoulder = Vector(SHOULDER[sx])
    p.capsule(tuple(shoulder), tuple(elbow), 0.085, STEEL_LIGHT, segments=14)
    d = (elbow - shoulder).normalized()
    p.cylinder(tuple(shoulder.lerp(elbow, 0.55)), 0.13, 0.1, BRASS, rot=tuple(d.to_track_quat('Z', 'Y').to_euler()),
               segments=16)


def fist_frame(sx):
    """(fist, direction of the forearm, its rotation): the frame the wheel is built in."""
    elbow, fist = (Vector(c) for c in FIGURE.guard(sx))
    d = (fist - elbow).normalized()
    return fist, d, tuple(d.to_track_quat('Z', 'Y').to_euler())


def teeth(fist, d, at, radius):
    """Eight points round the wheel's rim, in the plane across the forearm."""
    u = d.orthogonal().normalized()
    v = d.cross(u)
    centre = fist + d * at
    return [tuple(centre + (u * math.cos(a) + v * math.sin(a)) * radius) for a in (i * math.pi / 4 for i in range(8))]


def forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist), 0.11, STEEL_DARK, radius_end=0.1, segments=16)
    p.sphere(tuple(elbow), 0.12, STEEL, segments=16, rings=10)
    p.cylinder(tuple(fist - d * 0.13), 0.14, 0.09, STEEL_LIGHT, rot=rot, segments=16)  # cuff
    p.cylinder(tuple(fist + d * 0.07), 0.255, 0.2, GLOVE, rot=rot, segments=24, chamfer=0.4)  # the wheel
    p.cylinder(tuple(fist + d * 0.19), 0.12, 0.08, GLOVE_DARK, rot=rot, segments=20)  # its hub
    p.sphere(tuple(fist + d * 0.235), 0.055, BRASS, segments=12, rings=8)
    for point in teeth(fist, d, 0.07, 0.27):
        p.sphere(point, 0.055, GLOVE_DARK, segments=10, rings=6)


def fist_glow(p, sx):
    """The rehearsal's light on a wheel (L.4b, D9); hidden until the opponent shows a phrase."""
    fist, d, rot = fist_frame(sx)
    p.cylinder(tuple(fist + d * 0.07), 0.295, 0.24, FIST_GLOW, rot=rot, segments=24, chamfer=0.4)
    p.cylinder(tuple(fist + d * 0.21), 0.14, 0.08, FIST_GLOW_RIDGE, rot=rot, segments=20)
    p.sphere(tuple(fist + d * 0.265), 0.065, FIST_GLOW, segments=12, rings=8)
    for point in teeth(fist, d, 0.07, 0.3):
        p.sphere(point, 0.062, FIST_GLOW_RIDGE, segments=10, rings=6)


# ---- the damage looks ----------------------------------------------------------------------------------------------------
WIRE_TIP = (-0.42, -0.64, 1.02)


def dented(p):
    """Below 80%: a notch burnt into the disc, a piece of its rim hanging loose."""
    p.box((0.3, -0.585, 1.3), (0.16, 0.11, 0.09), VISOR, bevel=0.012, segments=1, rot=(0, 0, 0.45))
    p.box((0.42, -0.6, 1.2), (0.24, 0.04, 0.07), STEEL_LIGHT, bevel=0.015, rot=(0, 0.7, 0.5))
    p.sphere((0.34, -0.6, 1.27), 0.03, BRASS, segments=12, rings=8)  # the rivet it hangs from


def dented_head(p):
    """Below 80%: a rotor blade bent down over the dome."""
    p.box((-0.33, -0.19, 2.31), (0.26, 0.11, 0.04), STEEL, bevel=0.018, rot=(0, -0.7, BLADE_TURNS[1]))
    p.box((-0.18, -0.265, 2.14), (0.1, 0.02, 0.06), VISOR, bevel=0.012, rot=(0, 0.5, -0.3))


def angry(p):
    """Below 60%: heavy lids slanting down to the middle over the eyes, and a crack across the visor."""
    for sx in (-1, 1):
        p.box((sx * 0.12, -0.36, 2.065), (0.25, 0.03, 0.08), STEEL_DARK, bevel=0.015, rot=(0, -sx * 0.5, 0))
    for (x0, z0), (x1, z1) in (((-0.21, 1.92), (-0.11, 1.96)), ((-0.11, 1.96), (-0.04, 1.91)), ((-0.04, 1.91), (0.05, 1.94))):
        length = ((x1 - x0) ** 2 + (z1 - z0) ** 2) ** 0.5
        p.box(((x0 + x1) / 2, -0.314, (z0 + z1) / 2), (length + 0.01, 0.012, 0.012), GLINT, bevel=0.004, segments=1,
              rot=(0, -math.atan2(z1 - z0, x1 - x0), 0))


def torn(p):
    """Below 35%: the belly torn open under the disc, to the right of the chest, two wires hanging out."""
    p.box((-0.24, -0.4, 1.15), (0.2, 0.06, 0.16), VISOR, bevel=0.012, segments=1, rot=(-0.4, 0, -0.55))
    p.box((-0.25, -0.44, 1.04), (0.2, 0.03, 0.1), STEEL, bevel=0.015, rot=(0.5, 0, -0.55))  # the flap, bent down
    p.capsule((-0.27, -0.4, 1.17), WIRE_TIP, 0.018, WIRE_RED, segments=10)
    p.capsule((-0.18, -0.43, 1.18), (-0.2, -0.64, 1.07), 0.018, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.2, -0.64, 1.07)):
        p.sphere(tip, 0.024, STEEL_LIGHT, segments=10, rings=6)


def sparks(p):
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)


DAMAGE = [
    {"lifeBelow": 0.8, "pieces": ["PiaoDamageDent", "PiaoDamageDentHead"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["PiaoDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["PiaoDamageTorn", "PiaoSparks"], "angry": True},
]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("PiaoBody", "piao_body", body, (0.0, 0.0, 0.0), None),
    ("PiaoTorso", "piao_torso", torso, WAIST, "PiaoBody"),
    ("PiaoHead", "piao_head", head, NECK, "PiaoTorso"),
    ("PiaoEyes", "piao_eyes", eyes, NECK, "PiaoHead"),
    ("PiaoHalo", "piao_halo", halo, EYES_CENTRE, "PiaoHead"),
    ("PiaoSteam", "piao_steam", steam, (0.0, 0.1, 2.5), "PiaoTorso"),
] + FIGURE.arm_pieces(upper_arm, forearm, fist_glow) + [
    ("PiaoDamageDent", "piao_dano_disco", dented, WAIST, "PiaoTorso"),
    ("PiaoDamageDentHead", "piao_dano_rotor", dented_head, NECK, "PiaoHead"),
    ("PiaoDamageAngry", "piao_dano_raiva", angry, NECK, "PiaoHead"),
    ("PiaoDamageTorn", "piao_dano_fios", torn, WAIST, "PiaoTorso"),
    ("PiaoSparks", "piao_faiscas", sparks, WIRE_TIP, "PiaoTorso"),
]


def main():
    FIGURE.export(os.path.join(HERE, "piao.py"), PIECES, PALETTE, BUDGET, DAMAGE)


if __name__ == "__main__":
    pecas.run(main, TAG)
