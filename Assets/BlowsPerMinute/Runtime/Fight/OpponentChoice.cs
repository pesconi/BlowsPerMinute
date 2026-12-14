using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Which opponent of the roster the player fights: kept between launches, and asked by <see cref="Argument"/> on a
    /// development build (captures). Anything unknown is the first one.
    /// </summary>
    public static class OpponentChoice
    {
        public const string Key = "bpm.opponent";
        public const string Argument = "-bpmOpponent";

        public static int Load(int count) => Clamp(PlayerPrefs.GetInt(Key, 0), count);

        public static void Save(int index)
        {
            PlayerPrefs.SetInt(Key, index);
            PlayerPrefs.Save();
        }

        public static int Clamp(int index, int count) => index >= 0 && index < count ? index : 0;

        public static int Next(int index, int count) => count > 0 ? (Clamp(index, count) + 1) % count : 0;

        /// <summary>The index of the id after <see cref="Argument"/> among <paramref name="ids"/> (any case), or −1.</summary>
        public static int FromArguments(string[] arguments, string[] ids)
        {
            int at = arguments == null ? -1 : Array.IndexOf(arguments, Argument);
            string asked = at >= 0 && at + 1 < arguments.Length ? arguments[at + 1] : null;
            return asked == null ? -1 : Array.FindIndex(ids, id => string.Equals(id, asked, StringComparison.OrdinalIgnoreCase));
        }
    }
}
