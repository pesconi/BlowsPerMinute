using System;
using JungleDegree.StudioKit.Rhythm;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The guide's pages before a fight (GDD 9.4, L.4d): what the warm-up is for, the words over the bag (what to do, the
    /// touches counted, a warning on a touch far off the beat, why a round was refused and the button to do it again) and
    /// the rules, drawn with the fight's own signs in the opponent's colours. Every word comes from <see cref="GuideWords"/>;
    /// the touch count is written from a number cache, so a tap does not allocate.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GuideScreen : MonoBehaviour
    {
        private const float HintSeconds = 1.2f;

        [SerializeField] private GuideWords words = new GuideWords();

        [Header("Warm-up page")]
        [SerializeField] private GameObject introPage;
        [SerializeField] private TMP_Text introTitle;
        [SerializeField] private TMP_Text introBody;
        [SerializeField] private TMP_Text introTip;
        [SerializeField] private Button startButton;

        [Header("On the bag")]
        [SerializeField] private GameObject bagPage;
        [SerializeField] private TMP_Text instruction;
        [SerializeField] private GameObject countPlate;
        [SerializeField] private TMP_Text counter;
        [SerializeField] private TMP_Text counterLabel;
        [SerializeField] private GameObject hint;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private Button retryButton;

        [Header("Rules page")]
        [SerializeField] private GameObject rulesPage;
        [SerializeField] private TMP_Text rulesTitle;
        [SerializeField] private TMP_Text rulesLead;
        [SerializeField] private TMP_Text[] ruleTexts = Array.Empty<TMP_Text>();
        [Tooltip("The illustrations painted in the colour of a strike to parry.")]
        [SerializeField] private Graphic[] parryPaint = Array.Empty<Graphic>();
        [Tooltip("The illustrations painted in the colour of a strike to dodge.")]
        [SerializeField] private Graphic[] dodgePaint = Array.Empty<Graphic>();
        [SerializeField] private Button fightButton;
        [SerializeField] private Button redoButton;
        [SerializeField] private Button opponentButton;

        private readonly NumberCache numbers = new NumberCache(string.Empty, 64);
        private int shownCount = -1;
        private float hintUntil;
        private bool ready;

        public event Action Started;

        public event Action Retried;

        public event Action FightChosen;

        public event Action RedoChosen;

        public event Action OpponentChange;

        public GuideWords Words => words;

        private void Awake()
        {
            string[] rules = words.RuleLines();
            ready = introPage != null && introTitle != null && introBody != null && introTip != null && startButton != null
                && bagPage != null && instruction != null && countPlate != null && counter != null && counterLabel != null
                && hint != null && hintText != null && retryButton != null && rulesPage != null && rulesTitle != null
                && rulesLead != null && ruleTexts.Length == rules.Length && fightButton != null && redoButton != null && opponentButton != null;
            string problem = ready ? words.Validate() : "missing pieces";
            if (problem != null)
            {
                ready = false;
                Debug.LogError("[Fight] guide screen: " + problem, this);
                enabled = false;
                return;
            }

            introTitle.text = words.introTitle;
            introBody.text = words.introBody;
            introTip.text = words.introTip;
            SetCaption(startButton, words.start);
            counterLabel.text = words.counterLabel;
            SetCaption(retryButton, words.retry);
            rulesTitle.text = words.rulesTitle;
            rulesLead.text = words.rulesLead;
            for (int i = 0; i < rules.Length; i++)
            {
                ruleTexts[i].text = rules[i];
            }

            SetCaption(fightButton, words.fight);
            SetCaption(redoButton, words.redo);
            opponentButton.onClick.AddListener(() => OpponentChange?.Invoke());
            startButton.onClick.AddListener(() => Started?.Invoke());
            retryButton.onClick.AddListener(() => Retried?.Invoke());
            fightButton.onClick.AddListener(() => FightChosen?.Invoke());
            redoButton.onClick.AddListener(() => RedoChosen?.Invoke());
            Hide();
        }

        private void Update()
        {
            if (ready && hint.activeSelf && Time.unscaledTime >= hintUntil)
            {
                hint.SetActive(false);
            }
        }

        /// <summary>Paints the rules' illustrations in the opponent's colours (the same as its signs, rings and rehearsal).</summary>
        public void UseStrikeColors(OpponentDefinition definition)
        {
            for (int i = 0; i < parryPaint.Length; i++)
            {
                parryPaint[i].color = definition.ParryColor;
            }

            for (int i = 0; i < dodgePaint.Length; i++)
            {
                dodgePaint[i].color = definition.DodgeColor;
            }
        }

        public void ShowIntro()
        {
            Open(introPage);
        }

        /// <summary>The bag: what to do and the count from zero.</summary>
        public void ShowBag()
        {
            if (!Open(bagPage))
            {
                return;
            }

            instruction.text = words.bagLine;
            countPlate.SetActive(true);
            retryButton.gameObject.SetActive(false);
            ShowCount(0);
        }

        public void ShowCount(int touches)
        {
            if (ready && touches != shownCount)
            {
                shownCount = touches;
                counter.text = numbers.Get(touches);
            }
        }

        /// <summary>A touch well off the beat: -1 early, +1 late (0 shows nothing).</summary>
        public void WarnOffBeat(int side)
        {
            if (!ready || side == 0)
            {
                return;
            }

            hintText.text = side < 0 ? words.early : words.late;
            hint.SetActive(true);
            hintUntil = Time.unscaledTime + HintSeconds;
        }

        /// <summary>Why the round was refused, and the button that does it again.</summary>
        public void ShowRefused(CalibrationVerdict verdict)
        {
            if (!ready)
            {
                return;
            }

            instruction.text = verdict == CalibrationVerdict.TooSpread ? words.tooSpread
                : verdict == CalibrationVerdict.OutOfRange ? words.outOfRange
                : words.tooFewTouches;
            countPlate.SetActive(false);
            hint.SetActive(false);
            retryButton.gameObject.SetActive(true);
        }

        /// <summary>The taken round (formats its line once: the end of a round, not a frame).</summary>
        public void ShowCalibrated(int latencyMs)
        {
            if (ready)
            {
                instruction.text = string.Format(words.calibrated, latencyMs);
                hint.SetActive(false);
            }
        }

        public void ShowRules()
        {
            Open(rulesPage);
        }

        public void ShowOpponent(string opponentName)
        {
            if (opponentButton != null)
            {
                SetCaption(opponentButton, GuideWords.OpponentCaption(opponentName));
            }
        }

        public void Hide()
        {
            if (ready)
            {
                introPage.SetActive(false);
                bagPage.SetActive(false);
                rulesPage.SetActive(false);
                hint.SetActive(false);
            }
        }

        private bool Open(GameObject page)
        {
            if (!ready)
            {
                return false;
            }

            Hide();
            page.SetActive(true);
            return true;
        }

        private static void SetCaption(Button button, string caption)
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = caption;
            }
        }
    }
}
