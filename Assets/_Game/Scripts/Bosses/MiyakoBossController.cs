using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Sector 4 Miyako stub. One white staff strike, three deathblow segments.
    /// </summary>
    public class MiyakoBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, IBossHud
    {
        public string NameplateSuffix => "Sector 4";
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
        public float LockOnReleaseDistance => _sector != null ? _sector.lockOnReleaseDistance : 40f;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => _sector != null ? _sector.HpPerSegment : 340f;
        public float Posture => _posture;
        public float MaxPosture
        {
            get
            {
                if (_sector != null && _sector.posturePerPhase != null && _phase - 1 < _sector.posturePerPhase.Length)
                    return _sector.posturePerPhase[_phase - 1];
                return _phase == 1 ? 120f : _phase == 2 ? 150f : 160f;
            }
        }
        public string DisplayName => _girl != null ? _girl.displayName : "Miyako";
        public string LastBanter { get; private set; } = "";
        public bool NameplateVisible { get; private set; }
        public int PerfectParryCount => _perfectCount;

        enum State { Intro, Idle, Attack, Recovery, Broken, ForcedBroken, Deathblow, Transition, Shutdown }

        SectorData _sector;
        GirlData _girl;
        Transform _player;
        PlayerVitals _playerVitals;
        Vector3 _arenaCenter;
        State _state;
        int _phase = 1;
        int _segment = 1;
        float _hp;
        float _posture;
        float _timer;
        float _armorTimer;
        float _breakElapsed;
        int _attackId;
        int _perfectCount;
        bool _introSeen;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        bool _struck;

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
            _introSeen = true;
            transform.position = _arenaCenter + new Vector3(0f, 0.9f, 0f);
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
            _perfectCount = 0;
            NameplateVisible = _introSeen;
            LastBanter = _introSeen ? "" : (_girl != null ? _girl.bossIntro : "");
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = false;
            _deathblowApplied = false;
            _pendingTransition = false;
            _pendingShutdown = false;
        }

        void OnEnable()
        {
            CombatRegistry.Register(this);
        }

        void OnDisable()
        {
            CombatRegistry.Unregister(this);
        }

        void Update()
        {
            if (PauseMenuHeld())
                return;
            if (_player == null)
            {
                var vitals = FindAnyObjectByType<PlayerVitals>();
                if (vitals != null)
                {
                    _player = vitals.transform;
                    _playerVitals = vitals;
                }
            }
            _timer += Time.deltaTime;
            if (_armorTimer > 0f)
                _armorTimer -= Time.deltaTime;
            if (_state == State.Intro)
            {
                NameplateVisible = _introSeen || _timer >= 3f;
                if (_timer >= (_introSeen ? 3f : 6f))
                {
                    _introSeen = true;
                    NameplateVisible = false;
                    EnterIdle();
                }
                return;
            }
            if (_state == State.Transition)
            {
                if (_timer >= 3f)
                {
                    _armorTimer = 1f;
                    EnterIdle();
                }
                return;
            }
            if (_state == State.Broken || _state == State.ForcedBroken)
            {
                _breakElapsed += Time.deltaTime;
                if (_state == State.Broken && _breakElapsed >= 2.5f)
                {
                    _armorTimer = 1f;
                    EnterIdle();
                }
                return;
            }
            if (_state == State.Idle)
            {
                FacePlayer();
                if (_timer >= 1.1f)
                    BeginStrike();
                return;
            }
            if (_state == State.Attack)
                TickStrike();
            else if (_state == State.Recovery && _timer >= 0.8f)
                EnterIdle();
        }

        void BeginStrike()
        {
            _state = State.Attack;
            _timer = 0f;
            _struck = false;
            _attackId = CombatEvents.NextAttackId();
            CurrentTelegraph = TelegraphKind.WhiteParryable;
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
        }

        void TickStrike()
        {
            FacePlayer();
            if (_timer < 0.5f)
                return;
            if (!_struck)
            {
                _struck = true;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                TryHit(12f, 16f);
            }
            if (_timer >= 0.6f)
            {
                _state = State.Recovery;
                _timer = 0f;
                CurrentTelegraph = TelegraphKind.None;
            }
        }

        void TryHit(float damage, float posture)
        {
            if (_player == null || _playerVitals == null)
                return;
            Vector3 to = _player.position - transform.position;
            to.y = 0f;
            if (to.magnitude > 3.2f || Vector3.Angle(transform.forward, to) > 60f)
                return;
            _playerVitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = TelegraphKind.WhiteParryable,
                HitPoint = _player.position,
                HitDirection = transform.forward,
                AttackId = _attackId
            });
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            if (_state != State.Broken && _armorTimer <= 0f)
                AddPosture(attack.PostureDamage);
            if (_hp <= 0f)
                EnterForcedBreak();
            else if (_posture >= MaxPosture && _state != State.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source) => AddPosture(amount);

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (CurrentTelegraph != TelegraphKind.WhiteParryable || _armorTimer > 0f || IsBroken)
                return;
            if (result == ParryResult.Perfect)
            {
                _perfectCount++;
                AddPosture(24f);
            }
            else if (result == ParryResult.Normal)
            {
                _perfectCount = 0;
                AddPosture(16f);
            }
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != State.Deathblow)
                return;
            _state = State.Deathblow;
            _deathblowApplied = false;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (_deathblowApplied)
                return;
            _deathblowApplied = true;
            LastDeathblowWasFinal = _segment >= 3;
            _pendingShutdown = LastDeathblowWasFinal;
            _pendingTransition = !LastDeathblowWasFinal;
            if (LastDeathblowWasFinal)
                LastBanter = _girl != null ? _girl.defeat : "";
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _pendingShutdown = false;
                _state = State.Shutdown;
                return;
            }
            if (!_pendingTransition)
                return;
            _pendingTransition = false;
            _segment++;
            _phase++;
            _hp = MaxHp;
            _posture = 0f;
            _perfectCount = 0;
            _state = State.Transition;
            _timer = Mathf.Min(_timer, 3f);
            LastBanter = _girl != null ? _girl.phaseChange : "";
        }

        void EnterBreak()
        {
            _state = State.Broken;
            _breakElapsed = 0f;
            CurrentTelegraph = TelegraphKind.None;
            _perfectCount = 0;
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _state = State.ForcedBroken;
            _breakElapsed = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        void EnterIdle()
        {
            _state = State.Idle;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        void AddPosture(float amount)
        {
            if (amount <= 0f || _armorTimer > 0f || IsBroken)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            if (_posture >= MaxPosture)
                EnterBreak();
        }

        void FacePlayer()
        {
            if (_player == null)
                return;
            Vector3 to = _player.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(to.normalized, Vector3.up);
        }

        static bool PauseMenuHeld()
        {
            return Game.Flow.PauseMenu.IsPaused;
        }
    }
}
