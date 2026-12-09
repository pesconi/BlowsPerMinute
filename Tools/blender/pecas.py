"""Rigid pieces for this game's models, built in plain Python for the studio kit's model factory (simple-mesh data).

The game's model scripts (rebite.py, palco.py) build each piece here and export it with the kit's exporter
(`simple_mesh.py`, from ../studiokit/com.jungledegree.studiokit/Tools~/blender, or STUDIOKIT_BLENDER). Nothing here
names a character: it is the small set of shapes the art sheet's concept was made of (Tools/arte/ficha_arte.py), rebuilt
so two runs give the same bytes:

- every shape is made with bmesh in a fixed order, then the whole piece is rebuilt in a canonical order (part, then
  position), because bmesh's primitives do not keep their face order from run to run;
- every edge of a box is chamfered and the rims of a cylinder too (the art standard: nothing with a bare edge), and the
  normals are weighted by face area per part (passed to the exporter as its normal override), so flat faces stay flat and the chamfers read round (the concept's
  bevel + weighted normal), with one normal per vertex: the kit's ink outline (an inverted hull along the normals)
  never opens at an edge.

Coordinates are the concept's (Blender, metres, +Z up, the figure looking -Y) times `scale`, minus a pivot, optionally
turned half a turn about +Z (`turn`) so a stage authored looking +Y comes out looking -Y. The exporter then writes Unity's
frame: unity = (-x, z, -y).
"""

import math
import os
import sys

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
KIT = os.environ.get("STUDIOKIT_BLENDER") or os.path.normpath(
    os.path.join(HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "blender"))
sys.path.insert(0, KIT)
import simple_mesh  # noqa: E402

BLENDER = "5.3"
OUT = os.path.join(HERE, "out")


def hexc(h):
    return "#" + h.upper().lstrip("#")


GRID = 1000.0  # millimetre cells for finding a vertex's normal back from the mesh's float32 position


def _cell(co):
    return tuple(int(math.floor(c * GRID)) for c in co)


