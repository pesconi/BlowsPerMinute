using NUnit.Framework;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>The quality band of a device (D14, T42): by class of GPU and memory, forced only by the command line.</summary>
    public sealed class DeviceQualityTests
    {
        private static readonly string[] Markers = { "Mali-G31", "Mali-G51", "Mali-G52", "Mali-T", "PowerVR" };

        [TestCase("Mali-G52 MC2", 3700, QualityBand.Light)] // Galaxy A06 (farm, weak)
        [TestCase("Mali-G52", 5800, QualityBand.Light)]
        [TestCase("Adreno (TM) 710", 5600, QualityBand.Standard)] // Galaxy A36 5G (farm, medium)
        [TestCase("Mali-G715", 8000, QualityBand.Standard)] // Pixel 9 (farm, strong)
        [TestCase("Mali-G615", 7400, QualityBand.Standard)]
        [TestCase("Adreno (TM) 610", 2900, QualityBand.Light)] // small memory, any GPU
        [TestCase("", 0, QualityBand.Standard)] // unknown device keeps the full look
        public void TheBandFollowsTheClassOfTheDevice(string gpu, int memory, QualityBand expected)
        {
            Assert.AreEqual(expected, DeviceQuality.Classify(gpu, memory, Markers, 3072));
        }

        [Test]
        public void TheScaledSizeIsEvenAndWithinTheNativeSize()
        {
            Assert.AreEqual(540, DeviceQuality.ScaledSize(720, 0.75f));
            Assert.AreEqual(1200, DeviceQuality.ScaledSize(1600, 0.75f));
            Assert.AreEqual(720, DeviceQuality.ScaledSize(720, 1f));
            Assert.AreEqual(720, DeviceQuality.ScaledSize(720, 3f));
            Assert.AreEqual(0, DeviceQuality.ScaledSize(720, 0.75f) % 2);
        }

        [Test]
        public void OnlyAKnownBandIsForcedByTheCommandLine()
        {
            Assert.IsTrue(DeviceQuality.TryForced(new[] { "app", "-bpmQuality", "light" }, out QualityBand light));
            Assert.AreEqual(QualityBand.Light, light);
            Assert.IsTrue(DeviceQuality.TryForced(new[] { "-bpmQuality", "STANDARD" }, out QualityBand standard));
            Assert.AreEqual(QualityBand.Standard, standard);
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning, "[Quality] unknown band 'ultra'; ignored");
            Assert.IsFalse(DeviceQuality.TryForced(new[] { "-bpmQuality", "ultra" }, out _));
            Assert.IsFalse(DeviceQuality.TryForced(new[] { "-bpmQuality" }, out _));
            Assert.IsFalse(DeviceQuality.TryForced(null, out _));
        }
    }
}
