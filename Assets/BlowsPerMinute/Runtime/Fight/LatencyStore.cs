using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The player's saved latency (save format decision T13): the kit's latency profile as its own text (format A1, read
    /// back only through <see cref="LatencyProfile.TryRead"/>, which checks it). A missing, damaged or too long value leaves
    /// the factory profile, and with it the warm-up to do (<see cref="WarmUpFlow.NeedsWarmUp"/>). The old "bpm.warmup" flag
    /// of L.3 is no longer read (T24): a calibrated output is what lets the player past the warm-up.
    /// </summary>
    public static class LatencyStore
    {
        public const string ProfileKey = "bpm.latency";

        /// <summary>The saved profile, or a factory one (true when the save was read).</summary>
        public static bool Load(LatencyProfile profile)
        {
            string text = PlayerPrefs.GetString(ProfileKey, string.Empty);
            return text.Length > 0 && text.Length <= LatencyProfile.MaxTextLength && profile.TryRead(text);
        }

        public static void Save(LatencyProfile profile)
        {
            PlayerPrefs.SetString(ProfileKey, profile.Write());
            PlayerPrefs.Save();
        }
    }
}
