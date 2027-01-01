using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Sector 3 traversal energy ring. 4 m radius, 4.0 s cycle.
    /// </summary>
    public class EnergyRing : MonoBehaviour
    {
        float _timer;
        bool _hit;

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= 4f)
            {
                _timer = 0f;
                _hit = false;
            }

            var renderer = GetComponent<Renderer>();
            bool warning = _timer >= 2f && _timer < 3.2f;
            bool active = _timer >= 3.2f && _timer < 4f;
            if (renderer != null)
                renderer.material.color = active || warning ? new Color(0.88f, 0.16f, 0.18f) : new Color(0.14f, 0.14f, 0.16f);

            if (!active || _hit)
                return;
            var player = FindAnyObjectByType<PlayerVitals>();
            if (player == null)
                return;
            Vector3 flat = player.transform.position - transform.position;
            flat.y = 0f;
            if (flat.magnitude > 4f || player.transform.position.y > transform.position.y + 3f)
                return;
            var motor = player.GetComponent<ThirdPersonPlayerController>();
            if (motor != null && motor.IsInvulnerable)
                return;
            _hit = true;
            player.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = 10f,
                PostureDamage = 15f,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = player.transform.position,
                HitDirection = flat.normalized
            });
        }
    }
}
