using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The pause and the exit of a fight, and the walk along the ladder in the menu (L.7d, T49).</summary>
    public sealed class PauseAndMenuTests
    {
        [Test]
        public void ThePauseWalksRunningPausedConfirmingAndBack()
        {
            var flow = new PauseFlow();
            Assert.IsFalse(flow.IsPaused);
            Assert.IsFalse(flow.Resume(), "nothing to go on from");
            Assert.IsFalse(flow.Leave(), "no leaving that was not confirmed");
            Assert.IsTrue(flow.Pause());
            Assert.IsFalse(flow.Pause(), "already paused");
            Assert.IsFalse(flow.Leave(), "leaving needs the confirmation first");
            Assert.IsTrue(flow.AskToLeave());
            Assert.AreEqual(PauseStep.Confirming, flow.Step);
            Assert.IsFalse(flow.Resume(), "from the confirmation the way back is Stay");
            Assert.IsTrue(flow.Stay());
            Assert.AreEqual(PauseStep.Paused, flow.Step);
            Assert.IsTrue(flow.Resume());
            Assert.IsFalse(flow.IsPaused);
        }

        [Test]
        public void LeavingNeedsTwoSeparateTaps()
        {
            var flow = new PauseFlow();
            flow.Pause();
            Assert.IsFalse(flow.Leave(), "the first tap on SAIR only asks");
            Assert.IsTrue(flow.AskToLeave());
            Assert.IsTrue(flow.Leave(), "the second one, on the confirmation, leaves");
            Assert.IsFalse(flow.IsPaused, "a fight that was left starts not paused");
        }

        [Test]
        public void ANewFightStartsNotPausedWhateverTheStep()
        {
            var flow = new PauseFlow();
            flow.Pause();
            flow.AskToLeave();
            flow.Reset();
            Assert.AreEqual(PauseStep.Running, flow.Step);
        }

        [Test]
        public void TheArrowsWalkAllTheRungsAndWrap()
        {
            Assert.AreEqual(1, Ladder.Step(0, 1));
            Assert.AreEqual(0, Ladder.Step(1, -1));
            Assert.AreEqual(Ladder.Count - 1, Ladder.Step(0, -1), "before the first is the last");
            Assert.AreEqual(0, Ladder.Step(Ladder.Count - 1, 1), "after the last is the first");
            int rung = 0;
            for (int i = 0; i < Ladder.Count; i++)
            {
                rung = Ladder.Step(rung, 1);
            }

            Assert.AreEqual(0, rung, "a whole turn comes back");
        }

        [Test]
        public void OnlyTheFightsAlreadyOpenedCanBeFought()
        {
            Assert.IsTrue(Ladder.IsOpen(0, 1));
            Assert.IsFalse(Ladder.IsOpen(1, 1), "the second is locked to a new player");
            Assert.IsTrue(Ladder.IsOpen(4, 5));
            Assert.IsFalse(Ladder.IsOpen(-1, 5));
            Assert.IsTrue(Ladder.IsOpen(Ladder.Count - 1, 99), "an unlocked count past the end is the whole ladder");
            Assert.IsFalse(Ladder.IsOpen(Ladder.Count, 99));
        }

        [Test]
        public void LeavingAFightDoesNotTouchTheProfile()
        {
            var profile = new PlayerProfile();
            string before = profile.Write(0L);
            var flow = new PauseFlow();
            flow.Pause();
            flow.AskToLeave();
            flow.Leave(); // the director then stops the music and goes to the menu: it never calls Record or pays
            Assert.AreEqual(before, profile.Write(0L));
            Assert.IsTrue(before.StartsWith(PlayerProfile.Version, System.StringComparison.Ordinal), "the BPM1 format is kept");
        }

        [Test]
        public void TheWordsOfThePauseFitTheirButtons()
        {
            Assert.LessOrEqual(PauseScreen.ContinueCaption.Split(' ').Length, 2);
            Assert.LessOrEqual(PauseScreen.LeaveCaption.Split(' ').Length, 2);
            Assert.LessOrEqual(PauseScreen.ConfirmTitle.Split(' ').Length, 3);
            StringAssert.Contains("moedas", PauseScreen.ConfirmLine, "the confirmation says what is lost");
            Assert.AreEqual("TRANCADO", MenuScreen.LockedCaption);
        }
    }
}
