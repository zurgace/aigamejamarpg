using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// MVP Heptarch Engine. Twin blades, laser sweep, charge, and the Phase 3
    /// core overdrive punch. Operators are holograms only.
    /// </summary>
    public class HeptarchBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, IBossHud
    {
        public string SpectaclePrompt => "PARRY  —  OVERDRIVE PUNCH";
        public string NameplateSuffix => "Heptarch Engine";
        [SerializeField] SectorData sector;
        [SerializeField] Transform player;

        public Transform Transform => transform;
        public Transform DeathblowAnchor => _core != null ? _core : transform;
        public bool IsAlive => _state != State.Shutdown && _state != State.Ending;
        public bool IsBroken => _state == State.Broken || _state == State.ForcedBroken;
        public bool IsInvulnerable => _state == State.Intro || _state == State.Deathblow || _state == State.Transition || _state == State.Ending;
        public bool CanReceiveDeathblow => IsBroken && IsAlive && _coreExposed;
        public bool ForcedBreak => _state == State.ForcedBroken;
        public bool IsArmored => _armorTimer > 0f;
        public bool LastDeathblowWasFinal { get; private set; }
        public bool SpectacleActive { get; private set; }
        public TelegraphKind CurrentTelegraph { get; private set; }
        public float LockOnReleaseDistance => sector != null ? sector.lockOnReleaseDistance : 44f;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => sector != null ? sector.hpPerSegment : 360f;
        public float Posture => _posture;
        public float MaxPosture => 150f;
        public string DisplayName => "Heptarch Engine";
        public string LastBanter { get; set; } = "";
        public bool NameplateVisible { get; private set; }
        public int PerfectParryCount => _perfectCount;
        public string CurrentMoveId => _moveId;
        public int BladeHit => _bladeHit;
        public bool CoreExposed => _coreExposed;
        public bool EndingReady { get; private set; }
        public bool FinalDeathblowStarted { get; private set; }
        public bool FightHeld { get; private set; } = true;

        enum State { Intro, Idle, Attack, Recovery, Stagger, Broken, ForcedBroken, Deathblow, Transition, Shutdown, Ending }

        State _state = State.Intro;
        int _phase = 1;
        int _segment = 1;
        float _hp;
        float _posture;
        float _armorTimer;
        float _introElapsed;
        float _idleTimer = 1.2f;
        float _stateTimer;
        float _breakElapsed;
        float _transitionElapsed;
        float _timeSincePosture = 999f;
        int _perfectCount;
        int _spectacleMisses;
        int _attackId;
        int _bladeHit;
        int _bladeWarned;
        bool _introSeen;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        bool _coreExposed;
        bool _hitThisSwing;
        bool _spectacleResolved;
        float _spectacleLeft;
        float _spectacleRamp;
        string _moveId;
        float _laserAngle;
        Vector3 _chargeDir;
        Transform _core;
        Material _material;
        PlayerVitals _playerVitals;
        readonly System.Random _rng = new System.Random();
        float _farTimer;
        float _punchCooldown;
        float _abilityHpThisSegment;
        readonly System.Collections.Generic.List<HeptarchMissile> _missiles = new System.Collections.Generic.List<HeptarchMissile>();
        int _missilesFired;

        public void Configure(SectorData sectorData, Transform playerTransform)
        {
            sector = sectorData;
            player = playerTransform;
            BuildBody();
            ResetEncounter();
        }

        void BuildBody()
        {
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                _material = renderer.material;
                _material.color = new Color(0.28f, 0.32f, 0.36f);
            }
            if (_core == null)
            {
                var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                core.name = "HeptarchCore";
                core.transform.SetParent(transform, false);
                core.transform.localPosition = new Vector3(0f, 0.15f, 0.45f);
                core.transform.localScale = Vector3.one * 0.18f;
                core.GetComponent<Renderer>().material.color = new Color(0.95f, 0.90f, 0.85f);
                core.AddComponent<Game.Combat.CombatHitRelay>().owner = this;
                _core = core.transform;
            }
        }

        public void BeginFight()
        {
            FightHeld = false;
        }

        public void RetryEncounter()
        {
            _introSeen = true;
            FightHeld = true;
            RestoreTime();
            SetPlayerLock(false);
            ResetEncounter();
        }

        public void ResetEncounter()
        {
            _phase = 1;
            _segment = 1;
            _hp = MaxHp;
            _posture = 0f;
            _armorTimer = 0f;
            _state = State.Intro;
            _introElapsed = 0f;
            _idleTimer = 1.2f;
            _perfectCount = 0;
            _spectacleMisses = 0;
            _deathblowApplied = false;
            _pendingTransition = false;
            _pendingShutdown = false;
            _coreExposed = false;
            LastDeathblowWasFinal = false;
            EndingReady = false;
            FinalDeathblowStarted = false;
            _abilityHpThisSegment = 0f;
            _farTimer = 0f;
            _punchCooldown = 0f;
            ClearMissiles();
            CurrentTelegraph = TelegraphKind.None;
            NameplateVisible = _introSeen;
            LastBanter = _introSeen ? "" : OperatorLine(0, FinalIntroLine());
            SpectacleActive = false;
            RestoreTime();
            transform.position = new Vector3(0f, 6f, 12f);
            transform.localScale = new Vector3(4f, 6f, 4f);
            if (_core != null)
            {
                _core.SetParent(transform, false);
                _core.localPosition = new Vector3(0f, 0.15f, 0.45f);
            }
        }

        void OnEnable()
        {
            CombatRegistry.Register(this);
            ParryResolver.OnParryResolved += HandleParryResolved;
        }

        void OnDisable()
        {
            CombatRegistry.Unregister(this);
            ParryResolver.OnParryResolved -= HandleParryResolved;
        }

        void HandleParryResolved(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            if (attacker != gameObject)
                return;
            if (result == ContactResult.Perfect || result == ContactResult.Normal)
                NotifyParried(result == ContactResult.Perfect ? ParryResult.Perfect : ParryResult.Normal, defender);
        }

        void Update()
        {
            if (FightHeld)
                return;
            if (player == null)
            {
                var vitals = FindAnyObjectByType<PlayerVitals>();
                if (vitals != null)
                {
                    player = vitals.transform;
                    _playerVitals = vitals;
                }
            }

            if (!Game.Flow.PauseMenu.IsPaused)
                TickSequence(Time.unscaledDeltaTime);
            if (SpectacleActive && !Game.Flow.PauseMenu.IsPaused)
                TickSpectacle();

            CombatClock.Ensure();
            for (int i = 0; i < CombatClock.StepsThisFrame; i++)
                TickCombat(CombatClock.StepSeconds);
        }

        void TickSequence(float dt)
        {
            if (_state == State.Intro)
            {
                _introElapsed += dt;
                float duration = _introSeen ? 24f / 7f : 48f / 7f;
                float nameplateAt = _introSeen ? 0f : 24f / 7f;
                NameplateVisible = _introElapsed >= nameplateAt;
                SetPlayerLock(true);
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(0f, 6f, 0f), 4f * dt);
                if (_introElapsed >= duration)
                {
                    _introSeen = true;
                    NameplateVisible = false;
                    SetPlayerLock(false);
                    _state = State.Idle;
                    transform.position = new Vector3(0f, 6f, 0f);
                }
                return;
            }

            if (_state == State.Deathblow)
                _transitionElapsed += dt;

            if (_state == State.Transition)
            {
                SetPlayerLock(true);
                _transitionElapsed += dt;
                if (_transitionElapsed >= 48f / 7f)
                {
                    _state = State.Idle;
                    _armorTimer = 1f;
                    _idleTimer = _phase == 2 ? 1f : 0.8f;
                    SetPlayerLock(false);
                    _coreExposed = false;
                    if (_core != null)
                    {
                        _core.SetParent(transform, false);
                        _core.localPosition = new Vector3(0f, 0.15f, 0.45f);
                    }
                }
            }
        }

        void TickCombat(float dt)
        {
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            if (_punchCooldown > 0f)
                _punchCooldown -= dt;
            TickMissiles(dt);
            if (!IsAlive || _state == State.Intro || _state == State.Transition || _state == State.Deathblow || _state == State.Shutdown || _state == State.Ending)
                return;

            if (_state == State.Broken || _state == State.ForcedBroken)
            {
                TickBreak(dt);
                return;
            }
            if (_state == State.Stagger)
            {
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                    EnterIdle();
                return;
            }

            Regen(dt);
            FacePlayer(dt);
            if (Distance() > 18f)
                _farTimer += dt;
            else
                _farTimer = 0f;
            if (_state == State.Idle)
            {
                _idleTimer -= dt;
                if (_idleTimer <= 0f)
                    StartMove(PickMove());
                return;
            }
            if (_state == State.Attack || _state == State.Recovery)
                TickAttack(dt);
        }

        string PickMove()
        {
            float dist = Distance();
            if (_farTimer >= 3f && dist > 18f)
            {
                _farTimer = 0f;
                if (_phase >= 3 && _punchCooldown <= 0f)
                    return "punch";
                if (_phase >= 2)
                    return "charge";
            }
            if (dist > 9f && dist <= 16f)
                WalkTowardPlayer();
            int blades = _phase == 1 ? 60 : _phase == 2 ? 40 : 30;
            int laser = _phase == 1 ? 40 : _phase == 2 ? 25 : 20;
            int charge = _phase >= 2 ? 20 : 0;
            int missiles = Game.Flow.BuildProfile.Target && _phase >= 2 ? (_phase == 2 ? 15 : 10) : 0;
            int punch = _phase >= 3 && _punchCooldown <= 0f ? 20 : 0;
            int total = blades + laser + charge + missiles + punch;
            int roll = _rng.Next(total);
            if (roll < blades)
                return "blades";
            if (roll < blades + laser)
                return "laser";
            if (roll < blades + laser + charge)
                return "charge";
            if (roll < blades + laser + charge + missiles)
                return "missiles";
            return "punch";
        }

        void WalkTowardPlayer()
        {
            if (player == null)
                return;
            Vector3 goal = player.position;
            goal.y = 6f;
            Vector3 next = Vector3.MoveTowards(transform.position, goal, 4f * CombatClock.StepSeconds);
            Vector3 flat = new Vector3(next.x, 0f, next.z);
            if (flat.magnitude > 16f)
                flat = flat.normalized * 16f;
            transform.position = new Vector3(flat.x, 6f, flat.z);
        }

        void StartMove(string id)
        {
            _moveId = id;
            _state = State.Attack;
            _stateTimer = 0f;
            _bladeHit = 0;
            _bladeWarned = 0;
            _hitThisSwing = false;
            _attackId = CombatEvents.NextAttackId();
            bool white = id == "blades" || id == "punch" || id == "missiles";
            _missilesFired = 0;
            CurrentTelegraph = white ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
            SetTint(white ? Color.white : new Color(0.878f, 0.251f, 0.184f));
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            if (id == "punch")
            {
                _punchCooldown = 12f;
                CombatEvents.RaiseGiantPunchWindupStarted(gameObject, _attackId);
            }
            if (id == "laser" && player != null)
                _laserAngle = Mathf.Atan2(player.position.x - transform.position.x, player.position.z - transform.position.z) * Mathf.Rad2Deg - 60f;
            if (id == "charge" && player != null)
            {
                _chargeDir = player.position - transform.position;
                _chargeDir.y = 0f;
                if (_chargeDir.sqrMagnitude < 0.01f)
                    _chargeDir = transform.forward;
                _chargeDir.Normalize();
            }
        }

        void TickAttack(float dt)
        {
            if (_state == State.Recovery)
            {
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                    EnterIdle();
                return;
            }

            _stateTimer += dt;
            if (_moveId == "blades")
            {
                TickBlades();
                return;
            }

            float startup = _moveId == "laser" ? 1.1f : _moveId == "charge" || _moveId == "missiles" ? 1f : 1.2f;
            if (_stateTimer < startup)
                return;
            if (_moveId == "punch")
            {
                if (!SpectacleActive)
                    BeginSpectacle();
                return;
            }
            if (_stateTimer < startup + CombatClock.StepSeconds * 1.5f)
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);

            if (_moveId == "laser")
            {
                _laserAngle += 120f / 0.6f * dt;
                TryLaserHit();
                if (_stateTimer >= startup + 0.6f)
                    BeginRecovery(0.9f);
            }
            else if (_moveId == "charge")
            {
                Vector3 next = transform.position + _chargeDir * 24f * dt;
                Vector3 flat = new Vector3(next.x, 0f, next.z);
                if (flat.magnitude < 16f)
                    transform.position = new Vector3(next.x, 6f, next.z);
                else
                    WalkTowardPlayer();
                TryChargeHit();
                if (_stateTimer >= startup + 22f / 24f)
                    BeginRecovery(1.1f);
            }
            else if (_moveId == "missiles")
            {
                while (_missilesFired < 4 && _stateTimer >= startup + _missilesFired * 0.30f)
                    FireMissile();
                if (_missilesFired >= 4 && _stateTimer >= startup + 0.90f)
                    BeginRecovery(0.80f);
            }
        }

        void FireMissile()
        {
            _missilesFired++;
            if (player == null)
                return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "HeptarchMissile";
            go.transform.position = transform.position + Vector3.up * 2f + transform.right * ((_missilesFired % 2 == 0) ? 1.2f : -1.2f);
            go.transform.localScale = Vector3.one * 0.45f;
            go.GetComponent<Renderer>().material.color = Color.white;
            var collider = go.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = false;
            var missile = go.AddComponent<HeptarchMissile>();
            Vector3 dir = player.position - go.transform.position;
            missile.Launch(this, player, dir, CombatEvents.NextAttackId());
            _missiles.Add(missile);
            CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
        }

        void TickMissiles(float dt)
        {
            for (int i = _missiles.Count - 1; i >= 0; i--)
            {
                var missile = _missiles[i];
                if (missile == null || missile.Spent)
                {
                    _missiles.RemoveAt(i);
                    continue;
                }
                missile.Tick(dt);
            }
        }

        public void NotifyMissileContact(HeptarchMissile missile, ParryResult result)
        {
            if (missile == null)
                return;
            if (result == ParryResult.Perfect)
            {
                AddPosture(18f);
                missile.Reflect();
                return;
            }
            AddPosture(12f);
            missile.Expire();
        }

        void ClearMissiles()
        {
            for (int i = 0; i < _missiles.Count; i++)
            {
                if (_missiles[i] != null)
                    _missiles[i].Expire();
            }
            _missiles.Clear();
        }

        void TickBlades()
        {
            float[] starts = { 0.70f, 1.20f, 1.70f, 2.55f };
            float[] warns = { 0f, 0.85f, 1.35f, 1.70f };
            if (_bladeHit < 4 && _bladeHit > 0 && _bladeWarned < _bladeHit && _stateTimer >= warns[_bladeHit])
            {
                _bladeWarned = _bladeHit;
                _attackId = CombatEvents.NextAttackId();
                CurrentTelegraph = TelegraphKind.WhiteParryable;
                CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            }
            if (_bladeHit < 4 && _stateTimer >= starts[_bladeHit])
            {
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                TryBladeHit();
                _bladeHit++;
            }
            if (_bladeHit >= 4 && _stateTimer >= 2.55f + 0.1f)
                BeginRecovery(0.9f);
        }

        void TryBladeHit()
        {
            if (player == null)
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            if (to.magnitude > 9f || Vector3.Angle(transform.forward, to) > 80f)
                return;
            HitPlayer(12f, 18f, TelegraphKind.WhiteParryable);
        }

        void TryLaserHit()
        {
            if (_hitThisSwing || player == null)
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            float angle = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            float delta = Mathf.DeltaAngle(_laserAngle, angle);
            if (to.magnitude > 18f || Mathf.Abs(delta) > 8f || PlayerFeet() >= 1.2f)
                return;
            _hitThisSwing = true;
            HitPlayer(20f, 25f, TelegraphKind.RedUnparryable);
        }

        void TryChargeHit()
        {
            if (_hitThisSwing || player == null)
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            Vector3 side = Vector3.Cross(Vector3.up, _chargeDir);
            if (Mathf.Abs(Vector3.Dot(to, side)) > 3f || Vector3.Dot(to, _chargeDir) < -1f || Vector3.Dot(to, _chargeDir) > 6f)
                return;
            _hitThisSwing = true;
            HitPlayer(26f, 35f, TelegraphKind.RedUnparryable);
        }

        void HitPlayer(float damage, float posture, TelegraphKind telegraph)
        {
            player.GetComponent<ICombatTarget>()?.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = telegraph,
                HitPoint = player.position,
                HitDirection = (player.position - transform.position).normalized,
                AttackId = _attackId
            });
        }

        void BeginSpectacle()
        {
            if (_hp <= 0f)
            {
                EnterForcedBreak();
                return;
            }
            SpectacleActive = true;
            _spectacleResolved = false;
            _spectacleLeft = _spectacleMisses >= 2 ? 0.9f : 0.6f;
            Time.timeScale = 0.2f;
            CurrentTelegraph = TelegraphKind.WhiteParryable;
            CombatEvents.RaiseGiantPunchSlowMoStarted(gameObject, _attackId);
        }

        void TickSpectacle()
        {
            if (_spectacleRamp > 0f)
            {
                _spectacleRamp -= Time.unscaledDeltaTime;
                Time.timeScale = Mathf.Lerp(0.2f, 1f, 1f - Mathf.Clamp01(_spectacleRamp / 0.15f));
                if (_spectacleRamp <= 0f)
                    RestoreTime();
                return;
            }

            _spectacleLeft -= Time.unscaledDeltaTime;
            var input = player != null ? player.GetComponent<Game.Input.GameInputReader>() : null;
            if (!_spectacleResolved && input != null && input.ParryPressed)
            {
                _spectacleResolved = true;
                AddPosture(40f);
                CountPerfect();
                _spectacleMisses = 0;
                player.GetComponent<ParryResolver>()?.Emit(ContactResult.Perfect, gameObject, player.gameObject, _attackId);
                EndSpectacle();
                return;
            }
            if (_spectacleLeft <= 0f && !_spectacleResolved)
            {
                _spectacleResolved = true;
                _spectacleMisses++;
                _perfectCount = 0;
                if (_playerVitals == null && player != null)
                    _playerVitals = player.GetComponent<PlayerVitals>();
                _playerVitals?.ReceiveSpectacleMiss(35f, 50f);
                EndSpectacle();
            }
        }

        void EndSpectacle()
        {
            SpectacleActive = false;
            _spectacleRamp = 0.15f;
            BeginRecovery(1.2f);
        }

        void BeginRecovery(float seconds)
        {
            _state = State.Recovery;
            _stateTimer = seconds;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(new Color(0.28f, 0.32f, 0.36f));
        }

        void EnterIdle()
        {
            _state = State.Idle;
            _moveId = null;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(new Color(0.28f, 0.32f, 0.36f));
            _idleTimer = _phase == 1 ? 1.2f : _phase == 2 ? 1f : 0.8f;
        }

        void TickBreak(float dt)
        {
            _breakElapsed += dt;
            if (!_coreExposed && _breakElapsed >= 0.5f)
                ExposeCore();
            if (_state == State.Broken)
            {
                if (_hp <= 0f)
                {
                    EnterForcedBreak();
                    return;
                }
                if (_coreExposed && _breakElapsed >= 3f)
                    RecoverFromBreak();
            }
        }

        void ExposeCore()
        {
            if (_coreExposed || _core == null)
                return;
            _coreExposed = true;
            _core.SetParent(null, true);
            Vector3 toward = player != null ? player.position : transform.position + Vector3.back;
            Vector3 flat = toward - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.01f)
                flat = Vector3.back;
            Vector3 land = transform.position + flat.normalized * Mathf.Min(6f, Mathf.Max(2.5f, flat.magnitude - 1.5f));
            Vector3 landFlat = new Vector3(land.x, 0f, land.z);
            if (landFlat.magnitude > 18f)
                landFlat = landFlat.normalized * 18f;
            land = new Vector3(landFlat.x, 1.5f, landFlat.z);
            _core.position = land;
            _core.localScale = Vector3.one * 0.8f;
        }

        void RecoverFromBreak()
        {
            _posture = 0f;
            _armorTimer = 1f;
            _coreExposed = false;
            if (_core != null)
            {
                _core.SetParent(transform, false);
                _core.localPosition = new Vector3(0f, 0.15f, 0.45f);
                _core.localScale = Vector3.one * 0.18f;
            }
            EnterIdle();
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            float damage = attack.Damage;
            float posture = attack.PostureDamage;
            if (attack.StolenAbility)
            {
                damage *= 0.60f;
                posture *= 0.50f;
                float room = Mathf.Max(0f, 90f - _abilityHpThisSegment);
                damage = Mathf.Min(damage, room);
                _abilityHpThisSegment += damage;
            }
            _hp = Mathf.Max(0f, _hp - damage);
            if (_state != State.Broken && _armorTimer <= 0f)
                AddPosture(posture);
            if (_hp <= 0f)
            {
                SpectacleActive = false;
                RestoreTime();
                EnterForcedBreak();
                return;
            }
            if (_posture >= MaxPosture && _state != State.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source) => AddPosture(amount);
        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (!IsAlive || IsBroken || _moveId != "blades" || _armorTimer > 0f)
                return;
            AddPosture(result == ParryResult.Perfect ? 27f : 18f);
            if (result == ParryResult.Perfect)
                CountPerfect();
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != State.Deathblow)
                return;
            _state = State.Deathblow;
            _deathblowApplied = false;
            _transitionElapsed = 0f;
            if (_segment >= 3)
                FinalDeathblowStarted = true;
            CurrentTelegraph = TelegraphKind.None;
            SpectacleActive = false;
            RestoreTime();
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (_deathblowApplied)
                return;
            _deathblowApplied = true;
            _state = State.Deathblow;
            LastDeathblowWasFinal = _segment >= 3;
            _pendingShutdown = LastDeathblowWasFinal;
            _pendingTransition = !LastDeathblowWasFinal;
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _pendingShutdown = false;
                _state = State.Shutdown;
                EndingReady = true;
                LastBanter = "You did it...";
                SetTint(new Color(0.12f, 0.12f, 0.13f));
                return;
            }
            if (_pendingTransition)
            {
                _pendingTransition = false;
                _segment++;
                _phase++;
                _hp = MaxHp;
                _posture = 0f;
                _perfectCount = 0;
                _state = State.Transition;
                _abilityHpThisSegment = 0f;
                LastBanter = _phase == 2
                    ? OperatorLine(1, "She's watching, you know.")
                    : OperatorLine(2, FinalIntroLine());
            }
        }

        void EnterBreak()
        {
            _state = State.Broken;
            _breakElapsed = 0f;
            _coreExposed = false;
            CurrentTelegraph = TelegraphKind.None;
            ClearMissiles();
            SpectacleActive = false;
            RestoreTime();
            SetTint(new Color(1f, 0.85f, 0.2f));
            _perfectCount = 0;
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _posture = MaxPosture;
            _state = State.ForcedBroken;
            _breakElapsed = 0f;
            _coreExposed = false;
            CurrentTelegraph = TelegraphKind.None;
            ClearMissiles();
            SpectacleActive = false;
            RestoreTime();
            SetTint(new Color(1f, 0.55f, 0.15f));
        }

        void AddPosture(float amount)
        {
            if (amount <= 0f || _armorTimer > 0f || IsBroken)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePosture = 0f;
            if (_posture >= MaxPosture)
                EnterBreak();
        }

        void CountPerfect()
        {
            if (_armorTimer > 0f)
                return;
            _perfectCount++;
            if (_perfectCount >= 3 && _posture < MaxPosture)
            {
                _perfectCount = 0;
                _state = State.Stagger;
                _stateTimer = 1.5f;
                CurrentTelegraph = TelegraphKind.None;
            }
        }

        void Regen(float dt)
        {
            if (IsBroken || SpectacleActive)
                return;
            _timeSincePosture += dt;
            if (_timeSincePosture < 3f || _posture <= 0f)
                return;
            float rate = _hp < MaxHp * 0.3f ? 3f : 6f;
            _posture = Mathf.Max(0f, _posture - rate * dt);
        }

        void FacePlayer(float dt)
        {
            if (player == null || _state == State.Attack)
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.01f)
                return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), 180f * dt);
        }

        float Distance()
        {
            if (player == null)
                return 999f;
            Vector3 d = player.position - transform.position;
            d.y = 0f;
            return d.magnitude;
        }

        float PlayerFeet()
        {
            if (player == null)
                return 0f;
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
                return player.position.y + controller.center.y - controller.height * 0.5f;
            return player.position.y;
        }

        void SetPlayerLock(bool locked)
        {
            if (_playerVitals == null && player != null)
                _playerVitals = player.GetComponent<PlayerVitals>();
            if (_playerVitals == null)
                return;
            var source = _state == State.Transition ? PlayerVitals.InvulnerabilitySource.PhaseTransition : PlayerVitals.InvulnerabilitySource.Intro;
            _playerVitals.SetInvulnerable(source, locked);
        }

        static string FinalIntroLine()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.Lineup != null && run.Lineup.pickedId == "G9")
                return "We built this together. Let's see you break it.";
            return "All seven of us built this. Let's see you break it.";
        }

        static string OperatorLine(int index, string line)
        {
            var run = Game.Flow.RunState.Instance;
            if (run == null || run.Lineup == null || run.Lineup.operatorIds == null || index < 0 || index >= run.Lineup.operatorIds.Count)
                return line;
            var girl = run.FindGirl(run.Lineup.operatorIds[index]);
            return girl != null ? girl.displayName + ": " + line : line;
        }

        void SetTint(Color color)
        {
            if (_material != null)
                _material.color = color;
        }

        void RestoreTime()
        {
            if (!Game.Flow.PauseMenu.IsPaused)
                Time.timeScale = 1f;
            _spectacleRamp = 0f;
        }

        void OnDestroy() => RestoreTime();
    }
}
