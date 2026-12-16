using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The pause part of a song has no strikes (it was the scripted fury before T46). Since the fury comes from the stamina, a
    /// fury that ends in the pause, or a fight that reaches it, left the opponent standing idle for the whole part (T47). The
    /// game reads the pause as a part like the others: it repeats there the strikes of the stretch before it, shifted by the
    /// pause's length. Pure arithmetic over the chart, made once when the chart is read (not per frame).
    /// </summary>
    public static class PauseFill
    {
        /// <summary>
        /// The chart with the strikes of the <paramref name="length"/> beats before <paramref name="firstBeat"/> repeated from there on;
        /// the same map when the pause already carries strikes or the stretch before it has none.
        /// </summary>
        public static BeatMap Apply(BeatMap map, int firstBeat, int length)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            if (length < 1 || firstBeat < length)
            {
                return map;
            }

            var events = new List<(int tick, int kind, int length)>(map.EventCount * 2);
            int shift = length * map.TicksPerBeat;
            bool carries = false;
            for (int i = 0; i < map.EventCount; i++)
            {
                double beat = map.Beat(i);
                carries |= beat >= firstBeat && beat < firstBeat + length;
                events.Add((map.Tick(i), map.Kind(i), map.Length(i)));
            }

            if (carries)
            {
                return map;
            }

            int originals = events.Count;
            for (int i = 0; i < originals; i++)
            {
                double beat = (double)events[i].tick / map.TicksPerBeat;
                if (beat >= firstBeat - length && beat < firstBeat)
                {
                    events.Add((events[i].tick + shift, events[i].kind, events[i].length));
                }
            }

            if (events.Count == originals)
            {
                return map;
            }

            events.Sort((a, b) => a.tick.CompareTo(b.tick));
            var ticks = new int[events.Count];
            var kinds = new int[events.Count];
            var lengths = new int[events.Count];
            for (int i = 0; i < ticks.Length; i++)
            {
                ticks[i] = events[i].tick;
                kinds[i] = events[i].kind;
                lengths[i] = events[i].length;
            }

            return BeatMap.Create(map.MilliBeatsPerMinute, map.TicksPerBeat, ticks, kinds, lengths);
        }
    }
}
