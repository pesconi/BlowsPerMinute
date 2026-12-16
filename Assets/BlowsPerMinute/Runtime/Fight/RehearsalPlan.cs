using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Decision D9: the rehearsal cues of a fight. In each rehearsal bar the opponent shows the phrase that follows, in
    /// its rhythm: a cue per strike it rehearses (how many is the opponent's <see cref="OpponentDefinition.RehearsalRule"/>),
    /// <c>(phraseBar − bar) × beatsPerBar</c> beats before that strike's hit, with its kind (the fist lights and its sound
    /// plays). Built once at the start of a fight into fixed arrays; <see cref="GlowAt"/> walks them with a cursor (a jump
    /// back finds its place again) and allocates nothing.
    /// </summary>
    public sealed class RehearsalPlan
    {
        /// <summary>The fist lights this early before its cue, peaks on it and is dark again this long after.</summary>
        public const double RiseBeats = 0.15d;
        public const double FadeBeats = 0.6d;

        private readonly double[] beats;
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

            return new RehearsalPlan(map, all, song.BeatsPerBar, rule);
        }

        public RehearsalPlan(BeatMap map, SongDefinition.Rehearsal[] rehearsals, int beatsPerBar,
            OpponentDefinition.RehearsalRule rule)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            if (beatsPerBar < 1 || !rule.IsValid)
            {
                throw new ArgumentOutOfRangeException(nameof(beatsPerBar));
            }

            rehearsals = rehearsals ?? Array.Empty<SongDefinition.Rehearsal>();
            beats = new double[map.EventCount];
            kinds = new FightKind[map.EventCount];
            events = new int[map.EventCount];
            barFrom = new double[rehearsals.Length];
            barTo = new double[rehearsals.Length];
            for (int p = 0; p < rehearsals.Length; p++)
            {
                SongDefinition.Rehearsal r = rehearsals[p];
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

                int shown = rule.StrikesFor(p, inPhrase);
                for (int k = 0; k < shown; k++)
                {
                    beats[Count] = map.Beat(first + k) - shift;
                    kinds[Count] = (FightKind)map.Kind(first + k);
                    events[Count] = first + k;
                    Count++;
                }
            }
        }

        /// <summary>Cues in the fight, in order of their beat.</summary>
        public int Count { get; }

        /// <summary>The song beat of a cue.</summary>
        public double Beat(int index) => beats[index];

        public FightKind Kind(int index) => kinds[index];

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
        /// 0 (and cue -1) when no cue is near.
        /// </summary>
        public float GlowAt(double beat, out FightKind kind, out int cue)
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
                if (glow > best)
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
