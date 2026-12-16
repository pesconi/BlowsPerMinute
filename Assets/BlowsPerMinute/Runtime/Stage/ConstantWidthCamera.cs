using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Keeps a camera's horizontal field of view whatever the screen's shape: the art sheet's shots are 9:16, phones are
    /// taller (9:19.5 and more), so a fixed vertical angle would crop the sides. A taller screen shows more floor and
    /// ceiling, never less ring; the shortest ones (9:16) may look a little higher, so a tall opponent clears the panels on
    /// top. Recomputed only when the aspect changes; nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class ConstantWidthCamera : MonoBehaviour
    {
        [Tooltip("Horizontal field of view (degrees).")]
        [SerializeField, Range(10f, 120f)] private float horizontalFieldOfView = 37.3f;
        [Tooltip("How far (degrees) a 9:16 screen looks up; none from 9:19.5 on.")]
        [SerializeField, Range(0f, 10f)] private float shortScreenLift;

        private const float ShortAspect = 9f / 16f;
        private const float TallAspect = 9f / 19.5f;

        private Camera view;
        private Quaternion built;
        private float aspect;

        /// <summary>The vertical field of view (degrees) that shows <paramref name="horizontal"/> degrees across at <paramref name="aspectRatio"/> (width / height).</summary>
        public static float VerticalFor(float horizontal, float aspectRatio)
        {
            float halfWidth = Mathf.Tan(0.5f * horizontal * Mathf.Deg2Rad);
            return 2f * Mathf.Atan(halfWidth / Mathf.Max(0.1f, aspectRatio)) * Mathf.Rad2Deg;
        }

        /// <summary>The horizontal field of view (degrees) of a vertical one at an aspect (the builder's conversion).</summary>
        public static float HorizontalFor(float vertical, float aspectRatio)
        {
            return 2f * Mathf.Atan(Mathf.Tan(0.5f * vertical * Mathf.Deg2Rad) * aspectRatio) * Mathf.Rad2Deg;
        }

        /// <summary>The turn that makes a camera look up by <paramref name="lift"/> degrees at 9:16, fading to none at 9:19.5.</summary>
        public static Quaternion LiftFor(float lift, float aspectRatio)
        {
            return Quaternion.Euler(-lift * Mathf.InverseLerp(TallAspect, ShortAspect, aspectRatio), 0f, 0f);
        }

        public void Set(float horizontalDegrees, float shortLift)
        {
            horizontalFieldOfView = horizontalDegrees;
            shortScreenLift = shortLift;
        }

        /// <summary>Frames the camera for an aspect, from the turn it was built with.</summary>
        public void Frame(Camera target, Quaternion builtRotation, float aspectRatio)
        {
            target.fieldOfView = VerticalFor(horizontalFieldOfView, aspectRatio);
            target.transform.localRotation = builtRotation * LiftFor(shortScreenLift, aspectRatio);
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            built = transform.localRotation;
        }

        private void LateUpdate()
        {
            if (view.aspect != aspect)
            {
                aspect = view.aspect;
                Frame(view, built, aspect);
            }
        }
    }
}
