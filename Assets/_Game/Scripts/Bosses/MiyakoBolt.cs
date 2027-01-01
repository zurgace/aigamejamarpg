using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    public class MiyakoBolt : MonoBehaviour
    {
        MiyakoBossController _owner;
        Transform _player;
        Vector3 _velocity;
        float _life = 2.2f;
        bool _wave;
        bool _spent;
        public bool Spent => _spent;
        public int AttackId { get; private set; }

        public void Launch(MiyakoBossController owner, Transform player, Vector3 direction, float speed, bool wave, int attackId)
        {
            _owner = owner;
            _player = player;
            _wave = wave;
            AttackId = attackId;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
                direction = Vector3.forward;
            _velocity = direction.normalized * speed;
            _life = wave ? 20f / speed : 24f / speed;
        }

        public void Tick(float dt)
        {
            if (_spent)
                return;
            _life -= dt;
            transform.position += _velocity * dt;
            if (_life <= 0f)
            {
                Expire();
                return;
            }
            if (_player == null)
                return;
            float radius = _wave ? 1.6f : 0.8f;
            if (Vector3.Distance(transform.position, _player.position + Vector3.up) > radius)
                return;
            if (_wave)
            {
                var combat = _player.GetComponent<KatanaCombatController>();
                var info = new AttackInfo
                {
                    Attacker = _owner != null ? _owner.gameObject : gameObject,
                    Damage = 14f,
                    PostureDamage = 20f,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = transform.position,
                    HitDirection = _velocity.normalized,
                    AttackId = AttackId
                };
                ParryResult result = combat != null ? combat.EvaluateIncomingAttack(info) : ParryResult.Hit;
                if (result == ParryResult.Dodged)
                    return;
                if (result == ParryResult.Perfect)
                {
                    _owner?.NotifyParried(ParryResult.Perfect, _player.gameObject);
                    Expire();
                    return;
                }
                if (result == ParryResult.Normal || result == ParryResult.Guarded)
                {
                    Expire();
                    return;
                }
            }
            _owner?.NotifyBoltHit(this, _wave);
            Expire();
        }

        void Expire()
        {
            if (_spent)
                return;
            _spent = true;
            Destroy(gameObject);
        }
    }
}
