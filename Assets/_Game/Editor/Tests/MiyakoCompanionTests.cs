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
            if (RunState.Instance != null)
                Object.DestroyImmediate(RunState.Instance.gameObject);
            _host = new GameObject("MiyakoCompanionTest");
            _run = _host.AddComponent<RunState>();
            _run.ClaimInstance();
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
            string build = System.IO.File.ReadAllText("ProjectSettings/EditorBuildSettings.asset");
            Assert.IsFalse(build.Contains("Sector4_LanternWard"));
            Assert.IsTrue(build.Contains("Cradle_Chamber"));
            var lian = _run.FindGirl("G1");
            Assert.IsNotNull(lian);
            _run.BeginRun(lian);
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

            Assert.IsNull(typeof(PlayerVitals).GetProperty("CurseStacks"));
            Assert.IsNull(typeof(PlayerVitals).GetMethod("AddCurseStack"));
            Assert.IsNull(typeof(PlayerVitals).GetMethod("ApplyCurseDamage"));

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
            var slots = (string[])typeof(RunState).GetField("_equippedSlots", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_run);
            slots[1] = "LanternExchange";
            slots[2] = "LanternExchange";
            _run.RestoreHomeBaseState(snap);
            Assert.IsNull(_run.EquippedAbilityAt(1));
            Assert.IsNull(_run.EquippedAbilityAt(2));
        }

        [Test]
        public void RetiredSector4CheckpointsRemapToTheFinalStartOrHomeBase()
        {
            _run.RestoreCheckpoint("S4_CP2", "Sector4_LanternWard", new Vector3(0f, -49.1f, 158f));
            Assert.AreEqual("K1", _run.CheckpointId);
            Assert.AreEqual(GameFlow.HomeBaseScene, _run.CheckpointScene);

            _run.ClaimInstance();
            _run.MarkSectorDefeated("sector3");
            _run.RestoreCheckpoint("S4_CP0", "Sector4_LanternWard", new Vector3(0f, -47.1f, 4f));
            Assert.AreEqual("FINAL_START", _run.CheckpointId);
            Assert.AreEqual(GameFlow.FinalScene, _run.CheckpointScene);
            Assert.AreEqual(new Vector3(0f, 0.9f, -120.5f), _run.CheckpointPosition);
            Assert.AreEqual(GameFlow.FinalScene, RunState.RemapRetiredScene("Sector4_LanternWard"));
            Assert.AreEqual(GameFlow.FinalScene, GameFlow.RemapForLoad("Sector4_LanternWard"));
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
