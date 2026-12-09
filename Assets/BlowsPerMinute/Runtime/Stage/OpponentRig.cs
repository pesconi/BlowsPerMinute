using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The opponent on the stage: rigid pieces moved by code (no skeleton). <see cref="Show"/> blends the definition's guard,
    /// wind-up and strike poses, lights the eyes from cold to hot with the halo behind them, puffs the steam and squashes the
    /// figure a little on every beat (volume kept). Allocates nothing per call; the eyes get their own material once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OpponentRig : MonoBehaviour
    {
        [SerializeField] private OpponentDefinition definition;
        [Tooltip("The figure's root (its feet), moved along +Z of the stage to where the pose stands.")]
        [SerializeField] private Transform root;
        [Tooltip("The moving pieces, in the order of the definition's.")]
        [SerializeField] private Transform[] movingPieces = System.Array.Empty<Transform>();
        [SerializeField] private Transform head;
        [SerializeField] private Renderer eyes;
        [SerializeField] private Renderer halo;
        [SerializeField] private Renderer steam;
        [Tooltip("How much the figure squashes on a beat (fraction of its height).")]
        [SerializeField, Range(0f, 0.1f)] private float beatSquash = 0.025f;
        [Tooltip("How far the head nods on a beat (degrees).")]
        [SerializeField, Range(0f, 10f)] private float beatNod = 3f;

        private static readonly int TintColor = Shader.PropertyToID("_TintColor");
        private Material eyeMaterial;
        private Vector3 haloScale;
        private Vector3 steamScale;
        private bool ready;

        public OpponentDefinition Definition => definition;

        private void Awake()
        {
            string problem = definition == null ? "no definition" : definition.Validate();
            if (problem == null && (root == null || head == null || eyes == null || halo == null || steam == null
                || movingPieces.Length != definition.MovingPieces.Length))
            {
                problem = "the rig's pieces do not match the definition";
            }

            if (problem != null)
            {
                Debug.LogError("[Stage] opponent: " + problem, this);
                enabled = false;
                return;
            }

            eyeMaterial = eyes.material;
            haloScale = halo.transform.localScale;
            steamScale = steam.transform.localScale;
            ready = true;
            Show(0f, 0f, 0f, 0f);
        }

        private void OnDestroy()
        {
            if (eyeMaterial != null)
            {
                Destroy(eyeMaterial);
            }
        }

        /// <summary>
        /// The figure at a wind-up and a strike weight (0..1 each; the strike wins over the wind-up), with the steam's puff
        /// (0..1) and the beat's pulse (0..1).
        /// </summary>
        public void Show(float windUp, float strike, float puff, float pulse)
        {
            if (!ready)
            {
                return;
            }

            windUp = Mathf.Clamp01(windUp);
            strike = Mathf.Clamp01(strike);
            OpponentDefinition.Pose guard = definition.Guard;
            OpponentDefinition.Pose wind = definition.WindUp;
            OpponentDefinition.Pose hit = definition.Strike;
            for (int i = 0; i < movingPieces.Length; i++)
            {
                Quaternion q = Quaternion.Slerp(guard.rotations[i], wind.rotations[i], windUp);
                movingPieces[i].localRotation = Quaternion.Slerp(q, hit.rotations[i], strike);
            }

            float standAt = Mathf.Lerp(Mathf.Lerp(guard.standAt, wind.standAt, windUp), hit.standAt, strike);
            root.localPosition = new Vector3(0f, 0f, standAt);
            float squashY = 1f - beatSquash * Mathf.Clamp01(pulse);
            float squashXZ = 1f / Mathf.Sqrt(squashY);
            root.localScale = new Vector3(squashXZ, squashY, squashXZ);
            head.localRotation = Quaternion.Euler(beatNod * pulse, 0f, 0f);

            float heat = Mathf.Max(windUp, strike);
            eyeMaterial.SetColor(TintColor, Color.Lerp(definition.EyeIdle, definition.EyeHot, heat));
            ShowScaled(halo, haloScale, heat);
            ShowScaled(steam, steamScale, Mathf.Clamp01(puff));
        }

        private static void ShowScaled(Renderer renderer, Vector3 full, float amount)
        {
            bool visible = amount > 0.01f;
            if (renderer.enabled != visible)
            {
                renderer.enabled = visible;
            }

            if (visible)
            {
                renderer.transform.localScale = full * amount;
            }
        }
    }
}
