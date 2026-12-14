"""The second opponent, "Pistão" (working name; L.5a, technical decision T27): the insistent one, who hits from above.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/pistao.py Tools/blender/out "[pistao]"
Writes Tools/blender/out/pistao_*.json (one per piece) and pistao_rig.json.

Read at 1 cm against the first one (a bucket with an antenna on a V torso): a piston head (a cylinder under a wide flat
cap), a faceted barrel for a torso with a pressure gauge on it, two tall pistons standing out of its back above the
shoulders, and hammers for gloves. Cold purplish lead steel; what hits is orange, as on every opponent. Same skeleton and
strikes as the sheet's, with its own guard: elbows out, hammers high.

Damage looks: below 80% of its life the gauge's glass cracks, a hoop segment hangs loose and the cap is dented; below 60%
it gets angry (heavy lids, a cracked visor); below 35% the barrel is torn open with wires and sparks.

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

TAG = "pistao"
S = 0.5

(STEEL_DARK, STEEL, STEEL_LIGHT, RUST, VISOR, GLOVE, GLOVE_DARK, BELT, DIAL, GLINT, EYE, HALO, SMOKE, WIRE_RED, WIRE_YELLOW,
 SPARK, FIST_GLOW, FIST_GLOW_RIDGE) = range(18)
PALETTE = [
    simple_mesh.palette_entry("steel_dark", hexc("3f3b55"), False),
    simple_mesh.palette_entry("steel", hexc("62607c"), False),
    simple_mesh.palette_entry("steel_light", hexc("9a97b0"), False),
    simple_mesh.palette_entry("rust", hexc("7d5446"), False),
    simple_mesh.palette_entry("visor", hexc("1b1a2b"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),        # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),
    simple_mesh.palette_entry("belt", hexc("a63d2c"), False),
    simple_mesh.palette_entry("dial", hexc("e9e3d2"), False),         # the gauge's face
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),           # tint: the game colours the eyes
    simple_mesh.palette_entry("halo", hexc("bc9636"), False),
    simple_mesh.palette_entry("smoke", hexc("9d97ad"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),
]

# Its own guard (the sheet's strikes): elbows out and low, the hammers high and apart, like something about to come down.
GUARD = {1: ((0.82, -0.22, 1.2), (0.42, -0.66, 1.72)), -1: ((-0.82, -0.22, 1.2), (-0.42, -0.66, 1.72))}
FIGURE = Figure("Pistao", S, SHOULDER, {**SHEET_ARMS, "guard": GUARD}, SHEET_TORSO_TURN, SHEET_STAND_AT)

EYES_CENTRE = (0.0, -0.3, 2.0)
PISTON_X, PISTON_Y = 0.6, 0.28
PISTON_TOP = (0.0, PISTON_Y, 2.55)  # the steam's pivot: between the two caps
BARREL_SIDES = 10
FACE_TURN = math.radians(18)  # half a side: a flat of the barrel faces the hero
BUDGET = (60, 6000)


def along_y():
    return (math.pi / 2, 0, 0)


def barrel(p, z, radius, depth, part, radius_top=None, chamfer=0.2):
    p.cylinder((0, 0, z), radius, depth, part, rot=(0, 0, FACE_TURN), segments=BARREL_SIDES, radius_top=radius_top,
               chamfer=chamfer)


def body(p):
    for sx in (-1, 1):
        hip, knee, foot = (sx * 0.24, 0, 0.8), (sx * 0.34, -0.08, 0.46), (sx * 0.36, 0.0, 0.18)
        p.capsule(hip, knee, 0.11, STEEL, segments=16)
        p.capsule(knee, foot, 0.085, STEEL_LIGHT, segments=16)
        p.cylinder(knee, 0.14, 0.2, STEEL_DARK, rot=(0, math.pi / 2, 0), segments=16)  # knee drum
        p.cylinder((foot[0], -0.06, 0.1), 0.23, 0.2, STEEL_DARK, segments=14)  # round stamping foot
        p.cylinder((foot[0], -0.06, 0.21), 0.14, 0.07, STEEL_LIGHT, segments=14)
    p.cylinder((0, 0, 0.86), 0.17, 0.66, STEEL_DARK, rot=(0, math.pi / 2, 0), segments=18)  # the hip axle
    barrel(p, 0.98, 0.39, 0.09, BELT)


def torso(p):
    barrel(p, 1.18, 0.36, 0.36, STEEL_DARK, radius_top=0.52, chamfer=0.12)  # the barrel, lower half
    barrel(p, 1.52, 0.52, 0.34, STEEL_DARK, radius_top=0.43, chamfer=0.12)  # and upper
    barrel(p, 1.355, 0.55, 0.08, STEEL, chamfer=0.35)  # the middle hoop
    barrel(p, 1.675, 0.46, 0.07, STEEL, chamfer=0.35)  # the top hoop
    for sx in (-1, 1):
        p.sphere((sx * 0.13, -0.525, 1.355), 0.026, STEEL_LIGHT, segments=10, rings=6)
        p.sphere((sx * 0.11, -0.44, 1.675), 0.022, STEEL_LIGHT, segments=10, rings=6)
    p.cylinder((0, -0.475, 1.52), 0.15, 0.07, STEEL_LIGHT, rot=along_y(), segments=20)  # the pressure gauge
    p.cylinder((0, -0.515, 1.52), 0.11, 0.02, DIAL, rot=along_y(), segments=20)
    p.box((0.035, -0.53, 1.545), (0.1, 0.012, 0.02), BELT, bevel=0.005, segments=1, rot=(0, -0.65, 0))  # its needle
    p.sphere((0, -0.532, 1.52), 0.018, VISOR, segments=10, rings=6)
    p.box((0.2, -0.4, 1.13), (0.16, 0.05, 0.11), RUST, bevel=0.02, rot=(-0.4, 0, 0.6))
    p.cylinder((0, 0, 1.75), 0.15, 0.14, STEEL, segments=16)  # neck
    for sx in (-1, 1):
        p.sphere((sx * PISTON_X, 0, 1.57), 0.19, STEEL, segments=18, rings=12)  # the shoulder ball
        p.cylinder((sx * PISTON_X, 0, 1.57), 0.2, 0.08, STEEL_DARK, rot=(0, math.pi / 2, 0), segments=18)
        # The back pistons: a sleeve, its collar, the bright rod and the flat cap, standing above the shoulders.
        p.capsule((sx * 0.3, 0.3, 1.45), (sx * PISTON_X, PISTON_Y, 1.72), 0.07, STEEL_DARK, segments=12)
        p.cylinder((sx * PISTON_X, PISTON_Y, 1.9), 0.11, 0.48, STEEL, segments=16)
        p.cylinder((sx * PISTON_X, PISTON_Y, 2.15), 0.135, 0.07, STEEL_DARK, segments=16)
        p.cylinder((sx * PISTON_X, PISTON_Y, 2.32), 0.052, 0.3, STEEL_LIGHT, segments=12)
        p.cylinder((sx * PISTON_X, PISTON_Y, 2.5), 0.14, 0.1, STEEL_DARK, segments=16)


def head(p):
    p.cylinder((0, 0, 1.99), 0.29, 0.38, STEEL, segments=22)  # the cylinder
    p.cylinder((0, 0, 1.84), 0.31, 0.045, STEEL_DARK, segments=22)  # a piston ring
    p.cylinder((0, 0, 2.235), 0.42, 0.12, STEEL_DARK, segments=24, chamfer=0.3)  # the wide flat cap
    p.cylinder((0, 0, 2.32), 0.2, 0.06, STEEL_LIGHT, segments=20)
    p.box((0, -0.265, 2.0), (0.46, 0.08, 0.21), VISOR, bevel=0.035)
    for sx in (-1, 1):
        p.sphere((sx * 0.12 - 0.03, -0.342, 2.025), (0.026, 0.01, 0.022), GLINT, segments=10, rings=6)
        p.sphere((sx * 0.26, -0.33, 2.235), 0.03, STEEL_LIGHT, segments=10, rings=6)  # rivets on the cap
    for x in (-0.07, 0.0, 0.07):
        p.box((x, -0.29, 1.875), (0.035, 0.03, 0.055), STEEL_LIGHT, bevel=0.008, segments=1)  # teeth


def eyes(p):
    for sx in (-1, 1):
        p.sphere((sx * 0.12, -0.31, 2.0), (0.105, 0.03, 0.07), EYE, segments=20, rings=10)  # narrowed, stubborn
    p.sphere((0, 0, 2.37), 0.045, EYE, segments=12, rings=8)  # the cap's lamp


def halo(p):
    for sx in (-1, 1):
        p.sphere((sx * 0.12, -0.3, 2.0), (0.14, 0.02, 0.1), HALO, segments=20, rings=8)


def steam(p):
    for sx in (-1, 1):
        for x, z, r in ((0.0, 2.64, 0.08), (0.07, 2.79, 0.11), (0.0, 2.94, 0.085)):
            p.sphere((sx * (PISTON_X + x), PISTON_Y, z), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    shoulder = Vector(SHOULDER[sx])
    p.capsule(tuple(shoulder), tuple(elbow), 0.09, STEEL_LIGHT, segments=14)
    d = (elbow - shoulder).normalized()
    p.cylinder(tuple(shoulder.lerp(elbow, 0.55)), 0.125, 0.2, STEEL, rot=tuple(d.to_track_quat('Z', 'Y').to_euler()),
               segments=16)


def fist_frame(sx):
    """(fist, direction of the forearm, its rotation): the frame the hammer is built in."""
    elbow, fist = (Vector(c) for c in FIGURE.guard(sx))
    d = (fist - elbow).normalized()
    return fist, d, tuple(d.to_track_quat('Z', 'Y').to_euler())


def forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist), 0.12, STEEL_DARK, radius_end=0.11, segments=16)
    p.sphere(tuple(elbow), 0.13, STEEL, segments=16, rings=10)
    p.cylinder(tuple(fist - d * 0.17), 0.165, 0.1, STEEL_LIGHT, rot=rot, segments=16)  # cuff
    p.cylinder(tuple(fist + d * 0.08), 0.205, 0.38, GLOVE, rot=rot, segments=20, chamfer=0.35)  # the hammer
    p.cylinder(tuple(fist + d * 0.03), 0.222, 0.07, GLOVE_DARK, rot=rot, segments=20)  # its band
    p.cylinder(tuple(fist + d * 0.29), 0.15, 0.06, GLOVE_DARK, rot=rot, segments=20)  # the striking face


def fist_glow(p, sx):
    """The rehearsal's light on a hammer (L.4b, D9); hidden until the opponent shows a phrase."""
    fist, d, rot = fist_frame(sx)
    p.cylinder(tuple(fist + d * 0.08), 0.245, 0.44, FIST_GLOW, rot=rot, segments=20, chamfer=0.35)
    p.cylinder(tuple(fist + d * 0.03), 0.258, 0.08, FIST_GLOW_RIDGE, rot=rot, segments=20)  # the band, a shade under
    p.cylinder(tuple(fist + d * 0.32), 0.17, 0.06, FIST_GLOW_RIDGE, rot=rot, segments=20)
    p.cylinder(tuple(fist + d * 0.355), 0.07, 0.03, FIST_GLOW, rot=rot, segments=16)  # the face's boss


