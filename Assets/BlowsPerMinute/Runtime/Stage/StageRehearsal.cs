using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Runs the stage (L.2: no game, a rehearsal on the music): every frame reads the beat from <see cref="StageBeat"/> and
    /// shows the opponent, the hero's hands, the ring's lights and the crowd at it (<see cref="RehearsalTimeline"/>). The
    /// count-in bars are the guard. A launch argument (<see cref="StageMoments.Argument"/>) freezes one of the art sheet's
    /// shots for the captures; the ring shot switches to the wide camera and hides the hands. Nothing allocates per frame.
    /// </summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    public sealed class StageRehearsal : MonoBehaviour
    {
        [SerializeField] private StageBeat beat;
        [SerializeField] private OpponentRig opponent;
        [SerializeField] private HeroHands hands;
        [SerializeField] private RingLights lights;
        [SerializeField] private CrowdBeat crowd;
        [Tooltip("The parry's flash (a star with ink), scaled from nothing to full.")]
        [SerializeField] private Renderer flash;
        [SerializeField] private Camera eyeCamera;
        [SerializeField] private Camera wideCamera;
        [Tooltip("How far the view shakes on a hit (metres).")]
        [SerializeField, Range(0f, 0.03f)] private float shake = 0.008f;
        [Tooltip("The moment shown when the launch arguments ask for none (the Editor's captures set it).")]
        [SerializeField] private StageMoment moment = StageMoment.Live;

        private RehearsalTimeline timeline;
        private Vector3 flashScale;

        public StageMoment Moment => moment;

        /// <summary>Stops on one of the art sheet's shots (or plays live again).</summary>
        public void ShowMoment(StageMoment next)
        {
            moment = next;
            bool wide = moment == StageMoment.Ring;
            if (eyeCamera != null && wideCamera != null)
            {
                eyeCamera.enabled = !wide;
                wideCamera.enabled = wide;
            }

            if (hands != null)
            {
                hands.gameObject.SetActive(!wide);
            }

            if (moment != StageMoment.Live)
            {
                (int bar, float inBar) = StageMoments.Instant(moment, timeline);
                beat.Freeze(beat.CountInBeats + bar * timeline.BeatsPerBar + inBar);
            }
        }

        private void Start()
        {
            if (beat == null || opponent == null || hands == null || lights == null || crowd == null || flash == null)
            {
                Debug.LogError("[Stage] rehearsal: missing pieces", this);
                enabled = false;
                return;
            }

            OpponentDefinition definition = opponent.Definition;
            timeline = new RehearsalTimeline(beat.BeatsPerBar, definition != null ? definition.WindUpBeats : 1f);
            flashScale = flash.transform.localScale;
            StageMoment asked = StageMoments.FromArguments(System.Environment.GetCommandLineArgs(), out string error);
            if (error != null)
            {
                Debug.LogWarning("[Stage] " + error);
            }

            ShowMoment(asked != StageMoment.Live ? asked : moment);
            Debug.Log("[Stage] rehearsal on, moment " + StageMoments.NameOf(moment));
        }

        private void Update()
        {
            double songBeat = beat.Beat;
            float pulse = beat.Pulse;
            double fight = songBeat - beat.CountInBeats;
            float windUp = 0f, strike = 0f, puff = 0f, dodge = 0f, parry = 0f, flashing = 0f, shaking = 0f;
            if (fight >= 0d)
            {
                int beatsPerBar = timeline.BeatsPerBar;
                long bar = (long)System.Math.Floor(fight / beatsPerBar);
                float b = (float)(fight - bar * beatsPerBar);
                windUp = timeline.WindUp(b);
                strike = timeline.Strike(b);
                puff = timeline.Puff(b);
                float reaction = timeline.Reaction(b);
                bool parries = (bar & 1L) == 1L;
                dodge = parries ? 0f : reaction;
                parry = parries ? reaction : 0f;
                flashing = parries ? timeline.Flash(b) : 0f;
                shaking = parries ? timeline.Shake(b) : 0f;
            }

            opponent.Show(windUp, strike, puff, pulse);
            float wobble = (float)songBeat * 40f;
            hands.Shake(new Vector3(Mathf.Sin(wobble), Mathf.Cos(wobble * 1.3f), 0f) * (shake * shaking));
            hands.Show(dodge, parry, pulse);
            lights.Show(pulse);
            crowd.Show(songBeat, beat.BeatsPerBar);
            bool flashVisible = flashing > 0.01f;
            if (flash.enabled != flashVisible)
            {
                flash.enabled = flashVisible;
            }

            if (flashVisible)
            {
                float pop = 0.6f + 0.4f * Mathf.Sin(Mathf.PI * 0.5f * (1f - flashing)) + 0.4f * flashing;
                flash.transform.localScale = flashScale * pop;
            }
        }
    }
}
