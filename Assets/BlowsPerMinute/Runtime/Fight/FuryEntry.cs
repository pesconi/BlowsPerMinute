using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Where the opponent's fury may begin (T49, pure logic). The stamina can run out at any moment, in the middle of a
    /// strike's wind-up or of a sequence; the fury then waits for the first beat where nothing is half said: no strike already
    /// warned (its hit within a wind-up of the beat) and no sequence cut in two. So every strike the player was shown is
    /// thrown and answered, and the fury starts on a clean beat.
    /// </summary>
    public static class FuryEntry
    {
        private const double Epsilon = 1e-6d;

        /// <summary>
        /// The first beat from <paramref name="fromBeat"/> on where a fury of <paramref name="furyBeats"/> may begin and still
        /// have at least <see cref="FightReferee.MinFuryBeats"/> beats before <paramref name="endBeat"/>; -1 when there is none
        /// in this pass (the fury waits for the next one).
        /// </summary>
        public static int EarliestStart(BeatMap map, int fromBeat, int endBeat, double windUpBeats)
        {
            for (int start = fromBeat < 0 ? 0 : fromBeat; start <= endBeat - FightReferee.MinFuryBeats; start++)
            {
                if (IsClean(map, start, windUpBeats))
                {
                    return start;
                }
            }

            return -1;
        }

        /// <summary>True when no strike is warned or cut in two by a fury beginning on <paramref name="start"/>.</summary>
        public static bool IsClean(BeatMap map, int start, double windUpBeats)
        {
            for (int i = 0; i < map.EventCount; i++)
            {
                double hit = map.Beat(i);
                if (hit >= start - Epsilon && hit < start + windUpBeats - Epsilon)
                {
                    return false; // its wind-up has begun (or begins this very beat): it is thrown before the fury
                }

                if (hit < start - Epsilon && i + 1 < map.EventCount && map.Beat(i + 1) >= start - Epsilon
                    && StrikeLinks.Between(map.Beat(i + 1) - hit) != StrikeLink.None)
                {
                    return false; // a sequence the fury would cut: it is finished first
                }
            }

            return true;
        }
    }
}
