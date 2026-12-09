"""The first opponent, "Rebite" (working name; decision D2): rigid pieces as simple-mesh data, and its rig.

Run (Git Bash, from the repository root, with ../studiokit beside it):
    ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/rebite.py Tools/blender/out "[rebite]"
Writes Tools/blender/out/rebite_*.json (one per piece) and rebite_rig.json (pivots, parents and the poses). The game's
Editor reads them (no Blender needed to build the game) and refuses data the scripts here did not write.

The shapes, sizes and colours are the approved art sheet's (Tools/arte/ficha_arte.py, `rookie`, at the ring's scale 0.5),
cut into rigid pieces that the game moves by code: the body (legs, hips, belt), the torso (with the neck, shoulder pads
and exhaust pipes) that twists at the waist, the head that nods, the eyes (their own piece: the game lights them from cold
blue to hot yellow for the wind-up), the halo behind the eyes and the puff of steam (both shown only in the wind-up), and
per side the upper arm (turns at the shoulder) and the forearm with the orange glove (turns at the elbow). The sheet's
guard, the jab's wind-up and punch, the hook's wind-up and hook (and both mirrored, from the other side), the hurt recoil
and the dazed slump of the lethargy (L.3) become rotations of those pieces (the rig); the strikes lunge toward the hero.

The damage looks (L.4a): rigid pieces added on top of the figure as it loses life, never taken away, written with their
stage into the rig (`damage`): below 80% of its life a chest plate knocked loose on one rivet, scratches on a shoulder pad
and a dent in the bucket; below 60% it gets angry (heavy lids slanting over the eyes, which the game turns red, and a
crack across the visor); below 35% a panel torn open with two wires hanging out and the sparks they throw (the game
crackles them on the beat). A damaged Rebite is not weaker: the stages are looks only.

Unity frame of every piece: metres, +Y up, the figure looking +Z, its right hand on +X; each piece's origin is its pivot.
"""

import json
import math
import os
import sys

import bpy
from mathutils import Euler, Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import pecas  # noqa: E402
from pecas import Piece, hexc, simple_mesh  # noqa: E402

TAG = "rebite"
S = 0.5  # the concept's figure is shrunk by this in the ring (ficha_arte.py OUTLINE_SCALE)

# ---- palette (the art sheet's, sRGB) ---------------------------------------------------------------------------------
(STEEL_DARK, STEEL, STEEL_LIGHT, RUST, VISOR, GLOVE, GLOVE_DARK, BELT, GRILLE, GLINT, EYE, HALO, SMOKE, WIRE_RED, WIRE_YELLOW,
 SPARK, FIST_GLOW, FIST_GLOW_RIDGE) = range(18)
PALETTE = [
    simple_mesh.palette_entry("steel_dark", hexc("343d57"), False),
    simple_mesh.palette_entry("steel", hexc("56617f"), False),
    simple_mesh.palette_entry("steel_light", hexc("8e98b4"), False),
    simple_mesh.palette_entry("rust", hexc("7d5446"), False),
    simple_mesh.palette_entry("visor", hexc("1b1a2b"), False),
    simple_mesh.palette_entry("glove", hexc("ff6a1f"), False),       # what hits is orange, on every opponent
    simple_mesh.palette_entry("glove_dark", hexc("cc5519"), False),  # the knuckle ridge: the glove x 0.8
    simple_mesh.palette_entry("belt", hexc("a63d2c"), False),        # the muay thai shorts' band
    simple_mesh.palette_entry("grille", hexc("798199"), False),      # light steel x 0.85
    simple_mesh.palette_entry("glint", hexc("ffffff"), False),
    simple_mesh.palette_entry("eye", hexc("ffffff"), True),          # tint: the game colours the eyes (cold, then hot)
    simple_mesh.palette_entry("halo", hexc("bc9636"), False),        # the hot eye, 90% saturation, 75% light
    simple_mesh.palette_entry("smoke", hexc("9d97ad"), False),
    simple_mesh.palette_entry("wire_red", hexc("c8452f"), False),     # the torn panel's wires (L.4a)
    simple_mesh.palette_entry("wire_yellow", hexc("d9a93a"), False),
    simple_mesh.palette_entry("spark", hexc("ffe9a6"), False),        # shown with the glow material
    simple_mesh.palette_entry("fist_glow", hexc("ffffff"), True),     # tint: the rehearsal's colour (L.4b, D9)
    simple_mesh.palette_entry("fist_glow_ridge", hexc("b8c2cc"), True),  # the glow's knuckle ridge, a shade under it
]
COLOR = {c: c for c in range(len(PALETTE))}

