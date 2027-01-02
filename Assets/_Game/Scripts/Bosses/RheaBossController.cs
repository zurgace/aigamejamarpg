using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Sector 2 Rhea. Jab into hook, uppercut, ground slam, and Grab and toss.
    /// </summary>
    public class RheaBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, ISector2Boss, IBossHud
    {
        public string NameplateSuffix => "Sector 2";
        public Transform Transform => transform;
        public GirlData Girl => _girl;
        public bool IsAlive => _state != State.Shutdown;
        public bool IsBroken => _state == State.Broken || _state == State.ForcedBroken;
        public bool IsInvulnerable => _state == State.Intro || _state == State.Deathblow || _state == State.Transition;
        public bool CanReceiveDeathblow => IsBroken && IsAlive;
        public bool ForcedBreak => _state == State.ForcedBroken;
        public bool IsArmored => _armorTimer > 0f;
        public bool LastDeathblowWasFinal { get; private set; }
        public TelegraphKind CurrentTelegraph { get; private set; }
        public float LockOnReleaseDistance => 30f;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => _sector != null ? _sector.HpPerSegment : 280f;
        public float Posture => _posture;
        public float MaxPosture => 120f;
        public string DisplayName => _girl != null ? _girl.displayName : "Rhea";
        public string CurrentHitId => _hitId;
        public string LastBanter { get; private set; } = "";
        public bool NameplateVisible { get; private set; }
        bool _introSeen;
        bool _phaseOpenerDone;
        float _startupOffset;
        float _neutralNeed;
        bool _stopHold;
        float _stopHoldLeft;

        enum State { Intro, Idle, Attack, Recovery, Broken, ForcedBroken, Deathblow, Transition, Shutdown }
        enum Move { None, JabHook, Grab, Uppercut, Slam, Ram, Flurry, Vent }

        BossArchetypeData _archetype;
        SectorData _sector;
        GirlData _girl;
        Transform _player;
        PlayerVitals _playerVitals;
        State _state;
        Move _move;
        int _phase = 1;
        int _segment = 1;
        float _hp;
        float _posture;
        float _timer;
        float _armorTimer;
        int _hitIndex;
        int _attackId;
        string _hitId;
        bool _struck;
        bool _slamHit;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        Vector3 _arenaCenter;
        readonly System.Collections.Generic.Dictionary<Move, float> _cooldowns = new System.Collections.Generic.Dictionary<Move, float>();
        readonly System.Random _rng = new System.Random(7);
        Move _lastMove;
        int _sameMoveCount;
        bool _lastWasRed;
        bool _linkPending;
        float _guardHeld;
        float _farHeld;
        float _antiTurtleCooldown;
        Vector3 _ramDir;

        public void Configure(BossArchetypeData archetype, SectorData sector, GirlData girl, Transform player, Vector3 arenaCenter)
        {
            _archetype = archetype;
            _sector = sector;
            _girl = girl;
            _player = player;
            _arenaCenter = arenaCenter;
            _playerVitals = player != null ? player.GetComponent<PlayerVitals>() : null;
            ResetEncounter();
        }

        public void RetryEncounter()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.Sector2BossDefeated)
            {
                RestoreDefeat();
                return;
            }
            _introSeen = true;
            transform.position = _arenaCenter + new Vector3(0f, 0.9f, 2f);
            ResetEncounter();
        }

        public void RestoreDefeat()
        {
            _hp = 0f;
            _state = State.Shutdown;
            LastDeathblowWasFinal = true;
            CurrentTelegraph = TelegraphKind.None;
        }

        void ResetEncounter()
        {
            _phase = 1;
            _phaseOpenerDone = false;
            SetFurnaceTint(false);
            _segment = 1;
            _hp = MaxHp;
            _posture = 0f;
            _armorTimer = 0f;
            _state = State.Intro;
            _timer = 0f;
            NameplateVisible = _introSeen;
            LastBanter = _introSeen ? "" : (_girl != null ? _girl.bossIntro : "");
            _move = Move.None;
            _hitId = null;
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = false;
            _deathblowApplied = false;
            _pendingTransition = false;
            _pendingShutdown = false;
            _cooldowns.Clear();
            _lastMove = Move.None;
            _sameMoveCount = 0;
            _lastWasRed = false;
            _linkPending = false;
            _guardHeld = 0f;
            _farHeld = 0f;
            _antiTurtleCooldown = 0f;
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
            if (_player == null || !IsAlive || HitLag.IsFrozen(gameObject))
                return;
            float dt = Time.deltaTime;
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            TickCooldowns(dt);
            if (_antiTurtleCooldown > 0f)
                _antiTurtleCooldown -= dt;
            _timer += dt;
            switch (_state)
            {
                case State.Intro:
                    NameplateVisible = _introSeen || _timer >= 3f;
                    if (_timer >= (_introSeen ? 3f : 6f))
                    {
                        _introSeen = true;
                        NameplateVisible = false;
                        EnterIdle();
                    }
                    break;
                case State.Idle:
                    FacePlayer();
                    if (_neutralNeed <= 0f)
                        _neutralNeed = RollNeutral();
                    if (_timer >= _neutralNeed)
                    {
                        _neutralNeed = 0f;
                        ChooseMove();
                    }
                    break;
                case State.Attack:
                    TickAttack();
                    break;
                case State.Recovery:
                    if (_linkPending && _timer >= 0.20f)
                    {
                        _linkPending = false;
                        float dist = Vector3.Distance(Flat(transform.position), Flat(_player.position));
                        if (_rng.NextDouble() < 0.25)
                        {
                            if (dist <= 2f)
                                Begin(Move.Vent);
                            else if (dist <= 2.8f)
                                Begin(Move.Grab);
                        }
                    }
                    if (_state == State.Recovery && _timer >= RecoverySeconds())
                        EnterIdle();
                    break;
                case State.Broken:
                    if (_timer >= 2.5f)
                    {
                        _posture = 0f;
                        _armorTimer = 1f;
                        EnterIdle();
                    }
                    break;
                case State.Transition:
                    if (_timer >= 2.10f)
                    {
                        _armorTimer = 1f;
                        EnterIdle();
                    }
                    break;
            }
        }

        void ChooseMove()
        {
            float dist = Vector3.Distance(Flat(transform.position), Flat(_player.position));
            TrackTurtle(dist);
            Move punish = AntiTurtleMove(dist);
            if (punish != Move.None)
            {
                _antiTurtleCooldown = 6f;
                Begin(punish);
                return;
            }
            if (_phase == 1 && _lastMove == Move.None)
            {
                Begin(dist <= 3f ? Move.JabHook : Move.Uppercut);
                return;
            }
            Begin(PickWeighted(dist));
        }

        Move PickWeighted(float dist)
        {
            var options = new System.Collections.Generic.List<Move>();
            var weights = new System.Collections.Generic.List<float>();
            AddOption(options, weights, Move.JabHook, dist, 3.0f, _phase == 1 ? 50f : 30f);
            AddOption(options, weights, Move.Uppercut, dist, 2.8f, _phase == 1 ? 25f : 15f);
            AddOption(options, weights, Move.Slam, dist, 3.5f, 15f);
            AddOption(options, weights, Move.Grab, dist, 2.8f, _phase == 1 ? 15f : 12f);
            if (_phase >= 2)
            {
                if (dist >= 4f)
                    AddOption(options, weights, Move.Ram, dist, 10f, 25f);
                AddOption(options, weights, Move.Flurry, dist, 3.0f, 30f);
                AddOption(options, weights, Move.Vent, dist, 2.0f, 10f);
            }
            if (options.Count == 0)
                return dist <= 3f ? Move.JabHook : Move.Uppercut;
            float total = 0f;
            foreach (var weight in weights)
                total += weight;
            float roll = (float)_rng.NextDouble() * total;
            for (int i = 0; i < options.Count; i++)
            {
                roll -= weights[i];
                if (roll <= 0f)
                    return options[i];
            }
            return options[options.Count - 1];
        }

        void AddOption(System.Collections.Generic.List<Move> options, System.Collections.Generic.List<float> weights, Move move, float dist, float range, float weight)
        {
            if (dist > range || weight <= 0f)
                return;
            if (_cooldowns.TryGetValue(move, out float cd) && cd > 0f)
                return;
            if (_sameMoveCount >= 2 && move == _lastMove)
                return;
            if (_lastWasRed && IsRed(move) && HasWhite(dist))
                return;
            if (Game.Greybox.FoundryVent.AnyWarning && IsRed(move))
                return;
            options.Add(move);
            weights.Add(weight);
        }

        bool HasWhite(float dist)
        {
            return dist <= 3f || dist <= 2.8f || (_phase >= 2 && dist <= 3f);
        }

        static bool IsRed(Move move) => move == Move.Grab || move == Move.Slam || move == Move.Ram || move == Move.Vent;

        void TrackTurtle(float dist)
        {
            bool guarding = _playerVitals != null && _playerVitals.IsGuarding;
            _guardHeld = guarding && dist <= 6f ? _guardHeld + Time.deltaTime : 0f;
            _farHeld = dist > 8f ? _farHeld + Time.deltaTime : 0f;
        }

        Move AntiTurtleMove(float dist)
        {
            if (_antiTurtleCooldown > 0f)
                return Move.None;
            if (_guardHeld >= 1.5f)
            {
                if (dist <= 2.8f) return Move.Grab;
                if (dist <= 3.5f) return Move.Slam;
                if (_phase >= 2 && dist >= 4f) return Move.Ram;
                return Move.Slam;
            }
            if (_farHeld >= 3f && _phase >= 2 && dist <= 10f)
                return Move.Ram;
            return Move.None;
        }

        void TickCooldowns(float dt)
        {
            if (_cooldowns.Count == 0)
                return;
            var keys = new System.Collections.Generic.List<Move>(_cooldowns.Keys);
            foreach (var key in keys)
                _cooldowns[key] = Mathf.Max(0f, _cooldowns[key] - dt);
        }

        void Begin(Move move)
        {
            _move = move;
            _state = State.Attack;
            _timer = 0f;
            _hitIndex = 0;
            _struck = false;
            StartHit();
        }

        void StartHit()
        {
            _struck = false;
            _timer = 0f;
            _attackId = CombatEvents.NextAttackId();
            _startupOffset = RollStartupOffset();
            _stopHold = _startupOffset >= 0.20f && (_move == Move.Uppercut || (_move == Move.Flurry && _hitIndex >= 3));
            _stopHoldLeft = 0f;
            _slamHit = false;
            if (_move == Move.Grab)
            {
                _hitId = "grab";
                CurrentTelegraph = TelegraphKind.RedUnparryable;
            }
            else if (_move == Move.Uppercut)
            {
                _hitId = "uppercut";
                CurrentTelegraph = TelegraphKind.WhiteParryable;
            }
            else if (_move == Move.Slam)
            {
                _hitId = "slam";
                CurrentTelegraph = TelegraphKind.RedUnparryable;
            }
            else if (_move == Move.Ram)
            {
                _hitId = "ram";
                CurrentTelegraph = TelegraphKind.RedUnparryable;
                _ramDir = Flat(_player.position) - Flat(transform.position);
                if (_ramDir.sqrMagnitude < 0.01f)
                    _ramDir = transform.forward;
                _ramDir.Normalize();
            }
            else if (_move == Move.Flurry)
            {
                _hitId = _hitIndex >= 3 ? "flurry_4" : "flurry_" + (_hitIndex + 1);
                CurrentTelegraph = TelegraphKind.WhiteParryable;
            }
            else if (_move == Move.Vent)
            {
                _hitId = "vent";
                CurrentTelegraph = TelegraphKind.RedUnparryable;
            }
            else if (_hitIndex == 0)
            {
                _hitId = "jab_1";
                CurrentTelegraph = TelegraphKind.WhiteParryable;
            }
            else
            {
                _hitId = "hook_2";
                CurrentTelegraph = TelegraphKind.WhiteParryable;
            }
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
        }

        void TickAttack()
        {
            FacePlayer();
            float startup = Startup() + _startupOffset;
            if (_stopHold && _timer >= startup - 0.20f && _stopHoldLeft <= 0f && _timer < startup)
            {
                _stopHoldLeft = 0.35f;
            }
            if (_stopHoldLeft > 0f)
            {
                _stopHoldLeft -= Time.deltaTime;
                _timer -= Time.deltaTime;
                return;
            }
            if (_timer < startup)
                return;
            if (!_struck)
            {
                _struck = true;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                if (_move != Move.Slam)
                    Strike();
            }
            if (_move == Move.Slam)
                TickSlam(startup);
            if (_move == Move.Ram)
                TickRam();
            float active = _move == Move.Slam ? 0.40f : _move == Move.Ram ? 0.40f : _move == Move.Vent ? 0.20f : 0.12f;
            if (_timer < startup + active)
                return;
            if (_move == Move.JabHook && _hitIndex == 0)
            {
                _hitIndex = 1;
                StartHit();
                return;
            }
            if (_move == Move.Flurry && _hitIndex < 3)
            {
                _hitIndex++;
                StartHit();
                return;
            }
            CurrentTelegraph = TelegraphKind.None;
            _state = State.Recovery;
            _timer = 0f;
            _cooldowns[_move] = Cooldown(_move);
            _sameMoveCount = _move == _lastMove ? _sameMoveCount + 1 : 1;
            _lastMove = _move;
            _lastWasRed = IsRed(_move);
            _linkPending = _phase >= 2 && _move == Move.JabHook;
        }

        float Startup()
        {
            if (_move == Move.Grab)
                return 0.80f;
            if (_move == Move.Uppercut || _move == Move.Slam || _move == Move.Ram)
                return 0.90f;
            if (_move == Move.Vent)
                return 0.80f;
            if (_move == Move.Flurry)
                return _hitIndex == 0 ? 0.70f : _hitIndex >= 3 ? 0.90f : 0.43f;
            if (_hitIndex == 0)
                return 0.70f;
            return _phase >= 2 ? 0.55f : 0.60f;
        }

        void Strike()
        {
            if (_playerVitals == null || !_playerVitals.IsAlive)
                return;
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            if (_move == Move.Vent)
            {
                if (to.magnitude > 3f)
                    return;
                HitPlayer(20f, 25f, to);
                return;
            }
            float range = _move == Move.Grab ? 2.4f : _move == Move.Uppercut ? 2.6f : _move == Move.Ram ? 2.2f : 2.8f;
            if (to.magnitude > range || (_move != Move.Ram && Vector3.Dot(transform.forward, to.normalized) < 0.2f))
                return;
            float damage = _move == Move.Grab ? 30f : _move == Move.Uppercut ? 20f : _move == Move.Ram ? 26f : _move == Move.Flurry ? 10f : _hitIndex == 0 ? 15f : 18f;
            float posture = _move == Move.Grab ? 20f : _move == Move.Uppercut ? 22f : _move == Move.Ram ? 35f : _move == Move.Flurry ? 18f : _hitIndex == 0 ? 25f : 30f;
            HitPlayer(damage, posture, to);
        }

        void HitPlayer(float damage, float posture, Vector3 to)
        {
            _playerVitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = CurrentTelegraph,
                HitPoint = _player.position,
                HitDirection = to.sqrMagnitude > 0.01f ? to.normalized : transform.forward,
                AttackId = _attackId
            });
        }

        bool NearPlatform(Vector3 point)
        {
            Vector3[] platforms =
            {
                _arenaCenter + new Vector3(9.01f, 0f, 6.31f),
                _arenaCenter + new Vector3(-9.01f, 0f, -6.31f)
            };
            foreach (var platform in platforms)
            {
                Vector3 delta = Flat(point) - Flat(platform);
                if (delta.magnitude < 2.6f)
                    return true;
            }
            return false;
        }

        void TickRam()
        {
            Vector3 next = transform.position + _ramDir * 24f * Time.deltaTime;
            Vector3 flat = Flat(next - _arenaCenter);
            bool blocked = flat.magnitude >= 13.4f || NearPlatform(next);
            if (!blocked)
                transform.position = next;
            if (!_slamHit)
            {
                float before = _slamHit ? 1f : 0f;
                Strike();
                if (_playerVitals != null && Vector3.Distance(Flat(_player.position), Flat(transform.position)) <= 2.2f)
                    _slamHit = true;
                if (before > 0f)
                    _slamHit = true;
            }
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, false);
            if (_state != State.Broken && _armorTimer <= 0f)
            {
                float posture = SuperArmored ? attack.PostureDamage * 0.5f : attack.PostureDamage;
                if (_phase >= 2)
                    posture *= 1.2f;
                AddPosture(posture);
            }
            if (_hp <= 0f)
                EnterForcedBreak();
            else if (_posture >= MaxPosture && _state != State.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            if (_phase >= 2)
                amount *= 1.2f;
            AddPosture(amount);
            if (_posture >= MaxPosture && _state != State.Broken && _state != State.ForcedBroken && _state != State.Deathblow && IsAlive)
                EnterBreak();
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (CurrentTelegraph != TelegraphKind.WhiteParryable || _armorTimer > 0f)
                return;
            float posture;
            if (_move == Move.Uppercut)
                posture = result == ParryResult.Perfect ? (_phase >= 2 ? 39.6f : 33f) : (_phase >= 2 ? 26.4f : 22f);
            else if (_move == Move.Flurry)
                posture = result == ParryResult.Perfect ? 32.4f : 21.6f;
            else
                posture = result == ParryResult.Perfect
                    ? (_phase >= 2 && _hitIndex > 0 ? 54f : _hitIndex > 0 ? 45f : 37.5f)
                    : (_phase >= 2 && _hitIndex > 0 ? 36f : _hitIndex > 0 ? 30f : 25f);
            AddPosture(posture);
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != State.Deathblow)
                return;
            _state = State.Deathblow;
            CurrentTelegraph = TelegraphKind.None;
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (_deathblowApplied || !CanReceiveDeathblow)
                return;
            _deathblowApplied = true;
            _state = State.Deathblow;
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = _segment >= (_sector != null ? _sector.healthSegments : 2);
            _pendingShutdown = LastDeathblowWasFinal;
            _pendingTransition = !LastDeathblowWasFinal;
            if (LastDeathblowWasFinal)
                LastBanter = _girl != null ? _girl.defeat : "";
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _state = State.Shutdown;
                Game.Flow.RunState.Instance?.MarkSector2BossDefeated();
                return;
            }
            if (_pendingTransition)
            {
                _segment++;
                _phase = 2;
            _phaseOpenerDone = false;
            SetFurnaceTint(true);
                _hp = MaxHp;
                _posture = 0f;
                _state = State.Transition;
                _timer = 0f;
                LastBanter = _girl != null ? _girl.phaseChange : "";
            }
        }

        bool SuperArmored => _state == State.Attack && (_move == Move.Uppercut || _move == Move.Slam || _move == Move.Grab || _move == Move.Ram || _move == Move.Flurry);

        float RollNeutral()
        {
            float baseNeed = _phase == 1 ? 0.90f : 0.60f;
            float span = _phase == 1 ? 0.30f : 0.20f;
            int steps = Mathf.RoundToInt(span / 0.10f);
            int pick = _rng.Next(-steps, steps + 1);
            return baseNeed + pick * 0.10f;
        }

        float RollStartupOffset()
        {
            if (!_phaseOpenerDone)
            {
                if (_move == Move.JabHook && _hitIndex > 0)
                    return 0f;
                if (_move != Move.JabHook || _hitIndex > 0)
                    _phaseOpenerDone = true;
                return 0f;
            }
            double roll = _rng.NextDouble();
            float straight = _phase == 1 ? 0.50f : 0.30f;
            float swung = straight + (_phase == 1 ? 0.25f : 0.30f);
            float delayed = swung + (_phase == 1 ? 0.20f : 0.25f);
            if (roll < straight)
                return 0f;
            if (roll < swung)
            {
                float[] longHits = { 0.05f, 0.10f, 0.15f };
                float[] shortHits = { -0.05f, -0.10f };
                return _rng.Next(2) == 0 ? longHits[_rng.Next(longHits.Length)] : shortHits[_rng.Next(shortHits.Length)];
            }
            if (roll < delayed)
            {
                if (_move == Move.Flurry && _hitIndex < 3)
                    return 0f;
                int step = _rng.Next(0, 7);
                return 0.20f + step * 0.05f;
            }
            if (_move == Move.Uppercut || _move == Move.Slam || _move == Move.Ram || _move == Move.Grab || _move == Move.Vent || (_move == Move.Flurry && _hitIndex >= 3))
                return 0f;
            int rush = _rng.Next(0, 3);
            float offset = -0.15f - rush * 0.05f;
            float floor = CurrentTelegraph == TelegraphKind.RedUnparryable ? 0.80f : 0.333f;
            return Mathf.Max(offset, floor - Startup());
        }

        float Cooldown(Move move)
        {
            switch (move)
            {
                case Move.JabHook: return _phase >= 2 ? 0.8f : 1.2f;
                case Move.Uppercut: return 3f;
                case Move.Slam: return 5f;
                case Move.Grab: return 5f;
                case Move.Ram: return 5f;
                case Move.Flurry: return 4f;
                case Move.Vent: return 6f;
                default: return 1f;
            }
        }

        float RecoverySeconds()
        {
            if (_move == Move.Uppercut)
                return 0.90f;
            if (_move == Move.Slam || _move == Move.Ram)
                return 1.20f;
            if (_move == Move.Vent)
                return 1.00f;
            return 1.10f;
        }

        void TickSlam(float startup)
        {
            if (_slamHit || _playerVitals == null || !_playerVitals.IsAlive)
                return;
            float active = _timer - startup;
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            float dist = to.magnitude;
            float feet = _player.position.y;
            var motor = _player.GetComponent<CharacterController>();
            if (motor != null)
                feet = _player.position.y + motor.center.y - motor.height * 0.5f;
            bool inner = active <= 0.10f && dist <= 2.5f;
            float ring = Mathf.Lerp(2.5f, 6.0f, Mathf.Clamp01(active / 0.40f));
            bool shock = dist <= ring && feet <= 0.6f;
            if (!inner && !shock)
                return;
            _slamHit = true;
            _playerVitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = 28f,
                PostureDamage = 40f,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = _player.position,
                HitDirection = to.sqrMagnitude > 0.01f ? to.normalized : transform.forward,
                AttackId = _attackId,
                Remote = !inner
            });
        }

        void EnterIdle()
        {
            _state = State.Idle;
            _timer = 0f;
            _move = Move.None;
            _hitId = null;
            CurrentTelegraph = TelegraphKind.None;
        }

        void EnterBreak()
        {
            _state = State.Broken;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _state = State.ForcedBroken;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        void AddPosture(float amount)
        {
            if (_armorTimer > 0f || amount <= 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
        }

        void FacePlayer()
        {
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(to.normalized, Vector3.up);
        }

        void SetFurnaceTint(bool phase2)
        {
            var renderer = GetComponent<Renderer>();
            if (renderer == null)
                return;
            Color charcoal = new Color(0.188f, 0.204f, 0.231f);
            Color furnace = new Color(1f, 0.624f, 0.110f);
            renderer.material.color = phase2 ? Color.Lerp(charcoal, furnace, 0.55f) : charcoal;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
