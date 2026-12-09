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
    /// taken and the words that pop on a defence, a counter or a fury blow (the kit's floating labels). Writes only what
    /// changed; the popups' text comes from fixed character buffers, so nothing allocates per frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FightHud : MonoBehaviour
    {
        [SerializeField] private Image[] heartFills = System.Array.Empty<Image>();
        [SerializeField] private RectTransform lifeFill;
        [SerializeField] private RectTransform staminaFill;
        [SerializeField] private TMP_Text partText;
        [SerializeField] private RawImage face;
        [SerializeField] private Image hurtEdge;
        [SerializeField] private TMP_Text[] popups = System.Array.Empty<TMP_Text>();
        [Tooltip("Hide these while the warm-up or the result shows (the plates).")]
        [SerializeField] private GameObject[] plates = System.Array.Empty<GameObject>();

        private static readonly string[] PartNames = { "ROUND 1", "ROUND 2", "PAUSA", "FINAL", "FIM", "SOQUE!" };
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
        private bool ready;
        private bool held;

        /// <summary>The part names <see cref="ShowPart"/> takes by index.</summary>
        public static int PartCount => PartNames.Length;

        private void Awake()
        {
            if (heartFills.Length == 0 || lifeFill == null || staminaFill == null || partText == null || face == null
                || hurtEdge == null || !FloatingLabelPool.Complete(popups))
            {
                Debug.LogError("[Fight] HUD: missing pieces", this);
                enabled = false;
                return;
            }

            lifeWidth = lifeFill.sizeDelta.x;
            staminaWidth = staminaFill.sizeDelta.x;
            pool = new FloatingLabelPool(popups, 0.9f, 1.4f);
            ready = true;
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

        /// <summary>Pops a word, with a number after it when <paramref name="number"/> is positive ("CONTRA! -4").</summary>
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

            pool.Show(popupText, length, color);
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