# ---- the sheet's poses (concept frame: Blender, the figure looking -Y; arms in the torso's frame) ----------------------
WAIST = (0.0, 0.0, 0.98)
NECK = (0.0, 0.0, 1.78)
EYES_CENTRE = (0.0, -0.3, 2.0)  # the halo grows from between the eyes
PIPE_TOP = (-0.24, 0.3, 1.91)
SHOULDER = {1: (0.62, 0.0, 1.55), -1: (-0.62, 0.0, 1.55)}
ARMS = {  # side: (elbow, fist); side -1 (Blender -X) is the figure's right arm, the one that winds up and punches
    "guard": {1: ((0.68, -0.28, 1.18), (0.3, -0.6, 1.66)), -1: ((-0.68, -0.28, 1.18), (-0.3, -0.6, 1.66))},
    "wind": {1: ((0.66, -0.36, 1.2), (0.26, -0.62, 1.68)), -1: ((-0.98, 0.3, 1.3), (-0.92, 0.42, 1.78))},
    "punch": {1: ((0.66, -0.3, 1.2), (0.3, -0.58, 1.64)), -1: ((-0.42, -0.62, 1.32), (-0.1, -1.25, 1.08))},
    # The hook (L.3, GDD 3.4 "the shoulder opens to one side"): the right elbow goes out at shoulder height with the
    # forearm ahead, then the fist sweeps across in front of the hero's face. Seen from the hero, it comes from the left.
    "hook_wind": {1: ((0.66, -0.34, 1.2), (0.28, -0.62, 1.68)), -1: ((-1.08, 0.06, 1.5), (-1.02, -0.42, 1.62))},
    "hook": {1: ((0.7, -0.24, 1.16), (0.34, -0.56, 1.6)), -1: ((-0.56, -0.62, 1.5), (0.06, -0.9, 1.56))},
    # Hit by the counter: the guard opens and the figure rocks back. Lethargic (the pause, GDD 3.5): arms hanging.
    "hurt": {1: ((0.78, -0.12, 1.1), (0.58, -0.46, 1.34)), -1: ((-0.78, -0.12, 1.1), (-0.58, -0.46, 1.34))},
    "dazed": {1: ((0.7, 0.0, 1.04), (0.62, -0.1, 0.72)), -1: ((-0.7, 0.0, 1.04), (-0.62, -0.1, 0.72))},
}
TORSO_TURN = {"guard": (0.0, 0.0, 0.0), "wind": (0.05, 0.0, 0.42), "punch": (-0.06, 0.0, -0.3),
              "hook_wind": (0.04, 0.0, 0.5), "hook": (-0.04, 0.0, -0.45), "hurt": (-0.24, 0.0, 0.12),
              "dazed": (0.18, 0.0, 0.08)}
STAND_AT = {"guard": 1.2, "wind": 1.2, "punch": 0.55, "hook_wind": 1.2, "hook": 0.62, "hurt": 1.45, "dazed": 1.3}
MIRRORED = {"hook_wind_mirror": "hook_wind", "hook_mirror": "hook"}  # the left arm's hook: the right one mirrored
POSES = ("guard", "wind", "punch", "hook_wind", "hook", "hook_wind_mirror", "hook_mirror", "hurt", "dazed")
SIDE_NAME = {-1: "Right", 1: "Left"}  # the figure's own right and left


def mirror_point(p):
    return (-p[0], p[1], p[2])


