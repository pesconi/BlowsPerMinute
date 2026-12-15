using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The game's meaning of a chart event's kind (the <c>B1</c> chart's kind number, written by Tools/audio): which strike
    /// the opponent throws and so which answer it asks (GDD 2.3 and 3.4). The sides are the player's: a strike from the
    /// left is dodged by swiping right, away from it.
    /// </summary>
    public enum FightKind : byte
    {
        /// <summary>The straight: tap to parry it (and counter on the next beat).</summary>
        Straight = 0,

        /// <summary>From above: swipe down to duck it (opponents after the first).</summary>
        Overhead = 1,

        /// <summary>A hook from the player's left: swipe right.</summary>
        FromLeft = 2,

        /// <summary>A hook from the player's right: swipe left.</summary>
        FromRight = 3,

        /// <summary>A low sweep: swipe up to hop over it (from the third opponent).</summary>
        Low = 4,

        /// <summary>
        /// The feint (the malandro, GDD 3.4): a wind-up that comes undone. There is nothing to answer, and whoever answers is
        /// open to the next strike. The kit's chart wants a gesture for every kind, so the chart gives it the hold, which the
        /// game never asks; the referee judges the feint by it being left alone.
        /// </summary>
        Feint = 5,
    }

    public static class FightKinds
    {
        public const int Count = 6;

        /// <summary>An answer to a feint leaves open the next strike that comes within this many beats of it.</summary>
        public const double OpenBeats = 2d;

        /// <summary>True for the feint: nothing to answer.</summary>
        public static bool IsFeint(FightKind kind) => kind == FightKind.Feint;

        /// <summary>True for the strike that is parried (a tap); every other kind is dodged.</summary>
        public static bool IsParry(FightKind kind) => kind == FightKind.Straight;

        /// <summary>True for the hooks, dodged by a swipe to the side.</summary>
        public static bool IsHook(FightKind kind) => kind == FightKind.FromLeft || kind == FightKind.FromRight;

        /// <summary>
        /// Which way the swipe goes that answers a kind, for the sign on the screen: −1 left, +1 right, 0 for a tap or a
        /// vertical swipe (away from a hook: a hook from the left is dodged by swiping right).
        /// </summary>
        public static int SwipeSide(FightKind kind) => kind == FightKind.FromLeft ? 1 : kind == FightKind.FromRight ? -1 : 0;

        /// <summary>The letter of a kind in the fight's log: R straight, E from the left, D from the right, C overhead, B low.</summary>
        public static char Letter(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return 'E';
                case FightKind.FromRight:
                    return 'D';
                case FightKind.Overhead:
                    return 'C';
                case FightKind.Low:
                    return 'B';
                case FightKind.Feint:
                    return 'F';
                default:
                    return 'R';
            }
        }

        /// <summary>The gesture that answers a kind.</summary>
        public static ChartGesture Gesture(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.Straight:
                    return ChartGesture.Tap;
                case FightKind.Overhead:
                    return ChartGesture.SwipeDown;
                case FightKind.FromLeft:
                    return ChartGesture.SwipeRight;
                case FightKind.FromRight:
                    return ChartGesture.SwipeLeft;
                case FightKind.Low:
                    return ChartGesture.SwipeUp;
                case FightKind.Feint:
                    return ChartGesture.Hold;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        /// <summary>
        /// Which side the hero's head goes to for a kind: −1 left, +1 right, 0 for neither (a parry stays, a duck goes straight
        /// down and a hop straight up). A dodge leaves toward the swipe, away from the strike.
        /// </summary>
        public static int DodgeSide(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return 1;
                case FightKind.FromRight:
                    return -1;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// The kit's chart rules for this game: each kind's gesture and windows (the parry's for the straight, the dodge's for
        /// every other kind), with the gesture thresholds in use. The robots of the kit and the fight's referee both read these.
        /// </summary>
        public static ChartRules Rules(HitWindows parry, HitWindows dodge, GestureSettings gestures)
        {
            var kinds = new ChartKindRule[Count];
            for (int i = 0; i < Count; i++)
            {
                var kind = (FightKind)i;
                kinds[i] = new ChartKindRule(Gesture(kind), IsParry(kind) ? parry : dodge);
            }

            return new ChartRules(kinds, gestures);
        }
    }
}
