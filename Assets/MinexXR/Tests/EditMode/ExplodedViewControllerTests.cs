using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MinexXR;

namespace MinexXR.Tests
{
    public class ExplodedViewControllerTests
    {
        GameObject controllerGo;
        ExplodedViewController controller;
        readonly List<GameObject> spawned = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            controllerGo = new GameObject("exploded");
            controller = controllerGo.AddComponent<ExplodedViewController>();
            spawned.Add(controllerGo);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in spawned)
                if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
        }

        PumpPart NewPart(Vector3 assembled, Vector3 exploded)
        {
            var go = new GameObject("part");
            go.transform.localPosition = assembled;
            var part = go.AddComponent<PumpPart>();
            part.Init("id", "name", "func", "desc", exploded);
            spawned.Add(go);
            return part;
        }

        [Test]
        public void StartsAssembled()
        {
            controller.Init(new List<PumpPart>());
            Assert.IsFalse(controller.IsExploded);
        }

        [Test]
        public void SetExploded_Instant_MovesPartsToExplodedPositions()
        {
            var assembled = new Vector3(0f, 0f, 0f);
            var exploded = new Vector3(0f, 0f, 2f);
            var part = NewPart(assembled, exploded);
            controller.Init(new List<PumpPart> { part });

            controller.SetExploded(true, instant: true);

            Assert.IsTrue(controller.IsExploded);
            Assert.AreEqual(exploded, part.transform.localPosition);
        }

        [Test]
        public void ResetInstant_ReturnsPartsToAssembledPositions()
        {
            var assembled = new Vector3(0f, 0f, 0f);
            var exploded = new Vector3(0f, 0f, 2f);
            var part = NewPart(assembled, exploded);
            controller.Init(new List<PumpPart> { part });

            controller.SetExploded(true, instant: true);
            controller.ResetInstant();

            Assert.IsFalse(controller.IsExploded);
            Assert.AreEqual(assembled, part.transform.localPosition);
        }

        [Test]
        public void Toggle_FlipsExplodedState()
        {
            LogAssert.ignoreFailingMessages = true;
            controller.Init(new List<PumpPart>());

            controller.Toggle();
            Assert.IsTrue(controller.IsExploded);

            controller.Toggle();
            Assert.IsFalse(controller.IsExploded);
        }

        [Test]
        public void SetExploded_RaisesOnChangedWithNewState()
        {
            controller.Init(new List<PumpPart>());
            bool? received = null;
            controller.OnChanged += v => received = v;

            controller.SetExploded(true, instant: true);

            Assert.IsTrue(received.HasValue);
            Assert.IsTrue(received.Value);
        }

        [Test]
        public void Apply_ToleratesNullPartsList()
        {
            Assert.DoesNotThrow(() => controller.SetExploded(true, instant: true));
        }
    }
}
