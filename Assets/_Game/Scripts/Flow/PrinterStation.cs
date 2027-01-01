using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Flow
{
    /// <summary>
    /// Reusable printer. Sector 1 places it at the K1 standing spot.
    /// </summary>
    public class PrinterStation : MonoBehaviour
    {
        public static bool BlocksCombatInput { get; private set; }
        public static bool IsOpen { get; private set; }

        public string printerId = "sector1_k1";
        public Transform standingSpot;
        public float interactionRadius = 2f;
        public bool useFixedUiCamera;
        public Vector3 uiCameraPosition;
        public Vector3 uiCameraLookAt;

        static readonly string[] Ids = { "tempered_edge", "posture_breaker", "reinforced_plating", "twin_thrusters" };
        static readonly string[] Names = { "Tempered Edge", "Posture Breaker", "Reinforced Plating", "Twin Thrusters" };
        static readonly string[] Details =
        {
            "+10% attack damage",
            "+10% posture damage dealt",
            "+20 max HP",
            "+1 air dash charge. Salvaged from the Sector 1 boss."
        };
        static readonly int[] MaxLevels = { 3, 3, 3, 1 };

        bool _open;
        int _selected;
        float _printLeft;
        string _printingId;
        string _denyMessage;
        Camera _uiCamera;
        Camera _gameCamera;
        Transform _player;
        bool _inRange;

        public static void ResetStatics()
        {
            BlocksCombatInput = false;
            IsOpen = false;
        }

        public static void FinishOrClearPending()
        {
            var run = RunState.Instance;
            if (run != null && !string.IsNullOrEmpty(run.PendingUpgradeId))
                run.CompletePendingUpgrade();
        }

        public static PrinterStation Create(string id, Vector3 printerPosition, Vector3 standing, int sector)
        {
            var root = new GameObject("PrinterStation");
            var station = root.AddComponent<PrinterStation>();
            station.printerId = id;
            station.BuildVisual(printerPosition, sector);
            var spot = new GameObject("PrinterStand");
            spot.transform.position = standing;
            station.standingSpot = spot.transform;
            return station;
        }

        void BuildVisual(Vector3 position, int sector)
        {
            Color wall = sector == 3 ? new Color(0.11f, 0.16f, 0.29f) : new Color(0.78f, 0.80f, 0.82f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Printer";
            body.transform.SetParent(transform, false);
            body.transform.position = position + Vector3.up * 3f;
            body.transform.localScale = new Vector3(4f, 6f, 4f);
            body.GetComponent<Renderer>().material.color = wall;
            var glow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glow.name = "PrinterGlow";
            glow.transform.SetParent(transform, false);
            glow.transform.position = position + Vector3.up * 1.2f;
            glow.transform.localScale = new Vector3(2.2f, 0.2f, 2.2f);
            glow.GetComponent<Renderer>().material.color = new Color(0.13f, 0.78f, 0.85f);
            glow.GetComponent<Collider>().isTrigger = true;
        }

        void Update()
        {
            if (_player == null)
            {
                var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
                if (motor != null)
                    _player = motor.transform;
            }

            bool inRange = _player != null && standingSpot != null &&
                HorizontalDistance(_player.position, standingSpot.position) <= interactionRadius;
            BlocksCombatInput = _open;
            _inRange = inRange;

            if (PauseMenu.IsPaused)
                return;

            if (_printLeft > 0f)
            {
                _printLeft -= Time.unscaledDeltaTime;
                if (SkipPrint() || _printLeft <= 0f)
                    FinishPrint();
                return;
            }

            if (_open && !inRange)
            {
                Close();
                return;
            }

            if (!_open && inRange && InteractPressed())
                Open();
            else if (_open && ClosePressed())
                Close();

            if (_open)
            {
                _selected = MenuNav.Move(_selected, Ids.Length);
                if (MenuNav.Confirm())
                    TryPrint();
            }
        }

        static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }

        void OnGUI()
        {
            if (PauseMenu.IsPaused)
                return;

            if (!_open)
            {
                if (_inRange && !_open)
                    GUI.Label(new Rect(Screen.width * 0.5f - 140f, Screen.height * 0.78f, 280f, 24f), "E / RB  —  Printer");
                return;
            }

            var run = RunState.Ensure();
            GUI.Box(new Rect(40, 40, 520, 420), "3D Printer");
            GUI.Label(new Rect(60, 68, 460, 22), "Lv " + run.Level + "   XP " + run.Xp + "   Refinement charges " + run.RefinementCharges);
            for (int i = 0; i < Ids.Length; i++)
            {
                int level = run.UpgradeLevel(Ids[i]);
                string lockText = Ids[i] == "twin_thrusters" && !run.Sector1Blueprint ? "  locked" : "";
                string label = Names[i] + "  " + level + "/" + MaxLevels[i] + lockText;
                var old = GUI.color;
                if (_selected == i)
                    GUI.color = new Color(0.75f, 0.9f, 1f);
                if (GUI.Button(new Rect(60, 100 + i * 36, 300, 32), label))
                    _selected = i;
                GUI.color = old;
            }

            GUI.Label(new Rect(60, 250, 460, 40), Details[_selected]);
            int shownLevel = run.UpgradeLevel(Ids[_selected]);
            string costLabel = shownLevel >= MaxLevels[_selected] ? "Maxed" : run.RefinementCharges > 0 ? "Free" : "Needs a charge";
            GUI.Label(new Rect(60, 290, 300, 22), costLabel);
            if (_printLeft > 0f)
                GUI.Label(new Rect(60, 320, 300, 22), "Printing...");
            if (!string.IsNullOrEmpty(_denyMessage))
                GUI.Label(new Rect(60, 340, 420, 22), _denyMessage);
            if (GUI.Button(new Rect(60, 360, 140, 32), "Print"))
                TryPrint();
            if (GUI.Button(new Rect(220, 360, 140, 32), "Close"))
                Close();
        }

        void Open()
        {
            if (PauseMenu.IsPaused)
                return;
            _open = true;
            IsOpen = true;
            _selected = 0;
            _denyMessage = null;
            FlowEvents.RaisePrinterOpened(printerId);
            SetGameplayEnabled(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            EnsureUiCamera();
        }

        public void Close()
        {
            if (!_open)
                return;
            _open = false;
            IsOpen = false;
            FlowEvents.RaisePrinterClosed(printerId);
            if (_uiCamera != null)
                _uiCamera.enabled = false;
            if (_gameCamera != null)
                _gameCamera.enabled = true;
            if (!PauseMenu.IsPaused)
            {
                SetGameplayEnabled(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void OnDestroy()
        {
            if (_printLeft > 0f)
                FinishPrint();
            if (_open)
                ResetStatics();
        }

        static void SetGameplayEnabled(bool enabled)
        {
            foreach (var reader in FindObjectsByType<Game.Input.GameInputReader>())
                reader.SetGameplayEnabled(enabled);
        }

        void TryPrint()
        {
            if (_printLeft > 0f)
                return;
            var run = RunState.Ensure();
            string id = Ids[_selected];
            int level = run.UpgradeLevel(id);
            bool locked = id == "twin_thrusters" && !run.Sector1Blueprint;
            if (locked)
            {
                _denyMessage = "Twin Thrusters is locked.";
                FlowEvents.RaisePrinterPurchaseDenied(id);
                return;
            }
            if (level >= MaxLevels[_selected])
            {
                _denyMessage = "That upgrade is already maxed.";
                FlowEvents.RaisePrinterPurchaseDenied(id);
                return;
            }
            if (!run.TrySpendRefinementCharge())
            {
                _denyMessage = "No refinement charges. Defeat a sector boss to earn one.";
                FlowEvents.RaisePrinterPurchaseDenied(id);
                return;
            }

            _denyMessage = null;
            FlowEvents.RaisePrinterPurchaseAccepted(id);
            FlowEvents.RaisePrinterStarted(id);
            _printingId = id;
            run.BeginPendingUpgrade(id);
            _printLeft = 2f;
        }

        void FinishPrint()
        {
            var run = RunState.Ensure();
            run.CompletePendingUpgrade();
            var player = _player != null ? _player.gameObject : null;
            if (player != null)
            {
                var freshCombat = Game.Data.GameAssets.Combat();
                var freshMove = Game.Data.GameAssets.Movement();
                UpgradeApplier.Apply(player, freshCombat, freshMove);
                player.GetComponent<ThirdPersonPlayerController>()?.Configure(freshMove, FindAnyObjectByType<ThirdPersonCameraRig>()?.Pivot);
            }
            FlowEvents.RaisePrinterCompleted(_printingId);
            _printLeft = 0f;
            _printingId = null;
        }

        void EnsureUiCamera()
        {
            _gameCamera = Camera.main;
            if (_uiCamera == null)
            {
                var go = new GameObject("PrinterUiCamera");
                _uiCamera = go.AddComponent<Camera>();
                _uiCamera.fieldOfView = 55f;
            }
            if (useFixedUiCamera)
            {
                _uiCamera.transform.position = uiCameraPosition;
                _uiCamera.transform.LookAt(uiCameraLookAt);
            }
            else
            {
                Vector3 origin = standingSpot != null ? standingSpot.position : transform.position;
                _uiCamera.transform.position = origin + new Vector3(4f, 2f, 3f);
                _uiCamera.transform.LookAt(origin + new Vector3(-1.2f, 1.4f, 0f));
            }
            _uiCamera.enabled = true;
            if (_gameCamera != null)
                _gameCamera.enabled = false;
        }

        static int NextCost(string id, int level)
        {
            if (id == "twin_thrusters")
                return level >= 1 ? 0 : 60;
            if (level >= 3)
                return 0;
            return level == 0 ? 30 : level == 1 ? 50 : 80;
        }

        static bool InteractPressed()
        {
            bool key = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame;
            return key || pad;
        }

        static bool ClosePressed()
        {
            bool key = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            return key;
        }

        static bool SkipPrint()
        {
            bool key = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
            return key || pad;
        }
    }
}
