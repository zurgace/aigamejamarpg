using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Input;
using UnityEngine;

namespace Game.Player
{
    public class KatanaCombatController : MonoBehaviour
    {
        [SerializeField] CombatTuning tuning;
        [SerializeField] LayerMask hitMask = ~0;

        public bool IsAttacking => _phase != AttackPhase.Idle;
        public bool IsParrying => _parryWindowActive && _parryElapsed <= CurrentNormalWindowEnd;
        public bool IsGuarding { get; private set; }
        public bool DeathblowPromptVisible { get; private set; }
        public IDeathblowTarget CurrentDeathblowTarget { get; private set; }
        public string LastCombatEvent { get; private set; } = "";

        enum AttackPhase { Idle, Startup, Active, Recovery }

        GameInputReader _input;
        PlayerVitals _vitals;
        ThirdPersonPlayerController _motor;
        AttackPhase _phase;
        int _comboIndex;
        float _phaseTimer;
        float _comboBufferTimer;
        bool _queuedLight;
        bool _queuedHeavy;
        bool _currentIsHeavy;
        bool _hitThisSwing;
        float _parryElapsed = -1f;
        bool _parryWindowActive;
        bool _parryBuffered;
        float _lastParryPressTime = -999f;
        float _windowScale = 1f;
        float _timeSinceParryPress = 999f;
        float _deathblowTimer;
        bool _performingDeathblow;

        public void Configure(CombatTuning combatTuning)
        {
            tuning = combatTuning;
        }

        void Awake()
        {
            _input = GetComponent<GameInputReader>();
            _vitals = GetComponent<PlayerVitals>();
            _motor = GetComponent<ThirdPersonPlayerController>();
        }

        void Update()
        {
            if (tuning == null || _input == null)
                return;

            float dt = Time.deltaTime;
            _timeSinceParryPress += dt;
            if (_timeSinceParryPress >= tuning.parryWindowRecoverTime)
                _windowScale = 1f;

            if (_vitals != null && (!_vitals.IsAlive || _vitals.IsStaggered))
            {
                CancelCombat();
                UpdateDeathblowPrompt();
                return;
            }

            if (_performingDeathblow)
            {
                TickDeathblow(dt);
                return;
            }

            UpdateParry(dt);
            UpdateDeathblowPrompt();

            if (_input.DeathblowPressed && CurrentDeathblowTarget != null)
            {
                BeginDeathblow();
                return;
            }

            bool attackLocked = _phase == AttackPhase.Startup || _phase == AttackPhase.Active;
            if ((_input.ParryPressed || _parryBuffered) && attackLocked)
            {
                _parryBuffered = true;
            }
            else if (_input.ParryPressed || IsGuarding)
            {
                if (_phase == AttackPhase.Recovery)
                    CancelAttack();
                _parryBuffered = false;
            }

            BufferInputs(dt);
            TickAttack(dt);

            if (_parryBuffered && (_phase == AttackPhase.Idle || _phase == AttackPhase.Recovery))
            {
                CancelAttack();
                BeginParryWindow();
                _parryBuffered = false;
            }
        }

        public ParryResult EvaluateIncomingAttack(in AttackInfo attack)
        {
            if ((_vitals != null && _vitals.IsInvulnerable) || (_motor != null && _motor.IsInvulnerable))
                return ParryResult.Dodged;

            Vector3 toAttacker = attack.Attacker != null
                ? attack.Attacker.transform.position - transform.position
                : -attack.HitDirection;
            toAttacker.y = 0f;
            float angle = Vector3.Angle(transform.forward, toAttacker);
            bool inArc = angle <= tuning.parryArcDegrees * 0.5f;

            if (!attack.CanBeParried)
                return ParryResult.Hit;

            if (inArc && _parryWindowActive && _parryElapsed >= 0f && _parryElapsed <= CurrentPerfectWindowEnd)
            {
                LastCombatEvent = "Perfect parry";
                return ParryResult.Perfect;
            }

            if (inArc && _parryWindowActive && _parryElapsed > CurrentPerfectWindowEnd && _parryElapsed <= CurrentNormalWindowEnd)
            {
                LastCombatEvent = "Parry";
                return ParryResult.Normal;
            }

            if (inArc && IsGuarding)
            {
                LastCombatEvent = "Guard";
                return ParryResult.Guarded;
            }

            LastCombatEvent = attack.Telegraph == TelegraphKind.RedUnparryable
                ? "Hit by red attack"
                : "Hit";
            return ParryResult.Hit;
        }

