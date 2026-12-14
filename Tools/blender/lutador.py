"""What every opponent's model script shares: the sheet's poses turned into rotations of the rigid pieces, the arm
pieces' list, and the export of the pieces and the rig (`blowsperminute.rig/1`).

Concept frame: Blender, +Z up, the figure looking -Y; side -1 (Blender -X) is the figure's right arm. A pose is, per
side, where the elbow and the fist are (in the torso's frame), plus the torso's turn at the waist and where the figure
stands; the rotations are relative to the guard the meshes were built in.
"""

import json
import os

import bpy
from mathutils import Euler, Matrix, Vector

import pecas
from pecas import Piece, simple_mesh

FORMAT = "blowsperminute.rig/1"
SIDE_NAME = {-1: "Right", 1: "Left"}  # the figure's own right and left
MIRRORED = {"hook_wind_mirror": "hook_wind", "hook_mirror": "hook"}  # the left arm's hook: the right one mirrored
POSES = ("guard", "wind", "punch", "hook_wind", "hook", "hook_wind_mirror", "hook_mirror", "hurt", "dazed", "over_wind",
         "over", "low_wind", "low")

# ---- the sheet's skeleton and poses (arms in the torso's frame) ------------------------------------------------------
WAIST = (0.0, 0.0, 0.98)
NECK = (0.0, 0.0, 1.78)
SHOULDER = {1: (0.62, 0.0, 1.55), -1: (-0.62, 0.0, 1.55)}
SHEET_ARMS = {  # side: (elbow, fist); side -1 (Blender -X) is the figure's right arm, the one that winds up and punches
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
    # The overhead (L.5a; the Rebite never throws it): the right fist goes up high, then comes down on the hero.
    "over_wind": {1: ((0.66, -0.34, 1.2), (0.28, -0.62, 1.68)), -1: ((-1.0, 0.0, 1.94), (-0.9, 0.12, 2.44))},
    "over": {1: ((0.66, -0.3, 1.2), (0.3, -0.58, 1.64)), -1: ((-0.56, -0.46, 2.22), (-0.14, -1.1, 1.86))},
    # The low sweep (L.5b, GDD 3.4 "the body drops"): the figure crouches, the right fist goes far out and low, then
    # sweeps across under the hero's guard.
    "low_wind": {1: ((0.66, -0.34, 1.2), (0.28, -0.62, 1.68)), -1: ((-1.1, 0.0, 1.08), (-1.3, -0.3, 0.72))},
    "low": {1: ((0.7, -0.24, 1.16), (0.34, -0.56, 1.6)), -1: ((-0.56, -0.6, 1.0), (0.08, -1.05, 0.82))},
}
SHEET_TORSO_TURN = {"guard": (0.0, 0.0, 0.0), "wind": (0.05, 0.0, 0.42), "punch": (-0.06, 0.0, -0.3),
              "hook_wind": (0.04, 0.0, 0.5), "hook": (-0.04, 0.0, -0.45), "hurt": (-0.24, 0.0, 0.12),
              "dazed": (0.18, 0.0, 0.08), "over_wind": (-0.14, 0.0, 0.18), "over": (0.2, 0.0, -0.14),
              "low_wind": (0.26, 0.0, 0.5), "low": (0.3, 0.0, -0.45)}
SHEET_STAND_AT = {"guard": 1.2, "wind": 1.2, "punch": 0.55, "hook_wind": 1.2, "hook": 0.62, "hurt": 1.45, "dazed": 1.3,
            "over_wind": 1.2, "over": 0.6, "low_wind": 1.2, "low": 0.62}
SHEET_SINK = {"low_wind": 0.22, "low": 0.2}  # metres the figure drops; every other pose stands at its height
C = Matrix(((-1, 0, 0), (0, 0, 1), (0, -1, 0)))  # Blender -> Unity, as simple_mesh.to_unity


def _mirror_point(p):
    return (-p[0], p[1], p[2])


