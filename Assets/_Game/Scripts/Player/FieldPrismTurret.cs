using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Vela field prism. One turret, six shots over six seconds.
    /// </summary>
    public class FieldPrismTurret : MonoBehaviour
    {
        public KatanaCombatController owner;
        public float scale = 1f;
        float _life = 6f;
        float _shot;
        float _hp = 20f;

        void Update()
        {
            _life -= Time.deltaTime;
            _shot -= Time.deltaTime;
            if (_shot <= 0f)
            {
                _shot = 1f;
                Fire();
            }
            if (_life <= 0f || _hp <= 0f)
                Destroy(gameObject);
        }

        void Fire()
        {
            ICombatTarget best = null;
            float bestDist = 10f;
            foreach (var hit in Physics.OverlapSphere(transform.position, 10f))
            {
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive || (owner != null && target.Transform == owner.transform))
                    continue;
                float dist = Vector3.Distance(transform.position, target.Transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = target;
                }
            }
            if (best == null)
                return;
            best.ReceiveAttack(new AttackInfo
            {
                Attacker = owner != null ? owner.gameObject : gameObject,
                Damage = 4f * scale,
                PostureDamage = 3f * scale,
                Telegraph = TelegraphKind.None,
                HitPoint = best.Transform.position,
                HitDirection = (best.Transform.position - transform.position).normalized,
                StolenAbility = true,
                Remote = true
            });
        }
    }
}
