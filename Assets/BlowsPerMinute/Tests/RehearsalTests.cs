using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The rehearsal (L.4b, decision D9).</summary>
    public sealed class RehearsalTests
    {
        // Two bars of 4 beats, 4 ticks a beat: bar 0 empty (the rehearsal), bar 1 a phrase on beats 4, 5 and 7.
        private const string Phrase = "B1|96|4|16:0;20:2;28:3";

        private static SongDefinition.Rehearsal[] OneRehearsal =>
            new[] { new SongDefinition.Rehearsal { bar = 0, phraseBar = 1, bars = 1 } };

        private static BeatMap Read(string chart)
        {
            Assert.IsTrue(BeatMap.TryRead(chart, out BeatMap map));
            return map;
        }

        [Test]
        public void EveryPhraseOfTheFightIsRehearsedInAnEmptyBarBeforeIt()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            SongDefinition song = opponent.Song;
            Assert.IsNull(song.Validate());
            Assert.AreEqual(OpponentDefinition.RehearsalRule.All, opponent.Rehearsal.wholePhrases, "a henchman rehearses everything");
            BeatMap map = song.ReadChart();
            int bpb = song.BeatsPerBar;
            int rehearsed = 0;
            Assert.IsTrue(song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd));
            int filled = 0; // the strikes the pause borrows (T47) are cued by their own sound, not rehearsed a bar before
            for (int i = 0; i < map.EventCount; i++)
            {
                filled += map.Beat(i) >= pauseFirst && map.Beat(i) < pauseEnd ? 1 : 0;
            }

            for (int r = 0; r < song.RehearsalCount; r++)
            {
                SongDefinition.Rehearsal rehearsal = song.RehearsalAt(r);
                Assert.AreEqual(rehearsal.bar + 1, rehearsal.phraseBar);
                Assert.AreEqual(SongRole.Fight, song.PartAt(song.PartAtBeat(rehearsal.bar * bpb)).role);
                for (int i = 0; i < map.EventCount; i++)
                {
                    int bar = (int)(map.Beat(i) / bpb);
                    Assert.AreNotEqual(rehearsal.bar, bar, "no strike in a rehearsal bar");
                    rehearsed += bar == rehearsal.phraseBar ? 1 : 0;
                }
            }

            Assert.AreEqual(map.EventCount - filled, rehearsed, "every strike of the fight is rehearsed a bar before");
            var plan = new RehearsalPlan(map, Rehearsals(song), bpb, opponent.Rehearsal);
            Assert.AreEqual(map.EventCount - filled, plan.Count);
            for (int i = 0; i < plan.Count; i++)
            {
                Assert.AreEqual(map.Beat(plan.Event(i)) - bpb, plan.Beat(i), 1e-9, "the cue is the strike a bar earlier");
                Assert.AreEqual((FightKind)map.Kind(plan.Event(i)), plan.Kind(i));
            }
        }

        [Test]
        public void TheCuesFollowThePhraseAndTheBossRehearsesLessAndLess()
        {
            BeatMap map = Read("B1|96|4|16:0;20:2;28:3;48:0;52:0;56:2;80:3;84:0");
            var rehearsals = new[]
            {
                new SongDefinition.Rehearsal { bar = 0, phraseBar = 1, bars = 1 },
                new SongDefinition.Rehearsal { bar = 2, phraseBar = 3, bars = 1 },
                new SongDefinition.Rehearsal { bar = 4, phraseBar = 5, bars = 1 },
            };
            var all = new RehearsalPlan(map, rehearsals, 4, new OpponentDefinition.RehearsalRule(OpponentDefinition.RehearsalRule.All, 0, 0));
            Assert.AreEqual(8, all.Count);
            Assert.AreEqual(0d, all.Beat(0), 1e-9);
            Assert.AreEqual(FightKind.FromLeft, all.Kind(1));
            Assert.AreEqual(3d, all.Beat(2), 1e-9);

            var boss = new OpponentDefinition.RehearsalRule(1, 2, 1);
            Assert.AreEqual(3, boss.StrikesFor(0, 3), "whole");
            Assert.AreEqual(2, boss.StrikesFor(1, 3));
            Assert.AreEqual(1, boss.StrikesFor(2, 3));
            Assert.AreEqual(0, boss.StrikesFor(5, 3), "never under none");
            var less = new RehearsalPlan(map, rehearsals, 4, boss);
            Assert.AreEqual(3 + 2 + 1, less.Count);
            Assert.AreEqual(16d, less.Beat(5), 1e-9, "the third phrase shows only its first strike");
        }

        [Test]
        public void TheFistGlowsOnItsCueAndIsDarkBetween()
        {
            var plan = new RehearsalPlan(Read(Phrase), OneRehearsal, 4, new OpponentDefinition.RehearsalRule(999, 0, 0));
            Assert.AreEqual(1f, plan.GlowAt(0d, out FightKind kind, out _), 1e-5f);
            Assert.AreEqual(FightKind.Straight, kind);
            Assert.AreEqual(0f, plan.GlowAt(2.7d, out _, out _), 1e-5f, "nothing on beat 2 of the rehearsal");
            Assert.AreEqual(1f, plan.GlowAt(3d, out kind, out _), 1e-5f);
            Assert.AreEqual(FightKind.FromRight, kind);
            Assert.AreEqual(0f, plan.GlowAt(4.5d, out _, out _), "the rehearsal is over");
            Assert.AreEqual(1f, plan.GlowAt(1d, out kind, out _), 1e-5f, "a jump back finds its place");
            Assert.AreEqual(FightKind.FromLeft, kind);
        }

        [Test]
        public void EachKindStrikesWithItsOwnFist()
        {
            Assert.AreEqual(0, OpponentRig.SideOf(FightKind.Straight));
            Assert.AreEqual(0, OpponentRig.SideOf(FightKind.FromLeft));
            Assert.AreEqual(1, OpponentRig.SideOf(FightKind.FromRight));
        }

        [Test]
        public void ASongRefusesARehearsalThatCarriesAStrikeOrShowsNothing()
        {
            var song = ScriptableObject.CreateInstance<SongDefinition>();
            try
            {
                var clip = AudioClip.Create("silence", 4410, 1, 44100, false);
                var parts = new[] { new SongDefinition.Part { name = "A", role = SongRole.Fight, firstBar = 0, bars = 3 } };
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts, OneRehearsal);
                Assert.IsNull(song.Validate());
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts,
                    new[] { new SongDefinition.Rehearsal { bar = 1, phraseBar = 2, bars = 1 } });
                Assert.AreEqual("a rehearsal bar carries a strike", song.Validate());
                song.Set("test", new[] { clip }, 96000, 4, "B1|96|4|16:0", parts,
                    new[] { new SongDefinition.Rehearsal { bar = 0, phraseBar = 2, bars = 1 } });
                Assert.AreEqual("a rehearsal shows an empty phrase", song.Validate());
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts,
                    new[] { new SongDefinition.Rehearsal { bar = 0, phraseBar = 0, bars = 1 } });
                Assert.AreEqual("a rehearsal is out of order or out of the song", song.Validate());
                Object.DestroyImmediate(clip);
            }
            finally
            {
                Object.DestroyImmediate(song);
            }
        }

        [Test]
        public void ASongRefusesAFuryLayerThatIsNotOneOfItsLayers()
        {
            var song = ScriptableObject.CreateInstance<SongDefinition>();
            try
            {
                var clip = AudioClip.Create("silence", 4410, 1, 44100, false);
                var parts = new[] { new SongDefinition.Part { name = "A", role = SongRole.Fight, firstBar = 0, bars = 3 } };
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts, OneRehearsal, 0);
                Assert.IsNull(song.Validate());
                Assert.AreEqual(0, song.FuryLayer);
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts, OneRehearsal, 1);
                Assert.AreEqual("the fury layer is not one of the layers", song.Validate());
                song.Set("test", new[] { clip }, 96000, 4, Phrase, parts, OneRehearsal);
                Assert.AreEqual(-1, song.FuryLayer);
                Object.DestroyImmediate(clip);
            }
            finally
            {
                Object.DestroyImmediate(song);
            }
        }

        private static SongDefinition.Rehearsal[] Rehearsals(SongDefinition song)
        {
            var all = new SongDefinition.Rehearsal[song.RehearsalCount];
            for (int i = 0; i < all.Length; i++)
            {
                all[i] = song.RehearsalAt(i);
            }

            return all;
        }
    }
}
