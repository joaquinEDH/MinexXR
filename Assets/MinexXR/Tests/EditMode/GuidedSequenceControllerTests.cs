using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MinexXR;

namespace MinexXR.Tests
{
    public class GuidedSequenceControllerTests
    {
        GameObject controllerGo;
        GuidedSequenceController controller;
        readonly List<GameObject> spawned = new List<GameObject>();
        Dictionary<string, PumpPart> parts;

        [SetUp]
        public void SetUp()
        {
            controllerGo = new GameObject("guided");
            controller = controllerGo.AddComponent<GuidedSequenceController>();
            spawned.Add(controllerGo);

            parts = new Dictionary<string, PumpPart>
            {
                { "tapa", NewPart("tapa") },
                { "placa", NewPart("placa") },
                { "barrilete", NewPart("barrilete") }
            };

            var steps = new[]
            {
                new GuidedSequenceController.Step("tapa", "Retira la tapa"),
                new GuidedSequenceController.Step("placa", "Retira la placa"),
                new GuidedSequenceController.Step("barrilete", "Retira el barrilete")
            };
            controller.Init(steps, parts.Values, _ => Vector3.zero);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in spawned)
                if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
        }

        PumpPart NewPart(string id)
        {
            var go = new GameObject(id);
            var part = go.AddComponent<PumpPart>();
            part.Init(id, id, "func", "desc", Vector3.zero);
            spawned.Add(go);
            return part;
        }

        [Test]
        public void Begin_RaisesStepChangedForFirstStep()
        {
            int idx = -1, total = -1;
            controller.OnStepChanged += (i, t, s) => { idx = i; total = t; };

            controller.Begin();

            Assert.AreEqual(0, idx);
            Assert.AreEqual(3, total);
        }

        [Test]
        public void HandlePartClicked_WrongPart_ReportsIncorrectFeedback()
        {
            controller.Begin();
            string message = null;
            bool? correct = null;
            controller.OnFeedback += (m, ok) => { message = m; correct = ok; };

            controller.HandlePartClicked(parts["placa"]); // step 0 expects "tapa"

            Assert.IsTrue(correct.HasValue);
            Assert.IsFalse(correct.Value);
            Assert.IsNotEmpty(message);
        }

        [Test]
        public void HandlePartClicked_WrongPart_DoesNotAdvanceStep()
        {
            controller.Begin();
            int lastIdx = 0;
            controller.OnStepChanged += (i, t, s) => lastIdx = i;

            controller.HandlePartClicked(parts["placa"]);

            Assert.AreEqual(0, lastIdx, "A wrong pick must keep the learner on the same step.");
        }

        [Test]
        public void HandlePartClicked_CorrectPart_ReportsCorrectFeedbackAndAdvances()
        {
            LogAssert.ignoreFailingMessages = true;
            controller.Begin();
            bool? correct = null;
            int idx = 0;
            controller.OnFeedback += (m, ok) => correct = ok;
            controller.OnStepChanged += (i, t, s) => idx = i;

            controller.HandlePartClicked(parts["tapa"]); // correct for step 0

            Assert.IsTrue(correct.HasValue);
            Assert.IsTrue(correct.Value);
            Assert.AreEqual(1, idx, "A correct pick must advance to the next step.");
        }

        [Test]
        public void HandlePartClicked_BeforeBegin_IsIgnored()
        {
            bool feedbackFired = false;
            controller.OnFeedback += (m, ok) => feedbackFired = true;

            controller.HandlePartClicked(parts["tapa"]);

            Assert.IsFalse(feedbackFired, "Clicks before Begin() must be ignored.");
        }

        [Test]
        public void StopSequence_IgnoresSubsequentClicks()
        {
            controller.Begin();
            controller.StopSequence();

            bool feedbackFired = false;
            controller.OnFeedback += (m, ok) => feedbackFired = true;
            controller.HandlePartClicked(parts["tapa"]);

            Assert.IsFalse(feedbackFired, "Clicks after StopSequence() must be ignored.");
        }
    }
}
