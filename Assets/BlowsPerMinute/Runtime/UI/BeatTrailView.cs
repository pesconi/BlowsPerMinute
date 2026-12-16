using System;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Draws the beat trail (D10) above the opponent's head, or above the bag in the warm-up: a fixed target on the left with
    /// the hit's window drawn on it, the notes coming from the right at one distance a beat so each one reaches the target on
    /// the beat it is judged, and four lights at the target counting the bar (1-2-3-4) with the music. Each note is the
    /// answer's badge from <see cref="AnswerLook"/>; a pair is a thick bar between two notes and a sequence a thin wire
    /// (<see cref="StrikeLinks"/>). A fixed pool built by the Editor on its own canvas (it moves every frame): hidden pieces are
    /// made transparent, not switched off, and nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BeatTrailView : MonoBehaviour
    {
        public const int Lights = 4;

        [Tooltip("The plate, the target, the window and the lights: shown or hidden as one.")]
        [SerializeField] private CanvasGroup chrome;
        [SerializeField] private RectTransform target;
        [Tooltip("The good window drawn on the target (a strip as wide as the window).")]
        [SerializeField] private RectTransform windowGood;
        [SerializeField] private RectTransform windowPerfect;
        [SerializeField] private Image[] lights = Array.Empty<Image>();
        [SerializeField] private CanvasGroup[] notes = Array.Empty<CanvasGroup>();
        [SerializeField] private SignalBadge[] badges = Array.Empty<SignalBadge>();
        [Tooltip("ties[i] joins note i to note i + 1.")]
        [SerializeField] private Image[] ties = Array.Empty<Image>();
        [Tooltip("Where the target is, along the trail, in canvas units.")]
        [SerializeField] private float targetX = -380f;
        [Tooltip("The distance of one beat, in canvas units.")]
        [SerializeField] private float pixelsPerBeat = 195f;
        [SerializeField] private float noteSize = 84f;
        [SerializeField] private float noteY = 8f;
        [SerializeField] private Color lightOff = new Color(1f, 1f, 1f, 0.25f);
        [SerializeField] private Color lightOn = new Color(1f, 0.85f, 0.3f, 1f);
        [SerializeField] private Color lightDownbeat = Color.white;

        private const float FadeInBeats = 0.7f;

        private readonly TrailNote[] collected = new TrailNote[BeatTrail.Capacity];
        private readonly StrikeSign[] shown = new StrikeSign[BeatTrail.Capacity];
        // Kept from load: the first read of a component's transform creates its managed wrapper, which would allocate mid-fight.
        private readonly RectTransform[] noteRects = new RectTransform[BeatTrail.Capacity];
        private readonly RectTransform[] tieRects = new RectTransform[BeatTrail.Capacity];
        private RectTransform targetRect;
        private int shownCount = BeatTrail.Capacity;
        private int shownLight = -2;
        private bool shownDownbeat;
        private bool ready;
        private bool visible = true;

        private void Awake()
        {
            ready = chrome != null && target != null && windowGood != null && windowPerfect != null && lights.Length == Lights
                && notes.Length == BeatTrail.Capacity && badges.Length == BeatTrail.Capacity && ties.Length == BeatTrail.Capacity
                && Array.TrueForAll(lights, light => light != null) && Array.TrueForAll(notes, note => note != null)
                && Array.TrueForAll(badges, badge => badge != null && badge.IsWired) && Array.TrueForAll(ties, tie => tie != null);
            if (!ready)
            {
                Debug.LogError("[Stage] trail: missing pieces", this);
                enabled = false;
                return;
            }

            targetRect = target;
            for (int i = 0; i < BeatTrail.Capacity; i++)
            {
                noteRects[i] = (RectTransform)notes[i].transform;
                tieRects[i] = ties[i].rectTransform;
            }

            // Every piece is drawn once at load, all visible and each look of a badge, so the canvas grows its buffers here and
            // not in the fight.
            chrome.alpha = 1f;
            for (int i = 0; i < BeatTrail.Capacity; i++)
            {
                notes[i].alpha = 1f;
                ties[i].canvasRenderer.SetAlpha(1f);
                shown[i] = StrikeSign.None;
                badges[i].ShowBothShapes();
            }

            Canvas.ForceUpdateCanvases();
            Hide();
        }

        /// <summary>The hit's window on the target, in beats either side of it (<paramref name="good"/> at least <paramref name="perfect"/>).</summary>
        public void UseWindows(float perfectBeats, float goodBeats)
        {
            if (!ready)
            {
                return;
            }

            windowGood.sizeDelta = new Vector2(2f * goodBeats * pixelsPerBeat, windowGood.sizeDelta.y);
            windowPerfect.sizeDelta = new Vector2(2f * perfectBeats * pixelsPerBeat, windowPerfect.sizeDelta.y);
        }

        /// <summary>Hides the whole trail (the pages).</summary>
        public void Hide()
        {
            if (!ready)
            {
                return;
            }

            if (visible)
            {
                visible = false;
                chrome.alpha = 0f;
            }

            for (int i = 0; i < shownCount; i++)
            {
                notes[i].alpha = 0f;
                ties[i].canvasRenderer.SetAlpha(0f);
            }

            shownCount = 0;
            shownLight = -2;
        }

        /// <summary>
        /// Draws the trail at <paramref name="songBeat"/> (the picture's beat); <paramref name="pulse"/> (0..1) is the beat's
        /// pulse, swelling the target. <paramref name="wanted"/> leaves out the notes it refuses (<see cref="BeatTrail.Collect"/>).
        /// <paramref name="blows"/> (when given) adds the fury's blows from <paramref name="blowsFrom"/> up to <paramref name="blowsUntil"/>
        /// to the same trail: they are seen coming in while the last strikes leave it, and the other way round (T51).
        /// </summary>
        public void Show(BeatTrail trail, double songBeat, int beatsPerBar, float pulse,
            Func<int, bool> wanted = null, BeatTrail blows = null, double blowsFrom = 0d, double blowsUntil = 0d)
        {
            if (!ready)
            {
                return;
            }

            if (trail == null || songBeat < 0d)
            {
                Hide();
                return;
            }

            if (!visible)
            {
                visible = true;
                chrome.alpha = 1f;
            }

            float swell = 1f + 0.12f * Mathf.Clamp01(pulse);
            targetRect.localScale = new Vector3(swell, swell, 1f);
            ShowLights(BeatTrail.LightAt(songBeat, beatsPerBar));

            int count = trail.Collect(songBeat, collected, wanted: wanted);
            if (blows != null)
            {
                count = blows.Collect(songBeat, collected, blowsFrom, blowsUntil, start: count);
            }

            float goodBeats = windowGood.sizeDelta.x * 0.5f / pixelsPerBeat;
            for (int i = 0; i < count; i++)
            {
                TrailNote note = collected[i];
                if (shown[i] != note.Sign)
                {
                    shown[i] = note.Sign;
                    badges[i].Show(note.Sign);
                }

                float x = targetX + note.Offset * pixelsPerBeat;
                float alpha = note.Offset > BeatTrail.AheadBeats - FadeInBeats
                    ? Mathf.Clamp01((float)BeatTrail.AheadBeats - note.Offset) / FadeInBeats
                    : note.Offset < 0f ? Mathf.Clamp01(1f + note.Offset / (float)BeatTrail.AfterBeats) : 1f;
                float scale = Mathf.Abs(note.Offset) <= goodBeats ? 1.14f : 1f;
                RectTransform rect = noteRects[i];
                rect.anchoredPosition = new Vector2(x, noteY);
                rect.localScale = new Vector3(scale, scale, 1f);
                notes[i].alpha = alpha;
                ShowTie(i, note, x, alpha, i + 1 < count ? collected[i + 1].Offset : 0f);
            }

            for (int i = count; i < shownCount; i++)
            {
                notes[i].alpha = 0f;
                ties[i].canvasRenderer.SetAlpha(0f);
            }

            shownCount = count;
        }

        // The tie from note i to the next: a bar from one centre to the other, under both badges.
        private void ShowTie(int i, TrailNote note, float x, float alpha, float nextOffset)
        {
            float thickness = StrikeLinks.Thickness(note.LinkNext) * noteSize;
            if (thickness <= 0f)
            {
                ties[i].canvasRenderer.SetAlpha(0f);
                return;
            }

            float nextX = targetX + nextOffset * pixelsPerBeat;
            RectTransform bar = tieRects[i];
            bar.anchoredPosition = new Vector2((x + nextX) * 0.5f, noteY);
            bar.sizeDelta = new Vector2(Mathf.Abs(nextX - x), thickness);
            ties[i].canvasRenderer.SetAlpha(alpha);
        }

        // The bar's four lights: the beat now lit, the first of the bar white.
        private void ShowLights(int light)
        {
            bool downbeat = light == 0;
            if (light == shownLight && downbeat == shownDownbeat)
            {
                return;
            }

            for (int i = 0; i < Lights; i++)
            {
                lights[i].color = i == light ? (downbeat ? lightDownbeat : lightOn) : lightOff;
            }

            shownLight = light;
            shownDownbeat = downbeat;
        }
    }
}
