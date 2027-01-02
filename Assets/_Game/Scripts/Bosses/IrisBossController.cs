using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Sector 2 Iris. Rhea and Noa reuse this slot fight until their own kits land.
    /// Missing authored clips are listed by the Sector 2 bootstrap report.
    /// </summary>
    public class IrisBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, ISector2Boss, IBossHud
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
        public string DisplayName => _girl != null ? _girl.displayName : "Iris";
        public string CurrentHitId
        {
            get
            {
                if (_move == Move.Boomerang)
                    return _ringReturning ? "I1b" : _phase >= 2 && _firstRingParried ? "I1c" : "I1a";
                if (_move == Move.Cartwheel)
                    return _cartwheelHit <= 0 ? "I2a" : _cartwheelHit == 1 ? "I2b" : "I2c";
                if (_move == Move.Dive)
                    return "I3";
                if (_move == Move.WallKick)
                    return "I4";
                if (_move == Move.RingTrap)
                    return "I5";
                return null;
            }
        }
        public System.Action<float, float> OnBossPostureChanged;

        enum State { Intro, Idle, Attack, Recovery, Broken, ForcedBroken, Deathblow, Transition, Shutdown }
        enum Move { None, Boomerang, Cartwheel, Dive, WallKick, RingTrap }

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
        float _recovery = 1.2f;
        int _cartwheelHit;
        int _attackId;
        int _cartwheelWarned;
        bool _returnWarned;
        float _returnWarnAt;
        bool _secondRingPending;
        float _secondRingAt;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        bool _ringOut;
        bool _ringReturning;
        bool _ringParried;
        bool _firstRingParried;
        GameObject _ring;
        Vector3 _ringTarget;
        Vector3 _divePoint;
        Vector3 _arenaCenter;
        float _boomerangCount;

        public void Configure(SectorData sector, GirlData girl, Transform player, Vector3 arenaCenter)
        {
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
            ClearRing();
            transform.position = _arenaCenter + new Vector3(0f, 0.9f, 2f);
            ResetEncounter();
        }

        public void RestoreDefeat()
        {
            ClearRing();
            _hp = 0f;
            _state = State.Shutdown;
            LastDeathblowWasFinal = true;
            CurrentTelegraph = TelegraphKind.None;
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
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = false;
            _deathblowApplied = false;
            _pendingShutdown = false;
            _pendingTransition = false;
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

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != State.Deathblow)
                return;
            _state = State.Deathblow;
            CurrentTelegraph = TelegraphKind.None;
            ClearRing();
        }

        void Update()
        {
            if (_player == null || !IsAlive || HitLag.IsFrozen(gameObject))
                return;
            float dt = Time.deltaTime;
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            _timer += dt;
            TickRing(dt);
            if (_secondRingPending && Time.time >= _secondRingAt)
            {
                _secondRingPending = false;
                ThrowRing();
            }

            switch (_state)
            {
                case State.Intro:
                    if (_timer >= 6f)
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
                    if (_timer >= _recovery)
                        EnterIdle();
                    break;
                case State.Broken:
                case State.ForcedBroken:
                    if (_state == State.Broken && _timer >= 2.5f)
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
            if (_phase >= 2 && dist < 3.2f)
                Begin(Move.RingTrap, 1.20f, TelegraphKind.RedUnparryable, 1.10f);
            else if (dist < 3.0f)
                Begin(Move.Cartwheel, 0.60f, TelegraphKind.WhiteParryable, 1.20f);
            else if (dist < 8f && _boomerangCount % 2f < 1f)
                Begin(Move.WallKick, 1.00f, TelegraphKind.WhiteParryable, 1.20f);
            else if (dist > 4f && Random.value < 0.45f)
                Begin(Move.Dive, 1.00f, TelegraphKind.RedUnparryable, 1.30f);
            else
                Begin(Move.Boomerang, 0.80f, TelegraphKind.WhiteParryable, 1.10f);
        }

        void Begin(Move move, float startup, TelegraphKind telegraph, float recovery)
        {
            _move = move;
            _state = State.Attack;
            _timer = 0f;
            _recovery = Mathf.Clamp(recovery, 1.10f, 1.30f);
            _cartwheelHit = 0;
            _cartwheelWarned = 0;
            _returnWarned = false;
            _secondRingPending = false;
            CurrentTelegraph = telegraph;
            if (move == Move.Dive)
                _divePoint = Flat(_player.position);
            if (move == Move.WallKick)
            {
                LeapToWall();
                CombatEvents.RaiseIrisStateChanged(gameObject, "WallContact");
            }
            if (move == Move.Dive)
                CombatEvents.RaiseIrisStateChanged(gameObject, "Dive");
            if (move == Move.RingTrap)
                CombatEvents.RaiseIrisStateChanged(gameObject, "TrapArm");
            _attackId = CombatEvents.NextAttackId();
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, telegraph);
            IrisVisual.SetHands(gameObject, move == Move.Boomerang || move == Move.Cartwheel);
        }

        void TickAttack()
        {
            if (_move == Move.Cartwheel)
            {
                TickCartwheel();
                return;
            }

            float startup = _move == Move.Dive || _move == Move.WallKick ? 1.00f : _move == Move.RingTrap ? 1.20f : 0.80f;
            if (_timer < startup)
                return;

            if (_move == Move.Boomerang)
                ThrowRing();
            else if (_move == Move.Dive)
            {
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                CombatEvents.RaiseIrisStateChanged(gameObject, "Grounded");
                HitCircle(_divePoint, 3f, 26f, 35f, false);
            }
            else if (_move == Move.RingTrap)
            {
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                CombatEvents.RaiseIrisStateChanged(gameObject, "TrapTrigger");
                HitCircle(Flat(_player.position), 2.5f, 22f, 30f, false);
            }
            else if (_move == Move.WallKick)
            {
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                CombatEvents.RaiseIrisStateChanged(gameObject, "WallKick");
                HitLane(18f, 26f);
            }

            CurrentTelegraph = TelegraphKind.None;
            _state = State.Recovery;
            _timer = 0f;
            IrisVisual.SetHands(gameObject, false);
            if (_move == Move.Boomerang)
                _boomerangCount += 1f;
        }

        void TickCartwheel()
        {
            float[] starts = { 0.60f, 1.10f, 1.60f };
            if (_cartwheelHit < 3 && _cartwheelWarned <= _cartwheelHit && _cartwheelHit > 0 && _timer >= starts[_cartwheelHit] - 0.35f)
            {
                _cartwheelWarned = _cartwheelHit + 1;
                _attackId = CombatEvents.NextAttackId();
                CurrentTelegraph = TelegraphKind.WhiteParryable;
                CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            }
            if (_cartwheelHit < 3 && _timer >= starts[_cartwheelHit])
            {
                float damage = _cartwheelHit == 0 ? 10f : _cartwheelHit == 1 ? 12f : 16f;
                float posture = _cartwheelHit == 0 ? 16f : _cartwheelHit == 1 ? 18f : 24f;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                CombatEvents.RaiseIrisStateChanged(gameObject, "CartwheelSwing" + (_cartwheelHit + 1));
                if (HitLaneConnects())
                    CombatEvents.RaiseIrisStateChanged(gameObject, "CartwheelHit" + (_cartwheelHit + 1));
                HitLane(damage, posture);
                _cartwheelHit++;
            }
            if (_cartwheelHit >= 3 && _timer >= 1.70f)
            {
                CurrentTelegraph = TelegraphKind.None;
                _state = State.Recovery;
                _timer = 0f;
                _recovery = 1.20f;
                IrisVisual.SetHands(gameObject, false);
            }
        }

        void ThrowRing()
        {
            ClearRing();
            _ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _ring.name = "IrisRing";
            _ring.transform.localScale = new Vector3(0.7f, 0.04f, 0.7f);
            _ring.transform.position = transform.position + Vector3.up * 1.2f + transform.forward;
            Object.Destroy(_ring.GetComponent<Collider>());
            _ringOut = true;
            _ringReturning = false;
            _ringParried = false;
            _ringTarget = Flat(_player.position) + Vector3.up * 1.1f;
            _firstRingParried = false;
            CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
            CombatEvents.RaiseIrisStateChanged(gameObject, "RingThrow");
        }

        void TickRing(float dt)
        {
            if (!_ringOut || _ring == null || _playerVitals == null)
                return;
            Vector3 dest = _ringParried || _ringReturning ? transform.position + Vector3.up * 1.1f : _ringTarget;
            float speed = _ringParried ? 20f : 12f;
            _ring.transform.position = Vector3.MoveTowards(_ring.transform.position, dest, speed * dt);
            if (!_ringParried && !_ringReturning && Vector3.Distance(_ring.transform.position, _player.position) < 1.1f)
            {
                ResolvePlayerHit(12f, 20f, TelegraphKind.WhiteParryable, true);
                _ringReturning = true;
            }
            if (!_ringReturning && !_ringParried && Vector3.Distance(_ring.transform.position, dest) < 0.15f)
            {
                _ringReturning = true;
                _returnWarned = true;
                _returnWarnAt = Time.time;
                _attackId = CombatEvents.NextAttackId();
                CurrentTelegraph = TelegraphKind.WhiteParryable;
                CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
                CombatEvents.RaiseIrisStateChanged(gameObject, "RingReturn");
            }
            if (_ringReturning && !_ringParried && _returnWarned && Time.time >= _returnWarnAt + 0.35f && Vector3.Distance(_ring.transform.position, _player.position) < 1.1f)
            {
                _returnWarned = false;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                ResolvePlayerHit(12f, 20f, TelegraphKind.WhiteParryable, true);
            }
            if ((_ringReturning || _ringParried) && Vector3.Distance(_ring.transform.position, dest) < 0.2f)
            {
                if (_ringParried)
                {
                    _hp = Mathf.Max(0f, _hp - 5f);
                    AddPosture(5f);
                    _state = State.Recovery;
                    _timer = 0f;
                    _recovery = 1.20f;
                    if (_hp <= 0f)
                        EnterForcedBreak();
                    else if (_posture >= MaxPosture)
                        EnterBreak();
                }
                else if (_phase >= 2 && !_firstRingParried)
                {
                    _firstRingParried = true;
                    _secondRingPending = true;
                    _secondRingAt = Time.time + 0.80f;
                    _attackId = CombatEvents.NextAttackId();
                    CurrentTelegraph = TelegraphKind.WhiteParryable;
                    CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
                    ClearRing();
                    return;
                }
                CombatEvents.RaiseIrisStateChanged(gameObject, "RingCatch");
                ClearRing();
            }
        }

        public void NotifyRingParried(bool perfect)
        {
            if (!_ringOut)
                return;
            _ringParried = true;
            _ringReturning = true;
            _firstRingParried = true;
            AddPosture(perfect ? 30f : 20f);
            if (perfect)
            {
                _hp = Mathf.Max(0f, _hp - 5f);
                AddPosture(10f);
            }
        }

        void HitCircle(Vector3 center, float radius, float damage, float posture, bool parryable)
        {
            Vector3 flat = Flat(_player.position);
            if (Vector3.Distance(flat, Flat(center)) <= radius)
                ResolvePlayerHit(damage, posture, parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable, false);
        }

        void HitLane(float damage, float posture)
        {
            if (HitLaneConnects())
                ResolvePlayerHit(damage, posture, TelegraphKind.WhiteParryable, false);
        }

        bool HitLaneConnects()
        {
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            return to.magnitude <= 2.8f && Vector3.Dot(transform.forward, to.normalized) > 0.2f;
        }

        void ResolvePlayerHit(float damage, float posture, TelegraphKind telegraph, bool ring)
        {
            if (_playerVitals == null || !_playerVitals.IsAlive)
                return;
            var info = new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = telegraph,
                HitPoint = _player.position,
                HitDirection = (_player.position - transform.position).normalized,
                Remote = ring
            };
            _playerVitals.ReceiveAttack(info);
        }

        void LeapToWall()
        {
            Vector3[] anchors =
            {
                _arenaCenter + new Vector3(7f, 2.5f, 12.12f),
                _arenaCenter + new Vector3(7f, 2.5f, -12.12f),
                _arenaCenter + new Vector3(-7f, 2.5f, -12.12f),
                _arenaCenter + new Vector3(-7f, 2.5f, 12.12f)
            };
            Vector3 best = transform.position;
            float bestDist = float.MaxValue;
            foreach (var anchor in anchors)
            {
                float d = Vector3.Distance(Flat(anchor), Flat(_player.position));
                if (d < 3f || d > 12f || d >= bestDist)
                    continue;
                bestDist = d;
                best = anchor;
            }
            if (bestDist < float.MaxValue)
                transform.position = new Vector3(best.x, 0.9f, best.z);
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, false);
            if (_state != State.Broken && _armorTimer <= 0f)
                AddPosture(attack.PostureDamage);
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
            if (_ringOut)
            {
                NotifyRingParried(result == ParryResult.Perfect);
                return;
            }
            if (CurrentTelegraph != TelegraphKind.WhiteParryable)
                return;
            AddPosture(result == ParryResult.Perfect ? 30f : 20f);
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
                Game.Flow.RunState.Instance?.MarkSector2BossDefeated();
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

        void EnterIdle()
        {
            _state = State.Idle;
            _timer = 0f;
            _move = Move.None;
            CurrentTelegraph = TelegraphKind.None;
        }

        void EnterBreak()
        {
            _state = State.Broken;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ClearRing();
            CombatEvents.RaiseIrisStateChanged(gameObject, "Knockdown");
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _state = State.ForcedBroken;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ClearRing();
            CombatEvents.RaiseIrisStateChanged(gameObject, "Knockdown");
        }

        void AddPosture(float amount)
        {
            if (_armorTimer > 0f || amount <= 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount * (_phase >= 2 ? 1.2f : 1f));
            OnBossPostureChanged?.Invoke(_posture, MaxPosture);
        }

        void FacePlayer()
        {
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(to.normalized, Vector3.up);
        }

        void ClearRing()
        {
            if (_ringOut)
                CombatEvents.RaiseIrisStateChanged(gameObject, "RingStop");
            _ringOut = false;
            if (_ring != null)
                Destroy(_ring);
            _ring = null;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
