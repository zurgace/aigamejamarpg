using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Greybox dummy that telegraphs and swings on a timer.
    /// White = parryable, red = unparryable.
    /// </summary>
    public class TestDummyEnemy : MonoBehaviour, ICombatTarget, IDeathblowTarget
    {
        [SerializeField] CombatTuning tuning;
        [SerializeField] Renderer bodyRenderer;
        [SerializeField] Transform player;

        public Transform Transform => transform;
        public bool IsAlive => !_shutdown;
        public bool IsBroken => _broken;
        public bool IsInvulnerable => _broken || _shutdown;
        public bool CanReceiveDeathblow => _broken && !_shutdown;
        public TelegraphKind CurrentTelegraph { get; private set; }
        int _attackId;
        public float Hp => _hp;
        public float Posture => _posture;
        public float MaxHp => tuning != null ? tuning.dummyMaxHp : 40f;
        public float MaxPosture => tuning != null ? tuning.dummyPostureMax : 40f;

        float _hp;
        float _posture;
        float _timeSincePostureGain;
        float _swingTimer;
        float _telegraphTimer;
        float _activeTimer;
        float _brokenTimer;
        float _recoilTimer;
        bool _broken;
        bool _shutdown;
        bool _nextSwingUnparryable;
        bool _hitPlayerThisSwing;
        Color _baseColor = new Color(0.55f, 0.55f, 0.58f);
        Material _runtimeMaterial;

        public void Configure(CombatTuning combatTuning, Transform playerTransform, Renderer renderer)
        {
            tuning = combatTuning;
            player = playerTransform;
            bodyRenderer = renderer;
            ResetDummy();
        }

        public event System.Action<GameObject, GameObject, int> OnEnemyParried;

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
            {
                NotifyParried(result == ContactResult.Perfect ? ParryResult.Perfect : ParryResult.Normal, defender);
                OnEnemyParried?.Invoke(attacker, defender, attackId);
            }
        }

        void Awake()
        {
            if (bodyRenderer == null)
                bodyRenderer = GetComponentInChildren<Renderer>();
            if (bodyRenderer != null)
            {
                _runtimeMaterial = bodyRenderer.material;
                _baseColor = _runtimeMaterial.HasProperty("_BaseColor")
                    ? _runtimeMaterial.GetColor("_BaseColor")
                    : _runtimeMaterial.color;
            }
            ResetDummy();
        }

        void Update()
        {
            if (tuning == null || _shutdown)
                return;

            CombatClock.Ensure();
            for (int step = 0; step < CombatClock.StepsThisFrame && !HitLag.IsFrozen(gameObject); step++)
                TickCombat(CombatClock.StepSeconds);
        }

        void TickCombat(float dt)
        {
            if (_recoilTimer > 0f)
                _recoilTimer -= dt;

            if (_broken)
            {
                _brokenTimer -= dt;
                SetTint(new Color(1f, 0.85f, 0.2f));
                if (_brokenTimer <= 0f)
                    RecoverFromBreak();
                return;
            }

            RecoverPosture(dt);
            TickSwing(dt);
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || _shutdown)
                return;

            // Hits can empty HP, but only a deathblow finishes this target.
            // Post-parry recoil stops the next swing; it does not ignore damage.
            _hp = Mathf.Max(0f, _hp - attack.Damage);
            if (!_broken)
            {
                ApplyPostureDamage(attack.PostureDamage, attack.Attacker);
                if (_hp <= 0f && !_broken)
                    EnterBreak();
            }
            // The body carries the telegraph, so a live red one is not covered.
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, CurrentTelegraph != TelegraphKind.RedUnparryable);
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            if (_broken || _shutdown || amount <= 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePostureGain = 0f;
            if (_posture >= MaxPosture)
                EnterBreak();
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (_shutdown)
                return;

            float posture = tuning != null ? tuning.dummyParryablePosture : 20f;
            if (result == ParryResult.Perfect && tuning != null)
                posture *= tuning.perfectParryPostureMult;
            ApplyPostureDamage(posture, defender);
            _recoilTimer = tuning != null ? tuning.dummyRecoilTime : 0.4f;
            CurrentTelegraph = TelegraphKind.None;
            _activeTimer = 0f;
            _telegraphTimer = 0f;
            SetTint(_baseColor);
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (!CanReceiveDeathblow)
                return;
            Shutdown();
        }

        void TickSwing(float dt)
        {
            if (player == null)
            {
                var vitals = FindAnyObjectByType<PlayerVitals>();
                if (vitals != null)
                    player = vitals.transform;
            }

            if (_telegraphTimer > 0f)
            {
                _telegraphTimer -= dt;
                CurrentTelegraph = _nextSwingUnparryable ? TelegraphKind.RedUnparryable : TelegraphKind.WhiteParryable;
                if (_nextSwingUnparryable)
                    HitFlash.Clear(gameObject);
                SetTint(_nextSwingUnparryable ? Color.red : Color.white);
                if (_telegraphTimer <= 0f)
                {
                    _activeTimer = tuning.dummyAttackActive;
                    _hitPlayerThisSwing = false;
                    CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                }
                return;
            }

            if (_activeTimer > 0f)
            {
                _activeTimer -= dt;
                TryHitPlayer();
                if (_activeTimer <= 0f)
                {
                    CurrentTelegraph = TelegraphKind.None;
                    SetTint(_baseColor);
                    _nextSwingUnparryable = !_nextSwingUnparryable;
                    _swingTimer = tuning.dummySwingInterval;
                }
                return;
            }

            _swingTimer -= dt;
            if (_swingTimer <= 0f && _recoilTimer <= 0f)
            {
                _telegraphTimer = tuning.dummyTelegraphTime;
                _attackId = CombatEvents.NextAttackId();
                CombatEvents.RaiseEnemyAttackStarted(
                    gameObject,
                    _attackId,
                    _nextSwingUnparryable ? TelegraphKind.RedUnparryable : TelegraphKind.WhiteParryable);
            }
        }

        void TryHitPlayer()
        {
            if (_hitPlayerThisSwing || player == null)
                return;
            if (Vector3.Distance(transform.position, player.position) > tuning.dummyAttackRange)
                return;

            var target = player.GetComponent<ICombatTarget>();
            if (target == null)
                return;

            bool unparryable = _nextSwingUnparryable;
            var info = new AttackInfo
            {
                Attacker = gameObject,
                Damage = unparryable ? tuning.dummyUnparryableDamage : tuning.dummyParryableDamage,
                PostureDamage = unparryable ? tuning.dummyUnparryablePosture : tuning.dummyParryablePosture,
                Telegraph = unparryable ? TelegraphKind.RedUnparryable : TelegraphKind.WhiteParryable,
                HitPoint = player.position + Vector3.up,
                HitDirection = (player.position - transform.position).normalized
            };
            target.ReceiveAttack(info);
            _hitPlayerThisSwing = true;
        }

        void RecoverPosture(float dt)
        {
            _timeSincePostureGain += dt;
            if (_timeSincePostureGain >= tuning.dummyPostureRecoverDelay && _posture > 0f)
                _posture = Mathf.Max(0f, _posture - tuning.dummyPostureRecoverPerSecond * dt);
        }

        void EnterBreak()
        {
            _broken = true;
            _brokenTimer = tuning.dummyBrokenTime;
            CurrentTelegraph = TelegraphKind.None;
            _telegraphTimer = 0f;
            _activeTimer = 0f;
        }

        void RecoverFromBreak()
        {
            _broken = false;
            _posture = 0f;
            _swingTimer = 0.6f;
            SetTint(_baseColor);
        }

        void Shutdown()
        {
            _shutdown = true;
            _broken = false;
            _hp = 0f;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(new Color(0.15f, 0.15f, 0.16f));
        }

        void ResetDummy()
        {
            _hp = MaxHp;
            _posture = 0f;
            _broken = false;
            _shutdown = false;
            _swingTimer = 1.2f;
            _nextSwingUnparryable = false;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(_baseColor);
        }

        void SetTint(Color color)
        {
            if (_runtimeMaterial == null)
                return;
            if (_runtimeMaterial.HasProperty("_BaseColor"))
                _runtimeMaterial.SetColor("_BaseColor", color);
            _runtimeMaterial.color = color;
            if (_runtimeMaterial.HasProperty("_EmissionColor"))
            {
                bool glow = color == Color.white || color == Color.red || color.g > 0.8f && color.r > 0.8f;
                _runtimeMaterial.EnableKeyword("_EMISSION");
                _runtimeMaterial.SetColor("_EmissionColor", glow ? color * 1.5f : Color.black);
            }
        }
    }
}