        float CurrentPerfectWindowEnd => Mathf.Max(tuning.parryMinWindow, tuning.parryPerfectWindow * _windowScale);
        float CurrentNormalWindowEnd => Mathf.Max(CurrentPerfectWindowEnd, tuning.parryNormalWindowEnd * _windowScale);

        void UpdateParry(float dt)
        {
            bool attackLocked = _phase == AttackPhase.Startup || _phase == AttackPhase.Active;
            if (_input.ParryPressed && !attackLocked)
                BeginParryWindow();

            if (_parryWindowActive)
            {
                _parryElapsed += dt;
                if (_parryElapsed > CurrentNormalWindowEnd)
                {
                    _parryWindowActive = false;
                    IsGuarding = _input.ParryHeld;
                }
                else
                {
                    IsGuarding = false;
                }
            }
            else
            {
                IsGuarding = _input.ParryHeld && _parryElapsed > CurrentNormalWindowEnd;
                if (!_input.ParryHeld)
                {
                    IsGuarding = false;
                    _parryElapsed = -1f;
                }
            }

            if (_vitals != null)
                _vitals.IsGuarding = IsGuarding;
        }

        void BeginParryWindow()
        {
            if (Time.time - _lastParryPressTime <= tuning.parrySpamWindow)
                _windowScale = Mathf.Max(tuning.parryMinWindow / Mathf.Max(0.01f, tuning.parryNormalWindowEnd),
                    _windowScale * (1f - tuning.parrySpamShrink));
            else if (_timeSinceParryPress >= tuning.parryWindowRecoverTime)
                _windowScale = 1f;

            _lastParryPressTime = Time.time;
            _timeSinceParryPress = 0f;
            _parryElapsed = 0f;
            _parryWindowActive = true;
            IsGuarding = false;
        }

        void BufferInputs(float dt)
        {
            if (_input.LightPressed)
            {
                _queuedLight = true;
                _comboBufferTimer = tuning.comboBuffer;
            }
            if (_input.HeavyPressed || (_input.HeavyHeld && _phase == AttackPhase.Idle))
            {
                _queuedHeavy = true;
                _comboBufferTimer = tuning.comboBuffer;
            }

            _comboBufferTimer -= dt;
            if (_comboBufferTimer <= 0f)
            {
                _queuedLight = false;
                _queuedHeavy = false;
            }

            if (_phase == AttackPhase.Idle)
            {
                if (_queuedHeavy)
                    StartAttack(true, 0);
                else if (_queuedLight)
                    StartAttack(false, 0);
            }
        }

        void StartAttack(bool heavy, int comboIndex)
        {
            _currentIsHeavy = heavy;
            _comboIndex = comboIndex;
            _phase = AttackPhase.Startup;
            _phaseTimer = 0f;
            _hitThisSwing = false;
            _queuedLight = false;
            _queuedHeavy = false;
        }

        void TickAttack(float dt)
        {
            if (_phase == AttackPhase.Idle)
                return;

            _phaseTimer += dt;
            GetCurrentTimings(out float startup, out float active, out float recovery, out float damage, out float posture, out float range);

            if (_phase == AttackPhase.Startup && _phaseTimer >= startup)
            {
                _phase = AttackPhase.Active;
                _phaseTimer = 0f;
            }
            else if (_phase == AttackPhase.Active)
            {
                if (!_hitThisSwing)
                    TryHit(damage, posture, range);
                if (_phaseTimer >= active)
                {
                    _phase = AttackPhase.Recovery;
                    _phaseTimer = 0f;
                }
            }
            else if (_phase == AttackPhase.Recovery)
            {
                bool canCancel = _phaseTimer >= 0.05f;
                if (canCancel && !_currentIsHeavy && _queuedLight && _comboIndex < 2)
                {
                    StartAttack(false, _comboIndex + 1);
                    return;
                }
                if (_phaseTimer >= recovery)
                    CancelAttack();
            }
        }

