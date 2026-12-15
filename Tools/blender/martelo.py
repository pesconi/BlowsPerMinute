"""The fifth opponent, "Martelo" (working name; L.5d, technical decision T38): the heavy one.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/martelo.py Tools/blender/out "[martelo]"
Writes Tools/blender/out/martelo_*.json (one per piece) and martelo_rig.json.

Read at 1 cm against the four before it (bucket, cylinder head, spinning top, thin swindler): a squat block. Almost no neck,
shoulders wider than the legs are long, a flat-topped ANVIL for a head (a horn out to one side) and, for fists, two huge
square sledgehammer heads on short handles. The only silhouette that is wider than tall at the shoulders. Slate iron with
a hazard-striped belt and a rivet line; what hits is orange, as on every opponent (red and white stay for the signals,
D11). Same skeleton and strikes as the sheet's, with a low, wide guard: the hammers rest by the hips, ready to be raised.

Damage looks: below 80% the anvil's face is chipped and a plate dented; below 60% it gets angry (a heavy brow bar, a crack
across the visor); below 35% the chest plate is torn open with wires and sparks.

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

TAG = "martelo"
S = 0.5

(IRON, IRON_DARK, STEEL, STEEL_LIGHT, HAZARD, HAZARD_DARK, VISOR, GLOVE, GLOVE_DARK, GLINT, EYE, HALO, SMOKE, WIRE_RED,
 WIRE_YELLOW, SPARK, FIST_GLOW, FIST_GLOW_RIDGE) = range(18)
PALETTE = [
    simple_mesh.palette_entry("iron", hexc("4b5563"), False),
    simple_mesh.palette_entry("iron_dark", hexc("2a303a"), False),
    simple_mesh.palette_entry("steel", hexc("707a88"), False),
    simple_mesh.palette_entry("steel_light", hexc("b4bcc8"), False),
    simple_mesh.palette_entry("hazard", hexc("e0b020"), False),
    simple_mesh.palette_entry("hazard_dark", hexc("1b1d22"), False),
    simple_mesh.palette_entry("visor", hexc("12222a"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),        # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),           # tint: the game colours the eyes
    simple_mesh.palette_entry("halo", hexc("8f9aab"), False),
    simple_mesh.palette_entry("smoke", hexc("9d9db4"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),
]

# Its own guard (the sheet's strikes): wide and low, the hammers resting by the hips.
GUARD = {1: ((0.86, -0.05, 1.05), (0.52, -0.78, 1.3)), -1: ((-0.86, -0.05, 1.05), (-0.52, -0.78, 1.3))}
FIGURE = Figure("Martelo", S, SHOULDER, {**SHEET_ARMS, "guard": GUARD}, SHEET_TORSO_TURN, SHEET_STAND_AT)

EYES_CENTRE = (0.0, -0.33, 1.97)
BUDGET = (60, 7000)


def body(p):
    for sx in (-1, 1):  # two short, thick legs with square feet
        p.box((sx * 0.2, 0, 0.3), (0.26, 0.28, 0.5), IRON_DARK, bevel=0.03)
        p.box((sx * 0.2, -0.06, 0.07), (0.3, 0.42, 0.14), STEEL, bevel=0.03)
    p.box((0, 0, 0.7), (0.78, 0.44, 0.26), IRON, bevel=0.05)  # the hips
    p.cylinder((0, 0, 0.88), 0.4, 0.12, IRON_DARK, segments=24, chamfer=0.3)  # the waist ring


def torso(p):
    p.box((0, 0, 1.3), (1.04, 0.6, 0.62), IRON, bevel=0.07, taper=0.9)  # the huge block of a chest
    p.box((0, -0.31, 1.32), (0.7, 0.04, 0.42), STEEL, bevel=0.015)  # the chest plate
    for z in (1.17, 1.27, 1.37, 1.47):
        p.box((0, -0.335, z), (0.62, 0.012, 0.03), IRON_DARK, bevel=0.004, segments=1)  # its grooves
    for sx in (-1, 1):
        for z in (1.14, 1.5):
            p.sphere((sx * 0.31, -0.34, z), 0.026, STEEL_LIGHT, segments=10, rings=6)  # rivets
    p.cylinder((0, 0, 1.06), 0.46, 0.14, HAZARD, segments=24, chamfer=0.1)  # the hazard belt
    for k in range(6):  # its black stripes
        p.box((0.0, 0.0, 1.06), (0.1, 0.96, 0.15), HAZARD_DARK, bevel=0.004, segments=1, rot=(0, 0, k * 0.5236 + 0.26))
    p.box((0, 0, 1.62), (1.18, 0.5, 0.22), IRON_DARK, bevel=0.06)  # the yoke across the shoulders
    for sx in (-1, 1):
        p.cylinder((sx * 0.46, 0.08, 1.8), 0.05, 0.3, STEEL, segments=12)  # the exhaust stacks
        p.cylinder((sx * 0.46, 0.08, 1.96), 0.065, 0.03, IRON_DARK, segments=12)
    p.box((0, 0, 1.76), (0.3, 0.28, 0.1), STEEL, bevel=0.025)  # almost no neck


def head(p):
    p.box((0, 0, 1.9), (0.56, 0.42, 0.2), IRON_DARK, bevel=0.03)  # the anvil's waist
    p.box((0, 0, 2.07), (0.74, 0.46, 0.2), IRON, bevel=0.025)  # its face
    p.box((0, 0, 2.2), (0.9, 0.5, 0.1), STEEL, bevel=0.02)  # the flat working top
    p.cylinder((0.5, 0, 2.2), 0.13, 0.28, STEEL, rot=(0, math.pi / 2, 0), segments=18, radius_top=0.03, chamfer=0.1)  # the horn
    p.box((0, -0.235, 2.06), (0.5, 0.05, 0.1), VISOR, bevel=0.02)  # the slit visor
    p.box((0, -0.235, 1.93), (0.2, 0.04, 0.04), STEEL_LIGHT, bevel=0.01, segments=1)  # a mouth grille
    for sx in (-1, 1):
        p.sphere((sx * 0.3, -0.24, 2.2), 0.022, GLINT, segments=10, rings=6)


def eyes(p):
    # two flat, wide-set bars in the visor
    for sx in (-1, 1):
        p.box((sx * 0.14, -0.27, 2.06), (0.18, 0.025, 0.05), EYE, bevel=0.012, segments=1)


def halo(p):
    for sx in (-1, 1):
        p.box((sx * 0.14, -0.262, 2.06), (0.25, 0.015, 0.1), HALO, bevel=0.02, segments=1)


def steam(p):
    for x, z, r in ((0.46, 0.18, 0.08), (0.5, 0.34, 0.11), (0.44, 0.52, 0.08)):  # smoke from the stacks
        p.sphere((x, 0.08, 2.0 + z), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    shoulder = Vector(SHOULDER[sx])
    p.capsule(tuple(shoulder), tuple(elbow), 0.12, IRON, segments=14)
    d = (elbow - shoulder).normalized()
    p.cylinder(tuple(shoulder.lerp(elbow, 0.5)), 0.15, 0.1, STEEL, rot=tuple(d.to_track_quat('Z', 'Y').to_euler()),
               segments=16)
    p.sphere(tuple(shoulder), 0.19, IRON_DARK, segments=16, rings=10)  # the shoulder ball


def fist_frame(sx):
    """(fist, direction of the forearm, its rotation): the frame the hammer head is built in."""
    elbow, fist = (Vector(c) for c in FIGURE.guard(sx))
    d = (fist - elbow).normalized()
    return fist, d, tuple(d.to_track_quat('Z', 'Y').to_euler())


def forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist - d * 0.1), 0.1, IRON, radius_end=0.09, segments=16)  # the handle
    p.sphere(tuple(elbow), 0.12, IRON_DARK, segments=16, rings=10)
    p.cylinder(tuple(fist - d * 0.14), 0.14, 0.07, STEEL_LIGHT, rot=rot, segments=16)  # the collar
    p.box(tuple(fist + d * 0.08), (0.42, 0.34, 0.34), GLOVE, bevel=0.07)  # the sledgehammer head
    p.box(tuple(fist + d * 0.08), (0.46, 0.2, 0.2), GLOVE_DARK, bevel=0.04)  # its band
    p.box(tuple(fist + d * 0.27), (0.3, 0.2, 0.06), GLOVE_DARK, bevel=0.02, segments=1)  # the striking face


def fist_glow(p, sx):
    """The rehearsal's light on a hammer head (L.4b, D9); hidden until the opponent shows a phrase."""
    fist, d, rot = fist_frame(sx)
    p.box(tuple(fist + d * 0.08), (0.48, 0.4, 0.4), FIST_GLOW, bevel=0.08)
    p.box(tuple(fist + d * 0.08), (0.52, 0.26, 0.26), FIST_GLOW_RIDGE, bevel=0.05)


