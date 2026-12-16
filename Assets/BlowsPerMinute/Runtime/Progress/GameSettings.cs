using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// What the player chose in the settings (L.8): the music and the effects on or off. The vibration is the kit's own
    /// switch (<c>GameHaptics.Enabled</c>, saved by it) and the calibration is the latency store's: neither is kept twice.
    /// Saved as <c>BPS1|music|sound</c> (0 or 1); anything else read is refused and the defaults (all on) stand.
    /// </summary>
    public sealed class GameSettings
    {
        public const string Version = "BPS1";
        public const string Key = "bpm.settings";
        public const int MaxTextLength = 32;

        public bool Music { get; set; } = true;

        public bool Sound { get; set; } = true;

        public string Write()
        {
            return string.Join("|", Version, Music ? "1" : "0", Sound ? "1" : "0");
        }

        /// <summary>The settings a text holds, or null when it is not exactly what <see cref="Write"/> makes.</summary>
        public static GameSettings TryRead(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return null;
            }

            string[] fields = text.Split('|');
            if (fields.Length != 3 || fields[0] != Version || !TryFlag(fields[1], out bool music) || !TryFlag(fields[2], out bool sound))
            {
                return null;
            }

            return new GameSettings { Music = music, Sound = sound };
        }

        private static bool TryFlag(string field, out bool on)
        {
            on = field == "1";
            return field == "0" || field == "1";
        }

        public static GameSettings Load()
        {
            GameSettings read = TryRead(PlayerPrefs.GetString(Key, string.Empty));
            return read ?? new GameSettings();
        }

        public void Save()
        {
            PlayerPrefs.SetString(Key, Write());
            PlayerPrefs.Save();
        }
    }
}
