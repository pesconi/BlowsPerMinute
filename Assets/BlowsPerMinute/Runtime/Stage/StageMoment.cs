using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The fixed shots of the art sheet, which the captures stop on (the same framing from delivery to delivery): the guard
    /// between beats, the opponent's wind-up, the dodge and the parry on the hit, and the ring seen wide. Live is the
    /// rehearsal playing with the music.
    /// </summary>
    public enum StageMoment
    {
        Live,
        Guard,
        WindUp,
        Dodge,
        Parry,
        Ring,
    }

    public static class StageMoments
    {
        /// <summary>The launch argument that picks a moment: <c>-bpmMoment guarda|preparo|esquiva|aparada|ringue</c>.</summary>
        public const string Argument = "-bpmMoment";

        private static readonly string[] Names = { "ao-vivo", "guarda", "preparo", "esquiva", "aparada", "ringue" };

        /// <summary>The name of a moment (as the captures and the argument call it).</summary>
        public static string NameOf(StageMoment moment) => Names[(int)moment];

        /// <summary>The moment named <paramref name="name"/>; false (and Live) for anything else.</summary>
        public static bool TryParse(string name, out StageMoment moment)
        {
            for (int i = 0; i < Names.Length; i++)
            {
                if (string.Equals(Names[i], name, StringComparison.Ordinal))
                {
                    moment = (StageMoment)i;
                    return true;
                }
            }

            moment = StageMoment.Live;
            return false;
        }

        /// <summary>
        /// The moment asked by the launch arguments: the word after <see cref="Argument"/>, checked against the known names
        /// (an unknown or missing one is Live, and <paramref name="error"/> says why).
        /// </summary>
        public static StageMoment FromArguments(string[] arguments, out string error)
        {
            error = null;
            if (arguments == null)
            {
                return StageMoment.Live;
            }

            for (int i = 0; i < arguments.Length; i++)
            {
                if (!string.Equals(arguments[i], Argument, StringComparison.Ordinal))
                {
                    continue;
                }

                string value = i + 1 < arguments.Length ? arguments[i + 1] : null;
                if (value != null && value.Length <= 16 && TryParse(value, out StageMoment moment))
                {
                    return moment;
                }

                error = $"{Argument} wants one of {string.Join(", ", Names)}";
                return StageMoment.Live;
            }

            return StageMoment.Live;
        }

        /// <summary>
        /// Where in the bar a moment stops (beats; the hit is on the bar's last beat) and in which bar (even = dodge, odd =
        /// parry). The guard is between two beats (the lights at half), the wind-up half way to the hit, the dodge and the
        /// parry just after the hit (the lights full), the ring on a beat.
        /// </summary>
        public static (int bar, float beat) Instant(StageMoment moment, RehearsalTimeline timeline)
        {
            switch (moment)
            {
                case StageMoment.Guard:
                    return (0, 1.5f);
                case StageMoment.WindUp:
                    return (0, timeline.HitBeat - 0.5f * timeline.WindUpBeats);
                case StageMoment.Dodge:
                    return (0, timeline.HitBeat + 0.05f);
                case StageMoment.Parry:
                    return (1, timeline.HitBeat + 0.05f);
                default:
                    return (0, 0f);
            }
        }
    }
}
