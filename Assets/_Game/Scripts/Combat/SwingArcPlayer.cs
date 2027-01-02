using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Plays a procedural <see cref="SwingArc"/> into a <see cref="SwingVfxGeometry"/>:
    /// the blade charges during the wind-up, then sweeps so its midpoint lands on the hit.
    /// </summary>
    public class SwingArcPlayer
    {
        const float SampleSpacing = 0.07f;

        readonly SwingVfxGeometry _fx;
        SwingArc _arc;
        SwingVfxStyle _style;
        float _elapsed;
        float _delay;
        float _duration;
        float _progress;
        bool _pending;
        bool _sweeping;

        public SwingArcPlayer(SwingVfxGeometry fx)
        {
            _fx = fx;
        }

        public bool IsPlaying => _pending || _sweeping;

        /// <param name="hitTime">Seconds from now until the hit lands.</param>
        /// <param name="duration">Seconds the sweep takes.</param>
        public void Play(SwingArc arc, SwingVfxStyle style, float hitTime, float duration)
        {
            Stop();
            _arc = arc;
            _style = style;
            _duration = Mathf.Max(0.04f, duration);
            _delay = Mathf.Max(0f, hitTime - _duration * 0.4f);
            _elapsed = 0f;
            _progress = 0f;
            _pending = true;
        }

        public void Stop()
        {
            if (IsPlaying)
                _fx.End();
            _pending = false;
            _sweeping = false;
        }

        /// <summary>Call after <see cref="SwingVfxGeometry.Tick"/> with the same dt.</summary>
        public void Advance(float dt, Vector3 origin, Quaternion rotation)
        {
            if (!IsPlaying)
                return;
            _elapsed += dt;

            if (_pending)
            {
                Pose(0f, origin, rotation, out Vector3 b, out Vector3 tip);
                if (_elapsed < _delay)
                {
                    _fx.Charge(b, tip, _style);
                    return;
                }
                _pending = false;
                _sweeping = true;
                _fx.Begin(b, tip, _style);
            }

            float target = Mathf.Clamp01((_elapsed - _delay) / _duration);
            float span = _arc.thrust > 0f ? _arc.thrust : Mathf.Abs(_arc.toDegrees - _arc.fromDegrees) * Mathf.Deg2Rad * _arc.outerRadius;
            int steps = Mathf.Clamp(Mathf.CeilToInt((target - _progress) * span / SampleSpacing), 1, 48);
            float start = _progress;
            for (int i = 1; i <= steps; i++)
            {
                float t = Mathf.Lerp(start, target, i / (float)steps);
                Pose(Ease(t), origin, rotation, out Vector3 b, out Vector3 tip);
                float age = Mathf.Min(dt, Mathf.Max(0f, _elapsed - (_delay + t * _duration)));
                _fx.Push(b, tip, age);
            }
            _progress = target;
            if (target >= 1f)
                Stop();
        }

        static float Ease(float t)
        {
            // Quick start, easing out at the end. Passes the midpoint near 0.4.
            float eased = 1f - (1f - t) * (1f - t);
            return Mathf.Lerp(t, eased, 0.6f);
        }

        void Pose(float t, Vector3 origin, Quaternion rotation, out Vector3 basePoint, out Vector3 tipPoint)
        {
            _arc.Evaluate(t, out basePoint, out tipPoint);
            basePoint = origin + rotation * basePoint;
            tipPoint = origin + rotation * tipPoint;
        }
    }
}
