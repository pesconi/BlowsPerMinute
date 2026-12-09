using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The timing rings on the stage (D9): a fixed pool of ring pieces (built by the Editor, never instantiated at run
    /// time). <see cref="Show"/> puts one over the fist of each ring state, a little toward the camera and turned to it,
    /// shrinking from <see cref="startScale"/> to its own size as it closes on the hit; gold for a strike to parry, cold blue
    /// for one to dodge, and the next ring of the same fist fainter. Unused rings are hidden. Each ring gets its own
    /// material once; nothing is allocated per call.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StrikeRings : MonoBehaviour
    {
        [SerializeField] private OpponentRig opponent;
        [SerializeField] private Camera eyeCamera;
        [Tooltip("The pool, TimingRings.Capacity rings.")]
        [SerializeField] private Renderer[] rings = System.Array.Empty<Renderer>();
        [SerializeField] private Color parryColor = new Color32(0xFF, 0xC8, 0x3A, 0xFF);
        [SerializeField] private Color dodgeColor = new Color32(0x6F, 0xE6, 0xF2, 0xFF);
        [Tooltip("Metres from the fist toward the camera.")]
        [SerializeField, Range(0f, 1f)] private float towardCamera = 0.3f;
        [SerializeField, Range(1f, 6f)] private float startScale = 3.2f;
        [Tooltip("How bright a later ring on the same fist shows (of the colour).")]
        [SerializeField, Range(0.1f, 1f)] private float laterRing = 0.45f;

        private static readonly int TintColor = Shader.PropertyToID("_TintColor");
        private Material[] materials;
        private Vector3[] scales;
        private bool ready;

        private void Awake()
        {
            if (opponent == null || eyeCamera == null || rings.Length != TimingRings.Capacity || System.Array.IndexOf(rings, null) >= 0)
            {
                Debug.LogError("[Stage] rings: missing pieces", this);
                enabled = false;
                return;
            }

            materials = new Material[rings.Length];
            scales = new Vector3[rings.Length];
            for (int i = 0; i < rings.Length; i++)
            {
                materials[i] = rings[i].material;
                scales[i] = rings[i].transform.localScale;
                rings[i].enabled = false;
            }

            ready = true;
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

        /// <summary>Shows the first <paramref name="count"/> ring states (0 hides them all).</summary>
        public void Show(RingState[] states, int count)
        {
            if (!ready)
            {
                return;
            }

            Transform view = eyeCamera.transform;
            for (int i = 0; i < rings.Length; i++)
            {
                bool visible = i < count && states[i].Progress < 1f;
                if (rings[i].enabled != visible)
                {
                    rings[i].enabled = visible;
                }

                if (!visible)
                {
                    continue;
                }

                RingState state = states[i];
                Vector3 fist = opponent.FistPosition(state.Side);
                Transform ring = rings[i].transform;
                ring.SetPositionAndRotation(fist + (view.position - fist).normalized * towardCamera, view.rotation);
                ring.localScale = scales[i] * Mathf.Lerp(startScale, 1f, Mathf.Clamp01(state.Progress));
                Color colour = FightKinds.IsParry(state.Kind) ? parryColor : dodgeColor;
                materials[i].SetColor(TintColor, state.Depth > 0 ? colour * laterRing : colour);
            }
        }
    }
}
