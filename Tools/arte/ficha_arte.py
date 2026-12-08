"""Concept renders for the game's art sheet (L.1, decision D2): the first opponent, the two boss options, the wrapped
hands seen from the eyes and the ring with its light and crowd.

Run (Blender 5.3, Git Bash):
    "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/arte/ficha_arte.py -- <out>

Writes PNGs to <out> (see SHOTS at the end). Concept art for a decision card, in the studio's sticker look: EEVEE, two
tones with a hard edge and a highlight through Shader-to-RGB, shadows leaning to purple, an ink outline by inverted hull,
no specular. Toon materials, outline and primitives come from the studio cast package (bibopzi_conceitos.py, which a game
may import); the hands and the crowd are the cast's own mesh data (out/*.json), read, never copied. Nothing here is read
by the game and nothing is AI generated. The opponents are built at concept scale (about 2.3 units tall) and shrunk
into the ring, where one unit is a metre of the cast's world (the hero is 0.79 m tall).
"""

import json
import math
import os
import sys

import bpy
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
CAST = os.environ.get("STUDIOCAST_BLENDER") or os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiocast", "Tools~", "blender"))
sys.path.insert(0, CAST)
import bibopzi_conceitos as bc  # noqa: E402

OUT = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "."
ONLY = sys.argv[sys.argv.index("--") + 2:] if "--" in sys.argv else []

hexc = bc.hexc

# ---- palette (sRGB). Villains cold and dark with one warm accent; what hits is orange; the hero is teal and cream. ----
STEEL_DARK = hexc("343d57")
STEEL = hexc("56617f")
STEEL_LIGHT = hexc("8e98b4")
RUST = hexc("7d5446")
VISOR = hexc("1b1a2b")
GLOVE = hexc("ff6a1f")         # the threat's colour: every fist that hits
EYE_IDLE = hexc("7fd3ee")      # cold, calm
EYE_HOT = hexc("ffc83a")       # lit for the wind-up
BRASS = hexc("c99a3a")         # the boss's crown, dull: gold stays for prizes
SMOKE = hexc("9d97ad")
HERO_BODY = hexc("1e9e8c")     # the cast's stand-in paint
WRAP = hexc("27b39e")          # the wraps take the paint the player swaps (GDD 7.1): here the factory teal, lighter
WRAP_SEAM = hexc("17786a")
WRAP_EDGE = hexc("f4ede1")     # a cream edge stripe closes the wrap
CANVAS = hexc("c9c0d6")
CANVAS_MARK = hexc("aea2c2")
APRON = hexc("4b4363")
ROPES = (hexc("a24b58"), hexc("e6dfd3"), hexc("4d5d91"))
POST = hexc("4f4c66")
PAD = hexc("8b4552")
ARENA = hexc("17142a")
LAMP = hexc("fff0c8")
CROWD_PAINTS = ("4fc46a", "ff46a0", "4c78f0", "ffb13d", "1e9e8c", "b06cf0", "f05a4c", "38b6d8")
SPARK = hexc("fff4b0")

OUTLINE_SCALE = 0.5  # the opponents are shrunk by this in the ring; their hull shrinks with them


def lin(c):
    return bc.lin(c)


