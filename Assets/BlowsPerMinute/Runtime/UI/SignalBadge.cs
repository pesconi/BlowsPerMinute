using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// One answer's badge as drawn everywhere (D11): a disc in the answer's colour holding the tap's circle or the arrow of
    /// the swipe, all from <see cref="AnswerLook"/>. Writes only on a change and allocates nothing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SignalBadge : MonoBehaviour
    {
        [SerializeField] private Image disc;
        [SerializeField] private Image tap;
        [SerializeField] private Image arrow;
        [SerializeField] private Image cross;
        private RectTransform arrowRect;

        private void Awake()
        {
            // Kept from load: reading it first mid-fight would create its managed wrapper then.
            arrowRect = arrow.rectTransform;
        }

        public void Show(StrikeSign sign)
        {
            if (sign == StrikeSign.None)
            {
                return;
            }

            bool isTap = sign == StrikeSign.Tap;
            bool isCross = sign == StrikeSign.Feint;
            disc.color = AnswerLook.ColorOf(AnswerLook.Of(sign));
            tap.enabled = isTap;
            arrow.enabled = !isTap && !isCross;
            cross.enabled = isCross;
            (arrowRect != null ? arrowRect : arrow.rectTransform).localEulerAngles = new Vector3(0f, 0f, AnswerLook.ArrowDegrees(sign));
        }

        /// <summary>
        /// Both shapes on, for the load's warm-up: a graphic allocates the first time it is drawn, so each is drawn once there
        /// and not in the fight; the next <see cref="Show"/> puts the badge right.
        /// </summary>
        public void ShowBothShapes()
        {
            tap.enabled = true;
            arrow.enabled = true;
            cross.enabled = true;
        }

        /// <summary>True when every piece is wired.</summary>
        public bool IsWired => disc != null && tap != null && arrow != null && cross != null;
    }
}
