using System;
using System.IO;
using System.Security.Cryptography;
using JungleDegree.StudioKit.Editor;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Editor
{
    /// <summary>
    /// Turns a song written by <c>Tools/audio/faixa_rebite.py</c> (<c>Audio/&lt;name&gt;_Song.json</c>, format
    /// <see cref="Format"/>, beside its layers) into a <see cref="SongDefinition"/> asset in <c>Data/</c>: the layers are
    /// imported as rhythm music and must be the script's bytes (their SHA-256 is checked against the JSON's), the chart and
    /// the parts are copied as they are, and the song must pass <see cref="SongDefinition.Validate"/>. Anything else stops
    /// the configuration with the reason.
    /// </summary>
    public static class SongImport
    {
        public const string Format = "blowsperminute.song/2";
        public const string DataFolder = "Assets/BlowsPerMinute/Data";
        public const string HowToMake = "py -3 Tools/audio/faixa_rebite.py (faixa_pistao.py for track 2, faixa_malandro.py for track 4, faixa_martelo.py for track 5; prepara_faixa.py build for the recorded rock)";
        public const string WarmUpSong = "Aquecimento";
        public const int MaxJsonBytes = 64 * 1024;

        [Serializable]
        private sealed class SongJson
        {
            public string format;
            public string name;
            public int milliBpm;
            public int beatsPerBar;
            public string chart;
            public PartJson[] parts;
            public RehearsalJson[] rehearsals;
            public string[] layers;
            public string[] sha256;
        }

        [Serializable]
        private sealed class PartJson
        {
            public string name;
            public string role;
            public int firstBar;
            public int bars;
        }

        [Serializable]
        private sealed class RehearsalJson
        {
            public int bar;
            public int phraseBar;
            public int bars;
        }

        /// <summary>The layer file that holds a song's fury drums (<c>&lt;Song&gt;_Fury.wav</c>).</summary>
        private const string FurySuffix = "_Fury.wav";

        public static string AssetPath(string name) => DataFolder + "/" + name + ".asset";

        /// <summary>Imports (or refreshes) the song called <paramref name="name"/> and returns its asset.</summary>
        public static SongDefinition Import(string name)
        {
            string jsonPath = StageBuilder.AudioFolder + "/" + name + "_Song.json";
            if (!File.Exists(jsonPath) || new FileInfo(jsonPath).Length > MaxJsonBytes)
            {
                throw new InvalidOperationException($"{jsonPath} is missing or too big (make it with {HowToMake})");
            }

            SongJson json = JsonUtility.FromJson<SongJson>(File.ReadAllText(jsonPath));
            if (json == null || json.format != Format || json.name != name || json.layers == null || json.sha256 == null
                || json.layers.Length != json.sha256.Length || json.parts == null || json.parts.Length > SongDefinition.MaxParts
                || json.rehearsals == null || json.rehearsals.Length > SongDefinition.MaxRehearsals)
            {
                throw new InvalidOperationException(jsonPath + " is not a " + Format + " song named " + name);
            }

            var clips = new AudioClip[json.layers.Length];
            int furyLayer = -1;
            for (int i = 0; i < clips.Length; i++)
            {
                string file = json.layers[i];
                if (string.IsNullOrEmpty(file) || file != Path.GetFileName(file) || !file.EndsWith(".wav", StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(jsonPath + ": bad layer name " + file);
                }

                if (file.EndsWith(FurySuffix, StringComparison.Ordinal))
                {
                    if (furyLayer >= 0)
                    {
                        throw new InvalidOperationException(jsonPath + ": two fury layers");
                    }

                    furyLayer = i;
                }

                string path = StageBuilder.AudioFolder + "/" + file;
                string hash = File.Exists(path) ? Sha256(path) : "missing";
                if (!string.Equals(hash, json.sha256[i], StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"{path} is not the script's ({hash}); run {HowToMake}");
                }

                clips[i] = AudioClipImport.Load(path, AudioClipRole.RhythmMusic, HowToMake);
            }

            var parts = new SongDefinition.Part[json.parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                PartJson part = json.parts[i];
                parts[i] = new SongDefinition.Part { name = part.name, role = Role(part.role, jsonPath), firstBar = part.firstBar, bars = part.bars };
            }

            var rehearsals = new SongDefinition.Rehearsal[json.rehearsals.Length];
            for (int i = 0; i < rehearsals.Length; i++)
            {
                RehearsalJson r = json.rehearsals[i];
                rehearsals[i] = new SongDefinition.Rehearsal { bar = r.bar, phraseBar = r.phraseBar, bars = r.bars };
            }

            ProjectSetup.EnsureFolder(DataFolder);
            string assetPath = AssetPath(name);
            var song = AssetDatabase.LoadAssetAtPath<SongDefinition>(assetPath);
            if (song == null)
            {
                song = ScriptableObject.CreateInstance<SongDefinition>();
                AssetDatabase.CreateAsset(song, assetPath);
            }

            song.Set(name, clips, json.milliBpm, json.beatsPerBar, json.chart, parts, rehearsals, furyLayer);
            string problem = song.Validate();
            if (problem != null)
            {
                throw new InvalidOperationException(name + ": " + problem);
            }

            EditorUtility.SetDirty(song);
            return song;
        }

        /// <summary>Loads an effect made by the same script.</summary>
        public static AudioClip Effect(string name)
        {
            return AudioClipImport.Load(StageBuilder.AudioFolder + "/Efeito_" + name + ".wav", AudioClipRole.Effect, HowToMake);
        }

        private static SongRole Role(string role, string where)
        {
            switch (role)
            {
                case "count":
                    return SongRole.Count;
                case "intro":
                    return SongRole.Intro;
                case "fight":
                    return SongRole.Fight;
                case "pause":
                    return SongRole.Pause;
                case "end":
                    return SongRole.End;
                case "warmup":
                    return SongRole.WarmUp;
                default:
                    throw new InvalidOperationException(where + ": unknown part role " + role);
            }
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] digest = sha.ComputeHash(stream);
                return BitConverter.ToString(digest).Replace("-", string.Empty).ToLowerInvariant();
            }
        }
    }
}
