using System;
using System.IO;
using JungleDegree.BlowsPerMinute.Editor;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The ladder, the coins, the shop and the save (L.6, T43).</summary>
    public sealed class ProgressTests
    {
        // Texts a game already wrote: the code must read them for ever (the compatibility test). Never edit these.
        private const string NewGameV1 = "BPM1\nL1|0|1||\n0|1|1|0|0";
        private const string PlayedV1 = "BPM1\nL1|638000000000000000|4|70:3;55:2;40:1|\n135|3|5|1|2";

        private static FightTuning Tuning(int life = 20) => new FightTuning(1, life, 4, 1, 1, 3, 4, 3, 4);

        private static FightScore Knockout()
        {
            var score = new FightScore(Tuning(life: 3));
            score.Defend(FightKind.Straight, true);
            score.Counter(false);
            return score;
        }

        private static FightScore Defeat()
        {
            var score = new FightScore(Tuning());
            for (int i = 0; i < FightScore.HeroHalfHearts; i++)
            {
                score.Take();
            }

            return score;
        }

        // ---- the ladder ------------------------------------------------------------------------------------------------
        [Test]
        public void TheLadderIsEighteenFightsOfSixFighters()
        {
            Assert.IsNull(Ladder.Validate());
            Assert.AreEqual(18, Ladder.Count);
            Assert.AreEqual(Opponents.All.Length, Ladder.FighterCount, "one rung per fighter of the roster, in its order");
            Assert.AreEqual(0, Ladder.FirstRungOf(0));
            Assert.AreEqual(10, Ladder.FirstRungOf(5), "the boss comes after the five henchmen's first two fights");
            Assert.AreEqual(100, Ladder.At(0).LifePercent, "the first fight is the fight as tuned and checked");
        }

        [Test]
        public void EveryRungOfEveryFighterMakesAFight()
        {
            for (int rung = 0; rung < Ladder.Count; rung++)
            {
                LadderRung fight = Ladder.At(rung);
                var definition = AssetDatabase.LoadAssetAtPath<OpponentDefinition>(Opponents.All[fight.Fighter].AssetPath);
                Assert.IsNotNull(definition, Opponents.All[fight.Fighter].Id);
                FightTuning tuning = definition.Tuning.WithLifePercent(fight.LifePercent);
                Assert.IsNull(tuning.Validate(), "rung " + rung);
                Assert.GreaterOrEqual(tuning.Life, definition.Tuning.Life);
            }
        }

        [Test]
        public void TheNextFightWrapsWithinTheOpenOnes()
        {
            Assert.AreEqual(1, Ladder.NextUnlocked(0, 5));
            Assert.AreEqual(0, Ladder.NextUnlocked(4, 5));
            Assert.AreEqual(0, Ladder.NextUnlocked(0, 1));
            Assert.AreEqual(0, Ladder.NextUnlocked(17, 18));
            Assert.AreEqual(0, Ladder.NextUnlocked(99, 0));
        }

        // ---- coins and the shop ----------------------------------------------------------------------------------------
        [Test]
        public void ARewardGrowsWithStarsPrecisionAndTierAndADefeatStillPays()
        {
            int decision = FightReward.Of(FightEnd.Decision, 1, 0, 40, 1).Coins;
            int better = FightReward.Of(FightEnd.Decision, 2, 20, 40, 1).Coins;
            int knockout = FightReward.Of(FightEnd.KnockOut, 3, 40, 40, 1).Coins;
            Assert.Less(decision, better);
            Assert.Less(better, knockout);
            Assert.Less(knockout, FightReward.Of(FightEnd.KnockOut, 3, 40, 40, 3).Coins);
            Assert.AreEqual(FightReward.DefeatConsolation, FightReward.Of(FightEnd.Defeat, 0, 5, 40, 3).Coins);
            Assert.Greater(FightReward.DefeatConsolation, 0);
            Assert.AreEqual(knockout * 2, FightReward.Of(FightEnd.KnockOut, 3, 40, 40, 1).Doubled().Coins);
            Assert.AreEqual(FightReward.WinBase + 3 * FightReward.PerStar + FightReward.PrecisionMax, knockout);
        }

        [Test]
        public void TheShelvesAreSound()
        {
            Assert.IsNull(ShopCatalog.Validate());
        }

        [Test]
        public void TheDoublingAddsTheFightsCoinsOnceMoreAndNeverPastThePurse()
        {
            var profile = new PlayerProfile();
            FightPayout paid = profile.Record(0, Knockout(), 10, false);
            int before = profile.Coins;
            Assert.AreEqual(paid.Coins, profile.AddDoubling(paid));
            Assert.AreEqual(before + paid.Coins, profile.Coins);
            while (profile.Coins < PlayerProfile.MaxCoins - paid.Coins / 2)
            {
                profile.AddDoubling(paid);
            }

            int room = PlayerProfile.MaxCoins - profile.Coins;
            Assert.AreEqual(room, profile.AddDoubling(paid), "the purse is capped");
            Assert.AreEqual(PlayerProfile.MaxCoins, profile.Coins);
            Assert.AreEqual(0, profile.AddDoubling(default));
        }

        [Test]
        public void ABuyNeedsTheCoinsAndHappensOnce()
        {
            var profile = new PlayerProfile();
            Assert.AreEqual(BuyResult.NotEnoughCoins, profile.TryBuy(ShopKind.Wrap, 1));
            profile.Record(0, Knockout(), 10, false);
            int coins = profile.Coins;
            Assert.Greater(coins, 0);
            Assert.AreEqual(BuyResult.AlreadyOwned, profile.TryBuy(ShopKind.Hat, 0));
            Assert.AreEqual(BuyResult.UnknownItem, profile.TryBuy(ShopKind.Hat, 99));
            Assert.AreEqual(BuyResult.UnknownItem, profile.TryBuy(ShopKind.Hat, -1));
            Assert.IsFalse(profile.TryWear(ShopKind.Wrap, 1), "not owned yet");

            profile.Record(0, Knockout(), 10, true);
            profile.Record(0, Knockout(), 10, true);
            int before = profile.Coins;
            Assert.AreEqual(BuyResult.Bought, profile.TryBuy(ShopKind.Wrap, 1));
            Assert.AreEqual(before - ShopCatalog.Wraps[1].Price, profile.Coins);
            Assert.AreEqual(BuyResult.AlreadyOwned, profile.TryBuy(ShopKind.Wrap, 1));
            Assert.IsTrue(profile.TryWear(ShopKind.Wrap, 1));
            Assert.AreEqual(1, profile.Worn(ShopKind.Wrap));
        }

        // ---- the profile's fights ---------------------------------------------------------------------------------------
        [Test]
        public void AWinOpensTheNextFightAndADefeatDoesNot()
        {
            var profile = new PlayerProfile();
            Assert.AreEqual(0, profile.FrontierRung);
            FightPayout lost = profile.Record(0, Defeat(), 10, false);
            Assert.IsFalse(lost.Won);
            Assert.AreEqual(FightReward.DefeatConsolation, lost.Coins);
            Assert.AreEqual(0, profile.FrontierRung);

            FightPayout won = profile.Record(0, Knockout(), 10, false);
            Assert.IsTrue(won.Won);
            Assert.IsTrue(won.Opened);
            Assert.AreEqual(3, won.Stars);
            Assert.AreEqual(1, profile.FrontierRung);
            Assert.AreEqual(3, profile.Fights.Stars(0));
            Assert.IsFalse(profile.Record(0, Knockout(), 10, false).Opened, "winning it again opens nothing new");
        }

        [Test]
        public void ALockedFightPaysAndChangesNothing()
        {
            var profile = new PlayerProfile();
            FightPayout payout = profile.Record(5, Knockout(), 10, false);
            Assert.AreEqual(0, payout.Coins);
            Assert.AreEqual(0, profile.Coins);
            Assert.AreEqual(0, profile.Fights.TotalStars);
            Assert.AreEqual(0, profile.Record(-1, Knockout(), 10, false).Coins);
            Assert.AreEqual(0, profile.Record(Ladder.Count, Knockout(), 10, false).Coins);
        }

        [Test]
        public void TheLastFightOpensNothingMore()
        {
            var profile = new PlayerProfile();
            for (int i = 0; i < Ladder.Count; i++)
            {
                Assert.IsTrue(profile.Record(i, Knockout(), 10, false).Won, "rung " + i);
            }

            Assert.AreEqual(Ladder.Count - 1, profile.FrontierRung);
            Assert.IsTrue(profile.Fights.IsAllCompleted);
            Assert.AreEqual(Ladder.Count * 3, profile.Fights.TotalStars);
        }

        [Test]
        public void CoinsStopAtTheCeiling()
        {
            PlayerProfile full = PlayerProfile.TryRead("BPM1\nL1|0|1||\n" + PlayerProfile.MaxCoins + "|1|1|0|0");
            Assert.IsNotNull(full);
            full.Record(0, Knockout(), 10, true);
            Assert.AreEqual(PlayerProfile.MaxCoins, full.Coins);
        }

        // ---- the save ---------------------------------------------------------------------------------------------------
        [Test]
        public void ANewGameWritesTheFixedTextOfVersionOne()
        {
            Assert.AreEqual(NewGameV1, new PlayerProfile().Write(0L));
        }

        [Test]
        public void TextsOfVersionOneStayReadable()
        {
            PlayerProfile fresh = PlayerProfile.TryRead(NewGameV1);
            Assert.IsNotNull(fresh);
            Assert.AreEqual(0, fresh.Coins);
            Assert.AreEqual(1, fresh.Fights.UnlockedCount);

            PlayerProfile played = PlayerProfile.TryRead(PlayedV1);
            Assert.IsNotNull(played);
            Assert.AreEqual(135, played.Coins);
            Assert.AreEqual(4, played.Fights.UnlockedCount);
            Assert.AreEqual(3, played.Fights.Stars(0));
            Assert.AreEqual(2, played.Fights.Stars(1));
            Assert.AreEqual(1, played.Fights.Stars(2));
            Assert.AreEqual(70, played.Fights.BestScore(0));
            Assert.IsTrue(played.Owns(ShopKind.Wrap, 1));
            Assert.IsFalse(played.Owns(ShopKind.Wrap, 2));
            Assert.IsTrue(played.Owns(ShopKind.Hat, 2));
            Assert.AreEqual(1, played.Worn(ShopKind.Wrap));
            Assert.AreEqual(2, played.Worn(ShopKind.Hat));
        }

        [Test]
        public void ASavedGameComesBackAsItWas()
        {
            var profile = new PlayerProfile();
            profile.Record(0, Knockout(), 10, false);
            profile.Record(1, Knockout(), 10, true);
            profile.Record(2, Defeat(), 10, false);
            profile.Record(0, Knockout(), 10, true);
            profile.Record(0, Knockout(), 10, true);
            profile.Record(0, Knockout(), 10, true);
            Assert.AreEqual(BuyResult.Bought, profile.TryBuy(ShopKind.Wrap, 1));
            Assert.IsTrue(profile.TryWear(ShopKind.Wrap, 1));

            string text = profile.Write(123456789L);
            PlayerProfile again = PlayerProfile.TryRead(text);
            Assert.IsNotNull(again);
            Assert.AreEqual(text, again.Write(123456789L));
            Assert.AreEqual(profile.Coins, again.Coins);
            Assert.AreEqual(profile.Fights.TotalStars, again.Fights.TotalStars);
            Assert.AreEqual(profile.FrontierRung, again.FrontierRung);
            Assert.AreEqual(1, again.Worn(ShopKind.Wrap));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("garbage")]
        [TestCase("BPM2\nL1|0|1||\n0|1|1|0|0")]
        [TestCase("BPM1\nL1|0|1||")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|0|0\nextra")]
        [TestCase("BPM1\nL2|0|1||\n0|1|1|0|0")]
        [TestCase("BPM1\nL1|0|0||\n0|1|1|0|0")]
        [TestCase("BPM1\nL1|0|19||\n0|1|1|0|0")]
        [TestCase("BPM1\nL1|0|2|50:9|\n0|1|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\n-5|1|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\n1000000|1|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\nabc|1|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|0|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|0|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|0|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|64|1|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|512|0|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|1|0")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|0|1")]
        [TestCase("BPM1\nL1|0|1||\n0|1|1|99|0")]
        [TestCase("BPM1\nL1|0|1||\n0|-1|1|0|0")]
        public void ADamagedTextIsRefusedWhole(string text)
        {
            Assert.IsNull(PlayerProfile.TryRead(text));
        }

        [Test]
        public void ATooLongTextIsRefused()
        {
            Assert.IsNull(PlayerProfile.TryRead(NewGameV1 + new string('1', PlayerProfile.MaxTextLength)));
        }

        // ---- the economy ------------------------------------------------------------------------------------------------
        [Test]
        public void TheFirstLookComesQuicklyAndTheWholeShopTakesLong()
        {
            foreach (PlayerKind kind in EconomyReport.Kinds)
            {
                var bought = EconomyReport.Run(kind, out _);
                Assert.AreEqual(ShopCatalog.Wraps.Length + ShopCatalog.Hats.Length - 2, bought.Count, kind.Name + " buys everything");
                Assert.LessOrEqual(bought[0].Fights, 4, kind.Name + ": the first look within four fights");
                Assert.GreaterOrEqual(bought[bought.Count - 1].Fights, 30, kind.Name + ": the shop is not emptied in a sitting");
                Assert.LessOrEqual(bought[bought.Count - 1].Fights, 250, kind.Name + ": and not a grind");
                for (int i = 1; i < bought.Count; i++)
                {
                    Assert.GreaterOrEqual(bought[i].Fights, bought[i - 1].Fights);
                }
            }

            double novice = EconomyReport.Run(EconomyReport.Kinds[0], out _)[0].Fights;
            double expert = EconomyReport.Run(EconomyReport.Kinds[2], out _)[0].Fights;
            Assert.LessOrEqual(expert, novice);
        }

        [Test]
        public void EconomyReportIsWritten()
        {
            string report = EconomyReport.Markdown();
            StringAssert.Contains("Lutas até comprar", report);
            Directory.CreateDirectory(@"C:\temp\lutador");
            File.WriteAllText(@"C:\temp\lutador\economia.md", report);
        }
    }
}
