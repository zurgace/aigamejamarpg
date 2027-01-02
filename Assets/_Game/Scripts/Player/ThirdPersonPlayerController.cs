using Game.Data;
using Game.Input;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(GameInputReader))]
    public class ThirdPersonPlayerController : MonoBehaviour
    {
        [SerializeField] MovementTuning tuning;
        [SerializeField] Transform cameraTransform;
        [SerializeField] Transform visualRoot;

        public bool IsGrounded { get; private set; }
        public bool IsDashing { get; private set; }
        public bool IsWallRunning { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsDiving => _diving;
        public bool AirAttackHover { get; set; }
        public bool Plunging { get; private set; }
        float _plungeHover;

        public void BeginPlunge()
        {
            Plunging = true;
            _plungeHover = 0.20f;
            _velocity.x = 0f;
            _velocity.z = 0f;
        }

        public void EndPlunge()
        {
            Plunging = false;
            _plungeHover = 0f;
        }
        public bool IsInvulnerable => _dashIFrameTimer >= 0f
            && _dashIFrameTimer >= (tuning != null ? tuning.dashIFrameStart : 0f)
            && _dashIFrameTimer <= (tuning != null ? tuning.dashIFrameEnd : 0.20f);
        public Vector3 PlanarVelocity => new Vector3(_velocity.x, 0f, _velocity.z);
        public int AirDashChargesRemaining => _airDashCharges;

        public event System.Action WallRunStarted;
        public event System.Action WallRunEnded;
        public static event System.Action Respawned;

        CharacterController _controller;
        GameInputReader _input;
        PlayerVitals _vitals;
        Vector3 _velocity;
        float _coyoteTimer;
        float _jumpBufferTimer;
        float _dashBufferTimer;
        bool _doubleJumpUsed;
        float _dashCooldownTimer;
        float _dashTimer;
        float _dashIFrameTimer = -1f;
        float _respawnIFrameTimer;
        float _preDashVerticalVelocity;
        Vector3 _preDashPlanarVelocity;
        Vector3 _dashDirection;
        int _airDashCharges;
        float _wallRunTimer;
        float _wallReattachTimer;
        Collider _wallReattachBlock;
        Collider _wallCollider;
        Vector3 _wallNormal;
        Vector3 _wallRunDirection;
        bool _jumpCutApplied;
        Vector3 _spawnPosition;
        float _fallRespawnY = float.NaN;
        bool _dropShaft;

        public void Configure(MovementTuning movementTuning, Transform cam)
        {
            tuning = movementTuning;
            cameraTransform = cam;
        }

        public Vector3 SpawnPosition => _spawnPosition;

        public void SetCheckpoint(Vector3 position)
        {
            _spawnPosition = position;
        }

        public void ClearVelocity()
        {
            _velocity = Vector3.zero;
        }

        public void SetFallRespawnY(float y)
        {
            _fallRespawnY = y;
        }

        public void BeginDropShaft()
        {
            _dropShaft = true;
            _fallRespawnY = -92f;
        }

        public bool InDropShaft => _dropShaft;

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<GameInputReader>();
            _vitals = GetComponent<PlayerVitals>();
            _spawnPosition = transform.position;
            if (visualRoot == null)
                visualRoot = transform;
            ResetAirDash();
        }

        void Update()
        {
            if (tuning == null)
                return;

            // A dash already under way keeps moving.
            if (!IsDashing && Game.Combat.HitLag.IsFrozen(gameObject))
            {
                // Hold position and keep jump and dash presses for when the hit lag ends.
                UpdateTimers(0f);
                return;
            }

            float dt = Time.deltaTime;
            UpdateGrounded();
            UpdateTimers(dt);
            TickDashIFrames(dt);
            TickRespawnIFrames(dt);
            ApplyCapsuleFromTuning();

            if (_vitals != null && !_vitals.IsAlive)
            {
                Game.Flow.DeathScreen.Show(this);
                return;
            }

            if (_vitals != null && _vitals.IsStaggered)
            {
                ApplyGravity(dt);
                MoveController(dt);
                return;
            }

            TickDive(dt);
            if (_diving)
            {
                MoveController(dt);
                return;
            }

            if (IsDashing)
            {
                TickDash(dt);
                MoveController(dt);
                return;
            }

            if (IsWallRunning)
            {
                TickWallRun(dt);
                MoveController(dt);
                return;
            }

            if (Plunging)
            {
                TickPlunge(dt);
                MoveController(dt);
                if (IsGrounded)
                    EndPlunge();
                return;
            }

            TryStartDash();
            TryStartJump();
            ApplyMove(dt);
            TryStartWallRun();
            ApplyGravity(dt);
            MoveController(dt);
            FaceMoveDirection(dt);

            float fallY = float.IsNaN(_fallRespawnY) ? tuning.fallRespawnY : _fallRespawnY;
            if (transform.position.y < fallY)
                Respawn();
        }

        void UpdateGrounded()
        {
            IsGrounded = _controller.isGrounded;
            if (IsGrounded)
            {
                _coyoteTimer = tuning.coyoteTime;
                _doubleJumpUsed = false;
                ResetAirDash();
                if (_velocity.y < 0f)
                    _velocity.y = -tuning.groundedStickForce;
                EndWallRun();
            }
        }

        void UpdateTimers(float dt)
        {
            _coyoteTimer -= dt;
            _jumpBufferTimer -= dt;
            _dashCooldownTimer -= dt;
            if (_wallReattachTimer > 0f)
                _wallReattachTimer -= dt;
            if (_input.JumpPressed)
                _jumpBufferTimer = tuning.jumpBuffer;
            if (_input.DashPressed)
                _dashBufferTimer = tuning.actionBuffer > 0f ? tuning.actionBuffer : 0.20f;
            if (Time.timeScale > 0f)
                _dashBufferTimer -= dt;
        }

        void ApplyMove(float dt)
        {
            Vector2 stick = _input.Move;
            Vector3 wish = CameraRelative(stick);
            IsSprinting = _input.SprintHeld && stick.sqrMagnitude > 0.01f;
            float targetSpeed = IsSprinting ? tuning.sprintSpeed : tuning.runSpeed;
            Vector3 target = wish * targetSpeed;
            Vector3 planar = new Vector3(_velocity.x, 0f, _velocity.z);
            float rate = target.sqrMagnitude > planar.sqrMagnitude ? tuning.acceleration : tuning.deceleration;
            planar = Vector3.MoveTowards(planar, target, rate * dt);
            _velocity.x = planar.x;
            _velocity.z = planar.z;
        }

        void FaceMoveDirection(float dt)
        {
            Vector3 planar = PlanarVelocity;
            if (planar.sqrMagnitude < 0.05f)
                return;
            Quaternion target = Quaternion.LookRotation(planar.normalized, Vector3.up);
            visualRoot.rotation = Quaternion.RotateTowards(visualRoot.rotation, target, tuning.turnSpeed * dt);
        }

        bool _diving;
        bool _caught;
        bool _diveArmed;
        bool _diveWhoosh;
        float _diveAge;
        float _diveStartY;
        float _wallRunStepTimer;

        void TickDive(float dt)
        {
            var run = Game.Flow.RunState.Instance;
            bool unlocked = run != null && run.AcrobaticsUnlocked;
            if (IsGrounded)
            {
                if (_caught)
                    Game.Combat.CombatEvents.RaiseSelfCatchLanded();
                if (_diving && !_caught && _diveStartY - transform.position.y >= 6f)
                    _vitals?.ApplyFallDamage(0.25f);
                _diving = false;
                _caught = false;
                _diveArmed = false;
                _diveWhoosh = false;
                return;
            }

            if (!_diving && unlocked && _diveArmed && _coyoteTimer <= 0f)
            {
                if (!SpendStamina(ResourcesTuning().cliffDiveCost))
                    return;
                _diving = true;
                _diveAge = 0f;
                _diveWhoosh = false;
                _diveStartY = transform.position.y;
            }
            if (!_diving)
                return;

            _diveAge += dt;
            if (_diveAge < 0.10f)
                return;
            if (!_diveWhoosh)
            {
                _diveWhoosh = true;
                Game.Combat.CombatEvents.RaiseCliffDiveStarted();
            }
            _velocity.y = _caught ? Mathf.Max(_velocity.y, -6f) : -10f;
            Vector3 forward = visualRoot != null ? visualRoot.forward : transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude > 0.01f)
            {
                forward.Normalize();
                _velocity.x = forward.x * 4f;
                _velocity.z = forward.z * 4f;
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<Game.Greybox.DiveEdge>() != null)
                _diveArmed = true;
        }

        void TryStartJump()
        {
            if (_jumpBufferTimer <= 0f)
                return;

            var acrobatics = Game.Flow.RunState.Instance;
            if (_diving && acrobatics != null && acrobatics.AcrobaticsUnlocked && _diveAge >= 0.10f)
            {
                if (!SpendStamina(ResourcesTuning().selfCatchCost))
                    return;
                _diving = false;
                _caught = true;
                _velocity.y = 0f;
                _jumpBufferTimer = 0f;
                Game.Combat.CombatEvents.RaiseSelfCatch();
                return;
            }

            if (IsWallRunning && acrobatics != null && (acrobatics.AcrobaticsUnlocked || Game.Player.PlayerResources.WallRunTrial))
            {
                if (!SpendStamina(ResourcesTuning().wallJumpCost))
                    return;
                WallJump();
                _jumpBufferTimer = 0f;
                return;
            }

            if (_coyoteTimer > 0f)
            {
                _velocity.y = tuning.JumpLaunchVelocity;
                _coyoteTimer = 0f;
                _jumpBufferTimer = 0f;
                _jumpCutApplied = false;
                IsGrounded = false;
                return;
            }

            var run = Game.Flow.RunState.Instance;
            if (!IsGrounded && run != null && run.DoubleJumpUnlocked && !_doubleJumpUsed)
            {
                if (!SpendStamina(ResourcesTuning().doubleJumpCost))
                    return;
                _velocity.y = tuning.doubleJumpLaunch > 0f ? tuning.doubleJumpLaunch : 9.875f;
                _doubleJumpUsed = true;
                FindAnyObjectByType<ThirdPersonCameraRig>()?.NotifyDoubleJump();
                _jumpBufferTimer = 0f;
                _jumpCutApplied = false;
            }
        }

        void TickPlunge(float dt)
        {
            _velocity.x = 0f;
            _velocity.z = 0f;
            if (_plungeHover > 0f)
            {
                _plungeHover -= dt;
                _velocity.y = 0f;
                return;
            }
            _velocity.y = -24f;
        }

        void ApplyGravity(float dt)
        {
            if (AirAttackHover)
            {
                _velocity.y = 0f;
                return;
            }
            if (IsGrounded && _velocity.y <= 0f)
                return;

            if (!_input.JumpHeld && _velocity.y > 0f && !_jumpCutApplied)
            {
                _velocity.y *= tuning.jumpCutMultiplier;
                _jumpCutApplied = true;
            }

            float gravity = _velocity.y > 0f ? tuning.RisingGravity : tuning.gravityDown;
            _velocity.y -= gravity * dt;
        }

        void TryStartDash()
        {
            if (_dashBufferTimer <= 0f || _dashCooldownTimer > 0f)
                return;
            _dashBufferTimer = 0f;
            if (!IsGrounded && _airDashCharges <= 0)
                return;
            if (!IsGrounded && !SpendStamina(ResourcesTuning().airDashCost))
                return;

            Vector3 dir = CameraRelative(_input.Move);
            if (dir.sqrMagnitude < 0.01f)
                dir = visualRoot.forward;
            dir.y = 0f;
            dir.Normalize();

            IsDashing = true;
            _dashTimer = 0f;
            _dashIFrameTimer = 0f;
            _dashDirection = dir;
            _dashCooldownTimer = tuning.dashCooldown;
            _preDashVerticalVelocity = _velocity.y;
            _preDashPlanarVelocity = PlanarVelocity;
            if (!IsGrounded)
                _airDashCharges--;
            _velocity = dir * (tuning.dashDistance / Mathf.Max(0.01f, tuning.dashDuration));
            _velocity.y = 0f;
        }

        void TickDash(float dt)
        {
            _dashTimer += dt;
            float speed = tuning.dashDistance / Mathf.Max(0.01f, tuning.dashDuration);
            _velocity = _dashDirection * speed;
            _velocity.y = 0f;
            if (_dashTimer >= tuning.dashDuration)
            {
                IsDashing = false;
                bool holdingMove = _input.Move.sqrMagnitude > 0.01f;
                if (holdingMove)
                {
                    float resume = Mathf.Max(_preDashPlanarVelocity.magnitude, tuning.runSpeed);
                    _velocity.x = _dashDirection.x * resume;
                    _velocity.z = _dashDirection.z * resume;
                }
                else
                {
                    _velocity.x = 0f;
                    _velocity.z = 0f;
                }
                if (!IsGrounded)
                    _velocity.y = _preDashVerticalVelocity;
            }
        }

        void TickDashIFrames(float dt)
        {
            if (_dashIFrameTimer < 0f)
            {
                SyncInvulnerability();
                return;
            }

            _dashIFrameTimer += dt;
            if (_dashIFrameTimer > tuning.dashIFrameEnd)
                _dashIFrameTimer = -1f;
            SyncInvulnerability();
        }

        void SyncInvulnerability()
        {
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Dash, IsInvulnerable);
        }

        void ApplyCapsuleFromTuning()
        {
            if (_controller == null || tuning == null)
                return;
            _controller.height = tuning.capsuleHeight;
            _controller.radius = tuning.capsuleRadius;
            _controller.stepOffset = tuning.stepOffset;
        }

        void TryStartWallRun()
        {
            var run = Game.Flow.RunState.Instance;
            if (run == null || (!run.AcrobaticsUnlocked && !Game.Player.PlayerResources.WallRunTrial))
                return;
            if (IsGrounded || IsWallRunning)
                return;
            if (_input.Move.sqrMagnitude < 0.04f)
                return;

            float radius = _controller != null ? _controller.radius : 0.35f;
            Vector3 origin = transform.position + Vector3.up * 1.0f;
            Vector3 right = visualRoot.right;
            if (TryFindWall(origin, right, radius, out RaycastHit hit) || TryFindWall(origin, -right, radius, out hit))
            {
                if (_wallReattachTimer > 0f && hit.collider == _wallReattachBlock)
                    return;
                if (!SpendStamina(ResourcesTuning().wallRunAttachCost))
                    return;
                BeginWallRun(hit);
            }
        }

        bool TryFindWall(Vector3 origin, Vector3 direction, float radius, out RaycastHit hit)
        {
            hit = default;
            Vector3 start = origin + direction.normalized * (radius + 0.02f);
            float distance = tuning.wallRunDetectDistance;
            if (!Physics.Raycast(start, direction, out hit, distance, tuning.wallRunMask, QueryTriggerInteraction.Ignore))
                return false;
            if (hit.collider == null || hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform))
                return false;
            if (!IsWallRunSurface(hit.collider))
                return false;
            return Mathf.Abs(hit.normal.y) < 0.35f;
        }

        bool IsWallRunSurface(Collider collider)
        {
            if (((1 << collider.gameObject.layer) & tuning.wallRunMask) == 0)
                return false;
            string tag = collider.gameObject.tag;
            return tag == tuning.wallRunTag || tag == tuning.wallRunTagFallback;
        }

        void BeginWallRun(RaycastHit hit)
        {
            IsWallRunning = true;
            _wallCollider = hit.collider;
            _wallRunTimer = 0f;
            _wallRunStepTimer = 0f;
            Game.Combat.CombatEvents.RaiseWallRunStep();
            _wallNormal = hit.normal;
            Vector3 along = Vector3.Cross(Vector3.up, _wallNormal).normalized;
            if (Vector3.Dot(along, visualRoot.forward) < 0f)
                along = -along;
            _wallRunDirection = along;
            ResetAirDash();
            WallRunStarted?.Invoke();
        }

        void TickWallRun(float dt)
        {
            _wallRunTimer += dt;
            _wallRunStepTimer += dt;
            if (_wallRunStepTimer >= 0.28f)
            {
                _wallRunStepTimer = 0f;
                Game.Combat.CombatEvents.RaiseWallRunStep();
            }
            GetComponent<Game.Player.PlayerResources>()?.DrainStamina(ResourcesTuning().wallRunPerSecond * dt);
            if (GetComponent<Game.Player.PlayerResources>() != null && GetComponent<Game.Player.PlayerResources>().Stamina <= 0f && !Game.Player.PlayerResources.InJumpQuest)
            {
                EndWallRun();
                return;
            }
            _velocity = _wallRunDirection * tuning.wallRunSpeed;
            _velocity.y = -tuning.wallRunDownDrift;

            float radius = _controller != null ? _controller.radius : 0.35f;
            Vector3 origin = transform.position + Vector3.up * 1.0f;
            bool stillOnWall = TryFindWall(origin, -_wallNormal, radius, out _);
            if (!stillOnWall || _wallRunTimer >= tuning.wallRunMaxTime || IsGrounded)
                EndWallRun();

            if (_input.JumpPressed || _jumpBufferTimer > 0f)
                WallJump();
        }

        void WallJump()
        {
            Vector3 tangent = _wallRunDirection * tuning.wallRunSpeed;
            _velocity = _wallNormal * tuning.wallJumpAwaySpeed + tangent + Vector3.up * tuning.JumpLaunchVelocity;
            _jumpBufferTimer = 0f;
            _wallReattachBlock = _wallCollider;
            _wallReattachTimer = 0.25f;
            EndWallRun();
            FindAnyObjectByType<ThirdPersonCameraRig>()?.NotifyWallJump();
        }

        void EndWallRun()
        {
            if (!IsWallRunning)
                return;
            IsWallRunning = false;
            WallRunEnded?.Invoke();
        }

        void ResetAirDash()
        {
            _airDashCharges = tuning != null ? tuning.airDashCharges : 1;
        }

        void MoveController(float dt)
        {
            _controller.Move(_velocity * dt);
            SyncInvulnerability();
        }

        Vector3 CameraRelative(Vector2 stick)
        {
            Transform cam = cameraTransform;
            if (cam == null)
            {
                var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (rig != null && rig.Pivot != null)
                    cam = rig.Pivot;
            }
            if (cam == null && Camera.main != null)
                cam = Camera.main.transform;
            if (cam == null)
                cam = transform;
            Vector3 forward = cam.forward;
            Vector3 right = cam.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            Vector3 wish = forward * stick.y + right * stick.x;
            return wish.sqrMagnitude > 1f ? wish.normalized : wish;
        }

        void Respawn()
        {
            if (_vitals != null && !_dropShaft)
                _vitals.ApplyFallDamage(tuning.fallRespawnHpFraction);
            if (_vitals != null && !_vitals.IsAlive)
            {
                Game.Flow.DeathScreen.Show(this);
                return;
            }

            MoveToCheckpoint();
            Game.Player.PlayerResources.ClearTraversalFlags();
            GetComponent<Game.Player.PlayerResources>()?.RefillAll();
            var katana = GetComponentInChildren<KatanaVisibility>(true);
            if (katana != null) katana.ResetToSheathed();
            Game.Enemies.SquadTrigger.ResetActiveSquads();
            Respawned?.Invoke();
        }

        public void RetryNow()
        {
            RetryAfterDeath();
        }

        void RetryAfterDeath()
        {
            MoveToCheckpoint();
            Game.Player.PlayerResources.ClearTraversalFlags();
            Game.Enemies.SquadTrigger.ResetActiveSquads();
            Respawned?.Invoke();
            foreach (var healer in FindObjectsByType<Game.Greybox.MiyakoHealer>())
            {
                if (healer != null && Vector3.Distance(healer.transform.position, transform.position) < 8f)
                    healer.SpeakAfterDeath();
            }
            _vitals?.ResetVitals();
            GetComponent<Game.Player.PlayerResources>()?.RefillAll();
            _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Respawn, true);
            _respawnIFrameTimer = 1.0f;

            GetComponent<KatanaCombatController>()?.ResetForRetry();
            FindAnyObjectByType<ThirdPersonCameraRig>()?.ResetForRetry();

            var run = Game.Flow.RunState.Instance;
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (run != null && run.InRun && scene == Game.Flow.GameFlow.BossScene)
            {
                var duelist = FindAnyObjectByType<Game.Bosses.DuelistBossController>();
                var kaede = FindAnyObjectByType<Game.Bosses.KaedeBossController>();
                if (run.Sector1BossDefeated)
                {
                    duelist?.RestoreDefeat();
                    kaede?.RestoreDefeat();
                }
                else
                {
                    duelist?.RetryEncounter();
                    kaede?.RetryEncounter();
                }
                return;
            }
            if (run != null && run.InRun && scene == Game.Flow.GameFlow.Sector2Scene)
            {
                var sector2 = Game.Combat.Sector2BossLookup.Find();
                if (run.Sector2BossDefeated)
                {
                    FindAnyObjectByType<Game.Bosses.IrisBossController>()?.RestoreDefeat();
                    FindAnyObjectByType<Game.Bosses.RheaBossController>()?.RestoreDefeat();
                }
                else
                    sector2?.RetryEncounter();
                return;
            }
            if (run != null && run.InRun && scene == Game.Flow.GameFlow.Sector3ArenaScene)
            {
                var conductor = FindAnyObjectByType<Game.Bosses.ConductorBossController>();
                if (run.ConductorDefeated)
                    conductor?.RestoreDefeat();
                else
                    conductor?.RetryEncounter();
                return;
            }
            if (run != null && run.InRun && scene == Game.Flow.GameFlow.FinalScene)
            {
                FindAnyObjectByType<Game.Bosses.HeptarchBossController>()?.RetryEncounter();
                return;
            }

            var boss = FindAnyObjectByType<Game.Bosses.DuelistBossController>();
            boss?.RetryEncounter();
            var retryConductor = FindAnyObjectByType<Game.Bosses.ConductorBossController>();
            if (run != null && run.ConductorDefeated)
                retryConductor?.RestoreDefeat();
            else
                retryConductor?.RetryEncounter();
        }

        void TickRespawnIFrames(float dt)
        {
            if (_respawnIFrameTimer <= 0f)
                return;
            _respawnIFrameTimer -= dt;
            if (_respawnIFrameTimer <= 0f)
                _vitals?.SetInvulnerable(PlayerVitals.InvulnerabilitySource.Respawn, false);
        }

        Game.Data.ResourceTuning ResourcesTuning()
        {
            var resources = GetComponent<Game.Player.PlayerResources>();
            return resources != null ? resources.Tuning() : Game.Data.ResourceTuning.Load();
        }

        bool SpendStamina(float cost)
        {
            var resources = GetComponent<Game.Player.PlayerResources>();
            return resources == null || resources.TrySpendStamina(cost);
        }

        void MoveToCheckpoint()
        {
            if (_controller == null)
                _controller = GetComponent<CharacterController>();
            if (_controller != null)
                _controller.enabled = false;
            transform.position = _spawnPosition;
            if (_controller != null)
                _controller.enabled = true;
            _velocity = Vector3.zero;
            _dashIFrameTimer = -1f;
            IsDashing = false;
        }
    }
}
