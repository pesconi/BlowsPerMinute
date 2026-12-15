using System;
using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What the strike's sign says during its wind-up (L.4a): tap, or swipe and which way.</summary>
    public enum StrikeSign : byte
    {
        None = 0,
        Tap = 1,
        SwipeLeft = 2,
        SwipeRight = 3,
        SwipeDown = 4,
        SwipeUp = 5,

        /// <summary>The feint: a cross, nothing to answer.</summary>
        Feint = 6,
    }

    /// <summary>
    /// How a strike is read on the screen (L.4a, GDD 3.4 and the risk "unreadable strike"): the sign of each kind, and the
    /// card that presents a new strike once, in the first fight where it comes. The kinds that share an answer share a card
    /// (both hooks are "the hook"). A card shows from <see cref="LeadBeats"/> before the first strike of its group until
    /// <see cref="StayBeats"/> after it; which cards were seen is saved as a small bit mask (<see cref="SeenKey"/>), marked
    /// only by a fight the player played. Pure arithmetic besides the save; nothing allocates per frame.
    /// </summary>
    public static class StrikeCards
    {
        public const int Parry = 0;
        public const int Hook = 1;
        public const int Overhead = 2;
        public const int Low = 3;
        public const int Feint = 4;
        public const int Count = 5;

        public const double LeadBeats = 6d;
        public const double StayBeats = 1d;

        public const string SeenKey = "bpm.cards";
        private const int AllSeen = (1 << Count) - 1;

        public static int GroupOf(FightKind kind)
        {
            return FightKinds.IsParry(kind) ? Parry : FightKinds.IsHook(kind) ? Hook
                : kind == FightKind.Low ? Low : kind == FightKind.Feint ? Feint : Overhead;
        }

        /// <summary>The sign of a kind: tap for the straight, the swipe away from a hook, down for the overhead, up for the low sweep.</summary>
        public static StrikeSign SignOf(FightKind kind)
        {
            if (kind == FightKind.Feint)
            {
                return StrikeSign.Feint;
            }

            if (FightKinds.IsParry(kind))
            {
                return StrikeSign.Tap;
            }

            int side = FightKinds.SwipeSide(kind);
            if (side != 0)
            {
                return side > 0 ? StrikeSign.SwipeRight : StrikeSign.SwipeLeft;
            }

            return kind == FightKind.Low ? StrikeSign.SwipeUp : StrikeSign.SwipeDown;
        }

        /// <summary>Fills <paramref name="firstBeats"/> (one per group) with the beat of each group's first strike; NaN for none.</summary>
        public static void FirstBeats(BeatMap map, double[] firstBeats)
        {
            if (map == null || firstBeats == null || firstBeats.Length != Count)
            {
                throw new ArgumentException("A chart and one slot per group.");
            }

            for (int g = 0; g < Count; g++)
            {
                firstBeats[g] = double.NaN;
            }

            for (int i = 0; i < map.EventCount; i++)
            {
                int group = GroupOf((FightKind)map.Kind(i));
                if (double.IsNaN(firstBeats[group]))
                {
                    firstBeats[group] = map.Beat(i);
                }
            }
        }

        /// <summary>
        /// The card to show at a song beat: the group not seen yet whose window holds the beat (the latest to start when
        /// two do), or −1.
        /// </summary>
        public static int CardAt(double beat, double[] firstBeats, int seenMask)
        {
            int card = -1;
            double start = double.NegativeInfinity;
            for (int g = 0; g < Count; g++)
            {
                double first = firstBeats[g];
                if (double.IsNaN(first) || (seenMask & (1 << g)) != 0)
                {
                    continue;
                }

                double from = first - LeadBeats;
                if (beat >= from && beat < first + StayBeats && from > start)
                {
                    card = g;
                    start = from;
                }
            }

            return card;
        }

        /// <summary>The groups whose card has been fully shown by <paramref name="beat"/>, added to <paramref name="seenMask"/>.</summary>
        public static int SeenBy(double beat, double[] firstBeats, int seenMask)
        {
            for (int g = 0; g < Count; g++)
            {
                if (!double.IsNaN(firstBeats[g]) && beat >= firstBeats[g] + StayBeats)
                {
                    seenMask |= 1 << g;
                }
            }

            return seenMask;
        }

        /// <summary>The saved mask (a damaged value counts as nothing seen).</summary>
        public static int LoadSeen()
        {
            int mask = PlayerPrefs.GetInt(SeenKey, 0);
            return mask >= 0 && mask <= AllSeen ? mask : 0;
        }

        public static void SaveSeen(int mask)
        {
            if (mask < 0 || mask > AllSeen)
            {
                throw new ArgumentOutOfRangeException(nameof(mask));
            }

            PlayerPrefs.SetInt(SeenKey, mask);
            PlayerPrefs.Save();
        }
    }
}
