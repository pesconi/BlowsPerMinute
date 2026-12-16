using System;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.Analytics;
using JungleDegree.StudioKit.Levels;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The ads and the measure of the fight (L.7, GDD 6.2 and 6.3), on the kit's pieces: the rewarded ad to continue after a
    /// defeat (once per fight, only with an ad loaded) and to double the coins of a result, the interstitial between
    /// fights (never while the music plays; its limits are data), the privacy options (UMP) and the minimal metrics (only
    /// with the player's consent). The music is held for the time an ad is on the screen and comes back from the start of
    /// its bar. With no loaded ad nothing is offered. Test builds use only Google's test units (the ad units asset is empty).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AdsFlow : MonoBehaviour
    {
        /// <summary>Where the rewarded ad is offered (the metric's placement).</summary>
        public const string ContinuePlacement = "continue";
        public const string DoublePlacement = "double_coins";

        [SerializeField] private StageBeat beat;
        [SerializeField] private RewardedAdService rewarded;
        [SerializeField] private InterstitialAdService interstitial;
        [Tooltip("The continue after a defeat: once per fight (GDD 6.2); the session's limit is a safety net.")]
        [SerializeField] private RetryOffer continueOffer = new RetryOffer(1, 1, 50);
        [Tooltip("Interstitials between fights: how many fights and seconds before the first and between two (the kit's defaults).")]
        [SerializeField] private InterstitialPacing pacing = new InterstitialPacing();
        [SerializeField] private bool interstitialsOn = true;

        private bool askBusy;
        private double fightStart;

        public bool PrivacyOptionsRequired => MobileAdsGate.PrivacyOptionsRequired;

        /// <summary>A rewarded ad is loaded and the fight still has its continue.</summary>
        public bool ContinueReady => !askBusy && RewardedReady && continueOffer.CanOffer;

        /// <summary>A rewarded ad is loaded: the result may offer to double the coins.</summary>
        public bool DoubleReady => !askBusy && RewardedReady;

        private bool RewardedReady => rewarded != null && rewarded.Status == RewardedAdStatus.Ready;

        private void Awake()
        {
            if (beat == null || rewarded == null || interstitial == null || !continueOffer.IsValid || !pacing.IsValid)
            {
                Debug.LogError("[Ads] the flow is missing its pieces or has invalid limits: no ads", this);
                enabled = false;
                return;
            }

            continueOffer = continueOffer.Fresh();
            PlayerMetrics.Install(Debug.isDebugBuild ? new LogMetricsSink() : new NullMetricsSink());
            MobileAdsGate.ConsentFlowFinished += AllowMeasurementIfConsented;
        }

        // The services start their own clocks in Awake: the interstitial's limits are set after all of them ran.
        private void Start()
        {
            interstitial.Configure(interstitialsOn, pacing);
            PlayerMetrics.SessionStarted(0);
        }

        private void OnDestroy()
        {
            MobileAdsGate.ConsentFlowFinished -= AllowMeasurementIfConsented;
        }

        /// <summary>The player's own fight starts: its continue is back and the measure notes it.</summary>
        public void FightStarted(string fightId, int rung)
        {
            if (!enabled)
            {
                return;
            }

            continueOffer.BeginAttempt();
            fightStart = Time.realtimeSinceStartupAsDouble;
            PlayerMetrics.LevelStarted(fightId, 1, rung + 1);
        }

        /// <summary>The player's own fight ended (its result is shown): counts toward the interstitial's pace and the measure.</summary>
        public void FightEnded(string fightId, int rung, bool won)
        {
            if (!enabled)
            {
                return;
            }

            interstitial.RecordLevel();
            PlayerMetrics.LevelEnded(fightId, 1, rung + 1, won, (int)(Time.realtimeSinceStartupAsDouble - fightStart));
        }

        /// <summary>The offer was put on the screen.</summary>
        public void Offered(string placement)
        {
            if (enabled)
            {
                PlayerMetrics.RewardedAd(placement, PlayerMetrics.Offered);
            }
        }

        /// <summary>
        /// Shows the rewarded ad for <paramref name="placement"/>; the music is held while it is on the screen.
        /// <paramref name="done"/> is called once, with true only when the reward was earned (a continue is then spent).
        /// </summary>
        public void Ask(string placement, Action<bool> done)
        {
            if (!enabled || askBusy || !RewardedReady)
            {
                done?.Invoke(false);
                return;
            }

            bool forContinue = placement == ContinuePlacement;
            if (forContinue && !continueOffer.CanOffer)
            {
                done?.Invoke(false);
                return;
            }

            askBusy = true;
            PlayerMetrics.RewardedAd(placement, PlayerMetrics.Accepted);
            beat.HoldForAd(true);
            rewarded.ShowRewardedAd(result =>
            {
                askBusy = false;
                beat.HoldForAd(false);
                bool earned = result == RewardedAdResult.Earned;
                PlayerMetrics.RewardedAd(placement, earned ? PlayerMetrics.Earned : PlayerMetrics.NotEarned);
                if (earned && forContinue)
                {
                    continueOffer.TryClaim(out _);
                }

                done?.Invoke(earned);
            });
        }

        /// <summary>The interstitial between two fights, when it is due and loaded; <paramref name="done"/> is always called.</summary>
        public void ShowBetweenFights(Action done)
        {
            if (!enabled || askBusy)
            {
                done?.Invoke();
                return;
            }

            interstitial.ShowIfDue(_ => done?.Invoke());
        }

        /// <summary>Opens Google's privacy options form (UMP) where the player's region asks for it.</summary>
        public void ShowPrivacyOptions()
        {
            if (enabled && MobileAdsGate.PrivacyOptionsRequired)
            {
                MobileAdsGate.ShowPrivacyOptionsForm();
            }
        }

        // The game has no consent screen of its own: where the UMP does not ask, nothing is measured.
        private static void AllowMeasurementIfConsented()
        {
            PlayerMetrics.SetCollectionAllowed(MeasurementConsent.FromDevice(false));
        }
    }
}
