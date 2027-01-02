using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Target Heptarch missile. A perfect parry reflects it; a normal parry or guard destroys it.
    /// </summary>
    public class HeptarchMissile : MonoBehaviour
    {
        HeptarchBossController _owner;
        Transform _player;
        Vector3 _velocity;
        float _speed = 14f;
        float _life = 4f;
        int _attackId;
        bool _reflected;
        bool _spent;
        bool _homing = true;

        public bool Spent => _spent;

        public void Launch(HeptarchBossController owner, Transform player, Vector3 direction, int attackId)
        {
            _owner = owner;
            _player = player;
            _attackId = attackId;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
                direction = Vector3.forward;
            _velocity = direction.normalized * _speed;
        }

        public void Tick(float dt)
        {
            if (_spent)
                return;
            _life -= dt;
            if (_life <= 0f)
            {
                Expire();
                return;
            }

            Transform goal = _reflected && _owner != null ? _owner.transform : _player;
            if (goal != null && _homing)
            {
                Vector3 to = goal.position + Vector3.up - transform.position;
                float dist = to.magnitude;
                if (!_reflected && dist <= 6f)
                    _homing = false;
                else if (dist > 0.01f)
                    _velocity = Vector3.Lerp(_velocity, to.normalized * _speed, 0.12f);
            }

            transform.position += _velocity.normalized * _speed * dt;
            if (_velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(_velocity);

            if (_reflected)
            {
                if (_owner != null && Vector3.Distance(transform.position, _owner.transform.position) < 2.4f)
                {
                    _owner.ReceiveAttack(new AttackInfo
                    {
                        Attacker = gameObject,
                        Damage = 20f,
                        PostureDamage = 0f,
                        Telegraph = TelegraphKind.WhiteParryable,
                        HitPoint = transform.position,
                        HitDirection = _velocity.normalized,
                        AttackId = _attackId
                    });
                    Expire();
                }
                return;
            }

            if (_player == null || Vector3.Distance(transform.position, _player.position + Vector3.up) > 1.1f)
                return;

            var combat = _player.GetComponent<KatanaCombatController>();
            var vitals = _player.GetComponent<PlayerVitals>();
            var info = new AttackInfo
            {
                Attacker = _owner != null ? _owner.gameObject : gameObject,
                Damage = 10f,
                PostureDamage = 12f,
                Telegraph = TelegraphKind.WhiteParryable,
                HitPoint = transform.position,
                HitDirection = _velocity.normalized,
                AttackId = _attackId,
                Remote = true
            };
            ParryResult result = combat != null ? combat.EvaluateIncomingAttack(info) : ParryResult.Hit;
            if (result == ParryResult.Dodged)
                return;
            if (result == ParryResult.Perfect || result == ParryResult.Normal || result == ParryResult.Guarded)
            {
                vitals?.GetComponent<ParryResolver>()?.Emit(ParryResolver.FromParry(result), _owner != null ? _owner.gameObject : gameObject, _player.gameObject, _attackId);
                _owner?.NotifyMissileContact(this, result);
                return;
            }
            vitals?.ReceiveAttack(info);
            Expire();
        }

        public void Reflect()
        {
            _reflected = true;
            _speed = 18f;
            _homing = true;
            _life = 3f;
        }

        public void Expire()
        {
            if (_spent)
                return;
            _spent = true;
            Destroy(gameObject);
        }
    }
}
