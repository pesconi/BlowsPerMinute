using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>Where the guide before a fight stands (L.4d).</summary>
    public enum GuideStep : byte
    {
        /// <summary>The page that says what the warm-up is for.</summary>
        Intro,

        /// <summary>Tapping along the bag: the kit's calibration is listening.</summary>
        Bag,

        /// <summary>The round was refused: the page says why, the player starts it again.</summary>
        Refused,

        /// <summary>The round was taken: the outcome shows for a moment.</summary>
        Calibrated,

        /// <summary>The rules page, with the fight button and the one that does the warm-up again.</summary>
        Rules,

        /// <summary>Fighting (or on the result).</summary>
        Fight,
    }

    /// <summary>
    /// The guide before a fight (L.4d, decision T24), without its screens: the warm-up on the bag is required while the
    /// current output has no valid saved calibration (first open, a damaged save, a new output) and cannot be skipped; a
    /// refused round says why and starts again until one is taken; a calibrated player goes to the rules page, which also
    /// offers the warm-up again. It also tells a touch far off the player's own beat (<see cref="JudgeTouch"/>) so the
    /// screen can warn at once. Pure, no allocation after construction.
    /// </summary>
    public sealed class WarmUpFlow
    {
        /// <summary>A touch further than this from the median of the round's touches so far is off the beat.</summary>
        public const double OffBeatMs = 120d;

        /// <summary>The first touches of a round are finding the beat: they are not judged.</summary>
        public const int SettleTouches = 3;

        private readonly double[] heard = new double[LatencyCalibration.RoundBeats];
        private int heardCount;

        public GuideStep Step { get; private set; } = GuideStep.Fight;

        /// <summary>Why the last round was refused (<see cref="CalibrationVerdict.None"/> when it was not).</summary>
        public CalibrationVerdict Refusal { get; private set; }

        /// <summary>True when the warm-up is required: nothing valid was read from the save, or the output is not calibrated.</summary>
        public static bool NeedsWarmUp(LatencyProfile profile, AudioOutputKind output, bool saveRead)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            return !saveRead || !profile.IsCalibrated(output);
        }

        /// <summary>Opens the guide: on the warm-up's page when it is required, else on the rules.</summary>
        public void Open(bool needsWarmUp)
        {
            Step = needsWarmUp ? GuideStep.Intro : GuideStep.Rules;
            Refusal = CalibrationVerdict.None;
        }

        /// <summary>The player starts a round on the bag, from the intro or after a refusal; false from anywhere else.</summary>
        public bool StartRound()
        {
            if (Step != GuideStep.Intro && Step != GuideStep.Refused)
            {
                return false;
            }

            Step = GuideStep.Bag;
            heardCount = 0;
            return true;
        }

        /// <summary>The kit judged the round: taken goes on to its outcome, anything else is refused (and done again).</summary>
        public void RoundFinished(CalibrationState state, CalibrationVerdict verdict)
        {
            if (Step != GuideStep.Bag)
            {
                throw new InvalidOperationException("No round on the bag.");
            }

            bool taken = state == CalibrationState.Calibrated;
            Step = taken ? GuideStep.Calibrated : GuideStep.Refused;
            Refusal = taken ? CalibrationVerdict.None : verdict;
        }

        /// <summary>The calibrated outcome has been shown: on to the rules.</summary>
        public bool OutcomeShown()
        {
            if (Step != GuideStep.Calibrated)
            {
                return false;
            }

            Step = GuideStep.Rules;
            return true;
        }

        /// <summary>The fight button: only from the rules, never past a required warm-up.</summary>
        public bool StartFight()
        {
            if (Step != GuideStep.Rules)
            {
                return false;
            }

            Step = GuideStep.Fight;
            return true;
        }

        /// <summary>The warm-up again, from the rules or the result.</summary>
        public bool Redo()
        {
            if (Step != GuideStep.Rules && Step != GuideStep.Fight)
            {
                return false;
            }

            Step = GuideStep.Intro;
            return true;
        }

        /// <summary>
        /// A touch taken by the calibration, measured at <paramref name="measuredMs"/>: -1 when it is well before the
        /// player's beat so far, +1 well after, 0 on it (or still settling).
        /// </summary>
        public int JudgeTouch(double measuredMs)
        {
            if (Step != GuideStep.Bag || double.IsNaN(measuredMs) || double.IsInfinity(measuredMs))
            {
                return 0;
            }

            int verdict = 0;
            if (heardCount >= SettleTouches)
            {
                double off = measuredMs - Median();
                verdict = Math.Abs(off) <= OffBeatMs ? 0 : off < 0d ? -1 : 1;
            }

            if (heardCount < heard.Length)
            {
                int at = heardCount++;
                while (at > 0 && heard[at - 1] > measuredMs)
                {
                    heard[at] = heard[at - 1];
                    at--;
                }

                heard[at] = measuredMs;
            }

            return verdict;
        }

        private double Median()
        {
            int middle = heardCount / 2;
            return heardCount % 2 == 1 ? heard[middle] : (heard[middle - 1] + heard[middle]) / 2d;
        }
    }
}
