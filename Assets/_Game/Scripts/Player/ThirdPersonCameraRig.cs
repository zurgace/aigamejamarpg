using Game.Data;
using Game.Input;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.Player
{
    /// <summary>
    /// Third-person orbit camera. Uses Cinemachine 3 when the package is loaded,
    /// and keeps a follow target the player controller can read.
    /// </summary>
    public class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] Transform followTarget;
        [SerializeField] GameInputReader input;
        [SerializeField] float distance = 4.5f;
        [SerializeField] float mouseSensitivity = 0.12f;
        [SerializeField] float gamepadSensitivity = 120f;
        [SerializeField] float minPitch = -25f;
        [SerializeField] float maxPitch = 55f;
        [SerializeField] float lockOnRange = 25f;

        public Transform Pivot => _pivot;
        public bool LockOnActive => _lockAim != null;

        public static bool LegacyCamera
        {
            get => PlayerPrefs.GetInt("settings.cameraLegacy", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("settings.cameraLegacy", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CorridorAutoCamera
        {
            get => PlayerPrefs.GetInt("settings.cameraCorridor", 1) == 1;
            set
            {
                PlayerPrefs.SetInt("settings.cameraCorridor", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        Transform _pivot;
        CinemachineCamera _cmCamera;
        CinemachineThirdPersonFollow _follow;
        CameraRigSettings _settings;
        ThirdPersonPlayerController _motor;
        float _yaw;
        float _pitch = 12f;
        Transform _lockAim;
        Transform _lockRoot;
        float _shakeTime;
        float _shakeAmplitude;
        Vector3 _dampPos;
        Vector3 _dampVel;
        bool _dampReady;
        float _stillTime;
        float _idleBlend;
        float _frameDistance = 3.3f;
        float _frameFov = 60f;
        float _frameShoulder = 0.45f;
        float _framePivot = 1.35f;
        float _collisionDistance = 3.3f;
        float _clearTimer;
        float _lookIdle;
        float _corridorRamp;
        float _wallJumpHold;
        float _doubleJumpHold;
        bool _diving;

        public float Yaw => _yaw;

        public void SetYaw(float yaw)
        {
            _yaw = yaw;
        }

        public void ResetForRetry()
        {
            _lockAim = null;
            _lockRoot = null;
            _shakeTime = 0f;
            _dampReady = false;
            _stillTime = 0f;
            _idleBlend = 0f;
            if (followTarget != null && _pivot != null)
            {
                _yaw = followTarget.eulerAngles.y;
                _pitch = LegacyCamera ? 12f : Settings().pitch;
                _pivot.position = followTarget.position + Vector3.up * PivotHeight();
                _pivot.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            }
        }

        public void Shake(float amplitude, float seconds)
        {
            if (!Game.Combat.GameFeel.ShakeEnabled)
                return;
            if (amplitude < _shakeAmplitude && _shakeTime > 0f)
                return;
            _shakeAmplitude = amplitude;
            _shakeTime = seconds;
        }

        public void Configure(Transform target, GameInputReader reader)
        {
            followTarget = target;
            input = reader;
            _motor = target != null ? target.GetComponent<ThirdPersonPlayerController>() : null;
            if (_pivot != null && followTarget != null)
                _pivot.position = followTarget.position + Vector3.up * PivotHeight();
        }

        CameraRigSettings Settings()
        {
            if (_settings == null)
                _settings = CameraRigSettings.Load();
            return _settings;
        }

        float PivotHeight()
        {
            return LegacyCamera ? Settings().legacyPivotHeight : Settings().pivotHeight;
        }

        void Awake()
        {
            _settings = CameraRigSettings.Load();
            if (followTarget == null)
                followTarget = transform;

            var pivotGo = new GameObject("CameraPivot");
            _pivot = pivotGo.transform;
            _pivot.position = followTarget.position + Vector3.up * PivotHeight();
            _yaw = followTarget.eulerAngles.y;
            _pitch = LegacyCamera ? _settings.legacyPitch : _settings.pitch;

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                cam.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }

            if (cam.GetComponent<CinemachineBrain>() == null)
                cam.gameObject.AddComponent<CinemachineBrain>();

            var vcamGo = new GameObject("CM ThirdPerson");
            _cmCamera = vcamGo.AddComponent<CinemachineCamera>();
            _cmCamera.Follow = _pivot;
            _cmCamera.LookAt = _pivot;
            _follow = vcamGo.AddComponent<CinemachineThirdPersonFollow>();
            ApplyLegacyOrBase();
            CameraCorridor.EnsureForScene(SceneManager.GetActiveScene().name);

            Game.Combat.CombatEvents.OnCliffDiveStarted += HandleDiveStarted;
            Game.Combat.CombatEvents.OnSelfCatchLanded += HandleDiveEnded;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void OnDestroy()
        {
            Game.Combat.CombatEvents.OnCliffDiveStarted -= HandleDiveStarted;
            Game.Combat.CombatEvents.OnSelfCatchLanded -= HandleDiveEnded;
        }

        void HandleDiveStarted()
        {
            _diving = true;
        }

        void HandleDiveEnded()
        {
            _diving = false;
        }

        void ApplyLegacyOrBase()
        {
            var s = Settings();
            if (_follow == null)
                return;
            if (LegacyCamera)
            {
                _follow.CameraDistance = s.legacyDistance;
                _follow.ShoulderOffset = s.legacyShoulder;
                _follow.VerticalArmLength = s.legacyVerticalArm;
                _follow.Damping = s.legacyDamping;
                if (_cmCamera != null)
                    _cmCamera.Lens.FieldOfView = s.legacyFov;
            }
            else
            {
                _follow.CameraDistance = s.distance;
                _follow.ShoulderOffset = new Vector3(s.shoulder, 0f, 0f);
                _follow.VerticalArmLength = s.verticalArm;
                _follow.CameraSide = 1f;
                _follow.Damping = Vector3.zero;
                if (_cmCamera != null)
                    _cmCamera.Lens.FieldOfView = s.fov;
            }
        }

        void LateUpdate()
        {
            if (followTarget == null || _pivot == null)
                return;
            if (_motor == null)
                _motor = followTarget.GetComponent<ThirdPersonPlayerController>();

            if (input != null && input.LockOnPressed)
                ToggleLockOn();

            var s = Settings();
            bool legacy = LegacyCamera;
            Vector2 look = input != null ? input.Look : Vector2.zero;
            bool mouseLook = Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > s.lookMouseDeadzone * s.lookMouseDeadzone;
            float lookMag = look.sqrMagnitude;
            bool lookInput = mouseLook || lookMag > s.lookStickDeadzone * s.lookStickDeadzone;
            float scale = mouseLook ? mouseSensitivity : gamepadSensitivity * Time.deltaTime;
            _yaw += look.x * scale;
            _pitch -= look.y * scale;
            float pitchMin = legacy ? s.legacyMinPitch : s.minPitch;
            float pitchMax = legacy ? s.legacyMaxPitch : s.maxPitch;
            _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);

            if (lookInput)
            {
                _lookIdle = 0f;
                _corridorRamp = 0f;
            }
            else
                _lookIdle += Time.deltaTime;

            if (_lockAim != null)
            {
                Transform root = _lockRoot != null ? _lockRoot : _lockAim;
                Vector3 toTarget = _lockAim.position - followTarget.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.01f)
                    _yaw = Quaternion.LookRotation(toTarget).eulerAngles.y;
                Vector3 flat = root.position - followTarget.position;
                flat.y = 0f;
                if (flat.magnitude > CurrentLockOnReleaseDistance())
                {
                    _lockAim = null;
                    _lockRoot = null;
                }
            }
            else if (!legacy)
                TickCorridor(s);

            Vector3 shake = Vector3.zero;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                shake = Random.insideUnitSphere * _shakeAmplitude;
            }

            if (legacy)
            {
                ApplyLegacyOrBase();
                _pivot.position = followTarget.position + Vector3.up * s.legacyPivotHeight + shake;
                _pivot.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                return;
            }

            TickFraming(s);
            Vector3 desired = followTarget.position + Vector3.up * _framePivot;
            if (!_dampReady || (desired - _dampPos).sqrMagnitude > s.snapDistance * s.snapDistance)
            {
                _dampPos = desired;
                _dampVel = Vector3.zero;
                _dampReady = true;
            }
            else
            {
                Quaternion basis = Quaternion.Euler(0f, _yaw, 0f);
                Vector3 local = Quaternion.Inverse(basis) * (_dampPos - desired);
                Vector3 localVel = Quaternion.Inverse(basis) * _dampVel;
                local.x = Mathf.SmoothDamp(local.x, 0f, ref localVel.x, s.dampLateral);
                local.y = Mathf.SmoothDamp(local.y, 0f, ref localVel.y, s.dampVertical);
                local.z = Mathf.SmoothDamp(local.z, 0f, ref localVel.z, s.dampForward);
                _dampPos = desired + basis * local;
                _dampVel = basis * localVel;
            }

            _pivot.position = _dampPos + shake;
            _pivot.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            ApplyCollision(s);
            if (_follow != null)
            {
                _follow.CameraDistance = _collisionDistance;
                _follow.ShoulderOffset = new Vector3(_frameShoulder, 0f, 0f);
                _follow.VerticalArmLength = s.verticalArm;
                _follow.Damping = Vector3.zero;
                _follow.CameraSide = 1f;
            }
            if (_cmCamera != null)
                _cmCamera.Lens.FieldOfView = _frameFov;
        }

        void TickFraming(CameraRigSettings s)
        {
            float dt = Time.deltaTime;
            if (_wallJumpHold > 0f)
                _wallJumpHold -= dt;
            if (_doubleJumpHold > 0f)
                _doubleJumpHold -= dt;
            if (_motor != null && _motor.IsGrounded)
            {
                _wallJumpHold = 0f;
                _doubleJumpHold = 0f;
            }

            float speed = _motor != null ? _motor.PlanarVelocity.magnitude : 0f;
            bool still = _motor != null && _motor.IsGrounded && speed < s.idleSpeed && _lockAim == null && !_diving;
            if (still)
                _stillTime += dt;
            else
                _stillTime = 0f;

            float targetIdle = _stillTime >= s.idleDelay ? 1f : 0f;
            float idleRate = targetIdle > _idleBlend ? dt / Mathf.Max(0.01f, s.idleBlendIn) : dt / Mathf.Max(0.01f, s.idleBlendOut);
            _idleBlend = Mathf.MoveTowards(_idleBlend, targetIdle, idleRate);

            float dist = s.distance;
            float fov = s.fov;
            float shoulder = s.shoulder;
            float pivot = s.pivotHeight;
            float blend = 0.35f;

            if (_diving || (_motor != null && _motor.InDropShaft))
            {
                dist = s.diveDistance;
                fov = s.diveFov;
                shoulder = s.diveShoulder;
                pivot = s.divePivotHeight;
                _pitch = Mathf.MoveTowards(_pitch, s.divePitch, 40f * dt);
                blend = 0.35f;
            }
            else if (_motor != null && _motor.IsWallRunning)
            {
                dist = s.wallRunDistance;
                fov = s.wallRunFov;
                shoulder = s.wallRunShoulder;
                pivot = 1.4f;
                blend = 0.15f;
            }
            else if (_wallJumpHold > 0f)
            {
                dist = s.wallJumpDistance;
                fov = s.wallJumpFov;
                pivot = 1.45f;
                blend = 0.15f;
            }
            else if (_doubleJumpHold > 0f || (_motor != null && !_motor.IsGrounded && !_motor.IsDashing && speed < s.sprintSpeed))
            {
                if (_doubleJumpHold > 0f)
                {
                    dist = s.doubleJumpDistance;
                    fov = s.doubleJumpFov;
                    pivot = 1.4f;
                    blend = 0.12f;
                }
            }

            if (_motor != null && _motor.IsSprinting && speed > s.sprintSpeed && _motor.IsGrounded)
            {
                dist = Mathf.Max(dist, s.sprintDistance);
                fov = Mathf.Max(fov, s.sprintFov);
                shoulder = s.sprintShoulder;
                pivot = s.sprintPivotHeight;
                blend = s.sprintBlendIn;
            }

            if (_motor != null && _motor.IsDashing)
            {
                dist += s.dashDistanceAdd;
                fov = Mathf.Min(s.dashFovMax, fov + s.dashFovAdd);
            }

            dist = Mathf.Lerp(dist, s.idleDistance, _idleBlend);
            fov = Mathf.Lerp(fov, s.idleFov, _idleBlend);
            shoulder = Mathf.Lerp(shoulder, s.idleShoulder, _idleBlend);
            pivot = Mathf.Lerp(pivot, s.idlePivotHeight, _idleBlend);

            float step = dt / Mathf.Max(0.01f, blend);
            _frameDistance = Mathf.Lerp(_frameDistance, dist, Mathf.Clamp01(step * 4f));
            _frameFov = Mathf.Lerp(_frameFov, fov, Mathf.Clamp01(step * 4f));
            _frameShoulder = Mathf.Lerp(_frameShoulder, shoulder, Mathf.Clamp01(step * 4f));
            _framePivot = Mathf.Lerp(_framePivot, pivot, Mathf.Clamp01(step * 4f));
            _collisionDistance = Mathf.Min(_collisionDistance, _frameDistance);
            if (_collisionDistance < 0.2f)
                _collisionDistance = _frameDistance;
        }

        void TickCorridor(CameraRigSettings s)
        {
            if (!CorridorAutoCamera || _motor == null || _lockAim != null || _diving)
                return;
            if (_lookIdle < s.corridorDelay)
                return;
            Vector3 planar = _motor.PlanarVelocity;
            if (planar.magnitude < s.corridorMinSpeed)
                return;
            if (!CameraCorridor.TryDirection(followTarget.position, out Vector3 corridor))
                return;
            Vector3 move = planar.normalized;
            if (Vector3.Dot(move, corridor) < 0f)
                corridor = -corridor;
            Vector3 camForward = Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;
            if (Vector3.Angle(move, camForward) > 110f)
                return;

            _corridorRamp = Mathf.MoveTowards(_corridorRamp, 1f, Time.deltaTime / Mathf.Max(0.01f, s.corridorRamp));
            float wantYaw = Quaternion.LookRotation(corridor).eulerAngles.y;
            float delta = Mathf.DeltaAngle(_yaw, wantYaw);
            if (Mathf.Abs(delta) >= s.corridorDeadzone)
            {
                float close = Mathf.Abs(delta) * (1f - Mathf.Pow(0.8f, Time.deltaTime / 0.2f));
                float step = Mathf.Min(close, s.corridorYawCap * Time.deltaTime) * _corridorRamp;
                _yaw += Mathf.Sign(delta) * Mathf.Min(Mathf.Abs(delta), step);
            }
            if (Mathf.Abs(_pitch - s.pitch) > 15f)
                _pitch = Mathf.MoveTowards(_pitch, s.pitch, s.corridorPitchRate * Time.deltaTime);
        }

        void ApplyCollision(CameraRigSettings s)
        {
            Vector3 origin = _pivot.position;
            Quaternion rot = _pivot.rotation;
            Vector3 shoulder = rot * new Vector3(_frameShoulder, s.verticalArm, 0f);
            Vector3 camPos = origin + shoulder + rot * new Vector3(0f, 0f, -_frameDistance);
            Vector3 toCam = camPos - origin;
            float dist = toCam.magnitude;
            float allowed = _frameDistance;
            if (dist > 0.01f && Physics.SphereCast(origin, s.collisionRadius, toCam / dist, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!IgnoreCollision(hit.transform))
                {
                    float pulled = Mathf.Max(s.minDistance * 0.5f, hit.distance - s.collisionSkin);
                    allowed = Mathf.Min(allowed, pulled);
                }
            }

            if (allowed < _collisionDistance - 0.001f)
            {
                _collisionDistance = allowed;
                _clearTimer = 0f;
            }
            else
            {
                _clearTimer += Time.deltaTime;
                if (_clearTimer >= s.collisionReturnDelay)
                    _collisionDistance = Mathf.MoveTowards(_collisionDistance, _frameDistance, (_frameDistance / Mathf.Max(0.01f, s.collisionReturnTime)) * Time.deltaTime);
            }
        }

        bool IgnoreCollision(Transform hit)
        {
            if (hit == null)
                return true;
            if (followTarget != null && (hit == followTarget || hit.IsChildOf(followTarget)))
                return true;
            if (hit.GetComponentInParent<Game.Enemies.SquadRobot>() != null)
                return true;
            if (hit.GetComponentInParent<Game.Combat.ICombatTarget>() != null)
                return true;
            return false;
        }

        float CurrentLockOnReleaseDistance()
        {
            Transform root = _lockRoot != null ? _lockRoot : _lockAim;
            if (root != null)
            {
                var boss = root.GetComponent<Game.Bosses.DuelistBossController>();
                if (boss != null)
                    return boss.LockOnReleaseDistance;
                var conductor = root.GetComponent<Game.Bosses.ConductorBossController>();
                if (conductor != null)
                    return conductor.LockOnReleaseDistance;
                var heptarch = root.GetComponent<Game.Bosses.HeptarchBossController>();
                if (heptarch != null)
                    return heptarch.LockOnReleaseDistance;
                var miyako = root.GetComponent<Game.Bosses.MiyakoBossController>();
                if (miyako != null)
                    return miyako.LockOnReleaseDistance;
                var sector2 = root.GetComponent<Game.Combat.ISector2Boss>();
                if (sector2 != null)
                    return sector2.LockOnReleaseDistance;
            }
            return lockOnRange;
        }

        void ToggleLockOn()
        {
            if (_lockAim != null)
            {
                _lockAim = null;
                _lockRoot = null;
                return;
            }

            float best = lockOnRange;
            var titan = FindAnyObjectByType<Game.Bosses.ConductorBossController>();
            if (titan != null && titan.IsAlive)
                best = titan.LockOnReleaseDistance;
            var engine = FindAnyObjectByType<Game.Bosses.HeptarchBossController>();
            if (engine != null && engine.IsAlive)
                best = engine.LockOnReleaseDistance;
            var miyakoBoss = FindAnyObjectByType<Game.Bosses.MiyakoBossController>();
            if (miyakoBoss != null && miyakoBoss.IsAlive)
                best = Mathf.Max(best, miyakoBoss.LockOnReleaseDistance);
            Transform chosenAim = null;
            Transform chosenRoot = null;
            foreach (var dummy in FindObjectsByType<Game.Enemies.TestDummyEnemy>())
            {
                if (dummy == null || !dummy.isActiveAndEnabled || !dummy.IsAlive)
                    continue;
                Consider(dummy.transform, dummy.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            foreach (var kaede in FindObjectsByType<Game.Bosses.KaedeBossController>())
            {
                if (kaede == null || !kaede.IsAlive)
                    continue;
                Consider(kaede.transform, kaede.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            foreach (var boss in FindObjectsByType<Game.Bosses.DuelistBossController>())
            {
                if (boss == null || !boss.IsAlive)
                    continue;
                Consider(boss.transform, boss.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            foreach (var robot in FindObjectsByType<Game.Enemies.SquadRobot>())
            {
                if (robot == null || !robot.isActiveAndEnabled || !robot.IsAlive)
                    continue;
                Consider(robot.transform, robot.LockAnchor != null ? robot.LockAnchor : robot.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            foreach (var heptarch in FindObjectsByType<Game.Bosses.HeptarchBossController>())
            {
                if (heptarch == null || !heptarch.IsAlive)
                    continue;
                Consider(heptarch.transform, heptarch.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            foreach (var miyako in FindObjectsByType<Game.Bosses.MiyakoBossController>())
            {
                if (miyako == null || !miyako.IsAlive)
                    continue;
                Consider(miyako.transform, miyako.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            var sector2Bosses = Game.Combat.CombatRegistry.Sector2Bosses;
            for (int i = 0; i < sector2Bosses.Count; i++)
                ConsiderSector2(sector2Bosses[i], followTarget, ref best, ref chosenAim, ref chosenRoot);
            foreach (var conductor in FindObjectsByType<Game.Bosses.ConductorBossController>())
            {
                if (conductor == null || !conductor.IsAlive)
                    continue;
                Consider(conductor.transform, conductor.transform, followTarget, ref best, ref chosenAim, ref chosenRoot);
            }
            _lockAim = chosenAim;
            _lockRoot = chosenRoot;
        }

        static void Consider(Transform root, Transform aim, Transform followTarget, ref float best, ref Transform chosenAim, ref Transform chosenRoot)
        {
            if (root == null || followTarget == null)
                return;
            float dist = Vector3.Distance(followTarget.position, root.position);
            if (dist >= best)
                return;
            best = dist;
            chosenRoot = root;
            chosenAim = aim != null ? aim : root;
        }

        static void ConsiderSector2(Game.Combat.ISector2Boss boss, Transform followTarget, ref float best, ref Transform chosenAim, ref Transform chosenRoot)
        {
            if (boss == null || !boss.IsAlive || followTarget == null)
                return;
            float dist = Vector3.Distance(followTarget.position, boss.Transform.position);
            if (dist >= best)
                return;
            best = dist;
            chosenRoot = boss.Transform;
            var torso = boss.Transform.Find("Torso");
            chosenAim = torso != null ? torso : boss.Transform;
        }

        public void NotifyWallJump()
        {
            _wallJumpHold = 0.45f;
        }

        public void NotifyDoubleJump()
        {
            _doubleJumpHold = 0.6f;
        }
    }
}
