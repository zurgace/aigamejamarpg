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
    public class DuelistBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget
    {
        [SerializeField] BossArchetypeData archetype;
        [SerializeField] SectorData sector;
        [SerializeField] GirlData girl;
        [SerializeField] CombatTuning combatTuning;
        [SerializeField] Transform player;
        [SerializeField] Renderer bodyRenderer;

        public Transform Transform => transform;
        public bool IsAlive => _state != BossState.Shutdown;
        public bool IsBroken => _state == BossState.Broken || _state == BossState.ForcedBroken;
        public bool IsInvulnerable => _state == BossState.PhaseTransition || _state == BossState.Deathblow || _state == BossState.Intro;
        public bool CanReceiveDeathblow => IsBroken && IsAlive;
        public bool ForcedBreak => _state == BossState.ForcedBroken;
        public TelegraphKind CurrentTelegraph { get; private set; }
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

        void Update()
        {
            if (player == null)
            {
                var vitals = FindAnyObjectByType<PlayerVitals>();
                if (vitals != null)
                    player = vitals.transform;
            }

            float dt = Time.deltaTime;
            TickCooldowns(dt);
            if (_armorTimer > 0f)
                _armorTimer -= dt;

            switch (_state)
            {
                case BossState.Intro:
                    TickIntro(dt);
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
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _armorTimer = archetype.armorSeconds;
                        EnterIdle();
                    }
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

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (!CanReceiveDeathblow)
                return;

            _state = BossState.Deathblow;
            CurrentTelegraph = TelegraphKind.None;
            if (_segment < (sector != null ? sector.healthSegments : 2))
            {
                _segment++;
                _phase = 2;
                _hp = MaxHp;
                _posture = 0f;
                _perfectCount = 0;
                LastBanter = girl != null ? girl.phaseChange : "";
                _state = BossState.PhaseTransition;
                _stateTimer = archetype.phaseTransitionSeconds;
                SetTint(girl != null ? girl.paletteAccent : Color.gray);
            }
            else
            {
                _state = BossState.Shutdown;
                LastBanter = girl != null ? girl.defeat : "";
                SetTint(new Color(0.12f, 0.12f, 0.13f));
            }
            RaisePosture();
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
            _stateTimer = 1.0f;
            LastBanter = girl != null ? girl.bossIntro : "";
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
                transform.position += to.normalized * archetype.runSpeed * dt;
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
                    transform.position += _chargeDir * (hit.range / Mathf.Max(0.01f, hit.ActiveSeconds)) * dt;
                else if (hit.forwardStep > 0f)
                    transform.position += transform.forward * (hit.forwardStep / Mathf.Max(0.01f, hit.ActiveSeconds)) * dt;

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
                if (player.position.y > 1.0f)
                    return;
                Vector3 flat = toPlayer;
                flat.y = 0f;
                if (flat.magnitude > 1.6f)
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
