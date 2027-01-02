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

        static RigSkeleton BipedSkeleton()
        {
            var names = new List<string> { "Hips", "Spine", "Chest", "Neck", "Head" };
            var parents = new List<int> { -1, 0, 1, 2, 3 };
            var rest = new List<Vector3>
            {
                new Vector3(0f, 1.15f, 0f), new Vector3(0f, 1.25f, 0f), new Vector3(0f, 1.4f, 0f),
                new Vector3(0f, 1.6f, 0f), new Vector3(0f, 1.7f, 0f)
            };
            for (int i = 0; i < 2; i++)
            {
                string side = i == 0 ? "Left" : "Right";
                float x = i == 0 ? -1f : 1f;
                int n = names.Count;
                names.AddRange(new[] { side + "UpperArm", side + "LowerArm", side + "Hand", side + "UpperLeg", side + "LowerLeg", side + "Foot" });
                parents.AddRange(new[] { 2, n, n + 1, 0, n + 3, n + 4 });
                rest.AddRange(new[]
                {
                    new Vector3(0.16f * x, 1.52f, 0f), new Vector3(0.29f * x, 1.32f, 0f), new Vector3(0.42f * x, 1.12f, 0f),
                    new Vector3(0.11f * x, 1.1f, 0f), new Vector3(0.14f * x, 0.66f, 0.03f), new Vector3(0.17f * x, 0.2f, 0f)
                });
            }
            return new RigSkeleton(names.ToArray(), parents.ToArray(), rest.ToArray());
        }

        [Test]
        public void StrikerKeepsBothHandsOnTheSword()
        {
            var s = BipedSkeleton();
            var poser = new RobotRigPoser(s, RobotKind.Striker);
            Assert.IsTrue(poser.TwoHanded);

            float Play(RigInput input, int frames, int from = 0, int until = -1)
            {
                float swept = 0f;
                for (int f = from; f < (until < 0 ? frames : until); f++)
                {
                    input.Phase = f / (float)frames;
                    Vector3 before = poser.BladeDirection;
                    poser.Step(input, 1f / 60f);
                    swept += Vector3.Angle(before, poser.BladeDirection);
                    Vector3 lower = poser.GripPoint - poser.BladeDirection * RobotWeaponLayout.SwordGripSpacing;
                    Assert.Less(Vector3.Distance(poser.FistPoint(1), poser.GripPoint), 0.01f, input.State + " right hand");
                    Assert.Less(Vector3.Distance(poser.FistPoint(0), lower), 0.01f, input.State + " " + input.HitId + " left hand");
                }
                return swept;
            }

            Play(new RigInput { State = RobotState.Chase }, 30);
            Play(new RigInput { State = RobotState.Chase, Velocity = new Vector3(2f, 0f, 0f) }, 40);
            Play(new RigInput { State = RobotState.Chase, Velocity = new Vector3(0f, 0f, 3.5f) }, 40);
            foreach (var move in EnemyContentFactory.CreateStriker().moves)
            {
                foreach (var hit in move.hits)
                {
                    var input = new RigInput { State = RobotState.Telegraph, MoveId = move.id, HitId = hit.id };
                    int held = hit.startupFrames * 3 / 4;
                    Play(input, hit.startupFrames, 0, held);
                    float swept = Play(input, hit.startupFrames, held);
                    input.State = RobotState.Attack;
                    swept += Play(input, hit.activeFrames);
                    Assert.Greater(swept, 90f, hit.id + " should swing through a wide arc");
                    input.State = RobotState.Recovery;
                    Play(input, hit.recoveryFrames);
                }
            }
            Play(new RigInput { State = RobotState.Recovery, Staggered = true }, 24);
            Play(new RigInput { State = RobotState.Flinch }, 14);
            Play(new RigInput { State = RobotState.Broken }, 60);
            Play(new RigInput { State = RobotState.Shutdown }, 60);
        }

        [Test]
        public void BipedsStandUprightBetweenAttacks()
        {
            foreach (var kind in new[] { RobotKind.Striker, RobotKind.Lancer, RobotKind.Gunner, RobotKind.Knight })
            {
                var s = BipedSkeleton();
                var poser = new RobotRigPoser(s, kind);
                Assert.IsTrue(poser.Bound, kind.ToString());
                var idle = new RigInput { State = RobotState.Chase };
                for (int f = 0; f < 60; f++)
                    poser.Step(idle, 1f / 60f);

                Assert.AreEqual(1.15f, s.Pos[0].y, 0.03f, kind + " hips should stay at standing height");
                foreach (var side in new[] { "Left", "Right" })
                {
                    int foot = s.Find(side + "Foot");
                    Vector3 a = s.Pos[foot - 2], b = s.Pos[foot - 1], c = s.Pos[foot];
                    Assert.Less(Vector3.Angle(b - a, c - b), 15f, kind + " " + side + " knee should be nearly straight");
                    Assert.AreEqual(s.RestPos[foot].y, c.y, 0.01f, kind + " " + side + " foot should stay planted");
                }

                string move = kind == RobotKind.Striker ? "low_sweep" : "long_thrust";
                var attack = new RigInput { State = RobotState.Telegraph, MoveId = move, HitId = move, Phase = 0.8f };
                for (int f = 0; f < 60; f++)
                    poser.Step(attack, 1f / 60f);
                Assert.Less(s.Pos[0].y, 1.0f, kind + " should still crouch into an attack");
                for (int f = 0; f < 90; f++)
                    poser.Step(idle, 1f / 60f);
                Assert.AreEqual(1.15f, s.Pos[0].y, 0.03f, kind + " should stand back up after an attack");
            }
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

                if (kind == RobotKind.Striker)
                {
                    var grip = _root.transform.Find("ShardlineGrip");
                    Assert.IsNotNull(grip, "two-handed grip");
                    Transform blade = loadout.Weapon;
                    Vector3 along = grip.InverseTransformPoint(blade.position);
                    Assert.Less(new Vector2(along.x, along.y).magnitude, 0.01f, "blade should line up with the grip");
                }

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