# ---- the damage looks ----------------------------------------------------------------------------------------------------
WIRE_TIP = (-0.45, -0.6, 1.04)


def dented(p):
    """Below 80%: the gauge's glass cracked, a piece of the middle hoop hanging loose, rust under it."""
    for x, z, length, turn in ((-0.03, 1.55, 0.12, 0.8), (0.0, 1.47, 0.1, -0.35), (0.05, 1.49, 0.07, 1.3)):
        p.box((x, -0.538, z), (length, 0.008, 0.01), VISOR, bevel=0.003, segments=1, rot=(0, turn, 0))
    p.box((-0.2, -0.56, 1.29), (0.3, 0.035, 0.08), STEEL_LIGHT, bevel=0.015, rot=(0, -0.5, 0.2))
    p.sphere((-0.08, -0.555, 1.355), 0.032, STEEL_LIGHT, segments=12, rings=8)  # the rivet it hangs from
    p.box((-0.24, -0.45, 1.31), (0.14, 0.02, 0.05), RUST, bevel=0.012, rot=(0, 0.2, -FACE_TURN * 2))


def dented_head(p):
    """Below 80%: the cap's rim bent down at one side."""
    p.box((-0.3, -0.33, 2.2), (0.22, 0.06, 0.09), STEEL, bevel=0.02, rot=(0.3, 0.45, -0.7))
    p.box((-0.13, -0.405, 2.24), (0.1, 0.02, 0.06), VISOR, bevel=0.012, rot=(0, 0.5, -0.3))