# ---- the damage looks ----------------------------------------------------------------------------------------------------
WIRE_TIP = (-0.3, -0.37, 1.22)


def dented(p):
    """Below 80%: a dented plate on the chest and a crack along a groove."""
    p.box((0.22, -0.345, 1.36), (0.22, 0.03, 0.18), IRON_DARK, bevel=0.012, segments=1, rot=(0.1, 0.0, 0.5))
    p.box((0.3, -0.35, 1.2), (0.3, 0.012, 0.012), GLINT, bevel=0.004, segments=1, rot=(0, 0.3, 0.2))


def dented_head(p):
    """Below 80%: a chip knocked out of the anvil's top and a bent edge."""
    p.box((-0.3, -0.02, 2.27), (0.22, 0.3, 0.05), IRON_DARK, bevel=0.015, rot=(0.0, 0.4, 0.0))
    p.sphere((0.15, 0.0, 2.255), (0.1, 0.12, 0.03), VISOR, segments=12, rings=6)


def angry(p):
    """Below 60%: a heavy brow bar slanting down to the middle over the visor, and a crack across it."""
    for sx in (-1, 1):
        p.box((sx * 0.14, -0.285, 2.125), (0.26, 0.03, 0.06), STEEL, bevel=0.015, rot=(0, -sx * 0.4, 0))
    for (x0, z0), (x1, z1) in (((-0.22, 2.02), (-0.1, 2.08)), ((-0.1, 2.08), (0.0, 2.02)), ((0.0, 2.02), (0.12, 2.07))):
        length = ((x1 - x0) ** 2 + (z1 - z0) ** 2) ** 0.5
        p.box(((x0 + x1) / 2, -0.262, (z0 + z1) / 2), (length + 0.01, 0.012, 0.012), GLINT, bevel=0.004, segments=1,
              rot=(0, -math.atan2(z1 - z0, x1 - x0), 0))


