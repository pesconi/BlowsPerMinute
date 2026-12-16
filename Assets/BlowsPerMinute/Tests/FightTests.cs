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
        // a jab on 14; a pass of 16 beats; a fury lasts 4 beats.
        private const string Chart = "B1|120|4|8:0;16:2;24:3;32:0;56:0";
        private const int FuryBeats = 4;
        private const int End = 16;

        private static FightTuning Tuning(int life = 20, int stamina = 4) => new FightTuning(1, life, stamina, 1, 1, 3, 4, 3, 4);

        private static ChartRules Rules() => FightKinds.Rules(HitWindows.FromMilliseconds(45, 90, 150),
            HitWindows.FromMilliseconds(60, 130, 180), GestureSettings.Default);

        private static FightReferee Referee(FightTuning tuning)
        {
            Assert.IsTrue(BeatMap.TryRead(Chart, out BeatMap map), Chart);
            return new FightReferee(map, Rules(), tuning, FuryBeats, End);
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
            Assert.AreEqual(0, score.Fury(true), "no fury blow before the fury");
            score.BeginFury();
            Assert.IsTrue(score.Lethargic);
            Assert.AreEqual(4, score.Fury(true));
            Assert.AreEqual(FightTuning.DefaultFuryExhaustion, score.EndFury(), "the fury leaves it exhausted");
            Assert.IsFalse(score.Lethargic);
            Assert.AreEqual(2, score.OpponentStamina);
            Assert.AreEqual(20 - 4 - FightTuning.DefaultFuryExhaustion, score.OpponentLife);
            Assert.AreEqual(0, score.EndFury(), "nothing to end");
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
            Assert.AreEqual(0, score.Stars());
        }

        [Test]
        public void TheStarsFollowTheHeartsLeftAtTheKnockOut()
        {
            Assert.AreEqual(0, new FightScore(Tuning()).Stars(), "a fight that is not won has none");
            foreach ((int taken, int stars) in new[] { (0, 3), (2, 3), (3, 2), (5, 2), (6, 1), (7, 1) })
            {
                var score = new FightScore(Tuning(life: 3));
                for (int i = 0; i < taken; i++)
                {
                    score.Take();
                }

                score.Counter(false);
                Assert.AreEqual(FightEnd.KnockOut, score.End);
                Assert.AreEqual(stars, score.Stars(), taken + " half hearts taken");
            }
        }

        [Test]
        public void TheExhaustionOfTheFuryCanKnockOutTheOpponent()
        {
            var score = new FightScore(Tuning(life: 5));
            score.BeginFury();
            Assert.AreEqual(5, score.EndFury(), "it cannot lose more than it has");
            Assert.AreEqual(FightEnd.KnockOut, score.End);
        }

        [Test]
        public void BadTuningIsRefused()
        {
            Assert.IsNotNull(new FightTuning(0, 20, 4, 1, 1, 3, 4, 3, 4).Validate());
            Assert.IsNotNull(new FightTuning(1, 20, 4, 1, 1, 5, 4, 3, 4).Validate(), "a perfect counter hurts at least as much");
            Assert.IsNotNull(new FightTuning(1, 20, 4, 1, 1, 3, 4, 3, 4, 60, 4, 0).Validate(), "a fury that costs nothing leaves a defence-only fight endless");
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
            return new FightReferee(map, Rules(), Tuning(), FuryBeats, End);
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
        public void SpentStaminaStartsTheFuryOnTheFirstCleanBeatAndTheDataEndsIt()
        {
            FightReferee referee = Referee(Tuning(life: 40, stamina: 2));
            var bout = new Bout(referee);
            bout.To(3.9d);
            Assert.IsFalse(referee.Score.Lethargic, "one defence only: the stamina is not spent");
            bout.To(4.05d);
            Assert.AreEqual(0, referee.Score.OpponentStamina, "the second defence spent it");
            Assert.IsFalse(referee.Score.Lethargic, "but the strike of beat 6 is warned from beat 5: the fury waits for beat 5, where nothing is half said");
            bout.To(5.05d);
            Assert.IsTrue(referee.Score.Lethargic);
            Assert.AreEqual(5, referee.FuryStartBeat);
            Assert.AreEqual(5 + FuryBeats, referee.FuryEndBeat);
            Assert.AreEqual(1, referee.FuryEpisodes);
            Assert.IsTrue(referee.InFury(6d));
            Assert.IsFalse(referee.InFury(9d));
            bout.To(9.05d);
            Assert.IsFalse(referee.Score.Lethargic);
            Assert.AreEqual(2, referee.Score.OpponentStamina, "the stamina is back");
            FightNote ended = LastNews(referee, FightNews.FuryEnded);
            Assert.AreEqual(FightNews.FuryEnded, ended.News);
            Assert.AreEqual(FightTuning.DefaultFuryExhaustion, ended.Amount, "and it is exhausted");
        }

        [Test]
        public void TheStrikesOfTheFuryAreNotThrown()
        {
            FightReferee referee = Referee(Tuning(life: 99, stamina: 2));
            var bout = new Bout(referee);
            bout.To(16.01d);
            Assert.AreEqual(0, referee.Score.StrikesTaken);
            Assert.IsFalse(referee.Landed(2), "the hook on beat 6 is in the fury");
            Assert.AreEqual(3, referee.Score.Defences, "the strikes of beats 2, 4 and 14: the ones on 6 and 8 are in the fury");
        }

        [Test]
        public void TheFuryDoesNotDependOnTheSongsTime()
        {
            FightReferee referee = Referee(Tuning(life: 99, stamina: 100));
            var bout = new Bout(referee);
            bout.To(16.01d);
            Assert.AreEqual(0, referee.FuryEpisodes, "a boss with stamina left is never in its fury, whatever the beat");
            Assert.IsTrue(referee.PassComplete);
        }

        [Test]
        public void ATiredOpponentTakesFuryBlows()
        {
            FightReferee referee = Referee(Tuning(life: 40, stamina: 2));
            var bout = new Bout(referee);
            bout.To(5.05d);
            Assert.IsTrue(referee.Score.Lethargic);
            int lifeBefore = referee.Score.OpponentLife;
            int errorsBefore = referee.ErrorCount;
            double onBeat = (referee.FuryStartBeat + 1) * 0.5d;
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
        }

        [Test]
        public void FuryBlowsPastTheCapOfABeatTakeNoLife()
        {
            FightReferee referee = Referee(new FightTuning(1, 99, 2, 1, 1, 3, 4, 3, 4, 60, 2));
            new Bout(referee).To(5.05d);
            double onBeat = (referee.FuryStartBeat + 1) * 0.5d;
            Assert.AreEqual(4, referee.Answer((int)FightKind.Straight, onBeat).Damage);
            Assert.AreEqual(3, referee.Answer((int)FightKind.Straight, onBeat + 0.05d).Damage);
            int life = referee.Score.OpponentLife;
            FightReply third = referee.Answer((int)FightKind.Straight, onBeat + 0.1d);
            Assert.AreEqual(ReplyKind.Blow, third.Kind);
            Assert.AreEqual(0, third.Damage, "past the cap of two a beat");
            Assert.AreEqual(life, referee.Score.OpponentLife);
        }

        [Test]
        public void ATapOutsideTheTightWindowIsALooseBlowAndATapOutsideTheFuryIsNotABlow()
        {
            FightReferee referee = Referee(new FightTuning(1, 99, 2, 1, 1, 3, 4, 3, 4, 40, 4));
            new Bout(referee).To(5.05d);
            double onBeat = (referee.FuryStartBeat + 1) * 0.5d;
            Assert.AreEqual(ReplyKind.Blow, referee.Answer((int)FightKind.Straight, onBeat + 0.05d).Kind, "past 40 ms");
            Assert.AreEqual(ReplyKind.Fury, referee.Answer((int)FightKind.Straight, onBeat - 0.035d).Kind, "35 ms early still counts");
            Assert.AreNotEqual(ReplyKind.Fury, referee.Answer((int)FightKind.Straight, (referee.FuryEndBeat + 1) * 0.5d).Kind, "after the fury it is a parry again");
        }

        [Test]
        public void PerfectFuryOnEveryHalfBeatKnocksTheOpponentOutInTheFury()
        {
            // 4 beats = 8 half beats of 4 life each; the parry of beat 2 counters for 4 more.
            FightReferee referee = Referee(Tuning(life: 32, stamina: 2));
            new Bout(referee).To(5.05d);
            for (int half = 2 * referee.FuryStartBeat; half < 2 * referee.FuryEndBeat && !referee.Score.IsOver; half++)
            {
                referee.Answer((int)FightKind.Straight, half * 0.25d);
            }

            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End);
        }

        // ---- the passes, and the end only by a knock-out or a defeat (T46) --------------------------------------------------
        [Test]
        public void TheSongsEndStartsAnotherPassNotADecision()
        {
            FightReferee referee = Referee(Tuning(life: 100, stamina: 100));
            var bout = new Bout(referee);
            bout.To(15.9d);
            Assert.IsFalse(referee.PassComplete);
            bout.To(16.01d);
            Assert.IsTrue(referee.PassComplete);
            Assert.AreEqual(FightEnd.None, referee.Score.End, "the song's end decides nothing");
            Assert.AreEqual(1, referee.Passes);
            int defences = referee.Score.Defences;
            referee.BeginPass();
            bout.NextPass();
            Assert.AreEqual(2, referee.Passes);
            Assert.IsFalse(referee.PassComplete);
            Assert.IsFalse(referee.Landed(0));
            bout.To(16.01d);
            Assert.AreEqual(2 * defences, referee.Score.Defences, "the same strikes are defended again, the score keeps adding");
            Assert.IsTrue(referee.PassComplete);
            Assert.AreEqual(FightEnd.None, referee.Score.End);
        }

        [Test]
        public void AHeroWhoDoesNothingLosesInAFewPasses()
        {
            FightReferee referee = Referee(Tuning(life: 100, stamina: 100));
            var bout = new Bout(referee, answering: false);
            for (int pass = 0; pass < 6 && !referee.Score.IsOver; pass++)
            {
                bout.To(16.01d);
                if (referee.PassComplete)
                {
                    referee.BeginPass();
                    bout.NextPass();
                }
            }

            Assert.AreEqual(FightEnd.Defeat, referee.Score.End);
            Assert.AreEqual(0, referee.Score.Stars());
            Assert.LessOrEqual(referee.Passes, 3, "five strikes a pass, eight half hearts");
        }

        // The chart of only dodges: no parry, so no counter hurts the opponent: the only life it loses is the fury's exhaustion.
        private const string DodgesChart = "B1|120|4|16:2;24:3;32:2;48:3;56:2";

        [Test]
        public void AHeroWhoOnlyDefendsEndsTheFightByTheExhaustionOfTheFuries()
        {
            Assert.IsTrue(BeatMap.TryRead(DodgesChart, out BeatMap map), DodgesChart);
            var referee = new FightReferee(map, Rules(), Tuning(life: 20, stamina: 2), FuryBeats, End);
            var bout = new Bout(referee);
            for (int pass = 0; pass < 12 && !referee.Score.IsOver; pass++)
            {
                bout.To(16.01d);
                if (referee.PassComplete)
                {
                    referee.BeginPass();
                    bout.NextPass();
                }
            }

            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End, "defending is slower than hitting, but it ends");
            Assert.AreEqual(0, referee.Score.StrikesTaken);
            Assert.AreEqual(3, referee.Score.Stars());
            Assert.AreEqual(4, referee.FuryEpisodes, "20 life, 6 of exhaustion a fury: four of them");
            Assert.LessOrEqual(referee.Passes, 8);
        }

        [Test]
        public void ABossWithFullStaminaThatNobodyHurtsKeepsFightingAndIsNeverStuck()
        {
            // The old bug: back from the ad with the stamina full, the boss stood still until the window passed, then could not
            // be killed and the music ended the fight. Now there is no window: the stamina decides, and the song loops.
            FightReferee referee = Referee(Tuning(life: 100, stamina: 100));
            var bout = new Bout(referee);
            for (int pass = 0; pass < 5; pass++)
            {
                bout.To(16.01d);
                Assert.IsTrue(referee.PassComplete, "pass " + pass + " ends and the next one starts");
                Assert.IsFalse(referee.Score.IsOver);
                referee.BeginPass();
                bout.NextPass();
            }

            Assert.AreEqual(6, referee.Passes);
            Assert.AreEqual(0, referee.FuryEpisodes);
        }

        [Test]
        public void AFuryThatDoesNotFitBeforeTheEndWaitsForTheNextPass()
        {
            FightReferee referee = Referee(Tuning(life: 99, stamina: 4));
            var bout = new Bout(referee);
            bout.To(16.01d); // defences on 2, 4, 6, 8 spent the stamina: the fury ran 9 to 13 (the clean beat after the last strike) and held the jab on 14 back
            Assert.AreEqual(1, referee.FuryEpisodes);
            Assert.IsFalse(referee.Score.Lethargic);
            referee.BeginPass();
            bout.NextPass();
            bout.To(9.05d);
            Assert.AreEqual(2, referee.FuryEpisodes, "the next pass has its fury again");
        }

        private static FightNote LastNews(FightReferee referee, FightNews news)
        {
            FightNote found = default;
            while (referee.TryTakeNote(out FightNote note))
            {
                if (note.News == news)
                {
                    found = note;
                }
            }

            return found;
        }

        // A player at the glass: every strike is defended perfectly (or none, when not answering) as the song reaches it,
        // and the referee is updated every twentieth of a second. The strikes of a fury are not thrown, so they are left alone.
        private sealed class Bout
        {
            private readonly FightReferee referee;
            private readonly bool answering;
            private int next;
            private int step;

            public Bout(FightReferee referee, bool answering = true)
            {
                this.referee = referee;
                this.answering = answering;
            }

            public void NextPass()
            {
                next = 0;
                step = 0;
            }

            public void To(double beat)
            {
                BeatMap map = referee.Map;
                int last = (int)System.Math.Round(beat * 10d);
                for (; step <= last; step++)
                {
                    double seconds = step / 20d;
                    while (next < map.EventCount && map.Seconds(next) <= seconds + 1e-9)
                    {
                        if (answering && map.Kind(next) != (byte)FightKind.Feint && !referee.Score.IsOver
                            && !referee.InFury(map.Beat(next)))
                        {
                            referee.Answer(map.Kind(next), map.Seconds(next));
                        }

                        next++;
                    }

                    referee.Update(seconds);
                }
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
        [TestCase("Rei")]
        public void ThePerfectRobotKnocksEveryOpponentOutWithinAFewPasses(string id)
        {
            double koBeat = PerfectFight(id, out FightReferee referee);
            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End, id + ": life left " + referee.Score.OpponentLife);
            Assert.Greater(koBeat, 0d);
            Assert.GreaterOrEqual(referee.FuryEpisodes, 1, "the stamina brought the fury");
            Assert.AreEqual(3, referee.Score.Stars(), "perfect defences take no heart");
            Assert.LessOrEqual(referee.Passes, MaxRobotPasses, id);
        }

        private const int MaxRobotPasses = 4;

        /// <summary>
        /// The perfect robot's fight against <paramref name="id"/>, over as many passes as it takes: every strike defended
        /// perfectly, a blow on every half beat of a fury. Returns the beat of the whole fight it ended on (-1: never).
        /// </summary>
        private static double PerfectFight(string id, out FightReferee referee)
        {
            var opponent = FightCharts.Load(Opponents.Named(id));
            Assert.IsNull(opponent.Validate());
            SongDefinition song = opponent.Song;
            int furyBeats = song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd) ? pauseEnd - pauseFirst : FightReferee.DefaultFuryBeats;
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            BeatMap map = song.ReadChart();
            referee = new FightReferee(map, FightCharts.RulesOf(opponent), opponent.Tuning, furyBeats, end, opponent.AnswerRules);
            double koBeat = -1d;
            for (int pass = 0; pass < MaxRobotPasses + 2 && koBeat < 0d; pass++)
            {
                int next = 0;
                long lastHalf = -1;
                for (double beat = 0d; beat < end + 1d && koBeat < 0d && !referee.PassComplete; beat += 0.02d)
                {
                    double seconds = beat * referee.SecondsPerBeat;
                    while (next < map.EventCount && map.Seconds(next) <= seconds)
                    {
                        if (map.Kind(next) != (byte)FightKind.Feint && !referee.InFury(map.Beat(next))) // a feint is left alone
                        {
                            referee.Answer(map.Kind(next), map.Seconds(next));
                        }

                        next++;
                    }

                    long half = (long)System.Math.Round(beat * 2d);
                    if (referee.InFury(beat) && half != lastHalf && System.Math.Abs(beat * 2d - half) < 0.021d)
                    {
                        lastHalf = half;
                        referee.Answer((int)FightKind.Straight, half * 0.5d * referee.SecondsPerBeat);
                    }

                    referee.Update(seconds);
                    if (referee.Score.IsOver)
                    {
                        koBeat = pass * (double)end + beat;
                    }
                }

                if (koBeat < 0d)
                {
                    Assert.IsTrue(referee.PassComplete, id + ": the pass ends before the song does");
                    referee.BeginPass();
                }
            }

            return koBeat;
        }

        [TestCase("Rebite")]
        [TestCase("Rei")]
        public void ARobotThatOnlyDefendsStillEndsTheFight(string id)
        {
            var opponent = FightCharts.Load(Opponents.Named(id));
            SongDefinition song = opponent.Song;
            int furyBeats = song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd) ? pauseEnd - pauseFirst : FightReferee.DefaultFuryBeats;
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            BeatMap map = song.ReadChart();
            var referee = new FightReferee(map, FightCharts.RulesOf(opponent), opponent.Tuning, furyBeats, end, opponent.AnswerRules);
            const int PassLimit = 40;
            for (int pass = 0; pass < PassLimit && !referee.Score.IsOver; pass++)
            {
                int next = 0;
                for (double beat = 0d; beat < end + 1d && !referee.PassComplete && !referee.Score.IsOver; beat += 0.02d)
                {
                    double seconds = beat * referee.SecondsPerBeat;
                    while (next < map.EventCount && map.Seconds(next) <= seconds)
                    {
                        if (map.Kind(next) != (byte)FightKind.Feint && !referee.InFury(map.Beat(next)))
                        {
                            referee.Answer(map.Kind(next), map.Seconds(next));
                        }

                        next++;
                    }

                    referee.Update(seconds); // never a tap in the fury
                }

                if (referee.PassComplete)
                {
                    referee.BeginPass();
                }
            }

            Assert.AreEqual(FightEnd.KnockOut, referee.Score.End, id + " after " + referee.Passes + " passes");
            Assert.Less(referee.Passes, PassLimit, "not infinite: it took " + referee.Passes + " passes");
            PerfectFight(id, out FightReferee hitting);
            Assert.GreaterOrEqual(referee.Passes, hitting.Passes, "and never faster than hitting");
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
    }
}
