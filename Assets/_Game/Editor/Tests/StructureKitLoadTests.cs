using Game.Greybox;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class StructureKitLoadTests
    {
        [Test]
        public void EveryKitPieceLoadsWithoutAssetDatabase()
        {
            foreach (string piece in StructureKit.PieceNames)
            {
                var loaded = StructureKit.Load(piece);
                Assert.IsNotNull(loaded, piece);
                Assert.AreEqual(piece, loaded.name);
            }
        }

        [Test]
        public void MissingPieceFallbackHonorsCollideFalse()
        {
            var go = StructureKit.Place("missing_structure_piece", Vector3.zero, 0f, false);
            var collider = go.GetComponent<Collider>();
            Assert.IsNotNull(collider);
            Assert.IsFalse(collider.enabled);
            Object.DestroyImmediate(go);
        }
    }
}
