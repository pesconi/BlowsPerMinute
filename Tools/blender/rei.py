"""The boss, "Rei Sucata" (working name; L.6, decision D5 C and technical decision T40): two phases in one body.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/rei.py Tools/blender/out "[rei]"
Writes Tools/blender/out/rei_*.json (one per piece) and rei_rig.json (with its "armor" list).

Phase 1, the ARMOR OF SCRAP: a hulking figure bolted together from rusty plates, a dented pot on its head, tyre-stack
pauldrons, plated forearms with hazard bands. Nothing of the crown shows. It is a stack of extra rigid pieces (the "armor"
of the rig, shown by the game until the pause).
Phase 2, the KING UNDER IT, revealed when the armor falls apart in the pause: slimmer and taller to the eye, royal purple
with gold, a sunburst on the chest and a crown of five tines. What hits is orange, as on every opponent (red and white
stay for the signals, D11).

Damage looks (below 80% a chipped crown tine and a scratched visor; below 60% angry: a heavy gold brow; below 35% the
chest torn open with wires and sparks) belong to the king; the armor hides what is on the chest.

Unity frame of every piece: metres, +Y up, the figure looking +Z, its right hand on +X; each piece's origin is its pivot.
"""

import json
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

TAG = "rei"
S = 0.5

(ROYAL, ROYAL_DARK, GOLD, GOLD_DARK, RUST, RUST_DARK, PLATE, RUBBER, HAZARD, HAZARD_DARK, VISOR, GLOVE, GLOVE_DARK, GLINT,
 EYE, HALO, SMOKE, WIRE_RED, WIRE_YELLOW, SPARK, FIST_GLOW, FIST_GLOW_RIDGE, GEM) = range(23)
