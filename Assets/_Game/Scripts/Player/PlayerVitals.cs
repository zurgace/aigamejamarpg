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
            Respawn = 1 << 2,
            Intro = 1 << 3,
            PhaseTransition = 1 << 4,
            GearTear = 1 << 5
        }
        public bool IsStaggered { get; private set; }
        public bool IsGuarding { get; set; }
        public float Hp => _hp;
        public float MaxHp => (tuning != null ? tuning.playerMaxHp : 100f) + LevelBonus() * 10f;
        public float Posture => _posture;
        public float MaxPosture => (tuning != null ? tuning.playerPostureMax : 100f) + LevelBonus() * 5f;

        static int LevelBonus()
        {
            var run = Game.Flow.RunState.Instance;
            return run != null && run.InRun ? Mathf.Max(0, run.Level - 1) : 0;
        }
        public float Focus { get; private set; }
        public int CurseStacks { get; private set; }
        float _curseLeft;

        ParryResolver _resolver;

        float _hp;
        float _posture;
        float _timeSincePostureGain;
        float _staggerTimer;
        float _superArmorTimer;
        int _invulnerabilityFlags;
        KatanaCombatController _combat;

        public bool HasSuperArmor => _superArmorTimer > 0f;

        public void BeginSuperArmor(float seconds)
        {
            _superArmorTimer = Mathf.Max(_superArmorTimer, seconds);
        }

        public void SetInvulnerable(InvulnerabilitySource source, bool enabled)
        {
            if (enabled)
                _invulnerabilityFlags |= (int)source;
            else
                _invulnerabilityFlags &= ~(int)source;
        }

        public void RestoreTravelState(float hp, float posture, float focus, int curse)
        {
            _hp = Mathf.Clamp(hp, 0f, MaxHp);
            _posture = Mathf.Max(0f, posture);
            Focus = Mathf.Max(0f, focus);
            CurseStacks = Mathf.Max(0, curse);
        }

        public void Configure(CombatTuning combatTuning)
        {
            tuning = combatTuning;
            ResetVitals();
        }

        public void ApplyTuning(CombatTuning combatTuning)
        {
            tuning = combatTuning;
            if (_hp > MaxHp)
                _hp = MaxHp;
        }

        void Awake()
        {
            _combat = GetComponent<KatanaCombatController>();
            _resolver = GetComponent<ParryResolver>();
            if (_resolver == null)
                _resolver = gameObject.AddComponent<ParryResolver>();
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

            if (_superArmorTimer > 0f)
                _superArmorTimer -= Time.deltaTime;
            if (CurseStacks > 0)
            {
                _curseLeft -= Time.deltaTime;
                if (_curseLeft <= 0f)
                    CurseStacks = 0;
            }
        }

        public void ResetVitals()
        {
            _hp = MaxHp;
            _posture = 0f;
            Focus = 0f;
            IsStaggered = false;
            _invulnerabilityFlags = 0;
            _superArmorTimer = 0f;
            _timeSincePostureGain = 999f;
            CurseStacks = 0;
            _curseLeft = 0f;
        }

        public void AddCurseStack()
        {
            CurseStacks = Mathf.Min(3, CurseStacks + 1);
            _curseLeft = 10f;
        }

        public void StripCurseStack()
        {
            if (CurseStacks <= 0)
                return;
            CurseStacks--;
            if (CurseStacks == 0)
                _curseLeft = 0f;
        }

        public float Heal(float amount)
        {
            if (!IsAlive || amount <= 0f)
                return 0f;
            float before = _hp;
            _hp = Mathf.Min(MaxHp, _hp + amount);
            return _hp - before;
        }

        public void ResetPosture()
        {
            _posture = 0f;
        }

        public void ApplyCurseDamage(float damage)
        {
            if (!IsAlive || damage <= 0f)
                return;
            _hp = Mathf.Max(0f, _hp - damage);
        }

        public void AddFocus(float amount)
        {
            Focus = Mathf.Clamp(Focus + amount, 0f, 100f);
        }

        public void ReceiveSpectacleMiss(float damage, float posture)
        {
            if (!IsAlive)
                return;
            _hp = Mathf.Max(0f, _hp - damage);
            AddPosture(posture);
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            TryReceiveHit(attack);
        }

        public bool TryReceiveHit(in AttackInfo attack)
        {
            // A dodge, i-frame or miss is not a contact, so it fires no OnParryResolved.
            if (!IsAlive || IsInvulnerable)
                return false;

            ParryResult result = ParryResult.Hit;
            if (_combat != null)
                result = _combat.EvaluateIncomingAttack(attack);

            bool landed = false;
            switch (result)
            {
                case ParryResult.Perfect:
                    AddFocus(tuning.perfectParryFocusRestore);
                    break;
                case ParryResult.Normal:
                    AddPosture(attack.PostureDamage * tuning.normalParryPlayerPostureFrac);
                    AddFocus(tuning.normalParryFocusGain);
                    break;
                case ParryResult.Guarded:
                    AddPosture(attack.PostureDamage * tuning.guardPlayerPostureFrac);
                    break;
                case ParryResult.Dodged:
                    return false;
                default:
                    float damage = attack.Damage;
                    if (IsStaggered)
                        damage *= tuning.staggerDamageTakenMultiplier;
                    _hp = Mathf.Max(0f, _hp - damage);
                    AddPosture(HasSuperArmor ? attack.PostureDamage * 0.5f : attack.PostureDamage);
                    result = ParryResult.Hit;
                    landed = true;
                    break;
            }

            int attackId = attack.AttackId != 0 ? attack.AttackId : (_resolver != null ? _resolver.NextAttackId() : 0);
            _resolver?.Emit(ParryResolver.FromParry(result), attack.Attacker, gameObject, attackId);
            return landed;
        }

        public void RestoreLevelGain(float amount)
        {
            if (!IsAlive || amount <= 0f)
                return;
            _hp = Mathf.Min(MaxHp, _hp + amount);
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
            if (_posture >= MaxPosture && !HasSuperArmor)
            {
                IsStaggered = true;
                _staggerTimer = tuning.playerStaggerTime;
            }
        }
    }
}
