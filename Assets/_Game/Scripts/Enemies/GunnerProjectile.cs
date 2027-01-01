using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    public class GunnerProjectile : MonoBehaviour
    {
        SquadRobot _owner;
        Vector3 _velocity;
        float _life;
        float _damage;
        float _posture;
        bool _reflected;
        bool _spent;

        public bool IsAlive => !_spent;

        public void Launch(SquadRobot owner, Vector3 direction, float speed, float lifetime, float damage, float posture)
        {
            _owner = owner;
            _velocity = direction.normalized * speed;
            _life = lifetime;
            _damage = damage;
            _posture = posture;
            transform.rotation = Quaternion.LookRotation(_velocity);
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

            if (Physics.Raycast(transform.position - _velocity.normalized * 0.2f, _velocity.normalized, out RaycastHit hit, _velocity.magnitude * dt + 0.25f, ~0, QueryTriggerInteraction.Collide))
            {
                if (_reflected)
                {
                    var robot = hit.collider.GetComponentInParent<SquadRobot>();
                    if (robot != null && robot == _owner)
                    {
                        robot.ReceiveReflectedShot(_damage * 2f);
                        Expire();
                        return;
                    }
                }

                var player = hit.collider.GetComponentInParent<PlayerVitals>();
                if (player != null && !_reflected)
                {
                    ResolvePlayer(player);
                    return;
                }

                if (hit.collider.GetComponentInParent<PlayerVitals>() == null && hit.collider.GetComponentInParent<SquadRobot>() == null)
                    Expire();
            }
        }

        void ResolvePlayer(PlayerVitals player)
        {
            var info = new AttackInfo
            {
                Attacker = _owner != null ? _owner.gameObject : gameObject,
                Damage = _damage,
                PostureDamage = _posture,
                Telegraph = TelegraphKind.WhiteParryable,
                HitPoint = transform.position,
                HitDirection = _velocity.normalized
            };

            // Evaluate through the player so a perfect parry can reflect.
            player.ReceiveAttack(info);
            var combat = player.GetComponent<KatanaCombatController>();
            string result = combat != null ? combat.LastCombatEvent : "Hit";
            if (result == "Perfect parry")
            {
                _reflected = true;
                Vector3 back = _owner != null ? (_owner.transform.position - transform.position) : -_velocity;
                back.y = 0f;
                _velocity = back.normalized * 18f;
                _life = 2f;
                return;
            }

            Expire();
        }

        public void Expire()
        {
            if (_spent)
                return;
            _spent = true;
            _owner?.NotifyProjectileEnded(this);
            Destroy(gameObject);
        }
    }
}
