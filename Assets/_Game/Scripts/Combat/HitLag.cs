using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Holds one attacker still for a moment after its attack lands.
    /// The rest of the fight keeps running and Time.timeScale is untouched.
    /// Controllers skip their combat and movement ticks while <see cref="IsFrozen"/> is true.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class HitLag : MonoBehaviour
    {
        static readonly Dictionary<GameObject, HitLag> Active = new Dictionary<GameObject, HitLag>();

        readonly List<Animator> _animators = new List<Animator>();
        readonly List<float> _speeds = new List<float>();
        float _remaining;
        int _startFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLoad()
        {
            Active.Clear();
        }

        public static bool IsFrozen(GameObject actor)
        {
            return Active.Count > 0 && actor != null && Active.ContainsKey(actor);
        }

        /// <summary>
        /// Frame time for motion that an actor drives itself, such as procedural poses
        /// or swing trails. Returns 0 while that actor holds still.
        /// </summary>
        public static float DeltaTime(GameObject actor)
        {
            return IsFrozen(actor) ? 0f : Time.deltaTime;
        }

        /// <summary>Overlapping requests keep the longest remaining time.</summary>
        public static void Begin(GameObject actor, float seconds)
        {
            if (actor == null || seconds <= 0f || !actor.activeInHierarchy)
                return;
            var lag = actor.GetComponent<HitLag>();
            if (lag == null)
                lag = actor.AddComponent<HitLag>();
            lag.Hold(seconds);
        }

        public static void Release(GameObject actor)
        {
            if (actor != null && Active.TryGetValue(actor, out var lag) && lag != null)
                lag.End();
        }

        void Hold(float seconds)
        {
            if (_remaining <= 0f)
            {
                _startFrame = Time.frameCount;
                Active[gameObject] = this;
                GetComponentsInChildren(_animators);
                for (int i = 0; i < _animators.Count; i++)
                {
                    _speeds.Add(_animators[i].speed);
                    _animators[i].speed = 0f;
                }
            }
            _remaining = Mathf.Max(_remaining, seconds);
        }

        void Update()
        {
            if (_remaining <= 0f || Time.frameCount == _startFrame)
                return;
            _remaining -= HitFeedback.DeltaTime;
            // Rounding must not add a frame to a hold that is a whole number of frames.
            if (_remaining <= 0.001f)
                End();
        }

        void OnDisable()
        {
            End();
        }

        void End()
        {
            _remaining = 0f;
            Active.Remove(gameObject);
            for (int i = 0; i < _animators.Count; i++)
            {
                if (_animators[i] != null)
                    _animators[i].speed = _speeds[i];
            }
            _animators.Clear();
            _speeds.Clear();
        }
    }
}
