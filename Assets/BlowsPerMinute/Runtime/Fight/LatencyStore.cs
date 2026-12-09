using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The player's saved settings for the fight (save format decision T13): the kit's latency profile as its own text
    /// (format A1, read back only through <see cref="LatencyProfile.TryRead"/>, which checks it) and whether the warm-up was
    /// done once. A missing, damaged or too long value leaves the factory profile and the warm-up to do.
    /// </summary>
    public static class LatencyStore
    {
        public const string ProfileKey = "bpm.latency";
        public const string WarmUpKey = "bpm.warmup";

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

        public static bool WarmUpDone => PlayerPrefs.GetInt(WarmUpKey, 0) == 1;

        public static void MarkWarmUpDone()
        {
            PlayerPrefs.SetInt(WarmUpKey, 1);
            PlayerPrefs.Save();
        }
    }
}