def angry(p):
    """Below 60%: heavy lids slanting down to the middle over the eyes, and a crack across the visor."""
    for sx in (-1, 1):
        p.box((sx * 0.13, -0.357, 2.07), (0.27, 0.03, 0.08), STEEL_DARK, bevel=0.015, rot=(0, -sx * 0.5, 0))
    for (x0, z0), (x1, z1) in (((-0.22, 1.93), (-0.12, 1.97)), ((-0.12, 1.97), (-0.05, 1.92)), ((-0.05, 1.92), (0.04, 1.95))):
        length = ((x1 - x0) ** 2 + (z1 - z0) ** 2) ** 0.5
        p.box(((x0 + x1) / 2, -0.31, (z0 + z1) / 2), (length + 0.01, 0.012, 0.012), GLINT, bevel=0.004, segments=1,
              rot=(0, -math.atan2(z1 - z0, x1 - x0), 0))


def torn(p):
    """Below 35%: the barrel torn open on the flat to the right of the chest, two wires hanging out."""
    turn = -FACE_TURN * 2  # the flat next to the front one
    p.box((-0.265, -0.366, 1.21), (0.2, 0.03, 0.17), VISOR, bevel=0.01, segments=1, rot=(-0.35, 0, turn))
    p.box((-0.27, -0.4, 1.09), (0.2, 0.03, 0.11), STEEL, bevel=0.015, rot=(0.5, 0, turn))  # the flap, bent down
    p.capsule((-0.29, -0.37, 1.23), WIRE_TIP, 0.018, WIRE_RED, segments=10)
    p.capsule((-0.21, -0.39, 1.24), (-0.24, -0.6, 1.11), 0.018, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.24, -0.6, 1.11)):
        p.sphere(tip, 0.024, STEEL_LIGHT, segments=10, rings=6)


