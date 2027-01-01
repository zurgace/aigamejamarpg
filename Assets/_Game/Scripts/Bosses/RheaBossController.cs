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

        enum State { Intro, Idle, Attack, Recovery, Broken, ForcedBroken, Deathblow, Transition, Shutdown }
        enum Move { None, JabHook, Grab, Uppercut, Slam }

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
            transform.position = _arenaCenter + new Vector3(0f, 0.9f, 2f);
            ResetEncounter();
        }

        void ResetEncounter()
        {
            _phase = 1;
            _segment = 1;
            _hp = MaxHp;
            _posture = 0f;
            _armorTimer = 0f;
            _state = State.Intro;
            _timer = 0f;
            _move = Move.None;
            _hitId = null;
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = false;
            _deathblowApplied = false;
            _pendingTransition = false;
            _pendingShutdown = false;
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
            if (_player == null || !IsAlive)
                return;
            float dt = Time.deltaTime;
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            _timer += dt;
            switch (_state)
            {
                case State.Intro:
                    if (_timer >= 2.67f)
                        EnterIdle();
                    break;
                case State.Idle:
                    FacePlayer();
                    if (_timer >= (_phase == 1 ? 0.90f : 0.60f))
                        ChooseMove();
                    break;
                case State.Attack:
                    TickAttack();
                    break;
                case State.Recovery:
                    if (_timer >= RecoverySeconds())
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
                    if (_timer >= 1.2f)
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
            if (dist < 2.6f)
                Begin(Move.Grab);
            else if (dist < 2.8f)
                Begin(Move.Uppercut);
            else if (dist < 3.5f)
                Begin(Move.Slam);
            else
                Begin(Move.JabHook);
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
            float startup = Startup();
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
            float active = _move == Move.Slam ? 0.40f : 0.12f;
            if (_timer < startup + active)
                return;
            if (_move == Move.JabHook && _hitIndex == 0)
            {
                _hitIndex = 1;
                StartHit();
                return;
            }
            CurrentTelegraph = TelegraphKind.None;
            _state = State.Recovery;
            _timer = 0f;
        }

        float Startup()
        {
            if (_move == Move.Grab)
                return 0.80f;
            if (_move == Move.Uppercut || _move == Move.Slam)
                return 0.90f;
            if (_hitIndex == 0)
                return 0.70f;
            return _phase >= 2 ? 0.55f : 0.60f;
        }

        void Strike()
        {
            if (_playerVitals == null || !_playerVitals.IsAlive)
                return;
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            float range = _move == Move.Grab ? 2.4f : _move == Move.Uppercut ? 2.6f : 2.8f;
            if (to.magnitude > range || Vector3.Dot(transform.forward, to.normalized) < 0.2f)
                return;
            float damage = _move == Move.Grab ? 30f : _move == Move.Uppercut ? 20f : _hitIndex == 0 ? 15f : 18f;
            float posture = _move == Move.Grab ? 20f : _move == Move.Uppercut ? 22f : _hitIndex == 0 ? 25f : 30f;
            _playerVitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = CurrentTelegraph,
                HitPoint = _player.position,
                HitDirection = to.normalized,
                AttackId = _attackId
            });
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            if (_state != State.Broken && _armorTimer <= 0f)
                AddPosture(SuperArmored ? attack.PostureDamage * 0.5f : attack.PostureDamage);
            if (_hp <= 0f)
                EnterForcedBreak();
            else if (_posture >= MaxPosture && _state != State.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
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
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _state = State.Shutdown;
                return;
            }
            if (_pendingTransition)
            {
                _segment++;
                _phase = 2;
                _hp = MaxHp;
                _posture = 0f;
                _state = State.Transition;
                _timer = 0f;
            }
        }

        bool SuperArmored => _state == State.Attack && (_move == Move.Uppercut || _move == Move.Slam || _move == Move.Grab);

        float RecoverySeconds()
        {
            if (_move == Move.Uppercut)
                return 0.90f;
            if (_move == Move.Slam)
                return 1.20f;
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
                AttackId = _attackId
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

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
