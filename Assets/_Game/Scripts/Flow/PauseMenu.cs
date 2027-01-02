using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.Flow
{
    /// <summary>
    /// Esc / Start pause. Resume restores time scale and the cursor lock.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        public static bool IsPaused { get; private set; }
        public static bool ConsumeResumeClick { get; private set; }

        float _savedScale = 1f;
        bool _savedCursorLocked;
        int _focus;
        bool _settings;
        int _hairIndex;

        public static void Ensure()
        {
            if (FindAnyObjectByType<PauseMenu>() != null)
                return;
            var go = new GameObject("PauseMenu");
            DontDestroyOnLoad(go);
            go.AddComponent<PauseMenu>();
        }

        public static void ForceResume()
        {
            if (!IsPaused)
                return;
            var menu = FindAnyObjectByType<PauseMenu>();
            menu?.Resume();
        }

        public static void ResetStatics()
        {
            IsPaused = false;
            ConsumeResumeClick = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLoad()
        {
            ResetStatics();
            PrinterStation.ResetStatics();
        }

        void Update()
        {
            CaptureSettings.PollHotkey();
            if (DeathScreen.IsOpen)
                return;

            if (ConsumeResumeClick && MouseReleased())
                ConsumeResumeClick = false;

            if (IsPaused && _settings)
            {
                if (MenuNav.Left())
                    _hairIndex = (_hairIndex + HairPalette.Colors.Length - 1) % HairPalette.Colors.Length;
                if (MenuNav.Right())
                    _hairIndex = (_hairIndex + 1) % HairPalette.Colors.Length;
                if (MenuNav.Confirm())
                {
                    HairPalette.Save(_hairIndex);
                    _settings = false;
                    _focus = 4;
                }
                else if (SettingsClosed())
                {
                    _settings = false;
                    _focus = 4;
                    return;
                }
            }
            else if (IsPaused)
            {
                _focus = MenuNav.Move(_focus, PauseButtonCount);
                if (MenuNav.Confirm())
                    Activate(_focus);
            }

            if (HomeBaseTravel.IsBusy)
                return;
            if (!PausePressed())
                return;
            if (PrinterStation.IsOpen && !IsPaused)
            {
                FindAnyObjectByType<PrinterStation>()?.Close();
                return;
            }
            if (IsPaused && _settings)
            {
                _settings = false;
                _focus = 4;
                return;
            }
            if (IsPaused)
                Resume();
            else
                Pause();
        }

        void OnGUI()
        {
            if (!IsPaused || DeathScreen.IsOpen)
                return;

            if (_settings)
            {
                float w = 520f;
                float h = 220f;
                var area = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
                int next = HairPicker.Draw(_hairIndex, area);
                if (next != _hairIndex)
                    _hairIndex = next;
                if (GUI.Button(new Rect(area.x + 24f, area.y + h - 48f, 180f, 32f), "Apply"))
                {
                    HairPalette.Save(_hairIndex);
                    _settings = false;
                    _focus = 4;
                }
                return;
            }

            const float width = 280f;
            float x = Screen.width * 0.5f - width * 0.5f;
            float y = Screen.height * 0.5f - 230f;
            GUI.Box(new Rect(x, y, width, 40f + PauseButtonCount * 40f), "Paused");

            var run = RunState.Instance;
            if (run != null && run.Lineup != null)
                GUI.Label(new Rect(x + 16f, y + 28f, width - 32f, 22f), "Run seed: " + run.Lineup.seed);

            DrawPauseButton(x, y + 58f, 0, "Resume");
            DrawPauseButton(x, y + 98f, 1, "Restart checkpoint");
            DrawPauseButton(x, y + 138f, 2, "Quit to title");
            DrawPauseButton(x, y + 178f, 3, "Quit game");
            DrawPauseButton(x, y + 218f, 4, "Settings");
            DrawPauseButton(x, y + 258f, 5, Game.Combat.GameFeel.ShakeEnabled ? "Shake: On" : "Shake: Off");
            DrawPauseButton(x, y + 298f, 6, Game.Player.ThirdPersonCameraRig.LegacyCamera ? "Camera: Legacy" : "Camera: New");
            DrawPauseButton(x, y + 338f, 7, Game.Player.ThirdPersonCameraRig.CorridorAutoCamera ? "Corridor camera: On" : "Corridor camera: Off");
            DrawPauseButton(x, y + 378f, 8, GraphicsLook.Label());
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            DrawPauseButton(x, y + 418f, 9, "Spawn Noa (debug)");
            DrawPauseButton(x, y + 458f, 10, CaptureSettings.HideEndingSubtitles ? "Hide ending subtitles: On" : "Hide ending subtitles: Off");
#else
            DrawPauseButton(x, y + 418f, 9, CaptureSettings.HideEndingSubtitles ? "Hide ending subtitles: On" : "Hide ending subtitles: Off");
#endif
            DrawPauseButton(x, y + 18f + (PauseButtonCount - 1) * 40f, PauseButtonCount - 1, Game.Combat.HitFeedback.ScreenFlashEnabled ? "Hit flash: On" : "Hit flash: Off");
        }

        static int PauseButtonCount
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return 12;
#else
                return 11;
#endif
            }
        }

        void DrawPauseButton(float x, float y, int index, string label)
        {
            var old = GUI.color;
            if (_focus == index)
                GUI.color = new Color(0.75f, 0.9f, 1f);
            if (GUI.Button(new Rect(x + 40f, y, 200f, 32f), label))
                Activate(index);
            GUI.color = old;
        }

        void Activate(int index)
        {
            if (index == PauseButtonCount - 1)
            {
                Game.Combat.HitFeedback.ScreenFlashEnabled = !Game.Combat.HitFeedback.ScreenFlashEnabled;
                return;
            }
            switch (index)
            {
                case 0: Resume(); break;
                case 1: RestartCheckpoint(); break;
                case 2: QuitToTitle(); break;
                case 3: GameFlow.QuitGame(); break;
                case 4:
                    _settings = true;
                    _hairIndex = HairPalette.Load();
                    break;
                case 5:
                    Game.Combat.GameFeel.ShakeEnabled = !Game.Combat.GameFeel.ShakeEnabled;
                    break;
                case 6:
                    Game.Player.ThirdPersonCameraRig.LegacyCamera = !Game.Player.ThirdPersonCameraRig.LegacyCamera;
                    break;
                case 7:
                    Game.Player.ThirdPersonCameraRig.CorridorAutoCamera = !Game.Player.ThirdPersonCameraRig.CorridorAutoCamera;
                    break;
                case 8:
                    GraphicsLook.Cycle();
                    break;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                case 9:
                    var run = RunState.Instance;
                    if (run != null && run.ChosenId != "G4")
                    {
                        Game.Greybox.Sector2FoundryBootstrap.DebugForceNoa = true;
                        Resume();
                        GameFlow.Load(GameFlow.Sector2Scene);
                    }
                    break;
                case 10:
                    CaptureSettings.ToggleEndingSubtitles();
                    break;
#else
                case 9:
                    CaptureSettings.ToggleEndingSubtitles();
                    break;
#endif
            }
        }

        void Pause()
        {
            IsPaused = true;
            _settings = false;
            _focus = 0;
            _savedScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            _savedCursorLocked = Cursor.lockState == CursorLockMode.Locked;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGameplayEnabled(false);
            FlowEvents.RaisePauseChanged(true);
        }

        void Resume()
        {
            IsPaused = false;
            ConsumeResumeClick = true;
            Time.timeScale = _savedScale > 0f ? _savedScale : 1f;
            if (_savedCursorLocked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            SetGameplayEnabled(!GearTearSequence.IsPlaying);
            FlowEvents.RaisePauseChanged(false);
        }

        void RestartCheckpoint()
        {
            var run = RunState.Ensure();
            if (run.HasReturnAnchor && SceneManager.GetActiveScene().name == GameFlow.HomeBaseScene)
            {
                HomeBaseTravel.Ensure().ReturnToRoute();
                return;
            }
            string scene = SceneManager.GetActiveScene().name;
            if (run.InRun)
                run.UseCheckpointForScene(scene);
            GameFlow.Load(scene);
        }

        void QuitToTitle()
        {
            RunState.Ensure().ClearRun();
            GameFlow.Load(GameFlow.TitleScene);
        }

        static void SetGameplayEnabled(bool enabled)
        {
            foreach (var reader in FindObjectsByType<Game.Input.GameInputReader>())
                reader.SetGameplayEnabled(enabled);
        }

        static bool PausePressed()
        {
            bool keyboard = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
            return keyboard || pad;
        }

        static bool SettingsClosed()
        {
            bool keyboard = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
            return keyboard || pad;
        }

        static bool MouseReleased()
        {
            return Mouse.current == null || !Mouse.current.leftButton.isPressed;
        }
    }
}