class Figure:
    """One opponent's skeleton: its shoulders and poses. `name` prefixes its pieces, `name.lower()` its files."""

    def __init__(self, name, scale, shoulder, arms, torso_turn, stand_at):
        self.name, self.tag, self.scale, self.shoulder = name, name.lower(), scale, shoulder
        self.arms, self.torso_turn, self.stand_at = dict(arms), dict(torso_turn), dict(stand_at)
        for pose, source in MIRRORED.items():
            # Across the figure's middle (x -> -x): each arm takes the other's place, and the waist turns the other way.
            self.arms[pose] = {sx: tuple(_mirror_point(p) for p in self.arms[source][-sx]) for sx in (-1, 1)}
            x, y, z = self.torso_turn[source]
            self.torso_turn[pose] = (x, -y, -z)
            self.stand_at[pose] = self.stand_at[source]

    def guard(self, sx):
        """(elbow, fist) of side `sx` in the guard, the frame the arm meshes are built in."""
        return self.arms["guard"][sx]

    def arm_pieces(self, upper_arm, forearm, fist_glow):
        """The six arm pieces of a rig; each builder takes (piece, sx)."""
        out = []
        for part, file_part, build, pivot_of, parent_part in (
                ("UpperArm", "upper_arm", upper_arm, lambda sx: self.shoulder[sx], "Torso"),
                ("Forearm", "forearm", forearm, lambda sx: self.guard(sx)[0], "UpperArm{side}"),
                ("FistGlow", "punho_brilho", fist_glow, lambda sx: self.guard(sx)[1], "Forearm{side}")):
            for sx in (-1, 1):
                side = SIDE_NAME[sx]
                out.append((f"{self.name}{part}{side}", f"{self.tag}_{file_part}_{side.lower()}",
                            lambda p, sx=sx, build=build: build(p, sx), pivot_of(sx),
                            self.name + parent_part.format(side=side)))
        return out

    def unity_point(self, concept):
        return [round(c, 5) for c in simple_mesh.to_unity(tuple(Vector(concept) * self.scale))]

    def pose_rotations(self, pose):
        """Local rotations of the moving pieces in `pose`."""
        out = [{"piece": self.name + "Torso", "rotation": _unity_rotation(Euler(self.torso_turn[pose]).to_matrix())}]
        for sx in (-1, 1):
            shoulder = Vector(self.shoulder[sx])
            (e0, f0), (e1, f1) = ((Vector(a), Vector(b)) for a, b in (self.guard(sx), self.arms[pose][sx]))
            upper = (e0 - shoulder).rotation_difference(e1 - shoulder).to_matrix()
            fore_world = (upper @ (f0 - e0)).rotation_difference(f1 - e1).to_matrix() @ upper
            fore_local = upper.inverted() @ fore_world
            out.append({"piece": f"{self.name}UpperArm{SIDE_NAME[sx]}", "rotation": _unity_rotation(upper)})
            out.append({"piece": f"{self.name}Forearm{SIDE_NAME[sx]}", "rotation": _unity_rotation(fore_local)})
        return out

    def export(self, script, pieces, palette, budget, damage):
        """Writes every piece (name, file, builder, pivot, parent) and OUT/<tag>_rig.json."""
        pecas.check_blender()
        scripts = [script, os.path.join(pecas.HERE, "pecas.py"), os.path.join(pecas.HERE, "lutador.py"),
                   os.path.join(pecas.KIT, "simple_mesh.py")]
        color = {part: part for part in range(len(palette))}
        total, rig = 0, []
        for name, file_name, build, pivot, parent in pieces:
            piece = Piece(scale=self.scale, pivot=pivot)
            build(piece)
            total += pecas.export(piece, name, file_name, palette, color, budget, {}, scripts, self.tag)
            rig.append({"name": name, "file": file_name, "parent": parent or "", "pivot": self.unity_point(pivot)})
        poses = [{"name": pose, "standAt": round(self.stand_at[pose], 5), "sink": SHEET_SINK.get(pose, 0.0),
                  "rotations": self.pose_rotations(pose)}
                 for pose in POSES]
        data = {"format": FORMAT, "name": self.name, "scale": self.scale,
                "generator": {"scripts": [os.path.basename(s) for s in scripts],
                              "sourceSha256": simple_mesh.source_hash(scripts), "blender": bpy.app.version_string},
                "pieces": rig, "poses": poses, "damage": damage}
        with open(os.path.join(pecas.OUT, self.tag + "_rig.json"), "w", encoding="utf-8", newline="\n") as f:
            f.write(json.dumps(data, indent=1, sort_keys=False) + "\n")
        print(f"[{self.tag}] {len(pieces)} pieces, {total} triangles in all; rig with {len(poses)} poses")


def _unity_rotation(rotation):
    """A Blender rotation matrix as the same rotation in Unity's frame, quaternion (x, y, z, w)."""
    q = (C @ rotation @ C.inverted()).to_quaternion()
    return [round(q.x, 6), round(q.y, 6), round(q.z, 6), round(q.w, 6)]
