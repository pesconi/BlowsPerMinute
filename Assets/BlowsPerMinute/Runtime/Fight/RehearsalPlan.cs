using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Decision D9: the rehearsal cues of a fight. In each rehearsal bar the opponent shows the phrase that follows, in
    /// its rhythm: a cue per strike (how many of them it shows is the opponent's <see cref="OpponentDefinition.RehearsalRule"/>,
    /// <see cref="Shown"/>; the others are warned only in the phrase that opens the attack after a transition),
    /// <c>(phraseBar − bar) × beatsPerBar</c> beats before that strike's hit, with its kind (the fist lights and its sound
    /// plays). Built once at the start of a fight into fixed arrays; <see cref="GlowAt"/> walks them with a cursor (a jump
    /// back finds its place again) and allocates nothing.
    /// </summary>
    public sealed class RehearsalPlan
    {
        /// <summary>The fist lights this early before its cue, peaks on it and is dark again this long after.</summary>
        public const double RiseBeats = 0.15d;
        public const double FadeBeats = 0.6d;

        private readonly BeatMap map;
        private readonly double[] beats;
        private readonly bool[] shown;
        private readonly FightKind[] kinds;
        private readonly int[] events;
        private readonly double[] barFrom;
        private readonly double[] barTo;
        private int cursor;
        private double lastBeat = double.NegativeInfinity;

        /// <summary>The plan of a fight's song: the rehearsals written in it, on the map's strikes.</summary>
        public static RehearsalPlan For(BeatMap map, SongDefinition song, OpponentDefinition.RehearsalRule rule)
        {
            if (song == null)
            {
                throw new ArgumentNullException(nameof(song));
            }

            var all = new SongDefinition.Rehearsal[song.RehearsalCount];
            for (int i = 0; i < all.Length; i++)
            {
                all[i] = song.RehearsalAt(i);
            }

            return song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd)
                ? new RehearsalPlan(map, all, song.BeatsPerBar, rule, pauseFirst, pauseEnd - pauseFirst)
                : new RehearsalPlan(map, all, song.BeatsPerBar, rule);
        }

        /// <param name="map">The chart the cues belong to.</param>
        /// <param name="rehearsals">The song's rehearsals, in order.</param>
        /// <param name="beatsPerBar">Beats in a bar.</param>
        /// <param name="rule">How much of each phrase the opponent shows.</param>
        /// <param name="fillFirstBeat">First beat of the part <see cref="PauseFill"/> filled: its phrases are rehearsed like the ones they repeat.</param>
        /// <param name="fillBeats">Beats of that part; 0: none.</param>
        public RehearsalPlan(BeatMap map, SongDefinition.Rehearsal[] rehearsals, int beatsPerBar,
            OpponentDefinition.RehearsalRule rule, int fillFirstBeat = 0, int fillBeats = 0)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            if (beatsPerBar < 1 || !rule.IsValid)
            {
                throw new ArgumentOutOfRangeException(nameof(beatsPerBar));
            }

            this.map = map;
            List<(SongDefinition.Rehearsal rehearsal, int phrase)> all = Filled(rehearsals, beatsPerBar, fillFirstBeat, fillBeats);
            shown = new bool[map.EventCount];
            beats = new double[map.EventCount];
            kinds = new FightKind[map.EventCount];
            events = new int[map.EventCount];
            barFrom = new double[all.Count];
            barTo = new double[all.Count];
            for (int p = 0; p < all.Count; p++)
            {
                SongDefinition.Rehearsal r = all[p].rehearsal;
                double from = r.phraseBar * beatsPerBar;
                double to = (r.phraseBar + r.bars) * beatsPerBar;
                double shift = (r.phraseBar - r.bar) * beatsPerBar;
                barFrom[p] = r.bar * beatsPerBar;
                barTo[p] = (r.bar + r.bars) * beatsPerBar;
                int first = -1;
                int inPhrase = 0;
                for (int i = 0; i < map.EventCount; i++)
                {
                    double hit = map.Beat(i);
                    if (hit >= from && hit < to)
                    {
                        first = first < 0 ? i : first;
                        inPhrase++;
                    }
                }

                int ruled = rule.StrikesFor(all[p].phrase, inPhrase);
                for (int k = 0; k < inPhrase; k++)
                {
                    shown[Count] = k < ruled;
                    beats[Count] = map.Beat(first + k) - shift;
                    kinds[Count] = (FightKind)map.Kind(first + k);
                    events[Count] = first + k;
                    Count++;
                }
            }
        }

        // The song's rehearsals and, for the phrases the filled part repeats, the same ones a part later; each with the place
        // in the fight (what the rule reads) of the phrase it teaches.
        private static List<(SongDefinition.Rehearsal rehearsal, int phrase)> Filled(SongDefinition.Rehearsal[] rehearsals,
            int beatsPerBar, int fillFirstBeat, int fillBeats)
        {
            var all = new List<(SongDefinition.Rehearsal rehearsal, int phrase)>();
            int written = rehearsals?.Length ?? 0;
            for (int p = 0; p < written; p++)
            {
                all.Add((rehearsals[p], p));
            }

            for (int p = 0; p < written; p++)
            {
                SongDefinition.Rehearsal r = rehearsals[p];
                int phraseBeat = r.phraseBar * beatsPerBar;
                if (phraseBeat < fillFirstBeat - fillBeats || phraseBeat >= fillFirstBeat)
                {
                    continue;
                }

                r.bar += fillBeats / beatsPerBar;
                r.phraseBar += fillBeats / beatsPerBar;
                if (!all.Exists(other => other.rehearsal.phraseBar == r.phraseBar))
                {
                    all.Add((r, p));
                }
            }

            all.Sort((a, b) => a.rehearsal.bar.CompareTo(b.rehearsal.bar));
            return all;
        }

        /// <summary>Cues in the fight, in order of their beat.</summary>
        public int Count { get; }

        /// <summary>The song beat of a cue.</summary>
        public double Beat(int index) => beats[index];

        public FightKind Kind(int index) => kinds[index];

        /// <summary>True when the opponent's rule shows this cue (D9); the others are warned only right after a transition.</summary>
        public bool Shown(int index) => shown[index];

        /// <summary>
        /// The beat each strike's warning begins on: the first beat of the bar that rehearses its phrase (the whole phrase is
        /// warned or none of it); a strike no bar rehearses is warned by its wind-up (<see cref="FuryPlan.WarningStarts"/>).
        /// </summary>
        public double[] WarningStarts(double windUpBeats)
        {
            double[] starts = FuryPlan.WarningStarts(map, windUpBeats);
            for (int c = 0; c < Count; c++)
            {
                for (int p = 0; p < barFrom.Length; p++)
                {
                    if (beats[c] >= barFrom[p] && beats[c] < barTo[p])
                    {
                        starts[events[c]] = barFrom[p];
                    }
                }
            }

            return starts;
        }

        /// <summary>The chart event a cue shows (the strike that comes a phrase later).</summary>
        public int Event(int index) => events[index];

        /// <summary>True in a bar where the opponent only shows the next phrase: there is nothing to answer.</summary>
        public bool IsRehearsing(double beat)
        {
            for (int i = 0; i < barFrom.Length; i++)
            {
                if (beat >= barFrom[i] && beat < barTo[i])
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// How lit the rehearsing fist is at <paramref name="beat"/> (0 dark, 1 on its cue), for which kind and which cue;
        /// 0 (and cue -1) when no cue is near. Only the cues <paramref name="warned"/> accepts count (null: every one).
        /// </summary>
        public float GlowAt(double beat, out FightKind kind, out int cue, Func<int, bool> warned = null)
        {
            if (beat < lastBeat)
            {
                cursor = 0;
            }

            lastBeat = beat;
            while (cursor < Count && beats[cursor] + FadeBeats <= beat)
            {
                cursor++;
            }

            kind = FightKind.Straight;
            cue = -1;
            float best = 0f;
            for (int i = cursor; i < Count && beats[i] - RiseBeats <= beat; i++)
            {
                double d = beat - beats[i];
                float glow = (float)(d < 0d ? 1d + d / RiseBeats : 1d - d / FadeBeats);
                if (glow > best && (warned == null || warned(i)))
                {
                    best = glow;
                    kind = kinds[i];
                    cue = i;
                }
            }

            return best;
        }
    }
}
