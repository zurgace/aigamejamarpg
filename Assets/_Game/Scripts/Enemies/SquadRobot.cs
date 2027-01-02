using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Enemies
{
    public enum RobotState
    {
        Dormant,
        Spawning,
        Chase,
        WaitingForToken,
        Cloaked,
        Reveal,
        Telegraph,
        Attack,
        Recovery,
        Flinch,
        Broken,
        Shutdown
    }

    /// <summary>
    /// Capsule placeholder for R-1 Striker, R-2 Lancer and R-3 Gunner.
    /// Hit timing uses the shared 60 Hz combat clock.
    /// </summary>
    public class SquadRobot : MonoBehaviour, ICombatTarget, IDeathblowTarget
    {
        public string SlotId { get; private set; }
        public EnemyData Data { get; private set; }
        public RobotState State { get; private set; } = RobotState.Dormant;
        public TelegraphKind CurrentTelegraph { get; private set; }
        public string CurrentMoveId => _move != null ? _move.id : null;
        public int AttackId => _attackId;
        int _attackId;
        public string CurrentHitId
        {
            get
            {
                var hit = CurrentHit();
                return hit != null ? hit.id : null;
            }
        }
        /// <summary>Progress through the current telegraph, attack or recovery phase, 0 to 1.</summary>
        public float PhaseProgress
        {
            get
            {
                var hit = CurrentHit();
                if (hit == null)
                    return 1f;
                int total = State switch
                {
                    RobotState.Telegraph => hit.startupFrames,
                    RobotState.Attack => hit.activeFrames,
                    RobotState.Recovery => hit.recoveryFrames,
                    _ => 0
                };
                return total > 0 ? Mathf.Clamp01(1f - (float)_frame / total) : 1f;
            }
        }
        public int FramesLeft => _frame;
        public EnemyHitData ActiveHit => CurrentHit();
        public int LockFrames
        {
            get
            {
                if (_move == null)
                    return 0;
                return CurrentHitId == "boar_pass_2" ? 18 : _move.lockBeforeActiveFrames;
            }
        }
        /// <summary>True for the short recovery that follows a parried melee attack.</summary>
        public bool Recoiling => _recoil > 0 && State == RobotState.Recovery;
        int _recoil;
        RobotLoadout _loadout;
        public bool HoldsToken { get; private set; }
        public bool CurrentMoveIsRed => _move != null && _move.red;
        public bool HoldsRangedToken => HoldsToken && (CurrentMoveIsRanged || HasLiveShot());

        bool CurrentMoveIsRanged
        {
            get
            {
                if (_move == null || _move.hits == null)
                    return false;
                if (_move.id == "rifle_beam")
                    return true;
                foreach (var hit in _move.hits)
                {
                    if (hit != null && hit.shape == EnemyHitShape.Projectile)
                        return true;
                }
                return false;
            }
        }
        public bool IsCloaked => State == RobotState.Cloaked;
        public bool RevealCausedByHit { get; private set; }
        public int FightIndex { get; private set; } = 1;
        public bool ForceRedOpener { get; set; }
        public bool CanCloakThisInstance { get; set; }
        public string ForcedMoveId { get; set; }
        public bool LessonInvulnerable { get; set; }
        public bool SawParry { get; private set; }
        public bool SawDodge { get; private set; }

        public Transform Transform => transform;
        public bool IsAlive => State != RobotState.Shutdown;
        public bool IsBroken => State == RobotState.Broken;
        public bool IsInvulnerable => State == RobotState.Spawning || State == RobotState.Shutdown;
        public bool CanReceiveDeathblow => State == RobotState.Broken;
        public Transform DeathblowAnchor => _fodder != null && _fodder.DeathblowAnchor != null ? _fodder.DeathblowAnchor : transform;
        public Transform LockAnchor => _fodder != null && _fodder.LockAnchor != null ? _fodder.LockAnchor : transform;
        public Transform Player => _player;
        public SquadDirector Director => _director;
        public Vector3 LockedForward => _lockedForward;
        public bool HasOpened => _opened;
        public bool LastAttackWasRed => _lastAttackWasRed;
        public bool IntroPending => _fodder != null && _fodder.IntroPending;
        FodderBehaviour _fodder;

        public float Hp => _hp;
        public float Posture => _posture;
        public float MaxHp => Data != null ? Data.maxHp : 40f;
        public float MaxPosture => Data != null ? Data.maxPosture : 40f;

        SquadDirector _director;
        Transform _player;
        Renderer _renderer;
        Material _material;
        Color _baseColor;
        float _hp;
        float _posture;
        float _timeSincePosture;
        int _frame;
        int _hitIndex;
        int _cooldown;
        int _flinchImmune;
        int _cloakCooldown;
        int _visibleFrames;
        int _brokenFrames;
        bool _hitThisSwing;
        bool _lastAttackWasRed;
        bool _deathblowLocked;
        bool _opened;
        EnemyMoveData _move;
        GunnerProjectile _liveShot;
        readonly List<GunnerProjectile> _liveShots = new List<GunnerProjectile>();
        LineRenderer _sight;
        Vector3 _beamDirection;
        bool _beamLocked;
        bool _beamFired;
        Vector3 _lockedForward;
        float _floorY = 0.9f;
        Renderer _blade;
        Material _bladeMaterial;
        static readonly Color RedTelegraph = new Color(0.878f, 0.251f, 0.184f);
        static readonly Color StrikerBladeIdle = new Color(0.122f, 0.780f, 0.604f);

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
                SawParry = true;
                NotifyParried(result == ContactResult.Perfect ? ParryResult.Perfect : ParryResult.Normal, defender);
                OnEnemyParried?.Invoke(attacker, defender, attackId);
            }
        }

        public void Configure(SquadDirector director, EnemyData data, string slotId, Transform player, int fightIndex, Renderer renderer)
        {
            _director = director;
            Data = data;
            SlotId = slotId;
            _player = player;
            FightIndex = fightIndex;
            _renderer = renderer;
            if (_renderer != null)
            {
                _material = _renderer.material;
                _baseColor = ColorFor(data.kind);
                SetTint(_baseColor);
            }
            _hp = data.maxHp;
            _posture = 0f;
            _floorY = transform.position.y;
            if (data != null && data.kind == RobotKind.Striker)
                AttachBlade();
            if (_fodder != null)
                _floorY = _fodder.FloorY;
            State = RobotState.Spawning;
            _frame = 48;
            SetColliders(false);
        }

        public void BindFodder(FodderBehaviour fodder)
        {
            _fodder = fodder;
            if (_fodder != null)
                _floorY = _fodder.FloorY;
        }

        /// <summary>Hands telegraphs and weapon colours to the loadout of a textured model.</summary>
        public void BindLoadout(RobotLoadout loadout)
        {
            _loadout = loadout;
        }

        public void RegisterShot(GunnerProjectile projectile)
        {
            if (projectile == null)
                return;
            _liveShot = projectile;
            _liveShots.Add(projectile);
            _director?.RegisterProjectile(projectile);
        }

        public void AddRecoveryFrames(int frames)
        {
            if (State == RobotState.Recovery)
                _frame += frames;
        }

        /// <summary>Ends the current move's attacks and recovers for the given frames.</summary>
        public void EndMoveEarly(int recoveryFrames)
        {
            if (_move == null || _move.hits == null)
                return;
            _hitIndex = _move.hits.Length - 1;
            State = RobotState.Recovery;
            _frame = Mathf.Max(1, recoveryFrames);
            CurrentTelegraph = TelegraphKind.None;
        }

        public void TickCombat()
        {
            if (Data == null || State == RobotState.Shutdown || State == RobotState.Dormant)
                return;
            _fodder?.Tick();

            if (_cooldown > 0) _cooldown--;
            if (_flinchImmune > 0) _flinchImmune--;
            if (_cloakCooldown > 0) _cloakCooldown--;
            _visibleFrames++;

            switch (State)
            {
                case RobotState.Spawning:
                    _frame--;
                    if (_frame <= 0)
                    {
                        SetColliders(true);
                        _fodder?.OnSpawned();
                        State = RobotState.Chase;
                    }
                    break;
                case RobotState.Chase:
                case RobotState.WaitingForToken:
                    TickNeutral();
                    RegenPosture();
                    break;
                case RobotState.Cloaked:
                    TickCloak();
                    break;
                case RobotState.Reveal:
                    _frame--;
                    SetTint(Color.cyan);
                    if (_frame <= 0)
                    {
                        SetTint(_baseColor);
                        State = RobotState.WaitingForToken;
                        CombatEvents.RaiseEnemyCloakChanged(gameObject, CloakChange.Visible);
                    }
                    break;
                case RobotState.Telegraph:
                case RobotState.Attack:
                case RobotState.Recovery:
                    TickMove();
                    RegenPosture();
                    break;
                case RobotState.Flinch:
                    _frame--;
                    if (_frame <= 0)
                        State = RobotState.WaitingForToken;
                    break;
                case RobotState.Broken:
                    if (!_deathblowLocked)
                        _brokenFrames--;
                    if (_fodder == null)
                        SetTint(new Color(1f, 0.85f, 0.2f));
                    if (_brokenFrames <= 0)
                    {
                        _posture = 0f;
                        SetTint(_baseColor);
                        State = RobotState.WaitingForToken;
                    }
                    break;
            }
        }

        public void ReceiveAttack(in AttackInfo attack)
        {
            if (!IsAlive || State == RobotState.Spawning || _deathblowLocked)
                return;
            if (LessonInvulnerable)
                return;

            if (State == RobotState.Cloaked || State == RobotState.Reveal)
                RevealFromHit();

            float damage = attack.Damage;
            float posture = attack.PostureDamage;
            _fodder?.FilterIncoming(ref damage, ref posture, attack);
            _hp = Mathf.Max(0f, _hp - damage);
            if (_hp <= 0f)
            {
                Shutdown();
                return;
            }
            float attackPosture = posture;

            if (State == RobotState.Broken)
                return;

            ApplyPostureDamage(attackPosture, attack.Attacker);
            TryFlinch();
        }

        public void ReceiveReflectedShot(float damage)
        {
            if (!IsAlive || _deathblowLocked)
                return;
            if (State == RobotState.Cloaked || State == RobotState.Reveal)
                RevealFromHit();
            float posture = 0f;
            var reflected = new AttackInfo { Attacker = gameObject, Damage = damage, PostureDamage = 0f, Category = AttackCategory.Reflected, HitPoint = transform.position };
            _fodder?.FilterIncoming(ref damage, ref posture, reflected);
            _hp = Mathf.Max(0f, _hp - damage);
            if (_hp <= 0f)
                Shutdown();
        }

        public void ApplyPostureDamage(float amount, GameObject source)
        {
            if (!IsAlive || State == RobotState.Broken || amount <= 0f || LessonInvulnerable)
                return;
            _posture = Mathf.Min(MaxPosture, _posture + amount);
            _timeSincePosture = 0f;
            if (_posture >= MaxPosture)
                EnterBreak();
        }

        public void NotifyParried(ParryResult result, GameObject defender)
        {
            if (!IsAlive || _move == null)
                return;
            var hit = CurrentHit();
            if (hit == null || !hit.parryable)
                return;

            float posture = result == ParryResult.Perfect ? hit.postureDamage * 1.5f : hit.postureDamage;
            ApplyPostureDamage(posture, defender);
            _fodder?.OnParried(result);
            if (State == RobotState.Broken)
                return;

            bool last = _move.hits == null || _hitIndex >= _move.hits.Length - 1;
            if (_fodder != null && _fodder.CancelChainOnParry())
                last = true;
            if (last)
            {
                _recoil = hit.shape != EnemyHitShape.Projectile ? 24 : 0;
                State = RobotState.Recovery;
                _frame = 24;
                CurrentTelegraph = TelegraphKind.None;
                SetTint(_baseColor);
                SetBladeColor(StrikerBladeIdle);
            }
        }

        public void NotifyProjectileParried(ParryResult result)
        {
            NotifyParried(result, _player != null ? _player.gameObject : null);
        }

        public void NotifyProjectileEnded(GunnerProjectile projectile)
        {
            _liveShots.Remove(projectile);
            if (_liveShot == projectile)
                _liveShot = null;
            if (HoldsToken && State == RobotState.Recovery && !HasLiveShot())
                ReleaseToken();
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (!CanReceiveDeathblow)
                return;
            Shutdown(true);
        }

        public void BeginDeathblowLock(GameObject attacker)
        {
            if (State != RobotState.Broken)
                return;
            _deathblowLocked = true;
        }

        public void EndDeathblowLock()
        {
            _deathblowLocked = false;
        }

        static bool FodderTravel(string moveId)
        {
            return moveId == "dog_pounce" || moveId == "dog_low_rush" || moveId == "bear_charge" || moveId == "knight_thrust"
                || moveId == "boar_pass" || moveId == "hawk_talon" || moveId == "hawk_stoop";
        }

        public static float FodderTravelDistance(string moveId)
        {
            return moveId switch
            {
                "dog_pounce" => 5f,
                "dog_low_rush" => 6f,
                "bear_charge" => 8f,
                "knight_thrust" => 5.5f,
                "boar_pass" => 8f,
                "hawk_talon" => 7f,
                "hawk_stoop" => 4f,
                _ => 0f
            };
        }

        void TickNeutral()
        {
            if (_player == null)
                return;

            FacePlayer();
            float dist = HorizontalDistance();
            if (_fodder != null)
            {
                TickFodderNeutral(dist);
                return;
            }
            bool wantsAttack = dist <= Data.preferredMaxDistance + 0.4f && _cooldown <= 0;
            if (Data.kind == RobotKind.Gunner)
                wantsAttack = dist >= 2f && dist <= (EnemyContentFactory.RifleEnabled() ? 24f : 20f) && _cooldown <= 0;

            if (CanCloakThisInstance && _cloakCooldown <= 0 && _visibleFrames > 180 && !HoldsToken && State != RobotState.Cloaked)
            {
                BeginCloak();
                return;
            }

            var chosen = wantsAttack ? ChooseMove() : null;
            if (chosen != null && _director != null && chosen.red && _director.RedAttackActive)
                chosen = null;
            if (chosen != null && _director != null && MoveIsRanged(chosen) && _director.RangedAttackActive)
                chosen = null;
            if (chosen != null && _director != null && _director.TryAcquireToken(this, MoveIsRanged(chosen), chosen.red))
            {
                BeginMove(chosen);
                return;
            }

            State = wantsAttack ? RobotState.WaitingForToken : RobotState.Chase;
            MoveNeutral(dist);
        }

        void TickCloak()
        {
            _frame--;
            MoveNeutral(HorizontalDistance());
            SetTint(new Color(0.2f, 0.8f, 0.9f, 0.35f));
            if (_frame <= 0)
                BeginReveal(false);
        }

        void TickMove()
        {
            var hit = CurrentHit();
            if (hit == null)
            {
                FinishMove();
                return;
            }

            if (State == RobotState.Telegraph)
            {
                int lockFrames = LockFrames;
                if (_move != null && _move.id == "rifle_beam")
                    TickBeamSight();
                else if (_frame > lockFrames)
                    FacePlayer();
                CurrentTelegraph = hit.parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
                SetTint(hit.parryable ? Color.white : RedTelegraph);
                SetBladeColor(hit.parryable ? Color.white : RedTelegraph);
                _frame--;
                if (_frame <= 0)
                {
                    State = RobotState.Attack;
                    _frame = Mathf.Max(1, hit.activeFrames);
                    _hitThisSwing = false;
                    CombatEvents.RaiseEnemyAttackActive(gameObject, _attackId);
                    _lockedForward = transform.forward;
                    if (hit.shape == EnemyHitShape.Projectile)
                        FireProjectile(hit);
                    if (_move != null && _move.id == "rifle_beam")
                        FireBeam(hit);
                }
                return;
            }

            if (State == RobotState.Attack)
            {
                if (hit.forwardStep > 0f || _move.id == "lunging_stab" || FodderTravel(_move.id))
                {
                    float step = _move.id == "lunging_stab" ? 6f / Mathf.Max(1, hit.activeFrames) : hit.forwardStep / Mathf.Max(1, hit.activeFrames);
                    if (FodderTravel(_move.id))
                        step = (_fodder != null ? _fodder.TravelLength : FodderTravelDistance(_move.id)) / Mathf.Max(1, hit.activeFrames);
                    if (_fodder != null)
                        _fodder.SweepAttack(_lockedForward, step);
                    else
                    {
                        transform.position += _lockedForward * step;
                        HoldFloorHeight();
                    }
                }

                if (_move != null && _move.id == "rifle_beam")
                    TryBeamHit(hit);
                else if (hit.shape != EnemyHitShape.Projectile)
                    TryHitPlayer(hit);

                if (State == RobotState.Attack && _fodder != null)
                    _fodder.AfterAttackStep();
                if (State != RobotState.Attack)
                    return;

                _frame--;
                if (_frame <= 0)
                {
                    bool last = _hitIndex >= _move.hits.Length - 1;
                    if (!last && hit.recoveryFrames <= 0)
                    {
                        _hitIndex++;
                        BeginHitStartup();
                    }
                    else
                    {
                        State = RobotState.Recovery;
                        _frame = Mathf.Max(1, hit.recoveryFrames);
                        CurrentTelegraph = TelegraphKind.None;
                        SetTint(_baseColor);
                        SetBladeColor(StrikerBladeIdle);
                    }
                }
                return;
            }

            if (_recoil > 0)
                _recoil--;
            _frame--;
            if (_frame <= 0)
                FinishMove();
        }

        void BeginMove(EnemyMoveData move)
        {
            _move = move;
            _hitIndex = 0;
            _opened = true;
            BeginHitStartup();
        }

        void BeginHitStartup()
        {
            var hit = CurrentHit();
            _recoil = 0;
            State = RobotState.Telegraph;
            _frame = hit != null ? hit.startupFrames : 1;
            CurrentTelegraph = hit != null && hit.parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
            _fodder?.OnTelegraph(hit);
            SetBladeColor(hit != null && hit.parryable ? Color.white : RedTelegraph);
            _attackId = CombatEvents.NextAttackId();
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
        }

        void FinishMove()
        {
            if (_move != null)
                _cooldown = _fodder != null ? 30 : _move.cooldownFrames;
            _fodder?.OnMoveFinished(_move != null ? _move.id : null);
            _lastAttackWasRed = _move != null && _move.red;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(_baseColor);
            SetBladeColor(StrikerBladeIdle);
            HideSight();
            if (!HasLiveShot())
                ReleaseToken();
            else
                State = RobotState.Recovery;
            if (!HoldsToken)
                State = RobotState.WaitingForToken;
        }

        void ReleaseToken()
        {
            if (!HoldsToken)
                return;
            HoldsToken = false;
            _director?.ReleaseToken(this);
        }

        public void MarkTokenHeld()
        {
            HoldsToken = true;
        }

        void TickFodderNeutral(float dist)
        {
            if (_fodder.Perched && Data.kind == RobotKind.Spider && _fodder.WantsDrop())
            {
                var drop = FindMove("spider_drop");
                if (drop != null && _director != null && _director.TryAcquireToken(this, false, true))
                {
                    BeginMove(drop);
                    return;
                }
            }

            var chosen = _cooldown <= 0 ? _fodder.ChooseMove(dist) : null;
            if (chosen != null && chosen.red && _director != null && _director.RedAttackActive)
                chosen = null;
            if (chosen != null && MoveIsRanged(chosen) && _director != null && _director.RangedAttackActive)
                chosen = null;
            if (chosen != null && _director != null && _director.TryAcquireToken(this, MoveIsRanged(chosen), chosen.red))
            {
                BeginMove(chosen);
                return;
            }

            if (_fodder.Perched && Data.kind == RobotKind.Spider && _fodder.WantsDescent)
                _fodder.StartHarmlessDescent();

            State = RobotState.WaitingForToken;
            _fodder.TickNeutral(dist);
        }

        EnemyMoveData ChooseMove()
        {
            if (!string.IsNullOrEmpty(ForcedMoveId))
            {
                var forced = FindMove(ForcedMoveId);
                if (forced != null)
                    return forced;
            }

            if (ForceRedOpener && !_opened)
            {
                var red = FindMove(Data.kind == RobotKind.Lancer ? "lunging_stab" : "low_sweep");
                if (red != null)
                    return red;
            }

            if (Data.kind == RobotKind.Lancer && !_opened)
            {
                var thrust = FindMove("long_thrust");
                if (thrust != null)
                    return thrust;
            }

            if (Data.kind == RobotKind.Gunner && !_opened)
            {
                var opener = EnemyContentFactory.RifleEnabled() ? FindMove("rifle_beam") : FindMove("aimed_shot");
                if (opener != null && HorizontalDistance() >= opener.minRange && HorizontalDistance() <= opener.maxRange)
                    return opener;
                var shot = FindMove("aimed_shot");
                if (shot != null)
                    return shot;
            }

            if (Data.kind == RobotKind.Gunner && EnemyContentFactory.RifleEnabled() && _move == null && _lastAttackWasRed)
            {
                var shot = FindMove("aimed_shot");
                if (shot != null && HorizontalDistance() >= shot.minRange && HorizontalDistance() <= shot.maxRange)
                    return shot;
            }

            if (Data.kind == RobotKind.Gunner && HorizontalDistance() <= 2f)
            {
                var shove = FindMove("carbine_shove");
                if (shove != null)
                    return shove;
            }

            EnemyMoveData best = null;
            float bestWeight = -1f;
            if (Data.moves != null)
            {
                foreach (var move in Data.moves)
                {
                    if (move.enabledFromFight > FightIndex)
                        continue;
                    float dist = HorizontalDistance();
                    if (dist < move.minRange || dist > move.maxRange)
                        continue;
                    if (move.red && _lastAttackWasRed)
                        continue;
                    if (_director != null && move.red && _director.RedAttackActive)
                        continue;
                    if (_director != null && MoveIsRanged(move) && _director.RangedAttackActive)
                        continue;
                    if (move.weight > bestWeight)
                    {
                        bestWeight = move.weight;
                        best = move;
                    }
                }
            }
            return best;
        }

        static bool MoveIsRanged(EnemyMoveData move)
        {
            if (move == null || move.hits == null)
                return false;
            if (move.id == "rifle_beam")
                return true;
            foreach (var hit in move.hits)
            {
                if (hit != null && hit.shape == EnemyHitShape.Projectile)
                    return true;
            }
            return false;
        }

        bool HasLiveShot()
        {
            for (int i = _liveShots.Count - 1; i >= 0; i--)
            {
                if (_liveShots[i] == null || !_liveShots[i].IsAlive)
                    _liveShots.RemoveAt(i);
            }
            return _liveShots.Count > 0;
        }

        EnemyMoveData FindMove(string id)
        {
            if (Data.moves == null)
                return null;
            foreach (var move in Data.moves)
            {
                if (move.id == id && move.enabledFromFight <= FightIndex)
                    return move;
            }
            return null;
        }

        EnemyHitData CurrentHit()
        {
            if (_move == null || _move.hits == null || _hitIndex < 0 || _hitIndex >= _move.hits.Length)
                return null;
            return _move.hits[_hitIndex];
        }

        void TryHitPlayer(EnemyHitData hit)
        {
            if (_hitThisSwing || _player == null)
                return;

            Vector3 toPlayer = _player.position - transform.position;
            Vector3 flat = toPlayer;
            flat.y = 0f;
            float dist = flat.magnitude;

            if (_fodder != null)
            {
                if (!_fodder.TryHit(hit))
                    return;
            }
            else if (hit.shape == EnemyHitShape.Circle)
            {
                if (dist > hit.range)
                    return;
                // _floorY is the capsule centre, 0.9 m above the deck. Keeps the margin tuned at Y = 0.
                if (_player.position.y - (_floorY - 0.9f) > hit.heightMax + 0.4f)
                    return;
            }
            else if (hit.shape == EnemyHitShape.Line)
            {
                Vector3 local = Quaternion.Inverse(Quaternion.LookRotation(_lockedForward)) * flat;
                if (local.z < 0f || local.z > hit.range || Mathf.Abs(local.x) > hit.width * 0.5f)
                    return;
            }
            else
            {
                if (dist > hit.range)
                    return;
                if (Vector3.Angle(_lockedForward, flat) > hit.arcDegrees * 0.5f)
                    return;
            }

            var target = _player.GetComponent<ICombatTarget>();
            if (target == null)
                return;

            target.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = hit.damage,
                PostureDamage = hit.postureDamage,
                Telegraph = hit.parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable,
                HitPoint = _player.position + Vector3.up,
                HitDirection = flat.normalized
            });
            _hitThisSwing = true;
        }

        void FireProjectile(EnemyHitData hit)
        {
            if (_player == null)
                return;
            if (_fodder != null && Data != null && Data.kind == RobotKind.Spider)
            {
                _fodder.FireBolt(hit);
                return;
            }
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "GunnerShot";
            shot.transform.position = transform.position + Vector3.up * 1.2f + transform.forward * 0.6f;
            Vector3 aim = _player.position + Vector3.up * 1.1f;
            if (_loadout != null && _loadout.TryGetMuzzle(out Vector3 muzzle))
            {
                shot.transform.position = muzzle;
                aim = _player.position + Vector3.up * (1.3f - FodderBehaviour.FeetOffset(_player));
                _loadout.PaintShot(shot);
            }
            shot.transform.localScale = Vector3.one * 0.25f;
            var collider = shot.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;
            var projectile = shot.AddComponent<GunnerProjectile>();
            Vector3 dir = aim - shot.transform.position;
            projectile.Launch(this, dir, hit.projectileSpeed, hit.projectileLifetime, hit.damage, hit.postureDamage);
            _liveShot = projectile;
            _liveShots.Add(projectile);
            _director?.RegisterProjectile(projectile);
        }

        public void TickProjectile(float dt)
        {
            for (int i = _liveShots.Count - 1; i >= 0; i--)
            {
                if (_liveShots[i] != null)
                    _liveShots[i].Tick(dt);
            }
        }

        void MoveNeutral(float dist)
        {
            if (_player == null)
                return;
            Vector3 toPlayer = _player.position - transform.position;
            toPlayer.y = 0f;
            Vector3 dir;
            float speed;
            if (dist > Data.preferredMaxDistance)
            {
                dir = toPlayer.normalized;
                speed = Data.approachSpeed;
            }
            else if (dist < Data.preferredMinDistance)
            {
                dir = -toPlayer.normalized;
                speed = Data.approachSpeed;
            }
            else
            {
                dir = Vector3.Cross(Vector3.up, toPlayer.normalized);
                speed = Data.circleSpeed;
            }

            transform.position += dir * speed * CombatClock.StepSeconds;
            HoldFloorHeight();
        }

        void HoldFloorHeight()
        {
            if (_fodder != null && _fodder.Perched)
                return;
            var p = transform.position;
            p.y = _floorY;
            transform.position = p;
        }

        void FacePlayer()
        {
            if (_player == null)
                return;
            Vector3 to = _player.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.001f)
                return;
            float turn = Data.turnSpeed;
            // The Boar pivots for its return pass within the 24 tracking frames.
            if (State == RobotState.Telegraph && CurrentHitId == "boar_pass_2")
                turn = Mathf.Max(turn, 720f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turn * CombatClock.StepSeconds);
        }

        void BeginCloak()
        {
            State = RobotState.Cloaked;
            _frame = Mathf.RoundToInt(Data.cloakDuration * 60f);
            CurrentTelegraph = TelegraphKind.None;
            CombatEvents.RaiseEnemyCloakChanged(gameObject, CloakChange.Cloaking);
        }

        void BeginReveal(bool fromHit)
        {
            State = RobotState.Reveal;
            RevealCausedByHit = fromHit;
            _frame = Data.revealFrames;
            _cloakCooldown = Mathf.RoundToInt(Data.cloakCooldown * 60f);
            _visibleFrames = 0;
            CombatEvents.RaiseEnemyCloakChanged(gameObject, CloakChange.Revealing);
        }

        void RevealFromHit()
        {
            // A hit always starts the reveal. Flinch immunity must not leave the Lancer cloaked.
            // Once Reveal has started, later hits must not raise the cloak-out event again.
            if (State == RobotState.Reveal)
                return;
            if (State != RobotState.Cloaked)
                return;
            BeginReveal(true);
        }

        void TryFlinch()
        {
            if (State == RobotState.Attack || State == RobotState.Broken || State == RobotState.Spawning || State == RobotState.Reveal)
                return;
            if (_fodder != null && _fodder.BlocksFlinch())
                return;
            if (State == RobotState.Telegraph && CurrentHit() != null && _frame <= 12)
                return;
            if (_flinchImmune > 0)
                return;

            _flinchImmune = Data.flinchImmunityFrames;
            if (_move != null)
                _fodder?.OnInterrupted(_move.id);
            CurrentTelegraph = TelegraphKind.None;
            ReleaseToken();
            _move = null;
            State = RobotState.Flinch;
            _frame = Data.flinchFrames;
            SetTint(_baseColor);
            SetBladeColor(StrikerBladeIdle);
        }

        void EnterBreak()
        {
            ReleaseToken();
            ExpireShots();
            HideSight();
            if (_move != null)
                _fodder?.OnInterrupted(_move.id);
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            State = RobotState.Broken;
            _brokenFrames = Mathf.RoundToInt(Data.brokenDuration * 60f);
            _deathblowLocked = false;
            _director?.NoteBreak();
            _fodder?.OnBroken();
            if (_fodder == null)
                SetTint(new Color(1f, 0.85f, 0.2f));
            SetBladeColor(StrikerBladeIdle);
        }

        void Shutdown(bool deathblow = false)
        {
            if (State == RobotState.Shutdown)
                return;
            ReleaseToken();
            ExpireShots();
            HideSight();
            State = RobotState.Shutdown;
            CurrentTelegraph = TelegraphKind.None;
            _deathblowLocked = false;
            SetColliders(false);
            _fodder?.OnShutdown();
            if (_fodder == null)
                SetTint(new Color(0.15f, 0.15f, 0.16f));
            SetBladeColor(StrikerBladeIdle);
            BreakApart(deathblow);
            _director?.NotifyShutdown(this);
        }

        void BreakApart(bool deathblow)
        {
            int chips = deathblow ? 10 : 6;
            float reach = deathblow ? 2.4f : 1.3f;
            Vector3 origin = transform.position + Vector3.up * 0.6f;
            for (int i = 0; i < chips; i++)
            {
                var chip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chip.name = "BreakChip";
                chip.transform.position = origin;
                chip.transform.localScale = Vector3.one * (deathblow ? 0.16f : 0.1f);
                var chipCollider = chip.GetComponent<Collider>();
                if (chipCollider != null)
                    chipCollider.enabled = false;
                var chipRenderer = chip.GetComponent<Renderer>();
                if (chipRenderer != null)
                    chipRenderer.material.color = new Color(0.333f, 0.345f, 0.361f);
                var flyer = chip.AddComponent<Game.Combat.SparkFlyer>();
                flyer.Begin(origin, reach);
            }

            int sparks = deathblow ? 8 : 4;
            for (int i = 0; i < sparks; i++)
            {
                var spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spark.name = "BreakSpark";
                spark.transform.position = origin;
                spark.transform.localScale = Vector3.one * 0.05f;
                var sparkCollider = spark.GetComponent<Collider>();
                if (sparkCollider != null)
                    sparkCollider.enabled = false;
                var sparkRenderer = spark.GetComponent<Renderer>();
                if (sparkRenderer != null)
                    sparkRenderer.material.color = new Color(1f, 0.945f, 0.839f);
                var flyer = spark.AddComponent<Game.Combat.SparkFlyer>();
                flyer.Begin(origin, deathblow ? 2.8f : 1.6f);
            }
        }

        void RegenPosture()
        {
            _timeSincePosture += CombatClock.StepSeconds;
            if (_timeSincePosture >= Data.postureRegenDelay && _posture > 0f)
                _posture = Mathf.Max(0f, _posture - Data.postureRegenPerSecond * CombatClock.StepSeconds);
        }

        float HorizontalDistance()
        {
            Vector3 d = _player.position - transform.position;
            d.y = 0f;
            return d.magnitude;
        }

        void SetColliders(bool enabled)
        {
            foreach (var col in GetComponentsInChildren<Collider>())
                col.enabled = enabled;
        }

        void TickBeamSight()
        {
            if (_player == null)
                return;
            EnsureSight();
            int startup = CurrentHit() != null ? CurrentHit().startupFrames : 72;
            int elapsed = startup - _frame;
            Vector3 toPlayer = _player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude < 0.001f)
                toPlayer = transform.forward;
            if (elapsed < 42)
            {
                _beamLocked = false;
                float sweep = Mathf.Sin(elapsed * 0.35f) * 10f;
                _beamDirection = Quaternion.Euler(0f, sweep, 0f) * toPlayer.normalized;
                FacePlayer();
            }
            else if (!_beamLocked)
            {
                _beamLocked = true;
                _beamDirection = toPlayer.normalized;
                transform.rotation = Quaternion.LookRotation(_beamDirection);
            }

            Vector3 origin = transform.position + Vector3.up * 1.2f;
            Vector3 end = origin + _beamDirection * BeamLength(origin, _beamDirection);
            _sight.enabled = true;
            _sight.SetPosition(0, origin);
            _sight.SetPosition(1, end);
            if (_loadout != null && _loadout.TryGetMuzzle(out Vector3 muzzle))
            {
                // Draw from the muzzle; the hit test keeps its own origin.
                _sight.SetPosition(0, muzzle);
                _sight.SetPosition(1, new Vector3(end.x, muzzle.y, end.z));
            }
            _sight.startColor = RedTelegraph;
            _sight.endColor = RedTelegraph;
            _sight.startWidth = _beamLocked ? 0.12f : 0.04f;
            _sight.endWidth = _sight.startWidth;
        }

        void FireBeam(EnemyHitData hit)
        {
            _beamFired = false;
            if (!_beamLocked && _player != null)
            {
                Vector3 toPlayer = _player.position - transform.position;
                toPlayer.y = 0f;
                _beamDirection = toPlayer.sqrMagnitude > 0.001f ? toPlayer.normalized : transform.forward;
                _beamLocked = true;
            }
            TryBeamHit(hit);
        }

        void TryBeamHit(EnemyHitData hit)
        {
            if (_beamFired || _player == null || hit == null)
                return;
            Vector3 origin = transform.position + Vector3.up * 1.2f;
            Vector3 flat = _player.position - transform.position;
            flat.y = 0f;
            float along = Vector3.Dot(flat, _beamDirection);
            if (along < 0f || along > 24f)
                return;
            Vector3 closest = _beamDirection * along;
            Vector3 offset = flat - closest;
            if (offset.magnitude > 0.6f)
                return;
            float length = BeamLength(origin, _beamDirection);
            if (along > length + 0.05f)
                return;
            var vitals = _player.GetComponent<PlayerVitals>();
            if (vitals == null)
                return;
            _beamFired = true;
            vitals.ReceiveAttack(new AttackInfo
            {
                Attacker = gameObject,
                Damage = hit.damage,
                PostureDamage = hit.postureDamage,
                Telegraph = TelegraphKind.RedUnparryable,
                HitPoint = _player.position,
                HitDirection = _beamDirection
            });
        }

        float BeamLength(Vector3 origin, Vector3 direction)
        {
            if (Physics.Raycast(origin, direction, out RaycastHit hit, 24f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<PlayerVitals>() == null && hit.collider.GetComponentInParent<SquadRobot>() == null)
                    return hit.distance;
            }
            return 24f;
        }

        void EnsureSight()
        {
            if (_sight != null)
                return;
            var go = new GameObject("RifleSight");
            go.transform.SetParent(transform, false);
            _sight = go.AddComponent<LineRenderer>();
            _sight.positionCount = 2;
            _sight.useWorldSpace = true;
            _sight.material = new Material(Shader.Find("Sprites/Default"));
            _sight.enabled = false;
        }

        void HideSight()
        {
            _beamLocked = false;
            if (_sight != null)
                _sight.enabled = false;
        }

        void ExpireShots()
        {
            for (int i = 0; i < _liveShots.Count; i++)
                _liveShots[i]?.Expire();
            _liveShots.Clear();
            _liveShot = null;
        }

        void AttachBlade()
        {
            var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "ShardlineEdge";
            blade.transform.SetParent(transform, false);
            blade.transform.localPosition = new Vector3(0.45f, 0.15f, 0.55f);
            blade.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
            blade.transform.localScale = new Vector3(0.08f, 0.04f, 1.35f);
            var collider = blade.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = false;
            _blade = blade.GetComponent<Renderer>();
            _bladeMaterial = _blade.material;
            SetBladeColor(StrikerBladeIdle);
        }

        void SetBladeColor(Color color)
        {
            if (_bladeMaterial == null || _loadout != null)
                return;
            if (_bladeMaterial.HasProperty("_BaseColor"))
                _bladeMaterial.SetColor("_BaseColor", color);
            else
                _bladeMaterial.color = color;
            if (_bladeMaterial.HasProperty("_EmissionColor"))
            {
                _bladeMaterial.EnableKeyword("_EMISSION");
                _bladeMaterial.SetColor("_EmissionColor", color * (color == StrikerBladeIdle ? 0.6f : 1.4f));
            }
        }

        void SetTint(Color color)
        {
            if (_fodder != null || _loadout != null)
                return;
            if (_material != null)
            {
                if (_material.HasProperty("_BaseColor"))
                    _material.SetColor("_BaseColor", color);
                else
                    _material.color = color;
            }
            foreach (var renderer in GetComponentsInChildren<Renderer>())
            {
                if (renderer == null || renderer == _renderer)
                    continue;
                var block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                renderer.SetPropertyBlock(block);
            }
        }

        static Color ColorFor(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Lancer => new Color(0.12f, 0.12f, 0.14f),
                RobotKind.Gunner => new Color(0.45f, 0.18f, 0.16f),
                _ => new Color(0.82f, 0.84f, 0.86f)
            };
        }
    }
}
