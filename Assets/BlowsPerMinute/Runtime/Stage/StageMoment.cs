using System;
using System.Globalization;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The fixed shots the captures stop on (the same framing from delivery to delivery), each a beat of the first fight
    /// played by the autoplay (or of the warm-up): the guard before the first strike, the opponent's wind-up, the parry on
    /// the hit, the counter on the next beat, the dodge of the first hook, the first strike taken (the autoplay lets it
    /// through), the opponent open as the fury begins, the result screen, the warm-up on the bag and the ring seen wide; since L.4a
    /// also the new strike's card before the first jab, the first hook's wind-up with its card and its arrow, the opponent
    /// with all its damage and the fury's blows; since L.7f the rest of the cycle: the exhaustion, the recovery and the return
    /// to the attack. Live is the game as the player gets it.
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
        Rehearsal,
        RehearsalDodge,
        GuideIntro,
        GuideRules,
        Menu,
        Settings,
        Shop,
        Exhaustion,
        Recovery,
        Return,
    }

    public static class StageMoments
    {
        /// <summary>The launch argument that picks a moment: <c>-bpmMoment guarda|preparo|aparada|...</c>.</summary>
        public const string Argument = "-bpmMoment";

        private static readonly string[] Names =
        {
            "ao-vivo", "guarda", "preparo", "aparada", "contra", "esquiva", "golpe", "letargia", "resultado", "aquecimento", "ringue",
            "cartao", "sinal-esquiva", "dano", "furia", "ensaio", "ensaio-esquiva", "explicacao",
            "regras", "menu", "ajustes", "loja", "exaustao", "recuperacao", "volta",
        };

        // The song beat each moment stops on (RapRebite, with the structure of the first track since L.4b: bar 2, beats 8 to 11, rehearses the first phrase;
        // its first strike, a jab, on beat 12; the first hook, from the left, on beat 22; the
        // warm-up's taps from beat 4). The counter and the hit stop when their words have popped; the hit's strike lands
        // when its window closes (a quarter beat late). The result has no beat: it waits for the end of the fight. The card
        // of the jab shows from beat 6, the hook's from beat 16 (its wind-up from 21). The cycle of the
        // perfect fight (L.7f, measured by the fight's robot): the stamina ends on beat 56, the fury goes from 60 to 76, Rebite
        // is under 35% of its life by beat 64 and knocked out before the fury ends, so the shots after it spare the opponent
        // (the recovery goes from 76 to 80). The rehearsal stops on its first cue (beat 8, the
        // fist lit) (the first cue); the dodge's rehearsal (L.4c) on beat 18, the cue of the hook on 22.
        // The guide's pages (L.4d) are pages, not beats.
        private static readonly double[] Beats =
            { -1d, 5.5d, 11.5d, 12.05d, 13.2d, 22.05d, 12.45d, 60.5d, -1d, 8.05d, 4d, 6.5d, 21.6d, 70.5d, 66.1d, 8d, 18.2d, -1d, -1d, -1d, -1d, -1d, 58d, 78d, 84d };

        /// <summary>The name of a moment (as the captures and the argument call it).</summary>
        public static string NameOf(StageMoment moment) => Names[(int)moment];

        /// <summary>The song beat the moment freezes on (negative: it does not freeze).</summary>
        public static double BeatOf(StageMoment moment) => Beats[(int)moment];

        /// <summary>True for the moments taken in the warm-up rather than the fight.</summary>
        public static bool InWarmUp(StageMoment moment) => moment == StageMoment.WarmUp;

        /// <summary>True for the moments after a fury: the autoplay does not hit in it, or there would be no fight left.</summary>
        public static bool SparesTheOpponent(StageMoment moment) => moment == StageMoment.Recovery || moment == StageMoment.Return;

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

        /// <summary>The launch argument that freezes the fight on any song beat (captures of an opponent's own strikes).</summary>
        public const string FreezeArgument = "-bpmFreeze";

        public const double MaxFreezeBeat = 512d;

        /// <summary>The beat after <see cref="FreezeArgument"/>, or −1 when it is missing or not a beat of a song.</summary>
        public static double FreezeBeatFrom(string[] arguments)
        {
            int at = arguments == null ? -1 : Array.IndexOf(arguments, FreezeArgument);
            return at >= 0 && at + 1 < arguments.Length
                && double.TryParse(arguments[at + 1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double beat)
                && beat <= MaxFreezeBeat ? beat : -1d;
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
