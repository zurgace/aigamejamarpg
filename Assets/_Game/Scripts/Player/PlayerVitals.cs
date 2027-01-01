using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Player
{
    public class PlayerVitals : MonoBehaviour, ICombatTarget
    {
        [SerializeField] CombatTuning tuning;

        public Transform Transform => transform;
        public bool IsAlive => _hp > 0f;
        public bool IsBroken => IsStaggered;
        public bool IsInvulnerable => _invulnerabilityFlags != 0;

        [System.Flags]
        public enum InvulnerabilitySource
        {
            None = 0,
            Dash = 1 << 0,
            Deathblow = 1 << 1,
            Respawn = 1 << 2
        }
        public bool IsStaggered { get; private set; }
        public bool IsGuarding { get; set; }
        public float Hp => _hp;
        public float MaxHp => tuning != null ? tuning.playerMaxHp : 100f;
        public float Posture => _posture;
        public float MaxPosture => tuning != null ? tuning.playerPostureMax : 100f;
        public float Focus { get; private set; }

        public event System.Action<ParryResult, AttackInfo> AttackResolved;

        float _hp;
        float _posture;
        float _timeSincePostureGain;
        float _staggerTimer;
        int _invulnerabilityFlags;
        KatanaCombatController _combat;

        public void SetInvulnerable(InvulnerabilitySource source, bool enabled)
        {
            if (enabled)
                _invulnerabilityFlags |= (int)source;
            else
                _invulnerabilityFlags &= ~(int)source;
        }

        public void Configure(CombatTuning combatTuning)
        {
            tuning = combatTuning;
            ResetVitals();
        }

        void Awake()
        {
            _combat = GetComponent<KatanaCombatController>();
            ResetVitals();
        }

        void Update()
        {
            if (tuning == null)
                return;

            if (IsStaggered)
            {
                _staggerTimer -= Time.deltaTime;
                if (_staggerTimer <= 0f)
                {
                    IsStaggered = false;
                    _posture = 0f;
                }
                return;
            }

            _timeSincePostureGain += Time.deltaTime;
            if (_timeSincePostureGain >= tuning.playerPostureRecoverDelay && _posture > 0f)
            {
                _posture = Mathf.Max(0f, _posture - tuning.playerPostureRecoverPerSecond * Time.deltaTime);
            }

            if (IsGuarding)
            {
                Focus = Mathf.Max(0f, Focus - tuning.guardFocusDrainPerSecond * Time.deltaTime);
            }
        }

        public void ResetVitals()
        {
            _hp = MaxHp;
            _posture = 0f;
            Focus = 0f;
            IsStaggered = false;
            _invulnerabilityFlags = 0;
            _timeSincePostureGain = 999f;
        }

        public void AddFocus(float amount)
        {
            Focus = Mathf.Clamp(Focus + amount, 0f, 100f);
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable)
            {
                AttackResolved?.Invoke(ParryResult.Dodged, attack);
                return;
            }

            ParryResult result = ParryResult.Hit;
            if (_combat != null)
                result = _combat.EvaluateIncomingAttack(attack);

            AttackResolved?.Invoke(result, attack);

            switch (result)
            {
                case ParryResult.Perfect:
                    AddFocus(tuning.perfectParryFocusRestore);
                    attack.Attacker?.GetComponent<ICombatTarget>()
                        ?.NotifyParried(result, gameObject);
                    break;
                case ParryResult.Normal:
                    AddPosture(attack.PostureDamage * tuning.normalParryPlayerPostureFrac);
                    AddFocus(tuning.normalParryFocusGain);
                    attack.Attacker?.GetComponent<ICombatTarget>()
                        ?.NotifyParried(result, gameObject);
                    break;
                case ParryResult.Guarded:
                    AddPosture(attack.PostureDamage * tuning.guardPlayerPostureFrac);
                    attack.Attacker?.GetComponent<Game.Bosses.DuelistBossController>()?.NotifyGuardedOrHit();
                    break;
                default:
                    float damage = attack.Damage;
                    if (IsStaggered)
                        damage *= tuning.staggerDamageTakenMultiplier;
                    _hp = Mathf.Max(0f, _hp - damage);
                    AddPosture(attack.PostureDamage);
                    attack.Attacker?.GetComponent<Game.Bosses.DuelistBossController>()?.NotifyGuardedOrHit();
                    break;
            }
        }

        public void ApplyFallDamage(float fraction)
        {
            if (!IsAlive)
                return;
            _hp = Mathf.Max(0f, _hp - MaxHp * Mathf.Clamp01(fraction));
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            AddPosture(amount);
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
        }

        void AddPosture(float amount)
        {
            if (amount <= 0f || tuning == null)
                return;

            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePostureGain = 0f;
            if (_posture >= MaxPosture)
            {
                IsStaggered = true;
                _staggerTimer = tuning.playerStaggerTime;
            }
        }
    }
}
