using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    public class ConductorProjectile : MonoBehaviour
    {
        public bool Lance { get; private set; }
        public bool Reflected => _reflected;

        ConductorBossController _owner;
        Transform _player;
        Vector3 _velocity;
        float _speed;
        float _damage;
        float _posture;
        int _attackId;
        float _life = 3f;
        bool _reflected;
        bool _spent;
        bool _homing = true;

        public void Launch(ConductorBossController owner, Transform player, Vector3 direction, float speed, float damage, float posture, int attackId, bool lance)
        {
            _owner = owner;
            _player = player;
            _speed = speed;
            _damage = damage;
            _posture = posture;
            _attackId = attackId;
            Lance = lance;
            _homing = !lance;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
                direction = Vector3.forward;
            _velocity = direction.normalized * speed;
            _life = lance ? 40f / speed : 3f;
        }

        public void Reflect(Transform target)
        {
            _reflected = true;
            _player = target;
            _speed = 18f;
            _damage *= 2f;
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

            if (_player != null && _homing)
            {
                Vector3 target = _player.position + Vector3.up;
                Vector3 to = target - transform.position;
                float dist = to.magnitude;
                if (!_reflected && dist <= 6f)
                    _homing = false;
                else if (dist > 0.01f)
                    _velocity = Vector3.Lerp(_velocity, to.normalized * _speed, 0.12f);
            }

            transform.position += _velocity.normalized * _speed * dt;
            if (_velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(_velocity);

            if (_player == null)
                return;
            Vector3 hitPoint = _player.position + Vector3.up;
            float radius = Lance ? 0.7f : 0.45f;
            if (Vector3.Distance(transform.position, hitPoint) > radius + 0.4f)
                return;

            if (_reflected)
            {
                _owner?.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = _damage,
                    PostureDamage = 0f,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = transform.position,
                    HitDirection = _velocity.normalized,
                    AttackId = _attackId
                });
                _owner?.NotifyReflectedHit();
                Expire();
                return;
            }

            var combat = _player.GetComponent<KatanaCombatController>();
            var vitals = _player.GetComponent<PlayerVitals>();
            var info = new AttackInfo
            {
                Attacker = _owner != null ? _owner.gameObject : gameObject,
                Damage = _damage,
                PostureDamage = _posture,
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
                _owner?.NotifyProjectileContact(this, result);
                return;
            }

            vitals?.ReceiveAttack(info);
            Expire();
        }
    }
}
