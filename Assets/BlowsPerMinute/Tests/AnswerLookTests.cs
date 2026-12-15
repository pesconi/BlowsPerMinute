using JungleDegree.BlowsPerMinute.Editor;
using NUnit.Framework;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute.Tests
{
    /// <summary>One colour and one shape per answer, and the ties of strikes that come together (L.4g, decision D11).</summary>
    public sealed class AnswerLookTests
    {
        // Machado et al. (2009), severity 1, on linear RGB: protanopia, deuteranopia, tritanopia.
        private static readonly float[][] Sights =
        {
            new[] { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f },
            new[] { 0.152286f, 1.052583f, -0.204868f, 0.114503f, 0.786281f, 0.099216f, -0.003882f, -0.048116f, 1.051998f },
            new[] { 0.367322f, 0.860646f, -0.227968f, 0.280085f, 0.672501f, 0.047413f, -0.011820f, 0.042940f, 0.968881f },
            new[] { 1.255528f, -0.076749f, -0.178779f, -0.078411f, 0.930809f, 0.147602f, 0.004733f, 0.691367f, 0.303900f },
        };

        private static Vector3 Lab(Color c, float[] m)
        {
            float r = Mathf.GammaToLinearSpace(c.r), g = Mathf.GammaToLinearSpace(c.g), b = Mathf.GammaToLinearSpace(c.b);
            float sr = Mathf.Clamp01(m[0] * r + m[1] * g + m[2] * b);
            float sg = Mathf.Clamp01(m[3] * r + m[4] * g + m[5] * b);
            float sb = Mathf.Clamp01(m[6] * r + m[7] * g + m[8] * b);
            float x = F((0.4124f * sr + 0.3576f * sg + 0.1805f * sb) / 0.95047f);
            float y = F(0.2126f * sr + 0.7152f * sg + 0.0722f * sb);
            float z = F((0.0193f * sr + 0.1192f * sg + 0.9505f * sb) / 1.08883f);
            return new Vector3(116f * y - 16f, 500f * (x - y), 200f * (y - z));
        }

        private static float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;

        private static float Distance(Color a, Color b, float[] sight) => Vector3.Distance(Lab(a, sight), Lab(b, sight));

        [Test]
        public void TheFourColoursStayApartForEverySight()
        {
            for (int a = 0; a < AnswerLook.Count; a++)
            {
                for (int b = a + 1; b < AnswerLook.Count; b++)
                {
                    Color one = AnswerLook.ColorOf((Answer)a), other = AnswerLook.ColorOf((Answer)b);
                    string pair = (Answer)a + " / " + (Answer)b;
                    Assert.Greater(Distance(one, other, Sights[0]), 40f, pair);
                    for (int s = 1; s < Sights.Length; s++)
                    {
                        Assert.Greater(Distance(one, other, Sights[s]), 14f, pair + " sight " + s); // lowest: green / light blue, tritanopia, 14.7
                    }
                }
            }
        }

        [Test]
        public void NoAnswerLooksLikeTheWindUpHeatOrTheWordsOfAHit()
        {
            var opponent = FightCharts.Load(Opponents.Rebite);
            // The fight's "PERFEITO!" gold and miss red (FightDirector's words).
            Color[] taken = { opponent.EyeHot, opponent.EyeAngry, new Color(1f, 0.85f, 0.3f), new Color(1f, 0.45f, 0.45f) };
            for (int a = 0; a < AnswerLook.Count; a++)
            {
                foreach (Color color in taken)
                {
                    Assert.Greater(Distance(AnswerLook.ColorOf((Answer)a), color, Sights[0]), 30f, (Answer)a + " / " + color);
                }
            }
        }

        [TestCase(FightKind.Straight, Answer.Parry, 0f)]
        [TestCase(FightKind.FromLeft, Answer.Side, 0f)]
        [TestCase(FightKind.FromRight, Answer.Side, 180f)]
        [TestCase(FightKind.Overhead, Answer.Duck, -90f)]
        [TestCase(FightKind.Low, Answer.Hop, 90f)]
        public void EachStrikeShowsItsGesture(FightKind kind, Answer answer, float arrow)
        {
            StrikeSign sign = StrikeCards.SignOf(kind);
            Assert.AreEqual(answer, AnswerLook.Of(sign));
            Assert.AreEqual(AnswerLook.ColorOf(answer), AnswerLook.ColorOf(kind));
            Assert.AreEqual(arrow, AnswerLook.ArrowDegrees(sign));
            Assert.AreEqual((int)answer, StrikeCards.GroupOf(kind), "the new strike cards follow the same order");
        }

        [TestCase(0.5d, StrikeLink.Pair)]
        [TestCase(1d, StrikeLink.Sequence)]
        [TestCase(1.5d, StrikeLink.None)]
        [TestCase(0d, StrikeLink.None)]
        [TestCase(double.NaN, StrikeLink.None)]
        public void StrikesThatComeTogetherAreTied(double gap, StrikeLink link)
        {
            Assert.AreEqual(link, StrikeLinks.Between(gap));
            Assert.AreEqual(link == StrikeLink.None, StrikeLinks.Thickness(link) == 0f);
        }

        [Test]
        public void APairIsThickerThanASequence()
        {
            Assert.Greater(StrikeLinks.Thickness(StrikeLink.Pair), 2f * StrikeLinks.Thickness(StrikeLink.Sequence));
        }
    }
}
