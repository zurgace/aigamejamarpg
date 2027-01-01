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
        public int ComboIndex => _comboIndex;
        public bool CurrentIsHeavy => _currentIsHeavy;
        public static event System.Action<IDeathblowTarget> DeathblowStarted;
        public static event System.Action AttackWhiffed;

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
        bool _deathblowImpactFired;
        Vector3 _deathblowApproachFrom;
        Vector3 _deathblowApproachTo;
        bool _parryPressedLatched;
        bool _deathblowPressedLatched;
        bool _lightPressedLatched;
        bool _heavyPressedLatched;
        float _quickDrawBuffer;
        float _quickDrawCooldown;
        float _quickDrawTimer;
        int _quickDrawPhase;
        bool _quickDrawHit;
        float _pistonCooldown;
        float _pistonTimer;
        int _pistonPhase;
        bool _pistonHit;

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

            if (_input.ParryPressed)
                _parryPressedLatched = true;
            if (_input.DeathblowPressed && !Game.Flow.PrinterStation.BlocksCombatInput)
                _deathblowPressedLatched = true;
            if (_input.LightPressed)
                _lightPressedLatched = true;
            if (_input.HeavyPressed)
                _heavyPressedLatched = true;
            if (_input.QuickDrawPressed)
                _quickDrawBuffer = 0.20f;
            if (!(Time.timeScale <= 0f && !Game.Flow.PauseMenu.IsPaused))
                _quickDrawBuffer -= Time.unscaledDeltaTime;

            CombatClock.Ensure();
            if (CombatClock.StepsThisFrame <= 0)
                return;

            for (int step = 0; step < CombatClock.StepsThisFrame; step++)
            {
                TickCombat(CombatClock.StepSeconds);
                // One click must not queue a second attack on a later step of the same render frame.
                _parryPressedLatched = false;
                _deathblowPressedLatched = false;
                _lightPressedLatched = false;
                _heavyPressedLatched = false;
            }
        }

        void TickCombat(float dt)
        {
            _timeSinceParryPress += dt;
            if (_timeSinceParryPress >= tuning.parryWindowRecoverTime)
                _windowScale = 1f;

            if (_vitals != null && (!_vitals.IsAlive || _vitals.IsStaggered))
            {
                CancelCombat();
                UpdateDeathblowPrompt();
                return;
            }

            if (_quickDrawCooldown > 0f)
                _quickDrawCooldown -= dt;
            if (_pistonCooldown > 0f)
                _pistonCooldown -= dt;
            if (_pistonPhase > 0)
            {
                TickFoundryPiston(dt);
                return;
            }
            if (_quickDrawPhase > 0)
            {
                TickQuickDraw(dt);
                return;
            }

            if (_performingDeathblow)
            {
                TickDeathblow(dt);
                return;
            }

            TryStartSignature();
            if (_pistonPhase > 0 || _quickDrawPhase > 0)
                return;

            UpdateParry(dt);
            UpdateDeathblowPrompt();

            if (_deathblowPressedLatched && CurrentDeathblowTarget != null)
            {
                BeginDeathblow();
                _deathblowPressedLatched = false;
                return;
            }

            bool attackLocked = _phase == AttackPhase.Startup || _phase == AttackPhase.Active;
            if ((_parryPressedLatched || _parryBuffered) && attackLocked)
            {
                _parryBuffered = true;
            }
            else if (_parryPressedLatched || IsGuarding)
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

            _parryPressedLatched = false;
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
            if (_parryPressedLatched && !attackLocked)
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
            if (_lightPressedLatched)
            {
                _queuedLight = true;
                _comboBufferTimer = tuning.comboBuffer;
            }
            if (_heavyPressedLatched || (_input.HeavyHeld && _phase == AttackPhase.Idle))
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
            StepForward(heavy ? 0.5f : comboIndex >= 2 ? 0.5f : 0.3f);
        }

        void StepForward(float distance)
        {
            var controller = GetComponent<CharacterController>();
            if (controller == null || distance <= 0f)
                return;
            Vector3 step = transform.forward * distance;
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, distance + 0.4f, ~0, QueryTriggerInteraction.Ignore))
                return;
            controller.Move(step);
        }

        void TickQuickDraw(float dt)
        {
            _quickDrawTimer += dt;
            if (_quickDrawPhase == 1 && _quickDrawTimer >= 0.20f)
            {
                _quickDrawPhase = 2;
                _quickDrawTimer = 0f;
                StepForward(1.5f);
            }
            else if (_quickDrawPhase == 2)
            {
                if (!_quickDrawHit)
                    TryQuickDrawHit();
                if (_quickDrawTimer >= 0.10f)
                {
                    _quickDrawPhase = 3;
                    _quickDrawTimer = 0f;
                }
            }
            else if (_quickDrawPhase == 3 && _quickDrawTimer >= 0.35f)
            {
                _quickDrawPhase = 0;
            }
        }

        void TryStartSignature()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.SignatureAbility == "FoundryPiston")
            {
                TryStartFoundryPiston();
                return;
            }
            TryStartQuickDraw();
        }

        void TryStartFoundryPiston()
        {
            if (_quickDrawBuffer <= 0f || _pistonCooldown > 0f || _phase != AttackPhase.Idle)
                return;
            if (_motor != null && !_motor.IsGrounded)
                return;
            _quickDrawBuffer = 0f;
            _pistonCooldown = 8f;
            _pistonPhase = 1;
            _pistonTimer = 0f;
            _pistonHit = false;
            _vitals?.BeginSuperArmor(0.60f);
            LastCombatEvent = "Foundry Piston";
        }

        void TickFoundryPiston(float dt)
        {
            _pistonTimer += dt;
            if (_pistonPhase == 1 && _pistonTimer >= 0.25f)
            {
                _pistonPhase = 2;
                _pistonTimer = 0f;
                if (!_pistonHit)
                    StrikeFoundryPiston();
            }
            else if (_pistonPhase == 2 && _pistonTimer >= 0.35f)
            {
                _pistonPhase = 0;
            }
        }

        void StrikeFoundryPiston()
        {
            _pistonHit = true;
            Vector3 center = transform.position + transform.forward * 1.0f + Vector3.up;
            Collider[] hits = Physics.OverlapBox(center, new Vector3(0.7f, 1f, 1.0f), transform.rotation, hitMask, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive)
                    continue;
                target.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = 30f,
                    PostureDamage = 40f,
                    Telegraph = TelegraphKind.RedUnparryable,
                    HitPoint = hit.ClosestPoint(center),
                    HitDirection = transform.forward
                });
                Game.Combat.GameFeel.Impact(hit.ClosestPoint(center), true);
            }
        }

        void TryStartQuickDraw()
        {
            if (_quickDrawBuffer <= 0f || _quickDrawCooldown > 0f || _phase != AttackPhase.Idle)
                return;
            if (_motor != null && !_motor.IsGrounded)
                return;
            _quickDrawBuffer = 0f;
            var run = Game.Flow.RunState.Instance;
            _quickDrawCooldown = run != null && run.Level >= 7 ? 3f : 4f;
            _quickDrawPhase = 1;
            _quickDrawTimer = 0f;
            _quickDrawHit = false;
            LastCombatEvent = "Reversed Tide";
        }

        void TryQuickDrawHit()
        {
            _quickDrawHit = true;
            var run = Game.Flow.RunState.Instance;
            float damage = run != null && run.Level >= 8 ? 28f : 20f;
            float posture = run != null && run.Level >= 8 ? 30f : 22f;
            Vector3 center = transform.position + transform.forward * 1.5f + Vector3.up;
            Collider[] hits = Physics.OverlapBox(center, new Vector3(0.75f, 1f, 1.5f), transform.rotation, hitMask, QueryTriggerInteraction.Ignore);
            int count = 0;
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive)
                    continue;
                target.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = damage,
                    PostureDamage = posture,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = hit.ClosestPoint(center),
                    HitDirection = transform.forward
                });
                Game.Combat.GameFeel.Impact(hit.ClosestPoint(center), true);
                count++;
                if (count >= 3)
                    break;
            }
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
                    if (!_hitThisSwing)
                        AttackWhiffed?.Invoke();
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
                var boss = hit.GetComponentInParent<Game.Bosses.DuelistBossController>();
                var conductor = hit.GetComponentInParent<Game.Bosses.ConductorBossController>();
                var heptarch = hit.GetComponentInParent<Game.Bosses.HeptarchBossController>();
                var sector2 = hit.GetComponentInParent<Game.Combat.ISector2Boss>();
                var dummy = hit.GetComponentInParent<TestDummyEnemy>();
                bool ignored = target.IsInvulnerable;
                if (dummy != null && dummy.IsBroken && dummy.IsAlive)
                    ignored = false;
                if (boss != null && boss.ForcedBreak)
                    ignored = true;
                if (conductor != null && conductor.ForcedBreak)
                    ignored = true;
                if (heptarch != null && heptarch.ForcedBreak)
                    ignored = true;
                if (sector2 != null && sector2.ForcedBreak)
                    ignored = true;

                target.ReceiveAttack(info);
                _hitThisSwing = true;
                if (ignored)
                {
                    LastCombatEvent = "Hit ignored";
                    break;
                }

                bool armored = (boss != null && boss.IsArmored) || (conductor != null && conductor.IsArmored) || (heptarch != null && heptarch.IsArmored) || (sector2 != null && sector2.IsArmored);
                var result = armored ? PlayerAttackResult.Armored : PlayerAttackResult.Hit;
                CombatEvents.RaisePlayerAttack(result, hit.gameObject, CombatEvents.NextAttackId());
                _vitals?.AddFocus(tuning.hitFocusGain);
                LastCombatEvent = _currentIsHeavy ? "Heavy hit" : $"Light {_comboIndex + 1}";
                Game.Combat.GameFeel.Impact(hit.ClosestPoint(origin), _currentIsHeavy || _comboIndex >= 2);
                break;
            }
        }

        public void RefreshDeathblowPrompt()
        {
            UpdateDeathblowPrompt();
        }

        void UpdateDeathblowPrompt()
        {
            CurrentDeathblowTarget = null;
            DeathblowPromptVisible = false;
            float best = float.MaxValue;
            IDeathblowTarget chosen = null;
            foreach (var behaviour in FindObjectsByType<MonoBehaviour>())
            {
                if (behaviour == null || !behaviour.isActiveAndEnabled)
                    continue;
                var target = behaviour as IDeathblowTarget;
                if (target == null)
                    continue;
                float range = target.ForcedBreak ? 6.0f : tuning.deathblowRange;
                ConsiderDeathblow(target, range, ref best, ref chosen);
            }

            CurrentDeathblowTarget = chosen;
            DeathblowPromptVisible = chosen != null;
        }

        void ConsiderDeathblow(IDeathblowTarget target, float range, ref float best, ref IDeathblowTarget chosen)
        {
            if (target == null || !target.CanReceiveDeathblow)
                return;
            Transform anchor = target.DeathblowAnchor != null ? target.DeathblowAnchor : target.Transform;
            float dist = Vector3.Distance(transform.position, anchor.position);
            if (dist <= range && dist < best)
            {
                best = dist;
                chosen = target;
            }
        }

        void BeginDeathblow()
        {
            _performingDeathblow = true;
            _deathblowImpactFired = false;
            _deathblowTimer = 0f;
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Deathblow, true);
            CurrentDeathblowTarget?.BeginDeathblowLock(gameObject);
            DeathblowStarted?.Invoke(CurrentDeathblowTarget);
            LastCombatEvent = "Deathblow";

            _deathblowApproachFrom = transform.position;
            _deathblowApproachTo = transform.position;
            if (CurrentDeathblowTarget != null)
            {
                Vector3 target = CurrentDeathblowTarget.DeathblowAnchor != null
                    ? CurrentDeathblowTarget.DeathblowAnchor.position
                    : CurrentDeathblowTarget.Transform.position;
                Vector3 away = transform.position - target;
                away.y = 0f;
                if (away.sqrMagnitude < 0.001f)
                    away = -CurrentDeathblowTarget.Transform.forward;
                away.Normalize();
                _deathblowApproachTo = target + away * tuning.deathblowStandDistance;
                _deathblowApproachTo.y = transform.position.y;
            }
        }

        void TickDeathblow(float dt)
        {
            _deathblowTimer += dt;

            if (_deathblowTimer <= tuning.deathblowApproachTime)
            {
                float t = Mathf.Clamp01(_deathblowTimer / Mathf.Max(0.01f, tuning.deathblowApproachTime));
                transform.position = Vector3.Lerp(_deathblowApproachFrom, _deathblowApproachTo, t);
            }

            // Prototype stand-in for the hero clip event. The public method is the
            // animation-event entry point; both paths apply the cut only once.
            if (!_deathblowImpactFired && _deathblowTimer >= tuning.deathblowImpactTime)
                OnDeathblowImpact();

            if (_deathblowTimer >= tuning.deathblowDuration)
            {
                CurrentDeathblowTarget?.EndDeathblowLock();
                _performingDeathblow = false;
                _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Deathblow, false);
                CurrentDeathblowTarget = null;
                DeathblowPromptVisible = false;
            }
        }

        /// <summary>
        /// Hero animation event at 0.40 s. Removes the segment or kills the robot once.
        /// </summary>
        public void OnDeathblowImpact()
        {
            if (!_performingDeathblow || _deathblowImpactFired)
                return;
            _deathblowImpactFired = true;
            var boss = CurrentDeathblowTarget as Game.Bosses.DuelistBossController;
            var conductor = CurrentDeathblowTarget as Game.Bosses.ConductorBossController;
            var heptarch = CurrentDeathblowTarget as Game.Bosses.HeptarchBossController;
            var sector2 = CurrentDeathblowTarget as Game.Combat.ISector2Boss;
            int segment = boss != null ? boss.Segment : conductor != null ? conductor.Segment : heptarch != null ? heptarch.Segment : sector2 != null ? sector2.Segment : 0;
            CurrentDeathblowTarget?.ReceiveDeathblow(gameObject);
            bool isFinal = (boss != null && boss.LastDeathblowWasFinal) || (conductor != null && conductor.LastDeathblowWasFinal) || (heptarch != null && heptarch.LastDeathblowWasFinal) || (sector2 != null && sector2.LastDeathblowWasFinal);
            DeathblowFeedback.Fire(segment, isFinal);
            LastCombatEvent = "Deathblow impact";
        }

        void CancelAttack()
        {
            _phase = AttackPhase.Idle;
            _phaseTimer = 0f;
            _comboIndex = 0;
        }

        public void ResetForRetry()
        {
            CancelCombat();
            IsGuarding = false;
            if (_vitals != null)
                _vitals.IsGuarding = false;
            _queuedLight = false;
            _queuedHeavy = false;
            _comboBufferTimer = 0f;
            _parryPressedLatched = false;
            _deathblowPressedLatched = false;
            _lightPressedLatched = false;
            _heavyPressedLatched = false;
            _quickDrawBuffer = 0f;
            _quickDrawCooldown = 0f;
            _quickDrawTimer = 0f;
            _quickDrawPhase = 0;
            _quickDrawHit = false;
            _pistonCooldown = 0f;
            _pistonTimer = 0f;
            _pistonPhase = 0;
            _pistonHit = false;
            _windowScale = 1f;
            CurrentDeathblowTarget = null;
            DeathblowPromptVisible = false;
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