def desat(rgb, amount, darken=1.0):
    """`amount` of the saturation kept (the background keeps 60 to 70%), optionally darker."""
    grey = 0.3 * rgb[0] + 0.59 * rgb[1] + 0.11 * rgb[2]
    return tuple((grey + (v - grey) * amount) * darken for v in rgb)


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bc._mats.clear()
    scene = bpy.context.scene
    engines = [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if 'BLENDER_EEVEE_NEXT' in engines else 'BLENDER_EEVEE'
    scene.view_settings.view_transform = 'Standard'
    scene.render.image_settings.file_format = 'PNG'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 64
    return scene


def toon(name, rgb):
    return bc.toon(name, rgb)


def flat(name, rgb):
    return bc.flat(name, rgb)


def group(objs, name):
    root = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(root)
    for o in objs:
        if o.parent is None:
            o.parent = root
    return root


def collect(build, *args):
    """Run a builder and return the objects it added."""
    before = set(bpy.context.scene.objects)
    build(*args)
    return [o for o in bpy.context.scene.objects if o not in before]


def joint_chain(points, r, mat, r_end=None):
    for a, b in zip(points, points[1:]):
        bc.capsule(a, b, r, mat, r1=r_end)


# ---- opponent 1: the rookie ("Rebite"). A scrap bucket head, a V torso, big orange fists. ------------------------------

def rookie(state):
    """state: 'guard' (eyes calm), 'wind' (right fist drawn back, eyes lit), 'punch' (right fist thrown at the camera)."""
    dark, mid, light = toon("steel_dark", STEEL_DARK), toon("steel", STEEL), toon("steel_light", STEEL_LIGHT)
    glove, rust = toon("glove", GLOVE), toon("rust", RUST)
    eye_rgb = EYE_HOT if state in ("wind", "punch") else EYE_IDLE
    eye = flat("eye_" + state, eye_rgb)
    visor, white = flat("visor", VISOR), flat("glint", (1, 1, 1))
    # legs and feet: wide stance, bent knees
    for sx in (-1, 1):
        hip, knee, foot = Vector((sx * 0.24, 0, 0.78)), Vector((sx * 0.33, -0.08, 0.44)), Vector((sx * 0.34, 0.02, 0.16))
        joint_chain([hip, knee, foot], 0.095, mid)
        bc.sphere(knee, 0.12, dark)
        bc.box((foot.x, foot.y - 0.07, 0.1), (0.32, 0.48, 0.2), dark, bevel=0.06)
        bc.box((foot.x, foot.y - 0.3, 0.1), (0.3, 0.05, 0.14), light, bevel=0.02, outline=0.012)  # toe cap
    # hips, belt (the muay thai shorts' band) and the V torso
    bc.box((0, 0, 0.86), (0.66, 0.44, 0.24), dark, bevel=0.07)
    bc.box((0, 0, 0.98), (0.72, 0.48, 0.07), toon("belt", hexc("a63d2c")), bevel=0.025, outline=0.014)
    twist = {"guard": 0.0, "wind": 0.42, "punch": -0.3}[state]
    torso = collect(_rookie_torso, dark, mid, light, rust, eye, visor, white, glove, state)
    pivot = group(torso, "torso")
    pivot.location = (0, 0, 0)
    pivot.rotation_euler = (0.05 if state == "wind" else -0.06 if state == "punch" else 0.0, 0, twist)


def _rookie_torso(dark, mid, light, rust, eye, visor, white, glove, state):
    bc.box((0, 0, 1.34), (1.08, 0.6, 0.72), dark, bevel=0.1, taper=0.66)
    bc.box((0, -0.29, 1.42), (0.58, 0.08, 0.34), mid, bevel=0.05, outline=0.014)  # chest plate
    rivet = flat("rivet", STEEL_LIGHT)
    for x in (-0.23, 0.23):
        for z in (1.31, 1.53):
            bc.sphere((x, -0.335, z), 0.028, rivet, outline=0)
    bc.box((0.33, -0.27, 1.17), (0.2, 0.05, 0.15), rust, bevel=0.02, rot=(0, 0.25, 0), outline=0.012)  # patch
    for z in (1.13, 1.21):
        bc.sphere((0.33 + (z - 1.17) * 0.25, -0.3, z), 0.02, rivet, outline=0)
    # exhaust pipes on the back: a secondary detail that also breaks the silhouette
    for sx in (-1, 1):
        bc.cylinder((sx * 0.24, 0.3, 1.74), 0.055, 0.34, mid)
    # neck and head: a dented bucket, wider at the top, with a dark visor and big eyes
    bc.cylinder((0, 0, 1.73), 0.12, 0.14, dark)
    bc.box((0, 0, 2.0), (0.64, 0.56, 0.5), mid, bevel=0.12, taper=0.86)
    bc.box((0, 0, 2.27), (0.7, 0.62, 0.07), dark, bevel=0.03)  # the bucket's rim
    bc.box((0, -0.27, 1.99), (0.5, 0.06, 0.26), visor, bevel=0.04, outline=0.012)
    big = state in ("wind", "punch")
    for sx in (-1, 1):
        ex = sx * 0.12
        if big:
            bc.sphere((ex, -0.3, 2.0), (0.14, 0.02, 0.14), flat("eye_halo", desat(EYE_HOT, 0.9, 0.75)), outline=0)
        bc.sphere((ex, -0.315, 2.0), (0.105, 0.03, 0.105), eye, outline=0)
        bc.sphere((ex - 0.03, -0.345, 2.035), (0.03, 0.01, 0.03), white, outline=0)
        # brows: steel plates sloping down to the middle, the villain's frown
        bc.box((sx * 0.14, -0.31, 2.14), (0.2, 0.05, 0.05), light, bevel=0.015, rot=(0, -sx * 0.42, 0), outline=0.012)
    for z in (1.87, 1.9):  # mouth grille
        bc.box((0, -0.29, z), (0.2, 0.03, 0.012), flat("grille", desat(STEEL_LIGHT, 1.0, 0.85)), bevel=0.004, outline=0)
    bc.cylinder((0.18, 0.05, 2.38), 0.015, 0.18, mid, outline=0.01)  # antenna
    bc.sphere((0.18, 0.05, 2.48), 0.035, eye, outline=0.01)
    # shoulders: square pads with a rivet
    for sx in (-1, 1):
        bc.box((sx * 0.62, 0, 1.64), (0.34, 0.42, 0.3), mid, bevel=0.07, rot=(0, sx * 0.22, 0))
        bc.sphere((sx * 0.68, -0.21, 1.68), 0.03, rivet, outline=0)
    # arms: guard fists in front of the face; the wind-up and the punch move the right arm (blender -X)
    arms = {
        "guard": {1: ((0.68, -0.28, 1.18), (0.3, -0.6, 1.66)), -1: ((-0.68, -0.28, 1.18), (-0.3, -0.6, 1.66))},
        "wind": {1: ((0.66, -0.36, 1.2), (0.26, -0.62, 1.68)), -1: ((-0.98, 0.3, 1.3), (-0.92, 0.42, 1.78))},
        "punch": {1: ((0.66, -0.3, 1.2), (0.3, -0.58, 1.64)), -1: ((-0.42, -0.62, 1.32), (-0.1, -1.25, 1.08))},
    }[state]
    for sx in (-1, 1):
        sho = Vector((sx * 0.62, 0, 1.55))
        elb, fist = Vector(arms[sx][0]), Vector(arms[sx][1])
        bc.capsule(sho, elb, 0.085, mid)
        bc.capsule(elb, fist, 0.11, dark, r1=0.12)
        bc.sphere(elb, 0.1, dark)
        d = (fist - elb).normalized()
        rot = d.to_track_quat('Z', 'Y').to_euler()
        cuff = fist - d * 0.12
        bc.cylinder(tuple(cuff), 0.14, 0.08, light, rot=tuple(rot))
        g = bc.box(tuple(fist + d * 0.06), (0.36, 0.36, 0.38), glove, bevel=0.1, rot=tuple(rot))
        # knuckle ridge on the glove's face
        bc.box(tuple(fist + d * 0.25), (0.3, 0.08, 0.04), toon("glove_dark", desat(GLOVE, 1.0, 0.8)), bevel=0.02,
               rot=tuple(rot), outline=0.012)
    if state == "wind":  # a puff of steam from the pipes: the wind-up is also seen from behind the head
        for k, (x, z, r) in enumerate(((-0.3, 2.12, 0.09), (-0.38, 2.28, 0.12), (-0.3, 2.45, 0.1))):
            bc.sphere((x, 0.36, z), r, toon("smoke", SMOKE), outline=0.012)


# ---- boss, option A: the Scrap King himself, a junkyard compactor crowned with his own bolts --------------------------

def king(state="guard"):
    dark, mid, light = toon("steel_dark", STEEL_DARK), toon("steel", STEEL), toon("steel_light", STEEL_LIGHT)
    rust, brass, glove = toon("rust", RUST), toon("brass", BRASS), toon("glove", GLOVE)
    eye = flat("eye_" + state, EYE_HOT if state == "wind" else EYE_IDLE)
    visor, white, rivet = flat("visor", VISOR), flat("glint", (1, 1, 1)), flat("rivet", STEEL_LIGHT)
    # tracks
    for sx in (-1, 1):
        bc.box((sx * 0.62, 0, 0.22), (0.42, 1.25, 0.42), dark, bevel=0.15)
        for y in (-0.4, 0.0, 0.4):
            bc.cylinder((sx * 0.84, y, 0.22), 0.15, 0.04, light, rot=(0, math.pi / 2, 0), outline=0.01)
    # the compactor body: wide, a little wider at the top
    bc.box((0, 0, 1.12), (1.7, 1.1, 1.24), mid, bevel=0.1, taper=0.88)
    bc.box((0.52, -0.53, 1.42), (0.32, 0.06, 0.24), rust, bevel=0.03, rot=(0, -0.2, 0), outline=0.012)  # patches
    bc.box((-0.6, -0.5, 0.74), (0.26, 0.06, 0.2), rust, bevel=0.03, rot=(0, 0.3, 0), outline=0.012)
    for x, z in ((0.4, 1.52), (0.64, 1.32), (-0.7, 0.8), (-0.5, 0.68)):
        bc.sphere((x, -0.565, z), 0.025, rivet, outline=0)
    # the press mouth: a dark slot with steel teeth top and bottom, the jaw open
    bc.box((0, -0.53, 0.92), (1.22, 0.1, 0.34), visor, bevel=0.04, outline=0.014)
    for k in range(7):
        x = -0.48 + k * 0.16
        bc.box((x, -0.585, 1.04), (0.1, 0.05, 0.09), light, bevel=0.015, outline=0.008)
        bc.box((x + 0.08 if k < 6 else x, -0.585, 0.8), (0.1, 0.05, 0.09), light, bevel=0.015, outline=0.008)
    # eyes in round sockets and a heavy frown
    for sx in (-1, 1):
        ex = sx * 0.34
        bc.cylinder((ex, -0.55, 1.46), 0.2, 0.06, dark, rot=(math.pi / 2, 0, 0), outline=0.014)
        bc.sphere((ex, -0.59, 1.46), (0.16, 0.03, 0.16), eye, outline=0)
        bc.sphere((ex - 0.05, -0.62, 1.51), (0.045, 0.01, 0.045), white, outline=0)
        bc.box((sx * 0.36, -0.6, 1.68), (0.42, 0.08, 0.09), dark, bevel=0.02, rot=(0, -sx * 0.32, 0), outline=0.012)
    # the crown: a brass band with bolts standing up
    bc.box((0, -0.02, 1.86), (0.9, 0.62, 0.12), brass, bevel=0.04)
    for k in range(5):
        x = -0.34 + k * 0.17
        h = 0.22 if k in (0, 4) else 0.3 if k in (1, 3) else 0.4
        bc.cylinder((x, -0.25, 1.92 + h / 2), 0.04, h, brass, outline=0.012)
        bc.cylinder((x, -0.25, 1.92 + h + 0.03), 0.075, 0.07, brass, outline=0.012)  # the bolt's head
    # the chimney and a puff of smoke (he fumes when angry)
    bc.cylinder((0.58, 0.3, 1.95), 0.09, 0.42, dark)
    for x, z, r in ((0.62, 2.28, 0.12), (0.76, 2.46, 0.16), (0.68, 2.7, 0.13)):
        bc.sphere((x, 0.32, z), r, toon("smoke", SMOKE), outline=0.014)
    # piston arms with press-plate fists
    for sx in (-1, 1):
        sho = Vector((sx * 0.86, 0, 1.38))
        bc.cylinder(tuple(sho), 0.16, 0.14, dark, rot=(0, math.pi / 2, 0))
        elb = Vector((sx * 1.12, -0.3, 1.05))
        fist = Vector((sx * 1.02, -0.8, 1.0)) if not (state == "wind" and sx < 0) else Vector((-1.25, 0.25, 1.5))
        bc.capsule(sho, elb, 0.09, light)
        bc.capsule(elb, fist, 0.1, mid)
        bc.sphere(elb, 0.11, dark)
        d = (fist - elb).normalized()
        rot = tuple(d.to_track_quat('Z', 'Y').to_euler())
        bc.box(tuple(fist + d * 0.1), (0.5, 0.48, 0.34), glove, bevel=0.08, rot=rot)
        for k in (-1, 1):  # hazard grooves on the plate
            bc.box(tuple(fist + d * 0.28 + Vector((k * 0.1, 0, 0))), (0.06, 0.4, 0.04),
                   toon("glove_dark", desat(GLOVE, 1.0, 0.8)), bevel=0.01, rot=rot, outline=0.008)


# ---- boss, option B: the King's armour, a scrap boxer he drives from a cockpit in its chest -----------------------------

def armour(state="guard"):
    dark, mid, light = toon("steel_dark", STEEL_DARK), toon("steel", STEEL), toon("steel_light", STEEL_LIGHT)
    rust, brass, glove = toon("rust", RUST), toon("brass", BRASS), toon("glove", GLOVE)
    eye = flat("eye_" + state, EYE_HOT if state == "wind" else EYE_IDLE)
    visor, white, rivet = flat("visor", VISOR), flat("glint", (1, 1, 1)), flat("rivet", STEEL_LIGHT)
    for sx in (-1, 1):
        hip, knee, foot = Vector((sx * 0.3, 0, 0.92)), Vector((sx * 0.42, -0.1, 0.52)), Vector((sx * 0.44, 0.02, 0.18))
        bc.capsule(hip, knee, 0.11, mid)
        bc.box(tuple((knee + foot) / 2), (0.3, 0.3, 0.42), dark, bevel=0.06)
        bc.box((foot.x, foot.y - 0.08, 0.11), (0.36, 0.56, 0.22), dark, bevel=0.06)
        bc.box((knee.x, knee.y - 0.1, knee.z), (0.22, 0.12, 0.2), rust, bevel=0.03, outline=0.012)
    bc.box((0, 0, 1.0), (0.78, 0.48, 0.28), dark, bevel=0.07)
    # torso: a big V with jagged shoulders
    bc.box((0, 0, 1.55), (1.32, 0.74, 0.9), mid, bevel=0.1, taper=0.6)
    for sx in (-1, 1):
        bc.box((sx * 0.8, 0, 1.92), (0.46, 0.56, 0.34), dark, bevel=0.06, rot=(0, sx * 0.3, 0))
        for k in range(3):  # spikes: the villain's corners
            bpy.ops.mesh.primitive_cone_add(vertices=4, radius1=0.09, radius2=0.0, depth=0.26,
                                            location=(sx * (0.66 + k * 0.14), 0, 2.16 - k * 0.05),
                                            rotation=(0, sx * (0.35 + k * 0.25), math.pi / 4))
            bc.finish(bpy.context.object, light, outline=0.012, smooth=False)
    # the cockpit: the King's small face behind a dark glass, his crown poking out
    bc.cylinder((0, -0.36, 1.58), 0.29, 0.08, dark, rot=(math.pi / 2, 0, 0))
    bc.sphere((0, -0.39, 1.58), (0.24, 0.04, 0.24), flat("glass", hexc("2d3c58")), outline=0)
    bc.box((0, -0.42, 1.55), (0.3, 0.04, 0.18), toon("king_face", STEEL), bevel=0.03, outline=0.01)
    for sx in (-1, 1):
        bc.sphere((sx * 0.07, -0.445, 1.58), (0.045, 0.012, 0.045), eye, outline=0)
        bc.box((sx * 0.075, -0.445, 1.64), (0.08, 0.02, 0.025), flat("brow_k", VISOR), bevel=0.006,
               rot=(0, sx * 0.35, 0), outline=0)
    for k in range(3):
        bc.cylinder((-0.08 + k * 0.08, -0.42, 1.7 + (0.03 if k == 1 else 0)), 0.02, 0.08, brass, outline=0.008)
    # head: a small helmet with a bolt crest and slit eyes
    bc.box((0, -0.02, 2.24), (0.46, 0.46, 0.38), dark, bevel=0.1)
    bc.box((0, -0.23, 2.24), (0.36, 0.05, 0.1), visor, bevel=0.02, outline=0.012)
    for sx in (-1, 1):
        bc.box((sx * 0.09, -0.26, 2.24), (0.12, 0.02, 0.05), eye, bevel=0.01, rot=(0, sx * 0.2, 0), outline=0)
    for k in range(4):
        bc.cylinder((0, 0.12 - k * 0.1, 2.48 + (0.05 if k in (1, 2) else 0)), 0.035, 0.16, brass, outline=0.01)
    # arms: long, huge orange gloves in guard
    for sx in (-1, 1):
        sho = Vector((sx * 0.78, 0, 1.82))
        elb = Vector((sx * 0.9, -0.35, 1.32))
        fist = Vector((sx * 0.68, -0.78, 1.72)) if not (state == "wind" and sx < 0) else Vector((-1.1, 0.2, 1.9))
        bc.capsule(sho, elb, 0.1, light)
        bc.capsule(elb, fist, 0.13, mid, r1=0.15)
        bc.sphere(elb, 0.13, dark)
        d = (fist - elb).normalized()
        rot = tuple(d.to_track_quat('Z', 'Y').to_euler())
        bc.box(tuple(fist + d * 0.08), (0.46, 0.46, 0.48), glove, bevel=0.13, rot=rot)
        bc.box(tuple(fist + d * 0.32), (0.38, 0.1, 0.05), toon("glove_dark", desat(GLOVE, 1.0, 0.8)), bevel=0.02,
               rot=rot, outline=0.012)
        bc.sphere((sx * 0.84, -0.22, 1.98), 0.035, rivet, outline=0)


BUILDERS = {"rookie": rookie, "king": king, "armour": armour}


# ---- concept shots: the figure alone at 3/4, transparent background ----------------------------------------------------

def sun(scene, from_dir, energy=3.2):
    s = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN'))
    scene.collection.objects.link(s)
    s.data.energy = energy
    s.data.use_shadow = False
    s.rotation_euler = (-Vector(from_dir)).to_track_quat('-Z', 'Y').to_euler()


def ortho_camera(scene, position, target, scale):
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = scale
    cam.location = position
    cam.rotation_euler = (Vector(target) - Vector(position)).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam


def concept(path, who, state, silhouette=False, size=(800, 1000), scale=3.4, height=1.25, cam=(-2.6, -7.0, 2.4)):
    scene = reset()
    scene.render.film_transparent = True
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.image_settings.color_mode = 'RGBA'
    BUILDERS[who](state)
    # contact shadow: a flat purple-grey ellipse under the feet
    bpy.ops.mesh.primitive_cylinder_add(vertices=48, radius=1.0, depth=0.005, location=(0, 0, 0.003))
    shadow = bpy.context.object
    shadow.scale = (1.15 if who == "king" else 0.85, 0.75, 1)
    shadow.data.materials.append(flat("contact", hexc("6b6283")))
    if silhouette:
        ink = flat("sil", bc.INK)
        bpy.context.view_layer.material_override = ink
        shadow.hide_render = True
    sun(scene, (-3, -4, 6))
    ortho_camera(scene, cam, (0, 0, height), scale)
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("[ficha]", path)


# ---- the cast's mesh data (hands, crowd) ---------------------------------------------------------------------------

C = Matrix(((-1, 0, 0), (0, 0, -1), (0, 1, 0)))  # unity -> blender, the figure looking -Y


def load_cast(name, materials_for):
    """A mesh from the cast's out/<name>.json with one material per palette entry, chosen by `materials_for(entry)`."""
    with open(os.path.join(CAST, "out", name + ".json"), encoding="utf-8") as f:
        d = json.load(f)
    n = d["vertexCount"]
    pos, nor, idx, uv = d["positions"], d["normals"], d["indices"], d["uv"]
    mesh = bpy.data.meshes.new(d["name"])
    mesh.from_pydata([(-pos[3 * i], -pos[3 * i + 2], pos[3 * i + 1]) for i in range(n)], [],
                     [(idx[3 * i], idx[3 * i + 2], idx[3 * i + 1]) for i in range(len(idx) // 3)])
    mesh.normals_split_custom_set_from_vertices([(-nor[3 * i], -nor[3 * i + 2], nor[3 * i + 1]) for i in range(n)])
    layer = mesh.uv_layers.new(name="UVMap")
    for loop in mesh.loops:
        v = loop.vertex_index
        layer.data[loop.index].uv = (uv[2 * v], uv[2 * v + 1])
    slots = {}
    for p in mesh.polygons:
        entry = d["palette"][d["colors"][p.vertices[0]]]["name"]
        if entry not in slots:
            slots[entry] = len(slots)
            mesh.materials.append(materials_for(d["palette"][d["colors"][p.vertices[0]]]))
        p.material_index = slots[entry]
    obj = bpy.data.objects.new(d["name"], mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def outline(obj, thickness):
    """The cast meshes carry several materials: the hull's offset runs past them all and clamps to the ink slot."""
    count = len(obj.data.materials)
    obj.data.materials.append(bc.ink())
    mod = obj.modifiers.new("outline", 'SOLIDIFY')
    mod.thickness = thickness
    mod.offset = 1
    mod.use_flip_normals = True
    mod.material_offset = count
    mod.use_rim = False


def palette_colour(entry, body, accent):
    if entry["tint"]:
        return body
    if entry["accent"]:
        return accent
    r, g, b = entry["linear"]
    return tuple(((v ** (1 / 2.4)) * 1.055 - 0.055) if v > 0.0031308 else v * 12.92 for v in (r, g, b))


def wrap_material():
    """Hand wraps by the cast's UV0 (u around the arm, v along it, v = (metres from the wrist + 0.25) / 0.38): cloth in
    the paint wound at a slant with darker seams, a cream edge stripe near the cuff, the paint's body beyond it.
    Same toon steps as the cast's toon material: shadow, light and highlight, with hard edges."""
    if "wrap" in bc._mats:
        return bc._mats["wrap"]
    m = bpy.data.materials.new("wrap")
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    N, L = nt.nodes.new, nt.links.new
    diff, s2r = N("ShaderNodeBsdfDiffuse"), N("ShaderNodeShaderToRGB")
    level = N("ShaderNodeValToRGB")
    level.color_ramp.interpolation = 'CONSTANT'
    e = level.color_ramp.elements
    e[0].position, e[0].color = 0.0, (0, 0, 0, 1)
    e[1].position, e[1].color = 0.28, (0.5, 0.5, 0.5, 1)
    e.new(0.86).color = (1, 1, 1, 1)
    L(diff.outputs[0], s2r.inputs[0])
    L(s2r.outputs[0], level.inputs[0])

    def tones(rgb):
        ramp = N("ShaderNodeValToRGB")
        ramp.color_ramp.interpolation = 'CONSTANT'
        dark = tuple(v * f for v, f in zip(rgb, (0.66, 0.58, 0.74)))
        light = tuple(v + (1 - v) * 0.45 for v in rgb)
        el = ramp.color_ramp.elements
        el[0].position, el[0].color = 0.0, (*lin(dark), 1)
        el[1].position, el[1].color = 0.25, (*lin(rgb), 1)
        el.new(0.75).color = (*lin(light), 1)
        L(level.outputs[0], ramp.inputs[0])
        return ramp.outputs[0]

    uvn = N("ShaderNodeUVMap")
    uvn.uv_map = "UVMap"
    sep = N("ShaderNodeSeparateXYZ")
    L(uvn.outputs[0], sep.inputs[0])

    def math_node(op, a, b=None, value=None):
        node = N("ShaderNodeMath")
        node.operation = op
        if isinstance(a, float):
            node.inputs[0].default_value = a
        else:
            L(a, node.inputs[0])
        if b is not None:
            if isinstance(b, float):
                node.inputs[1].default_value = b
            else:
                L(b, node.inputs[1])
        return node.outputs[0]

    metres = math_node('MULTIPLY_ADD', sep.outputs[1], 0.38)
    metres.node.inputs[2].default_value = -0.25
    turns = math_node('ADD', math_node('MULTIPLY', metres, 34.0), math_node('MULTIPLY', sep.outputs[0], 1.6))
    seam = math_node('LESS_THAN', math_node('FRACT', turns), 0.16)
    stripe = math_node('MULTIPLY', math_node('GREATER_THAN', metres, -0.105), math_node('LESS_THAN', metres, -0.085))
    cloth = math_node('GREATER_THAN', metres, -0.085)

    def mix(fac, a, b):
        node = N("ShaderNodeMix")
        node.data_type = 'RGBA'
        L(fac, node.inputs[0])
        L(a, node.inputs[6])
        L(b, node.inputs[7])
        return node.outputs[2]

    wrapped = mix(seam, tones(WRAP), tones(WRAP_SEAM))
    colour = mix(stripe, tones(HERO_BODY), tones(WRAP_EDGE))
    colour = mix(cloth, colour, wrapped)
    em, out = N("ShaderNodeEmission"), N("ShaderNodeOutputMaterial")
    L(colour, em.inputs[0])
    L(em.outputs[0], out.inputs[0])
    bc._mats["wrap"] = m
    return m


def hero_materials(entry):
    if entry["name"] in ("body", "orange"):
        return wrap_material()
    return toon("cast_" + entry["name"], palette_colour(entry, HERO_BODY, WRAP))


def arm(side):
    hand = load_cast(f"bibopzi_hand_{side}", hero_materials)
    forearm = load_cast(f"bibopzi_forearm_{side}", hero_materials)
    for o in (hand, forearm):
        for p in o.data.polygons:
            p.use_smooth = True
        sub = o.modifiers.new("smooth", 'SUBSURF')  # rounds the toon terminator; the hull below follows it
        sub.levels = sub.render_levels = 2
        outline(o, 0.0028)
    return hand, forearm


def frame(along, back):
    z = Vector(along).normalized()
    y = (Vector(back) - z * z.dot(Vector(back))).normalized()
    return Matrix((y.cross(z), y, z)).transposed()


def to_blender(rotation, position):
    m = (C @ rotation @ C.inverted()).to_4x4()
    m.translation = C @ Vector(position)
    return m


# Seen from the eyes (Unity eye space: the eyes at the origin looking +Z, +Y up): per arm the wrist, the arm's
# direction, the back of the hand's direction and the wrist's bend. Left arms mirror the right ones.
GUARD = ((0.075, -0.165, 0.42), (-0.12, 0.9, 0.3), (1.0, 0.25, -0.45), 0.0)


def shifted(pose, by):
    return (tuple(p + d for p, d in zip(pose[0], by)),) + pose[1:]


PARRY = ((0.01, -0.07, 0.44), (-0.85, 0.42, 0.32), (0.15, 0.3, -1.0), 22.0)
MOMENTS = {
    # name: head offset (eye space), roll, pitch, right arm, left arm
    "guarda": ((0.0, 0.0, 0.0), 0.0, 0.0, GUARD, GUARD),
    "esquiva": ((-0.16, -0.03, 0.0), -12.0, 0.0, shifted(GUARD, (0.025, 0.0, 0.0)), shifted(GUARD, (-0.02, -0.012, 0.0))),
    "aparada": ((0.0, 0.0, 0.0), 0.0, 0.0, PARRY, shifted(GUARD, (0.0, -0.02, -0.03))),
}


def mirrored(p):
    return (-p[0], p[1], p[2])


def eyes_rig(eye, moment):
    """The head (an empty at the eye looking +Y) with the camera and both arms under it, in the cast's eye space."""
    head_off, roll, pitch, right, left = MOMENTS[moment]
    head = bpy.data.objects.new("head", None)
    bpy.context.scene.collection.objects.link(head)
    head.location = eye
    head.rotation_euler = (0, 0, math.pi)  # the cast's eye space looks -Y in blender; the ring is built along +Y
    for side, pose in (("right", right), ("left", left)):
        hand, forearm = arm(side)
        wrist, along, back, bend = pose
        if side == "left":
            wrist, along, back = mirrored(wrist), mirrored(along), mirrored(back)
        r = frame(along, back)
        at = Vector(head_off) + Vector(wrist)
        forearm.matrix_world = to_blender(r, at)
        hand.matrix_world = to_blender(r @ Matrix.Rotation(math.radians(bend), 3, 'X'), at)
        for o in (hand, forearm):
            o.parent = head
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    bpy.context.scene.collection.objects.link(cam)
    cam.data.sensor_fit = 'VERTICAL'
    cam.data.angle = math.radians(62.0)
    cam.data.clip_start = 0.02
    turn = Matrix.Rotation(math.radians(pitch), 3, 'X') @ Matrix.Rotation(math.radians(roll), 3, 'Z')
    z_cam = -(C @ (turn @ Vector((0.0, 0.0, 1.0))))
    y_cam = C @ (turn @ Vector((0.0, 1.0, 0.0)))
    m = Matrix((y_cam.cross(z_cam), y_cam, z_cam)).transposed().to_4x4()
    m.translation = C @ Vector(head_off)
    cam.matrix_world = m
    cam.parent = head
    bpy.context.scene.camera = cam
    return head


# ---- the ring ----------------------------------------------------------------------------------------------------------

RING_X, RING_NEAR, RING_FAR = 1.7, -1.5, 2.1
ROPE_Z = (0.26, 0.44, 0.62)


def ring():
    canvas = toon("canvas", CANVAS)
    bc.box((0, (RING_NEAR + RING_FAR) / 2, -0.06), (2 * RING_X + 0.5, RING_FAR - RING_NEAR + 0.5, 0.12),
           toon("apron", APRON), bevel=0.03, outline=0.01)
    bc.box((0, (RING_NEAR + RING_FAR) / 2, 0.0), (2 * RING_X + 0.2, RING_FAR - RING_NEAR + 0.2, 0.02), canvas,
           bevel=0.005, outline=0)
    # the centre mark: a ring of paint on the canvas (the game's emblem goes here later)
    bpy.ops.mesh.primitive_torus_add(location=(0, 0.75, 0.011), major_radius=0.55, minor_radius=0.04,
                                     major_segments=64, minor_segments=6)
    mark = bpy.context.object
    mark.scale = (1, 1, 0.05)
    mark.data.materials.append(flat("mark", CANVAS_MARK))
    # posts with pads at the corners, three ropes per side
    corners = [(-RING_X, RING_FAR), (RING_X, RING_FAR), (-RING_X, RING_NEAR), (RING_X, RING_NEAR)]
    for x, y in corners:
        bc.cylinder((x, y, 0.36), 0.045, 0.72, toon("post", POST), outline=0.008)
        bc.box((x - math.copysign(0.03, x), y - math.copysign(0.03, y), 0.44), (0.1, 0.1, 0.42), toon("pad", PAD),
               bevel=0.03, outline=0.008)
    sides = [((-RING_X, RING_FAR), (RING_X, RING_FAR)), ((-RING_X, RING_NEAR), (-RING_X, RING_FAR)),
             ((RING_X, RING_NEAR), (RING_X, RING_FAR))]
    for a, b in sides:
        for z, rgb in zip(ROPE_Z, ROPES):
            mid = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, z)
            length = math.dist(a, b)
            rot = (math.pi / 2, 0, math.atan2(b[0] - a[0], -(b[1] - a[1])))
            bc.cylinder(mid, 0.018, length, toon("rope_%02x" % int(rgb[0] * 255), rgb), rot=rot, outline=0.006)


FACES = os.path.normpath(os.path.join(CAST, "..", "..", "Faces", "BibopziFaces.png"))
FACE_COLUMNS, FACE_ROWS = 4, 2           # the cast's face atlas (BibopziFaces): cells in reading order
CHEERING_FACES = (0, 3, 2, 0, 3, 7)      # neutral, effort, scared, "ouch": a crowd that winces, not a cute one


def body_with_face(paint, cell):
    """The paint's toon body with the cast's face printed on the head (UV0 is the head's front in the face box)."""
    name = "crowd_body_%s_%d" % ("%02x%02x%02x" % tuple(int(v * 255) for v in paint), cell)
    if name in bc._mats:
        return bc._mats[name]
    m = toon(name, paint).copy()
    m.name = name
    nt = m.node_tree
    N, L = nt.nodes.new, nt.links.new
    emission = next(n for n in nt.nodes if n.type == 'EMISSION')
    shaded = emission.inputs[0].links[0].from_socket
    uvn = N("ShaderNodeUVMap")
    uvn.uv_map = "UVMap"
    mapping = N("ShaderNodeMapping")
    col, row = cell % FACE_COLUMNS, cell // FACE_COLUMNS
    mapping.inputs["Location"].default_value = (col / FACE_COLUMNS, 1.0 - (row + 1) / FACE_ROWS, 0)
    mapping.inputs["Scale"].default_value = (1.0 / FACE_COLUMNS, 1.0 / FACE_ROWS, 1)
    L(uvn.outputs[0], mapping.inputs[0])
    tex = N("ShaderNodeTexImage")
    tex.image = bpy.data.images.load(FACES, check_existing=True)
    tex.extension = 'CLIP'
    L(mapping.outputs[0], tex.inputs[0])
    mixn = N("ShaderNodeMix")
    mixn.data_type = 'RGBA'
    L(tex.outputs[1], mixn.inputs[0])
    L(shaded, mixn.inputs[6])
    L(tex.outputs[0], mixn.inputs[7])
    L(mixn.outputs[2], emission.inputs[0])
    bc._mats[name] = m
    return m


def crowd():
    """Bleachers of the cast's own figures (crowd level), at 65% of the heroes' saturation, some mid-jump."""
    bench = toon("bench", desat(hexc("3a3456"), 1.0))
    rows = [(2.75, 0.15, 13, 2.9, 1.0), (3.25, 0.4, 15, 3.4, 1.0), (3.75, 0.65, 17, 3.9, 0.82),
            (4.25, 0.9, 19, 4.4, 0.62), (4.75, 1.15, 21, 4.9, 0.45)]  # the far rows fall into the dark
    k = 0
    for y, z, count, half, light in rows:
        bc.box((0, y + 0.1, z - 0.08), (2 * half + 0.6, 0.5, 0.16), bench, bevel=0.02, outline=0.006)
        for i in range(count):
            x = -half + 2 * half * i / (count - 1) + (0.06 if i % 2 else -0.04)
            paint = desat(hexc(CROWD_PAINTS[k % len(CROWD_PAINTS)]), 0.55, 0.85 * light)
            jump = 0.1 if (i * 7 + k) % 5 == 0 else 0.0
            face = CHEERING_FACES[k % len(CHEERING_FACES)]
            figure = load_cast("bibopzi_crowd", lambda e, p=paint, f=face, lt=light: body_with_face(p, f) if e["tint"]
                               else toon("crowd_%s_%02d" % (e["name"], int(lt * 99)),
                                         desat(palette_colour(e, p, hexc("ff8a3d")), 0.65, lt)))
            figure.location = (x, y, z + jump)
            figure.rotation_euler = (0, 0, math.atan2(x, 6.0) * 0.6)
            for p in figure.data.polygons:
                p.use_smooth = True
            outline(figure, 0.012)
            k += 1


def lights(pulse):
    """A truss over the ring with four lamps and a pool of light on the canvas. `pulse` is the beat: lamps and pool
    full; between beats, half. No volumetric beams: a see-through cone over the figures would wash out their ink."""
    truss = toon("truss", hexc("2e2a44"))
    bc.box((0, 0.9, 2.35), (3.6, 0.08, 0.08), truss, bevel=0.01, outline=0.006)
    face = LAMP if pulse else desat(LAMP, 1.0, 0.72)
    for x in (-1.2, -0.4, 0.4, 1.2):
        bc.cylinder((x, 0.9, 2.24), 0.09, 0.16, toon("lamp_body", hexc("3b3757")), outline=0.006)
        bc.cylinder((x, 0.9, 2.155), 0.075, 0.01, flat("lamp_on" if pulse else "lamp_half", face), outline=0)
        if pulse:
            bc.cylinder((x, 0.9, 2.15), 0.13, 0.004, flat("halo", desat(LAMP, 0.8, 0.55)), outline=0)
    bpy.ops.mesh.primitive_cylinder_add(vertices=64, radius=1.0, depth=0.004, location=(0, 0.75, 0.013))
    pool = bpy.context.object
    pool.scale = (1.45, 1.25, 1)
    pool.data.materials.append(flat("pool_on" if pulse else "pool_half",
                                    tuple(min(1.0, v * (1.1 if pulse else 1.04) + (0.06 if pulse else 0.02)) for v in CANVAS)))


def arena(scene):
    """The dark hall around the ring (EEVEE reads the world's nodes, not its viewport colour)."""
    world = bpy.data.worlds.new("arena")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (*lin(ARENA), 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 1.0
    scene.world = world


def ring_scene(path, moment, state, pulse=True, spark=False, size=(720, 1280), who="rookie"):
    scene = reset()
    scene.render.resolution_x, scene.render.resolution_y = size
    arena(scene)
    ring()
    crowd()
    lights(pulse)
    at = 0.55 if state == "punch" else 1.2  # the punch lunges in
    if who != "rookie":
        at += 0.35  # the bosses are wider: a step further back
    opponent = group(collect(BUILDERS[who], state), who)
    opponent.location = (0, at, 0.0)
    opponent.scale = (OUTLINE_SCALE,) * 3
    bpy.ops.mesh.primitive_cylinder_add(vertices=48, radius=0.42 if who == "rookie" else 0.62, depth=0.004, location=(0, at, 0.016))
    shadow = bpy.context.object
    shadow.scale = (1, 0.6, 1)
    shadow.data.materials.append(flat("contact_canvas", desat(CANVAS, 0.9, 0.7)))
    if spark:  # the parry's flash where the fist meets the hand: an eight-point star with ink
        star = bpy.data.meshes.new("spark")
        centre = Vector((0.0, -0.36, 0.47))
        pts = [centre]
        for i in range(16):
            r = 0.11 if i % 2 == 0 else 0.045
            a = i * math.pi / 8
            pts.append(centre + Vector((math.cos(a) * r, -0.01, math.sin(a) * r)))
        star.from_pydata([tuple(p) for p in pts], [], [(0, 1 + i, 1 + (i + 1) % 16) for i in range(16)])
        so = bpy.data.objects.new("spark", star)
        scene.collection.objects.link(so)
        so.data.materials.append(flat("spark", SPARK))
        back = so.copy()
        back.data = star.copy()
        back.data.materials.clear()
        back.data.materials.append(flat("spark_ink", bc.INK))
        scene.collection.objects.link(back)
        back.scale = (1.18, 1, 1.18)
        back.location = centre * (1 - 1.18) + Vector((0, 0.004, 0))
    sun(scene, (-3, -4, 6), 3.0)
    eyes_rig((0, -0.95, 0.45), moment)
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("[ficha]", path)


def ring_wide(path, size=(1280, 900)):
    """The ring from above and behind the hero's corner: ropes, canvas, lamps and bleachers in one look."""
    scene = reset()
    scene.render.resolution_x, scene.render.resolution_y = size
    arena(scene)
    ring()
    crowd()
    lights(True)
    opponent = group(collect(rookie, "guard"), "rookie")
    opponent.location = (0, 1.2, 0.0)
    opponent.scale = (OUTLINE_SCALE,) * 3
    sun(scene, (-3, -4, 6), 3.0)
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    cam.data.angle = math.radians(55.0)
    cam.location = (-2.2, -3.6, 2.2)
    cam.rotation_euler = (Vector((0, 1.0, 0.5)) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("[ficha]", path)


SHOTS = {
    "adversario1_guarda": lambda p: concept(p, "rookie", "guard"),
    "adversario1_preparo": lambda p: concept(p, "rookie", "wind", cam=(2.4, -7.0, 2.4)),
    "adversario1_silhueta": lambda p: concept(p, "rookie", "guard", silhouette=True, size=(200, 250)),
    "chefe_a_rei": lambda p: concept(p, "king", "guard", scale=3.9, height=1.25),
    "chefe_a_silhueta": lambda p: concept(p, "king", "guard", silhouette=True, size=(200, 250), scale=3.9),
    "chefe_b_armadura": lambda p: concept(p, "armour", "guard", scale=3.9, height=1.4),
    "chefe_b_silhueta": lambda p: concept(p, "armour", "guard", silhouette=True, size=(200, 250), scale=3.9, height=1.4),
    "maos_guarda": lambda p: ring_scene(p, "guarda", "guard", pulse=False),
    "maos_preparo": lambda p: ring_scene(p, "guarda", "wind", pulse=True),
    "maos_esquiva": lambda p: ring_scene(p, "esquiva", "punch", pulse=True),
    "maos_aparada": lambda p: ring_scene(p, "aparada", "punch", pulse=True, spark=True),
    "chefe_a_vista": lambda p: ring_scene(p, "guarda", "wind", who="king"),
    "chefe_b_vista": lambda p: ring_scene(p, "guarda", "wind", who="armour"),
    "ringue": ring_wide,
}


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for name, shot in SHOTS.items():
        if not ONLY or name in ONLY:
            shot(os.path.join(OUT, name + ".png"))
