using Game.Data;
using Game.Enemies;
using NUnit.Framework;

namespace Game.Tests
{
    public class FodderRosterTests
    {
        [Test]
        public void NewKindsKeepTheirOwnStats()
        {
            Assert.AreEqual(30f, FodderContent.CreateDog().maxHp);
            Assert.AreEqual(60f, FodderContent.CreateBear().maxHp);
            Assert.AreEqual(35f, FodderContent.CreateSpider().maxHp);
            Assert.AreEqual(50f, FodderContent.CreateKnight().maxHp);
            Assert.AreEqual(8, FodderContent.CreateDog().scrap);
            Assert.AreEqual(10, FodderContent.CreateSpider().scrap);
            Assert.AreEqual(3, (int)RobotKind.Dog);
            Assert.AreEqual(6, (int)RobotKind.Knight);
        }

        [Test]
        public void MissingKindDoesNotBecomeAStriker()
        {
            Assert.IsNull(EnemyContentFactory.Create((RobotKind)99));
        }

        [Test]
        public void MvpSubstitutionsKeepSlotIds()
        {
            var waves = SquadTrigger.BuildS2MvpS1("S2_S1", UnityEngine.Vector3.zero);
            string before = waves[1].slots[0].slotId;
            FodderRoster.Apply("S2_S1", waves);
            Assert.AreEqual("S2_S1_Striker_C", before);
            Assert.AreEqual(before, waves[1].slots[0].slotId);
            Assert.AreEqual(RobotKind.Dog, waves[1].slots[0].kind);
            Assert.AreEqual(RobotKind.Striker, waves[1].slots[0].originalKind);
        }

        [Test]
        public void DisabledDogRestoresTheOriginalSlot()
        {
            bool previous = FodderRoster.DogEnabled;
            FodderRoster.DogEnabled = false;
            var waves = SquadTrigger.BuildS2MvpS1("S2_S1", UnityEngine.Vector3.zero);
            FodderRoster.Apply("S2_S1", waves);
            Assert.AreEqual(RobotKind.Striker, waves[1].slots[0].kind);
            FodderRoster.DogEnabled = previous;
        }

        [Test]
        public void JumpQuestSpiderStaysDisabled()
        {
            Assert.IsFalse(FodderRoster.JumpQuestSpiderEnabled);
        }
    }
}
