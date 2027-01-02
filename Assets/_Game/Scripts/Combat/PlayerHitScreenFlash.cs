using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// One quick bright pulse over the view when the player takes a hit.
    /// Drawn behind the HUD and limited to fewer than three pulses a second.
    /// </summary>
    public class PlayerHitScreenFlash : MonoBehaviour
    {
        public const float Duration = 0.14f;
        public const float HoldSeconds = 0.03f;
        public const float PeakAlpha = 0.55f;
        public const float MinInterval = 0.35f;

        static PlayerHitScreenFlash _instance;
        float _age = Duration;
        float _sinceLast = MinInterval;
        int _startFrame;

        public static void Begin()
        {
            if (_instance == null)
            {
                var go = new GameObject("PlayerHitScreenFlash");
                _instance = go.AddComponent<PlayerHitScreenFlash>();
                _instance.useGUILayout = false;
            }
            if (_instance._sinceLast < MinInterval)
                return;
            _instance._age = 0f;
            _instance._sinceLast = 0f;
            _instance._startFrame = Time.frameCount;
        }

        public static float AlphaAt(float age)
        {
            if (age < 0f || age >= Duration)
                return 0f;
            if (age <= HoldSeconds)
                return PeakAlpha;
            float left = 1f - (age - HoldSeconds) / (Duration - HoldSeconds);
            return PeakAlpha * left * left;
        }

        void Update()
        {
            if (Time.frameCount == _startFrame)
                return;
            float dt = HitFeedback.DeltaTime;
            _age += dt;
            _sinceLast += dt;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || Game.Flow.PauseMenu.IsPaused)
                return;
            float alpha = AlphaAt(_age);
            if (alpha <= 0f)
                return;
            GUI.depth = 100;
            var previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
