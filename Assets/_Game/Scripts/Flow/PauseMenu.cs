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

        float _savedScale = 1f;
        bool _savedCursorLocked;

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

        void Update()
        {
            if (!PausePressed())
                return;
            if (IsPaused)
                Resume();
            else
                Pause();
        }

        void OnGUI()
        {
            if (!IsPaused)
                return;

            const float width = 280f;
            float x = Screen.width * 0.5f - width * 0.5f;
            float y = Screen.height * 0.5f - 130f;
            GUI.Box(new Rect(x, y, width, 260f), "Paused");

            var run = RunState.Instance;
            if (run != null && run.Lineup != null)
                GUI.Label(new Rect(x + 16f, y + 28f, width - 32f, 22f), "Run seed: " + run.Lineup.seed);

            if (GUI.Button(new Rect(x + 40f, y + 58f, 200f, 32f), "Resume"))
                Resume();
            if (GUI.Button(new Rect(x + 40f, y + 98f, 200f, 32f), "Restart checkpoint"))
                RestartCheckpoint();
            if (GUI.Button(new Rect(x + 40f, y + 138f, 200f, 32f), "Quit to title"))
                QuitToTitle();
            if (GUI.Button(new Rect(x + 40f, y + 178f, 200f, 32f), "Quit game"))
                GameFlow.QuitGame();
        }

        void Pause()
        {
            IsPaused = true;
            _savedScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            _savedCursorLocked = Cursor.lockState == CursorLockMode.Locked;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            FlowEvents.RaisePauseChanged(true);
        }

        void Resume()
        {
            IsPaused = false;
            Time.timeScale = _savedScale > 0f ? _savedScale : 1f;
            if (_savedCursorLocked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            FlowEvents.RaisePauseChanged(false);
        }

        void RestartCheckpoint()
        {
            var run = RunState.Ensure();
            string scene = run.InRun ? run.CheckpointScene : SceneManager.GetActiveScene().name;
            GameFlow.Load(scene);
        }

        void QuitToTitle()
        {
            RunState.Ensure().ClearRun();
            GameFlow.Load(GameFlow.TitleScene);
        }

        static bool PausePressed()
        {
            bool keyboard = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
            return keyboard || pad;
        }
    }
}
