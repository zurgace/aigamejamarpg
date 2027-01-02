using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Slot 1 Kaede. White quick draws, a red 3.5 m circle, and Phase 2 rear teleports up to 6 m.
    /// </summary>
    public class KaedeBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, IBossHud
    {
        public string NameplateSuffix => "Sector 1";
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
        public float LockOnReleaseDistance => 25f;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => 300f;
        public float Posture => _posture;
        public float MaxPosture => 100f;
        public string DisplayName => _girl != null ? _girl.displayName : "Kaede";
        public string CurrentHitId => _move == Move.Circle ? "K4" : _move == Move.Rear ? "K3" : _move == Move.Draw ? "K1" : null;

        enum State { Intro, Idle, Telegraph, Attack, Recovery, Broken, ForcedBroken, Deathblow, Transition, Shutdown }
        enum Move { Draw, Circle, Rear }

        GirlData _girl;
        Transform _player;
        PlayerVitals _vitals;
        State _state;
        Move _move;
        int _phase = 1;
        int _segment = 1;
        float _hp = 300f;
        float _posture;
        float _timer;
        float _armorTimer;
        float _startup = 0.6f;
        bool _deathblowApplied;
        bool _pendingTransition;
        bool _pendingShutdown;
        GameObject _circle;
        GameObject _rearCue;

        public void Configure(GirlData girl, Transform player)
        {
            _girl = girl;
            _player = player;
            _vitals = player != null ? player.GetComponent<PlayerVitals>() : null;
            ResetEncounter();
        }

        public void RetryEncounter()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.Sector1BossDefeated)
            {
                RestoreDefeat();
                return;
            }
            transform.position = new Vector3(0f, 0.9f, 0f);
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
            _segment = 1;
            _hp = MaxHp;
            _posture = 0f;
            _armorTimer = 0f;
            _state = State.Intro;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = false;
            _deathblowApplied = false;
            _pendingShutdown = false;
            _pendingTransition = false;
            ClearCues();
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
            ClearCues();
        }

        void Update()
        {
            if (_player == null || !IsAlive || HitLag.IsFrozen(gameObject))
                return;
            float dt = Time.deltaTime;
            if (_armorTimer > 0f)
                _armorTimer -= dt;
            _timer += dt;
            switch (_state)
            {
                case State.Intro:
                    if (_timer >= 2.67f)
                        Idle();
                    break;
                case State.Idle:
                    Face();
                    if (_timer >= 0.8f)
                        Choose();
                    break;
                case State.Telegraph:
                    if (_timer >= (_move == Move.Rear ? 0.40f : 0.20f))
                        Arrive();
                    break;
                case State.Attack:
                    if (_timer >= _startup)
                        Strike();
                    break;
                case State.Recovery:
                    if (_timer >= (_move == Move.Circle ? 1.1f : 0.85f))
                        Idle();
                    break;
                case State.Broken:
                    if (_timer >= 2.5f)
                    {
                        _posture = 0f;
                        _armorTimer = 1f;
                        Idle();
                    }
                    break;
                case State.Transition:
                    if (_timer >= 1.2f)
                    {
                        _armorTimer = 1f;
                        Idle();
                    }
                    break;
            }
        }

        void Choose()
        {
            float dist = Vector3.Distance(Flat(transform.position), Flat(_player.position));
            if (_phase >= 2 && dist < 7f && Random.value < 0.4f)
                BeginRear();
            else if (dist < 4.2f && Random.value < 0.45f)
                Begin(Move.Circle, 1.0f, TelegraphKind.RedUnparryable);
            else
                Begin(Move.Draw, _phase >= 2 ? 0.5f : 0.6f, TelegraphKind.WhiteParryable);
        }

        void Begin(Move move, float startup, TelegraphKind telegraph)
        {
            _move = move;
            _startup = startup;
            _state = State.Attack;
            _timer = 0f;
            CurrentTelegraph = telegraph;
            if (move == Move.Circle)
                ShowCircle();
            CombatEvents.RaiseKaedeAudio(gameObject, "Sheath");
            CombatEvents.RaiseEnemyAttackStarted(gameObject, CombatEvents.NextAttackId(), telegraph);
        }

        void BeginRear()
        {
            _move = Move.Rear;
            _state = State.Telegraph;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ShowRearCue();
            CombatEvents.RaiseKaedeAudio(gameObject, "TeleportCue");
            CombatEvents.RaiseKaedeAudio(gameObject, "TeleportOut");
        }

        void Arrive()
        {
            Vector3 behind = Flat(_player.position) - _player.forward * 2.4f;
            Vector3 delta = behind - Flat(transform.position);
            if (delta.magnitude > 6f)
                behind = Flat(transform.position) + delta.normalized * 6f;
            if (Vector3.Distance(behind, Flat(_player.position)) < 1.2f)
            {
                ClearCues();
                Idle();
                return;
            }
            transform.position = new Vector3(behind.x, 0.9f, behind.z);
            Face();
            CombatEvents.RaiseKaedeAudio(gameObject, "TeleportIn");
            Begin(Move.Rear, 0.9f, TelegraphKind.WhiteParryable);
        }

        void Strike()
        {
            CombatEvents.RaiseEnemyAttackActive(gameObject, 1);
            CombatEvents.RaiseKaedeAudio(gameObject, _move == Move.Circle ? "DelayedSlash" : "Draw");
            if (_move == Move.Circle)
            {
                if (Vector3.Distance(Flat(transform.position), Flat(_player.position)) <= 3.5f)
                    Hit(22f, 30f, TelegraphKind.RedUnparryable);
            }
            else if (Vector3.Distance(Flat(transform.position), Flat(_player.position)) <= 3.0f)
            {
                Hit(12f, 20f, TelegraphKind.WhiteParryable);
            }
            CurrentTelegraph = TelegraphKind.None;
            ClearCues();
            _state = State.Recovery;
            _timer = 0f;
        }

        void Hit(float damage, float posture, TelegraphKind telegraph)
        {
            if (_vitals == null || !_vitals.IsAlive)
                return;
            _vitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = damage,
                PostureDamage = posture,
                Telegraph = telegraph,
                HitPoint = _player.position,
                HitDirection = (_player.position - transform.position).normalized
            });
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable || _state == State.ForcedBroken)
                return;
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, false);
            if (_state != State.Broken && _armorTimer <= 0f)
                _posture = Mathf.Min(MaxPosture, _posture + attack.PostureDamage);
            if (_hp <= 0f)
                ForceBreak();
            else if (_posture >= MaxPosture && _state != State.Broken)
                Break();
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            if (_armorTimer > 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            if (_posture >= MaxPosture && _state != State.Broken && _state != State.ForcedBroken && _state != State.Deathblow && IsAlive)
                Break();
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (CurrentTelegraph != TelegraphKind.WhiteParryable || _armorTimer > 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + (result == ParryResult.Perfect ? 30f : 20f));
            if (_posture >= MaxPosture)
                Break();
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (_deathblowApplied || !CanReceiveDeathblow)
                return;
            _deathblowApplied = true;
            _state = State.Deathblow;
            LastDeathblowWasFinal = _segment >= 2;
            _pendingShutdown = LastDeathblowWasFinal;
            _pendingTransition = !LastDeathblowWasFinal;
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _state = State.Shutdown;
                Game.Flow.RunState.Instance?.MarkSector1BossDefeated();
                return;
            }
            if (_pendingTransition)
            {
                _segment = 2;
                _phase = 2;
                _hp = MaxHp;
                _posture = 0f;
                _state = State.Transition;
                _timer = 0f;
            }
        }

        void Idle()
        {
            _state = State.Idle;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ClearCues();
        }

        void Break()
        {
            _state = State.Broken;
            _timer = 0f;
            CurrentTelegraph = TelegraphKind.None;
            ClearCues();
        }

        void ForceBreak()
        {
            _hp = 0f;
            _state = State.ForcedBroken;
            CurrentTelegraph = TelegraphKind.None;
            ClearCues();
        }

        void Face()
        {
            Vector3 to = Flat(_player.position) - Flat(transform.position);
            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(to.normalized, Vector3.up);
        }

        void ShowCircle()
        {
            ClearCues();
            _circle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _circle.name = "KaedeCircle";
            _circle.transform.position = transform.position + Vector3.down * 0.85f;
            _circle.transform.localScale = new Vector3(7f, 0.02f, 7f);
            Object.Destroy(_circle.GetComponent<Collider>());
            var renderer = _circle.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.88f, 0.25f, 0.18f);
        }

        void ShowRearCue()
        {
            ClearCues();
            _rearCue = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _rearCue.name = "KaedeRearCue";
            _rearCue.transform.position = _player.position - _player.forward * 1.6f + Vector3.up * 1.4f;
            _rearCue.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            Object.Destroy(_rearCue.GetComponent<Collider>());
            var renderer = _rearCue.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.20f, 0.23f, 0.47f);
        }

        void ClearCues()
        {
            if (_circle != null)
                Destroy(_circle);
            if (_rearCue != null)
                Destroy(_rearCue);
            _circle = null;
            _rearCue = null;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