for _name, _source in MIRRORED.items():
    # Across the figure's middle (x -> -x): each arm takes the other's place, and the waist turns the other way.
    ARMS[_name] = {sx: tuple(mirror_point(p) for p in ARMS[_source][-sx]) for sx in (-1, 1)}
    _x, _y, _z = TORSO_TURN[_source]
    TORSO_TURN[_name] = (_x, -_y, -_z)
    STAND_AT[_name] = STAND_AT[_source]

BUDGET = (60, 6000)


def body(p):
    for sx in (-1, 1):
        hip, knee, foot = (sx * 0.24, 0, 0.78), (sx * 0.33, -0.08, 0.44), (sx * 0.34, 0.02, 0.16)
        p.capsule(hip, knee, 0.095, STEEL, segments=16)
        p.capsule(knee, foot, 0.095, STEEL, segments=16)
        p.sphere(knee, 0.12, STEEL_DARK, segments=16, rings=10)
        p.box((foot[0], foot[1] - 0.07, 0.1), (0.32, 0.48, 0.2), STEEL_DARK, bevel=0.06)
        p.box((foot[0], foot[1] - 0.3, 0.1), (0.3, 0.05, 0.14), STEEL_LIGHT, bevel=0.02)  # toe cap
    p.box((0, 0, 0.86), (0.66, 0.44, 0.24), STEEL_DARK, bevel=0.07)
    p.box((0, 0, 0.98), (0.72, 0.48, 0.07), BELT, bevel=0.025)


def torso(p):
    p.box((0, 0, 1.34), (1.08, 0.6, 0.72), STEEL_DARK, bevel=0.1, taper=0.66)
    p.box((0, -0.29, 1.42), (0.58, 0.08, 0.34), STEEL, bevel=0.05)  # chest plate
    for x in (-0.23, 0.23):
        for z in (1.31, 1.53):
            p.sphere((x, -0.335, z), 0.028, STEEL_LIGHT, segments=10, rings=6)
    p.box((0.33, -0.27, 1.17), (0.2, 0.05, 0.15), RUST, bevel=0.02, rot=(0, 0.25, 0))  # the rust patch
    for z in (1.13, 1.21):
        p.sphere((0.33 + (z - 1.17) * 0.25, -0.3, z), 0.02, STEEL_LIGHT, segments=10, rings=6)
    for sx in (-1, 1):
        p.cylinder((sx * 0.24, 0.3, 1.74), 0.055, 0.34, STEEL, segments=14)  # exhaust pipes
    p.cylinder((0, 0, 1.73), 0.12, 0.14, STEEL_DARK, segments=16)  # neck
    for sx in (-1, 1):
        p.box((sx * 0.62, 0, 1.64), (0.34, 0.42, 0.3), STEEL, bevel=0.07, rot=(0, sx * 0.22, 0))
        p.sphere((sx * 0.68, -0.21, 1.68), 0.03, STEEL_LIGHT, segments=10, rings=6)


def head(p):
    p.box((0, 0, 2.0), (0.64, 0.56, 0.5), STEEL, bevel=0.12, taper=0.86)  # the dented bucket
    p.box((0, 0, 2.27), (0.7, 0.62, 0.07), STEEL_DARK, bevel=0.03)  # its rim
    p.box((0, -0.27, 1.99), (0.5, 0.06, 0.26), VISOR, bevel=0.04)
    for sx in (-1, 1):
        p.sphere((sx * 0.12 - 0.03, -0.345, 2.035), (0.03, 0.01, 0.03), GLINT, segments=10, rings=6)
        p.box((sx * 0.14, -0.31, 2.14), (0.2, 0.05, 0.05), STEEL_LIGHT, bevel=0.015, rot=(0, -sx * 0.42, 0))  # brows
    for z in (1.87, 1.9):
        p.box((0, -0.29, z), (0.2, 0.03, 0.012), GRILLE, bevel=0.004, segments=1)  # mouth grille
    p.cylinder((0.18, 0.05, 2.38), 0.015, 0.18, STEEL, segments=10)  # antenna


