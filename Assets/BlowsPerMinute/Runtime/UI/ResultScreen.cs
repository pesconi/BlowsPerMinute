using System;
using System.Globalization;
using JungleDegree.StudioKit.Rhythm;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The end of a fight: how it ended (knockout, decision, defeat), the stars, the counts, and the player's timing as a
    /// histogram of the timed touches (10 ms bins, early on the left) with the mean error and the spread written under it
    /// (the calibration's acceptance is read here). Two buttons: fight again and warm up again. Written once when shown.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResultScreen : MonoBehaviour
    {
        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text title;
        [SerializeField] private Image[] stars = Array.Empty<Image>();
        [SerializeField] private TMP_Text counts;
        [SerializeField] private RectTransform[] bars = Array.Empty<RectTransform>();
        [SerializeField] private TMP_Text timing;
        [SerializeField] private Button fightButton;
        [SerializeField] private Button warmUpButton;
        [SerializeField] private Button opponentButton;
        [Tooltip("The rewarded ad's continue after a defeat (L.7): shown only when an ad is loaded and the fight still has it.")]
        [SerializeField] private Button continueButton;
        [Tooltip("The rewarded ad's doubling of the coins (L.7): shown only on a win paid to the player, with an ad loaded.")]
        [SerializeField] private Button doubleButton;
        [Tooltip("The privacy options (UMP): shown only where the player's region asks for it.")]
        [SerializeField] private Button privacyButton;
        [SerializeField] private Color starOn = Color.yellow;
        [SerializeField] private Color starOff = Color.gray;
        [Tooltip("The tallest bar (canvas units).")]
        [SerializeField] private float barHeight = 220f;

        private bool ready;
        private string countsText = string.Empty;

        public event Action FightAgain;

        public event Action WarmUpAgain;

        public event Action OpponentChange;

        public event Action ContinueRequested;

        public event Action DoubleRequested;

        public event Action PrivacyRequested;

        public bool IsShowing => page != null && page.activeSelf;

        private void Awake()
        {
            ready = page != null && title != null && stars.Length == 3 && counts != null && bars.Length > 0 && timing != null
                && fightButton != null && warmUpButton != null && opponentButton != null && continueButton != null && doubleButton != null
                && privacyButton != null;
            if (!ready)
            {
                Debug.LogError("[Fight] result screen: missing pieces", this);
                enabled = false;
                return;
            }

            fightButton.onClick.AddListener(() => FightAgain?.Invoke());
            warmUpButton.onClick.AddListener(() => WarmUpAgain?.Invoke());
            opponentButton.onClick.AddListener(() => OpponentChange?.Invoke());
            continueButton.onClick.AddListener(() => ContinueRequested?.Invoke());
            doubleButton.onClick.AddListener(() => DoubleRequested?.Invoke());
            privacyButton.onClick.AddListener(() => PrivacyRequested?.Invoke());
            page.SetActive(false);
        }

        /// <summary>Which of the ad buttons the result offers (the director decides from the ads flow and the fight).</summary>
        public void SetOffers(bool offerContinue, bool offerDouble, bool offerPrivacy)
        {
            if (!ready)
            {
                return;
            }

            continueButton.gameObject.SetActive(offerContinue);
            doubleButton.gameObject.SetActive(offerDouble);
            privacyButton.gameObject.SetActive(offerPrivacy);
        }

        /// <summary>Writes the payout line again (the doubling changed it).</summary>
        public void SetPayout(string payout)
        {
            if (ready)
            {
                counts.text = countsText + (payout.Length == 0 ? string.Empty : "\n" + payout);
            }
        }

        public void ShowOpponent(string opponentName)
        {
            TMP_Text label = opponentButton != null ? opponentButton.GetComponentInChildren<TMP_Text>(true) : null;
            if (label != null)
            {
                label.text = GuideWords.OpponentCaption(opponentName);
            }
        }

        public void Hide()
        {
            if (ready)
            {
                page.SetActive(false);
            }
        }

        /// <summary>Shows the fight's result (allocates its texts once: the end of a fight, not a frame).</summary>
        public void Show(FightReferee referee, int starCount, double latencyMs, string payout)
        {
            if (!ready)
            {
                return;
            }

            FightScore score = referee.Score;
            title.text = score.End == FightEnd.KnockOut ? "NOCAUTE!" : score.End == FightEnd.Decision ? "VITÓRIA POR PONTOS" : "DERROTA";
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].color = i < starCount ? starOn : starOff;
            }

            CultureInfo invariant = CultureInfo.InvariantCulture;
            counts.text = string.Format(invariant, "Defesas {0} ({1} perfeitas)\nGolpes levados {2}\nContra-ataques {3}   Fúria {4}",
                score.Defences, score.PerfectDefences, score.StrikesTaken, score.Counters, score.FuryBlows);
            countsText = counts.text;
            counts.text += payout.Length == 0 ? string.Empty : "\n" + payout;

            ErrorHistogram histogram = referee.Histogram;
            int tallest = 1;
            for (int i = 0; i < histogram.BinCount; i++)
            {
                tallest = Math.Max(tallest, histogram.CountAt(i));
            }

            for (int i = 0; i < bars.Length; i++)
            {
                int count = i < histogram.BinCount ? histogram.CountAt(i) : 0;
                Vector2 size = bars[i].sizeDelta;
                size.y = count == 0 ? 4f : Mathf.Max(10f, barHeight * count / tallest);
                bars[i].sizeDelta = size;
            }

            timing.text = referee.ErrorCount == 0
                ? "Sem toques no tempo para medir"
                : string.Format(invariant, "Erro médio {0:+0;-0;0} ms   Espalhamento {1:0} ms\n{2} toques medidos · latência {3:0} ms",
                    referee.MeanError * 1000d, referee.Spread * 1000d, referee.ErrorCount, latencyMs);
            page.SetActive(true);
        }
    }
}
