using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Fixed 60 Hz gameplay clock for hitboxes, parry windows and attack phases.
    /// Movement can still run on the render frame; combat evaluation uses these steps.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class CombatClock : MonoBehaviour
    {
        public const float StepSeconds = 1f / 60f;
        public const int MaxStepsPerFrame = 4;

        public static int StepsThisFrame { get; private set; }
        public static int FrameIndex { get; private set; }

        float _accumulator;

        public static CombatClock Ensure()
        {
            var existing = FindAnyObjectByType<CombatClock>();
            if (existing != null)
                return existing;
            var go = new GameObject("CombatClock");
            return go.AddComponent<CombatClock>();
        }

        void Update()
        {
            _accumulator += Time.deltaTime;
            int steps = 0;
            while (_accumulator >= StepSeconds && steps < MaxStepsPerFrame)
            {
                _accumulator -= StepSeconds;
                steps++;
                FrameIndex++;
            }

            if (steps == MaxStepsPerFrame)
                _accumulator = 0f;

            StepsThisFrame = steps;
        }
    }
}
