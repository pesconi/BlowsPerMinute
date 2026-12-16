using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>T47: the pause part carries strikes, so a fury that ends in it (or a fight that reaches it) is never left idle.</summary>
    public sealed class PauseFillTests
    {
        // 4 ticks a beat; strikes on beats 4, 5, 6 (a hop), 9 and 25. The pause: 8 beats from 12; nothing in it.
        private const string Phrase = "B1|96|4|16:0;20:2;24:4;36:0;100:0";

        private static BeatMap Map()
        {
            Assert.IsTrue(BeatMap.TryRead(Phrase, out BeatMap map));
            return map;
        }

        [Test]
        public void ThePauseRepeatsTheStrikesOfTheStretchBeforeItShiftedByItsLength()
        {
            BeatMap filled = PauseFill.Apply(Map(), 12, 8);
            Assert.AreEqual(9, filled.EventCount, "the 4 before it, 4 copies, the one after");
            Assert.AreEqual(12d, filled.Beat(4), 1e-9, "beat 4 shifted by the 8 beats");
            Assert.AreEqual(13d, filled.Beat(5), 1e-9);
            Assert.AreEqual(14d, filled.Beat(6), 1e-9);
            Assert.AreEqual(17d, filled.Beat(7), 1e-9);
            Assert.AreEqual(25d, filled.Beat(8), 1e-9);
            Assert.AreEqual(Map().Kind(2), filled.Kind(6), "a copy keeps its kind");
            for (int i = 1; i < filled.EventCount; i++)
            {
                Assert.GreaterOrEqual(filled.Tick(i), filled.Tick(i - 1), "in order");
            }
        }

        [Test]
        public void FillingTwiceOrAChartThatAlreadyCarriesStrikesInThePauseChangesNothing()
        {
            BeatMap filled = PauseFill.Apply(Map(), 12, 8);
            Assert.AreSame(filled, PauseFill.Apply(filled, 12, 8));
        }

        [Test]
        public void NoPauseNoRoomBeforeItOrNothingBeforeItLeavesTheChartAlone()
        {
            BeatMap map = Map();
            Assert.AreSame(map, PauseFill.Apply(map, 12, 0));
            Assert.AreSame(map, PauseFill.Apply(map, 4, 8), "the stretch before it does not fit");
            Assert.AreSame(map, PauseFill.Apply(map, 40, 8), "nothing in the 8 beats before it");
            Assert.Throws<System.ArgumentNullException>(() => PauseFill.Apply(null, 12, 8));
        }

        [TestCase("Rebite")]
        [TestCase("Pistao")]
        [TestCase("Piao")]
        [TestCase("Malandro")]
        [TestCase("Martelo")]
        [TestCase("Rei")]
        public void NoOpponentStandsIdleForLongerThanTheSongsOwnQuietestStretchAndThePauseHasStrikes(string id)
        {
            var opponent = FightCharts.Load(Opponents.Named(id));
            SongDefinition song = opponent.Song;
            Assert.IsTrue(song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd));
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            Assert.IsTrue(BeatMap.TryRead(song.Chart, out BeatMap raw));
            BeatMap map = song.ReadChart();

            Assert.AreEqual(0, Within(raw, pauseFirst, pauseEnd), id + ": the written chart leaves the pause empty (the cause of T47)");
            Assert.Greater(Within(map, pauseFirst, pauseEnd), 0, id + ": the pause carries strikes");
            double rawGap = LongestGap(raw, end);
            double gap = LongestGap(map, end);
            Assert.Greater(rawGap, 2 * song.BeatsPerBar * 2, id + ": the idle stretch it had, in beats: " + rawGap);
            Assert.LessOrEqual(gap, FightReferee.DefaultFuryBeats / 2, id + ": the longest wait between two strikes, in beats: " + gap);
            Assert.IsNull(opponent.Validate(), id);
        }

        private static int Within(BeatMap map, int first, int end)
        {
            int count = 0;
            for (int i = 0; i < map.EventCount; i++)
            {
                count += map.Beat(i) >= first && map.Beat(i) < end ? 1 : 0;
            }

            return count;
        }

        // The longest wait between two strikes after the first one, up to the end part.
        private static double LongestGap(BeatMap map, int end)
        {
            double longest = 0d;
            for (int i = 1; i < map.EventCount && map.Beat(i) < end; i++)
            {
                longest = System.Math.Max(longest, map.Beat(i) - map.Beat(i - 1));
            }

            return longest;
        }
    }
}