def eyes(p):
    for sx in (-1, 1):
        p.sphere((sx * 0.12, -0.315, 2.0), (0.105, 0.03, 0.105), EYE, segments=20, rings=10)
    p.sphere((0.18, 0.05, 2.48), 0.035, EYE, segments=12, rings=8)  # the antenna's bulb


def halo(p):
    for sx in (-1, 1):
        p.sphere((sx * 0.12, -0.3, 2.0), (0.14, 0.02, 0.14), HALO, segments=20, rings=8)


def steam(p):
    for x, z, r in ((-0.3, 2.12, 0.09), (-0.38, 2.28, 0.12), (-0.3, 2.45, 0.1)):
        p.sphere((x, 0.36, z), r, SMOKE, segments=14, rings=8)


def upper_arm(p, sx):
    elbow, _ = ARMS["guard"][sx]
    p.capsule(SHOULDER[sx], elbow, 0.085, STEEL, segments=14)


def forearm(p, sx):
    elbow, fist = (Vector(c) for c in ARMS["guard"][sx])
    p.capsule(tuple(elbow), tuple(fist), 0.11, STEEL_DARK, radius_end=0.12, segments=16)
    p.sphere(tuple(elbow), 0.1, STEEL_DARK, segments=16, rings=10)
    d = (fist - elbow).normalized()
    rot = tuple(d.to_track_quat('Z', 'Y').to_euler())
    p.cylinder(tuple(fist - d * 0.12), 0.14, 0.08, STEEL_LIGHT, rot=rot, segments=16)  # cuff
    p.box(tuple(fist + d * 0.06), (0.36, 0.36, 0.38), GLOVE, bevel=0.1, rot=rot)
    p.box(tuple(fist + d * 0.25), (0.3, 0.08, 0.04), GLOVE_DARK, bevel=0.02, rot=rot)  # knuckle ridge


def fist_glow(p, sx):
    """The rehearsal's light on a fist (L.4b, D9): a chamfered shell a little over the glove, with its knuckle ridge;
    hidden until the opponent shows a phrase, then lit in the rehearsal's colour."""
    elbow, fist = (Vector(c) for c in ARMS["guard"][sx])
    d = (fist - elbow).normalized()
    rot = tuple(d.to_track_quat('Z', 'Y').to_euler())
    p.box(tuple(fist + d * 0.06), (0.42, 0.42, 0.44), FIST_GLOW, bevel=0.12, rot=rot)
    p.box(tuple(fist + d * 0.29), (0.32, 0.1, 0.05), FIST_GLOW_RIDGE, bevel=0.02, rot=rot)


# ---- the damage looks (L.4a) ------------------------------------------------------------------------------------------
WIRE_TIP = (-0.37, -0.47, 1.09)  # where the sparks fly from (the red wire's end)


def dented(p):
    """Below 80%: the chest plate hangs off one rivet, scratches on the left shoulder pad."""
    p.box((0.05, -0.36, 1.37), (0.56, 0.045, 0.32), STEEL, bevel=0.04, rot=(0, 0.3, 0))
    p.sphere((-0.2, -0.392, 1.48), 0.034, STEEL_LIGHT, segments=12, rings=8)  # the rivet it hangs from
    p.box((0.22, -0.39, 1.26), (0.14, 0.02, 0.05), RUST, bevel=0.012, rot=(0, 0.3, 0))  # rust under its corner
    for k, (x, z) in enumerate(((0.56, 1.7), (0.6, 1.64), (0.66, 1.6))):
        p.box((x, -0.218, z), (0.16 - 0.03 * k, 0.012, 0.014), GLINT, bevel=0.005, segments=1, rot=(0, 0.55, 0))


def dented_head(p):
    """Below 80%: a dent in the bucket and its rim bent up at the front."""
    p.box((-0.2, -0.285, 2.16), (0.13, 0.03, 0.09), STEEL_DARK, bevel=0.012, rot=(0, 0.5, 0))
    p.box((-0.22, -0.32, 2.3), (0.26, 0.06, 0.06), STEEL_DARK, bevel=0.02, rot=(0.45, 0, 0.2))


