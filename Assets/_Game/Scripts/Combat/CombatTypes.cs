using UnityEngine;

namespace Game.Combat
{
    public enum TelegraphKind
    {
        None = 0,
        WhiteParryable = 1,
        RedUnparryable = 2
    }

    public enum ParryResult
    {
        None = 0,
        Perfect = 1,
        Normal = 2,
        Guarded = 3,
        Hit = 4,
        Dodged = 5
    }

    public struct AttackInfo
    {
        public GameObject Attacker;
        public float Damage;
        public float PostureDamage;
        public TelegraphKind Telegraph;
        public Vector3 HitPoint;
        public Vector3 HitDirection;
        public int AttackId;
        public bool CanBeParried => Telegraph != TelegraphKind.RedUnparryable;
    }

    public interface ICombatTarget
    {
        Transform Transform { get; }
        bool IsAlive { get; }
        bool IsBroken { get; }
        bool IsInvulnerable { get; }
        void ReceiveAttack(in AttackInfo attack);
        void ApplyPostureDamage(float amount, GameObject source);
        void NotifyParried(ParryResult result, GameObject defender);
    }

    /// <summary>
    /// Boss status the combat HUD can draw. Optional members default so a new boss only needs the bars.
    /// </summary>
    public interface IBossHud
    {
        bool IsAlive { get; }
        string DisplayName { get; }
        int Phase { get; }
        int Segment { get; }
        float Hp { get; }
        float MaxHp { get; }
        float Posture { get; }
        float MaxPosture { get; }
        TelegraphKind CurrentTelegraph { get; }
        int PerfectParryCount => 0;
        string LastBanter => "";
        bool NameplateVisible => false;
        bool SpectacleActive => false;
        string SpectaclePrompt => "";
        string NameplateSuffix => "";
    }

    public interface IDeathblowTarget
    {
        bool CanReceiveDeathblow { get; }
        Transform Transform { get; }
        void ReceiveDeathblow(GameObject attacker);
        void BeginDeathblowLock(GameObject attacker) { }
        void EndDeathblowLock() { }
        bool ForcedBreak => false;
        Transform DeathblowAnchor => Transform;
    }

    /// <summary>
    /// Sector 2 slot fight. Iris, Rhea and Noa share this lookup.
    /// </summary>
    public interface ISector2Boss : ICombatTarget, IDeathblowTarget
    {
        new Transform Transform { get; }
        Game.Data.GirlData Girl { get; }
        bool ForcedBreak { get; }
        bool IsArmored { get; }
        bool LastDeathblowWasFinal { get; }
        int Segment { get; }
        int Phase { get; }
        float Hp { get; }
        float MaxHp { get; }
        string DisplayName { get; }
        float LockOnReleaseDistance { get; }
        void RetryEncounter();
    }

    public static class Sector2BossLookup
    {
        public static ISector2Boss Find()
        {
            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>())
            {
                if (behaviour is ISector2Boss boss)
                    return boss;
            }
            return null;
        }
    }
}
