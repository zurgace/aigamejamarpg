using Game.Bosses;
using Game.Combat;
using Game.Data;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class DeathblowPromptTests
    {
        [Test]
        public void BrokenIrisGetsDeathblowPrompt()
        {
            AssertPrompt(CreateIris());
        }

        [Test]
        public void BrokenKaedeGetsDeathblowPrompt()
        {
            AssertPrompt(CreateKaede());
        }

        static void AssertPrompt(IDeathblowTarget boss)
        {
            var player = new GameObject("DeathblowTestPlayer");
            player.transform.position = boss.Transform.position + Vector3.back * 1.2f;
            var katana = player.AddComponent<KatanaCombatController>();
            var tuning = ScriptableObject.CreateInstance<CombatTuning>();
            katana.Configure(tuning);
            katana.RefreshDeathblowPrompt();
            Assert.IsTrue(boss.CanReceiveDeathblow, boss.Transform.name + " should be broken");
            Assert.IsTrue(katana.DeathblowPromptVisible, boss.Transform.name + " should show a deathblow prompt");
            Assert.AreSame(boss, katana.CurrentDeathblowTarget);
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(boss.Transform.gameObject);
            Object.DestroyImmediate(tuning);
        }

        static IrisBossController CreateIris()
        {
            var go = new GameObject("IrisDeathblowTest");
            go.transform.position = new Vector3(0f, 0.9f, 0f);
            var iris = go.AddComponent<IrisBossController>();
            iris.Configure(null, null, null, Vector3.zero);
            iris.ApplyPostureDamage(999f, null);
            CombatRegistry.Register(iris);
            return iris;
        }

        static KaedeBossController CreateKaede()
        {
            var go = new GameObject("KaedeDeathblowTest");
            go.transform.position = new Vector3(0f, 0.9f, 0f);
            var kaede = go.AddComponent<KaedeBossController>();
            kaede.Configure(null, null);
            kaede.ApplyPostureDamage(999f, null);
            CombatRegistry.Register(kaede);
            return kaede;
        }
    }
}
