using Game.Flow;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class HomeBaseWalletTests
    {
        GameObject _host;
        RunState _run;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("HomeBaseWalletTest");
            _run = _host.AddComponent<RunState>();
            _run.ClearRun();
        }

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
                Object.DestroyImmediate(_host);
        }

        [Test]
        public void FreshRunStartsWithEmptyWallet()
        {
            Assert.AreEqual(0, _run.ScrapWallet);
            Assert.AreEqual(0, _run.Xp);
        }

        [Test]
        public void AddXpCreditsWalletBeforeLevelCap()
        {
            _run.AddXp(30);
            Assert.AreEqual(30, _run.Xp);
            Assert.AreEqual(30, _run.ScrapWallet);
            _run.AddXp(8);
            _run.AddXp(7);
            _run.AddXp(0);
            Assert.AreEqual(45, _run.Xp);
            Assert.AreEqual(45, _run.ScrapWallet);

            _run.AddXp(2000);
            int walletAtCap = _run.ScrapWallet;
            int xpAtCap = _run.Xp;
            Assert.AreEqual(10, _run.Level);
            _run.AddXp(12);
            Assert.AreEqual(xpAtCap + 12, _run.Xp);
            Assert.AreEqual(walletAtCap + 12, _run.ScrapWallet);
        }

        [Test]
        public void SpendLeavesXpAndRejectsInvalidCosts()
        {
            _run.AddXp(218);
            Assert.IsTrue(_run.TrySpendWallet(100));
            Assert.AreEqual(118, _run.ScrapWallet);
            Assert.AreEqual(218, _run.Xp);
            Assert.IsFalse(_run.TrySpendWallet(200));
            Assert.IsFalse(_run.TrySpendWallet(-4));
            Assert.AreEqual(118, _run.ScrapWallet);
            Assert.AreEqual(218, _run.Xp);
        }

        [Test]
        public void RefineSpendsChargeOnlyAndCapsAtThree()
        {
            _run.GrantSignature("CommandSweep");
            _run.GrantRefinementCharge("sector1_boss");
            int wallet = _run.ScrapWallet;
            int xp = _run.Xp;
            Assert.IsTrue(_run.TryRefineAbility("CommandSweep"));
            Assert.AreEqual(2, _run.AbilityLevel("CommandSweep"));
            Assert.AreEqual(0, _run.RefinementCharges);
            Assert.AreEqual(wallet, _run.ScrapWallet);
            Assert.AreEqual(xp, _run.Xp);
            Assert.AreEqual(1.2f, _run.AbilityMultiplier("CommandSweep"));

            _run.GrantRefinementCharge("sector2_boss");
            Assert.IsTrue(_run.TryRefineAbility("CommandSweep"));
            Assert.AreEqual(3, _run.AbilityLevel("CommandSweep"));
            Assert.AreEqual(1.4f, _run.AbilityMultiplier("CommandSweep"));
            _run.GrantRefinementCharge("sector3_boss");
            Assert.IsFalse(_run.TryRefineAbility("CommandSweep"));
            Assert.AreEqual(1, _run.RefinementCharges);
            Assert.AreEqual(3, _run.AbilityLevel("CommandSweep"));
        }

        [Test]
        public void SnapshotRestoreDoesNotDoubleWallet()
        {
            _run.AddXp(80);
            _run.GrantSignature("FoundryPiston");
            var snap = _run.CaptureHomeBaseState();
            _run.RestoreHomeBaseState(snap);
            Assert.AreEqual(80, _run.ScrapWallet);
            Assert.AreEqual(80, _run.Xp);
            Assert.AreEqual(1, _run.OwnedAbilityCount);
            Assert.AreEqual("FoundryPiston", _run.OwnedAbilityAt(0));
        }

        [Test]
        public void ClearRunResetsWallet()
        {
            _run.AddXp(40);
            _run.ClearRun();
            Assert.AreEqual(0, _run.ScrapWallet);
            Assert.AreEqual(0, _run.Xp);
        }

        [Test]
        public void DuplicateRewardsDoNotCreditTwice()
        {
            Assert.IsTrue(_run.CreditScrap("robot_a", 8));
            Assert.IsFalse(_run.CreditScrap("robot_a", 8));
            Assert.IsTrue(_run.CollectCache("home_starter", 30));
            Assert.IsFalse(_run.CollectCache("home_starter", 30));
            _run.MarkSquadCleared("S1");
            Assert.IsTrue(_run.SquadCleared("S1"));
            _run.MarkSquadCleared("S1");
            Assert.AreEqual(38, _run.ScrapWallet);
            Assert.AreEqual(38, _run.Xp);
        }

        [Test]
        public void SquadClearBonusCreditsOnce()
        {
            Assert.IsTrue(_run.TryCreditSquadClear("S1", 7));
            Assert.IsFalse(_run.TryCreditSquadClear("S1", 7));
            Assert.AreEqual(7, _run.ScrapWallet);
            Assert.AreEqual(7, _run.Xp);
            Assert.IsTrue(_run.SquadCleared("S1"));
        }

        [Test]
        public void RetryKeepsWalletAndSpentBalance()
        {
            _run.AddXp(218);
            Assert.IsTrue(_run.TrySpendWallet(100));
            var player = new GameObject("RetryWalletPlayer");
            player.AddComponent<CharacterController>();
            player.AddComponent<Game.Input.GameInputReader>();
            var motor = player.AddComponent<Game.Player.ThirdPersonPlayerController>();
            motor.RetryNow();
            Assert.AreEqual(118, _run.ScrapWallet);
            Assert.AreEqual(218, _run.Xp);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void BeginRunResetsWallet()
        {
            _run.AddXp(80);
            _run.GrantSignature("CommandSweep");
            var girl = ScriptableObject.CreateInstance<Game.Data.GirlData>();
            girl.id = "G1";
            girl.displayName = "Lian";
            _run.BeginRun(girl);
            Assert.AreEqual(0, _run.ScrapWallet);
            Assert.AreEqual(0, _run.Xp);
            Assert.AreEqual(0, _run.OwnedAbilityCount);
            Object.DestroyImmediate(girl);
        }
    }
}
