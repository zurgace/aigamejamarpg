using Game.Greybox;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class CradleEntranceTests
    {
        [Test]
        public void PlayerCanWalkFromFinalGateToFightLine()
        {
            GreyboxPlay.RingWalls("CradleWall_", 20f, 8f);
            CradleChamberBootstrap.ShowWalls();

            var entrance = GameObject.Find("CradleWall_12");
            Assert.IsTrue(entrance == null || !entrance.activeInHierarchy, "CradleWall_12 must not block the entrance");

            Vector3 from = new Vector3(0f, 0.9f, -22f);
            Vector3 to = new Vector3(0f, 0.9f, -18.5f);
            Vector3 delta = to - from;
            bool blocked = Physics.CapsuleCast(
                from + Vector3.up * 0.4f,
                from + Vector3.up * 1.4f,
                0.35f,
                delta.normalized,
                out RaycastHit hit,
                delta.magnitude);
            Assert.IsFalse(blocked, blocked ? "Blocked by " + hit.collider.name : "");

            for (int i = 0; i < 24; i++)
            {
                var wall = GameObject.Find("CradleWall_" + i);
                if (wall != null)
                    Object.DestroyImmediate(wall);
            }
        }
    }
}
