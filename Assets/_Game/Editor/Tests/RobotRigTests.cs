using System.Collections.Generic;
using Game.Data;
using Game.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class RobotRigTests
    {
        static readonly RobotKind[] Kinds =
        {
            RobotKind.Striker, RobotKind.Lancer, RobotKind.Gunner,
            RobotKind.Dog, RobotKind.Bear, RobotKind.Spider, RobotKind.Knight, RobotKind.Boar, RobotKind.Hawk
        };

        GameObject _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                Object.DestroyImmediate(_root);
        }

        static GameObject Load(RobotKind kind)
        {
            var robots = Resources.Load<RobotModelCatalog>("RobotModels");
            GameObject model = robots != null ? robots.Find(kind) : null;
            return model != null ? model : FodderModels.Load(kind);
        }

        [Test]
        public void EveryEnemyModelBindsAndFacesForward()
        {
            foreach (var kind in Kinds)
            {
                GameObject prefab = Load(kind);
                Assert.IsNotNull(prefab, kind.ToString());
                _root = new GameObject("RigTestRoot");
                var robot = _root.AddComponent<SquadRobot>();
                GameObject model = Object.Instantiate(prefab, _root.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;

                var bones = new Dictionary<string, Vector3>();
                foreach (var t in model.GetComponentsInChildren<Transform>())
                    bones[t.name.Replace("_", "").ToLowerInvariant()] = t.position;

                string left = First(bones, "leftupperleg", "frontleglupper", "leg1lupper", "winglupper");
                string right = First(bones, "rightupperleg", "frontlegrupper", "leg1rupper", "wingrupper");
                Assert.IsNotNull(left, "left limb");
                Assert.IsNotNull(right, "right limb");
                Assert.Less(bones[left].x, bones[right].x, "left limb should be on -X when facing +Z");

                string body = First(bones, "hips", "body");
                Assert.IsNotNull(body, "body");
                if (left != "leftupperleg")
                    Assert.Greater(bones["head"].z, bones[body].z, "head should point along +Z");

                var driver = RobotRigDriver.Attach(model, _root.transform, robot, kind);
                Assert.IsNotNull(driver, kind + " rig did not bind");
                Assert.IsTrue(driver.Poser.Bound);
                TearDown();
            }
        }

        [Test]
        public void UnknownRigIsLeftAlone()
        {
            var skeleton = new RigSkeleton(new[] { "Bone" }, new[] { -1 }, new[] { Vector3.up });
            foreach (var kind in Kinds)
                Assert.IsFalse(new RobotRigPoser(skeleton, kind).Bound, kind.ToString());
        }

        static string First(Dictionary<string, Vector3> bones, params string[] names)
        {
            foreach (var name in names)
            {
                if (bones.ContainsKey(name))
                    return name;
            }
            return null;
        }
    }
}