        void GetCurrentTimings(out float startup, out float active, out float recovery, out float damage, out float posture, out float range)
        {
            if (_currentIsHeavy)
            {
                startup = tuning.heavyStartup;
                active = tuning.heavyActive;
                recovery = tuning.heavyRecovery;
                damage = tuning.heavyDamage;
                posture = tuning.heavyPosture;
                range = tuning.heavyRange;
                return;
            }

            range = tuning.lightRange;
            if (_comboIndex <= 0)
            {
                startup = tuning.light1Startup;
                active = tuning.light1Active;
                recovery = tuning.light1Recovery;
                damage = tuning.light1Damage;
                posture = tuning.light1Posture;
            }
            else if (_comboIndex == 1)
            {
                startup = tuning.light2Startup;
                active = tuning.light2Active;
                recovery = tuning.light2Recovery;
                damage = tuning.light2Damage;
                posture = tuning.light2Posture;
            }
            else
            {
                startup = tuning.light3Startup;
                active = tuning.light3Active;
                recovery = tuning.light3Recovery;
                damage = tuning.light3Damage;
                posture = tuning.light3Posture;
            }
        }

        void TryHit(float damage, float posture, float range)
        {
            Vector3 origin = transform.position + Vector3.up * 1.0f + transform.forward * 0.4f;
            Collider[] hits = Physics.OverlapSphere(origin + transform.forward * (range * 0.5f), tuning.attackRadius, hitMask, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive)
                    continue;

                var info = new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = damage,
                    PostureDamage = posture,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = hit.ClosestPoint(origin),
                    HitDirection = transform.forward
                };
                target.ReceiveAttack(info);
                _vitals?.AddFocus(tuning.hitFocusGain);
                _hitThisSwing = true;
                LastCombatEvent = _currentIsHeavy ? "Heavy hit" : $"Light {_comboIndex + 1}";
                break;
            }
        }

        void UpdateDeathblowPrompt()
        {
            CurrentDeathblowTarget = null;
            DeathblowPromptVisible = false;
            float best = float.MaxValue;
            IDeathblowTarget chosen = null;
            foreach (var dummy in FindObjectsByType<TestDummyEnemy>())
                ConsiderDeathblow(dummy, tuning.deathblowRange, ref best, ref chosen);
            foreach (var boss in FindObjectsByType<Game.Bosses.DuelistBossController>())
            {
                float range = boss != null && boss.ForcedBreak ? 6.0f : tuning.deathblowRange;
                ConsiderDeathblow(boss, range, ref best, ref chosen);
            }

            CurrentDeathblowTarget = chosen;
            DeathblowPromptVisible = chosen != null;
        }

        void ConsiderDeathblow(IDeathblowTarget target, float range, ref float best, ref IDeathblowTarget chosen)
        {
            if (target == null || !target.CanReceiveDeathblow)
                return;
            float dist = Vector3.Distance(transform.position, target.Transform.position);
            if (dist <= range && dist < best)
            {
                best = dist;
                chosen = target;
            }
        }

        void BeginDeathblow()
        {
            _performingDeathblow = true;
            _deathblowTimer = 0f;
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Deathblow, true);
            LastCombatEvent = "Deathblow";
        }

        void TickDeathblow(float dt)
        {
            _deathblowTimer += dt;
            if (_deathblowTimer >= tuning.deathblowDuration)
            {
                CurrentDeathblowTarget?.ReceiveDeathblow(gameObject);
                _performingDeathblow = false;
                _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Deathblow, false);
                CurrentDeathblowTarget = null;
                DeathblowPromptVisible = false;
            }
        }

        void CancelAttack()
        {
            _phase = AttackPhase.Idle;
            _phaseTimer = 0f;
            _comboIndex = 0;
        }

        void CancelCombat()
        {
            CancelAttack();
            IsGuarding = false;
            _parryElapsed = -1f;
            _parryWindowActive = false;
            _parryBuffered = false;
            if (_performingDeathblow)
                _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Deathblow, false);
            _performingDeathblow = false;
        }
    }
}