PALETTE = [
    simple_mesh.palette_entry("royal", hexc("5a3d86"), False),
    simple_mesh.palette_entry("royal_dark", hexc("2c2147"), False),
    simple_mesh.palette_entry("gold", hexc("e8b923"), False),
    simple_mesh.palette_entry("gold_dark", hexc("a8821c"), False),
    simple_mesh.palette_entry("rust", hexc("8a4f33"), False),
    simple_mesh.palette_entry("rust_dark", hexc("4a2e26"), False),
    simple_mesh.palette_entry("plate", hexc("7e776f"), False),
    simple_mesh.palette_entry("rubber", hexc("262628"), False),
    simple_mesh.palette_entry("hazard", hexc("e0b020"), False),
    simple_mesh.palette_entry("hazard_dark", hexc("1b1d22"), False),
    simple_mesh.palette_entry("visor", hexc("12182a"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),        # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),           # tint: the game colours the eyes
    simple_mesh.palette_entry("halo", hexc("b9a6e0"), False),
    simple_mesh.palette_entry("smoke", hexc("9d9db4"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),
    simple_mesh.palette_entry("gem", hexc("d8434e"), False),
]

# Its own guard: the sheet's, a little wider and higher (a king stands tall).
GUARD = {1: ((0.74, -0.2, 1.2), (0.34, -0.6, 1.7)), -1: ((-0.74, -0.2, 1.2), (-0.34, -0.6, 1.7))}
FIGURE = Figure("Rei", S, SHOULDER, {**SHEET_ARMS, "guard": GUARD}, SHEET_TORSO_TURN, SHEET_STAND_AT)

EYES_CENTRE = (0.0, -0.3, 2.0)
BUDGET = (12, 7000)


# ---- the king -------------------------------------------------------------------------------------------------------------
def body(p):
    for sx in (-1, 1):  # long legs, gold knees, dark boots
        p.box((sx * 0.2, 0, 0.42), (0.2, 0.22, 0.62), ROYAL_DARK, bevel=0.03)
        p.sphere((sx * 0.2, -0.1, 0.5), 0.1, GOLD, segments=14, rings=8)
        p.box((sx * 0.2, -0.05, 0.08), (0.26, 0.4, 0.16), RUBBER, bevel=0.03)
        p.box((sx * 0.2, -0.05, 0.17), (0.28, 0.42, 0.04), GOLD_DARK, bevel=0.01, segments=1)
    p.box((0, 0, 0.82), (0.7, 0.4, 0.26), ROYAL, bevel=0.05)  # the hips
    p.cylinder((0, 0, 0.92), 0.36, 0.1, GOLD, segments=24, chamfer=0.3)  # the golden belt
    p.sphere((0, -0.36, 0.92), 0.06, GEM, segments=12, rings=8)


def torso(p):
    p.box((0, 0, 1.3), (0.84, 0.5, 0.66), ROYAL, bevel=0.06, taper=0.88)  # a narrower, regal chest
    p.star((0, -0.27, 1.36), (0.26, 0.15), GOLD, points=12)  # the sunburst on the chest
    p.sphere((0, -0.275, 1.36), 0.075, GEM, segments=12, rings=8)
    p.box((0, -0.265, 1.0), (0.5, 0.03, 0.05), GOLD_DARK, bevel=0.01, segments=1)
    p.box((0, 0, 1.62), (1.0, 0.42, 0.12), ROYAL_DARK, bevel=0.04)  # the yoke
    p.box((0, 0, 1.73), (0.26, 0.24, 0.1), GOLD_DARK, bevel=0.02)  # the neck
    for sx in (-1, 1):
        p.cylinder((sx * 0.4, 0.06, 1.8), 0.045, 0.2, GOLD_DARK, segments=12)  # two vents at the shoulders
        p.cylinder((sx * 0.4, 0.06, 1.9), 0.06, 0.03, ROYAL_DARK, segments=12)


def head(p):
    p.box((0, 0, 1.98), (0.5, 0.46, 0.4), ROYAL, bevel=0.06)
    p.box((0, -0.235, 1.99), (0.42, 0.04, 0.12), VISOR, bevel=0.02)  # the visor slit
    p.box((0, -0.235, 1.86), (0.18, 0.04, 0.05), GOLD_DARK, bevel=0.012, segments=1)  # a mouth grille
    p.cylinder((0, 0, 2.21), 0.28, 0.09, GOLD, segments=24, chamfer=0.3)  # the crown's band
    for k, (x, h) in enumerate(((-0.2, 0.2), (-0.1, 0.27), (0.0, 0.34), (0.1, 0.27), (0.2, 0.2))):
        p.cylinder((x, 0, 2.26 + h / 2), 0.045, h, GOLD, segments=12, radius_top=0.0, chamfer=0.1)  # five tines
        p.sphere((x, 0, 2.26 + h), 0.03, GLINT if k % 2 == 0 else GEM, segments=10, rings=6)
    p.sphere((0, -0.2, 2.24), 0.035, GEM, segments=10, rings=6)  # the front gem


def eyes(p):
    for sx in (-1, 1):  # two flat, wide-set bars in the visor
        p.box((sx * 0.13, -0.27, 1.99), (0.15, 0.025, 0.05), EYE, bevel=0.012, segments=1)


def halo(p):
    for sx in (-1, 1):
        p.box((sx * 0.13, -0.262, 1.99), (0.22, 0.015, 0.1), HALO, bevel=0.02, segments=1)


def steam(p):
    for x, z, r in ((0.4, 0.1, 0.07), (0.44, 0.24, 0.1), (0.4, 0.42, 0.07)):  # smoke from the vents
        p.sphere((x, 0.06, 1.95 + z), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    shoulder = Vector(SHOULDER[sx])
    p.capsule(tuple(shoulder), tuple(elbow), 0.1, ROYAL, segments=14)
    p.sphere(tuple(shoulder), 0.15, GOLD, segments=16, rings=10)  # the golden shoulder ball


def fist_frame(sx):
    """(fist, direction of the forearm, its rotation): the frame the glove is built in."""
    elbow, fist = (Vector(c) for c in FIGURE.guard(sx))
    d = (fist - elbow).normalized()
    return fist, d, tuple(d.to_track_quat('Z', 'Y').to_euler())


def forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist - d * 0.1), 0.085, ROYAL_DARK, segments=16)
    p.sphere(tuple(elbow), 0.1, GOLD, segments=16, rings=10)
    p.cylinder(tuple(fist - d * 0.12), 0.115, 0.06, GOLD, rot=rot, segments=16)  # the cuff
    p.sphere(tuple(fist + d * 0.04), (0.17, 0.17, 0.17), GLOVE, segments=18, rings=12)  # the glove
    p.sphere(tuple(fist + d * 0.12), (0.12, 0.1, 0.1), GLOVE_DARK, segments=14, rings=8)  # its knuckles


def fist_glow(p, sx):
    """The rehearsal's light on a glove (L.4b, D9); hidden until the opponent shows a phrase."""
    fist, d, rot = fist_frame(sx)
    p.sphere(tuple(fist + d * 0.04), (0.2, 0.2, 0.2), FIST_GLOW, segments=18, rings=12)
    p.sphere(tuple(fist + d * 0.12), (0.15, 0.13, 0.13), FIST_GLOW_RIDGE, segments=14, rings=8)


# ---- the armor of scrap (phase 1) ----------------------------------------------------------------------------------------
def armor_torso(p):
    p.box((0, 0, 1.3), (1.14, 0.72, 0.8), RUST, bevel=0.06, taper=0.92)  # the barrel of a chest
    p.box((-0.24, -0.375, 1.4), (0.5, 0.04, 0.42), PLATE, bevel=0.015, rot=(0.0, 0.0, 0.05))  # a mismatched plate
    p.box((0.26, -0.375, 1.2), (0.42, 0.04, 0.34), RUST_DARK, bevel=0.015, rot=(0.0, 0.0, -0.06))
    p.box((0.0, -0.385, 1.02), (1.0, 0.05, 0.14), HAZARD, bevel=0.012, segments=1)  # the hazard stripe
    for k in range(5):
        p.box((-0.4 + k * 0.2, -0.39, 1.02), (0.07, 0.05, 0.15), HAZARD_DARK, bevel=0.004, segments=1, rot=(0, 0.5, 0))
    for sx in (-1, 1):
        for z in (1.12, 1.5):
            p.sphere((sx * 0.48, -0.385, z), 0.03, PLATE, segments=10, rings=6)  # rivets
    p.box((0, 0, 1.68), (1.36, 0.6, 0.2), RUST_DARK, bevel=0.05)  # the yoke, wider than the king's
    p.cylinder((0.5, 0.2, 1.92), 0.07, 0.4, PLATE, segments=12)  # a stovepipe at the back
    p.cylinder((0.5, 0.2, 2.13), 0.09, 0.04, RUST_DARK, segments=12)
    p.box((0.0, -0.39, 1.45), (0.04, 0.03, 0.5), GLINT, bevel=0.004, segments=1, rot=(0.0, 0.2, 0.3))  # a welded seam
    p.box((0.0, 0.0, 0.95), (1.16, 0.74, 0.1), RUBBER, bevel=0.03)  # a tyre-rubber belt


def armor_head(p):
    p.cylinder((0, 0, 2.31), 0.34, 0.46, RUST, segments=24, radius_top=0.28, chamfer=0.15)  # a pot, brim above the visor
    p.cylinder((0, 0, 2.14), 0.37, 0.05, RUST_DARK, segments=24, chamfer=0.3)  # its brim
    p.box((0, -0.0, 2.55), (0.3, 0.3, 0.06), PLATE, bevel=0.015)  # a patch welded on top
    p.cylinder((0.1, 0.0, 2.68), 0.025, 0.24, PLATE, segments=8)  # a bent antenna
    p.sphere((0.1, 0.0, 2.8), 0.04, HAZARD, segments=10, rings=6)
    for sx in (-1, 1):  # the cheek plates, the face left open
        p.box((sx * 0.29, 0.0, 1.98), (0.07, 0.44, 0.3), PLATE, bevel=0.015)
        p.sphere((sx * 0.33, -0.12, 2.04), 0.02, RUST_DARK, segments=8, rings=5)
    p.box((0, 0, 2.31), (0.7, 0.04, 0.06), HAZARD, bevel=0.01, segments=1)  # a hazard band round the pot
    p.box((0, -0.0, 2.31), (0.04, 0.7, 0.06), HAZARD, bevel=0.01, segments=1)


def armor_upper_arm(p, sx):
    shoulder = Vector(SHOULDER[sx])
    p.cylinder(tuple(shoulder + Vector((sx * 0.1, 0.0, 0.04))), 0.26, 0.3, RUBBER, rot=(0, math.pi / 2, 0), segments=20,
               chamfer=0.25)  # a tyre for a pauldron
    p.cylinder(tuple(shoulder + Vector((sx * 0.1, 0.0, 0.04))), 0.18, 0.34, RUST_DARK, rot=(0, math.pi / 2, 0), segments=16,
               chamfer=0.2)
    p.cylinder(tuple(shoulder + Vector((sx * 0.26, 0.0, 0.04))), 0.1, 0.04, HAZARD, rot=(0, math.pi / 2, 0), segments=14,
               chamfer=0.2)


def armor_forearm(p, sx):
    elbow = Vector(FIGURE.guard(sx)[0])
    fist, d, rot = fist_frame(sx)
    p.capsule(tuple(elbow), tuple(fist - d * 0.24), 0.14, RUST, radius_end=0.13, segments=16)  # a plated sleeve
    p.cylinder(tuple(elbow + d * 0.18), 0.155, 0.07, HAZARD, rot=rot, segments=16)
    p.cylinder(tuple(elbow + d * 0.36), 0.15, 0.06, RUST_DARK, rot=rot, segments=16)
    p.sphere(tuple(elbow + d * 0.1 + Vector((sx * 0.1, 0.0, 0.1))), 0.028, PLATE, segments=8, rings=5)


# ---- the king's damage looks ----------------------------------------------------------------------------------------------
WIRE_TIP = (-0.22, -0.3, 1.18)


def chipped(p):
    """Below 80%: a scratched visor (a pale line across the slit)."""
    p.box((0.05, -0.262, 1.99), (0.32, 0.01, 0.01), GLINT, bevel=0.003, segments=1, rot=(0, -0.35, 0))


def chipped_crown(p):
    """Below 80%: the middle tine bent over."""
    p.box((0.0, 0.0, 2.58), (0.07, 0.07, 0.1), GOLD_DARK, bevel=0.01, segments=1, rot=(0.0, 0.7, 0.0))


def angry(p):
    """Below 60%: a heavy gold brow slanting down to the middle over the visor."""
    for sx in (-1, 1):
        p.box((sx * 0.13, -0.27, 2.07), (0.24, 0.03, 0.06), GOLD, bevel=0.015, rot=(0, -sx * 0.4, 0))


def torn(p):
    """Below 35%: the chest torn open, two wires hanging out."""
    p.box((-0.2, -0.285, 1.3), (0.26, 0.05, 0.22), VISOR, bevel=0.012, segments=1, rot=(-0.3, 0, -0.5))
    p.capsule((-0.2, -0.29, 1.28), WIRE_TIP, 0.016, WIRE_RED, segments=10)
    p.capsule((-0.12, -0.3, 1.28), (-0.12, -0.42, 1.12), 0.016, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.12, -0.42, 1.12)):
        p.sphere(tip, 0.022, GOLD, segments=10, rings=6)


