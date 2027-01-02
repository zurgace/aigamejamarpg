using Game.Data;
using Game.Enemies;
using Game.Flow;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class FinalPatrolTests
    {
        [Test]
        public void PatrolWavesMatchTheRosterInBothBuilds()
        {
            AssertPatrol(false);
            AssertPatrol(true);
            BuildProfile.SetTargetForTests(false);
        }

        [Test]
        public void CheckpointRanksIncreaseAlongTheFinalApproach()
        {
            Assert.Less(RunState.CheckpointRank("FINAL_START"), RunState.CheckpointRank("FINAL_P_MID"));
            Assert.Less(RunState.CheckpointRank("FINAL_P_MID"), RunState.CheckpointRank("FINAL_APPROACH"));
            Assert.Less(RunState.CheckpointRank("FINAL_APPROACH"), RunState.CheckpointRank("FINAL_FA1"));
            Assert.Less(RunState.CheckpointRank("FINAL_FA1"), RunState.CheckpointRank("FINAL_FA2"));
            Assert.Less(RunState.CheckpointRank("FINAL_FA2"), RunState.CheckpointRank("FINAL_GATE"));
        }

        static void AssertPatrol(bool target)
        {
            BuildProfile.SetTargetForTests(target);
            var p1 = SquadTrigger.BuildFinalPatrol1("FINAL_P1", Vector3.zero);
            var p2 = SquadTrigger.BuildFinalPatrol2("FINAL_P2", Vector3.zero);
            Assert.AreEqual(2, p1.Length);
            Assert.AreEqual(5, p1[0].slots.Length);
            Assert.AreEqual(4, p1[1].slots.Length);
            Assert.AreEqual(WaveTrigger.OnArenaTrigger, p1[0].trigger);
            Assert.AreEqual(WaveTrigger.OnWaveCleared, p1[1].trigger);
            Assert.AreEqual(2, p1[0].maxAttackers);
            Assert.AreEqual(30, p1[0].minGapFrames);
            FodderRoster.Apply("FINAL_P1", p1);
            FodderRoster.Apply("FINAL_P2", p2);
            Assert.AreEqual(RobotKind.Dog, p1[0].slots[0].kind);
            Assert.AreEqual(RobotKind.Striker, p1[0].slots[1].kind);
            Assert.AreEqual(RobotKind.Gunner, p1[0].slots[4].kind);
            Assert.AreEqual(RobotKind.Spider, p1[1].slots[0].kind);
            Assert.AreEqual(RobotKind.Knight, p1[1].slots[1].kind);
            Assert.AreEqual(RobotKind.Dog, p1[1].slots[2].kind);
            Assert.AreEqual(RobotKind.Bear, p2[0].slots[0].kind);
            Assert.AreEqual(RobotKind.Dog, p2[0].slots[1].kind);
            Assert.AreEqual(RobotKind.Boar, p2[1].slots[0].kind);
            Assert.AreEqual(RobotKind.Hawk, p2[1].slots[1].kind);
            Assert.AreEqual(RobotKind.Dog, p2[1].slots[2].kind);
            Assert.AreEqual(RobotKind.Striker, p2[1].slots[3].kind);
            Assert.AreEqual(0, FodderRoster.ClearBonus("FINAL_P1", 10));
            Assert.AreEqual(0, FodderRoster.ClearBonus("FINAL_P2", 10));
            Assert.IsTrue(SquadDirector.IsNoRewardSquad("FINAL_P1"));
            Assert.IsFalse(SquadDirector.IsNoRewardSquad("FINAL_S1"));

            bool dog = FodderRoster.DogEnabled;
            FodderRoster.DogEnabled = false;
            var disabled = SquadTrigger.BuildFinalPatrol1("FINAL_P1", Vector3.zero);
            FodderRoster.Apply("FINAL_P1", disabled);
            Assert.AreEqual(RobotKind.Striker, disabled[0].slots[0].kind);
            FodderRoster.DogEnabled = dog;
        }
    }
}
