using JungleDegree.StudioCast;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The fight's HUD at play: the hero's hearts (half hearts fill each heart's half), the opponent's life and stamina bars,
    /// the part of the song (ROUND 1, ROUND 2, PAUSA, FINAL), the hero's face in the portrait, the red edge of a strike
    /// taken and the words that pop on a defence, a counter or a fury blow (the kit's floating labels). Since L.4a: the
    /// strike's sign during its wind-up (a badge that says tap or swipe, with an arrow to the side of the dodge), the card
    /// that presents a new strike the first time it comes, and the fury's whole-screen look (the edge pulsing on the beat,
    /// "FÚRIA!", a ring that beats where to tap and the line "toque em toda batida"). Writes only what changed; the popups'
    /// text comes from fixed character buffers and every other text is a constant, so nothing allocates per frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FightHud : MonoBehaviour
    {
        [SerializeField] private Image[] heartFills = System.Array.Empty<Image>();
        [SerializeField] private RectTransform lifeFill;
        [SerializeField] private TMP_Text foeName;
        [SerializeField] private RectTransform staminaFill;
        [SerializeField] private TMP_Text partText;
        [SerializeField] private RawImage face;
        [SerializeField] private Image hurtEdge;
        [SerializeField] private TMP_Text[] popups = System.Array.Empty<TMP_Text>();
        [Header("Strike sign (L.4a)")]
        [SerializeField] private RectTransform sign;
        [SerializeField] private Image signBadge;
        [SerializeField] private Image signTap;
        [SerializeField] private RectTransform signArrow;
        [SerializeField] private TMP_Text signWord;
        [Header("New strike card (L.4a)")]
        [SerializeField] private GameObject card;
        [SerializeField] private TMP_Text cardTitle;
        [SerializeField] private TMP_Text cardLine;
        [SerializeField] private Image cardBadge;
        [SerializeField] private Image cardTap;
        [SerializeField] private RectTransform cardArrow;
        [Header("Fury (L.4a)")]
        [SerializeField] private Image furyEdge;
        [SerializeField] private GameObject furyTitle;
        [SerializeField] private GameObject furyHint;
        [SerializeField] private RectTransform furyRing;
        [Tooltip("Hide these while the warm-up or the result shows (the plates).")]
        [SerializeField] private GameObject[] plates = System.Array.Empty<GameObject>();

        // More than the longest text the HUD shows (a card line).
        private const int PrewarmCharacters = 72;

        private static readonly string[] PartNames = { "ROUND 1", "ROUND 2", "PAUSA", "FINAL", "FIM", "SOQUE!" };

        // The new strike cards, by StrikeCards group: title and two lines (GDD 3.4: each new strike presented once).
        private static readonly string[] CardTitles = { "GOLPE NOVO: DIRETO", "GOLPE NOVO: GANCHO", "GOLPE NOVO: POR CIMA", "GOLPE NOVO: RASTEIRO" };
        private static readonly string[] CardLines =
        {
            "TOQUE quando o soco chegar.\nO contra-ataque sai sozinho.",
            "DESLIZE para o lado da seta\nquando o gancho chegar.",
            "DESLIZE para baixo\nquando o golpe chegar.",
            "DESLIZE para cima\npara pular o golpe baixo.",
        };
        private readonly char[] popupText = new char[24];
        private FloatingLabelPool pool;
        private float lifeWidth;
        private float staminaWidth;
        private int shownHalfHearts = -1;
        private float shownLife = -1f;
        private float shownStamina = -1f;
        private int shownPart = -1;
        private BibopziFace shownFace = (BibopziFace)255;
        private float shownEdge = -1f;
        private StrikeSign shownSign = (StrikeSign)255;
        private Color parryColor = Color.white;
        private Color dodgeColor = Color.white;
        private int shownCard = int.MinValue;
        private bool shownFury = true;
        private Vector2 furyRingSize;
        private bool ready;
        private bool held;

        /// <summary>The part names <see cref="ShowPart"/> takes by index.</summary>
        public static int PartCount => PartNames.Length;

        private void Awake()
        {
            if (heartFills.Length == 0 || lifeFill == null || staminaFill == null || partText == null || face == null
                || hurtEdge == null || !FloatingLabelPool.Complete(popups) || sign == null || signBadge == null || signTap == null
                || signArrow == null || signWord == null || card == null || cardTitle == null || cardLine == null || cardBadge == null
                || cardTap == null || cardArrow == null || furyEdge == null || furyTitle == null || furyHint == null || furyRing == null)
            {
                Debug.LogError("[Fight] HUD: missing pieces", this);
                enabled = false;
                return;
            }

            lifeWidth = lifeFill.sizeDelta.x;
            staminaWidth = staminaFill.sizeDelta.x;
            pool = new FloatingLabelPool(popups, 0.9f, 1.4f);
            furyRingSize = furyRing.sizeDelta;
            Prewarm();
            ready = true;
            ShowSign(StrikeSign.None, 0f);
            ShowCard(-1);
            ShowFury(false, 0f);
            ShowEdge(0f);
        }

        // A text grows its buffers the first time it holds more characters than ever before, and the canvas grows its own the
        // first time a piece is drawn; both allocate. Done here, at load, with every piece on (the Show calls after it hide
        // what is not shown yet), the fight itself allocates nothing (the device run counts every allocating frame).
        private void Prewarm()
        {
            hurtEdge.enabled = true;
            furyEdge.enabled = true;
            furyTitle.SetActive(true);
            furyHint.SetActive(true);
            furyRing.gameObject.SetActive(true);
            card.SetActive(true);
            sign.gameObject.SetActive(true);
            signArrow.gameObject.SetActive(true);
            cardArrow.gameObject.SetActive(true);
            var longest = new string('M', PrewarmCharacters);
            foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
            {
                string kept = text.text;
                text.text = longest;
                text.ForceMeshUpdate(true, true);
                text.text = kept;
                text.ForceMeshUpdate(true, true);
            }

            Canvas.ForceUpdateCanvases();
        }

        /// <summary>L.4c: the colours of the sign and the card, the opponent's own (the one source shared with the rehearsal and the ring).</summary>
        public void UseStrikeColors(OpponentDefinition definition)
        {
            parryColor = definition.ParryColor;
            dodgeColor = definition.DodgeColor;
        }

        public void ShowFoeName(string opponentName)
        {
            if (foeName != null)
            {
                foeName.text = opponentName;
            }
        }

        public void ShowPlates(bool visible)
        {
            for (int i = 0; i < plates.Length; i++)
            {
                if (plates[i] != null && plates[i].activeSelf != visible)
                {
                    plates[i].SetActive(visible);
                }
            }

            if (!visible && ready)
            {
                pool.Clear();
                ShowEdge(0f);
                ShowSign(StrikeSign.None, 0f);
                ShowCard(-1);
                ShowFury(false, 0f);
            }
        }

        /// <summary>The hero's life in half hearts (two per heart).</summary>
        public void ShowHearts(int halfHearts)
        {
            if (!ready || halfHearts == shownHalfHearts)
            {
                return;
            }

            shownHalfHearts = halfHearts;
            for (int i = 0; i < heartFills.Length; i++)
            {
                int left = halfHearts - 2 * i;
                heartFills[i].fillAmount = left >= 2 ? 1f : left == 1 ? 0.5f : 0f;
            }
        }

        public void ShowLife(float fraction)
        {
            if (ready && !Mathf.Approximately(fraction, shownLife))
            {
                shownLife = fraction;
                Fill(lifeFill, lifeWidth, fraction);
            }
        }

        public void ShowStamina(float fraction)
        {
            if (ready && !Mathf.Approximately(fraction, shownStamina))
            {
                shownStamina = fraction;
                Fill(staminaFill, staminaWidth, fraction);
            }
        }

        /// <summary>The part's name: 0 round 1, 1 round 2, 2 pause, 3 final, 4 end, 5 the lethargy's "hit him".</summary>
        public void ShowPart(int part)
        {
            if (!ready || part == shownPart || part < 0 || part >= PartNames.Length)
            {
                return;
            }

            shownPart = part;
            partText.text = PartNames[part];
        }

        public void ShowFace(BibopziFace next)
        {
            if (!ready || next == shownFace)
            {
                return;
            }

            shownFace = next;
            int cell = (int)next;
            float width = 1f / BibopziFaces.Columns;
            float height = 1f / BibopziFaces.Rows;
            int column = cell % BibopziFaces.Columns;
            int row = cell / BibopziFaces.Columns;
            face.uvRect = new Rect(column * width, 1f - (row + 1) * height, width, height);
        }

        /// <summary>The red edge of a strike taken (0..1).</summary>
        public void ShowEdge(float amount)
        {
            amount = Mathf.Clamp01(amount);
            if (!ready || Mathf.Abs(amount - shownEdge) < 0.01f)
            {
                return;
            }

            shownEdge = amount;
            bool visible = amount > 0.01f;
            if (hurtEdge.enabled != visible)
            {
                hurtEdge.enabled = visible;
            }

            hurtEdge.canvasRenderer.SetAlpha(amount);
        }

        /// <summary>
        /// Pops a word, with a number after it when <paramref name="number"/> is positive ("CONTRA! -4"); it replaces the
        /// word still on screen.
        /// </summary>
        public void Pop(string word, int number, Color color)
        {
            if (!ready)
            {
                return;
            }

            int length = 0;
            for (int i = 0; i < word.Length && length < popupText.Length; i++)
            {
                popupText[length++] = word[i];
            }

            if (number > 0 && length + 5 <= popupText.Length)
            {
                popupText[length++] = ' ';
                popupText[length++] = '-';
                int digits = number >= 100 ? 3 : number >= 10 ? 2 : 1;
                for (int d = digits - 1; d >= 0; d--)
                {
                    popupText[length + d] = (char)('0' + number % 10);
                    number /= 10;
                }

                length += digits;
            }

            // One word at a time: the pool sends every label up from the same spot, so a word a beat after another
            // ("PERFEITO!" then "CONTRA! -4", or the fury's every beat) would print over the one still fading.
            pool.Clear();
            pool.Show(popupText, length, color);
        }

        /// <summary>
        /// The strike's sign over the opponent during its wind-up: which answer and, for a swipe, which way;
        /// <paramref name="amount"/> (0..1, from the wind-up's start to the hit) pops it in and swells it toward the hit.
        /// </summary>
        public void ShowSign(StrikeSign next, float amount)
        {
            if (!ready)
            {
                return;
            }

            if (next != shownSign)
            {
                shownSign = next;
                bool visible = next != StrikeSign.None;
                if (sign.gameObject.activeSelf != visible)
                {
                    sign.gameObject.SetActive(visible);
                }

                if (visible)
                {
                    bool tap = next == StrikeSign.Tap;
                    signBadge.color = tap ? parryColor : dodgeColor;
                    signTap.enabled = tap;
                    signArrow.gameObject.SetActive(!tap);
                    signArrow.localEulerAngles = new Vector3(0f, 0f, ArrowAngle(next));
                    signWord.text = tap ? "TOQUE!" : "DESLIZE!";
                }
            }

            if (next != StrikeSign.None)
            {
                float t = Mathf.Clamp01(amount);
                float pop = t < 0.15f ? Mathf.SmoothStep(0.4f, 1.08f, t / 0.15f) : Mathf.Lerp(1f, 1.15f, (t - 0.15f) / 0.85f);
                sign.localScale = new Vector3(pop, pop, 1f);
            }
        }

        /// <summary>The new strike's card (a <see cref="StrikeCards"/> group), or none for a negative value.</summary>
        public void ShowCard(int group)
        {
            if (!ready || group == shownCard)
            {
                return;
            }

            shownCard = group;
            bool visible = group >= 0 && group < CardTitles.Length;
            if (card.activeSelf != visible)
            {
                card.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            cardTitle.text = CardTitles[group];
            cardLine.text = CardLines[group];
            bool tap = group == StrikeCards.Parry;
            cardBadge.color = tap ? parryColor : dodgeColor;
            cardTap.enabled = tap;
            cardArrow.gameObject.SetActive(!tap);
            cardArrow.localEulerAngles = new Vector3(0f, 0f,
                group == StrikeCards.Overhead ? -90f : group == StrikeCards.Low ? 90f : 0f);
        }

        /// <summary>The fury's look: on during the lethargy, the edge and the ring beating with <paramref name="pulse"/>.</summary>
        public void ShowFury(bool on, float pulse)
        {
            if (!ready)
            {
                return;
            }

            if (on != shownFury)
            {
                shownFury = on;
                furyEdge.enabled = on;
                furyTitle.SetActive(on);
                furyHint.SetActive(on);
                furyRing.gameObject.SetActive(on);
            }

            if (on)
            {
                float beat = Mathf.Clamp01(pulse);
                furyEdge.canvasRenderer.SetAlpha(0.45f + 0.55f * beat);
                furyRing.sizeDelta = furyRingSize * (0.8f + 0.35f * beat);
            }
        }

        private static float ArrowAngle(StrikeSign next)
        {
            switch (next)
            {
                case StrikeSign.SwipeLeft:
                    return 180f;
                case StrikeSign.SwipeDown:
                    return -90f;
                case StrikeSign.SwipeUp:
                    return 90f;
                default:
                    return 0f;
            }
        }

        /// <summary>Stops the popups where they are (a frozen capture shot) or lets them go on.</summary>
        public void Hold(bool hold)
        {
            held = hold;
        }

        private void Update()
        {
            if (ready && !held)
            {
                pool.Tick(Time.unscaledDeltaTime);
            }
        }

        private static void Fill(RectTransform fill, float fullWidth, float fraction)
        {
            fraction = Mathf.Clamp01(fraction);
            bool visible = fraction > 0.001f;
            if (fill.gameObject.activeSelf != visible)
            {
                fill.gameObject.SetActive(visible);
            }

            // A pill never narrower than it is tall.
            Vector2 size = fill.sizeDelta;
            size.x = Mathf.Max(size.y, fullWidth * fraction);
            fill.sizeDelta = size;
        }
    }
}
