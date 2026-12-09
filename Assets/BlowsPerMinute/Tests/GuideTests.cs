using JungleDegree.StudioKit.Rhythm;
using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>
    /// The guide before a fight (L.4d, T24): no valid calibration sends the player to the bag with no way past it, a
    /// refused round is done again, a calibrated player reaches the rules and the fight; the words are all there.
    /// </summary>
    public sealed class GuideTests
    {
        [Test]
        public void WithoutAValidCalibrationTheBagIsRequired()
        {
            var profile = new LatencyProfile();
            Assert.IsTrue(WarmUpFlow.NeedsWarmUp(profile, AudioOutputKind.Speaker, saveRead: false), "first open");
            Assert.IsTrue(WarmUpFlow.NeedsWarmUp(profile, AudioOutputKind.Speaker, saveRead: true), "a save with no calibration");
            Assert.IsTrue(profile.TrySetCalibrated(AudioOutputKind.Speaker, 90));
            Assert.IsTrue(WarmUpFlow.NeedsWarmUp(profile, AudioOutputKind.Speaker, saveRead: false), "a damaged save");
            Assert.IsTrue(WarmUpFlow.NeedsWarmUp(profile, AudioOutputKind.Wired, saveRead: true), "another output");
            Assert.IsFalse(WarmUpFlow.NeedsWarmUp(profile, AudioOutputKind.Speaker, saveRead: true));

            var flow = new WarmUpFlow();
            flow.Open(needsWarmUp: true);
            Assert.AreEqual(GuideStep.Intro, flow.Step);
            Assert.IsFalse(flow.StartFight(), "no fight from the warm-up's page");
            Assert.IsTrue(flow.StartRound());
            Assert.AreEqual(GuideStep.Bag, flow.Step);
            Assert.IsFalse(flow.StartFight(), "no fight from the bag");
            Assert.IsFalse(flow.OutcomeShown());
        }

        [Test]
        public void ARefusedRoundIsDoneAgainUntilOneIsTaken()
        {
            var flow = new WarmUpFlow();
            flow.Open(needsWarmUp: true);
            flow.StartRound();
            flow.RoundFinished(CalibrationState.RetryOffered, CalibrationVerdict.TooSpread);
            Assert.AreEqual(GuideStep.Refused, flow.Step);
            Assert.AreEqual(CalibrationVerdict.TooSpread, flow.Refusal);
            Assert.IsFalse(flow.StartFight(), "no fight after a refusal");

            // The kit gives up after two rounds (factory value): the guide does not, the bag comes back.
            Assert.IsTrue(flow.StartRound());
            flow.RoundFinished(CalibrationState.FactoryUsed, CalibrationVerdict.TooFewTouches);
            Assert.AreEqual(GuideStep.Refused, flow.Step);
            Assert.AreEqual(CalibrationVerdict.TooFewTouches, flow.Refusal);
            Assert.IsTrue(flow.StartRound());

            flow.RoundFinished(CalibrationState.Calibrated, CalibrationVerdict.Accepted);
            Assert.AreEqual(GuideStep.Calibrated, flow.Step);
            Assert.AreEqual(CalibrationVerdict.None, flow.Refusal);
            Assert.IsTrue(flow.OutcomeShown());
            Assert.AreEqual(GuideStep.Rules, flow.Step);
            Assert.IsTrue(flow.StartFight());
            Assert.AreEqual(GuideStep.Fight, flow.Step);
        }

        [Test]
        public void ACalibratedPlayerGoesToTheRulesAndCanWarmUpAgain()
        {
            var flow = new WarmUpFlow();
            flow.Open(needsWarmUp: false);
            Assert.AreEqual(GuideStep.Rules, flow.Step);
            Assert.IsFalse(flow.StartRound(), "the bag only through the redo button");
            Assert.IsTrue(flow.Redo());
            Assert.AreEqual(GuideStep.Intro, flow.Step);

            flow.Open(needsWarmUp: false);
            Assert.IsTrue(flow.StartFight());
            Assert.IsTrue(flow.Redo(), "from the result too");
            Assert.AreEqual(GuideStep.Intro, flow.Step);
        }

        [Test]
        public void ATouchFarOffThePlayersBeatIsTold()
        {
            var flow = new WarmUpFlow();
            flow.Open(needsWarmUp: true);
            Assert.AreEqual(0, flow.JudgeTouch(500d), "nothing judged off the bag");
            flow.StartRound();
            Assert.AreEqual(0, flow.JudgeTouch(400d), "the first touches settle");
            Assert.AreEqual(0, flow.JudgeTouch(100d));
            Assert.AreEqual(0, flow.JudgeTouch(110d));
            Assert.AreEqual(0, flow.JudgeTouch(100d + WarmUpFlow.OffBeatMs), "the median is 110");
            Assert.AreEqual(-1, flow.JudgeTouch(-60d), "early");
            Assert.AreEqual(1, flow.JudgeTouch(300d), "late");
            Assert.AreEqual(0, flow.JudgeTouch(double.NaN));
            for (int i = 0; i < 40; i++)
            {
                flow.JudgeTouch(105d); // more touches than a round has beats are judged, not kept
            }
        }

        [Test]
        public void EveryWordOfTheGuideIsThere()
        {
            var words = new GuideWords();
            Assert.IsNull(words.Validate());
            Assert.AreEqual(6, words.RuleLines().Length);
            words.ruleFury = " ";
            Assert.IsNotNull(words.Validate());
            words = new GuideWords { calibrated = "PRONTO!" };
            Assert.IsNotNull(words.Validate(), "the ms has to be shown");
        }
    }
}
