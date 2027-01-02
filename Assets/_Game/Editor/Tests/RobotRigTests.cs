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

        [Test]
        public void EveryFodderModelHasItsOwnMaterial()
        {
            foreach (var kind in FodderModels.Kinds)
            {
                Material material = FodderModels.LoadMaterial(kind);
                Assert.IsNotNull(material, kind.ToString());
                Assert.IsNotNull(material.GetTexture("_BaseMap"), kind + " base map");
            }
            var robots = Resources.Load<RobotModelCatalog>("RobotModels");
            Assert.IsNotNull(robots.propMaterial);
            Assert.IsNotNull(robots.glowMaterial);
            Assert.IsNotNull(robots.cloakMaterial);
        }

        [Test]
        public void RobotsCarryWeaponsAndKeepTheirColours()
        {
            var robots = Resources.Load<RobotModelCatalog>("RobotModels");
            foreach (var kind in new[] { RobotKind.Striker, RobotKind.Lancer, RobotKind.Gunner })
            {
                _root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                _root.transform.position = new Vector3(0f, 0.9f, 0f);
                var robot = _root.AddComponent<SquadRobot>();
                robot.Configure(null, EnemyContentFactory.Create(kind), "RigTest", null, 3, null);
                Assert.IsTrue(RobotSquadVisual.Attach(_root, kind));
                var loadout = _root.GetComponent<RobotLoadout>();
                Assert.IsNotNull(loadout, kind.ToString());
                Assert.IsNotNull(loadout.Weapon, kind + " weapon");

                var body = _root.GetComponentInChildren<SkinnedMeshRenderer>();
                Assert.AreSame(robots.FindMaterial(kind), body.sharedMaterial);
                var block = new MaterialPropertyBlock();
                body.GetPropertyBlock(block);
                Assert.IsFalse(block.HasColor("_BaseColor"), kind + " body should not be tinted");

                Assert.AreEqual(kind == RobotKind.Gunner, loadout.TryGetMuzzle(out Vector3 muzzle));
                if (kind == RobotKind.Gunner)
                    Assert.That(muzzle.y, Is.InRange(0.8f, 1.8f));
                TearDown();
            }
        }

        [Test]
        public void LowFodderHurtboxesReachTheBasicSwing()
        {
            // KatanaCombatController.TryHit: capsule centre 0.9 m + 1.0 m, radius 0.7 m.
            const float swingBottom = 0.9f + 1.0f - 0.7f;
            foreach (var kind in FodderModels.Kinds)
            {
                _root = new GameObject("RigTestRoot");
                var robot = _root.AddComponent<SquadRobot>();
                var fodder = _root.AddComponent<FodderBehaviour>();
                robot.Configure(null, FodderContent.Create(kind), "RigTest", null, 1, null);
                fodder.Bind(robot, 0f);
                robot.BindFodder(fodder);
                var hurt = _root.transform.Find("Hurtbox").GetComponent<Collider>();
                hurt.enabled = true;
                Physics.SyncTransforms();
                Assert.Greater(hurt.bounds.max.y, swingBottom + 0.5f, kind.ToString());
                if (kind == RobotKind.Spider)
                    Assert.IsFalse(fodder.Perched, "a Spider without an anchor stays on the floor");
                TearDown();
            }
        }

        [Test]
        public void FodderHitsMeasureFromThePlayersFeet()
        {
            _root = new GameObject("RigTestRoot");
            var player = new GameObject("RigTestPlayer");
            try
            {
                var body = player.AddComponent<CharacterController>();
                body.height = 1.8f;
                body.center = Vector3.zero;
                player.transform.position = new Vector3(0f, 0.9f, 1f);
                var robot = _root.AddComponent<SquadRobot>();
                var fodder = _root.AddComponent<FodderBehaviour>();
                var data = FodderContent.CreateDog();
                robot.Configure(null, data, "RigTest", player.transform, 1, null);
                fodder.Bind(robot, 0f);
                robot.BindFodder(fodder);
                var rush = data.moves[2].hits[0];
                Assert.IsTrue(fodder.TryHit(rush), "a grounded player is hit by Low rush");
                player.transform.position += Vector3.up;
                Assert.IsFalse(fodder.TryHit(rush), "a jumping player clears Low rush");
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }

        [Test]
        public void FloorTelegraphsCoverCirclesAndLanes()
        {
            float length;
            var lancer = EnemyContentFactory.CreateLancer();
            foreach (var move in lancer.moves)
                Assert.IsTrue(EnemyFloorTelegraph.Covers(move.id, move.hits[0], out length), move.id);
            var hawk = FodderContent.CreateHawk();
            Assert.IsTrue(EnemyFloorTelegraph.Covers(hawk.moves[0].id, hawk.moves[0].hits[0], out length));
            Assert.AreEqual(7f, length);
            Assert.IsFalse(EnemyFloorTelegraph.Covers(hawk.moves[1].id, hawk.moves[1].hits[0], out length));
        }

        [Test]
        public void TravellingAttacksStopWhereTheSpecSays()
        {
            Assert.AreEqual(3.2f, FodderBehaviour.PlanTravel("dog_pounce", "dog_pounce", 4f), 0.001f);
            Assert.AreEqual(5f, FodderBehaviour.PlanTravel("dog_pounce", "dog_pounce", 9f), 0.001f);
            Assert.AreEqual(6f, FodderBehaviour.PlanTravel("boar_pass", "boar_pass_1", 4f), 0.001f);
            Assert.AreEqual(4f, FodderBehaviour.PlanTravel("boar_pass", "boar_pass_2", 4f), 0.001f);
            Assert.AreEqual(8f, FodderBehaviour.PlanTravel("bear_charge", "bear_charge", 4f), 0.001f);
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
