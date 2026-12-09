using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Keeps a camera's horizontal field of view whatever the screen's shape: the art sheet's shots are 9:16, phones are
    /// taller (9:19.5 and more), so a fixed vertical angle would crop the sides. A taller screen shows more floor and
    /// ceiling, never less ring. Recomputed only when the aspect changes; nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class ConstantWidthCamera : MonoBehaviour
    {
        [Tooltip("Horizontal field of view (degrees).")]
        [SerializeField, Range(10f, 120f)] private float horizontalFieldOfView = 37.3f;

        private Camera view;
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

        public void SetHorizontal(float degrees)
        {
            horizontalFieldOfView = degrees;
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (view.aspect != aspect)
            {
                aspect = view.aspect;
                view.fieldOfView = VerticalFor(horizontalFieldOfView, aspect);
            }
        }
    }
}
