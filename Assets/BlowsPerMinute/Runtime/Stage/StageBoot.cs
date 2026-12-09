using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The frame rate of the fight: 60 fps, never lowered during it (decision P2; the kit's frame rate governor is not used
    /// here), the screen kept awake while the stage plays, and in development Android builds the kit's frame timing probe
    /// (CPU, GPU and allocation per window in the log, read by the device gate).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class StageBoot : MonoBehaviour
    {
        public const int FrameRate = 60;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = FrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
            gameObject.AddComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>();
#endif
        }
    }
}
