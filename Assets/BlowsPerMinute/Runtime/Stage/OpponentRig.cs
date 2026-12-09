using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The opponent on the stage: rigid pieces moved by code (no skeleton). <see cref="Show"/> blends the definition's
    /// poses in a fixed order (guard, the wind-up of the kind being wound up, the strike of the kind being thrown, the hurt
    /// recoil of a counter or a fury blow, the dazed slump of the lethargy), lights the eyes from cold to hot with the halo
    /// behind them (dim when dazed), puffs the steam and squashes the figure a little on every beat (volume kept).
    /// Allocates nothing per call; the eyes get their own material once.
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
        [Tooltip("How far the dazed head rolls side to side (degrees).")]
        [SerializeField, Range(0f, 20f)] private float dazedRoll = 8f;

        private static readonly int TintColor = Shader.PropertyToID("_TintColor");
        private Material eyeMaterial;
        private Vector3 haloScale;
        private Vector3 steamScale;
        private bool ready;

        public OpponentDefinition Definition => definition;

        /// <summary>The wind-up pose of a strike kind (the hooks come from the side of the arm that throws them).</summary>
        public static OpponentPose WindUpOf(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return OpponentPose.HookWindUp;
                case FightKind.FromRight:
                    return OpponentPose.HookWindUpMirror;
                default:
                    return OpponentPose.WindUp;
            }
        }

        /// <summary>The strike pose of a strike kind.</summary>
        public static OpponentPose StrikeOf(FightKind kind)
        {
            switch (kind)
            {
                case FightKind.FromLeft:
                    return OpponentPose.Hook;
                case FightKind.FromRight:
                    return OpponentPose.HookMirror;
                default:
                    return OpponentPose.Strike;
            }
        }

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
            Show(default, 0f, 0f, 0f, 0d);
        }

        private void OnDestroy()
        {
            if (eyeMaterial != null)
            {
                Destroy(eyeMaterial);
            }
        }

        /// <summary>
        /// The figure at a strike motion, a hurt recoil and a dazed slump (0..1 each), the beat's pulse (0..1) and the song
        /// beat (for the dazed sway).
        /// </summary>
        public void Show(StrikeMotion motion, float hurt, float dazed, float pulse, double beat)
        {
            if (!ready)
            {
                return;
            }

            float windUp = Mathf.Clamp01(motion.WindUp);
            float strike = Mathf.Clamp01(motion.Strike);
            hurt = Mathf.Clamp01(hurt);
            dazed = Mathf.Clamp01(dazed);
            OpponentDefinition.Pose guard = definition.PoseOf(OpponentPose.Guard);
            OpponentDefinition.Pose wind = definition.PoseOf(WindUpOf(motion.WindKind));
            OpponentDefinition.Pose hit = definition.PoseOf(StrikeOf(motion.StrikeKind));
            OpponentDefinition.Pose recoil = definition.PoseOf(OpponentPose.Hurt);
            OpponentDefinition.Pose slump = definition.PoseOf(OpponentPose.Dazed);
            for (int i = 0; i < movingPieces.Length; i++)
            {
                Quaternion q = Quaternion.Slerp(guard.rotations[i], slump.rotations[i], dazed);
                q = Quaternion.Slerp(q, wind.rotations[i], windUp);
                q = Quaternion.Slerp(q, hit.rotations[i], strike);
                movingPieces[i].localRotation = Quaternion.Slerp(q, recoil.rotations[i], hurt);
            }

            float standAt = Mathf.Lerp(guard.standAt, slump.standAt, dazed);
            standAt = Mathf.Lerp(standAt, wind.standAt, windUp);
            standAt = Mathf.Lerp(standAt, hit.standAt, strike);
            standAt = Mathf.Lerp(standAt, recoil.standAt, hurt);
            root.localPosition = new Vector3(0f, 0f, standAt);
            float squashY = 1f - beatSquash * Mathf.Clamp01(pulse) * (1f - dazed);
            float squashXZ = 1f / Mathf.Sqrt(squashY);
            root.localScale = new Vector3(squashXZ, squashY, squashXZ);
            float sway = dazed * dazedRoll * Mathf.Sin((float)(beat * System.Math.PI * 0.5d));
            head.localRotation = Quaternion.Euler(beatNod * pulse * (1f - dazed), 0f, sway);

            float heat = Mathf.Max(windUp, strike) * (1f - dazed);
            Color cold = Color.Lerp(definition.EyeIdle, definition.EyeIdle * 0.35f, dazed);
            eyeMaterial.SetColor(TintColor, Color.Lerp(cold, definition.EyeHot, heat));
            ShowScaled(halo, haloScale, heat);
            ShowScaled(steam, steamScale, Mathf.Max(Mathf.Clamp01(motion.Puff), 0.6f * hurt));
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
