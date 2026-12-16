using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Which opponent of the roster a development build fights when asked by <see cref="Argument"/> (captures). The player's
    /// own progress (which fight of the ladder is next) is the <see cref="PlayerProfile"/>.
    /// </summary>
    public static class OpponentChoice
    {
        public const string Argument = "-bpmOpponent";

        /// <summary>The index of the id after <see cref="Argument"/> among <paramref name="ids"/> (any case), or −1.</summary>
        public static int FromArguments(string[] arguments, string[] ids)
        {
            int at = arguments == null ? -1 : Array.IndexOf(arguments, Argument);
            string asked = at >= 0 && at + 1 < arguments.Length ? arguments[at + 1] : null;
            return asked == null ? -1 : Array.FindIndex(ids, id => string.Equals(id, asked, StringComparison.OrdinalIgnoreCase));
        }
    }
}