def sparks(p):
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)


DAMAGE = [
    {"lifeBelow": 0.8, "pieces": ["PistaoDamageDent", "PistaoDamageDentHead"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["PistaoDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["PistaoDamageTorn", "PistaoSparks"], "angry": True},
]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("PistaoBody", "pistao_body", body, (0.0, 0.0, 0.0), None),
    ("PistaoTorso", "pistao_torso", torso, WAIST, "PistaoBody"),
    ("PistaoHead", "pistao_head", head, NECK, "PistaoTorso"),
    ("PistaoEyes", "pistao_eyes", eyes, NECK, "PistaoHead"),
    ("PistaoHalo", "pistao_halo", halo, EYES_CENTRE, "PistaoHead"),
    ("PistaoSteam", "pistao_steam", steam, PISTON_TOP, "PistaoTorso"),
] + FIGURE.arm_pieces(upper_arm, forearm, fist_glow) + [
    ("PistaoDamageDent", "pistao_dano_manometro", dented, WAIST, "PistaoTorso"),
    ("PistaoDamageDentHead", "pistao_dano_tampa", dented_head, NECK, "PistaoHead"),
    ("PistaoDamageAngry", "pistao_dano_raiva", angry, NECK, "PistaoHead"),
    ("PistaoDamageTorn", "pistao_dano_fios", torn, WAIST, "PistaoTorso"),
    ("PistaoSparks", "pistao_faiscas", sparks, WIRE_TIP, "PistaoTorso"),
]


def main():
    FIGURE.export(os.path.join(HERE, "pistao.py"), PIECES, PALETTE, BUDGET, DAMAGE)


if __name__ == "__main__":
    pecas.run(main, TAG)
