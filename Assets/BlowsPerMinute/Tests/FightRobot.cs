using System;
using System.Collections.Generic;
using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// Plays a whole fight on an opponent's real chart, pass after pass, the way the director drives it: the cues are scheduled
    /// a little ahead and commit their strikes, the song folds back to its loop. It never sees more than the player does (what
    /// is held back is not answered) and writes down every broken promise in <see cref="Faults"/>.
    /// </summary>
    internal sealed class FightRobot
    {
        public const double Step = 0.05d;

        public static readonly string[] Ids = { "Rebite", "Pistao", "Piao", "Malandro", "Martelo", "Rei" };

        private const double CueLead = 0.5d; // the director's
        private const double ReachableSeconds = 0.03d; // well inside every opponent's windows
        private const double Eps = 1e-6d;

        private readonly BeatMap map;
        private readonly RehearsalPlan rehearsal;
        private readonly WarningAgenda agenda;
        private readonly BeatTrail trail;
        private readonly TrailNote[] notes = new TrailNote[BeatTrail.Capacity];
        private readonly System.Random random;
        private readonly double skill;
        private readonly bool hits;
        private readonly double[] errors;
        private readonly bool[] answered;
        private readonly bool[] drawn;
        private readonly int loopStart;
        private readonly int loop;
        private readonly List<Cue> cues = new List<Cue>();
        private double beat;
        private double offset;
        private double lastFuryTap = double.NegativeInfinity;
        private int cueNext;
        private int cuesAhead;

        /// <param name="id">The opponent.</param>
        /// <param name="skill">Share of the strikes it answers; 1 answers every one, on the dot.</param>
        /// <param name="seed">The seed of its mistakes.</param>
        /// <param name="hits">False for one that only defends.</param>
        /// <param name="life">The opponent's life, 0 for the data's.</param>
        public FightRobot(string id, double skill = 1d, int seed = 0, bool hits = true, int life = 0)
        {
            Opponent = FightCharts.Load(Opponents.Named(id));
            Assert.IsNull(Opponent.Validate(), id);
            SongDefinition song = Opponent.Song;
            map = song.ReadChart();
            int furyBeats = song.TryGetPart(SongRole.Pause, out int first, out int pauseEnd) ? pauseEnd - first : FightReferee.DefaultFuryBeats;
            rehearsal = RehearsalPlan.For(map, song, Opponent.Rehearsal);
            FightTuning t = Opponent.Tuning;
            FightTuning tuning = life <= 0 ? t : new FightTuning(t.StrikeDamage, life, t.Stamina, t.StaminaPerDodge, t.StaminaPerParry, t.CounterDamage,
                t.CounterDamagePerfect, t.FuryDamage, t.FuryDamagePerfect, slumpBeats: t.SlumpBeats, recoveryBeats: t.RecoveryBeats);
            Referee = new FightReferee(map, FightCharts.RulesOf(Opponent), tuning, furyBeats, song.PassBeats, Opponent.AnswerRules,
                Opponent.WindUpBeats, song.LoopStartBeat, rehearsal.WarningStarts(Opponent.WindUpBeats));
            agenda = new WarningAgenda(Referee, rehearsal);
            trail = BeatTrail.FromChart(map);
            loopStart = song.LoopStartBeat;
            loop = song.PassBeats - loopStart;
            this.skill = skill;
            this.hits = hits;
            random = new System.Random(seed);
            errors = new double[map.EventCount];
            answered = new bool[map.EventCount];
            drawn = new bool[map.EventCount];
            Deal();
        }

        public OpponentDefinition Opponent { get; }

        public FightReferee Referee { get; }

        /// <summary>It hits in the fury.</summary>
        public bool Hits => hits;

        /// <summary>Beats of fight so far: the passes one after the other.</summary>
        public double Elapsed => beat + offset;

        public List<string> Faults { get; } = new List<string>();

        public List<Strike> Strikes { get; } = new List<Strike>();

        /// <summary>What happened to the phases, on the fight's beats.</summary>
        public List<(FightNews news, double at)> Phases { get; } = new List<(FightNews, double)>();

        /// <summary>The opponent runs out of stamina now.</summary>
        public void Exhaust()
        {
            for (int i = 0; i < 9999 && Referee.Score.OpponentStamina > 0; i++)
            {
                Referee.Score.Defend(FightKind.Straight, false);
            }
        }

        /// <summary>Plays until <paramref name="elapsed"/> beats of fight or its end.</summary>
        public void PlayTo(double elapsed)
        {
            while (Elapsed < elapsed - Eps && !Referee.Score.IsOver)
            {
                Tick();
            }
        }

        private void Tick()
        {
            double before = beat;
            ScheduleCues();
            beat += Step;
            AnswerStrikes();
            TapTheFury();
            Referee.Update(beat * Referee.SecondsPerBeat);
            TakeNews();
            CheckGlows();
            CheckStrikes(before);
            if (Referee.PassComplete)
            {
                Referee.BeginPass();
                beat -= loop;
                offset += loop;
                cueNext = FirstCue() + cuesAhead;
                cuesAhead = 0;
                Deal();
            }
        }

        private int FirstCue()
        {
            int cue = 0;
            while (cue < rehearsal.Count && rehearsal.Beat(cue) < loopStart)
            {
                cue++;
            }

            return cue;
        }

        private void Deal()
        {
            for (int i = 0; i < errors.Length; i++)
            {
                errors[i] = skill >= 1d ? 0d : random.NextDouble() > skill ? double.NaN : (random.NextDouble() * 2d - 1d) * ReachableSeconds;
                answered[i] = drawn[i] = false;
            }
        }

        private void ScheduleCues()
        {
            for (; cueNext < rehearsal.Count && rehearsal.Beat(cueNext) <= beat + CueLead; cueNext++)
            {
                if (rehearsal.Beat(cueNext) >= beat && agenda.CueWarned(cueNext))
                {
                    Referee.Commit(rehearsal.Event(cueNext));
                    cues.Add(new Cue(cueNext, offset + rehearsal.Beat(cueNext), rehearsal.Event(cueNext), offset + map.Beat(rehearsal.Event(cueNext))));
                }
            }

            if (cueNext < rehearsal.Count)
            {
                return;
            }

            for (int i = FirstCue() + cuesAhead; i < rehearsal.Count && rehearsal.Beat(i) + loop <= beat + CueLead; i++, cuesAhead++)
            {
                if (Referee.ThrownNextPass(rehearsal.Event(i)))
                {
                    Referee.Commit(rehearsal.Event(i), true);
                    cues.Add(new Cue(i, offset + loop + rehearsal.Beat(i), rehearsal.Event(i), offset + loop + map.Beat(rehearsal.Event(i))));
                }
            }
        }

        private void AnswerStrikes()
        {
            for (int i = 0; i < map.EventCount; i++)
            {
                double at = map.Seconds(i) + errors[i];
                if (answered[i] || double.IsNaN(at) || at > beat * Referee.SecondsPerBeat || Referee.HeldBack(i))
                {
                    continue;
                }

                answered[i] = true;
                if (map.Kind(i) == (byte)FightKind.Feint)
                {
                    continue; // left alone
                }

                FightReply reply = Referee.Answer(map.Kind(i), at);
                if (reply.Kind != ReplyKind.Defence && !Referee.Score.IsOver)
                {
                    Faults.Add("the strike on beat " + (offset + map.Beat(i)) + " cannot be defended: " + reply.Kind);
                }
            }
        }

        private void TapTheFury()
        {
            double half = Math.Floor(beat * 2d + Eps) / 2d;
            if (!hits || half + offset <= lastFuryTap || !Referee.InFury(half))
            {
                return;
            }

            lastFuryTap = half + offset;
            FightReply reply = Referee.Answer((int)FightKind.Straight, half * Referee.SecondsPerBeat);
            if (reply.Kind != ReplyKind.Fury && !Referee.Score.IsOver)
            {
                Faults.Add("the fury's beat " + (half + offset) + " cannot be hit: " + reply.Kind);
            }
        }

        private void TakeNews()
        {
            while (Referee.TryTakeNote(out FightNote note))
            {
                if (note.News == FightNews.Exhausted || note.News == FightNews.FuryBegan || note.News == FightNews.FuryEnded
                    || note.News == FightNews.Recovered)
                {
                    Phases.Add((note.News, Elapsed));
                }
            }
        }

        // Every cue heard lights the fists on its beat, in its colour.
        private void CheckGlows()
        {
            foreach (Cue cue in cues)
            {
                double shown = cue.At + RehearsalPlan.RiseBeats;
                if (Elapsed >= shown && Elapsed - Step < shown
                    && (agenda.Glow(shown - offset, out FightKind kind) <= 0f || kind != rehearsal.Kind(cue.Index)))
                {
                    Faults.Add("the cue heard on beat " + cue.At + " does not light the fists");
                }
            }
        }

        // A strike is on the trail from its wind-up on, or it is not thrown; and one heard is thrown.
        private void CheckStrikes(double before)
        {
            for (int i = 0; i < map.EventCount && !Referee.Score.IsOver; i++)
            {
                double hit = map.Beat(i);
                double windUp = hit - Opponent.WindUpBeats;
                if (beat >= windUp && before < windUp)
                {
                    drawn[i] = OnTrail(i, hit);
                }

                if (beat < hit || before >= hit)
                {
                    continue;
                }

                bool thrown = !Referee.HeldBack(i);
                if (thrown != drawn[i])
                {
                    Faults.Add("the strike on beat " + (hit + offset) + " is thrown " + thrown + " but its note was on the trail " + drawn[i]);
                }

                Cue heard = cues.Find(c => c.Event == i && Math.Abs(c.Hit - hit - offset) < Eps);
                if (heard != null && !thrown)
                {
                    Faults.Add("the strike on beat " + (hit + offset) + " was heard and never came");
                }

                if (thrown)
                {
                    Strikes.Add(new Strike(hit + offset, Referee.Opening(i), heard != null));
                }
            }
        }

        private bool OnTrail(int strike, double hit)
        {
            int count = trail.Collect(beat, notes, wanted: index => !Referee.HeldBack(index));
            for (int n = 0; n < count; n++)
            {
                if (Math.Abs(notes[n].Offset - (hit - beat)) < 1e-3d)
                {
                    return !Referee.HeldBack(strike);
                }
            }

            return false;
        }

        public readonly struct Strike
        {
            public Strike(double at, bool opening, bool heard)
            {
                At = at;
                Opening = opening;
                Heard = heard;
            }

            public double At { get; }

            /// <summary>It belongs to the first phrase after a transition.</summary>
            public bool Opening { get; }

            /// <summary>Its cue sounded and lit the fists.</summary>
            public bool Heard { get; }
        }

        private sealed class Cue
        {
            public Cue(int index, double at, int strike, double hit)
            {
                Index = index;
                At = at;
                Event = strike;
                Hit = hit;
            }

            public int Index { get; }

            public double At { get; }

            public int Event { get; }

            public double Hit { get; }
        }
    }
}
