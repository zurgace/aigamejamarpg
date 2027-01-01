using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Sector 4 Miyako. Staff strikes, curse bolts and a heal that can kill a cursed player.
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
        public bool LethalHealWarning { get; private set; }
        float _lethalWarnedAt = -1f;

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
        Move _move;
        int _comboHit;
        int _boltsLaunched;
        float _healCooldown;
        float _recoveryNeed = 0.8f;
        bool _lastWasRed;
        readonly System.Collections.Generic.List<MiyakoBolt> _bolts = new System.Collections.Generic.List<MiyakoBolt>();

        enum Move { None, Staff, Bolt, Heal, BoltPair, Sweep, Burst, Fan, Wave, DesperateHeal }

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
            if (run != null && run.MiyakoDefeated)
            {
                RestoreDefeat();
                return;
            }
            _introSeen = true;
            transform.position = _arenaCenter + new Vector3(0f, 0.9f, 0f);
            ResetEncounter();
        }

        public void RestoreDefeat()
        {
            ClearBolts();
            _state = State.Shutdown;
            _hp = 0f;
            LastDeathblowWasFinal = true;
            CurrentTelegraph = TelegraphKind.None;
            LethalHealWarning = false;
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
            ClearBolts();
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
            ClearBolts();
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
            if (_state == State.Deathblow || _state == State.Shutdown)
                return;
            if (_healCooldown > 0f)
                _healCooldown -= Time.deltaTime;
            TickBolts(Time.deltaTime);
            if (_state == State.Idle)
            {
                FacePlayer();
                if (_timer >= 1.1f)
                    BeginMove(ChooseMove());
                return;
            }
            if (_state == State.Attack)
                TickMove();
            else if (_state == State.Recovery && _timer >= _recoveryNeed)
                EnterIdle();
        }

        Move ChooseMove()
        {
            float dist = _player != null ? Vector3.Distance(Flat(transform.position), Flat(_player.position)) : 8f;
            bool cursed = _playerVitals != null && _playerVitals.CurseStacks > 0;
            float healLine = _phase >= 3 ? 0.40f : 0.60f;
            if (_healCooldown <= 0f && _hp < MaxHp * healLine && _hp > 0f)
                return _phase >= 3 ? Move.DesperateHeal : Move.Heal;
            if (cursed && _healCooldown <= 0f && _hp < MaxHp * 0.85f)
                return _phase >= 3 ? Move.DesperateHeal : Move.Heal;
            if (_phase >= 3 && dist > 10f)
                return Move.Fan;
            if (_phase >= 3 && dist > 6f)
                return Move.Wave;
            if (_phase >= 2 && dist >= 8f)
                return Move.BoltPair;
            if (_phase >= 2 && dist <= 3.6f)
                return Move.Sweep;
            if (_phase >= 2 && dist <= 4f)
                return Move.Burst;
            if (dist <= 3.2f)
                return Move.Staff;
            return Move.Bolt;
        }

        void BeginMove(Move move)
        {
            _move = move;
            _state = State.Attack;
            _timer = 0f;
            _struck = false;
            _comboHit = 0;
            _boltsLaunched = 0;
            _attackId = CombatEvents.NextAttackId();
            bool red = move == Move.Bolt || move == Move.BoltPair || move == Move.Burst || move == Move.Fan;
            bool white = move == Move.Staff || move == Move.Sweep || move == Move.Wave;
            bool heal = move == Move.Heal || move == Move.DesperateHeal;
            CurrentTelegraph = red ? TelegraphKind.RedUnparryable : white ? TelegraphKind.WhiteParryable : heal ? TelegraphKind.HealGlow : TelegraphKind.None;
            if (CurrentTelegraph != TelegraphKind.None)
                CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            _lastWasRed = red;
        }

        void TickMove()
        {
            FacePlayer();
            switch (_move)
            {
                case Move.Staff:
                    TickStaff();
                    break;
                case Move.Bolt:
                    if (_timer >= 0.85f && _boltsLaunched == 0)
                        LaunchBolt(0f);
                    if (_timer >= 1.55f)
                        BeginRecovery(0.70f);
                    break;
                case Move.BoltPair:
                    if (_timer >= 0.90f && _boltsLaunched == 0)
                        LaunchBolt(0f);
                    if (_timer >= 1.20f && _boltsLaunched == 1)
                        LaunchBolt(0f);
                    if (_timer >= 2.00f)
                        BeginRecovery(0.80f);
                    break;
                case Move.Fan:
                    if (_timer >= 0.95f && _boltsLaunched < 3)
                    {
                        LaunchBolt(-25f);
                        LaunchBolt(0f);
                        LaunchBolt(25f);
                    }
                    if (_timer >= 1.85f)
                        BeginRecovery(0.90f);
                    break;
                case Move.Sweep:
                    if (_timer >= 0.60f && !_struck)
                    {
                        _struck = true;
                        CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                        TryHit(16f, 22f, 3.6f, 180f);
                    }
                    if (_timer >= 0.73f)
                        BeginRecovery(0.90f);
                    break;
                case Move.Burst:
                    if (_timer >= 1.00f && !_struck)
                    {
                        _struck = true;
                        CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                        if (_player != null && Vector3.Distance(Flat(transform.position), Flat(_player.position)) <= 4f)
                        {
                            if (_playerVitals != null && _playerVitals.TryReceiveHit(CurseHit(18f, 24f)))
                                _playerVitals.AddCurseStack();
                        }
                    }
                    if (_timer >= 1.20f)
                        BeginRecovery(1.00f);
                    break;
                case Move.Wave:
                    if (_timer >= 0.70f && _boltsLaunched == 0)
                        LaunchWave();
                    if (_timer >= 1.50f)
                        BeginRecovery(0.80f);
                    break;
                case Move.Heal:
                case Move.DesperateHeal:
                    float channel = _move == Move.DesperateHeal ? 2.00f : 2.50f;
                    TickLethalWarning();
                    if (_timer >= channel && LethalWarningReady())
                        CompleteHeal();
                    break;
            }
        }

        void TickStaff()
        {
            float first = 0.50f;
            float second = 0.90f;
            if (_comboHit == 0 && _timer >= first)
            {
                _comboHit = 1;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                TryHit(12f, 16f, 3.2f, 60f);
            }
            if (_comboHit == 1 && _timer >= first && _boltsLaunched == 0)
            {
                _boltsLaunched = 1;
                _attackId = CombatEvents.NextAttackId();
                CurrentTelegraph = TelegraphKind.WhiteParryable;
                CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
            }
            if (_comboHit == 1 && _timer >= second)
            {
                _comboHit = 2;
                CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                TryHit(12f, 16f, 3.2f, 60f);
            }
            if (_comboHit >= 2 && _timer >= 1.00f)
                BeginRecovery(0.80f);
        }

        void TickLethalWarning()
        {
            bool lethal = Game.Flow.CurseCueSettings.TemporaryLethalFlash
                && _playerVitals != null
                && _playerVitals.CurseStacks > 0
                && 6f * _playerVitals.CurseStacks >= _playerVitals.Hp;
            if (lethal && !LethalHealWarning)
                _lethalWarnedAt = Time.time;
            if (!lethal)
                _lethalWarnedAt = -1f;
            LethalHealWarning = lethal;
        }

        bool LethalWarningReady()
        {
            if (!Game.Flow.CurseCueSettings.TemporaryLethalFlash || !LethalHealWarning)
                return true;
            return _lethalWarnedAt >= 0f && Time.time - _lethalWarnedAt >= 1f;
        }

        void CompleteHeal()
        {
            LethalHealWarning = false;
            _lethalWarnedAt = -1f;
            _hp = Mathf.Min(MaxHp, _hp + 60f);
            if (_playerVitals != null && _playerVitals.CurseStacks > 0)
                _playerVitals.ApplyCurseDamage(6f * _playerVitals.CurseStacks);
            _healCooldown = 12f;
            BeginRecovery(0.50f);
        }

        void BeginRecovery(float seconds)
        {
            _state = State.Recovery;
            _timer = 0f;
            _recoveryNeed = seconds;
            CurrentTelegraph = TelegraphKind.None;
        }

        void LaunchBolt(float yaw)
        {
            _boltsLaunched++;
            if (_player == null)
                return;
            CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "MiyakoCurseBolt";
            go.transform.position = transform.position + Vector3.up * 1.2f + transform.forward * 0.6f;
            go.transform.localScale = Vector3.one * 0.35f;
            go.GetComponent<Renderer>().material.color = new Color(0.878f, 0.251f, 0.184f);
            var collider = go.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = false;
            Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * (_player.position - go.transform.position);
            dir.y = 0f;
            var bolt = go.AddComponent<MiyakoBolt>();
            bolt.Launch(this, _player, dir, 14f, false, _attackId);
            _bolts.Add(bolt);
        }

        void LaunchWave()
        {
            _boltsLaunched++;
            if (_player == null)
                return;
            CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "MiyakoStaffWave";
            go.transform.position = transform.position + Vector3.up * 0.4f + transform.forward;
            go.transform.localScale = new Vector3(3f, 0.4f, 0.6f);
            go.GetComponent<Renderer>().material.color = Color.white;
            var collider = go.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = false;
            var bolt = go.AddComponent<MiyakoBolt>();
            bolt.Launch(this, _player, transform.forward, 12f, true, _attackId);
            _bolts.Add(bolt);
        }

        void TickBolts(float dt)
        {
            for (int i = _bolts.Count - 1; i >= 0; i--)
            {
                if (_bolts[i] == null || _bolts[i].Spent)
                {
                    _bolts.RemoveAt(i);
                    continue;
                }
                _bolts[i].Tick(dt);
            }
        }

        public void NotifyBoltHit(MiyakoBolt bolt, bool wave)
        {
            if (_playerVitals == null || bolt == null)
                return;
            if (wave)
            {
                _playerVitals.ReceiveAttack(new AttackInfo
                {
                    Attacker = gameObject,
                    Damage = 14f,
                    PostureDamage = 20f,
                    Telegraph = TelegraphKind.WhiteParryable,
                    HitPoint = _player.position,
                    HitDirection = transform.forward,
                    AttackId = bolt.AttackId
                });
                return;
            }
            if (_playerVitals.TryReceiveHit(CurseHit(8f, 12f)))
                _playerVitals.AddCurseStack();
        }

        AttackInfo CurseHit(float damage, float posture)
        {
            return new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = _player != null ? _player.position : transform.position,
                HitDirection = transform.forward,
                AttackId = _attackId
            };
        }

        void TryHit(float damage, float posture, float range, float halfArc)
        {
            if (_player == null || _playerVitals == null)
                return;
            Vector3 to = _player.position - transform.position;
            to.y = 0f;
            if (to.magnitude > range || Vector3.Angle(transform.forward, to) > halfArc)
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
            if (_state == State.Attack && (_move == Move.Heal || _move == Move.DesperateHeal))
            {
                LethalHealWarning = false;
                BeginRecovery(0.40f);
            }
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
                AddPosture(_move == Move.Sweep ? 33f : _move == Move.Wave ? 30f : 24f);
                _playerVitals?.StripCurseStack();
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
            ClearBolts();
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
            {
                LastBanter = _girl != null ? _girl.defeat : "";
                Game.Flow.RunState.Instance?.MarkMiyakoDefeated();
            }
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _pendingShutdown = false;
                _state = State.Shutdown;
                ClearBolts();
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
            ClearBolts();
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _state = State.ForcedBroken;
            _breakElapsed = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ClearBolts();
        }

        void ClearBolts()
        {
            for (int i = 0; i < _bolts.Count; i++)
            {
                if (_bolts[i] != null)
                    Destroy(_bolts[i].gameObject);
            }
            _bolts.Clear();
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

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static bool PauseMenuHeld()
        {
            return Game.Flow.PauseMenu.IsPaused;
        }
    }
}
