using System;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// Touches that did not count (L.4e, decision T25), from the playtest of L.4: a touch still on the glass holds the
    /// strike it can answer; the Rebite's parry takes the early taps the playtest showed; a touch that counts for nothing
    /// near a strike says why.
    /// </summary>
    public sealed class TouchTests
    {
        private const string RebitePath = "Assets/BlowsPerMinute/Data/Rebite.asset";
        private const double Frame = 1d / 60d;

        // 120 bpm: straights on 1 s and 4 s and a hook from the left on 2 s; pause 5 to 7 s; end at 8 s.
        private const string Chart = "B1|120|4|8:0;16:2;32:0";

        private static OpponentDefinition Rebite()
        {
            var rebite = AssetDatabase.LoadAssetAtPath<OpponentDefinition>(RebitePath);
            Assert.IsNotNull(rebite, RebitePath);
            return rebite;
        }

        private static FightReferee Referee()
        {
            OpponentDefinition rebite = Rebite();
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map), Chart);
            ChartRules rules = FightKinds.Rules(rebite.Parry.ToHitWindows(), rebite.Dodge.ToHitWindows(), GestureSettings.Default);
            return new FightReferee(map, rules, rebite.Tuning, 10, 14, 16, rebite.AnswerRules);
        }

        private static GestureEvent Tap(double time) => new GestureEvent(GestureKind.Tap, SwipeDirection.None, time, time, 0f, 0f);

        // The director's frame loop around one tap: the gesture events of the frame first, then the referee's update.
        // Song seconds stand in for system seconds. Returns the reply to the tap.
        private static FightReply PlayTap(FightReferee referee, double down, double lift, bool holdOpenTouch)
        {
            var recognizer = new GestureRecognizer(GestureSettings.Default, 400f, 1080, 2400);
            var open = new OpenTouch();
            bool pressed = false;
            bool released = false;
            FightReply reply = default;
            for (double now = down - 10d * Frame; now < lift + 10d * Frame; now += Frame)
            {
                if (!pressed && now >= down)
                {
                    pressed = true;
                    recognizer.Press(down, 500f, 500f);
                }

                if (!released && now >= lift)
                {
                    released = true;
                    recognizer.Release(lift, 500f, 500f);
                }

                while (recognizer.TryTake(out GestureEvent gesture))
                {
                    open.Take(gesture);
                    if (gesture.Kind == GestureKind.Tap)
                    {
                        reply = referee.Answer(gesture, gesture.Time);
                    }
                }

                referee.Update(now, holdOpenTouch && open.IsOpen ? open.DownTime : double.NaN);
            }

            return reply;
        }

        [Test]
        public void ATouchOnTimeCountsWhenTheFingerLiftsAfterTheStrikesWindow()
        {
            // 100 ms late (inside the good window), the finger 150 ms on the glass: it lifts after the outer window.
            FightReply reply = PlayTap(Referee(), 1.1d, 1.25d, true);

            Assert.AreEqual(ReplyKind.Defence, reply.Kind);
            Assert.AreEqual(0, reply.EventIndex);
            Assert.AreEqual(0.1d, reply.ErrorSeconds, 1e-9);
        }

        [Test]
        public void WithoutTheOpenTouchThatSameTapWasLost()
        {
            FightReferee referee = Referee();
            FightReply reply = PlayTap(referee, 1.1d, 1.25d, false);

            Assert.IsTrue(referee.Landed(0), "the strike was called a miss with the finger on the glass");
            Assert.AreNotEqual(ReplyKind.Defence, reply.Kind);
        }

        [Test]
        public void ATouchThatCameAfterTheWindowDoesNotHoldTheStrike()
        {
            FightReferee referee = Referee();
            referee.Update(1.35d, 1.3d);

            Assert.IsTrue(referee.Landed(0));
        }

        [Test]
        public void TheOpenTouchEndsWithItsGesture()
        {
            var open = new OpenTouch();
            Assert.IsFalse(open.IsOpen);
            foreach (GestureKind kind in new[] { GestureKind.Tap, GestureKind.Swipe, GestureKind.HoldStart })
            {
                open.Take(new GestureEvent(GestureKind.Press, SwipeDirection.None, 3d, 3d, 0f, 0f));
                Assert.IsTrue(open.IsOpen);
                Assert.AreEqual(3d, open.DownTime);
                open.Take(new GestureEvent(kind, SwipeDirection.None, 3d, 3.1d, 0f, 0f));
                Assert.IsFalse(open.IsOpen, kind.ToString());
            }

            open.Take(new GestureEvent(GestureKind.Press, SwipeDirection.None, 4d, 4d, 0f, 0f));
            open.Clear();
            Assert.IsFalse(open.IsOpen);
        }

        // The errors of the parry taps that did not count in the playtest's two fights with answers (lutas.csv).
        [TestCase(-101)]
        [TestCase(-109)]
        [TestCase(-121)]
        [TestCase(-123)]
        [TestCase(-126)]
        [TestCase(-131)]
        [TestCase(-133)]
        public void TheRebiteTakesThePlaytestsEarlyParries(int errorMs)
        {
            FightReply reply = Referee().Answer(Tap(0d), 1d + errorMs / 1000d);

            Assert.AreEqual(ReplyKind.Defence, reply.Kind);
            Assert.AreEqual(HitVerdict.Good, reply.Verdict);
        }

        [Test]
        public void ATapBeforeTheWindowsSaysEarlyAndSpendsNothing()
        {
            FightReferee referee = Referee();
            FightReply early = referee.Answer(Tap(0d), 0.7d);
            FightReply onTime = referee.Answer(Tap(0d), 1d);

            Assert.AreEqual(ReplyKind.Uncounted, early.Kind);
            Assert.AreEqual(HitVerdict.Early, early.Verdict);
            Assert.AreEqual(ReplyKind.Defence, onTime.Kind);
        }

        [Test]
        public void ATapAfterTheStrikeLandedSaysLate()
        {
            FightReferee referee = Referee();
            referee.Update(1.3d);
            FightReply late = referee.Answer(Tap(0d), 1.3d);

            Assert.AreEqual(ReplyKind.Uncounted, late.Kind);
            Assert.AreEqual(HitVerdict.Late, late.Verdict);
        }

        [Test]
        public void ASecondTapOnASpentStrikeSaysSo()
        {
            FightReferee referee = Referee();
            FightReply first = referee.Answer(Tap(0d), 0.85d);
            FightReply second = referee.Answer(Tap(0d), 1d);

            Assert.AreEqual(ReplyKind.Off, first.Kind);
            Assert.AreEqual(ReplyKind.Uncounted, second.Kind);
            Assert.AreEqual(HitVerdict.None, second.Verdict);
        }

        [Test]
        public void ADefendedStrikeOrNoStrikeNearNeedsNoWord()
        {
            FightReferee referee = Referee();
            referee.Answer(Tap(0d), 1d);

            Assert.AreEqual(ReplyKind.Stray, referee.Answer(Tap(0d), 1.05d).Kind);
            Assert.AreEqual(ReplyKind.Stray, referee.Answer(Tap(0d), 5.5d).Kind);
        }

        [Test]
        public void AnEarlySwipeSaysEarlyAndGoesToTheLog()
        {
            FightReferee referee = Referee();
            var swipe = new GestureEvent(GestureKind.Swipe, SwipeDirection.Right, 0d, 0.09d, 0f, 0f);
            FightReply early = referee.Answer(swipe, 1.6d);

            Assert.AreEqual(ReplyKind.Uncounted, early.Kind);
            Assert.AreEqual(HitVerdict.Early, early.Verdict);
            string line = FightLog.Line(DateTime.UtcNow, "x", referee, 0, new LatencyProfile(), 0);
            StringAssert.Contains("E:Ns:", line);
        }

        [Test]
        public void TheRehearsalsBarHasNothingToAnswer()
        {
            Assert.IsTrue(BeatMap.TryRead("B1|120|4|16:0", out BeatMap map));
            var rehearsals = new[] { new SongDefinition.Rehearsal { bar = 0, phraseBar = 1, bars = 1 } };
            var plan = new RehearsalPlan(map, rehearsals, 4, Rebite().Rehearsal);

            Assert.IsTrue(plan.IsRehearsing(0d));
            Assert.IsTrue(plan.IsRehearsing(3.9d));
            Assert.IsFalse(plan.IsRehearsing(4d));
            Assert.IsFalse(plan.IsRehearsing(-0.5d));
        }
    }
}
