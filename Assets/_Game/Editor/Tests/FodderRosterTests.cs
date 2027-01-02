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
            Assert.AreEqual(45f, FodderContent.CreateBoar().maxHp);
            Assert.AreEqual(45f, FodderContent.CreateBoar().maxPosture);
            Assert.AreEqual(30f, FodderContent.CreateHawk().maxHp);
            Assert.AreEqual(30f, FodderContent.CreateHawk().maxPosture);
            Assert.AreEqual(8, FodderContent.CreateDog().scrap);
            Assert.AreEqual(8, FodderContent.CreateBoar().scrap);
            Assert.AreEqual(8, FodderContent.CreateHawk().scrap);
            Assert.AreEqual(10, FodderContent.CreateSpider().scrap);
            Assert.AreEqual(3, (int)RobotKind.Dog);
            Assert.AreEqual(6, (int)RobotKind.Knight);
            Assert.AreEqual(7, (int)RobotKind.Boar);
            Assert.AreEqual(8, (int)RobotKind.Hawk);
            Assert.IsTrue(FodderContent.CreateBoar().moves[0].hits[0].parryable);
            Assert.IsTrue(FodderContent.CreateBoar().moves[0].hits[1].parryable);
            Assert.IsFalse(FodderContent.CreateBoar().moves[2].hits[0].parryable);
            Assert.IsTrue(FodderContent.CreateHawk().moves[0].hits[0].parryable);
            Assert.IsFalse(FodderContent.CreateHawk().moves[2].hits[0].parryable);
            Assert.GreaterOrEqual(FodderContent.CreateBoar().moves[0].hits[0].startupFrames, 20);
            Assert.GreaterOrEqual(FodderContent.CreateBoar().moves[2].hits[0].startupFrames, 48);
            Assert.GreaterOrEqual(FodderContent.CreateHawk().moves[2].hits[0].startupFrames, 48);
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

        [Test]
        public void BoarAndHawkIntroduceInS3S3AndKeepScrapTotals()
        {
            Assert.AreEqual(842, RouteTotal(false, true, false));
            Assert.AreEqual(937, RouteTotal(false, true, true));
            Assert.AreEqual(842, RouteTotal(true, true, false));
            Assert.AreEqual(937, RouteTotal(true, true, true));
            Assert.AreEqual(1032, RouteTotal(false, true, true) + 30 + 35 + 30);
            Assert.AreEqual(1062, RouteTotal(true, true, true) + 30 + 35 + 30 + 30);
            Assert.AreEqual(RouteTotal(false, false, false), RouteTotal(true, false, false));
            AssertSwapKeepsDrops(false);
            AssertSwapKeepsDrops(true);

            Game.Flow.BuildProfile.SetTargetForTests(false);
            var mvp = SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero);
            FodderRoster.Apply("S3_S3", mvp);
            Assert.AreEqual(RobotKind.Boar, mvp[0].slots[0].kind);
            Assert.AreEqual(RobotKind.Hawk, mvp[1].slots[1].kind);

            Game.Flow.BuildProfile.SetTargetForTests(true);
            var target = SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero);
            FodderRoster.Apply("S3_S3", target);
            Assert.AreEqual(RobotKind.Boar, target[0].slots[0].kind);
            Assert.AreEqual(RobotKind.Hawk, target[1].slots[1].kind);
            Assert.AreEqual(RobotKind.Dog, target[0].slots[1].kind);
            Game.Flow.BuildProfile.SetTargetForTests(false);
        }

        [Test]
        public void DisabledBoarRestoresTheV075Robot()
        {
            Game.Flow.BuildProfile.SetTargetForTests(false);
            bool previous = FodderRoster.BoarEnabled;
            FodderRoster.BoarEnabled = false;
            var waves = SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero);
            FodderRoster.Apply("S3_S3", waves);
            Assert.AreEqual(RobotKind.Striker, waves[0].slots[0].kind);
            FodderRoster.BoarEnabled = previous;
        }

        static int RouteTotal(bool target, bool designSector1Bonuses, bool caches)
        {
            Game.Flow.BuildProfile.SetTargetForTests(target);
            int total = 30;
            if (caches)
                total += 30 + 35 + 30;
            total += SquadScrap("S1", SquadTrigger.BuildS1(UnityEngine.Vector3.zero), designSector1Bonuses ? 10 : 18);
            total += SquadScrap("S2", SquadTrigger.BuildS2(UnityEngine.Vector3.zero), designSector1Bonuses ? 10 : 20);
            total += SquadScrap("S3", SquadTrigger.BuildS3(UnityEngine.Vector3.zero), 2);
            total += 80;
            total += SquadScrap("S2_S1", SquadTrigger.BuildS2MvpS1("S2_S1", UnityEngine.Vector3.zero), 7);
            total += SquadScrap("S2_S2", SquadTrigger.BuildS2MvpS2("S2_S2", UnityEngine.Vector3.zero), 8);
            total += 100;
            total += SquadScrap("S3_S1", SquadTrigger.BuildS3MvpS1("S3_S1", UnityEngine.Vector3.zero), 3);
            total += SquadScrap("S3_S2", SquadTrigger.BuildS3MvpS2("S3_S2", UnityEngine.Vector3.zero), 2);
            total += SquadScrap("S3_S3", SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero), 3);
            total += 120;
            total += SquadScrap("FINAL_P1", SquadTrigger.BuildFinalPatrol1("FINAL_P1", UnityEngine.Vector3.zero), 0);
            total += SquadScrap("FINAL_P2", SquadTrigger.BuildFinalPatrol2("FINAL_P2", UnityEngine.Vector3.zero), 0);
            total += SquadScrap("FINAL_S1", SquadTrigger.BuildFinalMvpS1("FINAL_S1", UnityEngine.Vector3.zero), 2);
            total += SquadScrap("FINAL_S2", SquadTrigger.BuildFinalMvpS2("FINAL_S2", UnityEngine.Vector3.zero), 7);
            Game.Flow.BuildProfile.SetTargetForTests(false);
            return total;
        }

        static int SquadScrap(string squadId, SquadWave[] waves, int bonus)
        {
            FodderRoster.Apply(squadId, waves);
            if (SquadDirector.IsNoRewardSquad(squadId))
                return 0;
            int scrap = FodderRoster.ClearBonus(squadId, bonus);
            foreach (var wave in waves)
            {
                foreach (var slot in wave.slots)
                {
                    var data = EnemyContentFactory.Create(slot.kind);
                    scrap += data != null ? data.scrap : 0;
                }
            }
            return scrap;
        }

        static void AssertSwapKeepsDrops(bool target)
        {
            Game.Flow.BuildProfile.SetTargetForTests(target);
            Assert.AreEqual(DropScrap("S3_S3", SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero), false),
                DropScrap("S3_S3", SquadTrigger.BuildS3MvpS3("S3_S3", UnityEngine.Vector3.zero), true));
            Assert.AreEqual(DropScrap("FINAL_S2", SquadTrigger.BuildFinalMvpS2("FINAL_S2", UnityEngine.Vector3.zero), false),
                DropScrap("FINAL_S2", SquadTrigger.BuildFinalMvpS2("FINAL_S2", UnityEngine.Vector3.zero), true));
            Game.Flow.BuildProfile.SetTargetForTests(false);
        }

        static int DropScrap(string squadId, SquadWave[] waves, bool apply)
        {
            if (apply)
                FodderRoster.Apply(squadId, waves);
            int scrap = 0;
            foreach (var wave in waves)
            {
                foreach (var slot in wave.slots)
                {
                    var data = EnemyContentFactory.Create(slot.kind);
                    scrap += data != null ? data.scrap : 0;
                }
            }
            return scrap;
        }
    }
}
