using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// L.7g (T51): the fury comes on any bar of the fight, so the fury layer of every track (the pause's drums, repeated) must
    /// sound in every bar where a fury can happen (the fight's bars and the pause's) and only there: the count-in, the
    /// intro and the end stay free of it. The game raises the layer's volume only in the fury itself.
    /// </summary>
    public sealed class FuryLayerTests
    {
        private const float Sounding = 0.01f;
        private const float Silent = 1e-3f;
        private const double TailSeconds = 0.05d; // what rings past the end of the bar before

        [TestCaseSource(typeof(FightRobot), nameof(FightRobot.Ids))]
        public void TheFuryLayerCoversEveryBarOfTheFuryPhaseAndOnlyThose(string id)
        {
            SongDefinition song = new FightRobot(id).Opponent.Song;
            string path = AssetDatabase.GetAssetPath(song.Layers[song.FuryLayer]);
            float[] samples = ReadMono16(path, out int rate);
            double barSeconds = song.BeatsPerBar * 60d / song.BeatsPerMinute;
            for (int i = 0; i < song.PartCount; i++)
            {
                SongDefinition.Part part = song.PartAt(i);
                bool fury = part.role == SongRole.Fight || part.role == SongRole.Pause;
                for (int bar = part.firstBar; bar < part.firstBar + part.bars; bar++)
                {
                    int from = (int)Math.Round((bar * barSeconds + (fury ? 0d : TailSeconds)) * rate);
                    int to = Math.Min(samples.Length, (int)Math.Round((bar + 1) * barSeconds * rate));
                    float peak = Peak(samples, from, to);
                    if (fury)
                    {
                        Assert.Greater(peak, Sounding, id + ": the fury layer is silent in bar " + bar + " (" + part.role + ")");
                    }
                    else
                    {
                        Assert.Less(peak, Silent, id + ": the fury layer sounds in bar " + bar + " (" + part.role + ")");
                    }
                }
            }
        }

        private static float Peak(float[] samples, int from, int to)
        {
            float peak = 0f;
            for (int i = from; i < to; i++)
            {
                peak = Math.Max(peak, Math.Abs(samples[i]));
            }
            return peak;
        }

        /// <summary>A 16-bit mono PCM wave (the only format the audio tools write).</summary>
        private static float[] ReadMono16(string assetPath, out int rate)
        {
            byte[] bytes = File.ReadAllBytes(assetPath);
            Assert.AreEqual("RIFF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4), assetPath);
            rate = BitConverter.ToInt32(bytes, 24);
            Assert.AreEqual(1, BitConverter.ToInt16(bytes, 22), assetPath + ": mono");
            Assert.AreEqual(16, BitConverter.ToInt16(bytes, 34), assetPath + ": 16 bits");
            int at = 12;
            while (at + 8 <= bytes.Length)
            {
                string chunk = System.Text.Encoding.ASCII.GetString(bytes, at, 4);
                int size = BitConverter.ToInt32(bytes, at + 4);
                if (chunk == "data")
                {
                    var samples = new float[size / 2];
                    for (int i = 0; i < samples.Length; i++)
                    {
                        samples[i] = BitConverter.ToInt16(bytes, at + 8 + 2 * i) / 32768f;
                    }
                    return samples;
                }
                at += 8 + size + (size & 1);
            }
            Assert.Fail(assetPath + ": no data chunk");
            return null;
        }
    }
}
