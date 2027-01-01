using Game.Combat;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Forwards hits on an unparented core or gauntlet to the owning boss.
    /// </summary>
    public class CombatHitRelay : MonoBehaviour, ICombatTarget
    {
        public MonoBehaviour owner;

        ICombatTarget Target => owner as ICombatTarget;

        public Transform Transform => Target != null ? Target.Transform : transform;
        public bool IsAlive => Target != null && Target.IsAlive;
        public bool IsBroken => Target != null && Target.IsBroken;
        public bool IsInvulnerable => Target == null || Target.IsInvulnerable;

        public void ReceiveAttack(in AttackInfo attack)
        {
            Target?.ReceiveAttack(attack);
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            Target?.ApplyPostureDamage(amount, source);
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            Target?.NotifyParried(result, defender);
        }
    }
}
