using UnityEngine;

namespace Game.Combat
{
    public enum PlayerAttackResult
    {
        Hit = 0,
        Blocked = 1,
        Armored = 2
    }

    public enum CloakChange
    {
        Cloaking = 0,
        Revealing = 1,
        Visible = 2,
        ForcedReveal = 3
    }

    /// <summary>
    /// Shared combat events from GDD v0.5.3. Audio and VFX subscribe here.
    /// </summary>
    public static class CombatEvents
    {
        static int _nextAttackId = 1;

        public static event System.Action<PlayerAttackResult, GameObject, int> OnPlayerAttackResolved;
        public static event System.Action<GameObject, int, TelegraphKind> OnEnemyAttackStarted;
        public static event System.Action<GameObject, int> OnEnemyAttackActive;
        public static event System.Action<GameObject, CloakChange> OnEnemyCloakChanged;
        public static event System.Action<GameObject, int, int> OnTitanGrowthStarted;
        public static event System.Action<GameObject> OnTitanCoreAbsorbed;
        public static event System.Action<GameObject, int> OnTitanGrowthEnded;
        public static event System.Action<GameObject, int> OnGiantPunchWindupStarted;
        public static event System.Action<GameObject, int> OnGiantPunchSlowMoStarted;
        public static event System.Action<GameObject, bool> OnTitanGauntletLanded;
        public static event System.Action<string> OnEnergyRingWarning;
        public static event System.Action<string> OnEnergyRingActivated;
        public static event System.Action<string> OnEnergyRingDeactivated;
        public static event System.Action<string> OnEnergyRingPassBy;
        public static event System.Action<string, int, string> OnScrapIntake;
        public static event System.Action<string, string> OnBossGearTearStarted;
        public static event System.Action<string, string> OnBossGearTear;
        public static event System.Action<string, bool> OnBossStrippedState;
        public static event System.Action<string, string> OnBossGearAcquired;
        public static event System.Action<string, bool> OnBossGearTearEnded;
        public static event System.Action<string, int> OnBossRewardsGranted;
        public static event System.Action<string, string, int> OnAbilityAcquired;
        public static event System.Action<string, int> OnAbilityUsed;

        public static void RaiseAbilityUsed(string abilityId, int slot)
        {
            OnAbilityUsed?.Invoke(abilityId, slot);
        }
        public static event System.Action<GameObject, string> OnIrisStateChanged;
        public static event System.Action Anim_WallRunStep;
        public static event System.Action OnCliffDiveStarted;
        public static event System.Action OnSelfCatch;
        public static event System.Action OnSelfCatchLanded;
        public static event System.Action<GameObject, string> OnKaedeAudio;

        public static int NextAttackId()
        {
            return _nextAttackId++;
        }

        public static void RaisePlayerAttack(PlayerAttackResult result, GameObject target, int attackId)
        {
            OnPlayerAttackResolved?.Invoke(result, target, attackId);
        }

        public static void RaiseEnemyAttackStarted(GameObject enemy, int attackId, TelegraphKind telegraphColor)
        {
            OnEnemyAttackStarted?.Invoke(enemy, attackId, telegraphColor);
        }

        public static void RaiseEnemyAttackActive(GameObject enemy, int attackId)
        {
            OnEnemyAttackActive?.Invoke(enemy, attackId);
        }

        public static void RaiseEnemyCloakChanged(GameObject enemy, CloakChange change)
        {
            OnEnemyCloakChanged?.Invoke(enemy, change);
        }

        public static void RaiseTitanGrowthStarted(GameObject boss, int fromPhase, int toPhase) =>
            OnTitanGrowthStarted?.Invoke(boss, fromPhase, toPhase);

        public static void RaiseTitanCoreAbsorbed(GameObject boss) =>
            OnTitanCoreAbsorbed?.Invoke(boss);

        public static void RaiseTitanGrowthEnded(GameObject boss, int phase) =>
            OnTitanGrowthEnded?.Invoke(boss, phase);

        public static void RaiseGiantPunchWindupStarted(GameObject boss, int attackId) =>
            OnGiantPunchWindupStarted?.Invoke(boss, attackId);

        public static void RaiseGiantPunchSlowMoStarted(GameObject boss, int attackId) =>
            OnGiantPunchSlowMoStarted?.Invoke(boss, attackId);

        public static void RaiseTitanGauntletLanded(GameObject boss, bool forced) =>
            OnTitanGauntletLanded?.Invoke(boss, forced);

        public static void RaiseEnergyRingWarning(string ringId) => OnEnergyRingWarning?.Invoke(ringId);
        public static void RaiseEnergyRingActivated(string ringId) => OnEnergyRingActivated?.Invoke(ringId);
        public static void RaiseEnergyRingDeactivated(string ringId) => OnEnergyRingDeactivated?.Invoke(ringId);
        public static void RaiseEnergyRingPassBy(string ringId) => OnEnergyRingPassBy?.Invoke(ringId);
        public static void RaiseScrapIntake(string sourceId, int amount, string kind) =>
            OnScrapIntake?.Invoke(sourceId, amount, kind);
        public static void RaiseBossGearTearStarted(string bossId, string gearId) =>
            OnBossGearTearStarted?.Invoke(bossId, gearId);
        public static void RaiseBossGearTear(string bossId, string gearId) =>
            OnBossGearTear?.Invoke(bossId, gearId);
        public static void RaiseBossStrippedState(string bossId, bool stripped) =>
            OnBossStrippedState?.Invoke(bossId, stripped);
        public static void RaiseBossGearAcquired(string bossId, string gearId) =>
            OnBossGearAcquired?.Invoke(bossId, gearId);
        public static void RaiseBossGearTearEnded(string bossId, bool skipped) =>
            OnBossGearTearEnded?.Invoke(bossId, skipped);
        public static void RaiseBossRewardsGranted(string bossId, int scrap) =>
            OnBossRewardsGranted?.Invoke(bossId, scrap);
        public static void RaiseAbilityAcquired(string abilityId, string girlId, int slot) =>
            OnAbilityAcquired?.Invoke(abilityId, girlId, slot);
        public static void RaiseIrisStateChanged(GameObject boss, string state) =>
            OnIrisStateChanged?.Invoke(boss, state);
        public static void RaiseWallRunStep() => Anim_WallRunStep?.Invoke();
        public static void RaiseCliffDiveStarted() => OnCliffDiveStarted?.Invoke();
        public static void RaiseSelfCatch() => OnSelfCatch?.Invoke();
        public static void RaiseSelfCatchLanded() => OnSelfCatchLanded?.Invoke();
        public static void RaiseKaedeAudio(GameObject boss, string cue) =>
            OnKaedeAudio?.Invoke(boss, cue);
    }
}
