using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>One fight of the ladder: which fighter of the roster, which of its three fights, and how hard (data, rule 11).</summary>
    public readonly struct LadderRung
    {
        public LadderRung(int fighter, int tier)
        {
            Fighter = fighter;
            Tier = tier;
        }

        /// <summary>Index in the roster (the order of <c>Opponents.All</c>: Rebite, Pistão, Pião, Malandro, Martelo, Rei).</summary>
        public int Fighter { get; }

        /// <summary>1 teaches (the fight as tuned), 2 tightens, 3 is the rematch (GDD 5).</summary>
        public int Tier { get; }

        /// <summary>The opponent's life as a percentage of its definition's: the fight gets longer, never faster or trickier.</summary>
        public int LifePercent => Ladder.LifePercentOfTier(Tier);
    }

    /// <summary>
    /// The ladder of 18 fights (GDD 5, T43): six fighters, three fights each, one after the other; winning a fight opens the
    /// next one. The first fight of each henchman and then the boss's come first; the rematches (tier 3) open after the boss was
    /// first beaten, and the Rei's second and third fights close the ladder. A fight is a fighter and a tier; the tier is the
    /// only thing that changes (its life), so every chart and window the robots checked stays as it was.
    /// </summary>
    public static class Ladder
    {
        public const int FighterCount = 6;
        public const int MaxTier = 3;

        private static readonly int[] TierLifePercent = { 100, 110, 125 };

        private static readonly LadderRung[] Order =
        {
            new LadderRung(0, 1), new LadderRung(0, 2), // Rebite
            new LadderRung(1, 1), new LadderRung(1, 2), // Pistão
            new LadderRung(2, 1), new LadderRung(2, 2), // Pião
            new LadderRung(3, 1), new LadderRung(3, 2), // Malandro
            new LadderRung(4, 1), new LadderRung(4, 2), // Martelo
            new LadderRung(5, 1),                       // the Rei, first time
            new LadderRung(0, 3), new LadderRung(1, 3), new LadderRung(2, 3), new LadderRung(3, 3), new LadderRung(4, 3), // rematches
            new LadderRung(5, 2), new LadderRung(5, 3), // the Rei again
        };

        public static int Count => Order.Length;

        public static LadderRung At(int rung) => Order[rung];

        public static int LifePercentOfTier(int tier) => TierLifePercent[tier - 1];

        /// <summary>The first rung that fights <paramref name="fighter"/> (tier 1), or −1.</summary>
        public static int FirstRungOf(int fighter)
        {
            for (int i = 0; i < Order.Length; i++)
            {
                if (Order[i].Fighter == fighter)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The rung after <paramref name="rung"/> among the first <paramref name="unlocked"/>, wrapping to the first.</summary>
        public static int NextUnlocked(int rung, int unlocked)
        {
            int open = Math.Max(1, Math.Min(unlocked, Order.Length));
            return (Math.Max(0, Math.Min(rung, open - 1)) + 1) % open;
        }

        /// <summary>The rung one step from <paramref name="rung"/> (<paramref name="direction"/> below zero goes back), over all of them, wrapping.</summary>
        public static int Step(int rung, int direction)
        {
            int at = Math.Max(0, Math.Min(rung, Order.Length - 1));
            return (at + Math.Sign(direction) + Order.Length) % Order.Length;
        }

        /// <summary>True when <paramref name="rung"/> is among the first <paramref name="unlocked"/>: the fights already opened.</summary>
        public static bool IsOpen(int rung, int unlocked) => rung >= 0 && rung < Math.Min(unlocked, Order.Length);

        /// <summary>Null when the table is a ladder of <see cref="FighterCount"/> fighters with each tier once, otherwise what is wrong.</summary>
        public static string Validate()
        {
            var seen = new bool[FighterCount, MaxTier];
            foreach (LadderRung rung in Order)
            {
                if (rung.Fighter < 0 || rung.Fighter >= FighterCount || rung.Tier < 1 || rung.Tier > MaxTier || seen[rung.Fighter, rung.Tier - 1])
                {
                    return "a rung is out of range or repeated";
                }

                seen[rung.Fighter, rung.Tier - 1] = true;
            }

            for (int i = 1; i < TierLifePercent.Length; i++)
            {
                if (TierLifePercent[i] < TierLifePercent[i - 1] || TierLifePercent[0] != 100)
                {
                    return "the tiers' life must start at 100% and never fall";
                }
            }

            return Order.Length == FighterCount * MaxTier ? null : "the ladder must have one rung per fighter and tier";
        }
    }
}