def sparks(p):
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)


DAMAGE = [
    {"lifeBelow": 0.8, "pieces": ["ReiDamageScratch", "ReiDamageCrown"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["ReiDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["ReiDamageTorn", "ReiSparks"], "angry": True},
]
ARMOR = ["ReiArmorTorso", "ReiArmorHead", "ReiArmorUpperArmRight", "ReiArmorUpperArmLeft", "ReiArmorForearmRight",
         "ReiArmorForearmLeft"]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("ReiBody", "rei_body", body, (0.0, 0.0, 0.0), None),
    ("ReiTorso", "rei_torso", torso, WAIST, "ReiBody"),
    ("ReiHead", "rei_head", head, NECK, "ReiTorso"),
    ("ReiEyes", "rei_eyes", eyes, NECK, "ReiHead"),
    ("ReiHalo", "rei_halo", halo, EYES_CENTRE, "ReiHead"),
    ("ReiSteam", "rei_steam", steam, (0.0, 0.1, 2.5), "ReiTorso"),
] + FIGURE.arm_pieces(upper_arm, forearm, fist_glow) + [
    ("ReiArmorTorso", "rei_armadura_torso", armor_torso, WAIST, "ReiTorso"),
    ("ReiArmorHead", "rei_armadura_cabeca", armor_head, NECK, "ReiHead"),
    ("ReiArmorUpperArmRight", "rei_armadura_ombro_right", lambda p: armor_upper_arm(p, -1), SHOULDER[-1], "ReiUpperArmRight"),
    ("ReiArmorUpperArmLeft", "rei_armadura_ombro_left", lambda p: armor_upper_arm(p, 1), SHOULDER[1], "ReiUpperArmLeft"),
    ("ReiArmorForearmRight", "rei_armadura_braco_right", lambda p: armor_forearm(p, -1), GUARD[-1][0], "ReiForearmRight"),
    ("ReiArmorForearmLeft", "rei_armadura_braco_left", lambda p: armor_forearm(p, 1), GUARD[1][0], "ReiForearmLeft"),
    ("ReiDamageScratch", "rei_dano_arranhao", chipped, NECK, "ReiHead"),
    ("ReiDamageCrown", "rei_dano_coroa", chipped_crown, NECK, "ReiHead"),
    ("ReiDamageAngry", "rei_dano_raiva", angry, NECK, "ReiHead"),
    ("ReiDamageTorn", "rei_dano_fios", torn, WAIST, "ReiTorso"),
    ("ReiSparks", "rei_faiscas", sparks, WIRE_TIP, "ReiTorso"),
]


def main():
    FIGURE.export(os.path.join(HERE, "rei.py"), PIECES, PALETTE, BUDGET, DAMAGE)
    path = os.path.join(pecas.OUT, TAG + "_rig.json")  # the rig's armor list (the other rigs have none)
    with open(path, encoding="utf-8") as f:
        data = json.load(f)
    data["armor"] = ARMOR
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(data, indent=1, sort_keys=False) + "\n")


if __name__ == "__main__":
    pecas.run(main, TAG)
