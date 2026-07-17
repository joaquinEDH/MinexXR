using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using MinexXR;

namespace MinexXR.Tests
{
    public class PumpModelBuilderTests
    {
        GameObject root;
        List<PumpPart> parts;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("pumpRoot");
            parts = PumpModelBuilder.Build(root.transform);
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
        }

        [Test]
        public void Build_ProducesFivePieces()
        {
            Assert.AreEqual(5, parts.Count);
        }

        [Test]
        public void Build_ProducesExpectedPartIds()
        {
            var ids = parts.Select(p => p.partId).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "eje", "carcasa", "barrilete", "placa", "tapa" }, ids);
        }

        [Test]
        public void Build_AssignsUniquePartIds()
        {
            var ids = parts.Select(p => p.partId).ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "Part ids must be unique.");
        }

        [Test]
        public void Build_PopulatesInformationFields()
        {
            foreach (var p in parts)
            {
                Assert.IsFalse(string.IsNullOrEmpty(p.displayName), $"displayName empty for {p.partId}");
                Assert.IsFalse(string.IsNullOrEmpty(p.function), $"function empty for {p.partId}");
                Assert.IsFalse(string.IsNullOrEmpty(p.description), $"description empty for {p.partId}");
            }
        }

        [Test]
        public void Build_ParentsAllPiecesUnderRoot()
        {
            foreach (var p in parts)
                Assert.AreEqual(root.transform, p.transform.parent);
        }

        [Test]
        public void Build_PiecesStartNotRemoved()
        {
            Assert.IsTrue(parts.All(p => !p.IsRemoved));
        }
    }
}
