using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Where a fury's cycle may stand on the song (T49 and T51, pure arithmetic over the chart). The stamina can run out in the
    /// middle of a phrase: every strike whose warning has begun is thrown and answered first, so the trail is clean when the
    /// opponent gives in; and the fury's end moves a little so the recovery is over just as a phrase's warning begins.
    /// Beats past the end of a pass belong to the next one, a loop further on.
    /// </summary>
    public static class FuryPlan
    {
        /// <summary>
        /// The beat each strike's warning begins on when the song rehearses nothing: its wind-up; the strikes of a sequence
        /// (<see cref="StrikeLinks"/>) share the first one's, so a sequence is never cut.
        /// </summary>
        public static double[] WarningStarts(BeatMap map, double windUpBeats)
        {
            var starts = new double[map.EventCount];
            for (int i = 0; i < starts.Length; i++)
            {
                bool tied = i > 0 && StrikeLinks.Between(map.Beat(i) - map.Beat(i - 1)) != StrikeLink.None;
                starts[i] = tied ? starts[i - 1] : map.Beat(i) - windUpBeats;
            }

            return starts;
        }

        /// <summary>
        /// The first whole beat from <paramref name="now"/> on after every thrown strike whose warning begins by
        /// <paramref name="known"/> (the last warning already given or scheduled), in this pass and in the next.
        /// </summary>
        public static int EarliestStart(BeatMap map, double[] warnedFrom, Func<int, bool> thrown, double now, double known,
            int loopStartBeat, int endBeat)
        {
            int loop = endBeat - loopStartBeat;
            int start = (int)Math.Ceiling(now);
            for (int i = 0; i < warnedFrom.Length; i++)
            {
                int after = (int)Math.Floor(map.Beat(i)) + 1;
                if (warnedFrom[i] <= known && thrown(i))
                {
                    start = Math.Max(start, after);
                }

                if (warnedFrom[i] >= loopStartBeat && warnedFrom[i] + loop <= known)
                {
                    start = Math.Max(start, after + loop);
                }
            }

            return start;
        }

        /// <summary>
        /// The beat a fury of about <paramref name="furyBeats"/> ends on: the nearest one, at most <see cref="SlackBeats"/> away,
        /// that leaves the recovery whole right before a warning; the exact length when there is none.
        /// </summary>
        public static int End(double[] warnedFrom, int furyStart, int furyBeats, int recoveryBeats, int loopStartBeat, int endBeat)
        {
            int target = furyStart + furyBeats;
            int loop = endBeat - loopStartBeat;
            int best = target;
            int bestDistance = int.MaxValue;
            for (int i = 0; i < warnedFrom.Length; i++)
            {
                for (int pass = warnedFrom[i] >= 0d ? 0 : 1; pass < 2; pass++)
                {
                    if (pass == 1 && warnedFrom[i] < loopStartBeat)
                    {
                        continue;
                    }

                    int end = (int)Math.Floor(warnedFrom[i]) + pass * loop - recoveryBeats;
                    int distance = Math.Abs(end - target);
                    if (distance <= SlackBeats(furyBeats) && distance < bestDistance)
                    {
                        best = end;
                        bestDistance = distance;
                    }
                }
            }

            return best;
        }

        /// <summary>How far from its length the data's fury may end, beats.</summary>
        public static int SlackBeats(int furyBeats) => furyBeats / 4;
    }
}
