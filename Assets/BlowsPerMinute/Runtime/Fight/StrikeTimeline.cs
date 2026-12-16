using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>The opponent's body at one instant: which strike it winds up and which it throws, and how far (0..1 each).</summary>
    public readonly struct StrikeMotion
    {
        public StrikeMotion(FightKind windKind, float windUp, FightKind strikeKind, float strike, float puff, int windEvent)
        {
            WindKind = windKind;
            WindUp = windUp;
            StrikeKind = strikeKind;
            Strike = strike;
            Puff = puff;
            WindEvent = windEvent;
        }

        public FightKind WindKind { get; }

        public float WindUp { get; }

        public FightKind StrikeKind { get; }

        public float Strike { get; }

        /// <summary>The steam's puff from the pipes (with the wind-up).</summary>
        public float Puff { get; }

        /// <summary>The chart event being wound up (−1 for none): its first frame is the wind-up's start (the short vibration).</summary>
        public int WindEvent { get; }
    }

    /// <summary>
    /// The opponent's strikes read from the chart (GDD 3.3): each one winds up <see cref="WindUpBeats"/> before its beat
    /// (the eyes light, the arm draws back), snaps out on the beat and comes back to the guard. Two strikes a beat apart
    /// overlap: the next one winds up while the last one returns. Pure arithmetic on the song beat; a cursor walks the
    /// chart forward (a jump back finds its place again), so a frame costs a few events at most and allocates nothing.
    /// </summary>
    public sealed class StrikeTimeline
    {
        /// <summary>Beats around the hit: the snap starts this early, holds this long after, and is gone at the return.</summary>
        public const float SnapBeats = 0.1f;
        public const float HoldBeats = 0.15f;
        public const float ReturnBeats = 0.6f;

        private readonly BeatMap map;
        private readonly Func<int, bool> thrown;
        private int cursor;
        private double lastBeat = double.NegativeInfinity;

        public StrikeTimeline(BeatMap map, float windUpBeats, Func<int, bool> thrown = null)
        {
            this.map = map ?? throw new ArgumentNullException(nameof(map));
            if (!(windUpBeats >= 0.25f && windUpBeats <= 2f))
            {
                throw new ArgumentOutOfRangeException(nameof(windUpBeats));
            }

            WindUpBeats = windUpBeats;
            this.thrown = thrown;
        }

        public float WindUpBeats { get; }

        /// <summary>Wind-up weight of a strike at <paramref name="hit"/> seen at <paramref name="beat"/>: up from its start, gone at the hit.</summary>
        public float WindUpAt(double beat, double hit)
        {
            double start = hit - WindUpBeats;
            return Up(beat, start, start + 0.4d * WindUpBeats) * (1f - Up(beat, hit - SnapBeats, hit));
        }

        /// <summary>Strike weight: snaps out just before the hit, holds a moment and comes back to the guard.</summary>
        public static float StrikeAt(double beat, double hit)
        {
            return Up(beat, hit - SnapBeats, hit) * (1f - Up(beat, hit + HoldBeats, hit + ReturnBeats));
        }

        /// <summary>The steam: out with the wind-up, gone just after the hit.</summary>
        public float PuffAt(double beat, double hit)
        {
            double start = hit - WindUpBeats;
            return Up(beat, start, start + 0.5d * WindUpBeats) * (1f - Up(beat, hit - 0.2d, hit + 0.3d));
        }

        /// <summary>The body at a song beat.</summary>
        public StrikeMotion At(double beat)
        {
            if (beat < lastBeat)
            {
                cursor = 0;
            }

            lastBeat = beat;
            while (cursor < map.EventCount && map.Beat(cursor) + ReturnBeats <= beat)
            {
                cursor++;
            }

            // The first strike not yet back to the guard: it may be striking; the one after may be winding up.
            FightKind strikeKind = FightKind.Straight, windKind = FightKind.Straight;
            float strike = 0f, windUp = 0f, puff = 0f;
            int windEvent = -1;
            for (int i = cursor; i < map.EventCount && map.Beat(i) - WindUpBeats <= beat; i++)
            {
                if (thrown != null && !thrown(i))
                {
                    continue;
                }

                double hit = map.Beat(i);
                float s = StrikeAt(beat, hit);
                if (s > strike)
                {
                    strike = s;
                    strikeKind = (FightKind)map.Kind(i);
                }

                float w = WindUpAt(beat, hit);
                if (w > windUp)
                {
                    windUp = w;
                    windKind = (FightKind)map.Kind(i);
                }

                if (beat >= hit - WindUpBeats && beat < hit && windEvent < 0)
                {
                    windEvent = i;
                }

                puff = Math.Max(puff, PuffAt(beat, hit));
            }

            return new StrikeMotion(windKind, windUp, strikeKind, strike, puff, windEvent);
        }

        private static float Up(double beat, double from, double to)
        {
            double t = to > from ? (beat - from) / (to - from) : (beat >= to ? 1d : 0d);
            t = t < 0d ? 0d : t > 1d ? 1d : t;
            return (float)(t * t * (3d - 2d * t));
        }
    }
}
