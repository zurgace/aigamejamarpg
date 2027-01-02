using UnityEngine;

namespace Game.Combat
{
    public enum TelegraphKind
    {
        None = 0,
        WhiteParryable = 1,
        RedUnparryable = 2,
        HealGlow = 3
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

    public enum AttackCategory
    {
        Light = 0,
        Heavy = 1,
        Plunge = 2,
        Signature = 3,
        ReversedTide = 4,
        Reflected = 5,
        DashStrike = 6,
        AerialLight = 7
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
        public bool StolenAbility;
        public AttackCategory Category;
        /// <summary>Delivered by a projectile or turret, so the owner gets no hit lag.</summary>
        public bool Remote;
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
        new bool ForcedBreak { get; }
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

    /// <summary>
    /// Live combat targets. Bosses and enemies join in OnEnable and leave in OnDisable
    /// so combat, HUD and lock-on never scan every MonoBehaviour.
    /// </summary>
    public static class CombatRegistry
    {
        static readonly System.Collections.Generic.List<IDeathblowTarget> Deathblow = new System.Collections.Generic.List<IDeathblowTarget>(16);
        static readonly System.Collections.Generic.List<IBossHud> Bosses = new System.Collections.Generic.List<IBossHud>(8);
        static readonly System.Collections.Generic.List<ISector2Boss> Sector2 = new System.Collections.Generic.List<ISector2Boss>(4);

        public static System.Collections.Generic.IReadOnlyList<IDeathblowTarget> DeathblowTargets => Deathblow;
        public static System.Collections.Generic.IReadOnlyList<IBossHud> BossHuds => Bosses;
        public static System.Collections.Generic.IReadOnlyList<ISector2Boss> Sector2Bosses => Sector2;

        public static void Register(MonoBehaviour behaviour)
        {
            if (behaviour is IDeathblowTarget deathblow)
                Add(Deathblow, deathblow);
            if (behaviour is IBossHud boss)
                Add(Bosses, boss);
            if (behaviour is ISector2Boss sector2)
                Add(Sector2, sector2);
        }

        public static void Unregister(MonoBehaviour behaviour)
        {
            if (behaviour is IDeathblowTarget deathblow)
                Deathblow.Remove(deathblow);
            if (behaviour is IBossHud boss)
                Bosses.Remove(boss);
            if (behaviour is ISector2Boss sector2)
                Sector2.Remove(sector2);
        }

        public static bool IsLive(object target)
        {
            if (target == null)
                return false;
            if (target is Object unityObject)
                return unityObject != null;
            return true;
        }

        static void Add<T>(System.Collections.Generic.List<T> list, T item)
        {
            if (!list.Contains(item))
                list.Add(item);
        }
    }

    public static class Sector2BossLookup
    {
        public static ISector2Boss Find()
        {
            var bosses = CombatRegistry.Sector2Bosses;
            for (int i = 0; i < bosses.Count; i++)
            {
                var boss = bosses[i];
                if (CombatRegistry.IsLive(boss))
                    return boss;
            }
            return null;
        }
    }
}
