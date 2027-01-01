using Game.Bosses;
using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Phase 2 Foundry steam vent. Warning 1.20 s, active 1.00 s, then 3.00 s idle.
    /// </summary>
    public class FoundryVent : MonoBehaviour
    {
        public static bool AnyWarning
        {
            get
            {
                foreach (var vent in FindObjectsByType<FoundryVent>())
                {
                    if (vent != null && vent._warning)
                        return true;
                }
                return false;
            }
        }

        float _clock;
        bool _warning;
        bool _active;
        bool _hit;
        Renderer _renderer;

        void Awake()
        {
            _renderer = GetComponent<Renderer>();
        }

        void Update()
        {
            var rhea = FindAnyObjectByType<RheaBossController>();
            bool phase2 = rhea != null && rhea.IsAlive && rhea.Phase >= 2 && !rhea.IsBroken;
            if (!phase2)
            {
                _clock = 0f;
                SetState(false, false);
                return;
            }

            _clock += Time.deltaTime;
            if (_clock < 3f)
                SetState(false, false);
            else if (_clock < 4.2f)
                SetState(true, false);
            else if (_clock < 5.2f)
            {
                if (!_active)
                    _hit = false;
                SetState(false, true);
                HurtPlayer();
            }
            else if (_clock >= 8.2f)
                _clock = 3f;
            else
                SetState(false, false);
        }

        void SetState(bool warning, bool active)
        {
            _warning = warning;
            _active = active;
            if (_renderer == null)
                return;
            _renderer.material.color = active ? new Color(0.88f, 0.25f, 0.18f) : warning ? new Color(0.95f, 0.45f, 0.2f) : new Color(0.35f, 0.36f, 0.38f);
        }

        void HurtPlayer()
        {
            if (_hit)
                return;
            var player = FindAnyObjectByType<PlayerVitals>();
            if (player == null || !player.IsAlive)
                return;
            Vector3 delta = player.transform.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude > 2.2f)
                return;
            _hit = true;
            player.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = 10f,
                PostureDamage = 15f,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = player.transform.position,
                HitDirection = delta.sqrMagnitude > 0.01f ? delta.normalized : Vector3.forward,
                AttackId = CombatEvents.NextAttackId()
            });
        }
    }
}
