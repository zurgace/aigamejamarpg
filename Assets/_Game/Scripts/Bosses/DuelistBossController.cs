using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Greybox Sector 1 Duelist. Shared moveset comes from BossArchetypeData.
    /// GirlData may change palette and banter only.
    /// </summary>
    public class DuelistBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget, IBossHud
    {
        public string NameplateSuffix => "Sector 1";
        [SerializeField] BossArchetypeData archetype;
        [SerializeField] SectorData sector;
        [SerializeField] GirlData girl;
        [SerializeField] CombatTuning combatTuning;
        [SerializeField] Transform player;
        [SerializeField] Renderer bodyRenderer;

        public Transform Transform => transform;
        public GirlData Girl => girl;
        public bool IsAlive => _state != BossState.Shutdown;
        public bool IsBroken => _state == BossState.Broken || _state == BossState.ForcedBroken;
        public bool IsInvulnerable => _state == BossState.PhaseTransition || _state == BossState.Deathblow || _state == BossState.Intro;
        public bool NameplateVisible { get; private set; }
        public bool IntroIsRetry { get; private set; }
        public event System.Action<GameObject, GameObject, int> OnBossParried;
        public bool CanReceiveDeathblow => IsBroken && IsAlive;
        public bool ForcedBreak => _state == BossState.ForcedBroken;
        public TelegraphKind CurrentTelegraph { get; private set; }
        public float LockOnReleaseDistance => sector != null ? sector.lockOnReleaseDistance : 25f;
        public bool IsArmored => _armorTimer > 0f;
        public bool LastDeathblowWasFinal { get; private set; }
        int _attackId;
        public string CurrentHitId => _move != null && _hitIndex >= 0 && _move.hits != null && _hitIndex < _move.hits.Length
            ? _move.hits[_hitIndex].id
            : null;
        public int Phase => _phase;
        public int Segment => _segment;
        public float Hp => _hp;
        public float MaxHp => sector != null ? sector.hpPerSegment : 300f;
        public float Posture => _posture;
        public float MaxPosture => archetype != null ? archetype.postureMax : 100f;
        public string DisplayName => girl != null ? girl.displayName : "Duelist";
        public string LastBanter { get; private set; } = "";
        public int PerfectParryCount => _perfectCount;

        public System.Action<float, float> OnBossPostureChanged;

        enum BossState
        {
            Intro, Idle, Approach, Telegraph, Attack, Recovery, Recoil,
            Staggered, Broken, ForcedBroken, Deathblow, PhaseTransition, Shutdown
        }

        enum HitPhase { Startup, Active, Recovery }

        BossState _state = BossState.Intro;
        HitPhase _hitPhase;
        int _phase = 1;
        int _segment = 1;
        float _hp;
        float _posture;
        float _timeSincePostureGain = 999f;
        float _stateTimer;
        float _armorTimer;
        float _neutralTimer;
        int _hitIndex;
        BossMoveData _move;
        bool _hitPlayerThisSwing;
        int _perfectCount;
        string _lastMoveId;
        int _sameMoveCount;
        readonly System.Collections.Generic.Dictionary<string, float> _cooldowns = new System.Collections.Generic.Dictionary<string, float>();
        Material _runtimeMaterial;
        Vector3 _chargeDir;
        System.Random _rng = new System.Random(17);
        bool _introSeen;
        bool _deathblowApplied;
        bool _pendingShutdown;
        bool _pendingTransition;
        float _transitionElapsed;
        float _introElapsed;
        PlayerVitals _playerVitals;

        public void Configure(BossArchetypeData moveset, SectorData sectorData, GirlData girlData, CombatTuning tuning, Transform playerTransform, Renderer renderer)
        {
            archetype = moveset;
            sector = sectorData;
            girl = girlData;
            combatTuning = tuning;
            player = playerTransform;
            bodyRenderer = renderer;
            ResetEncounter();
        }

        void Awake()
        {
            if (bodyRenderer == null)
                bodyRenderer = GetComponentInChildren<Renderer>();
            if (bodyRenderer != null)
                _runtimeMaterial = bodyRenderer.material;
            if (archetype == null)
                archetype = DuelistContentFactory.CreateDuelistArchetype();
            if (sector == null)
                sector = DuelistContentFactory.CreateSector1();
            if (girl == null)
                girl = DuelistContentFactory.CreateLian();
            ResetEncounter();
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

            // Intro and the 2.67 s phase sequence follow unscaled time so hit-stop
            // does not push Phase 2 off the scheduled downbeat. Pause freezes them.
            if (!Game.Flow.PauseMenu.IsPaused)
                TickSequence(Time.unscaledDeltaTime);

            CombatClock.Ensure();
            for (int step = 0; step < CombatClock.StepsThisFrame && !HitLag.IsFrozen(gameObject); step++)
                TickCombat(CombatClock.StepSeconds);
        }

        void TickSequence(float unscaledDt)
        {
            if (_state == BossState.Deathblow)
                _transitionElapsed += unscaledDt;

            if (_state == BossState.Intro)
            {
                _introElapsed += unscaledDt;
                float nameplateAt = IntroIsRetry ? 0f : 8f / 3f;
                float duration = IntroIsRetry ? 8f / 3f : 16f / 3f;
                NameplateVisible = _introElapsed >= nameplateAt;
                SetPlayerIntroLock(true);

                bool skip = IntroIsRetry && _introElapsed >= 0.5f && SkipPressed();
                if (skip || _introElapsed >= duration)
                    FinishIntro();
                return;
            }

            if (_state == BossState.PhaseTransition)
            {
                SetPlayerIntroLock(true);
                _transitionElapsed += unscaledDt;
                if (_transitionElapsed >= 8f / 3f)
                {
                    _phase = 2;
                    _armorTimer = archetype != null ? archetype.armorSeconds : 1f;
                    SetPlayerIntroLock(false);
                    EnterIdle();
                }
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

        void FinishIntro()
        {
            _introSeen = true;
            NameplateVisible = false;
            SetPlayerIntroLock(false);
            EnterIdle();
        }

        void SetPlayerIntroLock(bool locked)
        {
            if (_playerVitals == null && player != null)
                _playerVitals = player.GetComponent<PlayerVitals>();
            if (_playerVitals == null)
                return;
            var source = _state == BossState.PhaseTransition
                ? PlayerVitals.InvulnerabilitySource.PhaseTransition
                : PlayerVitals.InvulnerabilitySource.Intro;
            _playerVitals.SetInvulnerable(source, locked);
        }

        void HandleParryResolved(ContactResult result, GameObject attacker, GameObject defender, int attackId)
        {
            if (attacker != gameObject)
                return;

            if (result == ContactResult.Perfect || result == ContactResult.Normal)
            {
                NotifyParried(result == ContactResult.Perfect ? ParryResult.Perfect : ParryResult.Normal, defender);
                OnBossParried?.Invoke(attacker, defender, attackId);
            }
            else
            {
                NotifyGuardedOrHit();
            }
        }

        void TickCombat(float dt)
        {
            TickCooldowns(dt);
            if (_armorTimer > 0f)
                _armorTimer -= dt;

            switch (_state)
            {
                case BossState.Intro:
                    FacePlayer(dt);
                    break;
                case BossState.Idle:
                case BossState.Approach:
                    TickNeutral(dt);
                    RegenPosture(dt);
                    break;
                case BossState.Telegraph:
                case BossState.Attack:
                case BossState.Recovery:
                case BossState.Recoil:
                    TickMove(dt);
                    RegenPosture(dt);
                    break;
                case BossState.Staggered:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                        EnterIdle();
                    break;
                case BossState.Broken:
                    _stateTimer -= dt;
                    SetTint(new Color(1f, 0.85f, 0.2f));
                    if (_hp <= 0f)
                        EnterForcedBreak();
                    else if (_stateTimer <= 0f)
                        RecoverFromBreak();
                    break;
                case BossState.ForcedBroken:
                    SetTint(new Color(1f, 0.55f, 0.15f));
                    break;
                case BossState.PhaseTransition:
                    break;
            }
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || IsInvulnerable)
                return;

            if (_state == BossState.ForcedBroken)
                return;

            _hp = Mathf.Max(0f, _hp - attack.Damage);
            HitFeedback.EnemyHit(attack, gameObject, attack.Damage, false);
            if (_state != BossState.Broken && _armorTimer <= 0f)
                AddPosture(attack.PostureDamage);

            if (_hp <= 0f)
            {
                EnterForcedBreak();
                return;
            }

            if (_posture >= MaxPosture && _state != BossState.Broken)
                EnterBreak();
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            AddPosture(amount);
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (!IsAlive || _move == null || _hitIndex < 0 || _hitIndex >= _move.hits.Length)
                return;

            var hit = _move.hits[_hitIndex];
            if (!hit.parryable)
                return;

            float posture = result == ParryResult.Perfect ? hit.bossPostureOnPerfectParry : hit.bossPostureOnNormalParry;
            if (_armorTimer <= 0f)
                AddPosture(posture);

            if (result == ParryResult.Perfect)
            {
                if (_armorTimer <= 0f)
                    _perfectCount++;
                if (_posture >= MaxPosture)
                {
                    EnterBreak();
                    return;
                }
                if (_perfectCount >= archetype.perfectParryStaggerCount)
                {
                    EnterStagger();
                    return;
                }
            }
            else
            {
                _perfectCount = 0;
                if (_posture >= MaxPosture)
                    EnterBreak();
            }
        }

        public void NotifyGuardedOrHit()
        {
            _perfectCount = 0;
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (!CanReceiveDeathblow && _state != BossState.Deathblow)
                return;
            _state = BossState.Deathblow;
            _deathblowApplied = false;
            _pendingShutdown = false;
            _pendingTransition = false;
            LastDeathblowWasFinal = false;
            _transitionElapsed = 0f;
            CurrentTelegraph = TelegraphKind.None;
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (_deathblowApplied)
                return;
            if (_state != BossState.Deathblow && !CanReceiveDeathblow)
                return;

            _deathblowApplied = true;
            _state = BossState.Deathblow;
            CurrentTelegraph = TelegraphKind.None;
            LastDeathblowWasFinal = _segment >= (sector != null ? sector.healthSegments : 2);
            if (!LastDeathblowWasFinal)
            {
                _pendingTransition = true;
                LastBanter = girl != null ? girl.phaseChange : "";
            }
            else
            {
                _pendingShutdown = true;
                LastBanter = girl != null ? girl.defeat : "";
            }
        }

        public void EndDeathblowLock()
        {
            if (_pendingShutdown)
            {
                _state = BossState.Shutdown;
                Game.Flow.RunState.Instance?.MarkSector1BossDefeated();
                SetTint(new Color(0.12f, 0.12f, 0.13f));
                SetPlayerIntroLock(false);
                RaisePosture();
                return;
            }

            if (_pendingTransition)
            {
                _segment++;
                _hp = MaxHp;
                _posture = 0f;
                _perfectCount = 0;
                _state = BossState.PhaseTransition;
                SetPlayerIntroLock(true);
                SetTint(girl != null ? girl.paletteAccent : Color.gray);
                RaisePosture();
            }
        }

        public void RetryEncounter()
        {
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.Sector1BossDefeated)
            {
                RestoreDefeat();
                return;
            }
            _introSeen = true;
            SetPlayerIntroLock(false);
            if (_playerVitals != null)
                _playerVitals.SetInvulnerable(PlayerVitals.InvulnerabilitySource.PhaseTransition, false);
            ResetEncounter();
            transform.position = new Vector3(0f, 0.9f, 0f);
        }

        public void RestoreDefeat()
        {
            SetPlayerIntroLock(false);
            _hp = 0f;
            _state = BossState.Shutdown;
            LastDeathblowWasFinal = true;
            CurrentTelegraph = TelegraphKind.None;
        }

        public void ResetEncounter()
        {
            _phase = 1;
            _segment = 1;
            _hp = MaxHp;
            _posture = 0f;
            _perfectCount = 0;
            _armorTimer = 0f;
            _state = BossState.Intro;
            _move = null;
            _hitIndex = 0;
            _deathblowApplied = false;
            _pendingShutdown = false;
            _pendingTransition = false;
            LastDeathblowWasFinal = false;
            _cooldowns.Clear();
            _lastMoveId = null;
            _sameMoveCount = 0;
            IntroIsRetry = _introSeen;
            _introElapsed = 0f;
            NameplateVisible = IntroIsRetry;
            _stateTimer = IntroIsRetry ? 8f / 3f : 16f / 3f;
            LastBanter = IntroIsRetry ? "" : (girl != null ? girl.bossIntro : "");
            CurrentTelegraph = TelegraphKind.None;
            ApplyPalette();
            RaisePosture();
        }

        void TickIntro(float dt)
        {
            _stateTimer -= dt;
            FacePlayer(dt);
            if (_stateTimer <= 0f)
                EnterIdle();
        }

        void TickNeutral(float dt)
        {
            if (player == null)
                return;

            FacePlayer(dt);
            float dist = HorizontalDistance();
            _neutralTimer -= dt;

            if (dist > 3.5f)
            {
                _state = BossState.Approach;
                Vector3 to = player.position - transform.position;
                to.y = 0f;
                MoveBoss(to.normalized * archetype.runSpeed * dt);
            }
            else
            {
                _state = BossState.Idle;
            }

            if (_neutralTimer <= 0f)
                TryStartMove(dist);
        }

        void TryStartMove(float dist)
        {
            var weights = archetype.aiWeights;
            float total = 0f;
            var valid = new System.Collections.Generic.List<BossAiWeight>();
            foreach (var weight in weights)
            {
                float w = _phase >= 2 ? weight.phase2Weight : weight.phase1Weight;
                if (w <= 0f)
                    continue;
                if (dist < weight.minRange || dist > weight.maxRange)
                    continue;
                if (_cooldowns.TryGetValue(weight.moveId, out float cd) && cd > 0f)
                    continue;
                if (_sameMoveCount >= 2 && weight.moveId == _lastMoveId && HasOtherValid(dist, weight.moveId))
                    continue;
                valid.Add(weight);
                total += w;
            }

            if (valid.Count == 0)
            {
                _neutralTimer = 10f / 60f;
                return;
            }

            float roll = (float)_rng.NextDouble() * total;
            BossAiWeight chosen = valid[0];
            foreach (var weight in valid)
            {
                float w = _phase >= 2 ? weight.phase2Weight : weight.phase1Weight;
                roll -= w;
                if (roll <= 0f)
                {
                    chosen = weight;
                    break;
                }
            }

            StartMove(FindMove(chosen.moveId));
            float cooldown = _phase >= 2 ? chosen.phase2Cooldown : chosen.phase1Cooldown;
            _cooldowns[chosen.moveId] = cooldown;
        }

        bool HasOtherValid(float dist, string exceptId)
        {
            foreach (var weight in archetype.aiWeights)
            {
                if (weight.moveId == exceptId)
                    continue;
                float w = _phase >= 2 ? weight.phase2Weight : weight.phase1Weight;
                if (w > 0f && dist >= weight.minRange && dist <= weight.maxRange)
                    return true;
            }
            return false;
        }

        BossMoveData FindMove(string id)
        {
            foreach (var move in archetype.moves)
            {
                if (move.id == id)
                    return move;
            }
            return archetype.moves[0];
        }

        void StartMove(BossMoveData move)
        {
            _move = move;
            _hitIndex = 0;
            _hitPhase = HitPhase.Startup;
            _stateTimer = 0f;
            _state = BossState.Telegraph;
            _hitPlayerThisSwing = false;
            if (_lastMoveId == move.id)
                _sameMoveCount++;
            else
            {
                _lastMoveId = move.id;
                _sameMoveCount = 1;
            }
            ShowTelegraph();
            BeginAttackTell();
        }

        void BeginAttackTell()
        {
            _attackId = CombatEvents.NextAttackId();
            var hit = _move != null && _move.hits != null && _hitIndex < _move.hits.Length ? _move.hits[_hitIndex] : null;
            var color = hit != null && !hit.parryable ? TelegraphKind.RedUnparryable : TelegraphKind.WhiteParryable;
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, color);
        }

        void TickMove(float dt)
        {
            if (_move == null)
            {
                EnterIdle();
                return;
            }

            var hit = _move.hits[_hitIndex];
            FacePlayer(dt);
            _stateTimer += dt;

            if (_hitPhase == HitPhase.Startup)
            {
                _state = BossState.Telegraph;
                ShowTelegraph();
                if (_stateTimer >= hit.StartupSeconds(_phase))
                {
                    _hitPhase = HitPhase.Active;
                    _state = BossState.Attack;
                    _stateTimer = 0f;
                    _hitPlayerThisSwing = false;
                    CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                    if (hit.shape == BossHitShape.Charge && player != null)
                    {
                        _chargeDir = player.position - transform.position;
                        _chargeDir.y = 0f;
                        _chargeDir.Normalize();
                    }
                }
            }
            else if (_hitPhase == HitPhase.Active)
            {
                if (hit.shape == BossHitShape.Charge)
                    MoveBoss(_chargeDir * (hit.range / Mathf.Max(0.01f, hit.ActiveSeconds)) * dt);
                else if (hit.forwardStep > 0f)
                    MoveBoss(transform.forward * (hit.forwardStep / Mathf.Max(0.01f, hit.ActiveSeconds)) * dt);

                TryHitPlayer(hit);
                if (_stateTimer >= hit.ActiveSeconds)
                {
                    bool last = _hitIndex >= _move.hits.Length - 1;
                    if (!last && hit.recoveryFrames <= 0)
                    {
                        _hitIndex++;
                        _hitPhase = HitPhase.Startup;
                        _stateTimer = 0f;
                        _state = BossState.Telegraph;
                        ShowTelegraph();
                        BeginAttackTell();
                    }
                    else
                    {
                        _hitPhase = HitPhase.Recovery;
                        _state = BossState.Recovery;
                        _stateTimer = 0f;
                        CurrentTelegraph = TelegraphKind.None;
                        ApplyPalette();
                    }
                }
            }
            else
            {
                float recovery = Mathf.Max(hit.RecoverySeconds, 0.20f);
                if (_stateTimer >= recovery)
                    EnterIdle();
            }
        }

        void TryHitPlayer(BossHitData hit)
        {
            if (_hitPlayerThisSwing || player == null)
                return;

            Vector3 toPlayer = player.position - transform.position;
            float height = player.position.y;
            if (hit.shape == BossHitShape.Circle)
            {
                if (toPlayer.magnitude > hit.range)
                    return;
                if (height < hit.heightMin || height > hit.heightMax + 1.0f)
                    return;
            }
            else if (hit.shape == BossHitShape.Charge)
            {
                // Spec: a player whose feet are at or above 1.0 m clears the charge.
                // The capsule transform is the center, so feet are half the height below it.
                if (FeetHeight(player) >= 1.0f)
                    return;

                Vector3 flat = toPlayer;
                flat.y = 0f;
                Vector3 lane = _chargeDir.sqrMagnitude > 0.001f ? _chargeDir : transform.forward;
                lane.y = 0f;
                lane.Normalize();
                float along = Vector3.Dot(flat, lane);
                float lateral = Vector3.Cross(lane, flat).magnitude;
                float halfWidth = (hit.width > 0.01f ? hit.width : 1.8f) * 0.5f;
                // The charge travels up to hit.range, but the hitbox stays on Lian.
                // A player farther ahead is not hit until she reaches them.
                const float chargeReach = 1.6f;
                if (along < -0.4f || along > chargeReach || lateral > halfWidth)
                    return;
            }
            else
            {
                Vector3 flat = toPlayer;
                flat.y = 0f;
                if (flat.magnitude > hit.range)
                    return;
                if (Vector3.Angle(transform.forward, flat) > hit.arcDegrees * 0.5f)
                    return;
            }

            var target = player.GetComponent<ICombatTarget>();
            if (target == null)
                return;

            var info = new AttackInfo
            {
                Attacker = gameObject,
                Damage = hit.damage,
                PostureDamage = hit.playerPosture,
                Telegraph = hit.parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable,
                HitPoint = player.position + Vector3.up,
                HitDirection = toPlayer.normalized
            };
            target.ReceiveAttack(info);
            _hitPlayerThisSwing = true;

            var vitals = player.GetComponent<PlayerVitals>();
            if (vitals != null)
            {
                // Guard/hit resets the perfect-parry streak when the swing connects.
            }
        }

        void ShowTelegraph()
        {
            if (_move == null)
                return;
            bool parryable = _move.hits[_hitIndex].parryable;
            CurrentTelegraph = parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
            SetTint(parryable ? Color.white : Color.red);
        }

        void EnterIdle()
        {
            _state = BossState.Idle;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            _neutralTimer = _phase >= 2 ? archetype.phase2NeutralSeconds : archetype.phase1NeutralSeconds;
            ApplyPalette();
        }

        void EnterStagger()
        {
            _state = BossState.Staggered;
            _stateTimer = archetype.perfectParryStaggerSeconds;
            _perfectCount = 0;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(new Color(0.7f, 0.7f, 1f));
        }

        void EnterBreak()
        {
            _state = BossState.Broken;
            _stateTimer = archetype.postureBreakSeconds;
            _posture = MaxPosture;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            _perfectCount = 0;
            RaisePosture();
        }

        void EnterForcedBreak()
        {
            _hp = 0f;
            _posture = MaxPosture;
            _state = BossState.ForcedBroken;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            _perfectCount = 0;
            RaisePosture();
        }

        void RecoverFromBreak()
        {
            _posture = 0f;
            _armorTimer = archetype.armorSeconds;
            EnterIdle();
            RaisePosture();
        }

        void AddPosture(float amount)
        {
            if (amount <= 0f || _state == BossState.Broken || _state == BossState.ForcedBroken || _armorTimer > 0f)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePostureGain = 0f;
            RaisePosture();
        }

        void RegenPosture(float dt)
        {
            if (_state == BossState.Broken || _state == BossState.ForcedBroken || _state == BossState.Staggered)
                return;
            _timeSincePostureGain += dt;
            if (_timeSincePostureGain < archetype.postureRegenDelay || _posture <= 0f)
                return;
            float rate = archetype.postureRegenPerSecond;
            if (_hp < MaxHp * archetype.lowHpThreshold)
                rate *= archetype.lowHpRegenMultiplier;
            _posture = Mathf.Max(0f, _posture - rate * dt);
            RaisePosture();
        }

        void RaisePosture()
        {
            OnBossPostureChanged?.Invoke(_posture, MaxPosture);
        }

        void TickCooldowns(float dt)
        {
            var keys = new System.Collections.Generic.List<string>(_cooldowns.Keys);
            foreach (var key in keys)
                _cooldowns[key] = Mathf.Max(0f, _cooldowns[key] - dt);
        }

        void FacePlayer(float dt)
        {
            if (player == null)
                return;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.001f)
                return;
            Quaternion target = Quaternion.LookRotation(to.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, archetype.turnRate * dt);
        }

        void MoveBoss(Vector3 delta)
        {
            Vector3 next = transform.position + delta;
            Vector3 flat = new Vector3(next.x, 0f, next.z);
            const float arenaRadius = 12f;
            const float wallHalfThickness = 0.2f;
            float bodyRadius = 0.5f;
            var capsule = GetComponent<CapsuleCollider>();
            if (capsule != null)
                bodyRadius = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
            float arenaLimit = arenaRadius - wallHalfThickness - bodyRadius;
            if (flat.magnitude > arenaLimit)
            {
                flat = flat.normalized * arenaLimit;
                next.x = flat.x;
                next.z = flat.z;
            }
            transform.position = next;
        }

        static float FeetHeight(Transform actor)
        {
            var controller = actor.GetComponent<CharacterController>();
            if (controller != null)
                return actor.position.y + controller.center.y - controller.height * 0.5f;
            return actor.position.y;
        }

        float HorizontalDistance()
        {
            if (player == null)
                return 999f;
            Vector3 d = player.position - transform.position;
            d.y = 0f;
            return d.magnitude;
        }

        void ApplyPalette()
        {
            if (girl == null)
            {
                SetTint(new Color(0.55f, 0.2f, 0.22f));
                return;
            }
            SetTint(girl.palettePrimary);
        }

        void SetTint(Color color)
        {
            if (_runtimeMaterial == null)
                return;
            if (_runtimeMaterial.HasProperty("_BaseColor"))
                _runtimeMaterial.SetColor("_BaseColor", color);
            _runtimeMaterial.color = color;
        }
    }
}
