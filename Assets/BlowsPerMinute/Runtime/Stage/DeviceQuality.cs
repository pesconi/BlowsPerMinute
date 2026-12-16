using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>The quality bands of a device (D14): the standard look, and the light band for weak GPUs.</summary>
    public enum QualityBand
    {
        Standard,
        Light,
    }

    /// <summary>
    /// Picks the quality band of the device once, at launch, and applies it (D14, decision T42). The band comes from the
    /// device's class (its GPU family and its memory), never from a brute-force light cut: strong and medium phones keep the
    /// full look, a weak GPU (the farm's Galaxy A06, Mali-G52) draws the same stage into fewer pixels. The cut is the
    /// rendering resolution of the screen (the display scales it up): on a tile-based GPU that saves fill and bandwidth, where
    /// the URP render scale does not (it adds an intermediate target and a blit at full size, T19). Nothing here runs per
    /// frame. The numbers are data on this component; <c>-bpmQuality light|standard</c> forces a band (tests, the daily phone).
    /// </summary>
    [DefaultExecutionOrder(-1100)]
    [DisallowMultipleComponent]
    public sealed class DeviceQuality : MonoBehaviour
    {
        public const string Argument = "-bpmQuality";

        [Tooltip("GPU names (a part of SystemInfo.graphicsDeviceName) of the weak band.")]
        [SerializeField] private string[] lightGpuMarkers = { "Mali-G31", "Mali-G51", "Mali-G52", "Mali-T", "PowerVR" };
        [Tooltip("A device with this much memory or less (MB) is in the light band whatever its GPU.")]
        [SerializeField, Min(0)] private int lightMemoryMegabytes = 3072;
        [Tooltip("The light band renders at this fraction of the screen's native size.")]
        [SerializeField, Range(0.5f, 1f)] private float lightResolutionScale = 0.75f;

        /// <summary>The band chosen at launch.</summary>
        public static QualityBand Band { get; private set; } = QualityBand.Standard;

        /// <summary>The band of a device: the GPU name against the markers, or a small memory; pure, for tests.</summary>
        public static QualityBand Classify(string gpuName, int memoryMegabytes, string[] gpuMarkers, int lightMemoryMegabytes)
        {
            if (memoryMegabytes > 0 && memoryMegabytes <= lightMemoryMegabytes)
            {
                return QualityBand.Light;
            }

            if (!string.IsNullOrEmpty(gpuName) && gpuMarkers != null)
            {
                foreach (string marker in gpuMarkers)
                {
                    if (!string.IsNullOrEmpty(marker) && gpuName.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return QualityBand.Light;
                    }
                }
            }

            return QualityBand.Standard;
        }

        /// <summary>A rendering size for a native size: scaled, kept even, never under 2 and never over the native size.</summary>
        public static int ScaledSize(int native, float scale)
        {
            int scaled = Mathf.RoundToInt(native * Mathf.Clamp(scale, 0.1f, 1f) / 2f) * 2;
            return Mathf.Clamp(scaled, Mathf.Min(2, native), native);
        }

        /// <summary>The band forced on the command line, or false when none (an unknown value is ignored and logged).</summary>
        public static bool TryForced(string[] arguments, out QualityBand band)
        {
            band = QualityBand.Standard;
            for (int i = 0; arguments != null && i + 1 < arguments.Length; i++)
            {
                if (arguments[i] != Argument)
                {
                    continue;
                }

                if (string.Equals(arguments[i + 1], "light", StringComparison.OrdinalIgnoreCase))
                {
                    band = QualityBand.Light;
                    return true;
                }

                if (string.Equals(arguments[i + 1], "standard", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                Debug.LogWarning("[Quality] unknown band '" + arguments[i + 1] + "'; ignored");
            }

            return false;
        }

        private void Awake()
        {
            if (!TryForced(Environment.GetCommandLineArgs(), out QualityBand band))
            {
                band = Classify(SystemInfo.graphicsDeviceName, SystemInfo.systemMemorySize, lightGpuMarkers, lightMemoryMegabytes);
            }

            Band = band;
            Debug.Log("[Quality] band " + band + " (" + SystemInfo.graphicsDeviceName + ", " + SystemInfo.systemMemorySize + " MB)");
            if (band != QualityBand.Light || Application.isEditor)
            {
                return;
            }

            int width = Display.main.systemWidth;
            int height = Display.main.systemHeight;
            Screen.SetResolution(ScaledSize(width, lightResolutionScale), ScaledSize(height, lightResolutionScale), FullScreenMode.FullScreenWindow);
        }
    }
}
