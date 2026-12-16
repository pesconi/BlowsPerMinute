using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The fight's rules (L.3): score, referee, the strikes' timeline, the moves, and the real song and opponent.</summary>
    public sealed class FightTests
    {
        // 120 bpm (half a second a beat): a jab on beat 2, a hook from the left on 4, one from the right on 6, a jab on 8;
        // the pause on beats 10 to 13; a jab on 14; the end on beat 16.
        private const string Chart = "B1|120|4|8:0;16:2;24:3;32:0;56:0";
        private const int PauseFirst = 10;
        private const int PauseEnd = 14;
        private const int End = 16;

        private static FightTuning Tuning(int life = 20, int stamina = 4) => new FightTuning(1, life, stamina, 1, 1, 3, 4, 3, 4);

        private static ChartRules Rules() => FightKinds.Rules(HitWindows.FromMilliseconds(45, 90, 150),
            HitWindows.FromMilliseconds(60, 130, 180), GestureSettings.Default);

        private static FightReferee Referee(FightTuning tuning)
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map), Chart);
            return new FightReferee(map, Rules(), tuning, PauseFirst, PauseEnd, End);
        }

        private static void PlayTo(FightReferee referee, double beat)
        {
            int steps = (int)System.Math.Round(beat * 20d);
            for (int i = 0; i <= steps; i++)
            {
                referee.Update(i / 20d * 0.5d);
            }
        }

        // ---- the score ------------------------------------------------------------------------------------------------
        [Test]
        public void DefencesTireTheOpponentUntilTheLethargy()
        {
            var score = new FightScore(Tuning(stamina: 2));
            score.Defend(FightKind.Straight, true);
            score.Defend(FightKind.FromLeft, false);
            Assert.AreEqual(0, score.OpponentStamina);
            Assert.AreEqual(2, score.Defences);
            Assert.AreEqual(1, score.PerfectDefences);
            Assert.AreEqual(0, score.Fury(true), "no fury before the pause");
            score.BeginPause();
            Assert.IsTrue(score.Lethargic);
            Assert.AreEqual(4, score.Fury(true));
            score.EndPause();
            Assert.IsFalse(score.Lethargic);
            Assert.AreEqual(2, score.OpponentStamina);
        }

        [Test]
        public void EightStrikesTakenAreADefeat()
        {
            var score = new FightScore(Tuning());
            for (int i = 0; i < FightScore.HeroHalfHearts; i++)
            {
                Assert.IsFalse(score.IsOver);
                Assert.AreEqual(1, score.Take());
            }

            Assert.AreEqual(FightEnd.Defeat, score.End);
            Assert.AreEqual(0, score.Stars(10));
        }

        // ---- the continue after a defeat (L.7) ----------------------------------------------------------------------------
        [Test]
        public void AContinueRestoresTheLifeOnlyAfterADefeat()
        {
            var score = new FightScore(Tuning());
            score.Take();
            score.Revive();
            Assert.AreEqual(FightScore.HeroHalfHearts - 1, score.HeroLife, "a hurt hero that did not lose is left as he is");
            for (int i = 0; i < FightScore.HeroHalfHearts; i++)
            {
                score.Take();
            }

            Assert.AreEqual(FightEnd.Defeat, score.End);
            score.Revive();
            Assert.AreEqual(FightEnd.None, score.End);
            Assert.IsFalse(score.IsOver);
            Assert.AreEqual(FightScore.HeroHalfHearts, score.HeroLife);
            Assert.AreEqual(FightScore.HeroHalfHearts, score.StrikesTaken, "what the fight counted stays (the strikes that took life)");
        }

        [Test]
        public void TheContinueTakesTheStrikesFromTheBarOnAsPendingAgain()
        {
            FightReferee referee = Referee(Tuning());
            Assert.IsFalse(referee.ContinueFrom(2d), "no continue while the fight is not lost");
            PlayTo(referee, 5d); // the jab on beat 2 and the hook on 4 land: nothing was answered
            Assert.IsTrue(referee.Landed(0) && referee.Landed(1));
            while (!referee.Score.IsOver)
            {
                referee.Score.Take();
            }

            Assert.AreEqual(FightEnd.Defeat, referee.Score.End);
            Assert.IsFalse(referee.ContinueFrom(double.NaN));
            Assert.IsFalse(referee.ContinueFrom(-1d));
            Assert.IsTrue(referee.ContinueFrom(2d), "back to beat 4 (half a second a beat)");
            Assert.AreEqual(FightEnd.None, referee.Score.End);
            Assert.AreEqual(FightScore.HeroHalfHearts, referee.Score.HeroLife);
            Assert.IsTrue(referee.Landed(0), "before the bar: decided already");
            Assert.IsFalse(referee.Landed(1), "from the bar: pending again");
            for (int i = 0; i <= 40; i++)
            {
                referee.Update(2d + i / 20d);
            }

            Assert.IsTrue(referee.Landed(1), "an unanswered strike lands again");
            Assert.Less(referee.Score.HeroLife, FightScore.HeroHalfHearts);
            Assert.AreEqual(FightEnd.None, referee.Score.End, "the fight goes on");
        }

        [Test]
        public void TheStarsFollowTheEnd()
        {
            var score = new FightScore(Tuning(life: 3));
            score.Counter(false);
            Assert.AreEqual(FightEnd.KnockOut, score.End);
            Assert.AreEqual(3, score.Stars(10));

            var decided = new FightScore(Tuning());
            for (int i = 0; i < 8; i++)
            {
                decided.Defend(FightKind.Straight, false);
            }

            decided.SongEnded();
            Assert.AreEqual(FightEnd.Decision, decided.End);
            Assert.AreEqual(2, decided.Stars(10));
            Assert.AreEqual(1, decided.Stars(11));
        }

        [Test]
        public void BadTuningIsRefused()
        {
            Assert.IsNotNull(new FightTuning(0, 20, 4, 1, 1, 3, 4, 3, 4).Validate());
            Assert.IsNotNull(new FightTuning(1, 20, 4, 1, 1, 5, 4, 3, 4).Validate(), "a perfect counter hurts at least as much");
            Assert.IsNull(Tuning().Validate());
        }

        // ---- the referee ----------------------------------------------------------------------------------------------
        [Test]
        public void APerfectParryCountersOnTheNextBeat()
        {
            FightReferee referee = Referee(Tuning());
            FightReply reply = referee.Answer((int)FightKind.Straight, 1.0d);
            Assert.AreEqual(ReplyKind.Defence, reply.Kind);
            Assert.AreEqual(HitVerdict.Perfect, reply.Verdict);
            PlayTo(referee, 2.5d);
            Assert.IsTrue(referee.TryTakeNote(out FightNote defended));
            Assert.AreEqual(FightNews.Defended, defended.News);
            Assert.IsFalse(referee.TryTakeNote(out _), "the counter waits for its beat");
            PlayTo(referee, 3.0d);
            Assert.IsTrue(referee.TryTakeNote(out FightNote counter));
            Assert.AreEqual(FightNews.Counter, counter.News);
            Assert.AreEqual(4, counter.Amount);
            Assert.AreEqual(16, referee.Score.OpponentLife);
        }

        [Test]
        public void TheWrongAnswerLetsTheStrikeLand()
        {
            FightReferee referee = Referee(Tuning());
            // A tap (parry) to the hook from the left on beat 4, 40 ms late.
            FightReply reply = referee.Answer((int)FightKind.Straight, 2.04d);
            Assert.AreEqual(ReplyKind.Wrong, reply.Kind);
            Assert.AreEqual(1, reply.EventIndex);
            Assert.AreEqual(ReplyKind.Stray, referee.Answer((int)FightKind.FromLeft, 2.05d).Kind, "spoiled: the right answer after is too late");
            PlayTo(referee, 4.2d);
            Assert.AreEqual(2, referee.Score.StrikesTaken, "the spoiled hook and the jab of beat 2, missed");
            Assert.AreEqual(0, referee.ErrorCount, "only timed touches are measured");
        }

        // The feint chart: a feint on beat 3 and a jab on 4, a feint on 6 and a jab on 8 (a beat from every neighbour).
        private const string FeintChart = "B1|120|4|12:5;16:0;24:5;32:0;56:0";

        private static FightReferee FeintReferee()
        {
            Assert.IsTrue(BeatMap.TryRead(FeintChart, out BeatMap map), FeintChart);
            return new FightReferee(map, Rules(), Tuning(), PauseFirst, PauseEnd, End);
        }

        [Test]
        public void AFeintLeftAloneIsResistedAndCostsNothing()
        {
            FightReferee referee = FeintReferee();
            PlayTo(referee, 3.6d);
            Assert.IsTrue(referee.TryTakeNote(out FightNote note));
            Assert.AreEqual(FightNews.Resisted, note.News);
            Assert.AreEqual(0, referee.Score.StrikesTaken);
            Assert.IsFalse(referee.Landed(0));
        }

        [Test]
        public void FallingForAFeintOpensTheNextStrike()
        {
            FightReferee referee = FeintReferee();
            FightReply reply = referee.Answer((int)FightKind.Straight, 1.5d);
            Assert.AreEqual(ReplyKind.Bitten, reply.Kind);
            Assert.AreEqual(0, reply.EventIndex);
            PlayTo(referee, 4.2d);
            Assert.IsTrue(referee.Landed(0), "the feint is spent");
            Assert.IsTrue(referee.Landed(1), "the jab that followed lands: the one who answered is open");
            Assert.AreEqual(1, referee.Score.StrikesTaken, "the feint itself costs no heart");
        }

        [Test]
        public void AParryOnTheJabAfterAFeintStillWorks()
        {
            FightReferee referee = FeintReferee();
            PlayTo(referee, 3.6d);
            Assert.AreEqual(ReplyKind.Defence, referee.Answer((int)FightKind.Straight, 2.0d).Kind);
            Assert.AreEqual(0, referee.Score.StrikesTaken);
        }

        [Test]
        public void EarlyAndLateAreTakenAndMissesLand()
        {
            FightReferee referee = Referee(Tuning());
            Assert.AreEqual(ReplyKind.Off, referee.Answer((int)FightKind.Straight, 0.88d).Kind);
            Assert.AreEqual(ReplyKind.Defence, referee.Answer((int)FightKind.FromLeft, 2.1d).Kind);
            PlayTo(referee, 8.5d);
            Assert.AreEqual(3, referee.Score.StrikesTaken, "beat 2 early, beats 6 and 8 missed");
            Assert.AreEqual(1, referee.Score.Defences);
            Assert.AreEqual(1, referee.ErrorCount);
            Assert.AreEqual(0.1d, referee.ErrorAt(0), 1e-9);
        }

        [Test]
        public void ATiredOpponentTakesFuryBlowsInThePause()
        {
            FightReferee referee = Referee(Tuning(life: 40, stamina: 4));
            AnswerAllBefore(referee, PauseFirst);
            PlayTo(referee, PauseFirst + 0.01d);
            Assert.IsTrue(referee.Score.Lethargic);
            int lifeBefore = referee.Score.OpponentLife;
            int errorsBefore = referee.ErrorCount;
            double onBeat = (PauseFirst + 1) * 0.5d;
            FightReply fury = referee.Answer((int)FightKind.Straight, onBeat + 0.02d);
            Assert.AreEqual(ReplyKind.Fury, fury.Kind, "em cheio: inside the tight window of a beat");
            Assert.AreEqual(HitVerdict.Perfect, fury.Verdict);
            Assert.AreEqual(lifeBefore - 4, referee.Score.OpponentLife);
            FightReply loose = referee.Answer((int)FightKind.Straight, onBeat + 0.03d);
            Assert.AreEqual(ReplyKind.Blow, loose.Kind, "the beat is used: a loose blow");
            Assert.AreEqual(3, loose.Damage);
            Assert.IsFalse(loose.IsTimed, "a loose blow does not tune the latency");
            FightReply half = referee.Answer((int)FightKind.Straight, onBeat + 0.25d + 0.01d);
            Assert.AreEqual(ReplyKind.Fury, half.Kind, "the half beat is a beat too");
            Assert.AreEqual(errorsBefore + 2, referee.ErrorCount, "only the em cheio taps are measured");
            PlayTo(referee, PauseEnd + 0.01d);
            Assert.IsFalse(referee.Score.Lethargic);
            Assert.AreEqual(4, referee.Score.OpponentStamina);
        }

        [Test]
        public void FuryBlowsPastTheCapOfABeatTakeNoLife()
        {
            FightReferee referee = Referee(new FightTuning(1, 99, 4, 1, 1, 3, 4, 3, 4, 60, 2));
            AnswerAllBefore(referee, PauseFirst);
            PlayTo(referee, PauseFirst + 0.01d);
            double onBeat = (PauseFirst + 1) * 0.5d;
            Assert.AreEqual(4, referee.Answer((int)FightKind.Straight, onBeat).Damage);
            Assert.AreEqual(3, referee.Answer((int)FightKind.Straight, onBeat + 0.05d).Damage);
            int life = referee.Score.OpponentLife;
            FightReply third = referee.Answer((int)FightKind.Straight, onBeat + 0.1d);
            Assert.AreEqual(ReplyKind.Blow, third.Kind);
            Assert.AreEqual(0, third.Damage, "past the cap of two a beat");
            Assert.AreEqual(life, referee.Score.OpponentLife);
        }

        [Test]
        public void ATapOutsideTheTightWindowIsALooseBlowAndATapOutsideThePauseIsNotABlow()
        {
            FightReferee referee = Referee(new FightTuning(1, 99, 4, 1, 1, 3, 4, 3, 4, 40, 4));
            AnswerAllBefore(referee, PauseFirst);
            PlayTo(referee, PauseFirst + 0.01d);
            double onBeat = (PauseFirst + 1) * 0.5d;
            Assert.AreEqual(ReplyKind.Blow, referee.Answer((int)FightKind.Straight, onBeat + 0.05d).Kind, "past 40 ms");
            Assert.AreEqual(ReplyKind.Fury, referee.Answer((int)FightKind.Straight, onBeat - 0.035d).Kind, "35 ms early still counts");
        }

        [Test]
        public void PerfectFuryOnEveryHalfBeatKnocksTheOpponentOutInThePause()
        {
            // 4 beats = 8 half beats of 4 life each.
            FightReferee referee = Referee(Tuning(life: 32, stamina: 4));
            AnswerAllBefore(referee, PauseFirst);
            PlayTo(referee, PauseFirst + 0.01d);
            for (int half = 2 * PauseFirst; half < 2 * PauseEnd && !referee.Score.IsOver; half++)
            {
                referee.Answer((int)FightKind.Straight, half * 0.25d);
            }

            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End);
        }

        [Test]
        public void TheSongsEndIsADecisionAndTheNotesSayIt()
        {
            FightReferee referee = Referee(Tuning(life: 100));
            AnswerAllBefore(referee, End);
            PlayTo(referee, End + 0.1d);
            Assert.AreEqual(FightEnd.Decision, referee.Score.End);
            FightNote last = default;
            while (referee.TryTakeNote(out FightNote note))
            {
                last = note;
            }

            Assert.AreEqual(FightNews.Ended, last.News);
            Assert.AreEqual((int)FightEnd.Decision, last.Amount);
            Assert.AreEqual(0d, referee.MeanError, 1e-9);
            Assert.AreEqual(5, referee.Histogram.CountAt(referee.Histogram.BinCount / 2));
        }

        [Test]
        public void AChartWithAStrikeInThePauseIsRefused()
        {
            Assert.IsTrue(BeatMap.TryRead("B1|120|4|8:0;44:0", out BeatMap map));
            Assert.Throws<System.ArgumentException>(() => new FightReferee(map, Rules(), Tuning(), PauseFirst, PauseEnd, End));
        }

        private static void AnswerAllBefore(FightReferee referee, double beat)
        {
            BeatMap map = referee.Map;
            for (int i = 0; i < map.EventCount && map.Beat(i) < beat; i++)
            {
                Assert.AreEqual(ReplyKind.Defence, referee.Answer(map.Kind(i), map.Seconds(i)).Kind);
            }
        }

        // ---- the strikes and the moves --------------------------------------------------------------------------------
        [Test]
        public void TheOpponentWindsUpBeforeTheBeatAndStrikesOnIt()
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map));
            var timeline = new StrikeTimeline(map, 1f);
            Assert.AreEqual(0f, timeline.At(0.5d).WindUp, 1e-4f);
            StrikeMotion wind = timeline.At(3.5d);
            Assert.AreEqual(FightKind.FromLeft, wind.WindKind);
            Assert.Greater(wind.WindUp, 0.9f);
            Assert.AreEqual(1, wind.WindEvent);
            StrikeMotion hit = timeline.At(4.0d);
            Assert.AreEqual(FightKind.FromLeft, hit.StrikeKind);
            Assert.AreEqual(1f, hit.Strike, 1e-4f);
            Assert.AreEqual(0f, hit.WindUp, 1e-4f);
            Assert.AreEqual(0f, timeline.At(4.0d + StrikeTimeline.ReturnBeats).Strike, 1e-4f);
            Assert.AreEqual(0f, timeline.At(2.0d).WindUp, 1e-4f, "a jump back finds its place");
        }

        [Test]
        public void TheMovesRiseHoldAndFall()
        {
            var motion = new FightMotion();
            motion.Parry(1.8d, 2.0d);
            Assert.AreEqual(0f, motion.ParryAt(1.7d));
            Assert.AreEqual(1f, motion.ParryAt(2.0d + FightMotion.HoldAfterHitBeats), 1e-4f);
            Assert.AreEqual(0f, motion.ParryAt(2.0d + FightMotion.HoldAfterHitBeats + FightMotion.FallBeats), 1e-4f);
            motion.Dodge(3d, 1, double.NaN);
            Assert.AreEqual(1, motion.DodgeSide);
            Assert.AreEqual(1f, motion.DodgeAt(3d + FightMotion.BareMoveBeats), 1e-4f);
            motion.Daze(10d);
            Assert.AreEqual(1f, motion.DazedAt(50d), 1e-4f);
            motion.WakeUp(51d);
            Assert.AreEqual(0f, motion.DazedAt(52d), 1e-4f);
        }

        // ---- the real data --------------------------------------------------------------------------------------------
        [Test]
        public void TheSongsAreTheScriptsAndValid()
        {
            foreach (string name in new[] { Opponents.Rebite.Song, Opponents.Pistao.Song, Opponents.Piao.Song, Opponents.Malandro.Song, Opponents.Martelo.Song, Opponents.Rei.Song, SongImport.WarmUpSong })
            {
                var song = AssetDatabase.LoadAssetAtPath<SongDefinition>(SongImport.AssetPath(name));
                Assert.IsNotNull(song, name);
                Assert.IsNull(song.Validate(), name);
                bool track = name != SongImport.WarmUpSong;
                int layers = !track ? 4 : name == Opponents.Pistao.Song || name == Opponents.Rei.Song ? 5 : 3; // the recorded tracks: music, strikes, fury
                Assert.AreEqual(layers, song.Layers.Length, name);
                Assert.AreEqual(track ? layers - 1 : -1, song.FuryLayer, name);
                if (track)
                {
                    Assert.IsTrue(song.Layers[song.FuryLayer].name.EndsWith("_Fury"), name);
                    Assert.AreEqual(song.Layers[0].samples, song.Layers[song.FuryLayer].samples, name);
                }
            }
        }

        [TestCase("Rebite")]
        [TestCase("Pistao")]
        [TestCase("Piao")]
        [TestCase("Malandro")]
        [TestCase("Martelo")]
        public void ThePerfectFightKnocksTheOpponentOutInThePause(string id)
        {
            double koBeat = PerfectFight(id, out FightReferee referee, out int pauseFirst, out int pauseEnd);
            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End);
            Assert.Less(koBeat, pauseEnd, "a perfect fight ends in the pause");
            Assert.Greater(koBeat, pauseFirst);
            if (id == Opponents.Rebite.Id) // the captures' moments are beats of its song
            {
                Assert.Greater(koBeat, StageMoments.BeatOf(StageMoment.Lethargy) + 0.5d, "the lethargy shot comes before the knockout");
                Assert.GreaterOrEqual(StageMoments.BeatOf(StageMoment.Lethargy), pauseFirst);
            }
        }

        /// <summary>The perfect robot's fight against <paramref name="id"/>; returns the beat it ended on (-1: never).</summary>
        private static double PerfectFight(string id, out FightReferee referee, out int pauseFirst, out int pauseEnd)
        {
            var opponent = FightCharts.Load(Opponents.Named(id));
            Assert.IsNull(opponent.Validate());
            SongDefinition song = opponent.Song;
            Assert.IsTrue(song.TryGetPart(SongRole.Pause, out pauseFirst, out pauseEnd));
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            BeatMap map = song.ReadChart();
            referee = new FightReferee(map, FightCharts.RulesOf(opponent), opponent.Tuning, pauseFirst, pauseEnd, end);
            int next = 0;
            double koBeat = -1d;
            long lastHalf = -1;
            for (double beat = 0d; beat < end + 1d && koBeat < 0d; beat += 0.02d)
            {
                double seconds = beat * referee.SecondsPerBeat;
                while (next < map.EventCount && map.Seconds(next) <= seconds)
                {
                    if (map.Kind(next) != (byte)FightKind.Feint) // a feint is left alone
                    {
                        referee.Answer(map.Kind(next), map.Seconds(next));
                    }

                    next++;
                }

                long half = (long)System.Math.Round(beat * 2d);
                if (referee.Score.Lethargic && half != lastHalf && System.Math.Abs(beat * 2d - half) < 0.021d)
                {
                    lastHalf = half;
                    referee.Answer((int)FightKind.Straight, half * 0.5d * referee.SecondsPerBeat);
                }

                referee.Update(seconds);
                if (referee.Score.IsOver)
                {
                    koBeat = beat;
                }
            }

            return koBeat;
        }

        [Test]
        public void TheBossSurvivesThePauseAndFallsInTheFinalPhase()
        {
            double koBeat = PerfectFight(Opponents.Rei.Id, out FightReferee referee, out int pauseFirst, out int pauseEnd);
            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End, "life left " + referee.Score.OpponentLife);
            Assert.Greater(koBeat, pauseEnd, "phase 2 is played: a perfect fight does not end in the pause");
            Assert.IsTrue(FightCharts.Load(Opponents.Rei).Song.TryGetPart(SongRole.End, out int end, out _));
            Assert.Less(koBeat, end, "and it ends before the song's last bar");
            Assert.Greater(pauseFirst, 0);
        }

        [Test]
        public void TheHammerIsHeavyByData()
        {
            var opponent = FightCharts.Load(Opponents.Martelo);
            Assert.AreEqual(2f, opponent.WindUpBeats, "raised for two beats");
            Assert.AreEqual(2, opponent.Tuning.StrikeDamage, "a whole heart a hit");
            Assert.AreEqual(2, opponent.Tuning.StaminaPerDodge);
            Assert.AreEqual(140d, opponent.Song.BeatsPerMinute, 1e-6);
            BeatMap map = opponent.Song.ReadChart();
            for (int i = 0; i < map.EventCount; i++)
            {
                Assert.IsFalse(FightKinds.IsParry((FightKind)map.Kind(i)), "the hammer is only dodged");
                Assert.AreNotEqual((int)FightKind.Feint, map.Kind(i));
                if (i > 0)
                {
                    Assert.GreaterOrEqual(map.Beat(i) - map.Beat(i - 1), 2d - 1e-9, "never closer than the wind-up");
                }
            }
        }

        [Test]
        public void TheMomentsFallOnTheirStrikes()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            BeatMap map = opponent.Song.ReadChart();
            Assert.AreEqual(12d, map.Beat(0), 1e-9, "the first strike, a jab, on beat 12 (after its rehearsal)");
            Assert.AreEqual((int)FightKind.Straight, map.Kind(0));
            int firstHook = -1;
            for (int i = 0; i < map.EventCount && firstHook < 0; i++)
            {
                firstHook = map.Kind(i) == (int)FightKind.FromLeft ? i : -1;
            }

            Assert.AreEqual(22d, map.Beat(firstHook), 1e-9, "the first hook, from the left, on beat 22");
            Assert.AreEqual(StageMoments.BeatOf(StageMoment.Dodge), map.Beat(firstHook) + 0.05d, 1e-9);
            Assert.AreEqual(StageMoments.BeatOf(StageMoment.Parry), map.Beat(0) + 0.05d, 1e-9);
        }

        [Test]
        public void TheHudNamesTheSongsParts()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            int[] parts = FightDirector.HudParts(opponent.Song);
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 1, 2, 3, 4 }, parts);
        }
    }
}
