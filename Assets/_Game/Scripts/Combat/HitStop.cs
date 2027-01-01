using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Real-time hit-stop. Overlapping requests keep the longest remaining duration.
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        static HitStop _instance;
        float _remaining;
        float _savedScale = 1f;

        public static void Pulse(float seconds)
        {
            if (seconds <= 0f)
                return;
            Ensure();
            if (_instance._remaining <= 0f)
                _instance._savedScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            _instance._remaining = Mathf.Max(_instance._remaining, seconds);
            Time.timeScale = 0f;
        }

        static void Ensure()
        {
            if (_instance != null)
                return;
            var existing = FindAnyObjectByType<HitStop>();
            if (existing != null)
            {
                _instance = existing;
                return;
            }
            var go = new GameObject("HitStop");
            _instance = go.AddComponent<HitStop>();
        }

        void Update()
        {
            if (_remaining <= 0f)
                return;
            _remaining -= Time.unscaledDeltaTime;
            if (_remaining <= 0f)
            {
                _remaining = 0f;
                if (!Game.Flow.PauseMenu.IsPaused)
                    Time.timeScale = _savedScale;
            }
        }
    }
}
