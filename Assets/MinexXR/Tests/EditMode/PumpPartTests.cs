using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MinexXR;

namespace MinexXR.Tests
{
    public class PumpPartTests
    {
        GameObject go;
        PumpPart part;

        static readonly Vector3 Assembled = new Vector3(1f, 2f, 3f);
        static readonly Vector3 Exploded = new Vector3(1f, 2f, 9f);

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("part");
            go.transform.localPosition = Assembled;
            part = go.AddComponent<PumpPart>();
            part.Init("eje", "Eje de transmisión", "función", "descripción", Exploded);
        }

        [TearDown]
        public void TearDown()
        {
            if (go != null) Object.DestroyImmediate(go);
        }

        [Test]
        public void Init_StoresInformationFields()
        {
            Assert.AreEqual("eje", part.partId);
            Assert.AreEqual("Eje de transmisión", part.displayName);
            Assert.AreEqual("función", part.function);
            Assert.AreEqual("descripción", part.description);
        }

        [Test]
        public void Init_LeavesPartNotRemoved()
        {
            Assert.IsFalse(part.IsRemoved);
        }

        [Test]
        public void SetExplodedFactor_Zero_KeepsAssembledPosition()
        {
            part.SetExplodedFactor(0f);
            Assert.AreEqual(Assembled, go.transform.localPosition);
        }

        [Test]
        public void SetExplodedFactor_One_MovesToExplodedPosition()
        {
            part.SetExplodedFactor(1f);
            Assert.AreEqual(Exploded, go.transform.localPosition);
        }

        [Test]
        public void SetExplodedFactor_Half_InterpolatesBetweenPositions()
        {
            part.SetExplodedFactor(0.5f);
            Vector3 expected = Vector3.Lerp(Assembled, Exploded, 0.5f);
            Assert.That(go.transform.localPosition.z, Is.EqualTo(expected.z).Within(1e-4f));
        }

        [Test]
        public void SetExplodedFactor_IgnoredAfterRemoval()
        {
            LogAssert.ignoreFailingMessages = true;
            part.RemoveToTray(Vector3.zero);
            Vector3 before = go.transform.localPosition;
            part.SetExplodedFactor(1f);
            Assert.AreEqual(before, go.transform.localPosition,
                "A removed part must not react to exploded-view changes.");
        }

        [Test]
        public void RemoveToTray_MarksPartRemoved()
        {
            LogAssert.ignoreFailingMessages = true;
            part.RemoveToTray(Vector3.zero);
            Assert.IsTrue(part.IsRemoved);
        }

        [Test]
        public void ResetPart_RestoresAssembledStateAndClearsRemoved()
        {
            LogAssert.ignoreFailingMessages = true;
            part.RemoveToTray(new Vector3(5f, 5f, 5f));
            part.ResetPart();
            Assert.IsFalse(part.IsRemoved);
            Assert.AreEqual(Assembled, go.transform.localPosition);
        }
    }
}
