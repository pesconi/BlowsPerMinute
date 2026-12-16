using System;
using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// The fury is fair (L.7d, T49): it never swallows a strike the player was shown, and it never dumps the strikes it held
    /// back on its exit: whatever comes after is warned in full, on the music's grid, with slack to react.
    /// </summary>
    public sealed class FuryFairnessTests
    {
        private const double WindUp = 1d;
        private const double Eps = 1e-6d;

        // 120 bpm: a sequence on beats 4, 5, 6 (a beat apart), then 12, 13, 14 and one alone on 20; a pass of 24 beats; a fury of 4.
        private const string Chart = "B1|120|4|16:0;20:0;24:0;48:0;52:0;56:0;80:0";
        // The same with a strike on beat 15.5, three and a half beats after the fury ends.
        private const string DenseChart = "B1|120|4|16:0;20:0;24:0;48:0;52:0;56:0;62:0;80:0";
        private const int FuryBeats = 4;
        private const int End = 24;

        private static FightReferee Referee(double recovery = FightTuning.DefaultFuryRecoveryBeats, string chart = Chart)
        {
            Assert.IsTrue(BeatMap.TryRead(chart, out BeatMap map), chart);
            ChartRules rules = FightKinds.Rules(HitWindows.FromMilliseconds(45, 90, 150), HitWindows.FromMilliseconds(60, 130, 180),
                GestureSettings.Default);
            var tuning = new FightTuning(1, 20, 1, 1, 1, 3, 4, 3, 4, furyRecoveryBeats: recovery);
            return new FightReferee(map, rules, tuning, FuryBeats, End);
        }

        private static void PlayTo(FightReferee referee, double from, double to)
        {
            for (double beat = from; beat <= to + Eps; beat += 0.05d)
            {
                referee.Update(beat * referee.SecondsPerBeat);
            }
        }

        [Test]
        public void TheFuryWaitsForTheSequenceInProgressAndHoldsNoWarnedStrike()
        {
            FightReferee referee = Referee();
            PlayTo(referee, 0d, 5.2d);
            referee.Score.Defend(FightKind.Straight, true); // the stamina runs out in the middle of the sequence 4, 5, 6
            PlayTo(referee, 5.25d, 8.5d);

            Assert.IsTrue(referee.Score.Lethargic);
            Assert.AreEqual(7, referee.FuryStartBeat, "the first beat where nothing is warned or tied to the next");
            for (int i = 0; i < 3; i++)
            {
                Assert.IsFalse(referee.HeldBack(i), "the strike " + i + " of the sequence was shown: it is thrown");
            }
        }

        [Test]
        public void TheFuryDoesNotBeginOnTheBeatAStrikeIsWarned()
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map));
            Assert.IsTrue(FuryEntry.IsClean(map, 3, WindUp), "the strike of beat 4 is not warned yet: the fury holds it back whole");
            Assert.IsFalse(FuryEntry.IsClean(map, 4, WindUp), "the strike of beat 4 is warned");
            Assert.IsFalse(FuryEntry.IsClean(map, 5, WindUp), "the sequence 4, 5, 6 would be cut");
            Assert.IsTrue(FuryEntry.IsClean(map, 7, WindUp));
            Assert.AreEqual(3, FuryEntry.EarliestStart(map, 3, End, WindUp));
            Assert.AreEqual(7, FuryEntry.EarliestStart(map, 4, End, WindUp));
            Assert.AreEqual(8, FuryEntry.EarliestStart(map, 8, End, WindUp));
            Assert.AreEqual(-1, FuryEntry.EarliestStart(map, End - 1, End, WindUp), "too little of the pass is left for a fury");
        }

        [Test]
        public void OnTheExitNothingPendingIsDumpedAndTheFirstStrikeIsWarnedWithSlack()
        {
            FightReferee referee = Referee();
            PlayTo(referee, 0d, 8.2d);
            referee.Score.Defend(FightKind.Straight, true);
            PlayTo(referee, 8.25d, 13.9d);

            Assert.AreEqual(8, referee.FuryStartBeat);
            Assert.AreEqual(12, referee.FuryEndBeat);
            for (int i = 3; i < 6; i++)
            {
                Assert.IsTrue(referee.HeldBack(i), "the strike on beat " + referee.BeatOf(i) + " would arrive on the exit");
            }

            Assert.IsFalse(referee.HeldBack(6));
            Assert.IsTrue(referee.Silent(12.5d), "nothing is warned on the stage right after the fury");
            Assert.IsFalse(referee.Silent(referee.BeatOf(6) - WindUp), "the first strike after it is warned in full");
            AssertSlack(referee, FightTuning.DefaultFuryRecoveryBeats);
        }

        [Test]
        public void TheRecoveryIsData()
        {
            FightReferee normal = Referee(chart: DenseChart);
            PlayTo(normal, 0d, 8.2d);
            normal.Score.Defend(FightKind.Straight, true);
            PlayTo(normal, 8.25d, 13.9d);
            Assert.IsFalse(normal.HeldBack(6), "with the usual recovery the strike on beat 15.5 comes, warned on 14.5");
            AssertSlack(normal, FightTuning.DefaultFuryRecoveryBeats);

            FightReferee longer = Referee(3d, DenseChart);
            PlayTo(longer, 0d, 8.2d);
            longer.Score.Defend(FightKind.Straight, true);
            PlayTo(longer, 8.25d, 13.9d);
            Assert.IsTrue(longer.HeldBack(6), "with three beats of recovery the same strike is too close to the fury");
            AssertSlack(longer, 3d);
            Assert.IsNotEmpty(new FightTuning(1, 20, 1, 1, 1, 3, 4, 3, 4, furyRecoveryBeats: 9d).Validate(), "a recovery out of range is refused");
        }

        // Every strike thrown after a fury is warned (its beat minus the wind-up) at least the recovery after the fury's end.
        private static void AssertSlack(FightReferee referee, double recovery)
        {
            for (int i = 0; i < referee.EventCount; i++)
            {
                if (referee.BeatOf(i) < referee.FuryStartBeat || referee.HeldBack(i))
                {
                    continue;
                }

                Assert.GreaterOrEqual(referee.BeatOf(i) - WindUp, referee.FuryEndBeat + recovery - Eps,
                    "the strike on beat " + referee.BeatOf(i) + " is warned too soon after the fury");
            }
        }

        [Test]
        public void ARestartedPassBeginsAtTheGivenBeatAndWarnsTheFirstStrikeInFull()
        {
            FightReferee referee = Referee();
            referee.BeginPass(4d); // the loop: the fight starts on beat 4; the strike of beat 5 is warned from 4, the one of beat 4 is not
            Assert.IsTrue(referee.HeldBack(0), "its warning would begin with the pass: it is not thrown");
            Assert.IsFalse(referee.HeldBack(1));
            Assert.IsTrue(referee.Silent(3.9d), "nothing is shown before the first warning");
            Assert.IsFalse(referee.Silent(4d), "the strike of beat 5 is warned from 4");
        }

        [TestCase("Rebite")]
        [TestCase("Pistao")]
        [TestCase("Piao")]
        [TestCase("Malandro")]
        [TestCase("Martelo")]
        [TestCase("Rei")]
        public void OnEveryChartTheFuryAtAnyBeatIsCleanAndLeavesTimeToReact(string id)
        {
            OpponentDefinition opponent = FightCharts.Load(Opponents.Named(id));
            SongDefinition song = opponent.Song;
            BeatMap map = song.ReadChart();
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            int furyBeats = song.TryGetPart(SongRole.Pause, out int first, out int pauseEnd) ? pauseEnd - first : FightReferee.DefaultFuryBeats;
            double worstWait = 0d;
            for (int at = 0; at < end - FightReferee.MinFuryBeats; at++)
            {
                var tuning = new FightTuning(1, 9999, 1000, 1, 1, 1, 1, 1, 1, furyRecoveryBeats: opponent.Tuning.FuryRecoveryBeats);
                var referee = new FightReferee(map, FightCharts.RulesOf(opponent), tuning, furyBeats, end, opponent.AnswerRules,
                    opponent.WindUpBeats);
                referee.BeginPass(at); // the stamina runs out on this beat of the pass
                while (referee.Score.OpponentStamina > 0)
                {
                    referee.Score.Defend(FightKind.Straight, false);
                }

                PlayTo(referee, at + 0.01d, end + 4d);
                int planned = FuryEntry.EarliestStart(map, at, end, opponent.WindUpBeats);
                if (planned < 0)
                {
                    Assert.AreEqual(0, referee.FuryEpisodes, id + ": no clean beat left in the pass, the fury waits for the next");
                    continue;
                }

                Assert.AreEqual(planned, referee.FuryStartBeat, id + ": a stamina out on beat " + at);
                worstWait = Math.Max(worstWait, planned - at);
                AssertSlack(referee, tuning.FuryRecoveryBeats);
                for (int i = 0; i < referee.EventCount; i++)
                {
                    double hit = referee.BeatOf(i);
                    if (hit >= referee.FuryStartBeat - Eps && hit < referee.FuryStartBeat + opponent.WindUpBeats - Eps)
                    {
                        Assert.Fail(id + ": a strike warned before the fury began (beat " + hit + ") was swallowed");
                    }
                }
            }

            TestContext.WriteLine(id + ": the longest wait for a clean beat is " + worstWait + " beats");
            Assert.LessOrEqual(worstWait, MaxWaitBeats, id + ": the fury waits too long for a clean beat");
        }

        private const double MaxWaitBeats = 8d; // measured: 4 on every chart
    }
}