class Piece:
    """One rigid piece: shapes tagged with a part (the part picks the palette colour)."""

    def __init__(self, scale=1.0, pivot=(0.0, 0.0, 0.0), turn=False):
        self.bm = bmesh.new()
        self.part = self.bm.faces.layers.int.new("part")
        self.scale = scale
        self.pivot = Vector(pivot)
        self.turn = Matrix.Rotation(math.pi, 4, 'Z') if turn else Matrix.Identity(4)

    # ---- placement ----------------------------------------------------------------------------------------------------
    def _place(self, verts, loc, rot):
        """Rotate (Blender Euler XYZ, radians) about the shape's own origin, move to `loc`, then to the piece's frame."""
        m = (self.turn @ Matrix.Scale(self.scale, 4) @ Matrix.Translation(Vector(loc) - self.pivot)
             @ Euler(rot).to_matrix().to_4x4())
        for v in verts:
            v.co = m @ v.co

    def _tag(self, verts, part, outward=True):
        """Tags the shape's faces with `part` and turns each away from the shape's centre (every shape is star-shaped
        about it; bmesh's own recalculation is not the same from run to run)."""
        faces = list(dict.fromkeys(f for v in verts for f in v.link_faces))
        centre = sum((v.co for v in verts), Vector()) / max(1, len(verts))
        for f in faces:
            f[self.part] = part
            if outward:
                f.normal_update()
                if f.normal.dot(f.calc_center_median() - centre) < 0:
                    f.normal_flip()
        return faces

    def _bevel(self, verts, width, segments, edge_filter=None):
        if width <= 0 or segments <= 0:
            return verts
        vset = set(verts)
        edges = [e for e in self.bm.edges if e.verts[0] in vset and e.verts[1] in vset
                 and (edge_filter is None or edge_filter(e))]
        result = bmesh.ops.bevel(self.bm, geom=edges, offset=width, offset_type='OFFSET', segments=segments,
                                 profile=0.5, affect='EDGES', clamp_overlap=True)
        return list(dict.fromkeys([v for v in verts if v.is_valid] + list(result["verts"])))

    # ---- shapes (concept units, before scale) ------------------------------------------------------------------------
    def box(self, loc, size, part, bevel=0.08, rot=(0, 0, 0), taper=None, segments=3):
        """A chamfered box; `taper` < 1 narrows its bottom (x by taper, y by its mean with 1), as in the concept."""
        verts = list(bmesh.ops.create_cube(self.bm, size=1.0)["verts"])
        for v in verts:
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
            if taper and v.co.z < 0:
                v.co.x *= taper
                v.co.y *= (1 + taper) / 2
        bevel = min(bevel, 0.45 * min(size))
        verts = self._bevel(verts, bevel, segments)
        self._place(verts, loc, rot)
        return self._tag(verts, part)

    def sphere(self, loc, radii, part, rot=(0, 0, 0), segments=20, rings=12):
        radii = radii if isinstance(radii, tuple) else (radii,) * 3
        verts = list(bmesh.ops.create_uvsphere(self.bm, u_segments=segments, v_segments=rings, radius=1.0)["verts"])
        for v in verts:
            v.co = Vector((v.co.x * radii[0], v.co.y * radii[1], v.co.z * radii[2]))
        self._place(verts, loc, rot)
        return self._tag(verts, part)

    def cylinder(self, loc, radius, depth, part, rot=(0, 0, 0), segments=20, radius_top=None, chamfer=0.2):
        """Along its local Z, centred on `loc`, both rims chamfered by `chamfer` x the smaller of radius and depth."""
        top = radius if radius_top is None else radius_top
        verts = list(bmesh.ops.create_cone(self.bm, cap_ends=True, cap_tris=False, segments=segments, radius1=radius,
                                           radius2=top, depth=depth)["verts"])
        half = depth / 2

        def rim(e):
            a, b = e.verts
            return abs(a.co.z - b.co.z) < 1e-6 and abs(abs(a.co.z) - half) < 1e-6

        verts = self._bevel(verts, chamfer * min(radius, top, depth), 2, rim)
        self._place(verts, loc, rot)
        return self._tag(verts, part)

    def capsule(self, p0, p1, radius, part, radius_end=None, segments=20):
        """A tapered limb from p0 to p1 with a ball at each end (the concept's capsule)."""
        p0, p1 = Vector(p0), Vector(p1)
        r1 = radius if radius_end is None else radius_end
        d = p1 - p0
        rot = tuple(d.to_track_quat('Z', 'Y').to_euler())
        verts = list(bmesh.ops.create_cone(self.bm, cap_ends=False, segments=segments, radius1=radius, radius2=r1,
                                           depth=d.length)["verts"])
        self._place(verts, (p0 + p1) / 2, rot)
        self._tag(verts, part)
        self.sphere(tuple(p0), radius, part, segments=segments, rings=10)
        self.sphere(tuple(p1), r1, part, segments=segments, rings=10)

    def disc(self, loc, radii, part, height=0.004, segments=48):
        """A flat disc lying on the floor (light pools, painted marks, contact shadows): its top face only."""
        verts = list(bmesh.ops.create_circle(self.bm, cap_ends=True, segments=segments, radius=1.0)["verts"])
        for v in verts:
            v.co = Vector((v.co.x * radii[0], v.co.y * radii[1], height))
        self._place(verts, loc, (0, 0, 0))
        faces = self._tag(verts, part, outward=False)
        for f in faces:
            f.normal_update()
            if f.normal.z < 0:
                f.normal_flip()
        return faces

    def ring_mark(self, loc, radius, width, part, height=0.002, segments=64):
        """A flat annulus lying on the floor (the canvas's centre mark)."""
        outer, inner = [], []
        for k in range(segments):
            a = 2 * math.pi * k / segments
            outer.append(self.bm.verts.new((math.cos(a) * (radius + width / 2), math.sin(a) * (radius + width / 2), height)))
            inner.append(self.bm.verts.new((math.cos(a) * (radius - width / 2), math.sin(a) * (radius - width / 2), height)))
        for k in range(segments):
            j = (k + 1) % segments
            self.bm.faces.new((inner[k], outer[k], outer[j], inner[j]))
        verts = outer + inner
        self._place(verts, loc, (0, 0, 0))
        faces = self._tag(verts, part, outward=False)
        for f in faces:
            f.normal_update()
            if f.normal.z < 0:
                f.normal_flip()
        return faces

    def star(self, loc, radii, part, points=8, facing_y=-1.0):
        """A flat star standing in the XZ plane, facing +-Y (the parry's flash): `points` tips at radii[0], notches at
        radii[1], a fan from the centre. `facing_y` is the side it faces in the piece's final frame (after the turn)."""
        centre = self.bm.verts.new((0.0, 0.0, 0.0))
        rim = []
        for k in range(2 * points):
            r = radii[0] if k % 2 == 0 else radii[1]
            a = k * math.pi / points
            rim.append(self.bm.verts.new((math.cos(a) * r, 0.0, math.sin(a) * r)))
        for k in range(2 * points):
            self.bm.faces.new((centre, rim[k], rim[(k + 1) % (2 * points)]))
        verts = [centre] + rim
        self._place(verts, loc, (0, 0, 0))
        faces = self._tag(verts, part, outward=False)
        for f in faces:
            f.normal_update()
            if f.normal.y * facing_y < 0:
                f.normal_flip()
        return faces

    # ---- output -------------------------------------------------------------------------------------------------------
    def mesh(self, name):
        """The piece as a Blender mesh: canonical face order, each shape's faces facing out, area-weighted normals."""
        def key(co):
            return tuple(round(c, 6) for c in co)

        faces = []
        for f in self.bm.faces:
            corners = [key(v.co) for v in f.verts]
            corners = [c for i, c in enumerate(corners) if c != corners[i - 1]]
            if len(set(corners)) < 3:
                continue
            start = corners.index(min(corners))
            corners = corners[start:] + corners[:start]
            faces.append((f[self.part], sorted(corners), corners))
        faces.sort()
        self.bm.free()
        # The same face twice (two shapes of one part on the same spot, e.g. the ball shared by two limbs) is kept once.
        faces = [f for i, f in enumerate(faces) if i == 0 or f[:2] != faces[i - 1][:2]]

        out = bmesh.new()
        layer = out.faces.layers.int.new("part")
        verts = {}
        for part, _, corners in faces:
            loop = []
            for c in corners:
                v = verts.get((part, c))
                if v is None:
                    v = out.verts.new(c)
                    verts[(part, c)] = v
                loop.append(v)
            out.faces.new(loop)[layer] = part
        out.verts.index_update()
        # One normal per (part, position), weighted by face area; the exporter takes it through normal_override (the
        # mesh's corner normals would be Blender's own, not these).
        out.normal_update()  # new faces have no normal until asked
        self.normals = {}
        for (part, corner), v in verts.items():
            n = Vector()
            for f in v.link_faces:
                n += f.normal * f.calc_area()
            if n.length <= 1e-12:
                raise SystemExit(f"{name}: a vertex of part {part} has no face area")
            normal = n.normalized()
            self.normals.setdefault((part, _cell(corner)), []).append((Vector(corner), normal))
        mesh = bpy.data.meshes.new(name)
        out.to_mesh(mesh)
        out.free()
        for poly in mesh.polygons:
            poly.use_smooth = True
        return mesh

    def normal_of(self, part, unity_position):
        """The piece's normal at a vertex, in Unity's frame (the exporter's to_unity: (-x, z, -y))."""
        x, y, z = unity_position
        at = Vector((-x, -z, y))
        cx, cy, cz = _cell(at)
        best, gap = None, 1e-4
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                for dz in (-1, 0, 1):
                    for corner, normal in self.normals.get((part, (cx + dx, cy + dy, cz + dz)), ()):
                        d = (corner - at).length
                        if d < gap:
                            best, gap = normal, d
        if best is None:
            raise SystemExit(f"no normal for part {part} at {unity_position}")
        return (-best.x, best.z, -best.y)


