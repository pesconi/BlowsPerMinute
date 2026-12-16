using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// Where a fury's cycle stands on a small chart (T49, T51): it never swallows a strike the player was shown, and what comes
    /// after it is warned in full. The six songs, on every beat, are in <see cref="FightFlowTests"/>.
    /// </summary>
    public sealed class FuryPlanTests
    {
        private const double WindUp = 1d;
        private const double Eps = 1e-6d;

        // 120 bpm: a sequence on beats 4, 5, 6 (a beat apart), then 12, 13, 14 and one alone on 20; a pass of 24 beats; a fury of 4.
        private const string Chart = "B1|120|4|16:0;20:0;24:0;48:0;52:0;56:0;80:0";
        private const int FuryBeats = 4;
        private const int End = 24;

        private static BeatMap Map()
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map), Chart);
            return map;
        }

        private static FightReferee Referee(int recovery = 1, int loopStart = 0)
        {
            ChartRules rules = FightKinds.Rules(HitWindows.FromMilliseconds(45, 90, 150), HitWindows.FromMilliseconds(60, 130, 180),
                GestureSettings.Default);
            var tuning = new FightTuning(1, 20, 1, 1, 1, 3, 4, 3, 4, slumpBeats: 1, recoveryBeats: recovery);
            return new FightReferee(Map(), rules, tuning, FuryBeats, End, loopStartBeat: loopStart);
        }

        private static void PlayTo(FightReferee referee, double from, double to)
        {
            for (double beat = from; beat <= to + Eps; beat += 0.05d)
            {
                referee.Update(beat * referee.SecondsPerBeat);
            }
        }

        [Test]
        public void TheStrikesOfASequenceAreWarnedTogether()
        {
            CollectionAssert.AreEqual(new[] { 3d, 3d, 3d, 11d, 11d, 11d, 19d }, FuryPlan.WarningStarts(Map(), WindUp));
        }

        [Test]
        public void TheExhaustionWaitsForEveryStrikeAlreadyWarned()
        {
            double[] warned = FuryPlan.WarningStarts(Map(), WindUp);
            int Start(double now, double known) => FuryPlan.EarliestStart(Map(), warned, i => true, now, known, 0, End);
            Assert.AreEqual(2, Start(1.2d, 1.2d), "the next beat, with nothing warned");
            Assert.AreEqual(7, Start(3d, 3d), "the whole sequence 4, 5, 6 is thrown");
            Assert.AreEqual(8, Start(7.5d, 7.5d));
            Assert.AreEqual(15, Start(7.5d, 11d), "a warning scheduled ahead counts as given");
            Assert.AreEqual(End + 7, Start(22d, End + 3d), "and so does one of the next pass");
            Assert.AreEqual(4, FuryPlan.EarliestStart(Map(), warned, i => false, 3.5d, 3.5d, 0, End), "a strike held back is not waited for");
        }

        [Test]
        public void TheFuryEndsWhereTheRecoveryMeetsAWarning()
        {
            double[] warned = FuryPlan.WarningStarts(Map(), WindUp);
            Assert.AreEqual(17, FuryPlan.End(warned, 12, 4, 2, 0, End), "a beat longer: the strike of beat 20 is warned from 19");
            Assert.AreEqual(17, FuryPlan.End(warned, 14, 4, 2, 0, End), "a beat shorter");
            Assert.AreEqual(12, FuryPlan.End(warned, 8, 4, 2, 0, End), "nothing near enough: the data's length");
            Assert.AreEqual(End + 1, FuryPlan.End(warned, 20, 4, 2, 0, End), "the first warning of the next pass");
        }

        [Test]
        public void AStaminaSpentInASequenceHoldsNothingOfItBackAndHoldsWhatFollowsWhole()
        {
            FightReferee referee = Referee();
            PlayTo(referee, 0d, 5.2d);
            referee.Score.Defend(FightKind.Straight, true); // the stamina runs out in the middle of the sequence 4, 5, 6
            PlayTo(referee, 5.25d, 13.9d);
            Assert.AreEqual(8, referee.FuryStartBeat, "a beat of exhaustion after the sequence");
            Assert.AreEqual(12, referee.FuryEndBeat);
            for (int i = 0; i < referee.EventCount; i++)
            {
                Assert.AreEqual(i >= 3 && i < 6, referee.HeldBack(i), "only the sequence warned on beat 11 is in the cycle: strike " + i);
            }

            Assert.IsTrue(referee.Opening(6), "the attack opens again with the strike of beat 20");
        }

        [Test]
        public void ALongerRecoveryHoldsBackMore()
        {
            FightReferee referee = Referee(recovery: 8);
            PlayTo(referee, 0d, 8.2d);
            referee.Score.Defend(FightKind.Straight, true);
            PlayTo(referee, 8.25d, 13.9d);
            Assert.IsTrue(referee.HeldBack(6), "the strike of beat 20 would be warned before the breath is back");
        }

        [Test]
        public void APassThatLoopsHoldsTheStrikesWhoseWarningIsCutByTheTurn()
        {
            FightReferee referee = Referee(loopStart: 4);
            referee.BeginPass();
            Assert.IsTrue(referee.HeldBack(0), "warned from beat 3, before the loop");
            Assert.IsTrue(referee.HeldBack(2), "and the whole sequence with it");
            Assert.IsFalse(referee.HeldBack(3));
            Assert.IsTrue(referee.Opening(3), "the first phrase of the pass is warned in full");
        }
    }
}
