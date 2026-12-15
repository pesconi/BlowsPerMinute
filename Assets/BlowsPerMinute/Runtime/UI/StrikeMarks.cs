using System;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The badges over the opponent's fists (D11): the timing ring and the rehearsal say which gesture with the same badge as
    /// the sign, and strikes that come together are tied (<see cref="StrikeLinks"/>). A fixed pool built by the Editor:
    /// each frame <see cref="Begin"/>, one <see cref="Add"/> per badge (the nearest of a fist on it, the next ones stacked
    /// above, smaller) and <see cref="End"/>. Hidden pieces are made transparent, not switched off; nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StrikeMarks : MonoBehaviour
    {
        public const int Capacity = 8;

        [SerializeField] private Camera eyeCamera;
        [SerializeField] private OpponentRig opponent;
        [SerializeField] private RectTransform area;
        [SerializeField] private CanvasGroup[] marks = Array.Empty<CanvasGroup>();
        [SerializeField] private SignalBadge[] badges = Array.Empty<SignalBadge>();
        [Tooltip("links[i] ties badge i to the one before it in the chain.")]
        [SerializeField] private Image[] links = Array.Empty<Image>();
        [Tooltip("The badge's side, in canvas units.")]
        [SerializeField] private float badgeSize = 112f;
        [Tooltip("Metres from the fist toward the camera.")]
        [SerializeField, Range(0f, 1f)] private float towardCamera = 0.3f;
        [Tooltip("How far above the one before a later badge of the same fist sits (of the badge's side).")]
        [SerializeField, Range(0.5f, 2f)] private float stackStep = 1.15f;
        [SerializeField, Range(0.3f, 1f)] private float laterScale = 0.68f;

        private readonly int[] onSide = new int[2];
        // Kept from load: the first read of a component's transform creates its managed wrapper, which would allocate mid-fight.
        private readonly RectTransform[] markRects = new RectTransform[Capacity];
        private readonly RectTransform[] linkRects = new RectTransform[Capacity];
        private Transform eyeTransform;
        private readonly Vector2[] placed = new Vector2[Capacity];
        private readonly StrikeSign[] shown = new StrikeSign[Capacity];
        private int count;
        private int shownCount = Capacity;
        private bool ready;

        /// <summary>The figure the badges ride on: set between fights.</summary>
        public void UseOpponent(OpponentRig figure)
        {
            opponent = figure;
        }

        private void Awake()
        {
            ready = eyeCamera != null && opponent != null && area != null && marks.Length == Capacity && badges.Length == Capacity
                && links.Length == Capacity && Array.TrueForAll(marks, mark => mark != null)
                && Array.TrueForAll(badges, badge => badge != null && badge.IsWired) && Array.TrueForAll(links, link => link != null);
            if (!ready)
            {
                Debug.LogError("[Stage] marks: missing pieces", this);
                enabled = false;
                return;
            }

            eyeTransform = eyeCamera.transform;
            for (int i = 0; i < Capacity; i++)
            {
                markRects[i] = (RectTransform)marks[i].transform;
                linkRects[i] = links[i].rectTransform;
            }

            // Every piece is drawn once at load, all visible and each look of a badge, so the canvas grows its buffers here
            // and not in the fight.
            for (int i = 0; i < Capacity; i++)
            {
                marks[i].alpha = 1f;
                links[i].canvasRenderer.SetAlpha(1f);
                shown[i] = StrikeSign.None;
                badges[i].ShowBothShapes();
            }

            Canvas.ForceUpdateCanvases();
            Begin();
            End();
        }

        public void Begin()
        {
            count = 0;
            onSide[0] = 0;
            onSide[1] = 0;
        }

        /// <summary>
        /// One badge over the fist <paramref name="side"/> (<see cref="TimingRings.SideOf"/>), in order of hit;
        /// <paramref name="link"/> ties it to the badge added just before it.
        /// </summary>
        public void Add(StrikeSign sign, int side, float alpha, StrikeLink link)
        {
            if (!ready || count >= Capacity || sign == StrikeSign.None)
            {
                return;
            }

            int i = count++;
            int depth = onSide[side]++;
            if (shown[i] != sign)
            {
                shown[i] = sign;
                badges[i].Show(sign);
            }

            Vector3 fist = opponent.FistPosition(side);
            Vector3 world = fist + (eyeTransform.position - fist).normalized * towardCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eyeCamera.WorldToScreenPoint(world), null, out Vector2 point);
            point.y += depth * stackStep * badgeSize;
            placed[i] = point;

            float scale = depth == 0 ? 1f : laterScale;
            RectTransform mark = markRects[i];
            mark.anchoredPosition = point;
            mark.localScale = new Vector3(scale, scale, 1f);
            marks[i].alpha = alpha;

            Image tie = links[i];
            float thickness = i > 0 ? StrikeLinks.Thickness(link) * badgeSize : 0f;
            if (thickness <= 0f)
            {
                tie.canvasRenderer.SetAlpha(0f);
                return;
            }

            Vector2 delta = point - placed[i - 1];
            RectTransform bar = linkRects[i];
            bar.anchoredPosition = placed[i - 1] + delta * 0.5f;
            bar.sizeDelta = new Vector2(delta.magnitude, thickness);
            bar.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            tie.canvasRenderer.SetAlpha(alpha);
        }

        /// <summary>Hides the badges not added this frame.</summary>
        public void End()
        {
            if (!ready)
            {
                return;
            }

            for (int i = count; i < shownCount; i++)
            {
                marks[i].alpha = 0f;
                links[i].canvasRenderer.SetAlpha(0f);
            }

            shownCount = count;
        }
    }
}
