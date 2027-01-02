using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// One quick burst of bright light over the view when the player takes a hit.
    /// It is strongest toward the edges and softer in the middle, where telegraphs
    /// are read. Drawn behind the HUD and limited to fewer than three bursts a second.
    /// </summary>
    public class PlayerHitScreenFlash : MonoBehaviour
    {
        public const float Duration = 0.12f;
        public const float HoldSeconds = 0.025f;
        public const float PeakAlpha = 0.7f;
        public const float HeavyPeakAlpha = 0.85f;
        /// <summary>Share of the peak that reaches the middle of the view.</summary>
        public const float CenterShare = 0.35f;
        public const float MinInterval = 0.35f;
        const int MaskSize = 64;

        static PlayerHitScreenFlash _instance;
        static Texture2D _mask;
        float _age = Duration;
        float _sinceLast = MinInterval;
        float _peak = PeakAlpha;
        int _startFrame;

        public static void Begin(bool heavy)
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
            _instance._peak = heavy ? HeavyPeakAlpha : PeakAlpha;
            _instance._startFrame = Time.frameCount;
        }

        public static float AlphaAt(float age)
        {
            return AlphaAt(age, PeakAlpha);
        }

        public static float AlphaAt(float age, float peak)
        {
            if (age < 0f || age >= Duration)
                return 0f;
            if (age <= HoldSeconds)
                return peak;
            float left = 1f - (age - HoldSeconds) / (Duration - HoldSeconds);
            return peak * left * left;
        }

        /// <summary>Strength across the view. x and y run from -1 to 1.</summary>
        public static float ShapeAt(float x, float y)
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float t = Mathf.Clamp01((radius - 0.25f) / 1.05f);
            return Mathf.Lerp(CenterShare, 1f, t * t * (3f - 2f * t));
        }

        static Texture2D Mask()
        {
            if (_mask != null)
                return _mask;
            _mask = new Texture2D(MaskSize, MaskSize, TextureFormat.RGBA32, false)
            {
                name = "PlayerHitFlashMask",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[MaskSize * MaskSize];
            for (int y = 0; y < MaskSize; y++)
            {
                for (int x = 0; x < MaskSize; x++)
                {
                    float u = (x + 0.5f) / MaskSize * 2f - 1f;
                    float v = (y + 0.5f) / MaskSize * 2f - 1f;
                    pixels[y * MaskSize + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(ShapeAt(u, v) * 255f));
                }
            }
            _mask.SetPixels32(pixels);
            _mask.Apply(false, true);
            return _mask;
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
            float alpha = AlphaAt(_age, _peak);
            if (alpha <= 0f)
                return;
            GUI.depth = 100;
            var previous = GUI.color;
            GUI.color = new Color(1f, 0.98f, 0.94f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Mask(), ScaleMode.StretchToFill, true);
            GUI.color = previous;
        }
    }
}
