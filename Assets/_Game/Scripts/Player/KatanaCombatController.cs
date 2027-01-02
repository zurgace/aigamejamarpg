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
        public bool RiposteWindowOpen => _riposteUntil > 0f;
        public bool IsParrying => _parryWindowActive && _parryElapsed <= CurrentNormalWindowEnd;
        public bool IsGuarding { get; private set; }
        public bool DeathblowPromptVisible { get; private set; }
        public IDeathblowTarget CurrentDeathblowTarget { get; private set; }
        public string LastCombatEvent { get; private set; } = "";
        public int ComboIndex => _comboIndex;
        public bool CurrentIsHeavy => _currentIsHeavy;
        public static event System.Action<IDeathblowTarget> DeathblowStarted;
        public static event System.Action AttackWhiffed;

        enum AttackPhase { Idle, Charging, Startup, Active, Recovery }
        enum HeroMove { Light1, Light2, Light3, Light4, Heavy, ChargedHeavy, AirLight1, AirLight2, Plunge, Riposte }

        KatanaVisibility _katanaVisibility;
        bool _katanaWasActive;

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
        bool _directAbilityStart;
        float _quickDrawCooldown;
        float _quickDrawTimer;
        int _quickDrawPhase;
        bool _quickDrawHit;
        float _pistonCooldown;
        float _lanternCooldown;
        float _lanternStartup;
        float _lanternHealed;
        ICombatTarget _lanternMark;
        float _lanternMarkLeft;
        float _pistonTimer;
        int _pistonPhase;
        bool _pistonHit;
        HeroMove _move;
        bool _heavyReleasedLatched;
        float _chargeTimer;
        bool _chargeNeedsRelease;
        float _riposteUntil;
        GameObject _riposteAttacker;
        int _airLights;
        bool _plungeLanded;
        readonly System.Collections.Generic.HashSet<ICombatTarget> _plungeHits = new System.Collections.Generic.HashSet<ICombatTarget>();
        float _light4Window;

        public void Configure(CombatTuning combatTuning)
        {
            tuning = combatTuning;
        }

        void Awake()
        {
            _input = GetComponent<GameInputReader>();
            _vitals = GetComponent<PlayerVitals>();
            _motor = GetComponent<ThirdPersonPlayerController>();
            _lanternHealed = 0f;
        }

        void SheatheKatanaVisibility()
        {
            if (_katanaVisibility == null)
            {
                var visual = transform.Find("Protagonist");
                if (visual != null)
                    _katanaVisibility = visual.GetComponent<KatanaVisibility>();
            }
            if (_katanaVisibility != null)
                _katanaVisibility.ResetToSheathed();
            _katanaWasActive = false;
        }

        void LateUpdate()
        {
            bool active = _phase != AttackPhase.Idle
                || _quickDrawPhase != 0
                || _pistonPhase != 0
                || _performingDeathblow
                || _parryWindowActive
                || IsGuarding;
            if (_katanaWasActive && !active)
                SheatheKatanaVisibility();
            _katanaWasActive = active;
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
            if (_input.HeavyReleased)
                _heavyReleasedLatched = true;
            if (_input.QuickDrawPressed)
                _quickDrawBuffer = 0.20f;
            if (_input.Ability1Pressed)
                _abilityBuffers[0] = 0.20f;
            if (_input.Ability2Pressed)
                _abilityBuffers[1] = 0.20f;
            if (_input.Ability3Pressed)
                _abilityBuffers[2] = 0.20f;
            // Presses latched above wait until the hit lag ends.
            if (HitLag.IsFrozen(gameObject))
                return;
            if (!(Time.timeScale <= 0f && !Game.Flow.PauseMenu.IsPaused))
                _quickDrawBuffer -= Time.unscaledDeltaTime;
            for (int slot = 0; slot < _abilityBuffers.Length; slot++)
                _abilityBuffers[slot] -= Time.unscaledDeltaTime;

            CombatClock.Ensure();
            if (CombatClock.StepsThisFrame <= 0)
                return;

            for (int step = 0; step < CombatClock.StepsThisFrame && !HitLag.IsFrozen(gameObject); step++)
            {
                TickCombat(CombatClock.StepSeconds);
                // One click must not queue a second attack on a later step of the same render frame.
                _parryPressedLatched = false;
                _deathblowPressedLatched = false;
                _lightPressedLatched = false;
                _heavyPressedLatched = false;
                _heavyReleasedLatched = false;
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
            TickAbilityClocks(dt);
            TickSignatureMoves(dt);
            if (_lanternCooldown > 0f)
                _lanternCooldown -= dt;
            if (_light4Window > 0f)
                _light4Window -= dt;
            if (_riposteUntil > 0f)
                _riposteUntil -= dt;
            if (_motor != null && _motor.IsGrounded)
                _airLights = 0;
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
            TryStartQuickDraw();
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

            TickCharge(dt);
            BufferInputs(dt);
            TickAttack(dt);
            TickPlungeCombat();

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
            if (tuning == null)
                return ParryResult.Hit;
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
            var run = Game.Flow.RunState.Instance;
            bool charged = run != null && run.ChargedHeavyUnlocked;
            if (!charged && _heavyPressedLatched)
            {
                _queuedHeavy = true;
                _comboBufferTimer = tuning.comboBuffer;
            }
            if (charged && _heavyPressedLatched && _phase == AttackPhase.Idle)
            {
                if (_motor != null && !_motor.IsGrounded && run.AirAttacksUnlocked && !_motor.IsWallRunning)
                    StartMove(HeroMove.Plunge);
                else if (_motor == null || _motor.IsGrounded)
                {
                    _phase = AttackPhase.Charging;
                    _chargeTimer = 0f;
                    _move = HeroMove.Heavy;
                    LastCombatEvent = "Charging";
                }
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
                    StartMove(HeroMove.Heavy);
                else if (_queuedLight)
                    TryStartLight();
            }
            else if (_phase == AttackPhase.Recovery && _queuedLight && _light4Window > 0f && _comboIndex == 2 && run != null && run.Light4Unlocked)
            {
                StartMove(HeroMove.Light4);
            }
        }

        void TryStartLight()
        {
            var run = Game.Flow.RunState.Instance;
            if (_riposteUntil > 0f && run != null && run.RiposteUnlocked && (_motor == null || _motor.IsGrounded))
            {
                _riposteUntil = 0f;
                StartMove(HeroMove.Riposte);
                return;
            }
            if (_motor != null && !_motor.IsGrounded)
            {
                if (run != null && run.AirAttacksUnlocked && !_motor.IsWallRunning && _airLights < 2)
                    StartMove(_airLights == 0 ? HeroMove.AirLight1 : HeroMove.AirLight2);
                return;
            }
            if (_light4Window > 0f && _comboIndex == 2 && run != null && run.Light4Unlocked)
            {
                StartMove(HeroMove.Light4);
                return;
            }
            StartMove(HeroMove.Light1);
        }

        void TickCharge(float dt)
        {
            if (_chargeNeedsRelease && !_input.HeavyHeld)
                _chargeNeedsRelease = false;
            if (_phase != AttackPhase.Charging)
                return;
            if (_vitals != null && (!_vitals.IsAlive || _vitals.IsStaggered))
            {
                CancelCharge();
                return;
            }
            _chargeTimer += dt;
            if (_heavyReleasedLatched || !_input.HeavyHeld)
            {
                bool charged = _chargeTimer >= tuning.chargedHeavyHold;
                _phase = AttackPhase.Idle;
                StartMove(charged ? HeroMove.ChargedHeavy : HeroMove.Heavy);
            }
        }

        void CancelCharge()
        {
            if (_phase == AttackPhase.Charging)
                _phase = AttackPhase.Idle;
            _chargeTimer = 0f;
            _chargeNeedsRelease = _input != null && _input.HeavyHeld;
        }

        void StartMove(HeroMove move)
        {
            _move = move;
            _currentIsHeavy = move == HeroMove.Heavy || move == HeroMove.ChargedHeavy || move == HeroMove.Plunge;
            _comboIndex = move == HeroMove.Light2 ? 1 : move == HeroMove.Light3 ? 2 : move == HeroMove.Light4 ? 3 : move == HeroMove.AirLight2 ? 1 : 0;
            _phase = AttackPhase.Startup;
            _phaseTimer = 0f;
            _hitThisSwing = false;
            _queuedLight = false;
            _queuedHeavy = false;
            _light4Window = 0f;
            if (move == HeroMove.AirLight1 || move == HeroMove.AirLight2)
            {
                _airLights++;
                if (_motor != null)
                    _motor.AirAttackHover = true;
            }
            if (move == HeroMove.Plunge)
            {
                _plungeLanded = false;
                _plungeHits.Clear();
                _motor?.BeginPlunge();
            }
            if (move == HeroMove.Riposte && _riposteAttacker != null)
            {
                Vector3 to = _riposteAttacker.transform.position - transform.position;
                to.y = 0f;
                if (to.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.LookRotation(to.normalized, Vector3.up);
                IsGuarding = false;
                if (_vitals != null)
                    _vitals.IsGuarding = false;
            }
            float step = move == HeroMove.Light4 ? 0.4f : _currentIsHeavy ? 0.5f : _comboIndex >= 2 ? 0.5f : 0.3f;
            if (move != HeroMove.Riposte && move != HeroMove.Plunge && move != HeroMove.AirLight1 && move != HeroMove.AirLight2)
                StepForward(step);
            LastCombatEvent = move.ToString();
            PoseVisual(move);
        }

        void StartAttack(bool heavy, int comboIndex)
        {
            if (heavy)
                StartMove(HeroMove.Heavy);
            else if (comboIndex <= 0)
                StartMove(HeroMove.Light1);
            else if (comboIndex == 1)
                StartMove(HeroMove.Light2);
            else if (comboIndex == 2)
                StartMove(HeroMove.Light3);
            else
                StartMove(HeroMove.Light4);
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

        readonly float[] _abilityBuffers = new float[3];
        readonly System.Collections.Generic.Dictionary<string, float> _abilityCooldowns = new System.Collections.Generic.Dictionary<string, float>();
        float _abilityGap;
        string _activeAbility;
        bool _abilityHitLanded;
        public float AbilityGap => _abilityGap;
        public string ActiveAbility => _activeAbility;
        public float QuickDrawBuffer => _quickDrawBuffer;
        public bool HasTurret => _turret != null;

        void TryStartSignature()
        {
            var run = Game.Flow.RunState.Instance;
            if (run == null)
                return;
            for (int slot = 0; slot < 3; slot++)
            {
                if (_abilityBuffers[slot] <= 0f)
                    continue;
                string id = run.EquippedAbilityAt(slot);
                _abilityBuffers[slot] = 0f;
                if (string.IsNullOrEmpty(id))
                    continue;
                StartAbility(id, slot);
                return;
            }
        }

        void StartAbility(string id, int slot)
        {
            if (_abilityGap > 0f || !string.IsNullOrEmpty(_activeAbility))
            {
                RefuseAbility();
                return;
            }
            if (_abilityCooldowns.TryGetValue(id, out float left) && left > 0f)
            {
                RefuseAbility();
                return;
            }
            _directAbilityStart = true;
            bool started = id switch
            {
                "FoundryPiston" => TryStartFoundryPiston(),
                "PocketAstrolabe" => TryStartPocketAstrolabe(),
                "FieldPrism" => TryStartFieldPrism(),
                "CommandSweep" => TryStartCommandSweep(),
                "WheelstepRhythm" => TryStartWheelstep(),
                "FoldstepDraw" => TryStartFoldstep(),
                "SecondStep" => TryStartSecondStep(),
                "CatchlineDraw" => TryStartCatchline(),
                _ => false
            };
            _directAbilityStart = false;
            if (!started)
            {
                _quickDrawBuffer = 0f;
                RefuseAbility();
                return;
            }
            _abilityGap = 0.75f;
            _activeAbility = id;
            _abilityHitLanded = false;
            Game.Combat.CombatEvents.RaiseAbilityUsed(id, slot);
        }

        void RefuseAbility()
        {
            LastCombatEvent = "Ability refused";
            PlayRefusalClick();
        }

        bool AbilityBufferReady()
        {
            return _directAbilityStart || _quickDrawBuffer > 0f;
        }

        void PlayRefusalClick()
        {
            var source = GetComponent<AudioSource>();
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
            source.PlayOneShot(RefusalClip(), 0.35f);
        }

        static AudioClip _refusalClip;

        static AudioClip RefusalClip()
        {
            if (_refusalClip != null)
                return _refusalClip;
            const int samples = 800;
            _refusalClip = AudioClip.Create("AbilityRefusal", samples, 1, 22050, false);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
                data[i] = Mathf.Sin(i * 0.9f) * (1f - i / (float)samples) * 0.4f;
            _refusalClip.SetData(data, 0);
            return _refusalClip;
        }

        void TickAbilityClocks(float dt)
        {
            if (_abilityGap > 0f)
                _abilityGap -= dt;
            var keys = new System.Collections.Generic.List<string>(_abilityCooldowns.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                float next = _abilityCooldowns[keys[i]] - dt;
                _abilityCooldowns[keys[i]] = next;
                if (next <= 0f)
                    _abilityCooldowns.Remove(keys[i]);
            }
            if (_abilityGap <= 0f && _pistonPhase <= 0 && _quickDrawPhase <= 0 && _lanternStartup <= 0f)
                _activeAbility = null;
        }

        public string HandlerFor(string abilityId)
        {
            switch (abilityId)
            {
                case "CommandSweep": return "CommandSweep";
                case "WheelstepRhythm": return "WheelstepRhythm";
                case "PocketAstrolabe": return "PocketAstrolabe";
                case "FoldstepDraw": return "FoldstepDraw";
                case "SecondStep": return "SecondStep";
                case "FoundryPiston": return "FoundryPiston";
                case "CatchlineDraw": return "CatchlineDraw";
                case "FieldPrism": return "FieldPrism";
                default: return null;
            }
        }

        bool TryStartFoundryPiston()
        {
            if (!AbilityBufferReady() || Cooling("FoundryPiston") || _phase != AttackPhase.Idle)
                return false;
            if (_motor != null && !_motor.IsGrounded)
                return false;
            if (!SpendSignatureMana("FoundryPiston"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["FoundryPiston"] = 8f;
            _pistonCooldown = 8f;
            _pistonPhase = 1;
            _pistonTimer = 0f;
            _pistonHit = false;
            _vitals?.BeginSuperArmor(0.60f);
            LastCombatEvent = "Foundry Piston";
            return true;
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

        bool TryStartPocketAstrolabe()
        {
            if (!AbilityBufferReady() || Cooling("PocketAstrolabe") || _phase != AttackPhase.Idle)
                return false;
            if (!SpendSignatureMana("PocketAstrolabe"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["PocketAstrolabe"] = 7f;
            _astroPhase = 1;
            _astroTimer = 0f;
            LastCombatEvent = "Pocket Astrolabe";
            return true;
            Vector3 origin = transform.position + Vector3.up * 1.1f;
            var hits = Physics.SphereCastAll(origin, 0.45f, transform.forward, 12f, hitMask, QueryTriggerInteraction.Ignore);
            int struck = 0;
            foreach (var hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                var target = hit.collider.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive)
                    continue;
                target.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = 26f * AbilityScale(),
                    PostureDamage = 24f * AbilityScale(),
                    Telegraph = TelegraphKind.None,
                    HitPoint = hit.point,
                    HitDirection = transform.forward,
                    AttackId = CombatEvents.NextAttackId(),
                    StolenAbility = true
                });
                struck++;
                if (struck >= 3)
                    break;
            }
        }

        bool TryStartFieldPrism()
        {
            if (!AbilityBufferReady() || Cooling("FieldPrism") || _phase != AttackPhase.Idle)
                return false;
            if (!SpendSignatureMana("FieldPrism"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["FieldPrism"] = 10f;
            LastCombatEvent = "Field Prism";
            if (_turret != null)
                Destroy(_turret);
            _turret = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _turret.name = "FieldPrismTurret";
            _turret.transform.position = transform.position + transform.right * 0.8f + Vector3.up;
            _turret.transform.localScale = Vector3.one * 0.4f;
            var prism = _turret.AddComponent<FieldPrismTurret>();
            prism.owner = this;
            prism.scale = AbilityScale();
            return true;
            ICombatTarget nearest = null;
            float best = 10f;
            var targets = CombatRegistry.DeathblowTargets;
            for (int i = 0; i < targets.Count; i++)
            {
                var target = targets[i] as ICombatTarget;
                if (target == null || !target.IsAlive || target.Transform == null)
                    continue;
                float dist = Vector3.Distance(transform.position, target.Transform.position);
                if (dist < best)
                {
                    best = dist;
                    nearest = target;
                }
            }
            if (nearest == null)
                return true;
            for (int shot = 0; shot < 6; shot++)
            {
                nearest.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = 4f * AbilityScale(),
                    PostureDamage = 3f * AbilityScale(),
                    Telegraph = TelegraphKind.None,
                    HitPoint = nearest.Transform.position,
                    HitDirection = (nearest.Transform.position - transform.position).normalized,
                    AttackId = CombatEvents.NextAttackId(),
                    StolenAbility = true,
                    Category = AttackCategory.Signature
                });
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
                bool landed = HitFeedback.Deliver(target, new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = 30f * AbilityScale(),
                    PostureDamage = 40f * AbilityScale(),
                    Telegraph = TelegraphKind.None,
                    HitPoint = hit.ClosestPoint(center),
                    HitDirection = transform.forward,
                    StolenAbility = true,
                    Category = AttackCategory.Signature
                });
                if (landed)
                    Game.Combat.GameFeel.Impact(hit.ClosestPoint(center), true);
            }
        }

        void TryStartQuickDraw()
        {
            if (_quickDrawBuffer <= 0f || _quickDrawCooldown > 0f || _phase != AttackPhase.Idle)
            {
                if (_quickDrawBuffer > 0f)
                {
                    _quickDrawBuffer = 0f;
                    PlayRefusalClick();
                }
                return;
            }
            if (_motor != null && !_motor.IsGrounded)
            {
                _quickDrawBuffer = 0f;
                PlayRefusalClick();
                return;
            }
            var resources = GetComponent<Game.Player.PlayerResources>();
            var tuning = resources != null ? resources.Tuning() : Game.Data.ResourceTuning.Load();
            if (resources != null && !resources.TrySpendMana(tuning.reversedTideCost))
            {
                _quickDrawBuffer = 0f;
                PlayRefusalClick();
                return;
            }
            _quickDrawBuffer = 0f;
            _quickDrawCooldown = 2f;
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
            float scale = FallbackSignatureScale(run);
            damage *= scale;
            posture *= scale;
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
                bool landed = HitFeedback.Deliver(target, new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = damage,
                    PostureDamage = posture,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = hit.ClosestPoint(center),
                    HitDirection = transform.forward,
                    Category = AttackCategory.ReversedTide
                });
                if (landed)
                    Game.Combat.GameFeel.Impact(hit.ClosestPoint(center), true);
                count++;
                if (count >= 3)
                    break;
            }
            if (count > 0)
                GetComponent<Game.Player.PlayerResources>()?.RefundMana(5f);
        }

        void TickAttack(float dt)
        {
            if (_phase == AttackPhase.Idle || _phase == AttackPhase.Charging || _move == HeroMove.Plunge)
                return;

            _phaseTimer += dt;
            AdvanceSwingPose();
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
                if (_motor != null)
                    _motor.AirAttackHover = false;
                var run = Game.Flow.RunState.Instance;
                int comboLimit = run != null && run.Light4Unlocked ? 3 : 2;
                if (canCancel && !_currentIsHeavy && _queuedLight && _comboIndex < comboLimit && _move != HeroMove.AirLight1 && _move != HeroMove.AirLight2 && _move != HeroMove.Riposte)
                {
                    StartAttack(false, _comboIndex + 1);
                    return;
                }
                if (canCancel && _queuedLight && _move == HeroMove.AirLight1)
                {
                    StartMove(HeroMove.AirLight2);
                    return;
                }
                if (_phaseTimer >= recovery)
                {
                    if (_comboIndex == 2 && run != null && run.Light4Unlocked)
                        _light4Window = 0.30f;
                    CancelAttack();
                }
            }
        }

        void GetCurrentTimings(out float startup, out float active, out float recovery, out float damage, out float posture, out float range)
        {
            if (_move == HeroMove.ChargedHeavy)
            {
                startup = tuning.chargedHeavyStartup;
                active = tuning.chargedHeavyActive;
                recovery = tuning.chargedHeavyRecovery;
                damage = ScaleLevel(tuning.chargedHeavyDamage, false);
                posture = ScaleLevel(tuning.chargedHeavyPosture, false);
                range = tuning.heavyRange;
                return;
            }
            if (_move == HeroMove.AirLight1 || _move == HeroMove.AirLight2)
            {
                startup = 0.08f;
                active = 0.08f;
                recovery = 0.20f;
                damage = ScaleLevel(8f, false);
                posture = ScaleLevel(6f, false);
                range = tuning.lightRange;
                return;
            }
            if (_move == HeroMove.Plunge)
            {
                startup = 0.20f;
                active = 0.02f;
                recovery = 0.30f;
                damage = ScaleLevel(22f, false);
                posture = ScaleLevel(25f, false);
                range = 2.5f;
                return;
            }
            if (_move == HeroMove.Riposte)
            {
                startup = 0.08f;
                active = 0.08f;
                recovery = 0.24f;
                damage = 18f;
                posture = 22f;
                range = tuning.lightRange;
                return;
            }
            if (_move == HeroMove.Light4)
            {
                startup = tuning.light4Startup;
                active = tuning.light4Active;
                recovery = tuning.light4Recovery;
                damage = ScaleLevel(tuning.light4Damage, false);
                posture = ScaleLevel(tuning.light4Posture, false);
                range = tuning.lightRange;
                return;
            }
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

        AttackCategory CurrentAttackCategory()
        {
            if (_move == HeroMove.Plunge)
                return AttackCategory.Plunge;
            if (_move == HeroMove.AirLight1 || _move == HeroMove.AirLight2)
                return AttackCategory.AerialLight;
            if (_currentIsHeavy)
                return AttackCategory.Heavy;
            return AttackCategory.Light;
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
                    HitDirection = transform.forward,
                    Category = CurrentAttackCategory()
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

                bool landed = HitFeedback.Deliver(target, info);
                _hitThisSwing = true;
                if (ignored)
                {
                    LastCombatEvent = "Hit ignored";
                    break;
                }

                bool armored = (boss != null && boss.IsArmored) || (conductor != null && conductor.IsArmored) || (heptarch != null && heptarch.IsArmored) || (sector2 != null && sector2.IsArmored);
                var result = armored ? PlayerAttackResult.Armored : PlayerAttackResult.Hit;
                if (landed)
                    CombatEvents.RaisePlayerAttack(result, hit.gameObject, CombatEvents.NextAttackId());
                else if (target is SquadRobot robot && robot.LastHitBlocked)
                    CombatEvents.RaisePlayerAttack(PlayerAttackResult.Blocked, hit.gameObject, CombatEvents.NextAttackId());
                _vitals?.AddFocus(tuning.hitFocusGain);
                LastCombatEvent = _currentIsHeavy ? "Heavy hit" : $"Light {_comboIndex + 1}";
                if (landed)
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
            var targets = CombatRegistry.DeathblowTargets;
            for (int i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                if (!CombatRegistry.IsLive(target))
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
            Vector3 delta = transform.position - anchor.position;
            if (target is Game.Bosses.ConductorBossController || target is Game.Bosses.HeptarchBossController)
                delta.y = 0f;
            float dist = delta.magnitude;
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
            var robot = CurrentDeathblowTarget as Game.Enemies.SquadRobot;
            bool robotWasAlive = robot != null && robot.IsAlive && robot.IsBroken;
            CurrentDeathblowTarget?.ReceiveDeathblow(gameObject);
            bool isFinal = (boss != null && boss.LastDeathblowWasFinal) || (conductor != null && conductor.LastDeathblowWasFinal) || (heptarch != null && heptarch.LastDeathblowWasFinal) || (sector2 != null && sector2.LastDeathblowWasFinal);
            DeathblowFeedback.Fire(segment, isFinal);
            bool robotKilled = robotWasAlive && robot != null && !robot.IsAlive;
            if (robot == null || robotKilled)
            {
                var deathResources = GetComponent<Game.Player.PlayerResources>();
                deathResources?.GainMana((deathResources.Tuning()).deathblowMana);
            }
            LastCombatEvent = "Deathblow impact";
        }

        void CancelAttack()
        {
            _phase = AttackPhase.Idle;
            _phaseTimer = 0f;
            _comboIndex = 0;
            if (_motor != null)
            {
                _motor.AirAttackHover = false;
                if (_motor.Plunging)
                    _motor.EndPlunge();
            }
            ResetVisual();
        }

        float ScaleLevel(float value, bool riposte)
        {
            if (riposte)
                return value;
            var run = Game.Flow.RunState.Instance;
            if (run == null)
                return value;
            if (run.Level >= 10)
                return value * 1.10f;
            if (run.Level >= 9)
                return value * 1.05f;
            return value;
        }

        void TickPlungeCombat()
        {
            if (_move != HeroMove.Plunge || _motor == null)
                return;
            if (_motor.Plunging)
            {
                StrikePlunge(false);
                return;
            }
            if (!_plungeLanded && _phase != AttackPhase.Idle)
            {
                _plungeLanded = true;
                StrikePlunge(true);
                _phase = AttackPhase.Recovery;
                _phaseTimer = 0f;
                return;
            }
            if (_plungeLanded && _phase == AttackPhase.Recovery)
            {
                _phaseTimer += CombatClock.StepSeconds;
                if (_phaseTimer >= 0.30f)
                    CancelAttack();
            }
        }

        void StrikePlunge(bool shockwave)
        {
            float radius = shockwave ? 2.5f : 2.2f;
            Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.4f, radius, hitMask, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive || !_plungeHits.Add(target))
                    continue;
                target.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = ScaleLevel(22f, false),
                    PostureDamage = ScaleLevel(25f, false),
                    Telegraph = TelegraphKind.RedUnparryable,
                    HitPoint = hit.ClosestPoint(transform.position),
                    HitDirection = Vector3.down,
                    Category = AttackCategory.Plunge
                });
            }
        }

        Transform _poseVisual;
        Animator _poseAnimator;
        Vector3 _pose;
        Vector3 _poseFrom;

        void PoseVisual(HeroMove move)
        {
            if (_poseVisual == null)
            {
                _poseVisual = transform.Find("Protagonist");
                if (_poseVisual == null)
                    return;
                _poseAnimator = _poseVisual.GetComponentInChildren<Animator>();
            }
            _poseFrom = _pose;
            if (move == HeroMove.Plunge)
                SetPose(new Vector3(18f, 0f, 10f));
        }

        /// <summary>Moves the stand-in swing with the combat timer, so hit lag holds it.</summary>
        void AdvanceSwingPose()
        {
            if (_poseVisual == null)
                return;
            if (SwingClipPlaying())
            {
                SetPose(Vector3.zero);
                return;
            }

            GetCurrentTimings(out float startup, out float active, out float recovery, out _, out _, out _);
            float time = _phaseTimer;
            if (_phase != AttackPhase.Startup)
                time += startup;
            if (_phase == AttackPhase.Recovery)
                time += active;

            Vector3 windUp, finish;
            switch (_move)
            {
                case HeroMove.Heavy:
                case HeroMove.ChargedHeavy:
                    windUp = new Vector3(-10f, -18f, 0f);
                    finish = new Vector3(16f, 14f, 6f);
                    break;
                case HeroMove.Light4:
                    windUp = new Vector3(10f, 24f, -6f);
                    finish = new Vector3(-12f, -24f, 10f);
                    break;
                case HeroMove.Riposte:
                    windUp = new Vector3(-8f, 0f, 0f);
                    finish = new Vector3(14f, 0f, 0f);
                    break;
                case HeroMove.Light2:
                case HeroMove.Light3:
                case HeroMove.AirLight2:
                    windUp = new Vector3(0f, 22f, 6f);
                    finish = new Vector3(8f, -22f, -10f);
                    break;
                default:
                    // The first cut draws from the left hip.
                    windUp = new Vector3(0f, -22f, -6f);
                    finish = new Vector3(8f, 22f, 10f);
                    break;
            }
            SetPose(PlaceholderSwing.Pose(_poseFrom, windUp, finish, time, startup, active, recovery));
        }

        bool SwingClipPlaying()
        {
            if (_poseAnimator == null || !_poseAnimator.isActiveAndEnabled || _poseAnimator.runtimeAnimatorController == null)
                return false;
            return _poseAnimator.IsInTransition(0) || !_poseAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle");
        }

        void SetPose(Vector3 pose)
        {
            _pose = pose;
            if (_poseVisual != null)
                _poseVisual.localRotation = Quaternion.Euler(pose);
        }

        void ResetVisual()
        {
            _pose = Vector3.zero;
            _poseFrom = Vector3.zero;
            var visual = transform.Find("Protagonist");
            if (visual != null)
                visual.localRotation = Quaternion.identity;
        }

        void OnEnable()
        {
            ParryResolver.OnParryResolved += HandlePerfectParry;
        }

        void OnDisable()
        {
            ParryResolver.OnParryResolved -= HandlePerfectParry;
        }

        void HandlePerfectParry(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            var run = Game.Flow.RunState.Instance;
            if (result == ContactResult.Perfect && defender == gameObject)
                GetComponent<Game.Player.PlayerResources>()?.GainMana((GetComponent<Game.Player.PlayerResources>()?.Tuning() ?? Game.Data.ResourceTuning.Load()).perfectParryMana);
            if (run == null || !run.RiposteUnlocked || result != ContactResult.Perfect || defender != gameObject)
                return;
            _riposteUntil = 0.60f;
            _riposteAttacker = attacker;
        }

        public float QuickDrawCooldown => _quickDrawCooldown;
        public float PistonCooldown => _pistonCooldown;
        public float LanternCooldown => _lanternCooldown;

        public void RestoreCooldowns(float quickDraw, float piston, float lantern)
        {
            _quickDrawCooldown = Mathf.Max(0f, quickDraw);
            _pistonCooldown = Mathf.Max(0f, piston);
            _lanternCooldown = Mathf.Max(0f, lantern);
        }

        static float FallbackSignatureScale(Game.Flow.RunState run)
        {
            return 1f;
        }

        bool SpendSignatureMana(string abilityId)
        {
            if (string.IsNullOrEmpty(abilityId))
                return true;
            var resources = GetComponent<Game.Player.PlayerResources>();
            if (resources == null)
                return true;
            return resources.TrySpendMana(resources.Tuning().SignatureCost(abilityId));
        }

        void RefundSignatureMana(string abilityId, float fraction)
        {
            var resources = GetComponent<Game.Player.PlayerResources>();
            if (resources == null || string.IsNullOrEmpty(abilityId))
                return;
            resources.RefundMana(resources.Tuning().SignatureCost(abilityId) * fraction);
        }

        float AbilityScale()
        {
            var run = Game.Flow.RunState.Instance;
            if (run == null)
                return 1f;
            float scale = run.AbilityMultiplier(run.SignatureAbility);
            if (run.PrinterTier >= 3)
                scale *= 1.05f;
            return scale;
        }

        public void DebugStartAbility(string id, int slot)
        {
            StartAbility(id, slot);
        }

        public void DebugArmRetryState()
        {
            _abilityGap = 0.75f;
            _activeAbility = "FieldPrism";
            _abilityCooldowns["FieldPrism"] = 4f;
            _abilityBuffers[0] = 0.2f;
            _turret = new GameObject("FieldPrismTurret");
        }

        public void ResetForRetry()
        {
            HitLag.Release(gameObject);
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
            _chargeTimer = 0f;
            _riposteUntil = 0f;
            _airLights = 0;
            _windowScale = 1f;
            CurrentDeathblowTarget = null;
            DeathblowPromptVisible = false;
            SheatheKatanaVisibility();
            _lanternHealed = 0f;
            _lanternCooldown = 0f;
            _lanternStartup = 0f;
            _lanternMark = null;
            _lanternMarkLeft = 0f;
            RefundInterruptedAbility();
            _abilityCooldowns.Clear();
            _abilityGap = 0f;
            _activeAbility = null;
            _abilityHitLanded = false;
            for (int i = 0; i < _abilityBuffers.Length; i++)
                _abilityBuffers[i] = 0f;
            _sweepPhase = 0;
            _sweepTimer = 0f;
            _wheelPhase = 0;
            _wheelTimer = 0f;
            _foldTimer = 0f;
            _secondTimer = 0f;
            _secondEcho = false;
            _secondTarget = null;
            _catchTimer = 0f;
            _catchTarget = null;
            _astroPhase = 0;
            _astroTimer = 0f;
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, false);
            if (_turret != null)
            {
                if (Application.isPlaying)
                    Destroy(_turret);
                else
                    DestroyImmediate(_turret);
                _turret = null;
            }
        }

        void RefundInterruptedAbility()
        {
            if (string.IsNullOrEmpty(_activeAbility) || _abilityHitLanded)
                return;
            var resources = GetComponent<Game.Player.PlayerResources>();
            float fraction = resources != null ? resources.Tuning().cancelRefundFraction : 0.5f;
            RefundSignatureMana(_activeAbility, fraction);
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
            RefundInterruptedAbility();
            _activeAbility = null;
            _abilityGap = 0f;
        }

        float _sweepTimer;
        int _sweepPhase;
        float _wheelTimer;
        int _wheelPhase;
        float _foldTimer;
        float _secondTimer;
        bool _secondEcho;
        ICombatTarget _secondTarget;
        float _catchTimer;
        ICombatTarget _catchTarget;
        float _astroTimer;
        int _astroPhase;
        GameObject _turret;

        bool TryStartCommandSweep()
        {
            if (!AbilityBufferReady() || Cooling("CommandSweep") || _phase != AttackPhase.Idle)
                return false;
            if (!SpendSignatureMana("CommandSweep"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["CommandSweep"] = 6f;
            _sweepPhase = 1;
            _sweepTimer = 0f;
            LastCombatEvent = "Command Sweep";
            return true;
        }

        bool TryStartWheelstep()
        {
            if (!AbilityBufferReady() || Cooling("WheelstepRhythm") || _phase != AttackPhase.Idle)
                return false;
            if (!SpendSignatureMana("WheelstepRhythm"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["WheelstepRhythm"] = 6f;
            _wheelPhase = 1;
            _wheelTimer = 0f;
            LastCombatEvent = "Wheelstep Rhythm";
            return true;
        }

        bool TryStartFoldstep()
        {
            if (!AbilityBufferReady() || Cooling("FoldstepDraw") || _phase != AttackPhase.Idle)
                return false;
            var target = NearestVisible(5f);
            if (target == null)
                return false;
            if (!SpendSignatureMana("FoldstepDraw"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["FoldstepDraw"] = 7f;
            Vector3 behind = target.Transform.position - target.Transform.forward * 1.2f;
            if (!Physics.Raycast(behind + Vector3.up * 2f, Vector3.down, 4f))
                behind = transform.position;
            var controller = GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;
            transform.position = behind;
            if (controller != null)
                controller.enabled = true;
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, true);
            _foldTimer = 0.15f;
            LastCombatEvent = "Foldstep Draw";
            HitOne(target, 28f, 30f);
            _abilityHitLanded = true;
            return true;
        }

        bool TryStartSecondStep()
        {
            if (!AbilityBufferReady() || Cooling("SecondStep") || _phase != AttackPhase.Idle)
                return false;
            if (!SpendSignatureMana("SecondStep"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["SecondStep"] = 6f;
            _secondTimer = 0.15f;
            _secondEcho = false;
            _secondTarget = NearestVisible(3f);
            LastCombatEvent = "Second Step";
            return true;
        }

        bool TryStartCatchline()
        {
            if (!AbilityBufferReady() || Cooling("CatchlineDraw") || _phase != AttackPhase.Idle)
                return false;
            _catchTarget = NearestVisible(10f);
            if (_catchTarget == null)
                return false;
            if (!SpendSignatureMana("CatchlineDraw"))
                return false;
            _quickDrawBuffer = 0f;
            _abilityCooldowns["CatchlineDraw"] = 7f;
            _catchTimer = 0.15f;
            LastCombatEvent = "Catchline Draw";
            return true;
        }

        bool Cooling(string id)
        {
            return _abilityCooldowns.TryGetValue(id, out float left) && left > 0f;
        }

        void TickSignatureMoves(float dt)
        {
            if (_sweepPhase > 0)
            {
                _sweepTimer += dt;
                if (_sweepPhase == 1 && _sweepTimer >= 0.20f)
                {
                    _sweepPhase = 2;
                    SweepHit(24f, 28f, 5, 3.5f, 150f);
                }
                if (_sweepTimer >= 0.70f)
                    _sweepPhase = 0;
            }
            if (_wheelPhase > 0)
            {
                _wheelTimer += dt;
                if (_wheelPhase == 1 && _wheelTimer >= 0.15f)
                {
                    _wheelPhase = 2;
                    SweepHit(14f, 12f, 4, 2.5f, 360f);
                }
                if (_wheelPhase == 2 && _wheelTimer >= 0.45f)
                {
                    _wheelPhase = 3;
                    SweepHit(16f, 18f, 4, 2.5f, 360f);
                }
                if (_wheelTimer >= 0.90f)
                    _wheelPhase = 0;
            }
            if (_foldTimer > 0f)
            {
                _foldTimer -= dt;
                if (_foldTimer <= 0f)
                    _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, false);
            }
            if (_secondTimer > 0f || _secondEcho)
            {
                if (_secondTimer > 0f)
                {
                    _secondTimer -= dt;
                    if (_secondTimer <= 0f && _secondTarget != null && _secondTarget.IsAlive)
                    {
                        HitOne(_secondTarget, 15f, 15f);
                        _secondEcho = true;
                        _secondTimer = -0.40f;
                    }
                }
                else if (_secondEcho)
                {
                    _secondTimer += dt;
                    if (_secondTimer >= 0f)
                    {
                        if (_secondTarget != null && _secondTarget.IsAlive && Vector3.Distance(transform.position, _secondTarget.Transform.position) <= 4f)
                            HitOne(_secondTarget, 15f, 15f, true);
                        _secondEcho = false;
                        _secondTarget = null;
                    }
                }
            }
            if (_catchTimer > 0f)
            {
                _catchTimer -= dt;
                if (_catchTimer <= 0f && _catchTarget != null && _catchTarget.IsAlive)
                {
                    bool heavy = _catchTarget is Game.Combat.IDeathblowTarget;
                    if (!heavy)
                    {
                        Vector3 dest = transform.position + transform.forward * 1.5f;
                        _catchTarget.Transform.position = dest;
                        HitOne(_catchTarget, 16f, 16f);
                    }
                    else
                        HitOne(_catchTarget, 24f, 24f, true);
                    _catchTarget = null;
                }
            }
            if (_astroPhase > 0)
            {
                _astroTimer += dt;
                if (_astroPhase == 1 && _astroTimer >= 0.20f)
                {
                    _astroPhase = 2;
                    FireAstrolabe();
                }
                if (_astroTimer >= 0.60f)
                    _astroPhase = 0;
            }
        }

        void SweepHit(float damage, float posture, int max, float radius, float arc)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, radius, hitMask, QueryTriggerInteraction.Ignore);
            int count = 0;
            var seen = new System.Collections.Generic.HashSet<ICombatTarget>();
            foreach (var hit in hits)
            {
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive || target.Transform == transform || !seen.Add(target))
                    continue;
                Vector3 to = target.Transform.position - transform.position;
                to.y = 0f;
                if (arc < 359f && Vector3.Angle(transform.forward, to) > arc * 0.5f)
                    continue;
                HitOne(target, damage, posture);
                _abilityHitLanded = true;
                count++;
                if (count >= max)
                    break;
            }
        }

        void HitOne(ICombatTarget target, float damage, float posture, bool remote = false)
        {
            target.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage * AbilityScale(),
                PostureDamage = posture * AbilityScale(),
                Telegraph = TelegraphKind.None,
                HitPoint = target.Transform.position,
                HitDirection = transform.forward,
                StolenAbility = true,
                Category = AttackCategory.Signature,
                Remote = remote
            });
        }

        ICombatTarget NearestVisible(float range)
        {
            ICombatTarget bestTarget = null;
            float best = range;
            foreach (var hit in Physics.OverlapSphere(transform.position, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                var target = hit.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive || target.Transform == transform)
                    continue;
                float dist = Vector3.Distance(transform.position, target.Transform.position);
                if (dist < best)
                {
                    best = dist;
                    bestTarget = target;
                }
            }
            return bestTarget;
        }

        void FireAstrolabe()
        {
            Vector3 origin = transform.position + Vector3.up * 1.1f;
            var hits = Physics.SphereCastAll(origin, 0.45f, transform.forward, 12f, hitMask, QueryTriggerInteraction.Ignore);
            int struck = 0;
            var seen = new System.Collections.Generic.HashSet<ICombatTarget>();
            foreach (var hit in hits)
            {
                var target = hit.collider.GetComponentInParent<ICombatTarget>();
                if (target == null || !target.IsAlive || target.Transform == transform || !seen.Add(target))
                    continue;
                HitOne(target, 26f, 24f, true);
                _abilityHitLanded = true;
                struck++;
                if (struck >= 3)
                    break;
            }
        }
    }
}
