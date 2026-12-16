using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Keeps the <see cref="PlayerProfile"/> between launches (<see cref="Key"/>, one text). A missing or damaged text is a new
    /// game (the damaged one is kept under <see cref="BackupKey"/> once, never overwritten, so a bug can be looked into).
    /// </summary>
    public static class ProfileStore
    {
        public const string Key = "bpm.save";
        public const string BackupKey = "bpm.save.damaged";

        public static PlayerProfile Load()
        {
            string text = PlayerPrefs.GetString(Key, string.Empty);
            if (text.Length == 0)
            {
                return new PlayerProfile();
            }

            PlayerProfile profile = PlayerProfile.TryRead(text);
            if (profile != null)
            {
                return profile;
            }

            Debug.LogWarning("[Save] the saved profile is damaged: starting a new one");
            if (!PlayerPrefs.HasKey(BackupKey))
            {
                PlayerPrefs.SetString(BackupKey, text.Length > PlayerProfile.MaxTextLength ? text.Substring(0, PlayerProfile.MaxTextLength) : text);
            }

            return new PlayerProfile();
        }

        public static void Save(PlayerProfile profile)
        {
            PlayerPrefs.SetString(Key, profile.Write(DateTime.UtcNow.Ticks));
            PlayerPrefs.Save();
        }
    }
}
