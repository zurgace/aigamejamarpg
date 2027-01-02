using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class SignatureDispatchTests
    {
        [Test]
        public void EachAbilityHasItsOwnHandler()
        {
            var go = new GameObject("SignatureDispatch");
            var combat = go.AddComponent<KatanaCombatController>();
            string[] ids =
            {
                "CommandSweep", "WheelstepRhythm", "PocketAstrolabe", "FoldstepDraw", "SecondStep",
                "FoundryPiston", "CatchlineDraw", "FieldPrism"
            };
            foreach (string id in ids)
                Assert.AreEqual(id, combat.HandlerFor(id));
            Assert.IsNull(combat.HandlerFor("ReversedTide"));
            Assert.IsNull(combat.HandlerFor("LanternExchange"));
            Object.DestroyImmediate(go);
        }
    }
}
