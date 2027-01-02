using Game.Flow;
using Game.Greybox;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class MiyakoCompanionTests
    {
        GameObject _host;
        RunState _run;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("MiyakoCompanionTest");
            _run = _host.AddComponent<RunState>();
            _run.ClearRun();
        }

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
                Object.DestroyImmediate(_host);
        }

        [Test]
        public void PickPoolHasEightBridesAndExcludesMiyako()
        {
            var pickable = _run.PickableGirls();
            Assert.AreEqual(8, pickable.Length);
            foreach (var girl in pickable)
                Assert.AreNotEqual("G9", girl.id);
            Assert.IsNotNull(_run.FindGirl("G9"));
        }

        [Test]
        public void Sector3AlwaysLeadsToTheFinalScene()
        {
            Assert.AreEqual(GameFlow.FinalScene, Sector4Route.AfterSector3());
            var lian = _run.FindGirl("G1");
            Assert.IsNotNull(lian);
            _run.BeginRun(lian);
            Assert.IsFalse(_run.Sector4Enabled);
            Assert.AreEqual(4, _run.Lineup.operatorIds.Count);
            Assert.IsFalse(_run.Lineup.operatorIds.Contains("G9"));
            Assert.IsFalse(_run.Lineup.bossIds.Contains("G9"));
        }

        [Test]
        public void BeginningARunRejectsMiyako()
        {
            var miyako = _run.FindGirl("G9");
            Assert.IsNotNull(miyako);
            _run.BeginRun(miyako);
            Assert.IsFalse(_run.InRun);
        }

        [Test]
        public void LanternExchangeAndCurseStayRetired()
        {
            var combatHost = new GameObject("MiyakoDispatch");
            var combat = combatHost.AddComponent<KatanaCombatController>();
            Assert.IsNull(combat.HandlerFor("LanternExchange"));
            Object.DestroyImmediate(combatHost);

            var vitalsHost = new GameObject("MiyakoCurse");
            var vitals = vitalsHost.AddComponent<PlayerVitals>();
            vitals.AddCurseStack();
            vitals.ApplyCurseDamage(12f);
            Assert.AreEqual(0, vitals.CurseStacks);
            Object.DestroyImmediate(vitalsHost);

            _run.GrantSignature("LanternExchange");
            Assert.AreNotEqual("LanternExchange", _run.SignatureAbility);
            var snap = new HomeBaseSnapshot
            {
                signature = "LanternExchange",
                abilities = new[] { "CommandSweep", "LanternExchange" },
                levels = new[] { 1, 1 }
            };
            _run.RestoreHomeBaseState(snap);
            Assert.AreEqual("CommandSweep", _run.SignatureAbility);
        }

        [Test]
        public void CheckpointLinesMatchTheRestStops()
        {
            Assert.AreEqual("Already bleeding? Sit down. And stop looking at me like that.", MiyakoHealer.LineFor("S1-RC"));
            Assert.AreEqual("Hold still. I've patched up soldiers with more sense.", MiyakoHealer.LineFor("S2-RC"));
            Assert.AreEqual("You're still alive. Annoying, but convenient.", MiyakoHealer.LineFor("S3-RC"));
            Assert.AreEqual("Last one. Go and get her, then. Try not to make me do this again.", MiyakoHealer.LineFor("FINAL-RC"));
        }
    }
}