def angry(p):
    """Below 60%: heavy lids slanting down to the middle over the eyes, and a crack across the visor."""
    for sx in (-1, 1):
        p.box((sx * 0.13, -0.357, 2.085), (0.27, 0.03, 0.085), STEEL_DARK, bevel=0.015, rot=(0, -sx * 0.5, 0))
    for (x0, z0), (x1, z1) in (((-0.22, 1.93), (-0.12, 1.97)), ((-0.12, 1.97), (-0.05, 1.92)), ((-0.05, 1.92), (0.04, 1.95))):
        mid = ((x0 + x1) / 2, -0.302, (z0 + z1) / 2)
        length = ((x1 - x0) ** 2 + (z1 - z0) ** 2) ** 0.5
        p.box(mid, (length + 0.01, 0.012, 0.012), GLINT, bevel=0.004, segments=1, rot=(0, -math.atan2(z1 - z0, x1 - x0), 0))


def torn(p):
    """Below 35%: a panel torn open low on the right of the chest, two wires hanging out of the dark hole."""
    p.box((-0.3, -0.296, 1.2), (0.22, 0.02, 0.17), VISOR, bevel=0.01, segments=1)
    p.box((-0.3, -0.33, 1.09), (0.22, 0.03, 0.12), STEEL, bevel=0.015, rot=(0.75, 0, 0.12))  # the flap, bent down
    p.capsule((-0.33, -0.3, 1.22), WIRE_TIP, 0.018, WIRE_RED, segments=10)
    p.capsule((-0.26, -0.3, 1.24), (-0.21, -0.45, 1.13), 0.018, WIRE_YELLOW, segments=10)
    for tip in (WIRE_TIP, (-0.21, -0.45, 1.13)):
        p.sphere(tip, 0.024, STEEL_LIGHT, segments=10, rings=6)  # the bare copper ends


def sparks(p):
    """The sparks the red wire throws: a small star, flat, facing the hero (crackled by the game)."""
    x, y, z = WIRE_TIP
    p.star(WIRE_TIP, (0.13, 0.035), SPARK, points=12)
    p.star((x, y - 0.004, z), (0.07, 0.02), GLINT, points=12)
    p.star((x - 0.09, y - 0.002, z - 0.07), (0.05, 0.015), SPARK, points=8)  # a stray spark flying off


DAMAGE = [  # stage: below this fraction of its life, these pieces show (and from an angry stage on, the eyes burn)
    {"lifeBelow": 0.8, "pieces": ["RebiteDamageDent", "RebiteDamageDentHead"], "angry": False},
    {"lifeBelow": 0.6, "pieces": ["RebiteDamageAngry"], "angry": True},
    {"lifeBelow": 0.35, "pieces": ["RebiteDamageTorn", "RebiteSparks"], "angry": True},
]

# Piece: (name, file, builder, pivot (concept frame), parent)
PIECES = [
    ("RebiteBody", "rebite_body", body, (0.0, 0.0, 0.0), None),
    ("RebiteTorso", "rebite_torso", torso, WAIST, "RebiteBody"),
    ("RebiteHead", "rebite_head", head, NECK, "RebiteTorso"),
    ("RebiteEyes", "rebite_eyes", eyes, NECK, "RebiteHead"),
    ("RebiteHalo", "rebite_halo", halo, EYES_CENTRE, "RebiteHead"),
    ("RebiteSteam", "rebite_steam", steam, PIPE_TOP, "RebiteTorso"),
] + [
    (f"RebiteUpperArm{SIDE_NAME[sx]}", f"rebite_upper_arm_{SIDE_NAME[sx].lower()}", lambda p, sx=sx: upper_arm(p, sx),
     SHOULDER[sx], "RebiteTorso") for sx in (-1, 1)
] + [
    (f"RebiteForearm{SIDE_NAME[sx]}", f"rebite_forearm_{SIDE_NAME[sx].lower()}", lambda p, sx=sx: forearm(p, sx),
     ARMS["guard"][sx][0], f"RebiteUpperArm{SIDE_NAME[sx]}") for sx in (-1, 1)
] + [
    (f"RebiteFistGlow{SIDE_NAME[sx]}", f"rebite_punho_brilho_{SIDE_NAME[sx].lower()}", lambda p, sx=sx: fist_glow(p, sx),
     ARMS["guard"][sx][1], f"RebiteForearm{SIDE_NAME[sx]}") for sx in (-1, 1)
] + [
    ("RebiteDamageDent", "rebite_dano_placa", dented, WAIST, "RebiteTorso"),
    ("RebiteDamageDentHead", "rebite_dano_balde", dented_head, NECK, "RebiteHead"),
    ("RebiteDamageAngry", "rebite_dano_raiva", angry, NECK, "RebiteHead"),
    ("RebiteDamageTorn", "rebite_dano_fios", torn, WAIST, "RebiteTorso"),
    ("RebiteSparks", "rebite_faiscas", sparks, WIRE_TIP, "RebiteTorso"),
]

