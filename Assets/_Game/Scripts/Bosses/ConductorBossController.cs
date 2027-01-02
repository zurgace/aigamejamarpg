using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Greybox Sector 3 Conductor with the shared Titan growth module.
    /// Moveset comes from BossArchetypeData. GirlData changes presentation only.
    /// </summary>
    public class ConductorBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, IBossHud
    {
        public string SpectaclePrompt => "PARRY  —  GIANT PUNCH";
        public string NameplateSuffix => "Sector 3";
        [SerializeField] BossArchetypeData archetype;
        [SerializeField] SectorData sector;
        [SerializeField] GirlData girl;
        [SerializeField] TitanModuleData titan;
        [SerializeField] Transform player;

        public Transform Transform => transform;
        public GirlData Girl => girl;
        public Transform DeathblowAnchor => _phase > 1 && _core != null ? _core : transform;
        public bool IsAlive => _state != State.Shutdown;
        public bool IsBroken => _state == State.Broken || _state == State.ForcedBroken;
        public bool IsInvulnerable => _state == State.Intro || _state == State.Deathblow || _state == State.Transition || _state == State.Shrink;
        public bool CanReceiveDeathblow => IsBroken && IsAlive && (_phase == 1 || _coreExposed);
        public bool ForcedBreak => _state == State.ForcedBroken;
        public bool IsArmored => _armorTimer > 0f;
        public bool LastDeathblowWasFinal { get; private set; }
        public bool SpectacleActive { get; private set; }
        public TelegraphKind CurrentTelegraph { get; private set; }
        public float LockOnReleaseDistance => sector != null ? sector.lockOnReleaseDistance : 52f;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => sector != null ? sector.hpPerSegment : 320f;
        public float Posture => _posture;
        public float MaxPosture => PostureForPhase(_phase);
        public string DisplayName => girl != null ? girl.displayName : "Astra";
        public string LastBanter { get; private set; } = "";
        public bool NameplateVisible { get; private set; }
        public bool IntroIsRetry { get; private set; }
        public int PerfectParryCount => _perfectCount;
        public string CurrentMoveId => _moveId;
        public int BoltIndex => _boltsFired;
        public System.Action<float, float> OnBossPostureChanged;

        enum State { Intro, Idle, Attack, Recovery, Stagger, Broken, ForcedBroken, Deathblow, Transition, Shrink, Shutdown }

        State _state = State.Intro;
        int _phase = 1;
        int _segment = 1;
        float _hp;
        float _posture;
        float _armorTimer;
        float _introElapsed;
        float _idleTimer;
        float _stateTimer;
        float _breakElapsed;
        float _transitionElapsed;
        float _shrinkElapsed;
        float _timeSincePostureGain = 999f;
        float _recoverySeconds;
        int _perfectCount;
        int _spectacleMisses;
        int _attackCount;
        int _boltsFired;
        int _attackId;
        bool _introSeen;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        bool _coreExposed;
        bool _hitThisSwing;
        bool _spectacleResolved;
        bool _doubleSecond;
        float _spectacleLeft;
        float _spectacleRamp;
        string _moveId;
        string _lastMoveId;
        int _sameMoveCount;
        Vector3 _stompPoint;
        Vector3 _lanceDir;
        float _ringRadius;
        readonly Dictionary<string, float> _cooldowns = new Dictionary<string, float>();
        System.Random _rng = new System.Random(23);
        Transform _core;
        Transform _gauntlet;
        Transform _disc;
        Transform _cr8;
        Material _material;
        PlayerVitals _playerVitals;
        readonly List<ConductorProjectile> _shots = new List<ConductorProjectile>();

        public void Configure(BossArchetypeData moveset, SectorData sectorData, GirlData girlData, TitanModuleData titanData, Transform playerTransform, Transform cr8)
        {
            archetype = moveset;
            sector = sectorData;
            girl = girlData;
            titan = titanData;
            player = playerTransform;
            _cr8 = cr8;
            BuildBody();
            ResetEncounter();
        }

        void Awake()
        {
            if (archetype == null)
                archetype = ConductorContentFactory.CreateConductorArchetype();
            if (sector == null)
                sector = ConductorContentFactory.CreateSector3();
            if (girl == null)
                girl = ConductorContentFactory.CreateAstra();
            if (titan == null)
                titan = ConductorContentFactory.CreateTitanModule();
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
            RestoreTime();
        }

        void BuildBody()
        {
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                _material = renderer.material;
                ApplyPalette();
            }

            if (_disc == null)
            {
                var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = "AstrolabeDisc";
                disc.transform.SetParent(transform, false);
                disc.transform.localPosition = new Vector3(0f, 0.4f, 0.7f);
                disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                disc.transform.localScale = new Vector3(0.7f, 0.04f, 0.7f);
                disc.GetComponent<Renderer>().material.color = girl != null ? girl.paletteAccent : new Color(0.79f, 0.64f, 0.36f);
                Destroy(disc.GetComponent<Collider>());
                _disc = disc.transform;
            }

            if (_gauntlet == null)
            {
                var gauntlet = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gauntlet.name = "TitanGauntlet";
                gauntlet.transform.SetParent(transform, false);
                gauntlet.transform.localPosition = new Vector3(0.55f, 0.15f, 0.35f);
                gauntlet.transform.localScale = new Vector3(0.4f, 0.3f, 0.65f);
                gauntlet.GetComponent<Renderer>().material.color = new Color(0.55f, 0.58f, 0.62f);
                gauntlet.AddComponent<Game.Combat.CombatHitRelay>().owner = this;
                _gauntlet = gauntlet.transform;

                var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                core.name = "TitanCore";
                core.transform.SetParent(_gauntlet, false);
                core.transform.localPosition = new Vector3(0f, 0.55f, 0f);
                core.transform.localScale = Vector3.one * 0.4f;
                core.GetComponent<Renderer>().material.color = new Color(0.95f, 0.90f, 0.85f);
                core.AddComponent<Game.Combat.CombatHitRelay>().owner = this;
                _core = core.transform;
            }

            SetTitanVisible(false);
        }

        public void RetryEncounter()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.ConductorDefeated)
            {
                RestoreDefeat();
                return;
            }
            _introSeen = true;
            RestoreTime();
            SetPlayerLock(false);
            ResetEncounter();
            transform.position = new Vector3(0f, 1f, 0f);
            transform.localScale = Vector3.one;
        }

        public void RestoreDefeat()
        {
            RestoreTime();
            SetPlayerLock(false);
            ClearShots();
            SetTitanVisible(false);
            transform.localScale = Vector3.one;
            _hp = 0f;
            _state = State.Shutdown;
            LastDeathblowWasFinal = true;
            CurrentTelegraph = TelegraphKind.None;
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
            _idleTimer = 0.9f;
            _attackCount = 0;
            _perfectCount = 0;
            _spectacleMisses = 0;
            _deathblowApplied = false;
            _pendingTransition = false;
            _pendingShutdown = false;
            _coreExposed = false;
            LastDeathblowWasFinal = false;
            CurrentTelegraph = TelegraphKind.None;
            IntroIsRetry = _introSeen;
            NameplateVisible = IntroIsRetry;
            LastBanter = IntroIsRetry ? "" : (girl != null ? girl.bossIntro : "");
            _cooldowns.Clear();
            _lastMoveId = null;
            _sameMoveCount = 0;
            transform.localScale = Vector3.one;
            AttachGauntlet();
            SetTitanVisible(false);
            RestoreCr8();
            SpectacleActive = false;
            RestoreTime();
            ClearShots();
            RaisePosture();
        }

        void Update()
        {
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

            if ((SpectacleActive || _spectacleRamp > 0f) && !Game.Flow.PauseMenu.IsPaused)
                TickSpectacle();

            CombatClock.Ensure();
            for (int i = 0; i < CombatClock.StepsThisFrame && !HitLag.IsFrozen(gameObject); i++)
                TickCombat(CombatClock.StepSeconds);
        }

        void TickSequence(float unscaledDt)
        {
            if (_state == State.Deathblow)
                _transitionElapsed += unscaledDt;

            if (_state == State.Intro)
            {
                _introElapsed += unscaledDt;
                float duration = IntroIsRetry ? RetryIntro() : IntroDuration();
                float nameplateAt = IntroIsRetry ? 0f : NameplateAt();
                NameplateVisible = _introElapsed >= nameplateAt;
                SetPlayerLock(true);
                bool skip = IntroIsRetry && _introElapsed >= 0.5f && SkipPressed();
                if (skip || _introElapsed >= duration)
                    FinishIntro();
                return;
            }

            if (_state == State.Transition)
            {
                SetPlayerLock(true);
                _transitionElapsed += unscaledDt;
                TickGrowth();
                if (_transitionElapsed >= TransitionDuration())
                    FinishTransition();
                return;
            }

            if (_state == State.Shrink)
            {
                _shrinkElapsed += unscaledDt;
                float t = Mathf.Clamp01(_shrinkElapsed / ShrinkTime());
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, t);
                if (_shrinkElapsed >= ShrinkTime())
                {
                    transform.localScale = Vector3.one;
                    _state = State.Shutdown;
                    Game.Flow.RunState.Instance?.MarkConductorDefeated();
                    ClearShots();
                    SetTitanVisible(false);
                    SetPlayerLock(false);
                    ApplyPalette();
                }
            }
        }

        void FinishIntro()
        {
            _introSeen = true;
            NameplateVisible = false;
            SetPlayerLock(false);
            _state = State.Idle;
            _idleTimer = 0.9f;
            LastBanter = "The Titan Core answers to whoever guards this spire.";
        }

        void TickGrowth()
        {
            float target = _phase >= 3 ? ScaleP3() : ScaleP2();
            float start = _phase >= 3 ? ScaleP2() : 1f;
            float growth = titan != null ? titan.growthSeconds : 2.4f;
            float growStart = 0.90f;
            float growEnd = growStart + growth;
            if (_phase == 2 && _transitionElapsed < 2.50f)
            {
                Vector3 marker = new Vector3(0f, transform.position.y, 12f);
                transform.position = Vector3.MoveTowards(transform.position, marker, 8f * Time.unscaledDeltaTime);
                if (player != null)
                {
                    Vector3 flat = player.position - transform.position;
                    flat.y = 0f;
                    if (flat.magnitude < 8f)
                    {
                        var motor = player.GetComponent<CharacterController>();
                        Vector3 push = (flat.sqrMagnitude > 0.01f ? flat.normalized : Vector3.back) * 4f * Time.unscaledDeltaTime;
                        if (motor != null)
                            motor.Move(push);
                    }
                }
            }

            if (_transitionElapsed >= growStart)
            {
                if (!_growthAudioStarted)
                {
                    _growthAudioStarted = true;
                    CombatEvents.RaiseTitanGrowthStarted(gameObject, _phase - 1, _phase);
                }
                if (_phase == 2 && !_coreAbsorbFired && _transitionElapsed >= 1.72f)
                {
                    _coreAbsorbFired = true;
                    CombatEvents.RaiseTitanCoreAbsorbed(gameObject);
                }
                float u = Mathf.Clamp01((_transitionElapsed - growStart) / growth);
                transform.localScale = Vector3.one * Mathf.Lerp(start, target, u);
                transform.position = new Vector3(transform.position.x, transform.localScale.y, transform.position.z);
                SetTitanVisible(true);
                if (!_growthEndedFired && _transitionElapsed >= growEnd)
                {
                    _growthEndedFired = true;
                    transform.localScale = Vector3.one * target;
                    transform.position = new Vector3(transform.position.x, transform.localScale.y, transform.position.z);
                    CombatEvents.RaiseTitanGrowthEnded(gameObject, _phase);
                }
                if (_cr8 != null)
                {
                    var renderer = _cr8.GetComponent<Renderer>();
                    if (renderer != null)
                        renderer.material.color = Color.Lerp(new Color(0.95f, 0.90f, 0.85f), new Color(0.25f, 0.25f, 0.28f), u);
                }
            }
        }

        void FinishTransition()
        {
            transform.localScale = Vector3.one * (_phase >= 3 ? ScaleP3() : ScaleP2());
            transform.position = new Vector3(transform.position.x, transform.localScale.y, transform.position.z);
            _state = State.Idle;
            _armorTimer = 1f;
            _idleTimer = _phase == 2 ? 1f : 0.8f;
            _attackCount = 0;
            _cooldowns.Clear();
            SetTitanVisible(true);
            SetPlayerLock(false);
            ApplyPalette();
            if (!_growthEndedFired)
            {
                _growthEndedFired = true;
                CombatEvents.RaiseTitanGrowthEnded(gameObject, _phase);
            }
        }

        static bool SkipPressed()
        {
            if (Game.Flow.PauseMenu.IsPaused)
                return false;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame && !keyboard.escapeKey.wasPressedThisFrame)
                return true;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            return pad != null && pad.startButton.wasPressedThisFrame == false && (
                pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame ||
                pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame);
        }

        void TickCombat(float dt)
        {
            TickCooldowns(dt);
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            if (_state == State.Shutdown)
            {
                ClearShots();
                return;
            }

            TickShots(dt);

            if (!IsAlive || _state == State.Intro || _state == State.Transition || _state == State.Deathblow || _state == State.Shrink)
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

            if (_state == State.Idle)
            {
                TickNeutral(dt);
                return;
            }

            if (_state == State.Attack || _state == State.Recovery)
                TickAttack(dt);
        }

        void TickNeutral(float dt)
        {
            _idleTimer -= dt;
            float dist = Distance();
            if (_phase == 1)
            {
                if (dist < 5f)
                    Glide(-transform.forward, 3f, dt);
                else if (dist > 16f)
                    Glide((player.position - transform.position).normalized, 6f, dt);
                else
                    Glide(transform.right, 3f, dt);
            }

            if (_idleTimer <= 0f)
                TryStartMove(dist);
        }

        void TryStartMove(float dist)
        {
            string chosen = PickMove(dist);
            if (string.IsNullOrEmpty(chosen))
            {
                _idleTimer = 0.2f;
                return;
            }
            StartMove(chosen);
        }

        string PickMove(float dist)
        {
            if (_attackCount == 0)
            {
                string opener = _phase == 1 ? (HasMove("v1") ? "v1" : "bolts") : _phase == 2 ? "sweep" : "flick";
                if (HasMove(opener))
                    return opener;
            }

            var valid = new List<string>();
            var weights = new List<float>();
            float total = 0f;
            foreach (var move in archetype.moves)
            {
                if (move == null || move.minPhase > _phase)
                    continue;
                if (_phase == 2 && move.minPhase > 2)
                    continue;
                float w = WeightFor(move.id);
                if (w <= 0f)
                    continue;
                if (!InRange(move.id, dist))
                    continue;
                if (_cooldowns.TryGetValue(move.id, out float cd) && cd > 0f)
                    continue;
                if (_phase == 2 && _attackCount < 2 && (move.id == "punch" || move.id == "double"))
                    continue;
                if ((_lastMoveId == "punch" || _lastMoveId == "double") && (move.id == "punch" || move.id == "double"))
                    continue;
                if (_sameMoveCount >= 2 && move.id == _lastMoveId && HasOther(dist, move.id))
                    continue;
                valid.Add(move.id);
                weights.Add(w);
                total += w;
            }

            if (valid.Count == 0)
                return null;
            float roll = (float)_rng.NextDouble() * total;
            for (int i = 0; i < valid.Count; i++)
            {
                roll -= weights[i];
                if (roll <= 0f)
                    return valid[i];
            }
            return valid[valid.Count - 1];
        }

        bool HasOther(float dist, string except)
        {
            foreach (var move in archetype.moves)
            {
                if (move == null || move.id == except || move.minPhase > _phase)
                    continue;
                if (WeightFor(move.id) > 0f && InRange(move.id, dist))
                    return true;
            }
            return false;
        }

        float WeightFor(string id)
        {
            var row = FindWeight(id);
            if (row != null)
            {
                if (_phase <= 1) return row.phase1Weight;
                if (_phase == 2) return row.phase2Weight;
                return row.phase3Weight;
            }
            switch (id)
            {
                case "bolts": return _phase == 1 ? 50f : 0f;
                case "lance": return _phase == 1 ? 30f : 0f;
                case "pull": return _phase == 1 ? 20f : 0f;
                case "sweep": return _phase == 2 ? 35f : _phase == 3 ? 25f : 0f;
                case "stomp": return _phase == 2 ? 30f : _phase == 3 ? 20f : 0f;
                case "punch": return _phase == 2 ? 35f : _phase == 3 ? 20f : 0f;
                case "flick": return _phase == 3 ? 20f : 0f;
                case "double": return _phase == 3 ? 15f : 0f;
                default: return HasMove(id) ? 10f : 0f;
            }
        }

        bool InRange(string id, float dist)
        {
            switch (id)
            {
                case "bolts": return dist >= 5f && dist <= 24f;
                case "lance": return dist >= 8f && dist <= 40f;
                case "v1": return dist >= 3f && dist <= 40f;
                case "v4": return dist <= 24f;
                case "pull": return dist <= 6f;
                case "sweep": return dist <= (_phase >= 3 ? 16f : 10f);
                case "stomp": return dist <= (_phase >= 3 ? 20f : 14f);
            }
            var row = FindWeight(id);
            if (row != null)
                return dist >= row.minRange && dist <= row.maxRange;
            return true;
        }

        bool HasMove(string id)
        {
            if (archetype == null || archetype.moves == null)
                return false;
            foreach (var move in archetype.moves)
            {
                if (move != null && move.id == id)
                    return true;
            }
            return false;
        }

        BossAiWeight FindWeight(string id)
        {
            if (archetype == null || archetype.aiWeights == null)
                return null;
            foreach (var row in archetype.aiWeights)
            {
                if (row != null && row.moveId == id)
                    return row;
            }
            return null;
        }

        BossHitData FindHit(string id)
        {
            if (archetype == null || archetype.moves == null)
                return null;
            foreach (var move in archetype.moves)
            {
                if (move != null && move.id == id && move.hits != null && move.hits.Length > 0)
                    return move.hits[0];
            }
            return null;
        }

        void StartMove(string id)
        {
            bool continuingDouble = _doubleSecond && id == "punch";
            _moveId = continuingDouble ? "double" : id;
            _state = State.Attack;
            _stateTimer = 0f;
            _boltsFired = 0;
            _hitThisSwing = false;
            if (!continuingDouble)
                _doubleSecond = false;
            id = _moveId;
            _attackCount++;
            if (_lastMoveId == id)
                _sameMoveCount++;
            else
            {
                _lastMoveId = id;
                _sameMoveCount = 1;
            }
            _attackId = CombatEvents.NextAttackId();
            bool white = IsWhite(id);
            CurrentTelegraph = white ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
            SetTint(white ? Color.white : new Color(0.878f, 0.251f, 0.184f));
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            if (id == "punch" || id == "double")
                CombatEvents.RaiseGiantPunchWindupStarted(gameObject, _attackId);
            if (id == "stomp" && player != null)
                _stompPoint = player.position;
            if (id == "lance" && player != null)
            {
                _lanceDir = player.position - transform.position;
                _lanceDir.y = 0f;
                if (_lanceDir.sqrMagnitude < 0.01f)
                    _lanceDir = transform.forward;
                _lanceDir.Normalize();
            }
            _ringRadius = 0.4f;
            _flickPassed = false;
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
            float startup = Startup(_moveId);
            if (_moveId == "stomp" && startup - _stateTimer > 0.4f && player != null)
                _stompPoint = player.position;
            if (_moveId == "pull" && _stateTimer >= startup - 0.30f && _stateTimer < startup)
                PullPlayer(dt);
            if (_moveId == "v4" && _stateTimer >= startup && _stateTimer < startup + 1.00f)
                PullPlayer(dt);
            if (_stateTimer < startup)
                return;

            if (_moveId == "punch" || _moveId == "double")
            {
                if (!SpectacleActive)
                    BeginSpectacle();
                return;
            }

            if (_stateTimer < startup + CombatClock.StepSeconds * 1.5f)
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);

            if (_moveId == "bolts")
            {
                if (_boltsFired == 0 || (_boltsFired < 3 && _stateTimer >= startup + _boltsFired * 0.45f))
                {
                    SpawnShot(false);
                    _boltsFired++;
                    CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                    if (_boltsFired < 3)
                    {
                        _attackId = CombatEvents.NextAttackId();
                        CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, TelegraphKind.WhiteParryable);
                    }
                }
                if (_boltsFired >= 3 && _stateTimer >= startup + 0.90f)
                    BeginRecovery(0.80f);
                return;
            }

            if (_moveId == "lance" || _moveId == "v1")
            {
                if (!_hitThisSwing)
                {
                    SpawnShot(true);
                    _hitThisSwing = true;
                }
                if (_stateTimer >= startup + 0.05f)
                    BeginRecovery(RecoverySeconds(_moveId));
                return;
            }

            if (_moveId == "v4")
            {
                if (_stateTimer >= startup + 1.00f && !_hitThisSwing)
                    ResolveMelee("v4");
                if (_stateTimer >= startup + 1.00f)
                    BeginRecovery(RecoverySeconds(_moveId));
                return;
            }

            if (_moveId == "flick")
                _ringRadius += 14f * dt;

            ResolveMelee(_moveId);
            float active = ActiveSeconds(_moveId);
            if (_stateTimer >= startup + active)
                BeginRecovery(RecoverySeconds(_moveId));
        }

        void ResolveMelee(string move)
        {
            if (_hitThisSwing || player == null)
                return;
            var vitals = player.GetComponent<ICombatTarget>();
            if (vitals == null)
                return;

            bool hit = false;
            float damage = 0f;
            float posture = 0f;
            if (move == "pull")
            {
                hit = Distance() <= 6f && player.position.y <= 3f;
                damage = 15f;
                posture = 20f;
            }
            else if (move == "v4")
            {
                hit = Distance() <= 4f;
                damage = 20f;
                posture = 28f;
            }
            else if (move == "sweep")
            {
                float reach = _phase >= 3 ? 16f : 10f;
                Vector3 to = player.position - transform.position;
                to.y = 0f;
                float angle = Vector3.Angle(transform.forward, to);
                hit = to.magnitude <= reach && angle <= 70f && PlayerFeet() < 1.6f;
                damage = 22f;
                posture = 30f;
            }
            else if (move == "stomp")
            {
                float radius = _phase >= 3 ? 5f : 4f;
                Vector3 flat = player.position - _stompPoint;
                flat.y = 0f;
                hit = flat.magnitude <= radius && player.position.y <= _stompPoint.y + 3f;
                damage = 24f;
                posture = 32f;
            }
            else if (move == "flick")
            {
                bool nearRing = Mathf.Abs(Distance() - _ringRadius) < 0.9f;
                if (nearRing && PlayerFeet() >= 0.8f && !_flickPassed)
                {
                    _flickPassed = true;
                    CombatEvents.RaiseEnergyRingPassBy("flick");
                }
                hit = nearRing && PlayerFeet() < 0.8f;
                damage = 18f;
                posture = 25f;
            }

            if (!hit)
                return;
            _hitThisSwing = true;
            vitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = player.position,
                HitDirection = (player.position - transform.position).normalized,
                AttackId = _attackId,
                Remote = move == "flick" || move == "pull"
            });
        }

        void SpawnShot(bool lance)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = lance ? "EnergyLance" : "EnergyBolt";
            go.transform.position = transform.position + Vector3.up * 1.2f + transform.forward * 1.1f;
            go.transform.localScale = Vector3.one * (lance ? 0.55f : 0.35f);
            go.GetComponent<Renderer>().material.color = Color.white;
            var collider = go.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;
            var shot = go.AddComponent<ConductorProjectile>();
            Vector3 dir = lance ? _lanceDir : (player != null ? (player.position - go.transform.position) : transform.forward);
            shot.Launch(this, player, dir, lance ? 24f : 16f, lance ? 18f : 12f, lance ? 25f : 18f, _attackId, lance);
            _shots.Add(shot);
        }

        public void NotifyProjectileContact(ConductorProjectile shot, ParryResult result)
        {
            if (shot == null)
                return;
            if (result == ParryResult.Perfect)
            {
                AddPosture(shot.Lance ? 37.5f : 27f);
                CountPerfect();
                shot.Reflect(transform);
                return;
            }
            if (result == ParryResult.Normal)
            {
                AddPosture(shot.Lance ? 25f : 18f);
                _perfectCount = 0;
                shot.Expire();
                return;
            }
            if (result == ParryResult.Guarded)
            {
                _perfectCount = 0;
                shot.Expire();
                return;
            }
            shot.Expire();
        }

        public void NotifyReflectedHit()
        {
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
            _spectacleElapsed = 0f;
            _spectacleLeft = _spectacleMisses >= 2 ? AssistWindow() : PromptWindow();
            Time.timeScale = titan != null ? titan.spectacleSlowMoScale : 0.2f;
            CurrentTelegraph = TelegraphKind.WhiteParryable;
            SetTint(Color.white);
            CombatEvents.RaiseGiantPunchSlowMoStarted(gameObject, _attackId);
        }

        void TickSpectacle()
        {
            if (!SpectacleActive)
            {
                _spectacleRamp -= Time.unscaledDeltaTime;
                float u = 1f - Mathf.Clamp01(_spectacleRamp / 0.15f);
                Time.timeScale = Mathf.Lerp(titan != null ? titan.spectacleSlowMoScale : 0.2f, 1f, u);
                if (_spectacleRamp <= 0f)
                    RestoreTime();
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _spectacleElapsed += dt;
            float slowMo = titan != null ? titan.spectacleSlowMoScale : 0.2f;
            bool assist = _spectacleMisses >= 2;
            float prompt = assist ? AssistWindow() : PromptWindow();
            const float slowMoSeconds = 0.60f;
            const float rampSeconds = 0.15f;

            if (_spectacleElapsed < slowMoSeconds)
                Time.timeScale = slowMo;
            else if (_spectacleElapsed < slowMoSeconds + rampSeconds)
            {
                float u = Mathf.Clamp01((_spectacleElapsed - slowMoSeconds) / rampSeconds);
                Time.timeScale = Mathf.Lerp(slowMo, 1f, u);
            }
            else
                RestoreTime();

            var input = player != null ? player.GetComponent<Game.Input.GameInputReader>() : null;
            if (!_spectacleResolved && input != null && input.ParryPressed && _spectacleElapsed <= prompt)
            {
                _spectacleResolved = true;
                AddPosture(titan != null ? titan.spectacleSuccessPosture : 40f);
                CountPerfect();
                _spectacleMisses = 0;
                player.GetComponent<ParryResolver>()?.Emit(ContactResult.Perfect, gameObject, player.gameObject, _attackId);
                EndSpectacle(true);
                return;
            }

            if (_spectacleElapsed >= prompt && !_spectacleResolved)
            {
                _spectacleResolved = true;
                _spectacleMisses++;
                _perfectCount = 0;
                if (player != null)
                {
                    player.GetComponent<ICombatTarget>()?.ReceiveAttack(new AttackInfo
                    {
                        Attacker = gameObject,
                        Damage = titan != null ? titan.spectacleFailDamage : 35f,
                        PostureDamage = titan != null ? titan.spectacleFailPosture : 50f,
                        Telegraph = TelegraphKind.RedUnparryable,
                        HitPoint = player.position,
                        HitDirection = transform.forward,
                        AttackId = _attackId
                    });
                    KnockbackPlayer();
                }
                EndSpectacle(false);
            }
        }

        void EndSpectacle(bool success)
        {
            SpectacleActive = false;
            _spectacleRamp = 0.15f;
            if (IsBroken || _state == State.Stagger)
                return;
            if (_moveId == "double" && !_doubleSecond && IsAlive && !IsBroken)
            {
                _doubleSecond = true;
                _stateTimer = 0f;
                _idleTimer = 0.6f;
                _state = State.Recovery;
                _recoverySeconds = 0.6f;
                _stateTimer = 0.6f;
                CurrentTelegraph = TelegraphKind.None;
                return;
            }

            BeginRecovery(success ? 1.0f + RecoverySeconds(_moveId) : RecoverySeconds(_moveId));
        }

        void BeginRecovery(float seconds)
        {
            _state = State.Recovery;
            _stateTimer = seconds;
            _recoverySeconds = seconds;
            CurrentTelegraph = TelegraphKind.None;
            ApplyPalette();
            float cd = Cooldown(_moveId);
            if (!string.IsNullOrEmpty(_moveId))
                _cooldowns[_moveId] = cd;
        }

        void EnterIdle()
        {
            if (_state == State.Recovery && _moveId == "double" && _doubleSecond && _recoverySeconds <= 0.61f)
            {
                StartMove("punch");
                _moveId = "double";
                return;
            }
            _state = State.Idle;
            _moveId = null;
            CurrentTelegraph = TelegraphKind.None;
            ApplyPalette();
            _idleTimer = _phase == 1 ? 0.9f : _phase == 2 ? 1f : 0.8f;
        }

        void TickBreak(float dt)
        {
            _breakElapsed += dt;
            if (_phase > 1 && !_coreExposed && _breakElapsed >= GauntletDownTime())
                ExposeCore();

            if (_state == State.Broken && _phase > 1)
            {
                if (_hp <= 0f)
                {
                    EnterForcedBreak();
                    return;
                }
                if (_coreExposed && _breakElapsed >= GauntletDownTime() + CoreExposedTime())
                    RecoverFromBreak();
                return;
            }

            if (_state == State.Broken && _breakElapsed >= 2.5f)
            {
                if (_hp <= 0f)
                    EnterForcedBreak();
                else
                    RecoverFromBreak();
            }
        }

        void ExposeCore()
        {
            if (_coreExposed || _gauntlet == null)
                return;
            _coreExposed = true;
            _gauntlet.SetParent(null, true);
            Vector3 toward = player != null ? player.position : transform.position + Vector3.back;
            Vector3 flat = toward - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.01f)
                flat = Vector3.back;
            float reach = _phase >= 3 ? 10f : 6f;
            float dist = Mathf.Min(reach, Mathf.Max(2.5f, flat.magnitude - 1.5f));
            Vector3 land = transform.position + flat.normalized * dist;
            float limit = 22f;
            Vector3 planar = new Vector3(land.x, 0f, land.z);
            if (planar.magnitude > limit)
            {
                planar = planar.normalized * limit;
                land.x = planar.x;
                land.z = planar.z;
            }
            land.y = CoreHeight();
            _gauntlet.position = land;
            _gauntlet.localScale = Vector3.one * (_phase >= 3 ? 2.2f : 1.6f);
            CombatEvents.RaiseTitanGauntletLanded(gameObject, _state == State.ForcedBroken);
        }

        void RecoverFromBreak()
        {
            _posture = 0f;
            _armorTimer = 1f;
            _coreExposed = false;
            AttachGauntlet();
            EnterIdle();
            RaisePosture();
        }

        void AttachGauntlet()
        {
            if (_gauntlet == null)
                return;
            _gauntlet.SetParent(transform, false);
            _gauntlet.localPosition = new Vector3(0.55f, 0.15f, 0.35f);
            _gauntlet.localScale = new Vector3(0.4f, 0.3f, 0.65f);
        }

        void RestoreCr8()
        {
            if (_cr8 == null)
                return;
            var renderer = _cr8.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.95f, 0.90f, 0.85f);
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable)
                return;
            if (_state == State.ForcedBroken)
                return;

            _hp = Mathf.Max(0f, _hp - attack.Damage);
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, false);
            if (_state != State.Broken && _armorTimer <= 0f)
                AddPosture(attack.PostureDamage);

            if (_hp <= 0f)
            {
                if (SpectacleActive || ((_moveId == "punch" || _moveId == "double") && _state == State.Attack))
                {
                    SpectacleActive = false;
                    RestoreTime();
                }
                EnterForcedBreak();
                return;
            }

            if (_posture >= MaxPosture && _state != State.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source) => AddPosture(amount);

        public void NotifyParried(ParryResult result, GameObject defender)
        {
        }

        void HandleParryResolved(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            if (attacker != gameObject)
                return;
            if (result == ContactResult.Hit || result == ContactResult.Guard)
                _perfectCount = 0;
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
                SpectacleActive = false;
                ClearShots();
                RestoreTime();
                if (_phase > 1)
                    ExposeCore();
            }
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != State.Deathblow)
                return;
            _state = State.Deathblow;
            _deathblowApplied = false;
            _transitionElapsed = 0f;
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
            LastDeathblowWasFinal = _segment >= (sector != null ? sector.healthSegments : 3);
            if (LastDeathblowWasFinal)
            {
                _pendingShutdown = true;
                LastBanter = girl != null ? girl.defeat : "";
            }
            else
            {
                _pendingTransition = true;
                LastBanter = girl != null ? girl.phaseChange : "";
            }
        }

        bool _growthAudioStarted;
        bool _coreAbsorbFired;
        bool _growthEndedFired;
        bool _flickPassed;
        float _spectacleElapsed;

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _pendingShutdown = false;
                _state = State.Shrink;
                _shrinkElapsed = 0f;
                LastBanter = girl != null ? girl.defeat : "";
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
                _coreExposed = false;
                _state = State.Transition;
                _growthAudioStarted = false;
                _coreAbsorbFired = false;
                _growthEndedFired = false;
                ClearShots();
                LastBanter = girl != null ? girl.phaseChange : "";
                RaisePosture();
            }
        }

        void EnterBreak()
        {
            _state = State.Broken;
            _breakElapsed = 0f;
            _coreExposed = _phase == 1;
            CurrentTelegraph = TelegraphKind.None;
            SpectacleActive = false;
            ClearShots();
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
            _coreExposed = _phase == 1;
            CurrentTelegraph = TelegraphKind.None;
            SpectacleActive = false;
            ClearShots();
            RestoreTime();
            SetTint(new Color(1f, 0.55f, 0.15f));
            RaisePosture();
        }

        void AddPosture(float amount)
        {
            if (amount <= 0f || _armorTimer > 0f || IsBroken)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePostureGain = 0f;
            RaisePosture();
            if (_posture >= MaxPosture)
                EnterBreak();
        }

        void Regen(float dt)
        {
            if (IsBroken || _state == State.Stagger || SpectacleActive)
                return;
            _timeSincePostureGain += dt;
            if (_timeSincePostureGain < 3f || _posture <= 0f)
                return;
            float rate = _hp < MaxHp * 0.30f ? 3f : 6f;
            _posture = Mathf.Max(0f, _posture - rate * dt);
            RaisePosture();
        }

        void RaisePosture() => OnBossPostureChanged?.Invoke(_posture, MaxPosture);

        float PostureForPhase(int phase)
        {
            if (sector != null && sector.posturePerPhase != null && phase - 1 < sector.posturePerPhase.Length)
                return sector.posturePerPhase[phase - 1];
            return phase == 1 ? 100f : phase == 2 ? 140f : 160f;
        }

        void FacePlayer(float dt)
        {
            if (player == null)
                return;
            if (_state == State.Attack && _stateTimer > Startup(_moveId) - (_phase == 1 ? 0.2f : 0.3f))
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.01f)
                return;
            float rate = _phase == 1 ? 540f : _phase == 2 ? 240f : 180f;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), rate * dt);
            if (_moveId == "lance" && _state == State.Attack && _stateTimer < Startup("lance") - 0.2f)
            {
                _lanceDir = to.normalized;
            }
        }

        void Glide(Vector3 dir, float speed, float dt)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f)
                return;
            Vector3 next = transform.position + dir.normalized * speed * dt;
            Vector3 flat = new Vector3(next.x, 0f, next.z);
            float limit = 22f;
            if (flat.magnitude > limit)
            {
                flat = flat.normalized * limit;
                next.x = flat.x;
                next.z = flat.z;
            }
            transform.position = next;
        }

        void PullPlayer(float dt)
        {
            if (player == null)
                return;
            var motor = player.GetComponent<CharacterController>();
            Vector3 to = transform.position - player.position;
            to.y = 0f;
            float limit = _moveId == "v4" ? 4f : 6f;
            if (to.sqrMagnitude < 0.01f || to.magnitude > limit)
                return;
            Vector3 step = to.normalized * (2f / 0.30f) * dt;
            if (motor != null)
                motor.Move(step);
        }

        void KnockbackPlayer()
        {
            if (player == null)
                return;
            var motor = player.GetComponent<CharacterController>();
            Vector3 away = player.position - transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
                away = -transform.forward;
            Vector3 next = player.position + away.normalized * 6f;
            Vector3 flat = new Vector3(next.x, 0f, next.z);
            if (flat.magnitude > 22f)
            {
                flat = flat.normalized * 22f;
                next.x = flat.x;
                next.z = flat.z;
            }
            if (motor != null)
                motor.Move(next - player.position);
        }

        void TickShots(float dt)
        {
            for (int i = _shots.Count - 1; i >= 0; i--)
            {
                if (_shots[i] == null)
                {
                    _shots.RemoveAt(i);
                    continue;
                }
                _shots[i].Tick(dt);
            }
        }

        void ClearShots()
        {
            foreach (var shot in _shots)
            {
                if (shot != null)
                    shot.Expire();
            }
            _shots.Clear();
        }

        void TickCooldowns(float dt)
        {
            if (_cooldowns.Count == 0)
                return;
            var keys = new List<string>(_cooldowns.Keys);
            foreach (var key in keys)
                _cooldowns[key] = Mathf.Max(0f, _cooldowns[key] - dt);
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
            var source = _state == State.Transition || _state == State.Shrink
                ? PlayerVitals.InvulnerabilitySource.PhaseTransition
                : PlayerVitals.InvulnerabilitySource.Intro;
            _playerVitals.SetInvulnerable(source, locked);
        }

        void SetTitanVisible(bool visible)
        {
            if (_gauntlet != null)
                _gauntlet.gameObject.SetActive(visible);
        }

        void ApplyPalette()
        {
            SetTint(girl != null ? girl.palettePrimary : new Color(0.11f, 0.16f, 0.29f));
        }

        void SetTint(Color color)
        {
            if (_material == null)
                return;
            if (_material.HasProperty("_BaseColor"))
                _material.SetColor("_BaseColor", color);
            _material.color = color;
            if (_disc != null && CurrentTelegraph != TelegraphKind.None)
            {
                var discRenderer = _disc.GetComponent<Renderer>();
                if (discRenderer != null)
                    discRenderer.material.color = color;
            }
        }

        void RestoreTime()
        {
            if (!Game.Flow.PauseMenu.IsPaused)
                Time.timeScale = 1f;
            _spectacleRamp = 0f;
        }

        bool IsWhite(string move)
        {
            var hit = FindHit(move);
            if (hit != null)
                return hit.parryable;
            return move == "bolts" || move == "lance" || move == "v1" || move == "punch" || move == "double";
        }

        float Startup(string move)
        {
            var hit = FindHit(move);
            if (hit != null)
                return hit.StartupSeconds(_phase);
            switch (move)
            {
                case "bolts": return 0.80f;
                case "lance": return 0.90f;
                case "pull": return 0.90f;
                case "sweep": return 1.10f;
                case "stomp": return 1.20f;
                case "punch":
                case "double": return 1.20f;
                case "flick": return 1.00f;
                default: return 0.90f;
            }
        }

        static float ActiveSeconds(string move)
        {
            switch (move)
            {
                case "pull": return 0.30f;
                case "sweep": return 0.30f;
                case "stomp": return 0.20f;
                case "flick": return 1.50f;
                default: return 0.05f;
            }
        }

        float RecoverySeconds(string move)
        {
            var hit = FindHit(move);
            if (hit != null && hit.recoveryFrames > 0)
                return hit.RecoverySeconds;
            switch (move)
            {
                case "bolts": return 0.80f;
                case "lance": return 0.90f;
                case "pull": return 0.80f;
                case "sweep": return 1.00f;
                case "stomp": return 1.10f;
                case "punch": return 1.20f;
                case "double": return 1.40f;
                case "flick": return 0.90f;
                default: return 0.80f;
            }
        }

        float Cooldown(string move)
        {
            var row = FindWeight(move);
            if (row != null)
                return _phase >= 2 ? row.phase2Cooldown : row.phase1Cooldown;
            switch (move)
            {
                case "bolts": return 2f;
                case "lance": return 4f;
                case "pull": return 5f;
                case "sweep": return 4f;
                case "stomp": return 5f;
                case "punch": return 8f;
                case "flick": return 6f;
                case "double": return 12f;
                default: return 2f;
            }
        }

        float IntroDuration() => titan != null ? titan.introSeconds : 32f / 5f;
        float RetryIntro() => titan != null ? titan.retryIntroSeconds : 16f / 5f;
        float NameplateAt() => titan != null ? titan.nameplateAt : 16f / 5f;
        float TransitionDuration() => titan != null ? titan.transitionSeconds : 32f / 5f;
        float ScaleP2() => titan != null ? titan.scaleP2 : 4f;
        float ScaleP3() => titan != null ? titan.scaleP3 : 7.5f;
        float GauntletDownTime() => titan != null ? titan.titanGauntletDownTime : 0.5f;
        float CoreHeight() => titan != null ? titan.titanCoreExposedHeight : 1.5f;
        float CoreExposedTime() => titan != null ? titan.titanCoreExposedTime : 2.5f;
        float ShrinkTime() => titan != null ? titan.titanShrinkTime : 1.2f;
        float PromptWindow() => titan != null ? titan.spectaclePromptWindow : 0.6f;
        float AssistWindow() => titan != null ? titan.spectacleAssistWindow : 0.9f;

        void OnDestroy()
        {
            RestoreTime();
        }
    }
}
