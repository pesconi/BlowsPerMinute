using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// The feel of the fight (L.4a, decisions T15–T17): the picture, the sound and the judge agree; the fight's taps
    /// re-centre the latency; the dodges are forgiving where the opponent says so; every answer is logged; the damage, the
    /// cards and the capture moments fall where they should.
    /// </summary>
    public sealed class FeelTests
    {
        private const double Bpm = 96d;
        private const double AudioOffset = 10d; // the audio clock runs this far ahead of the system clock
        private const double SongStartAudio = 10.5d;
        private const double OutputLatency = 0.08d; // from the mixer to the ear
        private const double TouchLatency = 0.012d; // from the glass to the touch event's time
        private const double PlayerBias = -0.02d; // this player taps a little before what is heard

        // 120 bpm: a jab on beat 2, a hook from the left on 4, one from the right on 6, a jab on 8; pause 10 to 13; end 16.
        private const string Chart = "B1|120|4|8:0;16:2;24:3;32:0;56:0";

        private static BeatClock RunningClock()
        {
            var clock = new BeatClock(Bpm);
            for (int frame = 0; frame <= 60 * 30; frame++)
            {
                double system = frame / 60d;
                clock.Sample(system, system + AudioOffset);
            }

            clock.StartSong(SongStartAudio);
            return clock;
        }

        // The system time of the touch event of this player answering what is heard at a song second.
        private static double TouchAt(double songSeconds)
        {
            double heardSystem = SongStartAudio + songSeconds + OutputLatency - AudioOffset;
            return heardSystem + PlayerBias + TouchLatency;
        }

        private static FightReferee Referee(AnswerRules answerRules)
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map), Chart);
            ChartRules rules = FightKinds.Rules(HitWindows.FromMilliseconds(45, 90, 150), HitWindows.FromMilliseconds(60, 130, 180),
                GestureSettings.Default);
            return new FightReferee(map, rules, new FightTuning(1, 20, 4, 1, 1, 3, 4, 3, 4), 4, 16, answerRules);
        }

        private static GestureEvent Swipe(SwipeDirection direction, double time) =>
            new GestureEvent(GestureKind.Swipe, direction, time, time + 0.09d, 0f, 0f);

        // ---- sync (T15) -----------------------------------------------------------------------------------------------
        [Test]
        public void APlayerCalibratedInTheWarmUpIsOnTimeInTheFight()
        {
            BeatClock clock = RunningClock();
            var profile = new LatencyProfile();
            var calibration = new LatencyCalibration(profile);
            calibration.Begin(AudioOutputKind.Speaker, 4);
            for (int beat = 4; beat < 4 + LatencyCalibration.RoundBeats; beat++)
            {
                Assert.IsTrue(calibration.Touch(clock, TouchAt(beat * clock.SecondsPerBeat)), "beat " + beat);
            }

            Assert.AreEqual(CalibrationState.Calibrated, calibration.Finish());
            Assert.AreEqual(72, profile.LatencyMs(AudioOutputKind.Speaker), "output + touch + the player's own habit, once");

            // The same player in the fight, the same way: judged on the strike (the latency is taken out once, not twice).
            for (double strike = 20d; strike < 40d; strike += 1.875d)
            {
                double judged = clock.SongSecondsAt(TouchAt(strike), profile.CurrentLatencySeconds);
                Assert.AreEqual(strike, judged, 0.001d, "strike at " + strike);
            }
        }

        [Test]
        public void ThePictureShowsWhatIsHeardWhenItReachesTheGlass()
        {
            BeatClock clock = RunningClock();
            const double latency = 0.072d;
            const double display = 0.04d;
            for (double frameStart = 12d; frameStart < 14d; frameStart += 1d / 60d)
            {
                double picture = FightSync.PictureSeconds(clock, frameStart, latency, display);
                // A touch at the moment this frame is seen is judged at the song second the frame shows.
                Assert.AreEqual(clock.SongSecondsAt(frameStart + display, latency), picture, 1e-9);
                Assert.AreEqual(clock.SongSecondsAt(frameStart, latency) + display, picture, 1e-6, "ahead of now by the display");
            }
        }

        [Test]
        public void TheFightsTapsRecentreTheLatency()
        {
            double[] early = { -0.060d, -0.054d, -0.062d, -0.068d, -0.057d, -0.061d };
            Assert.IsTrue(FightSync.TryRecentre(early, early.Length, out int shift));
            Assert.AreEqual(-60, shift, 1, "the median of the playtest's taps");

            Assert.IsFalse(FightSync.TryRecentre(new[] { -0.06d, -0.06d, -0.06d, -0.06d }, 4, out _), "too few taps");
            Assert.IsFalse(FightSync.TryRecentre(new[] { -0.2d, 0.1d, -0.15d, 0.12d, 0d }, 5, out _), "guessing, not an offset");
            Assert.IsFalse(FightSync.TryRecentre(new[] { -0.01d, -0.012d, -0.008d, -0.011d, -0.009d }, 5, out _), "left to the fine tune");
            double[] far = { -0.2d, -0.21d, -0.19d, -0.2d, -0.2d };
            Assert.IsTrue(FightSync.TryRecentre(far, far.Length, out int capped));
            Assert.AreEqual(-FightSync.MaxRecentreMs, capped);

            var profile = new LatencyProfile();
            Assert.IsTrue(profile.TrySetCalibrated(AudioOutputKind.Speaker, 103));
            Assert.IsTrue(FightSync.Recentre(profile, -60));
            Assert.AreEqual(43, profile.LatencyMs(AudioOutputKind.Speaker));
            Assert.IsTrue(profile.IsCalibrated(AudioOutputKind.Speaker));
        }

        // ---- dodges (T16) ---------------------------------------------------------------------------------------------
        [Test]
        public void AHookIsDodgedToEitherSideWhenTheOpponentAllowsIt()
        {
            // The hook from the left on 2.0 s asks for a swipe to the right; this swipe goes left.
            FightReferee strict = Referee(default);
            Assert.AreEqual(ReplyKind.Wrong, strict.Answer(Swipe(SwipeDirection.Left, 0d), 2.0d).Kind);

            FightReferee forgiving = Referee(new AnswerRules(true, 0d));
            FightReply reply = forgiving.Answer(Swipe(SwipeDirection.Left, 0d), 2.0d);
            Assert.AreEqual(ReplyKind.Defence, reply.Kind);
            Assert.AreEqual(1, reply.EventIndex);
            Assert.AreEqual(ReplyKind.Wrong, forgiving.Answer(Swipe(SwipeDirection.Down, 0d), 3.0d).Kind,
                "a swipe down is no answer to a hook");
        }

        [Test]
        public void ASwipeIsJudgedWithItsLeadAndATapIsNot()
        {
            FightReferee referee = Referee(new AnswerRules(false, 0.04d));
            FightReply dodge = referee.Answer(Swipe(SwipeDirection.Right, 0d), 1.96d);
            Assert.AreEqual(ReplyKind.Defence, dodge.Kind);
            Assert.AreEqual(HitVerdict.Perfect, dodge.Verdict);
            Assert.AreEqual(0d, dodge.ErrorSeconds, 1e-9);

            var tap = new GestureEvent(GestureKind.Tap, SwipeDirection.None, 0d, 0.08d, 0f, 0f);
            FightReply parry = referee.Answer(tap, 3.96d);
            Assert.AreEqual(-0.04d, parry.ErrorSeconds, 1e-9);
        }

        [Test]
        public void EveryAnswerThatMetAStrikeIsLogged()
        {
            FightReferee referee = Referee(default);
            var tap = new GestureEvent(GestureKind.Tap, SwipeDirection.None, 0d, 0.08d, 0f, 0f);
            Assert.AreEqual(ReplyKind.Off, referee.Answer(tap, 0.88d).Kind, "120 ms early: outside the good window");
            Assert.AreEqual(ReplyKind.Wrong, referee.Answer(tap, 2.02d).Kind, "a tap on a hook");
            Assert.AreEqual(ReplyKind.Defence, referee.Answer(Swipe(SwipeDirection.Left, 0d), 2.97d).Kind);
            Assert.AreEqual(ReplyKind.Stray, referee.Answer(tap, 3.4d).Kind, "nothing near: not logged");

            Assert.AreEqual(3, referee.AnswerCount);
            Assert.AreEqual(ReplyKind.Off, referee.AnswerAt(0).Reply);
            Assert.AreEqual(FightKind.Straight, referee.AnswerAt(0).Kind);
            Assert.IsTrue(referee.AnswerAt(0).Tap);
            Assert.AreEqual(FightKind.FromLeft, referee.AnswerAt(1).Kind);
            Assert.IsFalse(referee.AnswerAt(2).Tap);

            var taps = new double[8];
            Assert.AreEqual(1, referee.TapErrors(taps), "the wrong answer and the swipe are not the tap's timing");
            Assert.AreEqual(-0.12d, taps[0], 1e-9);

            string line = FightLog.Line(System.DateTime.UtcNow, "Test", referee, 0, new LatencyProfile(), -12);
            StringAssert.EndsWith(",R:O:-120;E:W:20;D:Ds:-30,-12", line);
        }

        // ---- the look -------------------------------------------------------------------------------------------------
        [Test]
        public void TheDamageStagesFollowTheLifeAndAreOnTheRig()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            Assert.IsNull(opponent.Validate());
            Assert.AreEqual(3, opponent.DamageStageCount);
            Assert.AreEqual(0, opponent.DamageReached(1f));
            Assert.AreEqual(1, opponent.DamageReached(0.75f));
            Assert.AreEqual(2, opponent.DamageReached(0.55f));
            Assert.AreEqual(3, opponent.DamageReached(0.2f));
            Assert.IsFalse(opponent.AngryAt(1));
            Assert.IsTrue(opponent.AngryAt(2));

            StageArt.Rig rig = StageArt.ReadRig(Opponents.Rebite);
            for (int i = 0; i < opponent.DamageStageCount; i++)
            {
                foreach (string piece in opponent.DamageStageAt(i).pieces)
                {
                    Assert.IsNotNull(rig.PieceNamed(piece), piece);
                }
            }
        }

        [Test]
        public void TheSecondOpponentStrikesFromAboveAndInHalfBeatPairs()
        {
            BeatMap map = FightCharts.Load(Opponents.Pistao).Song.ReadChart();
            var first = new double[StrikeCards.Count];
            StrikeCards.FirstBeats(map, first);
            Assert.AreEqual(12d, first[StrikeCards.Parry]);
            Assert.IsFalse(double.IsNaN(first[StrikeCards.Overhead]), "it throws from above");
            int pairs = 0;
            for (int i = 1; i < map.EventCount; i++)
            {
                pairs += map.Beat(i) - map.Beat(i - 1) < 0.75d ? 1 : 0;
            }

            Assert.Greater(pairs, 4, "the insistent one");
        }

        [Test]
        public void EachNewStrikeHasItsCardOnceAndItsSign()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            BeatMap map = opponent.Song.ReadChart();
            var first = new double[StrikeCards.Count];
            StrikeCards.FirstBeats(map, first);
            Assert.AreEqual(12d, first[StrikeCards.Parry]);
            Assert.AreEqual(22d, first[StrikeCards.Hook]);
            Assert.IsNaN(first[StrikeCards.Overhead], "Rebite throws nothing from above");

            Assert.AreEqual(-1, StrikeCards.CardAt(1d, first, 0));
            Assert.AreEqual(StrikeCards.Parry, StrikeCards.CardAt(StageMoments.BeatOf(StageMoment.Card), first, 0));
            Assert.AreEqual(StrikeCards.Hook, StrikeCards.CardAt(StageMoments.BeatOf(StageMoment.SignDodge), first, 0));
            Assert.AreEqual(-1, StrikeCards.CardAt(14.5d, first, 0));

            int seen = StrikeCards.SeenBy(14d, first, 0);
            Assert.AreEqual(1 << StrikeCards.Parry, seen);
            Assert.AreEqual(-1, StrikeCards.CardAt(8d, first, seen), "a card seen once does not come back");

            Assert.AreEqual(StrikeSign.Tap, StrikeCards.SignOf(FightKind.Straight));
            Assert.AreEqual(StrikeSign.SwipeRight, StrikeCards.SignOf(FightKind.FromLeft), "away from the hook");
            Assert.AreEqual(StrikeSign.SwipeLeft, StrikeCards.SignOf(FightKind.FromRight));
            Assert.AreEqual(StrikeSign.SwipeDown, StrikeCards.SignOf(FightKind.Overhead));
        }

        [Test]
        public void TheShotsOfTheCycleShowWhatTheyAreFor()
        {
            // As the director's autoplay: it spares the opponent in the fury of the shots that come after it.
            void Shows(FightRobot robot, StageMoment moment, FightPhase phase)
            {
                Assert.AreEqual(!StageMoments.SparesTheOpponent(moment), robot.Hits, moment.ToString());
                robot.PlayTo(StageMoments.BeatOf(moment));
                Assert.IsFalse(robot.Referee.Score.IsOver, moment + " is in the fight");
                Assert.AreEqual(phase, robot.Referee.Flow.Phase, moment.ToString());
            }

            var hitting = new FightRobot(Opponents.Rebite.Id);
            Shows(hitting, StageMoment.Exhaustion, FightPhase.Exhaustion);
            Shows(hitting, StageMoment.Lethargy, FightPhase.Fury);
            Shows(hitting, StageMoment.Fury, FightPhase.Fury);
            Shows(hitting, StageMoment.Damage, FightPhase.Fury);
            Assert.AreEqual(hitting.Opponent.DamageStageCount, hitting.Opponent.DamageReached(hitting.Referee.Score.LifeFraction), "every stage shows");

            var sparing = new FightRobot(Opponents.Rebite.Id, hits: false);
            Shows(sparing, StageMoment.Recovery, FightPhase.Recovery);
            Shows(sparing, StageMoment.Return, FightPhase.Attack);
        }

        [Test]
        public void TheMovesInProgressCrossTheTurnOfTheSongUnbroken()
        {
            const double turn = 96d;
            var motion = new FightMotion();
            motion.Jab(turn - 0.1d, 0.7f);
            motion.Recoil(turn - 0.05d, 0.6f);
            motion.Flash(turn - 0.05d);
            var before = new float[4];
            void Read(double beat, float[] into)
            {
                into[0] = motion.JabRightAt(beat);
                into[1] = motion.HurtAt(beat);
                into[2] = motion.RecoilAt(beat);
                into[3] = motion.ShakeAt(beat);
            }

            Read(turn + 0.02d, before);
            int side = motion.BlowSide;
            motion.Fold(turn);
            var after = new float[4];
            Read(0.02d, after);
            for (int i = 0; i < before.Length; i++)
            {
                Assert.Greater(before[i], 0f, "move " + i + " is on");
                Assert.AreEqual(before[i], after[i], 1e-4f, "move " + i);
            }

            Assert.AreEqual(side, motion.BlowSide);
        }

        [Test]
        public void TheFistsTakeTurnsAndAQuickBlowCutsNeither()
        {
            var motion = new FightMotion();
            motion.Jab(10d);
            Assert.AreEqual(1f, motion.JabRightAt(10d), 1e-4f, "the first blow is the right fist's");
            Assert.AreEqual(0f, motion.JabLeftAt(10d), 1e-4f);
            float falling = motion.JabRightAt(10.4d);
            Assert.Greater(falling, 0f, "still on its way back");
            motion.Jab(10.5d);
            Assert.AreEqual(falling, motion.JabRightAt(10.4d), 1e-4f, "the second blow does not cut the first");
            Assert.AreEqual(1f, motion.JabLeftAt(10.5d), 1e-4f, "the second is the left fist's");
            motion.Jab(11d);
            Assert.AreEqual(1f, motion.JabRightAt(11d), 1e-4f);
        }

        [Test]
        public void TheBodyNeverStandsStillNorJumps()
        {
            const double step = 1d / 64d;
            foreach ((float fatigue, float slump) in new[] { (0f, 0f), (0.6f, 0f), (1f, 0.5f), (1f, 1f) })
            {
                float moved = 0f;
                for (double beat = 0d; beat < 16d; beat += step) // past the turn of the sway, every eight beats
                {
                    OpponentBody a = OpponentBody.At(beat, fatigue, slump, 0f);
                    OpponentBody b = OpponentBody.At(beat + step, fatigue, slump, 0f);
                    Assert.Less(System.Math.Abs(b.Roll - a.Roll), 0.5f, "roll at " + beat);
                    Assert.Less(System.Math.Abs(b.Lean - a.Lean), 0.5f, "lean at " + beat);
                    Assert.Less(System.Math.Abs(b.ShiftX - a.ShiftX), 0.01f, "shift at " + beat);
                    Assert.Less(System.Math.Abs(b.Swell - a.Swell), 0.005f, "swell at " + beat);
                    moved += System.Math.Abs(b.Roll - a.Roll) + System.Math.Abs(b.Swell - a.Swell);
                }

                Assert.Greater(moved, 1f, $"fatigue {fatigue}, slump {slump}");
            }

            // and neither the slump nor a blow makes it jump
            for (float level = 0f; level < 1f; level += 0.02f)
            {
                OpponentBody a = OpponentBody.At(3.3d, 1f, level, 0f);
                OpponentBody b = OpponentBody.At(3.3d, 1f, level + 0.02f, 0f);
                Assert.Less(System.Math.Abs(b.Droop - a.Droop), 0.05f);
                Assert.Less(System.Math.Abs(b.Roll - a.Roll), 0.8f);
                Assert.AreEqual(0f, OpponentBody.At(3.3d, 0f, 0f, 1f).Roll, 1e-5f, "still while it strikes");
            }
        }
    }
}
