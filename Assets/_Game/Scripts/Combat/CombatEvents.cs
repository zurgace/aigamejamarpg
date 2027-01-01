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
    }
}
