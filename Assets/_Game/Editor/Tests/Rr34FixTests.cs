using Game.Flow;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class Rr34FixTests
    {
        [Test]
        public void RefusedAbilityDoesNotArmReversedTideOrTheGap()
        {
            var go = new GameObject("Rr34Ability");
            var combat = go.AddComponent<KatanaCombatController>();
            combat.DebugStartAbility("FoldstepDraw", 0);
            Assert.AreEqual(0f, combat.QuickDrawBuffer);
            Assert.AreEqual(0f, combat.AbilityGap);
            Assert.IsNull(combat.ActiveAbility);
            Assert.AreEqual("Ability refused", combat.LastCombatEvent);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void RetryClearsSignatureStateAndTurret()
        {
            var go = new GameObject("Rr34Retry");
            var combat = go.AddComponent<KatanaCombatController>();
            combat.DebugArmRetryState();
            combat.ResetForRetry();
            Assert.AreEqual(0f, combat.AbilityGap);
            Assert.IsNull(combat.ActiveAbility);
            Assert.IsFalse(combat.HasTurret);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void BeginRunAndClearRunDropTraversalFlags()
        {
            PlayerResources.InJumpQuest = true;
            PlayerResources.WallRunTrial = true;
            var host = new GameObject("Rr34Run");
            var run = host.AddComponent<RunState>();
            run.ClearRun();
            Assert.IsFalse(PlayerResources.InJumpQuest);
            Assert.IsFalse(PlayerResources.WallRunTrial);

            PlayerResources.InJumpQuest = true;
            PlayerResources.WallRunTrial = true;
            PlayerResources.ClearTraversalFlags();
            Assert.IsFalse(PlayerResources.InJumpQuest);
            Assert.IsFalse(PlayerResources.WallRunTrial);
            Object.DestroyImmediate(host);
        }
    }
}
