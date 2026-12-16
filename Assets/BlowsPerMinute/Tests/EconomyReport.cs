using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>A kind of player for the economy's report: how its fights end, in expectation.</summary>
    public readonly struct PlayerKind
    {
        public PlayerKind(string name, FightEnd win, int stars, double perfectShare, double defeatChance)
        {
            Name = name;
            Win = win;
            Stars = stars;
            PerfectShare = perfectShare;
            DefeatChance = defeatChance;
        }

        public string Name { get; }

        /// <summary>How its won fights end (a knockout or a decision) and the stars that gives.</summary>
        public FightEnd Win { get; }

        public int Stars { get; }

        /// <summary>The share of the strikes it answers perfectly.</summary>
        public double PerfectShare { get; }

        /// <summary>The share of its fights that end in defeat.</summary>
        public double DefeatChance { get; }
    }

    /// <summary>One purchase of the report: the item and the fights played (in expectation) when the purse first covered it.</summary>
    public readonly struct Purchase
    {
        public Purchase(string name, int price, double fights)
        {
            Name = name;
            Price = price;
            Fights = fights;
        }

        public string Name { get; }

        public int Price { get; }

        public double Fights { get; }
    }

    /// <summary>
    /// The economy's report (L.6, T43): how many fights a kind of player plays before each purchase. The player clears the
    /// ladder once, in order (a defeat repeats the fight), then replays the last fight; every time the purse covers the
    /// cheapest item not yet owned, the item is bought. Expected values, no dice: the same report every time.
    /// </summary>
    public static class EconomyReport
    {
        public const int StrikesPerFight = 40;
        public const int MaxFights = 2000;

        public static readonly PlayerKind[] Kinds =
        {
            new PlayerKind("Iniciante (decisão, 1 estrela, 15% perfeitas, 30% de derrotas)", FightEnd.Decision, 1, 0.15, 0.30),
            new PlayerKind("Regular (decisão, 2 estrelas, 40% perfeitas, 10% de derrotas)", FightEnd.Decision, 2, 0.40, 0.10),
            new PlayerKind("Craque (nocaute, 3 estrelas, 80% perfeitas, 0% de derrotas)", FightEnd.KnockOut, 3, 0.80, 0.00),
        };

        /// <summary>Expected coins of one fight of <paramref name="tier"/> for <paramref name="kind"/>.</summary>
        public static double CoinsPerFight(PlayerKind kind, int tier)
        {
            int perfect = (int)Math.Round(kind.PerfectShare * StrikesPerFight);
            double win = FightReward.Of(kind.Win, kind.Stars, perfect, StrikesPerFight, tier).Coins;
            double lose = FightReward.Of(FightEnd.Defeat, 0, 0, StrikesPerFight, tier).Coins;
            return (1d - kind.DefeatChance) * win + kind.DefeatChance * lose;
        }

        public static List<Purchase> Run(PlayerKind kind, out double laddersClearedAt)
        {
            var items = new List<Purchase>();
            foreach (ShopKind shelf in new[] { ShopKind.Wrap, ShopKind.Hat })
            {
                foreach (ShopItem item in ShopCatalog.Of(shelf))
                {
                    if (item.Price > 0)
                    {
                        items.Add(new Purchase((shelf == ShopKind.Wrap ? "Faixa " : "Chapéu ") + item.Name, item.Price, 0d));
                    }
                }
            }

            items.Sort((a, b) => a.Price.CompareTo(b.Price));
            var bought = new List<Purchase>();
            double coins = 0d;
            double progress = 0d;
            int rung = 0;
            laddersClearedAt = -1d;
            for (int fight = 1; fight <= MaxFights && bought.Count < items.Count; fight++)
            {
                coins += CoinsPerFight(kind, Ladder.At(rung).Tier);
                progress += 1d - kind.DefeatChance;
                if (progress >= 1d && rung < Ladder.Count - 1)
                {
                    progress -= 1d;
                    rung++;
                }
                else if (progress >= 1d && laddersClearedAt < 0d)
                {
                    laddersClearedAt = fight;
                    progress = 0d;
                }

                while (bought.Count < items.Count && coins >= items[bought.Count].Price)
                {
                    Purchase next = items[bought.Count];
                    coins -= next.Price;
                    bought.Add(new Purchase(next.Name, next.Price, fight));
                }
            }

            return bought;
        }

        public static string Markdown()
        {
            CultureInfo invariant = CultureInfo.InvariantCulture;
            var text = new StringBuilder();
            text.Append("# Relatório de economia (L.6)\n\n");
            text.Append("Gerado pelo teste `EconomyReportIsWritten` (`Assets/BlowsPerMinute/Tests/EconomyReport.cs`); valores esperados, sem sorteio. ");
            text.Append("O jogador limpa a escada de 18 lutas na ordem (uma derrota repete a luta), depois repete a última luta; ");
            text.Append("compra sempre o item mais barato que ainda não tem, assim que as moedas cobrem. ");
            text.Append("Cada luta tem " + StrikesPerFight + " golpes. Preços: faixas e chapéus em `ShopCatalog`; moedas em `FightReward`.\n\n");
            text.Append("Moedas por luta (esperadas) por nível da luta:\n\n| Jogador | nível 1 | nível 2 | nível 3 |\n|---|---|---|---|\n");
            foreach (PlayerKind kind in Kinds)
            {
                text.Append("| " + kind.Name);
                for (int tier = 1; tier <= Ladder.MaxTier; tier++)
                {
                    text.Append(" | " + CoinsPerFight(kind, tier).ToString("0.0", invariant));
                }

                text.Append(" |\n");
            }

            foreach (PlayerKind kind in Kinds)
            {
                List<Purchase> bought = Run(kind, out double cleared);
                text.Append("\n## " + kind.Name + "\n\n");
                text.Append("Escada limpa na luta " + (cleared < 0d ? "—" : cleared.ToString("0", invariant)) + ".\n\n");
                text.Append("| Compra | Preço | Lutas até comprar |\n|---|---|---|\n");
                foreach (Purchase purchase in bought)
                {
                    text.Append("| " + purchase.Name + " | " + purchase.Price + " | " + purchase.Fights.ToString("0", invariant) + " |\n");
                }
            }

            text.Append("\nTudo à venda custa " + ShopCatalog.TotalPrice + " moedas.\n");
            return text.ToString();
        }
    }
}
