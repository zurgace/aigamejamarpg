using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Sector 3 traversal energy ring. 4 m radius, 4.0 s cycle.
    /// Starts idle, then 1.2 s warning, 0.8 s active, 2.0 s idle.
    /// </summary>
    public class EnergyRing : MonoBehaviour
    {
        public string ringId;

        float _timer;
        bool _hit;
        bool _warned;
        bool _activated;
        bool _passed;

        void Awake()
        {
            if (string.IsNullOrEmpty(ringId))
                ringId = gameObject.name;
        }

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= 4f)
            {
                if (_activated)
                    CombatEvents.RaiseEnergyRingDeactivated(ringId);
                _timer = 0f;
                _hit = false;
                _warned = false;
                _activated = false;
                _passed = false;
            }

            var renderer = GetComponent<Renderer>();
            bool warning = _timer >= 2f && _timer < 3.2f;
            bool active = _timer >= 3.2f && _timer < 4f;
            if (renderer != null)
                renderer.material.color = active || warning ? new Color(0.88f, 0.16f, 0.18f) : new Color(0.14f, 0.14f, 0.16f);

            if (warning && !_warned)
            {
                _warned = true;
                CombatEvents.RaiseEnergyRingWarning(ringId);
            }

            if (active && !_activated)
            {
                _activated = true;
                CombatEvents.RaiseEnergyRingActivated(ringId);
            }

            var player = FindAnyObjectByType<PlayerVitals>();
            if (player == null)
                return;

            Vector3 flat = player.transform.position - transform.position;
            flat.y = 0f;
            if (active && !_passed && flat.magnitude <= 5.5f && flat.magnitude > 4f)
            {
                _passed = true;
                CombatEvents.RaiseEnergyRingPassBy(ringId);
            }

            if (!active || _hit)
                return;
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

        void OnDisable()
        {
            if (_activated)
                CombatEvents.RaiseEnergyRingDeactivated(ringId);
            _activated = false;
        }
    }
}
