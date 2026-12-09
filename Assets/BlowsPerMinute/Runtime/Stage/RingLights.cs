using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The ring's lights pulse with the beat (the art sheet: full on the beat, half between beats): the lamps' faces, the glow
    /// around them and the pool of light on the canvas take a colour between their "half" and "full" ones, and the key light
    /// swells a little. Each pulsing renderer gets its own material once; a frame only sets colours.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RingLights : MonoBehaviour
    {
        [Serializable]
        public struct Pulsing
        {
            public Renderer renderer;
            [Tooltip("Colour between beats (sRGB).")]
            public Color half;
            [Tooltip("Colour on the beat (sRGB).")]
            public Color full;
        }

        [SerializeField] private Pulsing[] pulsing = Array.Empty<Pulsing>();
        [SerializeField] private Light keyLight;
        [Tooltip("How much the key light swells on a beat (fraction of its intensity).")]
        [SerializeField, Range(0f, 0.3f)] private float keySwell = 0.06f;

        private static readonly int TintColor = Shader.PropertyToID("_TintColor");
        private Material[] materials;
        private float keyBase;

        private void Start()
        {
            materials = new Material[pulsing.Length];
            for (int i = 0; i < pulsing.Length; i++)
            {
                if (pulsing[i].renderer == null)
                {
                    Debug.LogError("[Stage] ring lights: a pulsing renderer is missing", this);
                    enabled = false;
                    return;
                }

                materials[i] = pulsing[i].renderer.material;
            }

            keyBase = keyLight != null ? keyLight.intensity : 0f;
            Show(0f);
        }

        private void OnDestroy()
        {
            if (materials == null)
            {
                return;
            }

            foreach (Material material in materials)
            {
                if (material != null)
                {
                    Destroy(material);
                }
            }
        }

        /// <summary>The lights at a pulse of the beat (0 between beats, 1 on one).</summary>
        public void Show(float pulse)
        {
            if (materials == null)
            {
                return;
            }

            pulse = Mathf.Clamp01(pulse);
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null)
                {
                    materials[i].SetColor(TintColor, Color.Lerp(pulsing[i].half, pulsing[i].full, pulse));
                }
            }

            if (keyLight != null)
            {
                keyLight.intensity = keyBase * (1f + keySwell * pulse);
            }
        }
    }
}