C = Matrix(((-1, 0, 0), (0, 0, 1), (0, -1, 0)))  # Blender -> Unity, as simple_mesh.to_unity


def unity_point(concept):
    return [round(c, 5) for c in simple_mesh.to_unity(tuple(Vector(concept) * S))]


def unity_rotation(rotation):
    """A Blender rotation matrix as the same rotation in Unity's frame, quaternion (x, y, z, w)."""
    q = (C @ rotation @ C.inverted()).to_quaternion()
    return [round(q.x, 6), round(q.y, 6), round(q.z, 6), round(q.w, 6)]


def pose_rotations(pose):
    """Local rotations of the moving pieces in `pose`, relative to the guard the meshes were built in."""
    out = [{"piece": "RebiteTorso", "rotation": unity_rotation(Euler(TORSO_TURN[pose]).to_matrix())}]
    for sx in (-1, 1):
        shoulder = Vector(SHOULDER[sx])
        (e0, f0), (e1, f1) = ((Vector(a), Vector(b)) for a, b in (ARMS["guard"][sx], ARMS[pose][sx]))
        upper = (e0 - shoulder).rotation_difference(e1 - shoulder).to_matrix()
        fore_world = (upper @ (f0 - e0)).rotation_difference(f1 - e1).to_matrix() @ upper
        fore_local = upper.inverted() @ fore_world
        out.append({"piece": f"RebiteUpperArm{SIDE_NAME[sx]}", "rotation": unity_rotation(upper)})
        out.append({"piece": f"RebiteForearm{SIDE_NAME[sx]}", "rotation": unity_rotation(fore_local)})
    return out


def main():
    pecas.check_blender()
    scripts = [os.path.join(HERE, "rebite.py"), os.path.join(HERE, "pecas.py"), os.path.join(pecas.KIT, "simple_mesh.py")]
    total = 0
    rig = []
    for name, file_name, build, pivot, parent in PIECES:
        piece = Piece(scale=S, pivot=pivot)
        build(piece)
        total += pecas.export(piece, name, file_name, PALETTE, COLOR, BUDGET, {}, scripts, TAG)
        rig.append({"name": name, "file": file_name, "parent": parent or "", "pivot": unity_point(pivot)})
    poses = [{"name": pose, "standAt": round(STAND_AT[pose], 5), "rotations": pose_rotations(pose)}
             for pose in POSES]
    data = {"format": "blowsperminute.rig/1", "name": "Rebite", "scale": S,
            "generator": {"scripts": [os.path.basename(s) for s in scripts], "sourceSha256": simple_mesh.source_hash(scripts),
                          "blender": bpy.app.version_string},
            "pieces": rig, "poses": poses, "damage": DAMAGE}
    with open(os.path.join(pecas.OUT, "rebite_rig.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(data, indent=1, sort_keys=False) + "\n")
    print(f"[{TAG}] {len(PIECES)} pieces, {total} triangles in all; rig with {len(poses)} poses")


if __name__ == "__main__":
    pecas.run(main, TAG)
