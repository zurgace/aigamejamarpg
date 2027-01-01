using Game.Input;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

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
        public bool LockOnActive => _lockTarget != null;

        Transform _pivot;
        CinemachineCamera _cmCamera;
        float _yaw;
        float _pitch = 12f;
        Transform _lockTarget;
        float _shakeTime;
        float _shakeAmplitude;

        public void ResetForRetry()
        {
            _lockTarget = null;
            _shakeTime = 0f;
            if (followTarget != null && _pivot != null)
            {
                _yaw = followTarget.eulerAngles.y;
                _pitch = 12f;
                _pivot.position = followTarget.position + Vector3.up * 1.4f;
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
            if (_pivot != null && followTarget != null)
                _pivot.position = followTarget.position + Vector3.up * 1.4f;
        }

        void Awake()
        {
            if (followTarget == null)
                followTarget = transform;

            var pivotGo = new GameObject("CameraPivot");
            _pivot = pivotGo.transform;
            _pivot.position = followTarget.position + Vector3.up * 1.4f;
            _yaw = followTarget.eulerAngles.y;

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
            var thirdPerson = vcamGo.AddComponent<CinemachineThirdPersonFollow>();
            thirdPerson.CameraDistance = distance;
            thirdPerson.ShoulderOffset = new Vector3(0.4f, 0.2f, 0f);
            thirdPerson.VerticalArmLength = 0.4f;
            thirdPerson.CameraSide = 1f;
            thirdPerson.Damping = new Vector3(0.1f, 0.15f, 0.2f);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void LateUpdate()
        {
            if (followTarget == null || _pivot == null)
                return;

            if (input != null && input.LockOnPressed)
                ToggleLockOn();

            Vector2 look = input != null ? input.Look : Vector2.zero;
            bool mouseLook = Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0.01f;
            float scale = mouseLook ? mouseSensitivity : gamepadSensitivity * Time.deltaTime;
            _yaw += look.x * scale;
            _pitch -= look.y * scale;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            if (_lockTarget != null)
            {
                Vector3 toTarget = _lockTarget.position - followTarget.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.01f)
                    _yaw = Quaternion.LookRotation(toTarget).eulerAngles.y;
                if (toTarget.magnitude > CurrentLockOnReleaseDistance())
                    _lockTarget = null;
            }

            Vector3 shake = Vector3.zero;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                shake = Random.insideUnitSphere * _shakeAmplitude;
            }

            _pivot.position = followTarget.position + Vector3.up * 1.4f + shake;
            _pivot.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        float CurrentLockOnReleaseDistance()
        {
            if (_lockTarget != null)
            {
                var boss = _lockTarget.GetComponent<Game.Bosses.DuelistBossController>();
                if (boss != null)
                    return boss.LockOnReleaseDistance;
                var conductor = _lockTarget.GetComponent<Game.Bosses.ConductorBossController>();
                if (conductor != null)
                    return conductor.LockOnReleaseDistance;
                var heptarch = _lockTarget.GetComponent<Game.Bosses.HeptarchBossController>();
                if (heptarch != null)
                    return heptarch.LockOnReleaseDistance;
                var sector2 = _lockTarget.GetComponent<Game.Combat.ISector2Boss>();
                if (sector2 != null)
                    return sector2.LockOnReleaseDistance;
            }
            return lockOnRange;
        }

        void ToggleLockOn()
        {
            if (_lockTarget != null)
            {
                _lockTarget = null;
                return;
            }

            float best = lockOnRange;
            var titan = FindAnyObjectByType<Game.Bosses.ConductorBossController>();
            if (titan != null && titan.IsAlive)
                best = titan.LockOnReleaseDistance;
            var engine = FindAnyObjectByType<Game.Bosses.HeptarchBossController>();
            if (engine != null && engine.IsAlive)
                best = engine.LockOnReleaseDistance;
            Transform chosen = null;
            foreach (var dummy in FindObjectsByType<Game.Enemies.TestDummyEnemy>())
            {
                if (dummy == null || !dummy.isActiveAndEnabled || !dummy.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, dummy.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = dummy.transform;
                }
            }
            foreach (var kaede in FindObjectsByType<Game.Bosses.KaedeBossController>())
            {
                if (kaede == null || !kaede.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, kaede.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = kaede.transform;
                }
            }
            foreach (var boss in FindObjectsByType<Game.Bosses.DuelistBossController>())
            {
                if (boss == null || !boss.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, boss.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = boss.transform;
                }
            }
            foreach (var robot in FindObjectsByType<Game.Enemies.SquadRobot>())
            {
                if (robot == null || !robot.isActiveAndEnabled || !robot.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, robot.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = robot.transform;
                }
            }
            foreach (var heptarch in FindObjectsByType<Game.Bosses.HeptarchBossController>())
            {
                if (heptarch == null || !heptarch.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, heptarch.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = heptarch.transform;
                }
            }
            foreach (var behaviour in FindObjectsByType<MonoBehaviour>())
            {
                if (behaviour is Game.Combat.ISector2Boss sector2)
                    ConsiderSector2(sector2, followTarget, ref best, ref chosen);
            }
            foreach (var conductor in FindObjectsByType<Game.Bosses.ConductorBossController>())
            {
                if (conductor == null || !conductor.IsAlive)
                    continue;
                float dist = Vector3.Distance(followTarget.position, conductor.transform.position);
                if (dist < best)
                {
                    best = dist;
                    chosen = conductor.transform;
                }
            }
            _lockTarget = chosen;
        }

        static void ConsiderSector2(Game.Combat.ISector2Boss boss, Transform followTarget, ref float best, ref Transform chosen)
        {
            if (boss == null || !boss.IsAlive || followTarget == null)
                return;
            float dist = Vector3.Distance(followTarget.position, boss.Transform.position);
            if (dist >= best)
                return;
            best = dist;
            var torso = boss.Transform.Find("Torso");
            chosen = torso != null ? torso : boss.Transform;
        }
    }
}
