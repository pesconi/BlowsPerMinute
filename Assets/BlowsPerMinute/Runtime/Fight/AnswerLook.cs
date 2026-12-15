using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>The player's answers, one colour and one shape each (decision D11); in the order of the new strike cards.</summary>
    public enum Answer : byte
    {
        Parry = 0,
        Side = 1,
        Duck = 2,
        Hop = 3,

        /// <summary>The feint: white, and the only "answer" is to leave it alone.</summary>
        Feint = 4,
    }

    /// <summary>
    /// The one source of how an answer looks (D11), read by every signal of every opponent: the rehearsal,
    /// the sign, the cards and the rules page. The colour says which gesture, the shape says it again for who does not tell
    /// the colours apart: a tap's target circle, or an arrow pointing the swipe. Red and white stay free for the heavy
    /// strike and the feint.
    /// </summary>
    public static class AnswerLook
    {
        public const int Count = 5;

        private static readonly Color[] Colors =
        {
            new Color32(0x2F, 0xCB, 0x5B, 0xFF), // parry: green
            new Color32(0x8A, 0x3F, 0xF0, 0xFF), // side: purple
            new Color32(0x35, 0xC8, 0xFF, 0xFF), // duck: light blue
            new Color32(0xFF, 0x5F, 0xA8, 0xFF), // hop: pink
            new Color32(0xF4, 0xF4, 0xF4, 0xFF), // feint: white
        };

        public static Color ColorOf(Answer answer) => Colors[(int)answer];

        public static Color ColorOf(FightKind kind) => ColorOf(Of(StrikeCards.SignOf(kind)));

        /// <summary>The answer a sign asks (there is none for <see cref="StrikeSign.None"/>).</summary>
        public static Answer Of(StrikeSign sign)
        {
            switch (sign)
            {
                case StrikeSign.Tap:
                    return Answer.Parry;
                case StrikeSign.SwipeLeft:
                case StrikeSign.SwipeRight:
                    return Answer.Side;
                case StrikeSign.SwipeDown:
                    return Answer.Duck;
                case StrikeSign.SwipeUp:
                    return Answer.Hop;
                case StrikeSign.Feint:
                    return Answer.Feint;
                default:
                    throw new ArgumentOutOfRangeException(nameof(sign));
            }
        }

        /// <summary>The turn of an arrow that points right at zero, in degrees (a tap has no arrow: 0).</summary>
        public static float ArrowDegrees(StrikeSign sign)
        {
            switch (sign)
            {
                case StrikeSign.SwipeLeft:
                    return 180f;
                case StrikeSign.SwipeDown:
                    return -90f;
                case StrikeSign.SwipeUp:
                    return 90f;
                default:
                    return 0f;
            }
        }
    }
}
