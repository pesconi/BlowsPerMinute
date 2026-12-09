using JungleDegree.StudioKit.DeviceRun;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The frame rate of the fight: 60 fps, never lowered during it (decision P2; the kit's frame rate governor is not used
    /// here), the screen kept awake while the stage plays, and in development Android builds the kit's frame timing probe
    /// (CPU, GPU and allocation per window in the log, read by the daily measure on the phone). On a device-farm run the
    /// kit's recorder measures instead and the probe stays off: its log line every window allocates, and the run counts
    /// every allocating frame.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class StageBoot : MonoBehaviour
    {
        public const int FrameRate = 60;

        [Tooltip("The kit's device-run recorder; while a farm run is on, the daily probe stays off.")]
        [SerializeField] private DeviceRunRecorder deviceRun;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = FrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        // Start, not Awake: the recorder reads the launch extras in its own Awake.
        private void Start()
        {
#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
            if (deviceRun == null || !deviceRun.IsDeviceRun)
            {
                gameObject.AddComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>();
            }
#endif
        }
    }
}
