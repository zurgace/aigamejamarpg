using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    /// <summary>
    /// Optional printer link to the home base and a one-button return to the route.
    /// </summary>
    public class HomeBaseTravel : MonoBehaviour
    {
        enum Phase { Idle, FadingOut, Loading, FadingIn }

        public static bool IsReturning { get; private set; }
        public static bool IsBusy => InstanceBusy();
        public static bool EatInteract
        {
            get
            {
                var travel = FindAnyObjectByType<HomeBaseTravel>();
                return travel != null && travel._eatInteract;
            }
        }

        static bool InstanceBusy()
        {
            var travel = FindAnyObjectByType<HomeBaseTravel>();
            return travel != null && travel._phase != Phase.Idle;
        }

        static readonly string[] Linked =
        {
            "sector2_preboss",
            "sector2_postboss",
            "sector3_postboss",
            "sector4_postboss",
            "final_approach",
            "s1_rest",
            "s2_rest",
            "s3_rest"
        };

        Phase _phase = Phase.Idle;
        float _fade;
        float _loadStarted;
        string _destination;
        bool _goingHome;
        string _message;
        float _messageUntil;
        bool _eatInteract;
        int _fallbackRetries;

        public static HomeBaseTravel Ensure()
        {
            var existing = FindAnyObjectByType<HomeBaseTravel>();
            if (existing != null)
                return existing;
            var go = new GameObject("HomeBaseTravel");
            DontDestroyOnLoad(go);
            return go.AddComponent<HomeBaseTravel>();
        }

        public static bool IsLinked(string printerId)
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || string.IsNullOrEmpty(printerId))
                return false;
            bool listed = false;
            for (int i = 0; i < Linked.Length; i++)
            {
                if (Linked[i] == printerId)
                    listed = true;
            }
            if (!listed)
                return false;
            if (printerId == "sector2_preboss")
                return run.SectorDefeated("sector1");
            if (printerId == "sector2_postboss")
                return run.SectorDefeated("sector2");
            if (printerId == "sector4_postboss")
                return run.Sector4Enabled && run.SectorDefeated("sector4");
            if (printerId == "sector3_postboss")
                return run.SectorDefeated("sector3");
            return true;
        }

        public void GoToBase(PrinterStation station)
        {
            if (_phase != Phase.Idle || station == null)
                return;
            var run = RunState.Ensure();
            var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
            var vitals = motor != null ? motor.GetComponent<PlayerVitals>() : null;
            if (!run.InRun || motor == null || vitals == null || !vitals.IsAlive)
                return;
            if (GearTearSequence.IsPlaying || DeathScreen.IsOpen || PauseMenu.IsPaused)
                return;
            if (BossFightNearby(motor.transform) || Game.Enemies.SquadTrigger.AnyEncounterActive())
            {
                Game.UI.CombatHud.ShowPrompt("Can't link to base during combat");
                Show("Can't link to base during combat");
                return;
            }
            if (!Application.CanStreamedLevelBeLoaded(GameFlow.HomeBaseScene))
            {
                Show("Home base scene is missing.");
                return;
            }

            PlayerResources.ClearTraversalFlags();
            PrinterStation.FinishOrClearPending();
            station.Close();
            var combat = motor.GetComponent<KatanaCombatController>();
            Vector3 pos = motor.transform.position;
            if (!motor.IsGrounded && station.standingSpot != null)
                pos = station.standingSpot.position;
            run.SaveReturnAnchor(
                SceneManager.GetActiveScene().name,
                station.printerId,
                pos,
                motor.transform.rotation,
                FindAnyObjectByType<ThirdPersonCameraRig>() != null ? FindAnyObjectByType<ThirdPersonCameraRig>().Yaw : motor.transform.eulerAngles.y,
                run.CheckpointId,
                run.CheckpointScene,
                run.CheckpointPosition,
                motor.SpawnPosition,
                vitals.Hp,
                vitals.Posture,
                vitals.Focus,
                vitals.CurseStacks,
                combat != null ? combat.QuickDrawCooldown : 0f,
                combat != null ? combat.PistonCooldown : 0f,
                combat != null ? combat.LanternCooldown : 0f);
            BeginLoad(GameFlow.HomeBaseScene, true);
        }

        public void ReturnToRoute()
        {
            if (_phase != Phase.Idle)
                return;
            var run = RunState.Ensure();
            string scene = run.HasReturnAnchor ? run.ReturnScene : run.CheckpointScene;
            if (string.IsNullOrEmpty(scene) || !Application.CanStreamedLevelBeLoaded(scene))
            {
                Show("Return scene is missing.");
                return;
            }
            if (run.HasReturnAnchor)
                run.RestoreCheckpoint(run.ReturnCheckpointId, run.ReturnCheckpointScene, run.ReturnCheckpointPosition);
            PrinterStation.FinishOrClearPending();
            var station = FindAnyObjectByType<PrinterStation>();
            station?.Close();
            BeginLoad(scene, false);
        }

        void BeginLoad(string scene, bool goingHome)
        {
            _goingHome = goingHome;
            _destination = scene;
            _fallbackRetries = 0;
            _phase = Phase.FadingOut;
            _fade = 0f;
            IsReturning = !goingHome;
            SetGameplay(false);
        }

        void Update()
        {
            if (_eatInteract && !InteractHeld())
                _eatInteract = false;
            if (_phase == Phase.Idle)
            {
                TickReturnPad();
                return;
            }

            float dt = Time.unscaledDeltaTime;
            if (_phase == Phase.FadingOut)
            {
                _fade += dt / 0.35f;
                if (_fade < 1f)
                    return;
                _phase = Phase.Loading;
                _loadStarted = Time.unscaledTime;
                GameFlow.Load(_destination);
                return;
            }

            if (_phase == Phase.Loading)
            {
                if (SceneManager.GetActiveScene().name != _destination)
                {
                    if (Time.unscaledTime - _loadStarted > 10f)
                        FailLoad();
                    return;
                }
                var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
                if (motor == null)
                {
                    if (Time.unscaledTime - _loadStarted > 10f)
                        FailLoad();
                    return;
                }
                PlaceArrival(motor);
                _phase = Phase.FadingIn;
                _fade = 1f;
                return;
            }

            if (_phase == Phase.FadingIn)
            {
                _fade -= dt / 0.35f;
                if (_fade > 0f)
                    return;
                _phase = Phase.Idle;
                IsReturning = false;
                RestoreControl();
            }
        }

        void PlaceArrival(ThirdPersonPlayerController motor)
        {
            var run = RunState.Ensure();
            var vitals = motor.GetComponent<PlayerVitals>();
            var combat = motor.GetComponent<KatanaCombatController>();
            Vector3 pos = _goingHome ? new Vector3(0f, 0.9f, 4f) : run.ReturnPosition;
            var controller = motor.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;
            motor.transform.SetPositionAndRotation(pos, _goingHome ? Quaternion.identity : run.ReturnRotation);
            if (controller != null)
                controller.enabled = true;
            motor.ClearVelocity();
            if (!_goingHome)
            {
                run.RestoreCheckpoint(run.ReturnCheckpointId, run.ReturnCheckpointScene, run.ReturnCheckpointPosition);
                motor.SetCheckpoint(run.ReturnSpawnPosition);
            }
            if (vitals != null && run.HasReturnAnchor)
                vitals.RestoreTravelState(run.ReturnHp, run.ReturnPosture, run.ReturnFocus, run.ReturnCurse);
            if (_goingHome)
            {
                vitals?.Heal(vitals.MaxHp);
                motor.GetComponent<PlayerResources>()?.RefillAll();
            }
            combat?.RestoreCooldowns(run.ReturnQuickDrawCooldown, run.ReturnPistonCooldown, run.ReturnLanternCooldown);
            var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            rig?.ResetForRetry();
            if (!_goingHome && rig != null)
                rig.SetYaw(run.ReturnCameraYaw);
            if (!_goingHome)
                run.ClearReturnAnchor();
            _eatInteract = true;
        }

        void FailLoad()
        {
            var run = RunState.Ensure();
            string fallback = _goingHome && run.HasReturnAnchor ? run.ReturnScene : (run.HasReturnAnchor ? run.ReturnCheckpointScene : run.CheckpointScene);
            if (_fallbackRetries < 3 && !string.IsNullOrEmpty(fallback) && Application.CanStreamedLevelBeLoaded(fallback))
            {
                _fallbackRetries++;
                _destination = fallback;
                _goingHome = false;
                IsReturning = true;
                _loadStarted = Time.unscaledTime;
                GameFlow.Load(fallback);
                _phase = Phase.Loading;
                return;
            }
            RestoreAtSavedPrinter(run);
            _phase = Phase.Idle;
            IsReturning = false;
            RestoreControl();
            Show("Travel failed.");
            Debug.LogWarning("Home base travel failed after 3 retries. Restored the player at the saved printer.");
        }

        static void RestoreAtSavedPrinter(RunState run)
        {
            if (run == null || !run.HasReturnAnchor)
                return;
            string loaded = SceneManager.GetActiveScene().name;
            bool atPrinterScene = loaded == run.ReturnScene;
            bool atCheckpointScene = loaded == run.ReturnCheckpointScene || loaded == run.CheckpointScene;
            var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (motor != null && (atPrinterScene || atCheckpointScene))
            {
                Vector3 pos = atPrinterScene ? run.ReturnPosition : run.ReturnCheckpointPosition;
                Quaternion rot = atPrinterScene ? run.ReturnRotation : motor.transform.rotation;
                var controller = motor.GetComponent<CharacterController>();
                if (controller != null)
                    controller.enabled = false;
                motor.transform.SetPositionAndRotation(pos, rot);
                if (controller != null)
                    controller.enabled = true;
                motor.ClearVelocity();
                run.RestoreCheckpoint(run.ReturnCheckpointId, run.ReturnCheckpointScene, run.ReturnCheckpointPosition);
                motor.SetCheckpoint(run.ReturnSpawnPosition);
                var vitals = motor.GetComponent<PlayerVitals>();
                vitals?.RestoreTravelState(run.ReturnHp, run.ReturnPosture, run.ReturnFocus, run.ReturnCurse);
                motor.GetComponent<KatanaCombatController>()?.RestoreCooldowns(run.ReturnQuickDrawCooldown, run.ReturnPistonCooldown, run.ReturnLanternCooldown);
            }
            run.ClearReturnAnchor();
        }

        void TickReturnPad()
        {
            var run = RunState.Instance;
            if (run == null || !run.HasReturnAnchor)
                return;
            if (SceneManager.GetActiveScene().name != GameFlow.HomeBaseScene)
                return;
            var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (motor == null)
                return;
            bool nearPad = Vector3.Distance(motor.transform.position, new Vector3(4f, 0f, 13f)) <= 2f;
            bool nearArrival = Vector3.Distance(motor.transform.position, new Vector3(0f, 0.9f, 4f)) <= 2f;
            if ((nearPad || nearArrival) && !_eatInteract && ReturnPressed())
                ReturnToRoute();
        }

        static bool InteractHeld()
        {
            bool key = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.isPressed;
            bool pad = UnityEngine.InputSystem.Gamepad.current != null && UnityEngine.InputSystem.Gamepad.current.rightShoulder.isPressed;
            return key || pad;
        }

        static bool BossFightNearby(Transform player)
        {
            if (player == null)
                return false;
            foreach (var boss in FindObjectsByType<MonoBehaviour>())
            {
                if (boss == null)
                    continue;
                string type = boss.GetType().Name;
                if (type.IndexOf("BossController", System.StringComparison.Ordinal) < 0)
                    continue;
                var alive = boss.GetType().GetProperty("IsAlive");
                if (alive == null || !(bool)alive.GetValue(boss))
                    continue;
                if (Vector3.Distance(player.position, boss.transform.position) < 28f)
                    return true;
            }
            return false;
        }

        static bool ReturnPressed()
        {
            bool key = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;
            bool pad = UnityEngine.InputSystem.Gamepad.current != null && UnityEngine.InputSystem.Gamepad.current.rightShoulder.wasPressedThisFrame;
            return key || pad;
        }

        void OnGUI()
        {
            if (_phase != Phase.Idle || _fade > 0f)
            {
                var old = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(_phase == Phase.FadingIn ? _fade : Mathf.Max(_fade, _phase == Phase.Idle ? 0f : 1f)));
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = old;
            }
            if (!string.IsNullOrEmpty(_message) && Time.unscaledTime < _messageUntil)
                GUI.Label(new Rect(Screen.width * 0.5f - 160f, 40f, 320f, 24f), _message);
            var run = RunState.Instance;
            if (run != null && run.HasReturnAnchor && SceneManager.GetActiveScene().name == GameFlow.HomeBaseScene && _phase == Phase.Idle)
                GUI.Label(new Rect(Screen.width * 0.5f - 180f, Screen.height * 0.7f, 360f, 24f), "E / RB  —  Return to route");
        }

        void Show(string text)
        {
            _message = text;
            _messageUntil = Time.unscaledTime + 2f;
        }

        static void SetGameplay(bool enabled)
        {
            foreach (var reader in FindObjectsByType<Game.Input.GameInputReader>())
                reader.SetGameplayEnabled(enabled);
        }

        static void RestoreControl()
        {
            Time.timeScale = 1f;
            PrinterStation.ResetStatics();
            SetGameplay(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
