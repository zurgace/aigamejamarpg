using System.Collections.Generic;
using Game.Bosses;
using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class HitFeedbackTests
    {
        readonly List<HitFeedbackCue> _cues = new List<HitFeedbackCue>();
        readonly List<Object> _made = new List<Object>();
        PlayerVitals _player;
        CombatTuning _tuning;

        [SetUp]
        public void SetUp()
        {
            _cues.Clear();
            HitFeedback.OnHit += Record;
            _tuning = ScriptableObject.CreateInstance<CombatTuning>();
            _made.Add(_tuning);
            _player = Make("HitTestPlayer").AddComponent<PlayerVitals>();
            _player.Configure(_tuning);
        }

        [TearDown]
        public void TearDown()
        {
            HitFeedback.OnHit -= Record;
            foreach (var made in _made)
            {
                if (made != null)
                    Object.DestroyImmediate(made);
            }
            _made.Clear();
            foreach (var flyer in Object.FindObjectsByType<SparkFlyer>())
                Object.DestroyImmediate(flyer.gameObject);
        }

        [Test]
        public void LandedHitLagsAttackerAndFlashesMob()
        {
            var robot = MakeRobot();
            Assert.IsTrue(HitFeedback.Deliver(robot, Attack(_player.gameObject, 5f)));
            Assert.AreEqual(1, _cues.Count);
            Assert.AreSame(_player.gameObject, _cues[0].Attacker);
            Assert.AreSame(robot.gameObject, _cues[0].Victim);
            Assert.AreEqual(HitFeedback.LightLag, _cues[0].HitLagSeconds);
            Assert.IsTrue(_cues[0].BodyFlash);
            Assert.IsFalse(_cues[0].ScreenFlash);
        }

        [Test]
        public void HeavierHitsLagLonger()
        {
            Assert.Greater(HitFeedback.LagFor(AttackCategory.ReversedTide), HitFeedback.LagFor(AttackCategory.Light));
            Assert.Greater(HitFeedback.LagFor(AttackCategory.Heavy), HitFeedback.LagFor(AttackCategory.ReversedTide));
        }

        [Test]
        public void PlayerHitAddsScreenFlash()
        {
            var robot = MakeRobot();
            Assert.IsTrue(_player.TryReceiveHit(Attack(robot.gameObject, 5f)));
            Assert.AreEqual(1, _cues.Count);
            Assert.IsTrue(_cues[0].VictimIsPlayer);
            Assert.IsTrue(_cues[0].BodyFlash);
            Assert.IsTrue(_cues[0].ScreenFlash);
            Assert.AreEqual(HitFeedback.PlayerHurtLag, _cues[0].HitLagSeconds);
        }

        [Test]
        public void DodgedHitGivesNoFeedback()
        {
            var robot = MakeRobot();
            _player.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, true);
            Assert.IsFalse(_player.TryReceiveHit(Attack(robot.gameObject, 5f)));
            Assert.AreEqual(0, _cues.Count);

            _player.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, false);
            Assert.IsTrue(_player.TryReceiveHit(Attack(robot.gameObject, 5f)));
            Assert.AreEqual(1, _cues.Count);
        }

        [Test]
        public void BigHitOnPlayerLagsLonger()
        {
            var robot = MakeRobot();
            _player.TryReceiveHit(Attack(robot.gameObject, HitFeedback.PlayerHeavyHurtDamage));
            Assert.IsTrue(_cues[0].Heavy);
            Assert.AreEqual(HitFeedback.PlayerHeavyHurtLag, _cues[0].HitLagSeconds);
        }

        [TestCase(0.05f, "Perfect parry")]
        [TestCase(0.15f, "Parry")]
        public void ParriedHitGivesNoFeedback(float elapsed, string expected)
        {
            var combat = AddCombatAfterVitals();
            var robot = MakeRobotInFront();
            SetField(combat, "_parryWindowActive", true);
            SetField(combat, "_parryElapsed", elapsed);

            Assert.IsFalse(_player.TryReceiveHit(Parryable(robot.gameObject)));
            Assert.AreEqual(expected, combat.LastCombatEvent);
            Assert.AreEqual(_player.MaxHp, _player.Hp);
            Assert.AreEqual(0, _cues.Count);
        }

        [Test]
        public void GuardedHitGivesNoFeedback()
        {
            var combat = AddCombatAfterVitals();
            var robot = MakeRobotInFront();
            typeof(KatanaCombatController).GetProperty("IsGuarding").SetValue(combat, true);

            Assert.IsFalse(_player.TryReceiveHit(Parryable(robot.gameObject)));
            Assert.AreEqual("Guard", combat.LastCombatEvent);
            Assert.AreEqual(_player.MaxHp, _player.Hp);
            Assert.AreEqual(0, _cues.Count);

            // Red attacks go through a guard and still play the hit package.
            Assert.IsTrue(_player.TryReceiveHit(Attack(robot.gameObject, 5f)));
            Assert.AreEqual(1, _cues.Count);
        }

        [Test]
        public void IgnoredAndEmptyHitsGiveNoFeedback()
        {
            var robot = MakeRobot();
            Assert.IsFalse(HitFeedback.Deliver(robot, Attack(_player.gameObject, 0f)));
            Assert.IsFalse(robot.LastHitBlocked);
            robot.LessonInvulnerable = true;
            Assert.IsFalse(HitFeedback.Deliver(robot, Attack(_player.gameObject, 5f)));
            Assert.IsTrue(robot.LastHitBlocked);
            Assert.AreEqual(0, _cues.Count);
        }

        [Test]
        public void LiveRedTelegraphIsNotFlashedOver()
        {
            var robot = MakeRobotInFront();
            robot.ForcedMoveId = "lunging_stab";
            var director = Make("HitTestDirector").AddComponent<SquadDirector>();
            robot.Configure(director, robot.Data, "HitTest", _player.transform, 3, null);
            for (int i = 0; i < 200 && robot.State != RobotState.Attack; i++)
                robot.TickCombat();
            Assert.AreEqual(RobotState.Attack, robot.State);
            Assert.AreEqual(TelegraphKind.RedUnparryable, robot.CurrentTelegraph);

            _cues.Clear();
            Assert.IsTrue(HitFeedback.Deliver(robot, Attack(_player.gameObject, 1f)));
            Assert.AreEqual(1, _cues.Count);
            Assert.IsFalse(_cues[0].BodyFlash);
            Assert.Greater(_cues[0].HitLagSeconds, 0f);
        }

        [Test]
        public void ProjectileHitDoesNotLagItsOwner()
        {
            var robot = MakeRobot();
            var shot = Attack(robot.gameObject, 5f);
            shot.Remote = true;
            _player.TryReceiveHit(shot);
            Assert.AreEqual(1, _cues.Count);
            Assert.AreEqual(0f, _cues[0].HitLagSeconds);
            Assert.IsTrue(_cues[0].ScreenFlash);
        }

        [Test]
        public void FodderStillDiesAtZeroHp()
        {
            var robot = MakeRobot();
            Assert.IsTrue(HitFeedback.Deliver(robot, Attack(_player.gameObject, 999f)));
            Assert.IsFalse(robot.IsAlive);
            Assert.IsFalse(HitFeedback.Deliver(robot, Attack(_player.gameObject, 5f)));
            Assert.AreEqual(1, _cues.Count);
        }

        [Test]
        public void BossStillNeedsDeathblow()
        {
            var boss = Make("HitTestBoss").AddComponent<KaedeBossController>();
            boss.Configure(null, null);
            Assert.IsFalse(HitFeedback.Deliver(boss, Attack(_player.gameObject, 5f)), "Intro is invulnerable");
            boss.ApplyPostureDamage(999f, null);
            Assert.IsTrue(HitFeedback.Deliver(boss, Attack(_player.gameObject, 999f)));
            Assert.AreEqual(0f, boss.Hp);
            Assert.IsTrue(boss.IsAlive);
            Assert.IsFalse(_cues[0].BodyFlash);
            Assert.IsTrue(boss.CanReceiveDeathblow);
        }

        [Test]
        public void ScreenFlashIsShortAndRateLimited()
        {
            Assert.AreEqual(PlayerHitScreenFlash.PeakAlpha, PlayerHitScreenFlash.AlphaAt(0f));
            Assert.AreEqual(0f, PlayerHitScreenFlash.AlphaAt(PlayerHitScreenFlash.Duration));
            Assert.Greater(PlayerHitScreenFlash.MinInterval, 1f / 3f);
            Assert.Less(PlayerHitScreenFlash.ShapeAt(0f, 0f), PlayerHitScreenFlash.ShapeAt(1f, 1f));
        }

        [Test]
        public void FeedbackAssetsLoad()
        {
            Assert.IsNotNull(Resources.Load<Shader>(HitFlash.ShaderResource));
            Assert.IsTrue(HitFlash.IsTelegraphPart("TelegraphMarker"));
            Assert.IsTrue(HitFlash.CanFlash(2000));
            Assert.IsFalse(HitFlash.CanFlash(2980));
        }

        [Test]
        public void RumbleIsBoundedAndEndsSilent()
        {
            float[] samples = Game.Audio.HitRumble.Generate(11);
            float peak = 0f;
            foreach (float sample in samples)
                peak = Mathf.Max(peak, Mathf.Abs(sample));
            Assert.AreEqual(Game.Audio.HitRumble.Peak, peak, 0.001f);
            Assert.AreEqual(0f, samples[samples.Length - 1], 0.0001f);
        }

        [Test]
        public void StandInSwingIsMovingAtContact()
        {
            var windUp = new Vector3(0f, -20f, 0f);
            var finish = new Vector3(0f, 20f, 0f);
            float contact = PlaceholderSwing.Pose(Vector3.zero, windUp, finish, 0.12f, 0.10f, 0.08f, 0.22f).y;
            float later = PlaceholderSwing.Pose(Vector3.zero, windUp, finish, 0.15f, 0.10f, 0.08f, 0.22f).y;
            Assert.That(contact, Is.InRange(-19f, 19f));
            Assert.Greater(later, contact);
            Assert.AreEqual(0f, PlaceholderSwing.Pose(Vector3.zero, windUp, finish, 0.40f, 0.10f, 0.08f, 0.22f).y, 0.01f);
        }

        void Record(HitFeedbackCue cue)
        {
            _cues.Add(cue);
        }

        GameObject Make(string name)
        {
            var go = new GameObject(name);
            _made.Add(go);
            return go;
        }

        SquadRobot MakeRobot()
        {
            var data = EnemyContentFactory.CreateLancer();
            _made.Add(data);
            var robot = Make("HitTestRobot").AddComponent<SquadRobot>();
            robot.Configure(null, data, "HitTest", _player.transform, 1, null);
            for (int i = 0; i < 60 && robot.IsInvulnerable; i++)
                robot.TickCombat();
            Assert.IsFalse(robot.IsInvulnerable);
            return robot;
        }

        SquadRobot MakeRobotInFront()
        {
            var robot = MakeRobot();
            robot.transform.position = new Vector3(0f, 0f, 1.5f);
            robot.transform.rotation = Quaternion.LookRotation(Vector3.back);
            return robot;
        }

        /// <summary>Same order as the spawners: vitals wake before combat exists.</summary>
        KatanaCombatController AddCombatAfterVitals()
        {
            var combat = _player.gameObject.AddComponent<KatanaCombatController>();
            combat.Configure(_tuning);
            return combat;
        }

        static void SetField(object target, string field, object value)
        {
            target.GetType().GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(target, value);
        }

        static AttackInfo Parryable(GameObject attacker)
        {
            var attack = Attack(attacker, 5f);
            attack.Telegraph = TelegraphKind.WhiteParryable;
            return attack;
        }

        static AttackInfo Attack(GameObject attacker, float damage)
        {
            return new AttackInfo { Attacker = attacker, Damage = damage, Telegraph = TelegraphKind.RedUnparryable };
        }
    }
}
