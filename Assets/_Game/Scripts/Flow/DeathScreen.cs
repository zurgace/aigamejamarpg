using Game.Bosses;
using Game.Player;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Death card. Retry returns control in place.
    /// </summary>
    public class DeathScreen : MonoBehaviour
    {
        static DeathScreen _instance;
        ThirdPersonPlayerController _motor;
        float _shownAt;
        string _body = "";

        public static bool IsOpen => _instance != null && _instance._motor != null;

        public static void Show(ThirdPersonPlayerController motor)
        {
            if (motor == null)
                return;
            Ensure();
            if (_instance._motor == motor)
                return;
            _instance._motor = motor;
            _instance._shownAt = Time.unscaledTime;
            _instance._body = _instance.BuildBody();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        static void Ensure()
        {
            if (_instance != null)
                return;
            var go = new GameObject("DeathScreen");
            _instance = go.AddComponent<DeathScreen>();
        }

        void Update()
        {
            if (_motor == null || Time.unscaledTime < _shownAt + 0.5f)
                return;
            if (MenuNav.Confirm())
                Retry();
        }

        void OnGUI()
        {
            if (_motor == null || Time.unscaledTime < _shownAt + 0.5f)
                return;
            float w = 460f;
            float h = 220f;
            var rect = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
            GUI.Box(rect, "Defeated");
            GUI.Label(new Rect(rect.x + 24f, rect.y + 40f, w - 48f, 110f), _body);
            if (GUI.Button(new Rect(rect.x + 24f, rect.y + h - 52f, 160f, 32f), "Retry"))
                Retry();
        }

        void Retry()
        {
            var motor = _motor;
            _motor = null;
            PauseMenu.ForceResume();
            Time.timeScale = 1f;
            motor?.RetryNow();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        string BuildBody()
        {
            var kaede = FindAnyObjectByType<KaedeBossController>();
            if (kaede != null && kaede.IsAlive)
                return kaede.DisplayName + "\nPhase " + kaede.Phase + "\nHP left " + kaede.Hp.ToString("0") + " / " + kaede.MaxHp.ToString("0");
            var duelist = FindAnyObjectByType<DuelistBossController>();
            if (duelist != null && duelist.IsAlive)
                return duelist.DisplayName + "\nPhase " + duelist.Phase + "\nHP left " + duelist.Hp.ToString("0") + " / " + duelist.MaxHp.ToString("0");
            var sector2 = Game.Combat.Sector2BossLookup.Find();
            if (sector2 != null && sector2.IsAlive)
                return sector2.DisplayName + "\nPhase " + sector2.Phase + "\nHP left " + sector2.Hp.ToString("0") + " / " + sector2.MaxHp.ToString("0");
            var conductor = FindAnyObjectByType<ConductorBossController>();
            if (conductor != null && conductor.IsAlive)
                return conductor.DisplayName + "\nPhase " + conductor.Phase + "\nHP left " + conductor.Hp.ToString("0") + " / " + conductor.MaxHp.ToString("0");
            var heptarch = FindAnyObjectByType<HeptarchBossController>();
            if (heptarch != null && heptarch.IsAlive)
                return "Heptarch Engine\nPhase " + heptarch.Phase + "\nHP left " + heptarch.Hp.ToString("0") + " / " + heptarch.MaxHp.ToString("0");
            var run = RunState.Instance;
            string checkpoint = run != null ? run.CheckpointId : "checkpoint";
            return "Checkpoint " + checkpoint;
        }
    }
}
