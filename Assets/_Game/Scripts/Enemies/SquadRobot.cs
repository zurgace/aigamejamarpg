using Game.Combat;
using Game.Data;
using Game.Player;
using UnityEngine;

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
        public bool HoldsToken { get; private set; }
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
        bool _opened;
        EnemyMoveData _move;
        GunnerProjectile _liveShot;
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
            State = RobotState.Spawning;
            _frame = 48;
            SetColliders(false);
        }

        public void TickCombat()
        {
            if (Data == null || State == RobotState.Shutdown || State == RobotState.Dormant)
                return;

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
                    _brokenFrames--;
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
            if (!IsAlive || State == RobotState.Spawning)
                return;
            if (LessonInvulnerable)
                return;

            if (State == RobotState.Cloaked || State == RobotState.Reveal)
                RevealFromHit();

            _hp = Mathf.Max(0f, _hp - attack.Damage);
            if (_hp <= 0f)
            {
                Shutdown();
                return;
            }

            if (State == RobotState.Broken)
                return;

            ApplyPostureDamage(attack.PostureDamage, attack.Attacker);
            TryFlinch();
        }

        public void ReceiveReflectedShot(float damage)
        {
            if (!IsAlive)
                return;
            if (State == RobotState.Cloaked || State == RobotState.Reveal)
                RevealFromHit();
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
            if (State == RobotState.Broken)
                return;

            bool last = _move.hits == null || _hitIndex >= _move.hits.Length - 1;
            if (last)
            {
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
            if (_liveShot == projectile)
                _liveShot = null;
            if (HoldsToken && State == RobotState.Recovery && _liveShot == null)
                ReleaseToken();
        }

        public void ReceiveDeathblow(GameObject attacker)
        {
            if (!CanReceiveDeathblow)
                return;
            Shutdown();
        }

        void TickNeutral()
        {
            if (_player == null)
                return;

            FacePlayer();
            float dist = HorizontalDistance();
            bool wantsAttack = dist <= Data.preferredMaxDistance + 0.4f && _cooldown <= 0;
            if (Data.kind == RobotKind.Gunner)
                wantsAttack = dist >= 3f && dist <= 20f && _cooldown <= 0;

            if (CanCloakThisInstance && _cloakCooldown <= 0 && _visibleFrames > 180 && !HoldsToken && State != RobotState.Cloaked)
            {
                BeginCloak();
                return;
            }

            if (wantsAttack && _director != null && _director.TryAcquireToken(this))
            {
                BeginMove(ChooseMove());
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
                int lockFrames = _move.lockBeforeActiveFrames;
                if (_frame > lockFrames)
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
                }
                return;
            }

            if (State == RobotState.Attack)
            {
                if (hit.forwardStep > 0f || _move.id == "lunging_stab")
                {
                    float step = _move.id == "lunging_stab" ? 6f / Mathf.Max(1, hit.activeFrames) : hit.forwardStep / Mathf.Max(1, hit.activeFrames);
                    transform.position += _lockedForward * step;
                    HoldFloorHeight();
                }

                if (hit.shape != EnemyHitShape.Projectile)
                    TryHitPlayer(hit);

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
            State = RobotState.Telegraph;
            _frame = hit != null ? hit.startupFrames : 1;
            CurrentTelegraph = hit != null && hit.parryable ? TelegraphKind.WhiteParryable : TelegraphKind.RedUnparryable;
            SetBladeColor(hit != null && hit.parryable ? Color.white : RedTelegraph);
            _attackId = CombatEvents.NextAttackId();
            CombatEvents.RaiseEnemyAttackStarted(gameObject, _attackId, CurrentTelegraph);
        }

        void FinishMove()
        {
            if (_move != null)
                _cooldown = _move.cooldownFrames;
            _lastAttackWasRed = _move != null && _move.red;
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            SetTint(_baseColor);
            SetBladeColor(StrikerBladeIdle);
            if (_liveShot == null)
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
                var shot = FindMove("aimed_shot");
                if (shot != null)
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
                    if (move.red && _lastAttackWasRed)
                        continue;
                    if (_director != null && move.red && _director.RedAttackActive)
                        continue;
                    if (move.weight > bestWeight)
                    {
                        bestWeight = move.weight;
                        best = move;
                    }
                }
            }
            return best ?? Data.moves[0];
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

            if (hit.shape == EnemyHitShape.Circle)
            {
                if (dist > hit.range)
                    return;
                if (_player.position.y > hit.heightMax + 0.4f)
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
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "GunnerShot";
            shot.transform.position = transform.position + Vector3.up * 1.2f + transform.forward * 0.6f;
            shot.transform.localScale = Vector3.one * 0.25f;
            var collider = shot.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;
            var projectile = shot.AddComponent<GunnerProjectile>();
            Vector3 dir = (_player.position + Vector3.up * 1.1f) - shot.transform.position;
            projectile.Launch(this, dir, hit.projectileSpeed, hit.projectileLifetime, hit.damage, hit.postureDamage);
            _liveShot = projectile;
            _director?.RegisterProjectile(projectile);
        }

        public void TickProjectile(float dt)
        {
            if (_liveShot != null)
                _liveShot.Tick(dt);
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
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), Data.turnSpeed * CombatClock.StepSeconds);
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
            if (State == RobotState.Telegraph && CurrentHit() != null && _frame <= 12)
                return;
            if (_flinchImmune > 0)
                return;

            _flinchImmune = Data.flinchImmunityFrames;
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
            _liveShot?.Expire();
            _move = null;
            CurrentTelegraph = TelegraphKind.None;
            State = RobotState.Broken;
            _brokenFrames = Mathf.RoundToInt(Data.brokenDuration * 60f);
            SetTint(new Color(1f, 0.85f, 0.2f));
            SetBladeColor(StrikerBladeIdle);
        }

        void Shutdown()
        {
            ReleaseToken();
            _liveShot?.Expire();
            State = RobotState.Shutdown;
            CurrentTelegraph = TelegraphKind.None;
            SetColliders(false);
            SetTint(new Color(0.15f, 0.15f, 0.16f));
            SetBladeColor(StrikerBladeIdle);
            _director?.NotifyShutdown(this);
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
            if (_bladeMaterial == null)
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
            if (_material == null)
                return;
            if (_material.HasProperty("_BaseColor"))
                _material.SetColor("_BaseColor", color);
            else
                _material.color = color;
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
