using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// What is heard is what is seen (L.7e): at the turn of a pass and after a fury, every rehearsal cue that sounds also
    /// glows on the fists, on the same beat; every strike thrown has its note on the trail, and the stage not quiet, from
    /// its wind-up. The sound and the picture ask the same <see cref="WarningAgenda"/>.
    /// </summary>
    public sealed class WarningVisibilityTests
    {
        private static readonly string[] Ids = { "Rebite", "Pistao", "Piao", "Malandro", "Martelo", "Rei" };
        private const double Eps = 1e-6d;

        private sealed class Fight
        {
            public OpponentDefinition Opponent;
            public SongDefinition Song;
            public BeatMap Map;
            public FightReferee Referee;
            public RehearsalPlan Rehearsal;
            public WarningAgenda Agenda;
            public BeatTrail Trail;
        }

        private static Fight Load(string id)
        {
            OpponentDefinition opponent = FightCharts.Load(Opponents.Named(id));
            SongDefinition song = opponent.Song;
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _), id);
            int furyBeats = song.TryGetPart(SongRole.Pause, out int first, out int pauseEnd) ? pauseEnd - first : FightReferee.DefaultFuryBeats;
            BeatMap map = song.ReadChart();
            var referee = new FightReferee(map, FightCharts.RulesOf(opponent), opponent.Tuning, furyBeats, end, opponent.AnswerRules,
                opponent.WindUpBeats);
            RehearsalPlan rehearsal = RehearsalPlan.For(map, song, opponent.Rehearsal);
            return new Fight
            {
                Opponent = opponent,
                Song = song,
                Map = map,
                Referee = referee,
                Rehearsal = rehearsal,
                Agenda = new WarningAgenda(referee, rehearsal),
                Trail = BeatTrail.FromChart(map),
            };
        }

        private static void PlayTo(FightReferee referee, double from, double to)
        {
            for (double beat = from; beat <= to + Eps; beat += 0.05d)
            {
                referee.Update(beat * referee.SecondsPerBeat);
            }
        }

        // The cues the director would schedule from a beat on: the sound plays exactly where the glow shows. Returns the cues
        // that fall in a quiet stretch, where the old logic sounded them with the fists dark.
        private static int AssertCuesHeardAreSeen(Fight fight, double from, string where)
        {
            int quiet = 0;
            for (int cue = 0; cue < fight.Rehearsal.Count; cue++)
            {
                double at = fight.Rehearsal.Beat(cue);
                if (at < from)
                {
                    continue;
                }

                bool heard = fight.Agenda.CueWarned(cue);
                float glow = fight.Agenda.Glow(at + RehearsalPlan.RiseBeats, out FightKind kind);
                Assert.AreEqual(heard, glow > 0f, where + ": the cue on beat " + at + " is heard " + heard + " but its glow is " + glow);
                if (heard)
                {
                    Assert.AreEqual(fight.Rehearsal.Kind(cue), kind, where + ": the colour is the cue's kind");
                    Assert.IsFalse(fight.Referee.Silent(at), where);
                }

                if (fight.Referee.Silent(at))
                {
                    quiet++;
                }
            }

            return quiet;
        }

        // Every strike thrown from a beat on: the stage is not quiet from its wind-up to its hit, and its note is on the trail
        // the whole wind-up before it (the minimum reaction time), with no held-back note among them.
        private static void AssertThrownStrikesAreWarned(Fight fight, double from, string where)
        {
            double windUp = fight.Opponent.WindUpBeats;
            FightReferee referee = fight.Referee;
            var notes = new TrailNote[BeatTrail.Capacity];
            for (int i = 0; i < referee.EventCount; i++)
            {
                double hit = referee.BeatOf(i);
                if (hit < from || referee.HeldBack(i))
                {
                    continue;
                }

                for (double beat = hit - windUp; beat <= hit + Eps; beat += 0.25d)
                {
                    Assert.IsFalse(referee.Silent(beat), where + ": the strike on beat " + hit + " is thrown but the stage is quiet on " + beat);
                    int count = fight.Trail.Collect(beat, notes, wanted: index => !referee.HeldBack(index));
                    Assert.IsTrue(HasNoteAt(notes, count, (float)(hit - beat)),
                        where + ": the note of the strike on beat " + hit + " is not on the trail on beat " + beat);
                    for (int n = 0; n < count; n++)
                    {
                        Assert.IsTrue(IsThrownNoteOffset(fight, beat, notes[n].Offset), where + ": a held-back note is on the trail on beat " + beat);
                    }
                }
            }
        }

        private static bool HasNoteAt(TrailNote[] notes, int count, float offset)
        {
            for (int n = 0; n < count; n++)
            {
                if (System.Math.Abs(notes[n].Offset - offset) < 1e-4f)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsThrownNoteOffset(Fight fight, double beat, float offset)
        {
            double at = beat + offset;
            for (int i = 0; i < fight.Referee.EventCount; i++)
            {
                if (System.Math.Abs(fight.Referee.BeatOf(i) - at) < 1e-4d && !fight.Referee.HeldBack(i))
                {
                    return true;
                }
            }

            return false;
        }

        [TestCaseSource(nameof(Ids))]
        public void AtTheTurnOfAPassTheCueIsSeenWhereverItIsHeardAndEveryThrownStrikeIsOnTheTrail(string id)
        {
            Fight fight = Load(id);
            double from = fight.Song.LoopStartBeat;
            fight.Referee.BeginPass(from);

            AssertCuesHeardAreSeen(fight, from, id + " pass turn");
            AssertThrownStrikesAreWarned(fight, from, id + " pass turn");
        }

        [TestCaseSource(nameof(Ids))]
        public void AfterTheFuryTheCueIsSeenWhereverItIsHeardAndEveryThrownStrikeIsOnTheTrail(string id)
        {
            Fight fight = Load(id);
            FightReferee referee = fight.Referee;
            Assert.IsTrue(fight.Song.TryGetPart(SongRole.Fight, out int fightFirst, out _));
            double start = fightFirst + 2d;
            PlayTo(referee, 0d, start);
            for (int n = 0; n < 500 && referee.Score.OpponentStamina > 0; n++)
            {
                referee.Score.Defend(FightKind.Straight, true); // the stamina runs out
            }

            Assert.AreEqual(0, referee.Score.OpponentStamina, id);
            PlayTo(referee, start + 0.05d, start + 40d); // the hero may fall after the fury: what the fury held back is already settled
            Assert.Greater(referee.FuryEndBeat, referee.FuryStartBeat, id + ": the fury began");
            Assert.IsFalse(referee.Score.Lethargic, id + ": and ended");

            AssertCuesHeardAreSeen(fight, referee.FuryStartBeat, id + " after the fury");
            AssertThrownStrikesAreWarned(fight, referee.FuryStartBeat, id + " after the fury");
        }

        [Test]
        public void TheQuietStretchesHoldCuesTheOldLogicSoundedWithTheFistsDark()
        {
            int quiet = 0;
            foreach (string id in Ids)
            {
                Fight fight = Load(id);
                fight.Referee.BeginPass(fight.Song.LoopStartBeat);
                quiet += AssertCuesHeardAreSeen(fight, fight.Song.LoopStartBeat, id);
            }

            Assert.Greater(quiet, 0, "the cues in a quiet stretch are the defect: with none the test would prove nothing");
        }
    }
}
