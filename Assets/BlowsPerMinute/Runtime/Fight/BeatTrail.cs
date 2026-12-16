using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>One note on the trail: which gesture, how far from the target and how it ties to the next note.</summary>
    public struct TrailNote
    {
        public StrikeSign Sign;

        /// <summary>Beats until the note reaches the target: positive ahead, negative once past.</summary>
        public float Offset;

        /// <summary>The tie to the next note of the trail (<see cref="StrikeLink.None"/> when the next one is far or not on it).</summary>
        public StrikeLink LinkNext;
    }

    /// <summary>
    /// The beat trail (D10): the song's strikes lined up toward a fixed target, one beat per fixed distance, so the note
    /// reaches the target on the very beat the strike is judged. Pure arithmetic over a list of beats and signs: the same
    /// class feeds the fight (the chart) and the warm-up (a tap on every beat). Stateless, so a restart or a seek never leaves
    /// it wrong; nothing allocates once it is built.
    /// </summary>
    public sealed class BeatTrail
    {
        /// <summary>How many beats ahead of the target the trail shows.</summary>
        public const double AheadBeats = 4d;

        /// <summary>How long a note stays, fading, after passing the target.</summary>
        public const double AfterBeats = 0.3d;

        /// <summary>
        /// The most notes the trail can show at once: four beats ahead of half-beat pairs, plus those still fading
        /// (the densest chart is a hit every half beat).
        /// </summary>
        public const int Capacity = 12;

        private readonly double[] beats;
        private readonly StrikeSign[] signs;

        public BeatTrail(double[] noteBeats, StrikeSign[] noteSigns)
        {
            if (noteBeats == null || noteSigns == null || noteBeats.Length != noteSigns.Length)
            {
                throw new ArgumentException("One sign per beat.");
            }

            for (int i = 0; i < noteBeats.Length; i++)
            {
                if (noteSigns[i] == StrikeSign.None || double.IsNaN(noteBeats[i]) || (i > 0 && noteBeats[i] < noteBeats[i - 1]))
                {
                    throw new ArgumentException("Beats in order, each with a sign.");
                }
            }

            beats = noteBeats;
            signs = noteSigns;
        }

        public int Count => beats.Length;

        /// <summary>The trail of a chart: each strike with the sign of its kind.</summary>
        public static BeatTrail FromChart(BeatMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            var noteBeats = new double[map.EventCount];
            var noteSigns = new StrikeSign[map.EventCount];
            for (int i = 0; i < noteBeats.Length; i++)
            {
                noteBeats[i] = map.Beat(i);
                noteSigns[i] = StrikeCards.SignOf((FightKind)map.Kind(i));
            }

            return new BeatTrail(noteBeats, noteSigns);
        }

        /// <summary>A tap on each beat from <paramref name="firstBeat"/>, <paramref name="count"/> of them (the warm-up's bag).</summary>
        public static BeatTrail Taps(int firstBeat, int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            var noteBeats = new double[count];
            var noteSigns = new StrikeSign[count];
            for (int i = 0; i < count; i++)
            {
                noteBeats[i] = firstBeat + i;
                noteSigns[i] = StrikeSign.Tap;
            }

            return new BeatTrail(noteBeats, noteSigns);
        }

        /// <summary>
        /// Fills <paramref name="notes"/> with the notes on the trail at <paramref name="songBeat"/>, the nearest to the target
        /// first, and returns how many. The ones past the target are kept for <see cref="AfterBeats"/>. Only the notes from
        /// <paramref name="fromBeat"/> up to (not including) <paramref name="untilBeat"/> are shown: the fury shows the beats of
        /// its own stretch on the trail of the whole song. <paramref name="wanted"/> (when given) says which notes, by their index
        /// in the list, are on the trail at all: the fight leaves out the strikes a fury held back, which are never thrown.
        /// <paramref name="start"/> keeps that many notes already there (another trail's): the blows of the fury come in behind the
        /// last strikes on one trail (T51), never tied to them. The count returned is the whole trail's.
        /// </summary>
        public int Collect(double songBeat, TrailNote[] notes, double fromBeat = double.NegativeInfinity, double untilBeat = double.PositiveInfinity,
            Func<int, bool> wanted = null, int start = 0)
        {
            if (notes == null || notes.Length < Capacity)
            {
                throw new ArgumentException("Room for the capacity.");
            }

            int count = start;
            int previous = -1;
            int i = FirstFrom(Math.Max(songBeat - AfterBeats, fromBeat));
            for (; i < beats.Length && count < Capacity && beats[i] <= songBeat + AheadBeats && beats[i] < untilBeat; i++)
            {
                if (wanted != null && !wanted(i))
                {
                    continue;
                }

                if (previous >= 0)
                {
                    notes[count - 1].LinkNext = StrikeLinks.Between(beats[i] - beats[previous]);
                }

                notes[count].Sign = signs[i];
                notes[count].Offset = (float)(beats[i] - songBeat);
                notes[count].LinkNext = StrikeLink.None;
                previous = i;
                count++;
            }

            return count;
        }

        // The first note at or after the beat (binary search: the list is in order).
        private int FirstFrom(double beat)
        {
            int low = 0;
            int high = beats.Length;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (beats[mid] < beat)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid;
                }
            }

            return low;
        }

        /// <summary>Which of the bar's lights counts the beat now (0 for the first beat of the bar).</summary>
        public static int LightAt(double songBeat, int beatsPerBar)
        {
            if (songBeat < 0d || beatsPerBar <= 0)
            {
                return -1;
            }

            return (int)(Math.Floor(songBeat) % beatsPerBar);
        }
    }
}
