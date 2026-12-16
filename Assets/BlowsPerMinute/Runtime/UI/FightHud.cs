using JungleDegree.StudioCast;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The fight's HUD at play: the hero's hearts (half hearts fill each heart's half), the opponent's life and stamina bars,
    /// the part of the fight (ROUND 1, PREPARE!, SOQUE!, EM GUARDA!), the hero's face in the portrait, the red edge of a strike
    /// taken and the words that pop on a defence, a counter or a fury blow (the kit's floating labels). Since L.4a: the card
    /// that presents a new strike the first time it comes, and the fury's whole-screen look (the edge pulsing on the beat,
    /// "FÚRIA!", a ring that beats where to tap and the line "toque à vontade, na batida vale dobro"), which grows in and
    /// out with the hero's window (L.7f). Writes only what changed; the popups'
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
        [Header("New strike card (L.4a)")]
        [SerializeField] private GameObject card;
        [SerializeField] private TMP_Text cardTitle;
        [SerializeField] private TMP_Text cardLine;
        [SerializeField] private SignalBadge cardBadge;
        [Header("Fury (L.4a)")]
        [SerializeField] private Image furyEdge;
        [SerializeField] private GameObject furyTitle;
        [SerializeField] private GameObject furyHint;
        [SerializeField] private RectTransform furyRing;
        [Tooltip("The pause button (L.7d): drawn here and found by the touch's screen point, as the fight turns the UI input off.")]
        [SerializeField] private RectTransform pauseButton;
        [Tooltip("Hide these while the warm-up or the result shows (the plates).")]
        [SerializeField] private GameObject[] plates = System.Array.Empty<GameObject>();

        // More than the longest text the HUD shows (a card line).
        private const int PrewarmCharacters = 72;

        /// <summary>What <see cref="ShowPart"/> shows for the pause between the rounds.</summary>
        public const int PausePart = 0;

        /// <summary>What <see cref="ShowPart"/> shows while the opponent is lethargic: the cue to hit him.</summary>
        public const int LethargyPart = -1;

        /// <summary>What <see cref="ShowPart"/> shows while the opponent staggers into its exhaustion: the hits are coming.</summary>
        public const int ExhaustionPart = -2;

        /// <summary>What <see cref="ShowPart"/> shows while the opponent gets its breath back: the strikes are coming.</summary>
        public const int RecoveryPart = -3;

        // The names of the first rounds are built once; a longer fight builds a name when its round begins.
        private static readonly string[] RoundNames = BuildRoundNames(24);

        // The new strike cards, by StrikeCards group: title and two lines (GDD 3.4: each new strike presented once).
        private static readonly string[] CardTitles = { "GOLPE NOVO: DIRETO", "GOLPE NOVO: GANCHO", "GOLPE NOVO: POR CIMA", "GOLPE NOVO: RASTEIRO", "FINTA: NÃO RESPONDA" };
        private static readonly string[] CardLines =
        {
            "TOQUE quando o soco chegar.\nO contra-ataque sai sozinho.",
            "DESLIZE para o lado da seta\nquando o gancho chegar.",
            "DESLIZE para baixo\nquando o golpe chegar.",
            "DESLIZE para cima\npara pular o golpe baixo.",
            "O soco que se desfaz é blefe:\nnão faça nada, ou fica aberto.",
        };
        private static readonly StrikeSign[] CardSigns = { StrikeSign.Tap, StrikeSign.SwipeRight, StrikeSign.SwipeDown, StrikeSign.SwipeUp, StrikeSign.Feint };
        private readonly char[] popupText = new char[24];
        private FloatingLabelPool pool;
        private float lifeWidth;
        private float staminaWidth;
        private int shownHalfHearts = -1;
        private float shownLife = -1f;
        private float shownStamina = -1f;
        private int shownPart = int.MinValue;
        private BibopziFace shownFace = (BibopziFace)255;
        private float shownEdge = -1f;
        private int shownCard = int.MinValue;
        private bool shownFury = true;
        private const float FuryTitleSeconds = 0.9f;
        private const float FuryTitleLeaveSeconds = 0.25f;
        private float furyTitleAge;
        private Vector2 furyRingSize;
        private Transform furyTitlePlace;
        private Transform furyHintPlace;
        private bool ready;
        private bool held;

        private void Awake()
        {
            if (heartFills.Length == 0 || lifeFill == null || staminaFill == null || partText == null || face == null
                || hurtEdge == null || !FloatingLabelPool.Complete(popups)
                || card == null || cardTitle == null || cardLine == null || cardBadge == null
                || !cardBadge.IsWired || furyEdge == null || furyTitle == null || furyHint == null || furyRing == null || pauseButton == null)
            {
                Debug.LogError("[Fight] HUD: missing pieces", this);
                enabled = false;
                return;
            }

            lifeWidth = lifeFill.sizeDelta.x;
            staminaWidth = staminaFill.sizeDelta.x;
            pool = new FloatingLabelPool(popups, 0.9f, 1.4f);
            furyRingSize = furyRing.sizeDelta;
            furyTitlePlace = furyTitle.transform;
            furyHintPlace = furyHint.transform;
            Prewarm();
            ready = true;
            ShowCard(-1);
            ShowFury(0f, 0f);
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
            cardBadge.ShowBothShapes();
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

        /// <summary>True when a touch that came down at this screen point (pixels) is on the pause button, which is shown.</summary>
        public bool HitsPause(float x, float y)
        {
            return ready && pauseButton.gameObject.activeInHierarchy
                && RectTransformUtility.RectangleContainsScreenPoint(pauseButton, new Vector2(x, y), null);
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
                ShowCard(-1);
                ShowFury(0f, 0f);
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

        /// <summary>The round's name: n ≥ 1 is "ROUND n" (the count goes on across the song's passes), <see cref="PausePart"/> the pause, the negative parts the phases of the opponent's exhaustion.</summary>
        public void ShowPart(int part)
        {
            if (!ready || part == shownPart)
            {
                return;
            }

            shownPart = part;
            partText.text = part == PausePart ? "PAUSA"
                : part == LethargyPart ? "SOQUE!"
                : part == ExhaustionPart ? "PREPARE!"
                : part == RecoveryPart ? "EM GUARDA!"
                : part > 0 && part < RoundNames.Length ? RoundNames[part]
                : part > 0 ? "ROUND " + part
                : string.Empty;
        }

        private static string[] BuildRoundNames(int count)
        {
            var names = new string[count];
            for (int i = 1; i < count; i++)
            {
                names[i] = "ROUND " + i;
            }

            return names;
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
            cardBadge.Show(CardSigns[group]);
        }

        /// <summary>The fury's look: as present (0..1) as the hero's window is open, the edge and the ring beating with
        /// <paramref name="pulse"/>.</summary>
        public void ShowFury(float amount, float pulse)
        {
            if (!ready)
            {
                return;
            }

            amount = Mathf.Clamp01(amount);
            bool on = amount > 0.01f;
            if (on != shownFury)
            {
                shownFury = on;
                furyTitleAge = 0f;
                furyEdge.enabled = on;
                furyTitle.SetActive(on);
                furyHint.SetActive(on);
                furyRing.gameObject.SetActive(on);
            }

            if (on)
            {
                float beat = Mathf.Clamp01(pulse);
                furyEdge.canvasRenderer.SetAlpha(amount * (0.45f + 0.55f * beat));
                furyRing.sizeDelta = furyRingSize * (0.8f + 0.35f * beat);
                Vector3 grown = Vector3.one * amount;
                if (!held)
                {
                    furyTitleAge += Time.unscaledDeltaTime;
                }

                // The title announces the fury and leaves: it would cover the opponent being punched.
                furyTitlePlace.localScale = grown * (1f - Mathf.SmoothStep(0f, 1f, (furyTitleAge - FuryTitleSeconds) / FuryTitleLeaveSeconds));
                furyHintPlace.localScale = grown;
                furyRing.localScale = grown;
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
