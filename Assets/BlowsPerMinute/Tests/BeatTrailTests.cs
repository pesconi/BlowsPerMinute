using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The beat trail (L.4h, decision D10): notes reach the target on the strike's beat, ties, bar lights, room.</summary>
    public sealed class BeatTrailTests
    {
        // 4 ticks a beat: a tap on beat 4, a swipe right on 4.5 (a pair), a tap on 5.5 (a sequence step away), a hop on 9.
        private const string Phrase = "B1|96|4|16:0;18:2;22:0;36:4";

        private static BeatTrail Trail()
        {
            Assert.IsTrue(BeatMap.TryRead(Phrase, out BeatMap map));
            return BeatTrail.FromChart(map);
        }

        [Test]
        public void ANoteReachesTheTargetOnTheBeatOfItsStrikeAndMovesOneBeatPerBeat()
        {
            BeatTrail trail = Trail();
            var notes = new TrailNote[BeatTrail.Capacity];
            int count = trail.Collect(2.5d, notes);
            Assert.AreEqual(3, count, "beats 4, 4.5 and 5.5 are inside the four beats ahead; 9 is not");
            Assert.AreEqual(1.5f, notes[0].Offset, 1e-6);
            Assert.AreEqual(2.0f, notes[1].Offset, 1e-6);
            Assert.AreEqual(3.0f, notes[2].Offset, 1e-6);
            Assert.AreEqual(0f, Offset(trail, 4d), 1e-6, "on the strike's beat the note is on the target");
            Assert.AreEqual(Offset(trail, 4d) - 0.25f, Offset(trail, 4.25d), 1e-6);
        }

        private static float Offset(BeatTrail trail, double songBeat)
        {
            var notes = new TrailNote[BeatTrail.Capacity];
            Assert.Greater(trail.Collect(songBeat, notes), 0);
            return notes[0].Offset;
        }

        [Test]
        public void ANoteStaysABriefMomentPastTheTargetThenLeaves()
        {
            BeatTrail trail = Trail();
            var notes = new TrailNote[BeatTrail.Capacity];
            int count = trail.Collect(4.2d, notes);
            Assert.AreEqual(-0.2f, notes[0].Offset, 1e-6, "still fading just after");
            Assert.AreEqual(3, count);
            Assert.AreEqual(2, trail.Collect(4.31d, notes), "gone once past the fading time");
            Assert.AreEqual(0.19f, notes[0].Offset, 1e-5);
        }

        [Test]
        public void TheSignIsTheStrikesOwnAndTheTiesAreThePairAndTheSequence()
        {
            BeatTrail trail = Trail();
            var notes = new TrailNote[BeatTrail.Capacity];
            trail.Collect(4d, notes);
            Assert.AreEqual(StrikeSign.Tap, notes[0].Sign);
            Assert.AreEqual(StrikeSign.SwipeRight, notes[1].Sign);
            Assert.AreEqual(StrikeLink.Pair, notes[0].LinkNext, "half a beat apart");
            Assert.AreEqual(StrikeLink.Sequence, notes[1].LinkNext, "a beat apart");
            Assert.AreEqual(StrikeLink.None, notes[2].LinkNext, "the next strike is far or not on the trail");
        }

        [Test]
        public void TheBarsLightsCountOneToFourWithTheMusic()
        {
            Assert.AreEqual(-1, BeatTrail.LightAt(-0.5d, 4));
            Assert.AreEqual(0, BeatTrail.LightAt(0d, 4));
            Assert.AreEqual(3, BeatTrail.LightAt(3.99d, 4));
            Assert.AreEqual(0, BeatTrail.LightAt(4d, 4));
            Assert.AreEqual(2, BeatTrail.LightAt(10.5d, 4));
        }

        [Test]
        public void TheWarmUpTrailIsATapOnEveryCountedBeat()
        {
            BeatTrail trail = BeatTrail.Taps(FightDirector.WarmUpFirstBeat, 16);
            var notes = new TrailNote[BeatTrail.Capacity];
            int count = trail.Collect(FightDirector.WarmUpFirstBeat - 1d, notes);
            Assert.AreEqual(4, count, "beats 4 to 7 are within four beats of beat 3");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(StrikeSign.Tap, notes[i].Sign);
                Assert.AreEqual(1f + i, notes[i].Offset, 1e-6);
                Assert.AreEqual(i + 1 < count ? StrikeLink.Sequence : StrikeLink.None, notes[i].LinkNext);
            }
        }

        [Test]
        public void NoChartOfTheFightCrowdsThePoolOfNotes()
        {
            foreach (OpponentSpec spec in Opponents.All)
            {
                BeatMap map = FightCharts.Load(spec).Song.ReadChart();
                BeatTrail trail = BeatTrail.FromChart(map);
                var notes = new TrailNote[BeatTrail.Capacity];
                double end = map.Beat(map.EventCount - 1) + 1d;
                for (double beat = 0d; beat < end; beat += 0.125d)
                {
                    int inReach = 0;
                    for (int i = 0; i < map.EventCount; i++)
                    {
                        double offset = map.Beat(i) - beat;
                        inReach += offset >= -BeatTrail.AfterBeats && offset <= BeatTrail.AheadBeats ? 1 : 0;
                    }

                    Assert.LessOrEqual(inReach, BeatTrail.Capacity, spec.Id + " at beat " + beat + ": the pool must hold what is in reach");
                    Assert.AreEqual(inReach, trail.Collect(beat, notes), spec.Id + " at beat " + beat);
                }
            }
        }

        [Test]
        public void ABadListIsRefused()
        {
            Assert.Throws<System.ArgumentException>(() => new BeatTrail(new[] { 2d, 1d }, new[] { StrikeSign.Tap, StrikeSign.Tap }));
            Assert.Throws<System.ArgumentException>(() => new BeatTrail(new[] { 1d }, new[] { StrikeSign.None }));
            Assert.Throws<System.ArgumentException>(() => new BeatTrail(new[] { 1d, 2d }, new[] { StrikeSign.Tap }));
        }

        [Test]
        public void TheFuryShowsOnlyTheBeatsOfItsOwnStretchOnTheTrailOfTheWholeSong()
        {
            BeatTrail taps = BeatTrail.Taps(0, 40);
            var notes = new TrailNote[BeatTrail.Capacity];
            Assert.AreEqual(1, taps.Collect(10.5d, notes, 8d, 12d), "beat 11 only: 12 is out of the stretch and 10 has left");
            Assert.AreEqual(0.5f, notes[0].Offset, 1e-6);
            Assert.AreEqual(StrikeLink.None, notes[0].LinkNext, "no tie to a beat outside the stretch");
            Assert.AreEqual(0, taps.Collect(30d, notes, 8d, 12d), "after the stretch the trail is empty");
            Assert.AreEqual(2, taps.Collect(5d, notes, 8d, 12d), "beats 8 and 9 are the ones within the four beats ahead");
            Assert.AreEqual(3f, notes[0].Offset, 1e-6);
        }

        [Test]
        public void TheFurysBlowsComeInBehindTheLastStrikesAndAreNotTiedToThem()
        {
            BeatTrail trail = Trail();
            var notes = new TrailNote[BeatTrail.Capacity];
            double at = 0d;
            int strikes;
            while ((strikes = trail.Collect(at, notes)) == 0)
            {
                at += 1d;
            }

            float last = notes[strikes - 1].Offset;
            double fury = System.Math.Ceiling(at + last);
            int count = BeatTrail.Taps(0, 200).Collect(at, notes, fury, fury + 8d, null, strikes);
            Assert.Greater(count, strikes);
            Assert.AreEqual(last, notes[strikes - 1].Offset, "the strikes stay");
            Assert.AreEqual(StrikeLink.None, notes[strikes - 1].LinkNext);
            for (int i = strikes; i < count; i++)
            {
                Assert.AreEqual(StrikeSign.Tap, notes[i].Sign);
                Assert.AreEqual(fury + (i - strikes) - at, notes[i].Offset, 1e-4d);
            }
        }
    }
}