def torn(p):
    """Below 35%: the chest plate torn open, two wires hanging out."""
    p.box((-0.2, -0.345, 1.34), (0.26, 0.05, 0.22), VISOR, bevel=0.012, segments=1, rot=(-0.3, 0, -0.5))
    p.box((-0.24, -0.37, 1.22), (0.22, 0.03, 0.1), IRON_DARK, bevel=0.015, rot=(0.5, 0, -0.5))
    p.capsule((-0.24, -0.34, 1.3), WIRE_TIP, 0.016, WIRE_RED, segments=10)
    p.capsule((-0.14, -0.36, 1.3), (-0.15, -0.5, 1.14), 0.016, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.15, -0.5, 1.14)):
        p.sphere(tip, 0.022, STEEL_LIGHT, segments=10, rings=6)


def sparks(p):
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)


DAMAGE = [
    {"lifeBelow": 0.8, "pieces": ["MarteloDamageDent", "MarteloDamageDentHead"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["MarteloDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["MarteloDamageTorn", "MarteloSparks"], "angry": True},
]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("MarteloBody", "martelo_body", body, (0.0, 0.0, 0.0), None),
    ("MarteloTorso", "martelo_torso", torso, WAIST, "MarteloBody"),
    ("MarteloHead", "martelo_head", head, NECK, "MarteloTorso"),
    ("MarteloEyes", "martelo_eyes", eyes, NECK, "MarteloHead"),
    ("MarteloHalo", "martelo_halo", halo, EYES_CENTRE, "MarteloHead"),
    ("MarteloSteam", "martelo_steam", steam, (0.0, 0.1, 2.5), "MarteloTorso"),
] + FIGURE.arm_pieces(upper_arm, forearm, fist_glow) + [
    ("MarteloDamageDent", "martelo_dano_barra", dented, WAIST, "MarteloTorso"),
    ("MarteloDamageDentHead", "martelo_dano_bigorna", dented_head, NECK, "MarteloHead"),
    ("MarteloDamageAngry", "martelo_dano_raiva", angry, NECK, "MarteloHead"),
    ("MarteloDamageTorn", "martelo_dano_fios", torn, WAIST, "MarteloTorso"),
    ("MarteloSparks", "martelo_faiscas", sparks, WIRE_TIP, "MarteloTorso"),
]


def main():
    FIGURE.export(os.path.join(HERE, "martelo.py"), PIECES, PALETTE, BUDGET, DAMAGE)


if __name__ == "__main__":
    pecas.run(main, TAG)