def export(piece, name, file_name, palette, part_color, budget, meta, scripts, tag):
    """Writes OUT/<file_name>.json and checks the triangle budget; returns the triangle count."""
    mesh = piece.mesh(name)
    tris, verts = simple_mesh.export(
        mesh, os.path.join(OUT, file_name + ".json"), name=name, level="detail", palette=palette,
        part_color=lambda part: part_color[part], vertex_data=lambda part, p: ((0.0, 0.0), (0.0, 0.0, 0.0, 0.0)),
        normal_override=piece.normal_of, meta=meta, script_paths=scripts, blender_version=bpy.app.version_string)
    lo, hi = budget
    print(f"[{tag}] {name}: {tris} triangles, {verts} vertices (budget {lo}-{hi})")
    if not lo <= tris <= hi:
        raise SystemExit(f"{name}: {tris} triangles outside {lo}-{hi}")
    bpy.data.meshes.remove(mesh)
    return tris


def check_blender():
    if not bpy.app.version_string.startswith(BLENDER):
        raise SystemExit(f"Blender {BLENDER} is pinned; this is {bpy.app.version_string}")


def run(main, tag):
    try:
        main()
    except SystemExit as e:
        if e.code not in (None, 0):
            print(f"[{tag}] FAILED: {e.code}")
            sys.stdout.flush()
            os._exit(1)
