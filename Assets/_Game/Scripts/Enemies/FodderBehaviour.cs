using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Fodder behaviour layered on SquadRobot. Rigged models are posed by RobotRigDriver;
    /// other visuals use a whole-body procedural lean. Fodder dies at 0 HP.
    /// </summary>
    public class FodderBehaviour : MonoBehaviour
    {
        public Transform LockAnchor { get; private set; }
        public Transform DeathblowAnchor { get; private set; }
        public float FloorY { get; private set; }
        public bool Perched => _perched;
        public bool IntroPending { get; private set; }
        public bool Airborne => _robot != null && _robot.Data.kind == RobotKind.Hawk && !_hawkLanded && _robot.IsAlive;
        public bool Staggered => _stagger > 0 && _robot != null && _robot.IsAlive;
        public bool GuardOpen => _guardOpen > 0 && _robot != null && _robot.IsAlive;

        /// <summary>
        /// The player's basic swing is a sphere centred 1.9 m above the floor with a 0.7 m radius,
        /// because the player root sits at the capsule centre. Low hurtboxes reach up into it.
        /// </summary>
        public const float ReachableHurtboxTop = 1.9f;
        const int DiveFrames = 18;
        const int FlightShiftFrames = 30;
        const float HawkCruise = 2.6f;
        const float HawkStoopHeight = 3.0f;

        SquadRobot _robot;
        Transform _visual;
        bool _rigged;
        Transform _marker;
        Renderer _markerRenderer;
        MeshFilter _markerMesh;
        readonly Dictionary<string, int> _cooldowns = new Dictionary<string, int>();
        int _guardOpen;
        int _stagger;
        int _pounceStreak;
        int _floorFrames;
        int _perchFrames;
        int _travelFrames;
        bool _perched;
        bool _descending;
        bool _climbing;
        bool _didFloorStab;
        bool _firstBoltDone;
        bool _chargeBlocked;
        Vector3 _dropCenter;
        Vector3 _travelFrom;
        Vector3 _travelTo;
        SpiderPerchAnchor _anchor;
        string _lastMove;
        float _visualHeight = 1f;
        bool _hawkLanded;
        bool _hawkDiving;
        bool _hawkVulnerable;
        int _hawkAirFrames;
        int _hawkGroundFrames;
        int _boarOpeners;
        int _travelSpan = 1;
        bool _dropping;
        int _introFrames;
        bool _introDone;
        Vector3 _wallNormal;
        float _wallBlend;
        Collider _hurtCollider;
        CharacterController _playerBody;
        Vector3 _diveFrom;
        Vector3 _diveTo;
        bool _diveLocked;
        int _shiftFrames;
        int _extraRecovery;
        bool _landing;
        bool _boltedThisPerch;
        int _dropWait;
        bool _travelLocked;
        bool _hitCover;
        float _travelStep;
        Vector3 _travelFromLane;
        Vector3 _laneForward;
        float _laneReach;
        string _lastDive;

        /// <summary>Distance the current travelling attack covers.</summary>
        public float TravelLength { get; private set; }
        /// <summary>After its bolt the Spider waits briefly for a token to drop, then comes down harmlessly.</summary>
        public bool WantsDescent => _perched && _boltedThisPerch && (!WantsDrop() || ++_dropWait > 45);

        public void Bind(SquadRobot robot, float floorY)
        {
            _robot = robot;
            FloorY = floorY;
            IntroPending = FodderRoster.ConsumeIntro(robot.Data.kind);
            BuildBody();
            if (robot.Player != null)
            {
                Vector3 toPlayer = robot.Player.position - transform.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.LookRotation(toPlayer);
            }
            if (robot.Data.kind == RobotKind.Spider)
                EnsureAnchors();
            EnemyFloorTelegraph.Attach(robot, this);
            if (robot.Data.kind == RobotKind.Hawk)
            {
                _hawkLanded = false;
                transform.position = new Vector3(transform.position.x, FloorY + 2.6f, transform.position.z);
                SetHurtbox(false);
            }
        }

        public void Tick()
        {
            if (_robot == null || !_robot.IsAlive)
                return;
            TickCooldowns();
            if (_guardOpen > 0) _guardOpen--;
            if (_stagger > 0) _stagger--;
            // An opening attack that never becomes possible must not hold the whole squad back.
            if (IntroPending && _robot.CurrentMoveId == null && (_robot.Director == null || !_robot.Director.IntroductionHolding(_robot)) && ++_introFrames > 480)
                IntroPending = false;
            // Toggling the player's CharacterController, as teleports do, drops this setting.
            PassThroughHurtbox();
            TrackTravel();
            if (_extraRecovery > 0)
            {
                _robot.AddRecoveryFrames(_extraRecovery);
                _extraRecovery = 0;
            }
            TickSpiderTravel();
            Pose();
            UpdateMarker();
            if (_robot.Data.kind == RobotKind.Spider)
            {
                TickSpiderIdle();
                AlignToWall();
            }
            if (_robot.Data.kind == RobotKind.Hawk)
                TickHawkState();
        }

        public void FilterIncoming(ref float damage, ref float posture, in AttackInfo attack)
        {
            if (_robot == null || _robot.Data == null)
                return;
            bool open = _robot.State == RobotState.Recovery || _robot.State == RobotState.Broken || _stagger > 0 || _guardOpen > 0;
            bool frontal = Frontal(attack, 100f);
            var category = attack.Category;

            if (_robot.Data.kind == RobotKind.Bear && frontal && !open)
            {
                bool full = category == AttackCategory.Heavy || category == AttackCategory.Plunge || category == AttackCategory.Signature;
                if (!full)
                {
                    damage *= 0.5f;
                    posture *= 0.5f;
                }
            }

            if (_robot.Data.kind == RobotKind.Hawk && !HawkHittable())
            {
                damage = 0f;
                posture = 0f;
                return;
            }

            if (_robot.Data.kind == RobotKind.Knight && frontal && ShieldRaised())
            {
                if (category == AttackCategory.Heavy || category == AttackCategory.Plunge)
                {
                    _guardOpen = 90;
                }
                else if (category == AttackCategory.Signature)
                {
                    // Signature moves deal full damage and leave the guard closed.
                }
                else
                {
                    damage = 0f;
                    posture *= 0.25f;
                }
            }
        }

        public bool BlocksFlinch()
        {
            if (_robot == null || _robot.Data == null || _robot.Data.kind != RobotKind.Bear)
                return false;
            return _robot.State == RobotState.Telegraph || _robot.State == RobotState.Attack;
        }

        public EnemyMoveData ChooseMove(float distance)
        {
            if (_robot == null || _robot.Data == null || _robot.Data.moves == null)
                return null;
            if (_stagger > 0 || _climbing || _descending || _dropping || _shiftFrames > 0)
                return null;
            // Slow turners finish facing the player before they commit to an attack.
            if (!_perched && _robot.Player != null && distance > 0.5f)
            {
                Vector3 toPlayer = _robot.Player.position - transform.position;
                toPlayer.y = 0f;
                if (Vector3.Angle(transform.forward, toPlayer) > 45f)
                    return null;
            }

            var kind = _robot.Data.kind;
            if (IntroPending && !_robot.HasOpened)
            {
                if (kind == RobotKind.Bear)
                    return distance <= 3f ? Find("bear_paw") : null;
                if (kind == RobotKind.Knight)
                    return distance <= 2.4f ? Find("knight_cuts") : null;
            }
            if (kind == RobotKind.Spider)
                return ChooseSpider(distance);
            if (kind == RobotKind.Dog)
                return ChooseDog(distance);
            if (kind == RobotKind.Bear)
                return ChooseBear(distance);
            if (kind == RobotKind.Boar)
                return ChooseBoar(distance);
            if (kind == RobotKind.Hawk)
                return ChooseHawk(distance);
            return ChooseKnight(distance);
        }

        public void TickNeutral(float distance)
        {
            if (_robot == null || _robot.Player == null)
                return;
            if (_climbing || _descending || _stagger > 0 || _shiftFrames > 0)
                return;

            if (_robot.Data.kind == RobotKind.Spider && _perched)
                return;
            if (_robot.Data.kind == RobotKind.Hawk && !_hawkLanded)
            {
                TickHawkFlight();
                return;
            }

            var kind = _robot.Data.kind;
            Vector3 hero = OnFloor(_robot.Player.position);
            Vector3 goal = hero;
            if (kind == RobotKind.Dog)
            {
                goal = FlankPoint();
            }
            else if (kind == RobotKind.Boar)
            {
                // Hold charging distance. A Boar caught close after its introduction fights there once, then backs off.
                if (IntroPending || distance > 2.5f || _lastMove == "boar_toss" || _lastMove == "boar_stamp")
                {
                    Vector3 away = OnFloor(transform.position) - hero;
                    if (away.sqrMagnitude < 0.01f)
                        away = -transform.forward;
                    goal = hero + away.normalized * Mathf.Clamp(distance, 3.6f, 4.5f);
                }
                else
                {
                    goal = hero + (OnFloor(transform.position) - hero).normalized * Mathf.Min(distance, 1.8f);
                }
            }
            else if (distance <= _robot.Data.preferredMinDistance)
            {
                goal = transform.position;
            }

            Vector3 to = goal - transform.position;
            to.y = 0f;
            float speed = to.magnitude > 0.4f && (distance > _robot.Data.preferredMaxDistance || kind == RobotKind.Dog)
                ? _robot.Data.approachSpeed
                : _robot.Data.circleSpeed;
            if (to.sqrMagnitude > 0.01f)
                Sweep(to.normalized, Mathf.Min(to.magnitude, speed * CombatClock.StepSeconds));
            Face(hero);
        }

        /// <summary>Moves that share the single travelling-attack slot.</summary>
        public static bool IsTravelling(string moveId)
        {
            return moveId == "boar_pass" || moveId == "hawk_talon" || moveId == "hawk_stoop"
                || moveId == "dog_pounce" || moveId == "dog_low_rush" || moveId == "bear_charge";
        }

        bool TravelFree()
        {
            return _robot.Director == null || !_robot.Director.TravelAttackActive;
        }

        /// <summary>How far a travelling attack runs when the player stands this far ahead.</summary>
        public static float PlanTravel(string moveId, string hitId, float ahead)
        {
            switch (hitId)
            {
                case "dog_pounce": return Mathf.Clamp(ahead - 0.8f, 0f, 5f);
                case "boar_pass_1": return Mathf.Clamp(ahead + 2f, 0f, 8f);
                case "boar_pass_2": return Mathf.Clamp(ahead, 0f, 6f);
                default: return SquadRobot.FodderTravelDistance(moveId);
            }
        }

        /// <summary>How far in front of its centre a travelling attacker makes contact.</summary>
        static float ContactReach(string hitId)
        {
            switch (hitId)
            {
                case "dog_pounce": return 1.2f;
                case "dog_low_rush": return 0.9f;
                case "boar_pass_2": return 1.2f;
                case "knight_thrust": return 1.4f;
                default: return 1.3f;
            }
        }

        /// <summary>Length of the floor lane for the current attack.</summary>
        public float LaneLength(float fallback)
        {
            string move = _robot.CurrentMoveId;
            if (move == "hawk_talon")
                return _diveLocked ? Mathf.Min(fallback, _laneReach + 0.6f) : Mathf.Min(fallback, Ahead() + 0.6f);
            if (SquadRobot.FodderTravelDistance(move) <= 0f || _robot.Data.kind == RobotKind.Hawk)
                return fallback;
            return Mathf.Min(Mathf.Max(fallback, TravelLength), TravelLength + ContactReach(_robot.CurrentHitId));
        }

        float Ahead()
        {
            if (_robot.Player == null)
                return 0f;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            return Mathf.Max(0f, Vector3.Dot(OnFloor(_robot.Player.position) - OnFloor(transform.position), forward.normalized));
        }

        void TrackTravel()
        {
            if (_travelLocked || _robot.CurrentMoveId == null)
                return;
            TravelLength = PlanTravel(_robot.CurrentMoveId, _robot.CurrentHitId, Ahead());
            if (_robot.State != RobotState.Telegraph || _robot.FramesLeft <= _robot.LockFrames)
                _travelLocked = true;
        }

        public void SweepAttack(Vector3 direction, float distance)
        {
            _travelStep = distance;
            // Hawk dives are flown in TickHawkState.
            if (_robot != null && _robot.Data.kind == RobotKind.Hawk)
            {
                if (_hawkDiving && _robot.CurrentMoveId == "hawk_stoop")
                    TickHawkDive("hawk_stoop");
                return;
            }
            if (_chargeBlocked)
                return;
            _chargeBlocked = !Sweep(direction, distance);
        }

        public bool ChargeWasBlocked => _chargeBlocked;

        /// <summary>Reacts to a charge that ran into something, after this step's hit check.</summary>
        public void AfterAttackStep()
        {
            if (!_chargeBlocked)
                return;
            var hit = _robot.ActiveHit;
            if (hit == null)
                return;
            if (_robot.CurrentMoveId == "bear_charge")
                _robot.EndMoveEarly(hit.recoveryFrames + 30);
            else if (_robot.CurrentMoveId == "boar_pass" && _hitCover)
                _robot.EndMoveEarly(90);
        }

        public bool TryHit(EnemyHitData hit)
        {
            if (_robot == null || _robot.Player == null || hit == null)
                return false;

            Vector3 player = _robot.Player.position;
            float feet = player.y - FeetOffset(_robot.Player) - FloorY;
            if (feet > hit.heightMax + 0.15f)
                return false;

            if (hit.id == "spider_drop" || hit.id == "hawk_stoop")
            {
                Vector3 flat = player - _dropCenter;
                flat.y = 0f;
                return flat.magnitude <= hit.range;
            }

            Vector3 to = player - transform.position;
            Vector3 flatTo = to;
            flatTo.y = 0f;
            float dist = flatTo.magnitude;
            Vector3 forward = _robot.LockedForward;

            if (hit.id == "hawk_talon" && _diveLocked)
            {
                // Contact happens as the Hawk reaches the hero along the locked lane.
                Vector3 rel = OnFloor(player) - _travelFromLane;
                float along = Vector3.Dot(rel, _laneForward);
                float across = Mathf.Abs(Vector3.Dot(rel, Vector3.Cross(Vector3.up, _laneForward)));
                float reached = Vector3.Dot(OnFloor(transform.position) - _travelFromLane, _laneForward);
                return along >= 0f && along <= Mathf.Min(hit.range, _laneReach + 0.6f) && along <= reached + 1f && across <= hit.width * 0.5f;
            }
            if (_travelLocked && hit.shape == EnemyHitShape.Line && SquadRobot.FodderTravelDistance(_robot.CurrentMoveId) > 0f && forward.sqrMagnitude > 0.01f)
            {
                float along = Vector3.Dot(flatTo, forward);
                float across = Mathf.Abs(Vector3.Dot(flatTo, Vector3.Cross(Vector3.up, forward)));
                return along >= -_travelStep - 0.3f && along <= ContactReach(hit.id) && across <= hit.width * 0.5f;
            }
            if (hit.shape == EnemyHitShape.Line)
            {
                Vector3 local = Quaternion.Inverse(Quaternion.LookRotation(forward.sqrMagnitude > 0.01f ? forward : transform.forward)) * flatTo;
                return local.z >= 0f && local.z <= hit.range && Mathf.Abs(local.x) <= hit.width * 0.5f;
            }

            if (hit.shape == EnemyHitShape.Circle)
                return dist <= hit.range;
            return dist <= hit.range && Vector3.Angle(forward.sqrMagnitude > 0.01f ? forward : transform.forward, flatTo) <= hit.arcDegrees * 0.5f;
        }

        /// <summary>Height of the player's root above the player's feet.</summary>
        public static float FeetOffset(Transform player)
        {
            var body = player != null ? player.GetComponent<CharacterController>() : null;
            return body != null ? body.height * 0.5f - body.center.y : 0f;
        }

        /// <summary>Fixed floor point a Spider drop or Hawk stoop will land on.</summary>
        public bool TryGetImpactPoint(out Vector3 point)
        {
            point = _dropCenter;
            string move = _robot != null ? _robot.CurrentMoveId : null;
            return move == "spider_drop" || move == "hawk_stoop";
        }

        public void OnTelegraph(EnemyHitData hit)
        {
            _travelLocked = false;
            _chargeBlocked = false;
            _travelStep = 0f;
            TrackTravel();
            if (hit != null && (hit.id == "hawk_talon" || hit.id == "hawk_stoop"))
            {
                _hawkDiving = true;
                _hawkVulnerable = false;
                _diveLocked = false;
                _diveFrom = transform.position;
                _lastDive = hit.id;
                if (hit.id == "hawk_stoop" && _robot.Player != null)
                    _dropCenter = OnFloor(_robot.Player.position);
            }
            if (hit != null && hit.id == "spider_drop" && _robot.Player != null)
            {
                _dropCenter = OnFloor(_robot.Player.position);
                _dropping = true;
            }
        }

        Vector3 OnFloor(Vector3 point)
        {
            return new Vector3(point.x, FloorY, point.z);
        }

        public void FireBolt(EnemyHitData hit)
        {
            if (_robot == null || _robot.Player == null || hit == null)
                return;
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "FilamentBolt";
            Vector3 origin = transform.position + Vector3.up * (_perched ? 0.2f : 0.7f) + transform.forward * 0.4f;
            if (_perched && _wallNormal != Vector3.zero)
                origin = transform.position + _wallNormal * 0.6f;
            shot.transform.position = origin;
            shot.transform.localScale = Vector3.one * 0.3f;
            var renderer = shot.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = EnemyProps.WhiteGlow();
            var collider = shot.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;
            var projectile = shot.AddComponent<GunnerProjectile>();
            Vector3 dir = (_robot.Player.position + Vector3.up * (1.3f - FeetOffset(_robot.Player))) - origin;
            projectile.Launch(_robot, dir, hit.projectileSpeed, hit.projectileLifetime, hit.damage, hit.postureDamage, true, 16f);
            _robot.RegisterShot(projectile);
            _firstBoltDone = true;
            _boltedThisPerch = true;
        }

        public void OnInterrupted(string moveId)
        {
            var move = Find(moveId);
            if (move != null)
                _cooldowns[moveId] = move.cooldownFrames;
            _travelLocked = false;
            _chargeBlocked = false;
        }

        public void OnMoveFinished(string moveId)
        {
            if (!string.IsNullOrEmpty(moveId))
            {
                var move = Find(moveId);
                if (move != null)
                    _cooldowns[moveId] = move.cooldownFrames;
            }
            if (moveId == "dog_pounce")
                _pounceStreak++;
            else if (_robot != null && _robot.Data.kind == RobotKind.Dog)
                _pounceStreak = 0;
            _lastMove = moveId;
            if (moveId == "boar_pass")
                _boarOpeners++;
            if (IntroPending && !(_robot != null && _robot.Data.kind == RobotKind.Boar && _boarOpeners < 2))
            {
                IntroPending = false;
                _introDone = true;
            }
            if (moveId == "spider_stab")
                _didFloorStab = true;
            if ((moveId == "hawk_talon" || moveId == "hawk_stoop") && !_hawkLanded)
                LandHawk();
            if (moveId == "hawk_talon" || moveId == "hawk_stoop")
            {
                _hawkVulnerable = false;
                _hawkGroundFrames = 0;
            }
            _chargeBlocked = false;
            _travelLocked = false;
        }

        public void OnParried(ParryResult result)
        {
            if (_robot == null || _robot.Data == null)
                return;
            string moveId = _robot.CurrentMoveId;
            if (_robot.Data.kind == RobotKind.Boar && (moveId == "boar_pass"))
                Stagger(result == ParryResult.Perfect ? 60 : 36);
            if (_robot.Data.kind == RobotKind.Hawk && moveId == "hawk_talon")
            {
                // The player parries as the Hawk arrives: finish the dive beside the hero.
                if (!_hawkLanded && _diveLocked && _robot.State != RobotState.Broken)
                    transform.position = _diveTo;
                LandHawk();
                // Parrying cuts recovery to 24f. The Hawk keeps its full 90f, or 120f after a perfect parry.
                _extraRecovery = result == ParryResult.Perfect ? 96 : 66;
            }
            if (_robot.Data.kind == RobotKind.Bear && moveId == "bear_slam")
                Stagger(result == ParryResult.Perfect ? 60 : 36);
            if (_robot.Data.kind == RobotKind.Knight && (moveId == "knight_cuts" || moveId == "knight_bash"))
            {
                bool last = moveId == "knight_bash" || _robot.CurrentHitId == "knight_cut_2";
                if (last)
                    _guardOpen = 72;
            }
        }

        /// <summary>A stagger replaces the 24f recoil that follows a parry.</summary>
        void Stagger(int frames)
        {
            _stagger = frames;
            _extraRecovery = frames - 24;
        }

        public void OnBroken()
        {
            _dropping = false;
            _extraRecovery = 0;
            if (_perched || _climbing || _descending)
                DropToFloor();
            if (_marker != null)
                _marker.gameObject.SetActive(false);
        }

        public void OnShutdown()
        {
            if (_wallBlend > 0f && _visual != null)
            {
                _wallBlend = 0f;
                _visual.localPosition = Vector3.zero;
                _visual.localRotation = Quaternion.identity;
            }
            if (_marker != null)
                _marker.gameObject.SetActive(false);
        }

        public Vector3 ProjectileOrigin()
        {
            if (_perched && _wallNormal != Vector3.zero)
                return transform.position + _wallNormal * 0.6f;
            return transform.position + Vector3.up * (_perched ? 0.15f : 0.65f);
        }

        void TickSpiderIdle()
        {
            if (_robot.State == RobotState.Broken || _robot.State == RobotState.Shutdown)
                return;
            if (_dropping)
            {
                if (_robot.CurrentMoveId != "spider_drop")
                {
                    _dropping = false;
                    if (_perched)
                        BeginDescent(false);
                    return;
                }
                // Descend during the final 18f of the warning.
                if (_perched && (_robot.State != RobotState.Telegraph || _robot.FramesLeft <= DiveFrames))
                {
                    _perched = false;
                    _descending = true;
                    Travel(Mathf.Max(1, _robot.State == RobotState.Telegraph ? _robot.FramesLeft : 1), _dropCenter);
                    SetMovementBlocking(false);
                }
                return;
            }
            if (_climbing || _descending)
                return;
            if (_perched)
            {
                _perchFrames++;
                if (_robot.Director != null && _robot.Director.LivingCount() <= 1)
                    BeginDescent(false);
                else if (_perchFrames >= 300 && _robot.State != RobotState.Telegraph && _robot.State != RobotState.Attack)
                    BeginDescent(false);
                return;
            }

            if (_robot.State == RobotState.Chase || _robot.State == RobotState.WaitingForToken)
            {
                _floorFrames++;
                bool last = _robot.Director != null && _robot.Director.LivingCount() <= 1;
                if (!last && _anchor != null && _floorFrames >= 120 && (_didFloorStab || _floorFrames >= 240))
                    BeginClimb();
            }
        }

        void TickSpiderTravel()
        {
            if (!_climbing && !_descending)
                return;
            _travelFrames--;
            float t = 1f - Mathf.Clamp01(_travelFrames / (float)Mathf.Max(1, _travelSpan));
            transform.position = Vector3.Lerp(_travelFrom, _travelTo, t);
            if (_travelFrames > 0)
                return;
            transform.position = _travelTo;
            _climbing = false;
            _descending = false;
            _dropping = false;
            _perched = _travelTo.y > FloorY + 0.4f;
            if (!_perched)
            {
                _floorFrames = 0;
                _didFloorStab = false;
                SetMovementBlocking(true);
            }
        }

        void Travel(int frames, Vector3 to)
        {
            _travelFrames = _travelSpan = frames;
            _travelFrom = transform.position;
            _travelTo = to;
        }

        void BeginClimb()
        {
            if (_anchor == null)
                return;
            _climbing = true;
            _perched = false;
            _introDone = false;
            _boltedThisPerch = false;
            _dropWait = 0;
            Travel(45, _anchor.transform.position);
            _perchFrames = 0;
            SetMovementBlocking(false);
        }

        void BeginDescent(bool drop)
        {
            _descending = true;
            _perched = false;
            Travel(drop ? 18 : 36, SafeLanding());
            SetMovementBlocking(false);
        }

        void DropToFloor()
        {
            _climbing = false;
            _descending = false;
            _perched = false;
            Vector3 land = SafeLanding();
            transform.position = land;
            SetMovementBlocking(true);
        }

        Vector3 SafeLanding()
        {
            Vector3 land = OnFloor(_anchor != null ? _anchor.floorLanding : transform.position);
            if (_robot.Player == null)
                return land;
            // Land 2.5 to 4 m from the player, on the side facing the perch.
            Vector3 hero = OnFloor(_robot.Player.position);
            Vector3 away = land - hero;
            if (away.magnitude >= 2.5f && away.magnitude <= 4f)
                return land;
            Vector3 dir = away.sqrMagnitude > 0.01f ? away.normalized : _wallNormal != Vector3.zero ? _wallNormal : Vector3.right;
            float reach = Mathf.Clamp(away.magnitude, 2.5f, 4f);
            foreach (float turn in new[] { 0f, 60f, -60f, 120f, -120f, 180f })
            {
                Vector3 spot = hero + Quaternion.Euler(0f, turn, 0f) * dir * reach;
                if (ClearPath(land, spot) && ClearPath(hero, spot + (spot - hero).normalized * 0.6f)
                    && Physics.Raycast(spot + Vector3.up * 1.2f, Vector3.down, 2.4f, ~0, QueryTriggerInteraction.Ignore))
                    return spot;
            }
            return land;
        }

        void EnsureAnchors()
        {
            // With no authored anchor the Spider fights on the floor.
            _anchor = FindAnchor();
            if (_anchor != null)
            {
                FloorY = _anchor.floorY;
                transform.position = _anchor.transform.position;
                _wallNormal = _anchor.WallNormal();
                _wallBlend = 1f;
                _perched = true;
                SetMovementBlocking(false);
                AlignToWall();
            }
        }

        /// <summary>Turns the model so its feet rest on the wall while the root keeps facing the player.</summary>
        void AlignToWall()
        {
            if (_visual == null || _wallNormal == Vector3.zero)
                return;
            float target = _perched ? 1f : 0f;
            if (_climbing || _descending)
            {
                float t = 1f - Mathf.Clamp01(_travelFrames / (float)Mathf.Max(1, _travelSpan));
                _wallBlend = _climbing ? Mathf.Clamp01((t - 0.5f) * 2f) : 1f - Mathf.Clamp01(t * 2f);
            }
            else
            {
                _wallBlend = Mathf.MoveTowards(_wallBlend, target, 0.1f);
            }
            if (_wallBlend <= 0f)
            {
                _visual.localPosition = Vector3.zero;
                _visual.localRotation = Quaternion.identity;
                return;
            }
            Vector3 heading = Vector3.ProjectOnPlane(transform.forward, _wallNormal) + Vector3.down * 0.8f;
            Quaternion onWall = Quaternion.LookRotation(heading.normalized, _wallNormal);
            _visual.rotation = Quaternion.Slerp(transform.rotation, onWall, _wallBlend);
            // Anchors sit 0.2 m off the wall.
            _visual.position = transform.position - _wallNormal * (SpiderPerchAnchor.WallGap * _wallBlend);
        }

        SpiderPerchAnchor FindAnchor()
        {
            SpiderPerchAnchor best = null;
            float bestDist = 18f;
            foreach (var anchor in FindObjectsByType<SpiderPerchAnchor>())
            {
                if (anchor == null)
                    continue;
                if (Mathf.Abs(anchor.floorY - FloorY) > 1f || !SameArena(OnFloor(anchor.floorLanding), OnFloor(transform.position)))
                    continue;
                float dist = Vector3.Distance(anchor.transform.position, transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = anchor;
                }
            }
            return best;
        }

        /// <summary>Like ClearPath, but accepts a spawn point that touches a barrier.</summary>
        static bool SameArena(Vector3 from, Vector3 spawn)
        {
            Vector3 d = spawn - from;
            return ClearPath(from, from + d.normalized * Mathf.Max(0f, d.magnitude - 0.5f));
        }

        /// <summary>True when no wall or barrier stands between two floor points.</summary>
        static bool ClearPath(Vector3 from, Vector3 to)
        {
            Vector3 a = from + Vector3.up * 0.6f;
            Vector3 d = to + Vector3.up * 0.6f - a;
            float length = d.magnitude;
            if (length < 0.01f)
                return true;
            foreach (var hit in Physics.RaycastAll(a, d / length, length, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<SquadRobot>() == null && hit.collider.GetComponentInParent<Game.Player.PlayerVitals>() == null)
                    return false;
            }
            return true;
        }

        public bool CancelChainOnParry()
        {
            return _robot != null && _robot.CurrentHitId == "boar_pass_1";
        }

        public bool HawkHittable()
        {
            return _hawkLanded || _hawkVulnerable;
        }

        EnemyMoveData ChooseBoar(float distance)
        {
            bool canPass = Ready("boar_pass") && TravelFree();
            if (IntroPending && _boarOpeners < 2)
                return canPass && distance >= 3f && distance <= 6f ? Find("boar_pass") : null;
            if (distance <= 2.2f && Ready("boar_toss") && _lastMove != "boar_pass")
                return Find("boar_toss");
            if (FodderRoster.LowRushAllowed() && distance <= 2.5f && Ready("boar_stamp") && !_robot.LastAttackWasRed && !RedBusy() && HasDropExits())
                return Find("boar_stamp");
            // The 240f cooldown already covers the 120f wait the spec asks for between two passes.
            if (distance >= 3f && distance <= 7f && canPass)
                return Find("boar_pass");
            if (distance <= 2.2f && Ready("boar_toss"))
                return Find("boar_toss");
            return null;
        }

        EnemyMoveData ChooseHawk(float distance)
        {
            if (_hawkLanded)
            {
                if (distance <= 2f && Ready("hawk_wing"))
                    return Find("hawk_wing");
                return null;
            }
            if (!TravelFree() || !HawkPathSafe())
                return null;
            if (_lastDive == null && Ready("hawk_talon") && distance >= 3f && distance <= 7f)
                return Find("hawk_talon");
            if (IntroPending)
                return null;
            if (_lastDive != "hawk_stoop" && Ready("hawk_stoop") && distance <= 8f && !RedBusy() && HasDropExits())
                return Find("hawk_stoop");
            if (Ready("hawk_talon") && distance >= 3f && distance <= 7f)
                return Find("hawk_talon");
            return null;
        }

        void TickHawkState()
        {
            if (_robot.State == RobotState.Broken || _robot.State == RobotState.Shutdown)
            {
                if (!_hawkLanded)
                    LandHawk();
                return;
            }

            bool last = _robot.Director != null && _robot.Director.LivingCount() <= 1;
            string move = _robot.CurrentMoveId;
            if (_hawkDiving && move != "hawk_talon" && move != "hawk_stoop")
            {
                // Interrupted dive.
                _hawkDiving = false;
                _hawkVulnerable = false;
                if (transform.position.y < FloorY + HawkCruise - 0.2f)
                    BeginLanding(OnFloor(transform.position));
            }

            if (_shiftFrames > 0)
            {
                _shiftFrames--;
                float t = 1f - _shiftFrames / (float)FlightShiftFrames;
                transform.position = Vector3.Lerp(_diveFrom, _diveTo, Mathf.SmoothStep(0f, 1f, t));
                if (_shiftFrames == 0 && _landing)
                    LandHawk();
                SetHurtbox(HawkHittable());
                return;
            }

            if (_hawkDiving)
            {
                TickHawkDive(move);
            }
            else if (!_hawkLanded)
            {
                _hawkAirFrames++;
                if (last || (_hawkAirFrames >= 180 && _robot.State != RobotState.Telegraph && _robot.State != RobotState.Attack))
                    BeginLanding(LandingNearPlayer());
            }
            else
            {
                _hawkGroundFrames++;
                bool attacking = _robot.State == RobotState.Telegraph || _robot.State == RobotState.Attack || _robot.State == RobotState.Recovery;
                if (!last && !attacking && _hawkGroundFrames >= 120)
                    TakeOffHawk();
            }

            SetHurtbox(HawkHittable());
            if (_hawkLanded)
                transform.position = new Vector3(transform.position.x, FloorY, transform.position.z);
        }

        void TickHawkDive(string move)
        {
            bool stoop = move == "hawk_stoop";
            float hover = FloorY + (stoop ? HawkStoopHeight : HawkCruise);
            if (_robot.State == RobotState.Telegraph && _robot.FramesLeft > DiveFrames)
            {
                Vector3 p = transform.position;
                p.y = Mathf.MoveTowards(p.y, hover, 2f * CombatClock.StepSeconds);
                transform.position = p;
                return;
            }

            if (!_diveLocked)
            {
                _diveLocked = true;
                _diveFrom = transform.position;
                _travelFromLane = OnFloor(transform.position);
                _laneForward = transform.forward;
                _laneForward.y = 0f;
                _laneForward.Normalize();
                _laneReach = Mathf.Min(7f, Ahead());
                _diveTo = stoop ? _dropCenter : TalonEnd();
                _hawkVulnerable = true;
            }

            float u = _robot.State == RobotState.Telegraph ? 1f - _robot.FramesLeft / (float)DiveFrames : 1f;
            if (stoop)
            {
                // Arrive on the marked circle as the warning ends.
                transform.position = Vector3.Lerp(_diveFrom, _diveTo, u * u);
                if (_robot.State != RobotState.Telegraph || _robot.FramesLeft <= 1)
                {
                    transform.position = _diveTo;
                    LandHawk();
                }
                return;
            }

            // Talon dive: come down toward the hero, then cover the rest during the active frames.
            const float split = 0.75f;
            float along = _robot.State == RobotState.Telegraph ? split * u
                : _robot.State == RobotState.Attack ? Mathf.Lerp(split, 1f, Mathf.Clamp01(_robot.PhaseProgress + 1f / 12f)) : 1f;
            Vector3 next = Vector3.Lerp(_diveFrom, _diveTo, along);
            next.y = Mathf.Lerp(_diveFrom.y, FloorY + 0.5f, u);
            if (_robot.State != RobotState.Telegraph)
                next.y = Mathf.Lerp(FloorY + 0.5f, FloorY, (along - split) / (1f - split));
            transform.position = next;
            if (_robot.State == RobotState.Recovery)
                LandHawk();
        }

        /// <summary>End of a talon dive: beside the hero, on the side away from the camera.</summary>
        Vector3 TalonEnd()
        {
            Vector3 from = OnFloor(transform.position);
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();
            float reach = Mathf.Clamp(Vector3.Dot(OnFloor(_robot.Player.position) - from, forward), 0f, 7f);
            Vector3 contact = from + forward * reach;
            Vector3 side = Vector3.Cross(Vector3.up, forward);
            if (Camera.main != null && Vector3.Dot(side, Camera.main.transform.forward) < 0f)
                side = -side;
            foreach (var candidate in new[] { contact + side * 1.2f, contact - side * 1.2f, contact - forward * 1f })
            {
                if (DeckPointSafe(candidate) && ClearPath(from, candidate))
                    return candidate;
            }
            return ClearPath(from, contact) ? contact : from;
        }

        Vector3 LandingNearPlayer()
        {
            Vector3 here = OnFloor(transform.position);
            if (_robot.Player == null)
                return here;
            Vector3 hero = OnFloor(_robot.Player.position);
            Vector3 away = here - hero;
            if (away.sqrMagnitude < 0.01f)
                away = _robot.Player.forward;
            away.y = 0f;
            Vector3 spot = hero + away.normalized * 2f;
            return DeckPointSafe(spot) && ClearPath(here, spot) ? spot : here;
        }

        void BeginLanding(Vector3 spot)
        {
            _landing = true;
            _shiftFrames = FlightShiftFrames;
            _diveFrom = transform.position;
            _diveTo = spot;
        }

        void TickHawkFlight()
        {
            if (_robot.Player == null)
                return;
            Vector3 goal = _robot.Player.position;
            Vector3 away = transform.position - goal;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
                away = -_robot.Player.forward;
            Vector3 hold = goal + away.normalized * 5f;
            hold.y = FloorY + HawkCruise;
            Vector3 next = Vector3.MoveTowards(transform.position, hold, 4.5f * CombatClock.StepSeconds);
            if (DeckPointSafe(next) && ClearPath(OnFloor(transform.position), OnFloor(next)))
                transform.position = next;
            Face(goal);
        }

        void LandHawk()
        {
            _hawkLanded = true;
            _hawkDiving = false;
            _hawkVulnerable = true;
            _hawkAirFrames = 0;
            _hawkGroundFrames = 0;
            _shiftFrames = 0;
            _landing = false;
            Vector3 land = transform.position;
            land.y = FloorY;
            if (!DeckPointSafe(land) && _robot.Player != null)
            {
                land = _robot.Player.position;
                land.y = FloorY;
            }
            transform.position = land;
            SetHurtbox(true);
        }

        void TakeOffHawk()
        {
            _hawkLanded = false;
            _hawkVulnerable = false;
            _hawkGroundFrames = 0;
            _landing = false;
            _shiftFrames = FlightShiftFrames;
            _diveFrom = transform.position;
            _diveTo = new Vector3(_diveFrom.x, FloorY + HawkCruise, _diveFrom.z);
            SetHurtbox(false);
        }

        bool HawkPathSafe()
        {
            if (_robot.Player == null)
                return false;
            var motor = _robot.Player.GetComponent<Game.Player.ThirdPersonPlayerController>();
            if (motor != null && (!motor.IsGrounded || Game.Player.PlayerResources.InJumpQuest))
                return false;
            if (!DeckPointSafe(_robot.Player.position) || !DeckPointSafe(transform.position))
                return false;
            Vector3 mid = (_robot.Player.position + transform.position) * 0.5f;
            return DeckPointSafe(mid);
        }

        bool DeckPointSafe(Vector3 point)
        {
            Vector3 origin = new Vector3(point.x, FloorY + 1.2f, point.z);
            if (!Physics.Raycast(origin, Vector3.down, 2.4f, ~0, QueryTriggerInteraction.Ignore))
                return false;
            Vector3[] dirs = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
            foreach (var dir in dirs)
            {
                Vector3 probe = origin + dir * 1.5f;
                if (!Physics.Raycast(probe, Vector3.down, 2.4f, ~0, QueryTriggerInteraction.Ignore))
                    return false;
            }
            return true;
        }

        void SetHurtbox(bool enabled)
        {
            if (_hurtCollider == null || _hurtCollider.enabled == enabled)
                return;
            _hurtCollider.enabled = enabled;
            PassThroughHurtbox();
        }

        EnemyMoveData ChooseSpider(float distance)
        {
            if (_perched)
            {
                if (!_boltedThisPerch && Ready("spider_bolt") && distance >= 3f && distance <= 12f && HasLineOfSight())
                    return Find("spider_bolt");
                return null;
            }

            if (_firstBoltDone && !_didFloorStab && Ready("spider_stab") && distance <= 2.2f)
                return Find("spider_stab");
            if (Ready("spider_stab") && distance <= 2.2f)
                return Find("spider_stab");
            return null;
        }

        public bool WantsDrop()
        {
            if (_robot == null || _robot.Data.kind != RobotKind.Spider || !_perched || !_boltedThisPerch || _dropping)
                return false;
            // The first bolt of the introduction is followed by a harmless descent.
            if (IntroPending || _introDone || _robot.LastAttackWasRed || _robot.Player == null)
                return false;
            Vector3 target = OnFloor(_robot.Player.position);
            var drop = Find("spider_drop");
            if (drop == null || Vector3.Distance(target, OnFloor(transform.position)) > drop.maxRange)
                return false;
            if (!ClearPath(OnFloor(_anchor != null ? _anchor.floorLanding : transform.position), target))
                return false;
            if (_robot.Director != null && _robot.Director.LivingCount() <= 1)
                return false;
            if (!Ready("spider_drop"))
                return false;
            if (_robot.Director != null && _robot.Director.RedAttackActive)
                return false;
            return HasDropExits();
        }

        public void StartHarmlessDescent()
        {
            if (_perched && !_descending && !_climbing && !_dropping)
                BeginDescent(false);
        }

        EnemyMoveData ChooseDog(float distance)
        {
            if (distance <= 1.8f && Ready("dog_snap"))
                return Find("dog_snap");
            if (IntroPending || !TravelFree())
                return null;
            if (_robot.HasOpened && DogRushReady() && distance >= 2f && distance <= 6f)
                return Find("dog_low_rush");
            if (distance >= 2.5f && distance <= 5f && Ready("dog_pounce") && _pounceStreak < 2)
                return Find("dog_pounce");
            return null;
        }

        bool DogRushReady()
        {
            return FodderRoster.LowRushAllowed() && Ready("dog_low_rush") && !_robot.LastAttackWasRed && !RedBusy();
        }

        EnemyMoveData ChooseBear(float distance)
        {
            if (!_robot.HasOpened && Ready("bear_paw") && distance <= 3f)
                return Find("bear_paw");
            if (distance >= 3.5f && distance <= 8f && Ready("bear_charge") && _lastMove != "bear_charge" && !_robot.LastAttackWasRed && !RedBusy() && TravelFree())
                return Find("bear_charge");
            if (distance <= 3f && Ready("bear_paw") && _lastMove != "bear_paw")
                return Find("bear_paw");
            if (distance <= 3.2f && Ready("bear_slam"))
                return Find("bear_slam");
            if (distance <= 3f && Ready("bear_paw"))
                return Find("bear_paw");
            return null;
        }

        EnemyMoveData ChooseKnight(float distance)
        {
            if (!_robot.HasOpened && Ready("knight_cuts") && distance <= 2.4f)
                return Find("knight_cuts");
            if (distance >= 3f && distance <= 5f && Ready("knight_thrust") && _lastMove != "knight_thrust" && !_robot.LastAttackWasRed && !RedBusy())
                return Find("knight_thrust");
            if (distance <= 2.4f && Ready("knight_cuts") && _lastMove != "knight_cuts")
                return Find("knight_cuts");
            if (distance <= 2f && Ready("knight_bash"))
                return Find("knight_bash");
            if (distance <= 2.4f && Ready("knight_cuts"))
                return Find("knight_cuts");
            return null;
        }

        bool Ready(string id)
        {
            return !_cooldowns.TryGetValue(id, out int left) || left <= 0;
        }

        bool RedBusy()
        {
            return _robot.Director != null && _robot.Director.RedAttackActive;
        }

        bool HasLineOfSight()
        {
            if (_robot.Player == null)
                return false;
            Vector3 from = ProjectileOrigin();
            Vector3 to = _robot.Player.position + Vector3.up * (1.3f - FeetOffset(_robot.Player));
            if (!Physics.Linecast(from, to, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
                return true;
            return hit.collider.GetComponentInParent<Game.Player.PlayerVitals>() != null;
        }

        bool HasDropExits()
        {
            if (_robot.Player == null)
                return false;
            Vector3 center = _robot.Player.position;
            int exits = 0;
            Vector3[] dirs = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
            foreach (var dir in dirs)
            {
                Vector3 probe = center + dir * 2.6f;
                if (Physics.Raycast(probe + Vector3.up * 1.2f, Vector3.down, 2.5f, ~0, QueryTriggerInteraction.Ignore))
                    exits++;
            }
            return exits >= 2;
        }

        bool ShieldRaised()
        {
            if (_guardOpen > 0)
                return false;
            return _robot.State != RobotState.Attack && _robot.State != RobotState.Recovery;
        }

        bool Frontal(in AttackInfo attack, float arc)
        {
            Vector3 from = attack.Attacker != null ? attack.Attacker.transform.position : attack.HitPoint;
            Vector3 to = from - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.001f)
                return true;
            return Vector3.Angle(transform.forward, to) <= arc * 0.5f;
        }

        Vector3 FlankPoint()
        {
            Vector3 hero = _robot.Player.position;
            Vector3 cam = Camera.main != null ? Camera.main.transform.forward : _robot.Player.forward;
            cam.y = 0f;
            if (cam.sqrMagnitude < 0.01f)
                cam = Vector3.forward;
            cam.Normalize();
            // Close in for a bite; back off to pouncing distance while the bite recovers.
            bool backOff = !IntroPending && _robot.HasOpened && !Ready("dog_snap")
                && ((Ready("dog_pounce") && _pounceStreak < 2) || DogRushReady());
            float radius = backOff ? 3.5f : 1.5f;
            Vector3 left = hero + Quaternion.Euler(0f, -68f, 0f) * cam * radius;
            Vector3 right = hero + Quaternion.Euler(0f, 68f, 0f) * cam * radius;
            Vector3 pick = Vector3.Distance(transform.position, left) <= Vector3.Distance(transform.position, right) ? left : right;
            pick.y = FloorY;
            return pick;
        }

        bool Sweep(Vector3 direction, float distance)
        {
            _hitCover = false;
            if (direction.sqrMagnitude < 0.0001f || distance <= 0f)
                return true;
            Vector3 origin = transform.position + Vector3.up * 0.4f;
            if (Physics.SphereCast(origin, 0.3f, direction, out RaycastHit hit, distance + 0.2f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<SquadRobot>() == null && hit.collider.GetComponentInParent<Game.Player.PlayerVitals>() == null)
                {
                    _hitCover = true;
                    return false;
                }
            }

            Vector3 next = transform.position + direction * distance;
            if (!Physics.Raycast(next + Vector3.up * 1.2f, Vector3.down, out RaycastHit ground, 2.4f, ~0, QueryTriggerInteraction.Ignore))
                return false;
            if (ground.distance > 2.2f)
                return false;
            next.y = _perched ? transform.position.y : FloorY;
            transform.position = next;
            return true;
        }

        void Face(Vector3 goal)
        {
            Vector3 to = goal - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.001f)
                return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), _robot.Data.turnSpeed * CombatClock.StepSeconds);
        }

        void TickCooldowns()
        {
            if (_cooldowns.Count == 0)
                return;
            var keys = new List<string>(_cooldowns.Keys);
            foreach (var key in keys)
            {
                if (_cooldowns[key] > 0)
                    _cooldowns[key]--;
            }
        }

        void Pose()
        {
            if (_visual == null || _robot == null || _rigged)
                return;
            float lean = 0f;
            if (_robot.State == RobotState.Telegraph) lean = -12f;
            else if (_robot.State == RobotState.Attack) lean = 16f;
            else if (_robot.State == RobotState.Broken || _robot.State == RobotState.Shutdown) lean = 28f;
            float bob = _robot.State == RobotState.Chase ? Mathf.Sin(Time.time * 8f) * 0.04f : 0f;
            _visual.localRotation = Quaternion.Euler(lean, 0f, 0f);
            _visual.localPosition = new Vector3(0f, bob, 0f);
        }

        void UpdateMarker()
        {
            if (_marker == null || _markerRenderer == null)
                return;
            var telegraph = _robot.CurrentTelegraph;
            bool show = telegraph != TelegraphKind.None && _robot.IsAlive && _robot.State != RobotState.Broken;
            _marker.gameObject.SetActive(show);
            if (!show)
                return;
            bool red = telegraph == TelegraphKind.RedUnparryable;
            _markerMesh.sharedMesh = red ? EnemyProps.Triangle : EnemyProps.Diamond;
            _markerRenderer.sharedMaterial = red ? EnemyProps.RedGlow() : EnemyProps.WhiteGlow();
            _marker.position = transform.position + Vector3.up * (_visualHeight + 0.45f);
            _marker.rotation = Quaternion.Euler(0f, Time.time * 180f, 0f);
        }

        void BuildBody()
        {
            var kind = _robot.Data.kind;
            _visualHeight = kind switch
            {
                RobotKind.Dog => 0.8f,
                RobotKind.Bear => 1.6f,
                RobotKind.Spider => 0.65f,
                RobotKind.Boar => 1f,
                RobotKind.Hawk => 0.7f,
                _ => 2f
            };

            var rootRenderer = GetComponent<Renderer>();
            if (rootRenderer != null)
                rootRenderer.enabled = false;
            var rootCollider = GetComponent<Collider>();
            if (rootCollider != null)
                rootCollider.enabled = false;

            BuildColliders(kind);
            _visual = LoadVisual(kind);
            LockAnchor = Child("LockAnchor", new Vector3(0f, LockHeight(kind), 0f));
            DeathblowAnchor = Child("DeathblowAnchor", new Vector3(0f, 0.15f, 0f));
            var marker = EnemyProps.Shape("TelegraphMarker", transform, EnemyProps.Diamond, EnemyProps.WhiteGlow());
            marker.transform.localScale = Vector3.one * 0.4f;
            _markerMesh = marker.GetComponent<MeshFilter>();
            _marker = marker.transform;
            _markerRenderer = marker.GetComponent<Renderer>();
            marker.SetActive(false);
        }

        void BuildColliders(RobotKind kind)
        {
            var move = Child("MovementCollider", Vector3.zero);
            var hurt = Child("Hurtbox", Vector3.zero);
            if (kind == RobotKind.Dog)
            {
                AddBox(move, new Vector3(0f, 0.38f, 0f), new Vector3(0.6f, 0.75f, 1.2f));
                AddReachableBox(hurt, 0.8f, 1.3f);
            }
            else if (kind == RobotKind.Bear)
            {
                AddBox(move, new Vector3(0f, 0.75f, 0f), new Vector3(1.3f, 1.5f, 1.8f));
                AddReachableBox(hurt, 1.4f, 1.9f);
            }
            else if (kind == RobotKind.Spider)
            {
                AddCapsule(move, 0.45f, 0.65f);
                AddReachableBox(hurt, 1.3f, 1.3f);
            }
            else if (kind == RobotKind.Boar)
            {
                AddCapsule(move, 0.45f, 1f);
                AddReachableBox(hurt, 0.9f, 1.86f);
            }
            else if (kind == RobotKind.Hawk)
            {
                AddCapsule(move, 0.35f, 0.7f);
                AddReachableBox(hurt, 0.9f, 0.9f);
                SetMovementBlocking(false);
            }
            else
            {
                AddCapsule(move, 0.4f, 2f);
                AddCapsule(hurt, 0.42f, 2f);
            }
            PassThroughHurtbox();
        }

        void AddReachableBox(Transform hurt, float width, float length)
        {
            const float bottom = 0.05f;
            _hurtCollider = hurt.gameObject.AddComponent<BoxCollider>();
            var box = (BoxCollider)_hurtCollider;
            box.center = new Vector3(0f, (bottom + ReachableHurtboxTop) * 0.5f, 0f);
            box.size = new Vector3(width, ReachableHurtboxTop - bottom, length);
        }

        /// <summary>Only the movement collider blocks the player. Unity forgets this when a collider is toggled.</summary>
        void PassThroughHurtbox()
        {
            if (_hurtCollider == null || !_hurtCollider.enabled || _robot == null || _robot.Player == null)
                return;
            if (_playerBody == null)
                _playerBody = _robot.Player.GetComponent<CharacterController>();
            var body = _playerBody;
            if (body != null && body.enabled && _hurtCollider.gameObject.activeInHierarchy && body.gameObject.activeInHierarchy)
                Physics.IgnoreCollision(_hurtCollider, body, true);
        }

        /// <summary>Restores the intended colliders after the spawn delay enables all of them.</summary>
        public void OnSpawned()
        {
            if (_robot.Data.kind == RobotKind.Hawk)
            {
                SetMovementBlocking(false);
                SetHurtbox(HawkHittable());
            }
            else if (_perched || _climbing || _descending)
            {
                SetMovementBlocking(false);
            }
            PassThroughHurtbox();
        }

        Transform LoadVisual(RobotKind kind)
        {
            var visual = Child("Visual", Vector3.zero);
            GameObject model = LoadModel(kind);
            if (model != null)
            {
                var instance = Instantiate(model, visual);
                instance.name = kind + "Model";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                foreach (var col in instance.GetComponentsInChildren<Collider>())
                    col.enabled = false;
                foreach (var animator in instance.GetComponentsInChildren<Animator>())
                {
                    animator.applyRootMotion = false;
                    animator.enabled = false;
                }
                Material material = FodderModels.LoadMaterial(kind);
                if (material != null)
                {
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>())
                        renderer.sharedMaterial = material;
                }
                if (kind == RobotKind.Hawk)
                    _visualHeight = FitSpan(instance.transform, 1.6f, _visualHeight);
                else
                    FitHeight(instance.transform, _visualHeight);
                _rigged = RobotRigDriver.Attach(instance, visual, _robot, kind, this) != null;
                return visual;
            }

            BuildPrimitive(visual, kind);
            return visual;
        }

        static GameObject LoadModel(RobotKind kind)
        {
            return FodderModels.Load(kind);
        }

        static void FitHeight(Transform model, float target)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return;
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            if (bounds.size.y < 0.05f)
                return;
            float scale = target / bounds.size.y;
            model.localScale = Vector3.one * scale;
        }

        /// <summary>Scales a model to a wingspan and returns the resulting height.</summary>
        static float FitSpan(Transform model, float span, float fallbackHeight)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return fallbackHeight;
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            float width = Mathf.Max(bounds.size.x, bounds.size.z);
            if (width < 0.05f)
                return fallbackHeight;
            float scale = span / width;
            model.localScale = Vector3.one * scale;
            return bounds.size.y * scale;
        }

        void BuildPrimitive(Transform visual, RobotKind kind)
        {
            Color body = new Color(0.227f, 0.239f, 0.259f);
            if (kind == RobotKind.Dog)
            {
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), new Vector3(0.45f, 0.35f, 1.0f), body);
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 0.42f, 0.62f), new Vector3(0.28f, 0.22f, 0.28f), body);
            }
            else if (kind == RobotKind.Bear)
            {
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 0.7f, 0f), new Vector3(1.1f, 0.9f, 1.5f), body);
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 1.2f, -0.1f), new Vector3(0.9f, 0.18f, 1.1f), new Color(0.192f, 0.357f, 0.471f));
            }
            else if (kind == RobotKind.Spider)
            {
                Prim(visual, PrimitiveType.Sphere, new Vector3(0f, 0.35f, 0f), new Vector3(0.7f, 0.4f, 0.9f), body);
            }
            else if (kind == RobotKind.Boar)
            {
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 0.5f, 0f), new Vector3(0.7f, 0.7f, 1.6f), body);
                Prim(visual, PrimitiveType.Cube, new Vector3(0f, 0.45f, 0.85f), new Vector3(0.8f, 0.35f, 0.25f), new Color(0.91f, 0.765f, 0.353f));
            }
            else if (kind == RobotKind.Hawk)
            {
                Prim(visual, PrimitiveType.Sphere, new Vector3(0f, 0.4f, 0f), new Vector3(0.45f, 0.35f, 0.7f), body);
                Prim(visual, PrimitiveType.Cube, new Vector3(0.7f, 0.45f, 0f), new Vector3(1.1f, 0.06f, 0.35f), new Color(0.145f, 0.682f, 0.961f));
                Prim(visual, PrimitiveType.Cube, new Vector3(-0.7f, 0.45f, 0f), new Vector3(1.1f, 0.06f, 0.35f), new Color(0.145f, 0.682f, 0.961f));
            }
            else
            {
                Prim(visual, PrimitiveType.Capsule, new Vector3(0f, 1f, 0f), new Vector3(0.7f, 1f, 0.7f), new Color(0.15f, 0.28f, 0.27f));
                Prim(visual, PrimitiveType.Cube, new Vector3(0.35f, 1.1f, 0.2f), new Vector3(0.08f, 1.1f, 0.08f), new Color(0.55f, 0.56f, 0.58f));
                Prim(visual, PrimitiveType.Cube, new Vector3(-0.4f, 1.0f, 0.15f), new Vector3(0.08f, 0.7f, 0.45f), new Color(0.45f, 0.46f, 0.48f));
            }
        }

        void Prim(Transform parent, PrimitiveType type, Vector3 local, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.transform.localScale = scale;
            var col = go.GetComponent<Collider>();
            if (col != null)
                RemoveCollider(col);
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;
        }

        Transform Child(string childName, Vector3 local)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = local;
            go.layer = 7;
            return go.transform;
        }

        static void RemoveCollider(Collider col)
        {
            if (Application.isPlaying)
                Destroy(col);
            else
                DestroyImmediate(col);
        }

        void AddBox(Transform parent, Vector3 local, Vector3 size)
        {
            var box = parent.gameObject.AddComponent<BoxCollider>();
            box.center = local;
            box.size = size;
        }

        void AddCapsule(Transform parent, float radius, float height)
        {
            var capsule = parent.gameObject.AddComponent<CapsuleCollider>();
            capsule.radius = radius;
            capsule.height = height;
            capsule.center = new Vector3(0f, height * 0.5f, 0f);
        }

        void SetMovementBlocking(bool blocking)
        {
            var move = transform.Find("MovementCollider");
            if (move == null)
                return;
            foreach (var col in move.GetComponents<Collider>())
                col.enabled = blocking;
        }

        float LockHeight(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => 0.55f,
                RobotKind.Bear => 1.05f,
                RobotKind.Spider => 0.45f,
                RobotKind.Boar => 0.75f,
                RobotKind.Hawk => 0.45f,
                _ => 1.4f
            };
        }

        EnemyMoveData Find(string id)
        {
            if (_robot.Data.moves == null)
                return null;
            foreach (var move in _robot.Data.moves)
            {
                if (move != null && move.id == id)
                    return move;
            }
            return null;
        }
    }
}
