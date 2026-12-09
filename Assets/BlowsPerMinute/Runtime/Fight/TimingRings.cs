using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>One timing ring at one instant (D9): over the fist that will strike, closing on the hit.</summary>
    public struct RingState
    {
        /// <summary>The chart event the ring belongs to.</summary>
        public int Event;
        public FightKind Kind;
        /// <summary>0 when the ring appears (<see cref="TimingRings.RingBeats"/> before the hit), 1 on the hit.</summary>
        public float Progress;
        /// <summary>The fist that strikes: 0 the figure's right (straight, overhead, hook from the left), 1 its left.</summary>
        public int Side;
        /// <summary>Rings before this one on the same fist (the next strike of the fist shows fainter).</summary>
        public int Depth;
    }

    /// <summary>
    /// The timing rings of a fight (D9): each strike's ring shows from <see cref="RingBeats"/> before its hit and closes on
    /// the beat; it is gone at the hit. Pure arithmetic on the song beat with a cursor over the chart (a jump back finds its
    /// place again); <see cref="Collect"/> fills a caller's fixed array and allocates nothing.
    /// </summary>
    public sealed class TimingRings
    {
        public const int Capacity = 6;

        private readonly BeatMap map;
        private int cursor;
        private double lastBeat = double.NegativeInfinity;

        public TimingRings(BeatMap map, float ringBeats)
        {
            this.map = map ?? throw new ArgumentNullException(nameof(map));
            if (!(ringBeats >= 1f && ringBeats <= 4f))
            {
                throw new ArgumentOutOfRangeException(nameof(ringBeats));
            }

            RingBeats = ringBeats;
        }

        public float RingBeats { get; }

        /// <summary>The fist a kind strikes with (see <see cref="RingState.Side"/>).</summary>
        public static int SideOf(FightKind kind) => kind == FightKind.FromRight ? 1 : 0;

        /// <summary>Writes the rings showing at <paramref name="beat"/> into <paramref name="into"/> (in order of hit) and returns how many.</summary>
        public int Collect(double beat, RingState[] into)
        {
            if (beat < lastBeat)
            {
                cursor = 0;
            }

            lastBeat = beat;
            while (cursor < map.EventCount && map.Beat(cursor) <= beat)
            {
                cursor++;
            }

            int count = 0;
            int limit = Math.Min(into.Length, Capacity);
            for (int i = cursor; i < map.EventCount && count < limit; i++)
            {
                double hit = map.Beat(i);
                if (hit - RingBeats > beat)
                {
                    break;
                }

                var kind = (FightKind)map.Kind(i);
                int side = SideOf(kind);
                int depth = 0;
                for (int k = 0; k < count; k++)
                {
                    depth += into[k].Side == side ? 1 : 0;
                }

                into[count++] = new RingState
                {
                    Event = i,
                    Kind = kind,
                    Progress = (float)(1d - (hit - beat) / RingBeats),
                    Side = side,
                    Depth = depth,
                };
            }

            return count;
        }
    }
}
