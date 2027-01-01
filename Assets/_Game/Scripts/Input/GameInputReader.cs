using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
    /// <summary>
    /// Keyboard/mouse and gamepad bindings built with the Input System.
    /// Created in code so the prototype does not depend on a generated wrapper.
    /// </summary>
    public class GameInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool DashPressed { get; private set; }
        public bool DashHeld { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool LightPressed { get; private set; }
        public bool HeavyPressed { get; private set; }
        public bool HeavyHeld { get; private set; }
        public bool HeavyReleased { get; private set; }
        public bool ParryPressed { get; private set; }
        public bool ParryHeld { get; private set; }
        public bool DeathblowPressed { get; private set; }
        public bool LockOnPressed { get; private set; }
        public bool QuickDrawPressed { get; private set; }
        public bool Ability1Pressed { get; private set; }
        public bool Ability2Pressed { get; private set; }
        public bool Ability3Pressed { get; private set; }

        InputAction _move;
        InputAction _look;
        InputAction _jump;
        InputAction _dash;
        InputAction _sprint;
        InputAction _light;
        InputAction _heavy;
        InputAction _parry;
        InputAction _deathblow;
        InputAction _lockOn;
        InputAction _quickDraw;
        InputAction _ability1;
        InputAction _ability2;
        InputAction _ability3;

        void Awake()
        {
            BuildActions();
        }

        void OnEnable()
        {
            EnableAll();
        }

        void OnDisable()
        {
            DisableAll();
        }

        void OnDestroy()
        {
            DisposeAll();
        }

        public void SetGameplayEnabled(bool enabled)
        {
            if (enabled)
                EnableAll();
            else
                DisableAll();
            if (!enabled)
                ClearFrame();
        }

        void ClearFrame()
        {
            Move = Vector2.zero;
            Look = Vector2.zero;
            JumpPressed = false;
            JumpHeld = false;
            DashPressed = false;
            DashHeld = false;
            SprintHeld = false;
            LightPressed = false;
            HeavyPressed = false;
            HeavyHeld = false;
            HeavyReleased = false;
            ParryPressed = false;
            ParryHeld = false;
            DeathblowPressed = false;
            LockOnPressed = false;
            QuickDrawPressed = false;
            Ability1Pressed = false;
            Ability2Pressed = false;
            Ability3Pressed = false;
        }

        void Update()
        {
            if (Game.Flow.PauseMenu.IsPaused || Game.Flow.PauseMenu.ConsumeResumeClick || Game.Flow.PrinterStation.IsOpen)
            {
                ClearFrame();
                return;
            }

            Move = _move.ReadValue<Vector2>();
            Look = _look.ReadValue<Vector2>();
            JumpPressed = _jump.WasPressedThisFrame();
            JumpHeld = _jump.IsPressed();
            DashPressed = _dash.WasPressedThisFrame();
            DashHeld = _dash.IsPressed();
            SprintHeld = _sprint.IsPressed();
            LightPressed = _light.WasPressedThisFrame();
            HeavyPressed = _heavy.WasPressedThisFrame();
            HeavyHeld = _heavy.IsPressed();
            HeavyReleased = _heavy.WasReleasedThisFrame();
            ParryPressed = _parry.WasPressedThisFrame();
            ParryHeld = _parry.IsPressed();
            DeathblowPressed = _deathblow.WasPressedThisFrame();
            LockOnPressed = _lockOn.WasPressedThisFrame();
            QuickDrawPressed = _quickDraw.WasPressedThisFrame();
            Ability1Pressed = _ability1.WasPressedThisFrame();
            Ability2Pressed = _ability2.WasPressedThisFrame();
            Ability3Pressed = _ability3.WasPressedThisFrame();
        }

        void BuildActions()
        {
            _move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _move.AddBinding("<Gamepad>/leftStick");

            _look = new InputAction("Look", InputActionType.Value, expectedControlType: "Vector2");
            _look.AddBinding("<Mouse>/delta");
            _look.AddBinding("<Gamepad>/rightStick");

            _jump = Button("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            _dash = Button("Dash", "<Keyboard>/leftShift", "<Gamepad>/buttonEast");
            _sprint = Button("Sprint", "<Keyboard>/leftCtrl", "<Gamepad>/leftStickPress");
            _light = Button("Light", "<Mouse>/leftButton", "<Gamepad>/buttonWest");
            _heavy = Button("Heavy", "<Mouse>/rightButton", "<Gamepad>/buttonNorth");

            _parry = new InputAction("Parry", InputActionType.Button);
            _parry.AddBinding("<Keyboard>/q");
            _parry.AddBinding("<Mouse>/backButton");
            _parry.AddBinding("<Gamepad>/leftShoulder");

            _deathblow = Button("Deathblow", "<Keyboard>/e", "<Gamepad>/rightShoulder");

            _lockOn = new InputAction("LockOn", InputActionType.Button);
            _lockOn.AddBinding("<Mouse>/middleButton");
            _lockOn.AddBinding("<Gamepad>/rightStickPress");

            _quickDraw = Button("QuickDraw", "<Keyboard>/v", "<Gamepad>/dpad/right");
            _ability1 = Button("Ability1", "<Keyboard>/f", "<Gamepad>/rightTrigger");
            _ability2 = Button("Ability2", "<Keyboard>/r", "<Gamepad>/leftTrigger");
            _ability3 = Button("Ability3", "<Keyboard>/c", "<Gamepad>/dpad/down");
        }

        static InputAction Button(string name, string keyboardOrMouse, string gamepad)
        {
            var action = new InputAction(name, InputActionType.Button);
            action.AddBinding(keyboardOrMouse);
            action.AddBinding(gamepad);
            return action;
        }

        void EnableAll()
        {
            _move?.Enable();
            _look?.Enable();
            _jump?.Enable();
            _dash?.Enable();
            _sprint?.Enable();
            _light?.Enable();
            _heavy?.Enable();
            _parry?.Enable();
            _deathblow?.Enable();
            _lockOn?.Enable();
            _quickDraw?.Enable();
            _ability1?.Enable();
            _ability2?.Enable();
            _ability3?.Enable();
        }

        void DisableAll()
        {
            _move?.Disable();
            _look?.Disable();
            _jump?.Disable();
            _dash?.Disable();
            _sprint?.Disable();
            _light?.Disable();
            _heavy?.Disable();
            _parry?.Disable();
            _deathblow?.Disable();
            _lockOn?.Disable();
            _quickDraw?.Disable();
            _ability1?.Disable();
            _ability2?.Disable();
            _ability3?.Disable();
        }

        void DisposeAll()
        {
            _move?.Dispose();
            _look?.Dispose();
            _jump?.Dispose();
            _dash?.Dispose();
            _sprint?.Dispose();
            _light?.Dispose();
            _heavy?.Dispose();
            _parry?.Dispose();
            _deathblow?.Dispose();
            _lockOn?.Dispose();
            _quickDraw?.Dispose();
            _ability1?.Dispose();
            _ability2?.Dispose();
            _ability3?.Dispose();
        }
    }
}
