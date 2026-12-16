using JungleDegree.BlowsPerMinute.Editor;
using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The turn from one pass of the song to the next (L.7c, T48): no seam in the sound, no reset of the fight or the label.</summary>
    public sealed class PassTurnoverTests
    {
        private static readonly string[] Ids = { "Rebite", "Pistao", "Piao", "Malandro", "Martelo", "Rei" };

        [Test]
        public void TheRoundsOfAPassFollowTheFightPartsAndTheLabelNeverReturnsToRoundOne()
        {
            SongDefinition song = FightCharts.Load(Opponents.Rebite).Song; // count, intro, fight, fight, pause, fight, end
            int[] rounds = FightDirector.RoundParts(song);
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 1, RoundLabel.Pause, 2, 2 }, rounds);
            Assert.AreEqual(3, RoundLabel.RoundsPerPass(rounds));

            int last = 0;
            for (int pass = 0; pass < 3; pass++)
            {
                for (int part = 0; part < rounds.Length; part++)
                {
                    int label = RoundLabel.Of(rounds, part, pass);
                    if (label == FightHud.PausePart)
                    {
                        continue;
                    }

                    Assert.GreaterOrEqual(label, last, "pass " + pass + " part " + part + ": the label only goes up");
                    last = label;
                }
            }

            Assert.AreEqual(1, RoundLabel.Of(rounds, 0, 0), "the first round of the fight");
            Assert.AreEqual(3, RoundLabel.Of(rounds, rounds.Length - 1, 0), "the last bar still belongs to round 3");
            Assert.AreEqual(4, RoundLabel.Of(rounds, 0, 1), "the song starting over goes on to round 4, not back to round 1");
            Assert.AreEqual(FightHud.PausePart, RoundLabel.Of(rounds, 4, 1));
        }

        [Test]
        public void ThePositionFoldsIntoTheNextPassOnlyOnceItIsScheduled()
        {
            Assert.AreEqual(10d, PassFold.Fold(10d, 100d, true), 1e-12);
            Assert.AreEqual(0.5d, PassFold.Fold(100.5d, 100d, true), 1e-12, "past the end, in the next pass");
            Assert.AreEqual(100.5d, PassFold.Fold(100.5d, 100d, false), 1e-12, "no next pass scheduled: left alone");
        }

        [Test]
        public void AnotherPassKeepsTheScoreAndPutsTheStrikesBackToBeDefended()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            SongDefinition song = opponent.Song;
            Assert.IsTrue(song.TryGetPart(SongRole.End, out int end, out _));
            int furyBeats = song.TryGetPart(SongRole.Pause, out int first, out int pauseEnd) ? pauseEnd - first : FightReferee.DefaultFuryBeats;
            var referee = new FightReferee(song.ReadChart(), FightCharts.RulesOf(opponent), opponent.Tuning, furyBeats, end, opponent.AnswerRules);
            BeatMap map = song.ReadChart();
            referee.Update((map.Beat(0) + 1d) * referee.SecondsPerBeat); // the first strike came and went undefended
            int heroLife = referee.Score.HeroLife;
            Assert.Less(heroLife, FightScore.HeroHalfHearts, "the hero took the first strike");
            Assert.IsTrue(referee.Landed(0));

            referee.BeginPass();

            Assert.AreEqual(2, referee.Passes);
            Assert.IsFalse(referee.PassComplete);
            Assert.AreEqual(heroLife, referee.Score.HeroLife, "the life is kept");
            Assert.IsFalse(referee.Landed(0), "the first strike is to be defended again");
        }

        [TestCaseSource(nameof(Ids))]
        public void EverySongsClipIsWholeBarsLongSoTheNextPassFollowsOnTheDownbeat(string id)
        {
            SongDefinition song = FightCharts.Load(Opponents.Named(id)).Song;
            Assert.IsNull(song.Validate());
            double clipSeconds = (double)song.Layers[0].samples / song.Layers[0].frequency;
            double barSeconds = song.BeatsPerBar * 60d / song.BeatsPerMinute;
            double bars = clipSeconds / barSeconds;
            Assert.AreEqual(System.Math.Round(bars), bars, 0.01d, id + ": the clip is " + bars + " bars");
            Assert.AreEqual(song.Bars, (int)System.Math.Round(bars), id + ": the parts cover the clip");
        }
    }
}
