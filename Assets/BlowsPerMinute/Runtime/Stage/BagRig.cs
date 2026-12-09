using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The warm-up's punching bag: one rigid piece hung from the top of its chain (its origin), swung away from the hero by
    /// a tap and swinging back, damped (a pendulum's few beats). <see cref="Hit"/> on a tap, <see cref="Show"/> every frame
    /// with the same clock; nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BagRig : MonoBehaviour
    {
        [Tooltip("How far a tap swings the bag (degrees).")]
        [SerializeField, Range(0f, 30f)] private float swing = 9f;
        [Tooltip("The pendulum's period (seconds).")]
        [SerializeField, Range(0.3f, 3f)] private float period = 1.1f;
        [Tooltip("How fast the swing dies (per second).")]
        [SerializeField, Range(0f, 10f)] private float damping = 2.6f;

        private double hitAt = double.NegativeInfinity;
        private float amplitude;

        /// <summary>A tap landed at <paramref name="seconds"/> (any clock, the one <see cref="Show"/> gets).</summary>
        public void Hit(double seconds)
        {
            amplitude = Mathf.Min(swing * 1.6f, Mathf.Abs(Angle(seconds)) + swing);
            hitAt = seconds;
        }

        public void Show(double seconds)
        {
            transform.localRotation = Quaternion.Euler(Angle(seconds), 0f, 0f);
        }

        private float Angle(double seconds)
        {
            double t = seconds - hitAt;
            if (t < 0d || t > 6d)
            {
                return 0f;
            }

            // A push away (the bottom toward +Z is a negative turn about X), then the swing back, dying out.
            return -amplitude * Mathf.Exp(-damping * (float)t) * Mathf.Sin(2f * Mathf.PI * (float)t / period);
        }
    }
}
