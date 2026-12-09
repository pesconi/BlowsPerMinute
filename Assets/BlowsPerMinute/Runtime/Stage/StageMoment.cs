using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The fixed shots the captures stop on (the same framing from delivery to delivery), each a beat of the first fight
    /// played by the autoplay (or of the warm-up): the guard before the first strike, the opponent's wind-up, the parry on
    /// the hit, the counter on the next beat, the dodge of the first hook, the first strike taken (the autoplay lets it
    /// through), the lethargy of the pause, the result screen, the warm-up on the bag and the ring seen wide; since L.4a
    /// also the new strike's card before the first jab, the first hook's wind-up with its card and its arrow, the opponent
    /// damaged before the pause and the fury in it. Live is the game as the player gets it.
    /// </summary>
    public enum StageMoment
    {
        Live,
        Guard,
        WindUp,
        Parry,
        Counter,
        Dodge,
        Hit,
        Lethargy,
        Result,
        WarmUp,
        Ring,
        Card,
        SignDodge,
        Damage,
        Fury,
    }

    public static class StageMoments
    {
        /// <summary>The launch argument that picks a moment: <c>-bpmMoment guarda|preparo|aparada|...</c>.</summary>
        public const string Argument = "-bpmMoment";

        private static readonly string[] Names =
        {
            "ao-vivo", "guarda", "preparo", "aparada", "contra", "esquiva", "golpe", "letargia", "resultado", "aquecimento", "ringue",
            "cartao", "sinal-esquiva", "dano", "furia",
        };

        // The song beat each moment stops on (Faixa1_Rebite: the first strike, a jab, on beat 8; the first hook, from the
        // left, on beat 16; the pause on beats 72 to 87; the warm-up's taps from beat 4). The counter and the hit stop when
        // their words have popped; the hit's strike lands when its window closes (a quarter beat late). The result has no
        // beat: it waits for the end of the fight. The card of the jab shows from beat 2, the hook's from beat 10 (its
        // wind-up from 15); the perfect fight has brought Rebite under 35% of its life by beat 70 and the fury beats from 72.
        private static readonly double[] Beats =
            { -1d, 6.5d, 7.5d, 8.05d, 9.2d, 16.05d, 8.45d, 75.5d, -1d, 8.05d, 4d, 4.5d, 15.6d, 70.5d, 78.1d };

        /// <summary>The name of a moment (as the captures and the argument call it).</summary>
        public static string NameOf(StageMoment moment) => Names[(int)moment];

        /// <summary>The song beat the moment freezes on (negative: it does not freeze).</summary>
        public static double BeatOf(StageMoment moment) => Beats[(int)moment];

        /// <summary>True for the moments taken in the warm-up rather than the fight.</summary>
        public static bool InWarmUp(StageMoment moment) => moment == StageMoment.WarmUp;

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

        /// <summary>True when the launch arguments hold <paramref name="flag"/> (a word alone, as <c>-bpmAutoplay</c>).</summary>
        public static bool HasFlag(string[] arguments, string flag)
        {
            for (int i = 0; arguments != null && i < arguments.Length; i++)
            {
                if (string.Equals(arguments[i], flag, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
