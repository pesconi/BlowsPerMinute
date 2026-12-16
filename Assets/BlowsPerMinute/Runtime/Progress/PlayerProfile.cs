using System;
using System.Globalization;
using JungleDegree.StudioKit.Levels;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What a recorded fight did (for the result screen).</summary>
    public readonly struct FightPayout
    {
        public FightPayout(int coins, int stars, bool won, bool opened, int unlockedRung)
        {
            Coins = coins;
            Stars = stars;
            Won = won;
            Opened = opened;
            UnlockedRung = unlockedRung;
        }

        /// <summary>Coins added to the purse.</summary>
        public int Coins { get; }

        public int Stars { get; }

        public bool Won { get; }

        /// <summary>True when the win opened a fight that was closed.</summary>
        public bool Opened { get; }

        /// <summary>The newest open rung after the fight.</summary>
        public int UnlockedRung { get; }
    }

    public enum BuyResult : byte
    {
        Bought = 0,
        NotEnoughCoins = 1,
        AlreadyOwned = 2,
        UnknownItem = 3,
    }

    /// <summary>
    /// Everything the player keeps (L.6, T43): the ladder's progress (the kit's <see cref="LevelProgress"/>: stars and best
    /// score per fight, the next fight opening with each win), the coins, the owned looks and the ones worn. Pure logic, no
    /// storage: <see cref="ProfileStore"/> keeps the text. The text is the game's own and never changes shape for a save that
    /// exists (the compatibility test reads fixed old texts): <c>BPM1</c>, then the kit's <c>L1</c> ladder line, then
    /// <c>coins|ownedWraps|ownedHats|wornWrap|wornHat</c> (the owned ones as bit masks over the catalogue's lists).
    /// </summary>
    public sealed class PlayerProfile
    {
        public const string Version = "BPM1";
        public const int MaxCoins = 999999;
        public const int MaxTextLength = 4096;
        public const int ScorePerDefence = 10;
        public const int ScorePerPerfect = 5;

        private const char LineSeparator = '\n';
        private const char FieldSeparator = '|';

        private int[] owned = new int[2];
        private int[] worn = new int[2];

        public PlayerProfile()
        {
            Fights = new LevelProgress(Ladder.Count, 3);
            owned[0] = 1;
            owned[1] = 1;
        }

        public LevelProgress Fights { get; }

        public int Coins { get; private set; }

        /// <summary>The newest fight that is open (the frontier).</summary>
        public int FrontierRung => Math.Min(Fights.UnlockedCount, Ladder.Count) - 1;

        public bool Owns(ShopKind kind, int item) => item >= 0 && item < ShopCatalog.Of(kind).Length && (owned[(int)kind] & (1 << item)) != 0;

        public int Worn(ShopKind kind) => worn[(int)kind];

        /// <summary>The score the ladder keeps as a fight's best (defences count more when perfect).</summary>
        public static int ScoreOf(FightScore score) => score.Defences * ScorePerDefence + score.PerfectDefences * ScorePerPerfect;

        /// <summary>
        /// Records a fight of <paramref name="rung"/>: a win keeps its stars and best score and opens the next fight; every
        /// fight pays (<see cref="FightReward"/>), twice when <paramref name="doubled"/> (the rewarded ad, L.7). A rung that is
        /// not open pays nothing and changes nothing.
        /// </summary>
        public FightPayout Record(int rung, FightScore score, int strikes, bool doubled)
        {
            if (rung < 0 || rung >= Ladder.Count || !Fights.IsUnlocked(rung))
            {
                return new FightPayout(0, 0, false, false, FrontierRung);
            }

            int stars = score.Stars(strikes);
            bool won = stars > 0;
            int before = Fights.UnlockedCount;
            if (won)
            {
                Fights.RecordWin(rung, ScoreOf(score), stars);
            }

            FightReward reward = FightReward.Of(score.End, stars, score.PerfectDefences, strikes, Ladder.At(rung).Tier);
            int coins = (doubled ? reward.Doubled() : reward).Coins;
            Coins = Math.Min(MaxCoins, Coins + coins);
            return new FightPayout(coins, stars, won, Fights.UnlockedCount > before, FrontierRung);
        }

        /// <summary>
        /// The rewarded ad's doubling after the payout was already written (L.7): the fight's coins once more, never more
        /// than the purse holds. Returns what was added.
        /// </summary>
        public int AddDoubling(FightPayout paid)
        {
            int added = Math.Max(0, Math.Min(paid.Coins, MaxCoins - Coins));
            Coins += added;
            return added;
        }

        public BuyResult TryBuy(ShopKind kind, int item)
        {
            ShopItem[] items = ShopCatalog.Of(kind);
            if (item < 0 || item >= items.Length)
            {
                return BuyResult.UnknownItem;
            }

            if (Owns(kind, item))
            {
                return BuyResult.AlreadyOwned;
            }

            if (Coins < items[item].Price)
            {
                return BuyResult.NotEnoughCoins;
            }

            Coins -= items[item].Price;
            owned[(int)kind] |= 1 << item;
            return BuyResult.Bought;
        }

        /// <summary>Wears an owned item; false (nothing changes) for one that is not owned.</summary>
        public bool TryWear(ShopKind kind, int item)
        {
            if (!Owns(kind, item))
            {
                return false;
            }

            worn[(int)kind] = item;
            return true;
        }

        /// <summary>The text to keep (see the class's summary).</summary>
        public string Write(long nowUtcTicks)
        {
            var snapshot = new LevelProgressSnapshot(Fights.LevelCount, 0);
            Fights.WriteTo(snapshot);
            snapshot.SavedAtUtcTicks = Math.Max(0L, nowUtcTicks);
            CultureInfo invariant = CultureInfo.InvariantCulture;
            return Version + LineSeparator + LevelProgressCodec.Write(snapshot) + LineSeparator
                + Coins.ToString(invariant) + FieldSeparator + owned[0].ToString(invariant) + FieldSeparator + owned[1].ToString(invariant)
                + FieldSeparator + worn[0].ToString(invariant) + FieldSeparator + worn[1].ToString(invariant);
        }

        /// <summary>
        /// Reads a kept text. Anything wrong (version, ladder, coins out of range, owned bits the catalogue does not have, a
        /// worn item that is not owned, a free item not owned) gives a null: the caller starts a new game; nothing is half-read.
        /// </summary>
        public static PlayerProfile TryRead(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return null;
            }

            string[] lines = text.Split(LineSeparator);
            if (lines.Length != 3 || lines[0] != Version)
            {
                return null;
            }

            var profile = new PlayerProfile();
            var snapshot = new LevelProgressSnapshot(profile.Fights.LevelCount, 0);
            if (!LevelProgressCodec.TryRead(lines[1], snapshot) || !profile.Fights.TryReadFrom(snapshot))
            {
                return null;
            }

            string[] fields = lines[2].Split(FieldSeparator);
            CultureInfo invariant = CultureInfo.InvariantCulture;
            if (fields.Length != 5
                || !int.TryParse(fields[0], NumberStyles.None, invariant, out int coins) || coins > MaxCoins
                || !int.TryParse(fields[1], NumberStyles.None, invariant, out int wraps)
                || !int.TryParse(fields[2], NumberStyles.None, invariant, out int hats)
                || !int.TryParse(fields[3], NumberStyles.None, invariant, out int wornWrap)
                || !int.TryParse(fields[4], NumberStyles.None, invariant, out int wornHat))
            {
                return null;
            }

            profile.Coins = coins;
            profile.owned[0] = wraps;
            profile.owned[1] = hats;
            bool sound = HoldsOnly(wraps, ShopCatalog.Wraps.Length) && HoldsOnly(hats, ShopCatalog.Hats.Length)
                && profile.Owns(ShopKind.Wrap, 0) && profile.Owns(ShopKind.Hat, 0)
                && profile.Owns(ShopKind.Wrap, wornWrap) && profile.Owns(ShopKind.Hat, wornHat);
            if (!sound)
            {
                return null;
            }

            profile.worn[0] = wornWrap;
            profile.worn[1] = wornHat;
            return profile;
        }

        // The mask has no bit outside the first <count> items.
        private static bool HoldsOnly(int mask, int count) => mask >= 0 && (mask >> count) == 0;
    }
}
