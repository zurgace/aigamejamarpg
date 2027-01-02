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

        [SetUp]
        public void SetUp()
        {
            _cues.Clear();
            HitFeedback.OnHit += Record;
            var tuning = ScriptableObject.CreateInstance<CombatTuning>();
            _made.Add(tuning);
            _player = Make("HitTestPlayer").AddComponent<PlayerVitals>();
            _player.Configure(tuning);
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
        public void IgnoredAndEmptyHitsGiveNoFeedback()
        {
            var robot = MakeRobot();
            Assert.IsFalse(HitFeedback.Deliver(robot, Attack(_player.gameObject, 0f)));
            robot.LessonInvulnerable = true;
            Assert.IsFalse(HitFeedback.Deliver(robot, Attack(_player.gameObject, 5f)));
            Assert.AreEqual(0, _cues.Count);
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
        }

        [Test]
        public void FeedbackAssetsLoad()
        {
            Assert.IsNotNull(Resources.Load<Shader>(HitFlash.ShaderResource));
            var bank = Resources.Load<Game.Audio.AudioClipBank>("Audio/AudioClipBank");
            Assert.IsNotNull(bank);
            Assert.IsNotNull(bank.katanaLayerSub);
            Assert.IsTrue(HitFlash.IsTelegraphPart("TelegraphMarker"));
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

        static AttackInfo Attack(GameObject attacker, float damage)
        {
            return new AttackInfo { Attacker = attacker, Damage = damage, Telegraph = TelegraphKind.RedUnparryable };
        }
    }
}
