using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What a fight pays (GDD 6.1, T43): coins only, spent on looks only. All the numbers are data.</summary>
    public readonly struct FightReward
    {
        public const int WinBase = 20;
        public const int PerStar = 8;
        public const int PrecisionMax = 12;
        public const int DefeatConsolation = 6;

        private static readonly int[] TierPercent = { 100, 125, 150 };

        public FightReward(int coins)
        {
            Coins = coins;
        }

        /// <summary>Coins the fight pays.</summary>
        public int Coins { get; }

        /// <summary>
        /// What the fight pays: for a win, a base, a share per star and up to <see cref="PrecisionMax"/> for the share of the
        /// strikes that were perfect defences, all times the tier's percentage; for a defeat a small consolation (never zero,
        /// so a bad night still buys something). Replaying pays the same (the fight is the fun; GDD 6.1).
        /// </summary>
        public static FightReward Of(FightEnd end, int stars, int perfectDefences, int strikes, int tier)
        {
            if (end == FightEnd.Defeat || end == FightEnd.None || stars < 1)
            {
                return new FightReward(DefeatConsolation);
            }

            double perfectShare = strikes > 0 ? Math.Min(1d, Math.Max(0d, (double)perfectDefences / strikes)) : 0d;
            int precision = (int)Math.Round(PrecisionMax * perfectShare);
            int percent = TierPercent[Math.Max(1, Math.Min(tier, TierPercent.Length)) - 1];
            return new FightReward((WinBase + PerStar * Math.Min(stars, 3) + precision) * percent / 100);
        }

        /// <summary>The reward with the rewarded ad's doubling (L.7 hook): twice, never more.</summary>
        public FightReward Doubled() => new FightReward(Coins * 2);
    }
}
