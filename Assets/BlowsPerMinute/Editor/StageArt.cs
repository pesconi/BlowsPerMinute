using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// The stage's art as project assets (L.2): the meshes of the game's model scripts (Tools/blender, simple-mesh data of
    /// the kit's model factory, refused when the scripts that wrote them changed since), the opponent's rig and its data,
    /// the materials and the vinyl look. Every asset is written in place (its GUID kept), so running it again changes
    /// nothing.
    /// </summary>
    public static class StageArt
    {
        public const string ModelData = "Tools/blender/out";
        public const string ModelScripts = "Tools/blender";
        public const string Folder = "Assets/BlowsPerMinute/Generated";
        public const string MeshFolder = Folder + "/Meshes";
        public const string MaterialFolder = Folder + "/Materials";
        public const string LookPath = Folder + "/StageLook.asset";
        public const string OpponentPath = "Assets/BlowsPerMinute/Data/Rebite.asset";
        public const string RigFile = "rebite_rig.json";
        public const string RigFormat = "blowsperminute.rig/1";
        public const string OpponentName = "REBITE";

        public static readonly Color Ink = new Color32(0x26, 0x1F, 0x33, 0xFF);
        public static readonly Color Lamp = new Color32(0xFF, 0xF0, 0xC8, 0xFF);
        public static readonly Color Canvas = new Color32(0xC9, 0xC0, 0xD6, 0xFF);
        public static readonly Color LampBody = new Color32(0x3B, 0x37, 0x57, 0xFF);

        // ---- the rig file (rebite.py) ---------------------------------------------------------------------------------
        [Serializable]
        public sealed class Rig
        {
            public string format;
            public string name;
            public float scale;
            public Source generator;
            public Piece[] pieces;
            public Pose[] poses;
            public Damage[] damage;

            public Piece PieceNamed(string pieceName) => Array.Find(pieces, p => p.name == pieceName);

            public Pose PoseNamed(string poseName) => Array.Find(poses, p => p.name == poseName);
        }

        [Serializable]
        public sealed class Source
        {
            public string[] scripts;
            public string sourceSha256;
            public string blender;
        }

        [Serializable]
        public sealed class Piece
        {
            public string name;
            public string file;
            public string parent;
            public float[] pivot;

            public Vector3 Pivot => new Vector3(pivot[0], pivot[1], pivot[2]);
        }

        [Serializable]
        public sealed class Pose
        {
            public string name;
            public float standAt;
            public Turn[] rotations;
        }

        /// <summary>A damage look of the rig (L.4a): below a fraction of the life, these pieces show.</summary>
        [Serializable]
        public sealed class Damage
        {
            public float lifeBelow;
            public string[] pieces;
            public bool angry;
        }

        [Serializable]
        public sealed class Turn
        {
            public string piece;
            public float[] rotation;
        }

        public static string[] ScriptFolders => new[] { ModelScripts, SimpleMeshData.KitScriptsFolder };

        /// <summary>The rig of <see cref="RigFile"/>, checked: its format, its pieces' files and the scripts' hash.</summary>
        public static Rig ReadRig()
        {
            string path = Path.Combine(SimpleMeshData.ProjectRoot, ModelData, RigFile);
            Rig rig = JsonUtility.FromJson<Rig>(File.ReadAllText(path));
            List<string> problems = RigProblems(rig);
            if (problems.Count > 0)
            {
                throw new InvalidOperationException(RigFile + ": " + string.Join("; ", problems));
            }

            return rig;
        }

        public static List<string> RigProblems(Rig rig)
        {
            var problems = new List<string>();
            if (rig == null || rig.format != RigFormat)
            {
                problems.Add("not " + RigFormat);
                return problems;
            }

            if (rig.pieces == null || rig.pieces.Length == 0 || rig.poses == null || rig.generator == null)
            {
                problems.Add("no pieces, poses or generator");
                return problems;
            }

            foreach (Damage stage in rig.damage ?? Array.Empty<Damage>())
            {
                foreach (string piece in stage.pieces ?? Array.Empty<string>())
                {
                    if (rig.PieceNamed(piece) == null)
                    {
                        problems.Add("a damage stage names no piece " + piece);
                    }
                }
            }

            string hash = SimpleMeshData.SourceHash(rig.generator.scripts, ScriptFolders);
            if (hash != rig.generator.sourceSha256)
            {
                problems.Add("written by other scripts than Tools/blender's (run rebite.py again)");
            }

            foreach (Piece piece in rig.pieces)
            {
                if (piece.pivot == null || piece.pivot.Length != 3)
                {
                    problems.Add(piece.name + ": no pivot");
                }

                if (!string.IsNullOrEmpty(piece.parent) && rig.PieceNamed(piece.parent) == null)
                {
                    problems.Add(piece.name + ": unknown parent " + piece.parent);
                }
            }

            foreach (string poseName in OpponentDefinition.PoseNames)
            {
                Pose pose = rig.PoseNamed(poseName);
                if (pose == null || pose.rotations == null || pose.rotations.Length == 0)
                {
                    problems.Add("no pose " + poseName);
                    continue;
                }

                foreach (Turn turn in pose.rotations)
                {
                    if (rig.PieceNamed(turn.piece) == null || turn.rotation == null || turn.rotation.Length != 4)
                    {
                        problems.Add(poseName + ": bad rotation of " + turn.piece);
                    }
                }
            }

            return problems;
        }

        // ---- meshes -------------------------------------------------------------------------------------------------------
        /// <summary>The mesh of <c>Tools/blender/out/&lt;file&gt;.json</c> as an asset; throws on data the kit refuses.</summary>
        public static Mesh Mesh(string file)
        {
            SimpleMeshData data = SimpleMeshData.Read(ModelData + "/" + file + ".json");
            List<string> problems = data.Problems(ScriptFolders);
            if (problems.Count > 0)
            {
                throw new InvalidOperationException(file + ": " + string.Join("; ", problems));
            }

            Mesh mesh = data.ToMesh();
            mesh.name = data.Name;
            mesh.RecalculateBounds();
            return SaveMesh(mesh, MeshFolder + "/" + data.Name + ".asset");
        }

        private static Mesh SaveMesh(Mesh mesh, string path)
        {
            ProjectSetup.EnsureFolder(MeshFolder);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        // ---- materials ------------------------------------------------------------------------------------------------
        public static Material Material(string name, string shaderName, Action<Material> configure)
        {
            ProjectSetup.EnsureFolder(MaterialFolder);
            Shader shader = Shader.Find(shaderName) ?? throw new InvalidOperationException("shader not found: " + shaderName);
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.enableInstancing = false;
            configure(material);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The kit's vinyl surface: vertex colours lit by the look (or unlit), tinted where the palette says.</summary>
        public static Material Vinyl(string name, Color tint, bool unlit, float gloss = 0.35f)
        {
            return Material(name, ToonShaderIds.ToonVinylShader, m =>
            {
                m.SetColor("_TintColor", tint);
                m.SetFloat("_ToonEmission", unlit ? 1f : 0f);
                m.SetFloat("_ToonFogAmount", 0f);
                m.SetFloat("_VinylGloss", unlit ? 0f : gloss);
                m.SetFloat("_VinylRim", unlit ? 0f : 1f);
            });
        }

        /// <summary>The kit's ink outline (inverted hull), drawn as a second material of the same renderer.</summary>
        public static Material Outline(string name, float width)
        {
            return Material(name, "StudioKit/ToonOutline", m =>
            {
                m.SetColor("_OutlineColor", Ink);
                m.SetFloat("_OutlineWidth", width);
                m.SetFloat("_ToonFogAmount", 0f);
            });
        }

        /// <summary>The hero's wraps (the art sheet's recipe, decision D2) over the cast hands' UV0.</summary>
        public static Material Wraps()
        {
            return Material("HeroWraps", "BlowsPerMinute/WrappedHands", m =>
            {
                m.SetColor("_WrapColor", new Color32(0x27, 0xB3, 0x9E, 0xFF));
                m.SetColor("_SeamColor", new Color32(0x17, 0x78, 0x6A, 0xFF));
                m.SetColor("_EdgeColor", new Color32(0xF4, 0xED, 0xE1, 0xFF));
                m.SetColor("_ArmColor", new Color32(0x1E, 0x9E, 0x8C, 0xFF));
            });
        }

        // ---- the look ---------------------------------------------------------------------------------------------------
        /// <summary>The stage's vinyl look: the art sheet's hard terminator and a dark hall's ambient.</summary>
        public static ToonVinylLook Look()
        {
            ProjectSetup.EnsureFolder(Folder);
            var look = AssetDatabase.LoadAssetAtPath<ToonVinylLook>(LookPath);
            if (look == null)
            {
                look = ScriptableObject.CreateInstance<ToonVinylLook>();
                AssetDatabase.CreateAsset(look, LookPath);
            }

            var serialized = new SerializedObject(look);
            serialized.FindProperty("softness").floatValue = 0.02f;
            serialized.FindProperty("lambert").floatValue = 0.2f;
            serialized.FindProperty("shadowTint").colorValue = new Color(0.62f, 0.55f, 0.74f);
            serialized.FindProperty("keyColor").colorValue = new Color(1f, 0.95f, 0.86f);
            serialized.FindProperty("keyIntensity").floatValue = 1.0f;
            serialized.FindProperty("directIntensity").floatValue = 0.7f;
            serialized.FindProperty("skyAmbient").colorValue = new Color(0.78f, 0.80f, 1f);
            serialized.FindProperty("groundAmbient").colorValue = new Color(0.55f, 0.50f, 0.68f);
            serialized.FindProperty("ambientIntensity").floatValue = 0.36f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            string problem = look.Validate();
            if (problem != null)
            {
                throw new InvalidOperationException("stage look: " + problem);
            }

            EditorUtility.SetDirty(look);
            return look;
        }

        // ---- colours (the art sheet's helpers, sRGB) -------------------------------------------------------------------
        /// <summary>The art sheet's <c>desat</c>: <paramref name="amount"/> of the saturation kept, times <paramref name="darken"/>.</summary>
        public static Color Desaturate(Color rgb, float amount, float darken = 1f)
        {
            float grey = 0.3f * rgb.r + 0.59f * rgb.g + 0.11f * rgb.b;
            return new Color((grey + (rgb.r - grey) * amount) * darken, (grey + (rgb.g - grey) * amount) * darken,
                (grey + (rgb.b - grey) * amount) * darken, 1f);
        }

        /// <summary><paramref name="rgb"/> times <paramref name="scale"/> plus <paramref name="lift"/>, clamped.</summary>
        public static Color Brighten(Color rgb, float scale, float lift)
        {
            return new Color(Mathf.Min(1f, rgb.r * scale + lift), Mathf.Min(1f, rgb.g * scale + lift),
                Mathf.Min(1f, rgb.b * scale + lift), 1f);
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString("#" + hex, out Color color)
                ? color
                : throw new ArgumentException("not a colour: " + hex, nameof(hex));
        }
    }
}
