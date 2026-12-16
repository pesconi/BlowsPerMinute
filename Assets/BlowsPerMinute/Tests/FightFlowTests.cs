using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// The fight flows (L.7f, T51): attack, exhaustion, fury, recovery and attack again, each with its length on the music's
    /// beats, with no strike thrown without its whole warning on any transition and no note that cannot be hit.
    /// </summary>
    public sealed class FightFlowTests
    {
        private const double Eps = FightRobot.Step + 1e-6d;
        private const int NoEnd = 99999;

        // ---- the machine ------------------------------------------------------------------------------------------------
        [Test]
        public void ThePhasesFollowOneAnotherEachOnItsBeat()
        {
            var flow = new FightFlow();
            Assert.IsFalse(flow.Advance(50d), "with nothing planned the opponent attacks");
            flow.Reset();
            flow.Plan(10, 14, 30, 34);
            Assert.IsFalse(flow.Advance(9.9d));
            Assert.IsTrue(flow.Advance(10d));
            Assert.AreEqual(FightPhase.Exhaustion, flow.Phase);
            Assert.IsFalse(flow.Advance(13.7d));
            Assert.IsTrue(flow.Advance(13.75d), "a tap a little ahead of the first beat is a blow");
            Assert.AreEqual(FightPhase.Fury, flow.Phase);
            Assert.IsTrue(flow.Advance(30d));
            Assert.AreEqual(FightPhase.Recovery, flow.Phase);
            Assert.IsTrue(flow.Planned);
            Assert.IsTrue(flow.Advance(34d));
            Assert.AreEqual(FightPhase.Attack, flow.Phase);
            Assert.IsFalse(flow.Planned);
        }

        [Test]
        public void ALongFrameGoesThroughEveryPhase()
        {
            var flow = new FightFlow();
            flow.Plan(10, 14, 30, 34);
            int steps = 0;
            while (flow.Advance(100d))
            {
                steps++;
            }

            Assert.AreEqual(4, steps);
            Assert.AreEqual(FightPhase.Attack, flow.Phase);
        }

        [Test]
        public void APlanOutOfOrderOrOverAnotherIsRefused()
        {
            var flow = new FightFlow();
            Assert.Throws<ArgumentException>(() => flow.Plan(10, 10, 30, 34));
            Assert.Throws<ArgumentException>(() => flow.Plan(10, 14, 14, 34));
            Assert.Throws<ArgumentException>(() => flow.Plan(10, 14, 30, 30));
            flow.Plan(10, 14, 30, 34);
            Assert.Throws<InvalidOperationException>(() => flow.Plan(40, 44, 50, 54));
        }

        [Test]
        public void NoWeightEverJumps()
        {
            var flow = new FightFlow();
            flow.Plan(10, 14, 30, 34);
            const double frame = 1d / 30d; // a slow frame at 120 bpm is about 0.07 beat; this is half of it
            var weights = new Func<double, float>[] { flow.Slump, flow.FuryMusic, flow.FuryWindow };
            foreach (Func<double, float> weight in weights)
            {
                Assert.AreEqual(0f, weight(5d));
                Assert.AreEqual(1f, weight(20d));
                Assert.AreEqual(0f, weight(40d));
                for (double beat = 5d; beat < 40d; beat += frame)
                {
                    Assert.Less(Math.Abs(weight(beat + frame) - weight(beat)), 0.08f, weight.Method.Name + " on beat " + beat);
                }
            }
        }

        [Test]
        public void TheTurnOfTheSongChangesNothingOfACycle()
        {
            var flow = new FightFlow();
            flow.Plan(112, 116, 132, 136);
            while (flow.Advance(123.9d))
            {
            }

            float slump = flow.Slump(123.9d);
            flow.Fold(116);
            Assert.AreEqual(FightPhase.Fury, flow.Phase);
            Assert.AreEqual(slump, flow.Slump(7.9d), 1e-6f);
            Assert.AreEqual(16, flow.FuryEnd);
            Assert.AreEqual(20, flow.RecoveryEnd);
        }

        [Test]
        public void ALevelEasesTowardsItsTargetWithTheBeats()
        {
            var level = new EasedLevel();
            level.Reset(0f, 10d);
            level.Step(10.1d, 1f, 1f);
            Assert.AreEqual(0.1f, level.Value, 1e-4f);
            level.Step(12d, 1f, 1f);
            Assert.AreEqual(1f, level.Value, 1e-4f);
        }

        // ---- the six songs ------------------------------------------------------------------------------------------------
        [TestCaseSource(typeof(FightRobot), nameof(FightRobot.Ids))]
        public void WhereverTheStaminaEndsEveryTransitionIsWholeAndWarned(string id)
        {
            int passBeats = new FightRobot(id).Opponent.Song.PassBeats;
            double worstWait = 0d;
            for (int at = 0; at < passBeats; at++)
            {
                var robot = new FightRobot(id, life: NoEnd);
                robot.PlayTo(at);
                int cycles = robot.Phases.Count;
                string where = id + ", stamina out on beat " + at;
                if (robot.Referee.Flow.Planned)
                {
                    continue; // the robot's own defences already spent it
                }

                robot.Exhaust();
                robot.PlayTo(at + passBeats);
                worstWait = Math.Max(worstWait, robot.Phases[cycles].at - at);
                AssertFlow(robot, where);
            }

            TestContext.WriteLine(id + ": the longest wait for the exhaustion is " + worstWait + " beats");
            Assert.LessOrEqual(worstWait, 9d + Eps, id + ": the exhaustion comes too long after the stamina ends");
        }

        [TestCaseSource(typeof(FightRobot), nameof(FightRobot.Ids))]
        public void TwentyHandsOfEverySkillReachAnEndAndNeverGetStuck(string id)
        {
            for (int seed = 0; seed < 20; seed++)
            {
                double skill = 0.5d + 0.5d * seed / 19d;
                var robot = new FightRobot(id, skill, seed);
                robot.PlayTo(40d * robot.Opponent.Song.PassBeats);
                string where = id + ", seed " + seed;
                Assert.IsTrue(robot.Referee.Score.End == FightEnd.KnockOut || robot.Referee.Score.End == FightEnd.Defeat, where + " never ends");
                AssertFlow(robot, where);
            }
        }

        [TestCaseSource(typeof(FightRobot), nameof(FightRobot.Ids))]
        public void ThePassIsAsLongAsItsClips(string id)
        {
            SongDefinition song = new FightRobot(id).Opponent.Song;
            string path = UnityEditor.AssetDatabase.GetAssetPath(song);
            UnityEngine.AudioClip[] clips = UnityEditor.AssetDatabase.GetDependencies(path, false)
                .Select(UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AudioClip>).Where(clip => clip != null).ToArray();
            Assert.IsNotEmpty(clips, id);
            foreach (UnityEngine.AudioClip clip in clips)
            {
                Assert.AreEqual(song.PassBeats * 60d / song.BeatsPerMinute, clip.samples / (double)clip.frequency, 0.01d, clip.name);
            }
        }

        private static void AssertFlow(FightRobot robot, string where)
        {
            Assert.IsEmpty(robot.Faults, where + ": " + string.Join("; ", robot.Faults.Take(5)));
            FightTuning tuning = robot.Referee.Score.Tuning;
            List<(FightNews news, double at)> phases = robot.Phases;
            FightNews[] order = { FightNews.Exhausted, FightNews.FuryBegan, FightNews.FuryEnded, FightNews.Recovered };
            for (int i = 0; i < phases.Count; i++)
            {
                Assert.AreEqual(order[i % 4], phases[i].news, where + ": a phase was skipped");
            }

            for (int c = 0; c + 3 < phases.Count; c += 4)
            {
                double from = phases[c].at;
                double back = phases[c + 3].at;
                Assert.AreEqual(tuning.SlumpBeats - FightFlow.EarlyBeats, phases[c + 1].at - from, Eps, where + ": the exhaustion's length");
                Assert.AreEqual(tuning.RecoveryBeats + FightFlow.EarlyBeats, back - phases[c + 2].at, Eps, where + ": the recovery's length");
                Assert.GreaterOrEqual(phases[c + 2].at - phases[c + 1].at, 12d - Eps, where + ": a fury cut short");
                Assert.IsFalse(robot.Strikes.Any(s => s.At > from + Eps && s.At < back + robot.Opponent.WindUpBeats - Eps),
                    where + ": a strike out of the attack, or right on the return, in the cycle of beat " + from);
                FightRobot.Strike first = robot.Strikes.FirstOrDefault(s => s.At > back);
                Assert.IsTrue(first.At <= 0d || (first.Opening && first.Heard), where + ": the attack returns on beat " + first.At + " without its warning");
            }

            foreach (FightRobot.Strike strike in robot.Strikes)
            {
                Assert.IsTrue(!strike.Opening || strike.Heard, where + ": the strike on beat " + strike.At + " opens an attack and was not heard");
            }
        }
    }
}
