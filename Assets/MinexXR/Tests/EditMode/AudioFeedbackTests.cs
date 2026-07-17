using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using MinexXR;

namespace MinexXR.Tests
{
    /// <summary>
    /// AudioFeedback builds its tones procedurally. The audible playback needs a
    /// running scene, but the clip-generation math is deterministic, so we cover
    /// it directly via the private BuildClip helper.
    /// </summary>
    public class AudioFeedbackTests
    {
        static AudioClip BuildClip(string name, (float freq, float dur)[] segments)
        {
            var method = typeof(AudioFeedback).GetMethod(
                "BuildClip", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(method, "BuildClip helper not found via reflection.");

            var tuples = Array.CreateInstance(typeof(ValueTuple<float, float>), segments.Length);
            for (int i = 0; i < segments.Length; i++)
                tuples.SetValue(new ValueTuple<float, float>(segments[i].freq, segments[i].dur), i);

            return (AudioClip)method.Invoke(null, new object[] { name, tuples });
        }

        [Test]
        public void BuildClip_SampleCountMatchesSummedSegmentDurations()
        {
            var segments = new (float, float)[] { (660f, 0.09f), (880f, 0.14f) };
            const int rate = 44100;
            int expected = Mathf.CeilToInt(0.09f * rate) + Mathf.CeilToInt(0.14f * rate);

            var clip = BuildClip("test_tone", segments);

            Assert.IsNotNull(clip);
            Assert.AreEqual(expected, clip.samples);
        }

        [Test]
        public void BuildClip_IsMonoAtStandardSampleRate()
        {
            var clip = BuildClip("test_mono", new (float, float)[] { (440f, 0.1f) });
            Assert.AreEqual(1, clip.channels);
            Assert.AreEqual(44100, clip.frequency);
        }

        [Test]
        public void BuildClip_SamplesStayWithinAmplitudeRange()
        {
            var clip = BuildClip("test_amp", new (float, float)[] { (440f, 0.05f) });
            var data = new float[clip.samples];
            clip.GetData(data, 0);

            foreach (var s in data)
                Assert.LessOrEqual(Mathf.Abs(s), 0.36f, "Samples must respect the 0.35 amplitude cap.");
        }

        [Test]
        public void BuildClip_AppliesFadeInFromSilence()
        {
            var clip = BuildClip("test_fade", new (float, float)[] { (440f, 0.05f) });
            var data = new float[clip.samples];
            clip.GetData(data, 0);

            Assert.AreEqual(0f, data[0], 1e-4f, "Envelope should start at silence.");
        }
    }
}
