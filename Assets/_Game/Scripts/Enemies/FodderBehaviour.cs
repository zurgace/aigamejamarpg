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

        SquadRobot _robot;
        Transform _visual;
        bool _rigged;
        Transform _marker;
        Renderer _markerRenderer;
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

        public void Bind(SquadRobot robot, float floorY)
        {
            _robot = robot;
            FloorY = floorY;
            IntroPending = FodderRoster.ConsumeIntro(robot.Data.kind);
            BuildBody();
            if (robot.Data.kind == RobotKind.Spider)
                EnsureAnchors();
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
            TickSpiderTravel();
            Pose();
            UpdateMarker();
            if (_robot.Data.kind == RobotKind.Spider)
                TickSpiderIdle();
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
            if (_stagger > 0 || _climbing || _descending)
                return null;

            var kind = _robot.Data.kind;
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
            if (_climbing || _descending || _stagger > 0)
                return;

            if (_robot.Data.kind == RobotKind.Spider && _perched)
                return;
            if (_robot.Data.kind == RobotKind.Hawk && !_hawkLanded)
            {
                TickHawkFlight();
                return;
            }

            Vector3 goal = _robot.Player.position;
            if (_robot.Data.kind == RobotKind.Dog)
                goal = FlankPoint();

            Vector3 to = goal - transform.position;
            to.y = 0f;
            float speed = to.magnitude > 0.4f && distance > _robot.Data.preferredMaxDistance
                ? _robot.Data.approachSpeed
                : _robot.Data.circleSpeed;
            if (to.sqrMagnitude > 0.01f)
                Sweep(to.normalized, speed * CombatClock.StepSeconds);
            Face(goal);
        }

        public void SweepAttack(Vector3 direction, float distance)
        {
            _chargeBlocked = !Sweep(direction, distance);
        }

        public bool ChargeWasBlocked => _chargeBlocked;

        public bool TryHit(EnemyHitData hit)
        {
            if (_robot == null || _robot.Player == null || hit == null)
                return false;

            Vector3 player = _robot.Player.position;
            float feet = player.y - FloorY;
            if (feet > hit.heightMax + 0.15f)
                return false;

            if (hit.id == "spider_drop")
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
            if (hit.shape == EnemyHitShape.Line)
            {
                Vector3 local = Quaternion.Inverse(Quaternion.LookRotation(forward.sqrMagnitude > 0.01f ? forward : transform.forward)) * flatTo;
                return local.z >= 0f && local.z <= hit.range && Mathf.Abs(local.x) <= hit.width * 0.5f;
            }

            if (hit.shape == EnemyHitShape.Circle)
                return dist <= hit.range;
            return dist <= hit.range && Vector3.Angle(forward.sqrMagnitude > 0.01f ? forward : transform.forward, flatTo) <= hit.arcDegrees * 0.5f;
        }

        public void OnTelegraph(EnemyHitData hit)
        {
            if (hit != null && (hit.id == "hawk_talon" || hit.id == "hawk_stoop"))
            {
                _hawkDiving = true;
                _hawkVulnerable = false;
            }
            if (hit != null && hit.id == "spider_drop" && _robot.Player != null)
                _dropCenter = _robot.Player.position;
            if (hit != null && hit.id == "spider_drop")
            {
                _perched = false;
                _descending = true;
                _travelFrames = 18;
                _travelFrom = transform.position;
                _travelTo = new Vector3(_dropCenter.x, FloorY, _dropCenter.z);
            }
        }

        public void FireBolt(EnemyHitData hit)
        {
            if (_robot == null || _robot.Player == null || hit == null)
                return;
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "FilamentBolt";
            Vector3 origin = transform.position + Vector3.up * (_perched ? 0.2f : 0.7f) + transform.forward * 0.4f;
            shot.transform.position = origin;
            shot.transform.localScale = Vector3.one * 0.3f;
            var renderer = shot.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = Color.white;
            var collider = shot.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;
            var projectile = shot.AddComponent<GunnerProjectile>();
            Vector3 dir = (_robot.Player.position + Vector3.up * 1.0f) - origin;
            projectile.Launch(_robot, dir, hit.projectileSpeed, hit.projectileLifetime, hit.damage, hit.postureDamage, true, 16f);
            _robot.RegisterShot(projectile);
            _firstBoltDone = true;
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
                IntroPending = false;
            if (moveId == "spider_stab")
                _didFloorStab = true;
            if (moveId == "hawk_talon" || moveId == "hawk_stoop")
                LandHawk();
            if (moveId == "boar_pass" || moveId == "hawk_talon" || moveId == "hawk_stoop")
                _hawkVulnerable = false;
            if (_chargeBlocked && _robot != null && _robot.Data.kind == RobotKind.Bear)
                _robot.AddRecoveryFrames(30);
            _chargeBlocked = false;
        }

        public void OnParried(ParryResult result)
        {
            if (_robot == null || _robot.Data == null)
                return;
            string moveId = _robot.CurrentMoveId;
            if (_robot.Data.kind == RobotKind.Boar && (moveId == "boar_pass"))
                _stagger = result == ParryResult.Perfect ? 60 : 36;
            if (_robot.Data.kind == RobotKind.Hawk && moveId == "hawk_talon")
            {
                LandHawk();
                if (result == ParryResult.Perfect)
                    _hawkGroundFrames = 120;
            }
            if (_robot.Data.kind == RobotKind.Bear && moveId == "bear_slam")
                _stagger = result == ParryResult.Perfect ? 60 : 36;
            if (_robot.Data.kind == RobotKind.Knight && (moveId == "knight_cuts" || moveId == "knight_bash"))
            {
                bool last = moveId == "knight_bash" || _robot.CurrentHitId == "knight_cut_2";
                if (last)
                    _guardOpen = 72;
            }
        }

        public void OnBroken()
        {
            if (_perched || _climbing)
                DropToFloor();
            if (_marker != null)
                _marker.gameObject.SetActive(false);
        }

        public void OnShutdown()
        {
            if (_marker != null)
                _marker.gameObject.SetActive(false);
        }

        public Vector3 ProjectileOrigin()
        {
            return transform.position + Vector3.up * (_perched ? 0.15f : 0.65f);
        }

        void TickSpiderIdle()
        {
            if (_robot.State == RobotState.Broken || _robot.State == RobotState.Shutdown)
                return;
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
            float span = _climbing ? 45f : (_dropCenter.sqrMagnitude > 0f && _robot.CurrentMoveId == "spider_drop" ? 18f : 36f);
            float t = 1f - Mathf.Clamp01(_travelFrames / Mathf.Max(1f, span));
            transform.position = Vector3.Lerp(_travelFrom, _travelTo, t);
            if (_travelFrames > 0)
                return;
            transform.position = _travelTo;
            _climbing = false;
            bool wasDrop = _descending && _robot.CurrentMoveId == "spider_drop";
            _descending = false;
            _perched = _travelTo.y > FloorY + 0.4f;
            if (!_perched)
            {
                _floorFrames = 0;
                _didFloorStab = false;
                SetMovementBlocking(true);
            }
            if (wasDrop)
                _dropCenter = Vector3.zero;
        }

        void BeginClimb()
        {
            if (_anchor == null)
                return;
            _climbing = true;
            _perched = false;
            _travelFrames = 45;
            _travelFrom = transform.position;
            _travelTo = _anchor.transform.position;
            _perchFrames = 0;
            SetMovementBlocking(false);
        }

        void BeginDescent(bool drop)
        {
            _descending = true;
            _perched = false;
            _travelFrames = drop ? 18 : 36;
            _travelFrom = transform.position;
            Vector3 land = SafeLanding();
            _travelTo = land;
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
            Vector3 land = _anchor != null ? _anchor.floorLanding : new Vector3(transform.position.x, FloorY, transform.position.z);
            land.y = FloorY;
            if (_robot.Player != null)
            {
                Vector3 away = land - _robot.Player.position;
                away.y = 0f;
                if (away.magnitude < 2.5f)
                    land += (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.right) * 2.5f;
                land.y = FloorY;
            }
            return land;
        }

        void EnsureAnchors()
        {
            _anchor = FindAnchor();
            if (_anchor != null)
            {
                FloorY = _anchor.floorY;
                transform.position = _anchor.transform.position;
                _perched = true;
                SetMovementBlocking(false);
                return;
            }

            Vector3 origin = new Vector3(transform.position.x, FloorY, transform.position.z);
            var a = SpiderPerchAnchor.Create(name + "_PerchA", origin + new Vector3(-4f, 2.8f, 2f), origin + new Vector3(-2f, 0f, 0f), FloorY);
            SpiderPerchAnchor.Create(name + "_PerchB", origin + new Vector3(4f, 3.2f, -2f), origin + new Vector3(2f, 0f, 1f), FloorY);
            _anchor = a;
            transform.position = a.transform.position;
            _perched = true;
            SetMovementBlocking(false);
        }

        SpiderPerchAnchor FindAnchor()
        {
            SpiderPerchAnchor best = null;
            float bestDist = 18f;
            foreach (var anchor in FindObjectsByType<SpiderPerchAnchor>())
            {
                if (anchor == null)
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
            if (IntroPending && _boarOpeners < 2 && Ready("boar_pass") && distance >= 3f && distance <= 6f)
                return Find("boar_pass");
            if (distance <= 2.2f && Ready("boar_toss") && _lastMove != "boar_pass")
                return Find("boar_toss");
            if (FodderRoster.LowRushAllowed() && distance <= 2.5f && Ready("boar_stamp") && !RedBusy() && HasDropExits())
                return Find("boar_stamp");
            if (distance >= 3f && distance <= 7f && Ready("boar_pass") && _lastMove != "boar_pass")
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
            if (!HawkPathSafe())
                return null;
            if (!_robot.HasOpened && Ready("hawk_talon") && distance >= 3f && distance <= 7f)
                return Find("hawk_talon");
            if (_lastMove != "hawk_stoop" && Ready("hawk_stoop") && distance <= 8f && !RedBusy() && HasDropExits())
                return Find("hawk_stoop");
            if (Ready("hawk_talon") && distance >= 3f && distance <= 7f)
                return Find("hawk_talon");
            return null;
        }

        void TickHawkState()
        {
            if (_robot.State == RobotState.Broken || _robot.State == RobotState.Shutdown)
            {
                LandHawk();
                return;
            }

            bool last = _robot.Director != null && _robot.Director.LivingCount() <= 1;
            if (!_hawkLanded)
            {
                _hawkAirFrames++;
                if (_hawkDiving && (_robot.State == RobotState.Attack || _robot.State == RobotState.Recovery))
                    _hawkVulnerable = true;
                if (last || (!_hawkDiving && _hawkAirFrames >= 180 && _robot.State != RobotState.Telegraph && _robot.State != RobotState.Attack))
                    LandHawk();
            }
            else
            {
                _hawkGroundFrames++;
                bool attacking = _robot.State == RobotState.Telegraph || _robot.State == RobotState.Attack || _robot.State == RobotState.Recovery;
                if (!last && !attacking && _hawkGroundFrames >= 120)
                    TakeOffHawk();
            }

            SetHurtbox(HawkHittable() || _robot.State == RobotState.Broken);
            if (_hawkLanded)
                transform.position = new Vector3(transform.position.x, FloorY, transform.position.z);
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
            hold.y = FloorY + 2.6f;
            Vector3 next = Vector3.MoveTowards(transform.position, hold, 4.5f * CombatClock.StepSeconds);
            if (DeckPointSafe(next))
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
            transform.position = new Vector3(transform.position.x, FloorY + 2.6f, transform.position.z);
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
            var hurt = transform.Find("Hurtbox");
            if (hurt == null)
                return;
            foreach (var col in hurt.GetComponents<Collider>())
                col.enabled = enabled;
        }

        EnemyMoveData ChooseSpider(float distance)
        {
            if (_perched)
            {
                if (Ready("spider_bolt") && distance >= 3f && distance <= 12f && HasLineOfSight())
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
            if (_robot == null || _robot.Data.kind != RobotKind.Spider || !_perched || !_firstBoltDone)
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
            if (_perched && !_descending && !_climbing)
                BeginDescent(false);
        }

        EnemyMoveData ChooseDog(float distance)
        {
            if (!_robot.HasOpened && distance > 1.8f)
                return null;
            if (!_robot.HasOpened)
                return Ready("dog_snap") ? Find("dog_snap") : null;
            if (distance <= 1.8f && Ready("dog_snap"))
                return Find("dog_snap");
            if (FodderRoster.LowRushAllowed() && distance >= 2f && distance <= 6f && Ready("dog_low_rush") && !_robot.LastAttackWasRed && !RedBusy())
                return Find("dog_low_rush");
            if (distance >= 2.5f && distance <= 5f && Ready("dog_pounce") && _pounceStreak < 2)
                return Find("dog_pounce");
            if (distance <= 1.8f && Ready("dog_snap"))
                return Find("dog_snap");
            return null;
        }

        EnemyMoveData ChooseBear(float distance)
        {
            if (!_robot.HasOpened && Ready("bear_paw") && distance <= 3f)
                return Find("bear_paw");
            if (distance >= 3.5f && distance <= 8f && Ready("bear_charge") && _lastMove != "bear_charge" && !_robot.LastAttackWasRed && !RedBusy())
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
            Vector3 to = _robot.Player.position + Vector3.up;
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
            Vector3 side = Vector3.Cross(Vector3.up, cam);
            Vector3 left = hero + Quaternion.Euler(0f, -68f, 0f) * cam * 1.8f;
            Vector3 right = hero + Quaternion.Euler(0f, 68f, 0f) * cam * 1.8f;
            Vector3 pick = Vector3.Distance(transform.position, left) <= Vector3.Distance(transform.position, right) ? left : right;
            pick.y = FloorY;
            return pick;
        }

        bool Sweep(Vector3 direction, float distance)
        {
            if (direction.sqrMagnitude < 0.0001f || distance <= 0f)
                return true;
            Vector3 origin = transform.position + Vector3.up * 0.4f;
            if (Physics.SphereCast(origin, 0.3f, direction, out RaycastHit hit, distance + 0.2f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<SquadRobot>() == null && hit.collider.GetComponentInParent<Game.Player.PlayerVitals>() == null)
                    return false;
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
            _markerRenderer.material.color = telegraph == TelegraphKind.RedUnparryable
                ? new Color(0.878f, 0.251f, 0.184f)
                : Color.white;
            _marker.position = transform.position + Vector3.up * (_visualHeight + 0.35f);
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
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "TelegraphMarker";
            marker.transform.SetParent(transform, false);
            marker.transform.localScale = Vector3.one * 0.22f;
            var markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null)
                Destroy(markerCollider);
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
                AddBox(hurt, new Vector3(0f, 0.55f, 0f), new Vector3(0.8f, 0.95f, 1.3f));
            }
            else if (kind == RobotKind.Bear)
            {
                AddBox(move, new Vector3(0f, 0.75f, 0f), new Vector3(1.3f, 1.5f, 1.8f));
                AddBox(hurt, new Vector3(0f, 0.8f, 0f), new Vector3(1.4f, 1.5f, 1.9f));
            }
            else if (kind == RobotKind.Spider)
            {
                AddCapsule(move, 0.45f, 0.65f);
                AddBox(hurt, new Vector3(0f, 0.55f, 0f), new Vector3(1.3f, 0.95f, 1.3f));
            }
            else if (kind == RobotKind.Boar)
            {
                AddCapsule(move, 0.45f, 1f);
                AddBox(hurt, new Vector3(0f, 0.5f, 0f), new Vector3(0.9f, 1f, 1.86f));
            }
            else if (kind == RobotKind.Hawk)
            {
                AddCapsule(move, 0.35f, 0.7f);
                AddCapsule(hurt, 0.45f, 0.9f);
                SetMovementBlocking(false);
            }
            else
            {
                AddCapsule(move, 0.4f, 2f);
                AddCapsule(hurt, 0.42f, 2f);
            }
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
                Destroy(col);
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
