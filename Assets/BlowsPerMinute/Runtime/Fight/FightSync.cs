using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// How the picture, the sound and the judge agree (decision T15, pure arithmetic). The kit's <see cref="BeatClock"/> gives
    /// the song position heard at a system time (the output latency of the <see cref="LatencyProfile"/> taken out once); a
    /// touch is judged at the position heard at its touch-down. A frame drawn now reaches the glass
    /// <c>displaySeconds</c> later, so the picture must show the position heard then (<see cref="PictureSeconds"/>), or it
    /// trails the sound by the display's delay. After a fight the player's taps can re-centre the latency
    /// (<see cref="TryRecentre"/>): the warm-up measures tapping along a steady beat, and the first playtest showed taps in
    /// the fight ~60 ms earlier than that, with a spread of only 7–12 ms. No allocation.
    /// </summary>
    public static class FightSync
    {
        /// <summary>Fewer taps than this say nothing about the player's offset.</summary>
        public const int MinRecentreTaps = 5;

        /// <summary>Taps spread wider than this (sample standard deviation) are guessing, not an offset.</summary>
        public const double MaxRecentreSpreadMs = 45d;

        /// <summary>Offsets under this are left to the kit's fine tune (1 ms a step).</summary>
        public const double MinRecentreMs = 15d;

        /// <summary>The most one fight moves the latency.</summary>
        public const int MaxRecentreMs = 80;

        /// <summary>Song seconds a frame drawn at <paramref name="systemNow"/> must show: what is heard when it reaches the glass.</summary>
        public static double PictureSeconds(BeatClock clock, double systemNow, double latencySeconds, double displaySeconds)
        {
            if (clock == null)
            {
                throw new ArgumentNullException(nameof(clock));
            }

            return clock.SongSecondsAt(systemNow + displaySeconds, latencySeconds);
        }

        /// <summary>
        /// The shift (ms, negative = the player is early) that puts the median of a fight's tap errors on the beat, when
        /// they are enough, tight and off by more than the fine tune handles; false otherwise. Sorts the first
        /// <paramref name="count"/> values of <paramref name="errorsSeconds"/> in place.
        /// </summary>
        public static bool TryRecentre(double[] errorsSeconds, int count, out int shiftMs)
        {
            shiftMs = 0;
            if (errorsSeconds == null || count < MinRecentreTaps || count > errorsSeconds.Length)
            {
                return false;
            }

            double spreadMs = LatencyCalibration.Spread(errorsSeconds, count) * 1000d;
            double medianMs = LatencyCalibration.Median(errorsSeconds, count) * 1000d;
            if (spreadMs > MaxRecentreSpreadMs || Math.Abs(medianMs) < MinRecentreMs)
            {
                return false;
            }

            shiftMs = (int)Math.Round(Math.Max(-MaxRecentreMs, Math.Min(MaxRecentreMs, medianMs)), MidpointRounding.AwayFromZero);
            return true;
        }

        /// <summary>
        /// Moves the current output's latency by <paramref name="shiftMs"/> (a player early by 60 ms is judged and shown 60 ms
        /// earlier), as a calibrated value; false when the result leaves the profile's range.
        /// </summary>
        public static bool Recentre(LatencyProfile profile, int shiftMs)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            return shiftMs != 0 && profile.TrySetCalibrated(profile.Current, profile.LatencyMs(profile.Current) + shiftMs);
        }
    }
}
