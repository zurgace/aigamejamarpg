using UnityEngine;

namespace Game.Combat
{
    public enum ContactResult
    {
        Perfect = 0,
        Normal = 1,
        Guard = 2,
        Hit = 3
    }

    /// <summary>
    /// Player-side contact authority. Audio and VFX for parry, guard and hit
    /// subscribe only to <see cref="OnParryResolved"/>.
    /// </summary>
    public class ParryResolver : MonoBehaviour
    {
        public static event System.Action<ContactResult, GameObject, GameObject, int> OnParryResolved;

        int _nextAttackId = 1;

        public int NextAttackId()
        {
            return _nextAttackId++;
        }

        public void Emit(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            OnParryResolved?.Invoke(result, attacker, defender, attackId);
        }

        public static ContactResult FromParry(ParryResult result)
        {
            return result switch
            {
                ParryResult.Perfect => ContactResult.Perfect,
                ParryResult.Normal => ContactResult.Normal,
                ParryResult.Guarded => ContactResult.Guard,
                _ => ContactResult.Hit
            };
        }
    }
}
