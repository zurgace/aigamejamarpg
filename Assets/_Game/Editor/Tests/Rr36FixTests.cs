using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Greybox;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class Rr36FixTests
    {
        [Test]
        public void HallBClearOpensTheDiveBarrier()
        {
            var run = FreshRun();
            run.SetCheckpoint("S3-RC", GameFlow.Sector3Scene, new Vector3(40f, 1f, 86f));
            Assert.IsFalse(Sector3DiveBarrier.ShouldOpen(run));

            run.MarkSquadCleared("S3_S2");
            Assert.IsFalse(Sector3DiveBarrier.ShouldOpen(run));

            run.MarkSquadCleared("S3_S3");
            Assert.IsTrue(Sector3DiveBarrier.ShouldOpen(run));
            Object.DestroyImmediate(run.gameObject);
        }

        [Test]
        public void SavePastHallBOpensTheDiveBarrier()
        {
            var run = FreshRun();
            run.SetCheckpoint("S3-JQ", GameFlow.Sector3Scene, new Vector3(40f, 1f, 180f));
            Assert.IsTrue(Sector3DiveBarrier.ShouldOpen(run));
            Object.DestroyImmediate(run.gameObject);
        }

        [Test]
        public void EveryFodderModelLoadsWithoutAssetDatabase()
        {
            foreach (var kind in FodderModels.Kinds)
            {
                var loaded = FodderModels.Load(kind);
                Assert.IsNotNull(loaded, kind.ToString());
            }
        }

        static RunState FreshRun()
        {
            if (RunState.Instance != null)
                Object.DestroyImmediate(RunState.Instance.gameObject);
            var host = new GameObject("Rr36Run");
            return host.AddComponent<RunState>();
        }
    }
}
