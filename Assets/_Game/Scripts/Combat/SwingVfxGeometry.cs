using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Colours and weight of one swing effect.</summary>
    [System.Serializable]
    public struct SwingVfxStyle
    {
        [Tooltip("Colour of the swoosh edge and the blade halo.")]
        public Color primary;
        [Tooltip("Colour the swoosh body cools to as it fades.")]
        public Color secondary;
        [Tooltip("Colour of the laser core and laser lines.")]
        public Color laser;
        [Tooltip("Scales trail width, laser count and wind strength. 1 is a light attack.")]
        public float strength;
        [Tooltip("Seconds a point on the trail stays visible. Wind lasts longer.")]
        public float trailLife;

        // Cyan and pale gold follow the hero trail colours in the level-up spec.
        // Telegraph white and red are never used.
        public static SwingVfxStyle Light => Make(new Color(0.05f, 0.8f, 1f), new Color(0.1f, 0.3f, 0.95f), new Color(0.25f, 0.95f, 1f), 1f, 0.22f);
        public static SwingVfxStyle Heavy => Make(new Color(0.05f, 0.8f, 1f), new Color(0.12f, 0.28f, 0.95f), new Color(1f, 0.76f, 0.3f), 1.4f, 0.3f);
        public static SwingVfxStyle Charged => Make(new Color(1f, 0.66f, 0.18f), new Color(0.1f, 0.5f, 1f), new Color(1f, 0.84f, 0.45f), 1.7f, 0.36f);

        public static SwingVfxStyle Make(Color primary, Color secondary, Color laser, float strength, float trailLife)
        {
            return new SwingVfxStyle { primary = primary, secondary = secondary, laser = laser, strength = strength, trailLife = trailLife };
        }
    }

    /// <summary>
    /// A procedural blade path in the owner's local space, for weapons that have no swing animation.
    /// </summary>
    public struct SwingArc
    {
        public Vector3 center;
        /// <summary>Tilt of the swing plane around forward. 0 is flat, 90 is vertical. Positive raises the right side.</summary>
        public float roll;
        /// <summary>Forward tilt of the swing plane. Positive raises the front of the arc.</summary>
        public float pitch;
        public float fromDegrees;
        public float toDegrees;
        public float innerRadius;
        public float outerRadius;
        /// <summary>Forward travel. When above 0 the blade thrusts straight ahead.</summary>
        public float thrust;

        public static SwingArc Sweep(float roll, float from, float to, float inner, float outer, float pitch = 0f)
        {
            return new SwingArc { center = new Vector3(0f, 0.25f, 0.15f), roll = roll, pitch = pitch, fromDegrees = from, toDegrees = to, innerRadius = inner, outerRadius = outer };
        }

        public static SwingArc Thrust(float travel, float reach)
        {
            return new SwingArc { center = new Vector3(0.3f, 0.2f, 0.1f), innerRadius = 0.2f, outerRadius = reach, thrust = travel };
        }

        public void Evaluate(float t, out Vector3 basePoint, out Vector3 tipPoint)
        {
            t = Mathf.Clamp01(t);
            if (thrust > 0f)
            {
                basePoint = center + Vector3.forward * (innerRadius + thrust * t);
                tipPoint = center + Vector3.forward * (outerRadius + thrust * t);
                return;
            }
            float r = roll * Mathf.Deg2Rad;
            float p = pitch * Mathf.Deg2Rad;
            float a = Mathf.Lerp(fromDegrees, toDegrees, t) * Mathf.Deg2Rad;
            var side = new Vector3(Mathf.Cos(r), Mathf.Sin(r), 0f);
            var front = new Vector3(0f, Mathf.Sin(p), Mathf.Cos(p));
            Vector3 dir = front * Mathf.Cos(a) + side * Mathf.Sin(a);
            basePoint = center + dir * innerRadius;
            tipPoint = center + dir * outerRadius;
        }
    }

    /// <summary>Vertex buffers for one dynamic effect mesh.</summary>
    public class SwingVfxBuffer
    {
        public readonly List<Vector3> Positions = new List<Vector3>(2048);
        public readonly List<Color> Colors = new List<Color>(2048);
        public readonly List<Vector4> Uvs = new List<Vector4>(2048);
        public readonly List<Vector4> Extra = new List<Vector4>(2048);
        public readonly List<int> Indices = new List<int>(4096);

        public void Clear()
        {
            Positions.Clear();
            Colors.Clear();
            Uvs.Clear();
            Extra.Clear();
            Indices.Clear();
        }

        public int Add(Vector3 position, Color color, Vector4 uv, Vector4 extra)
        {
            Positions.Add(position);
            Colors.Add(color);
            Uvs.Add(uv);
            Extra.Add(extra);
            return Positions.Count - 1;
        }

        /// <summary>Joins two consecutive rows of <paramref name="width"/> vertices.</summary>
        public void Bridge(int row, int width)
        {
            for (int i = 0; i < width - 1; i++)
            {
                int a = row + i;
                int b = a + width;
                Indices.Add(a);
                Indices.Add(b);
                Indices.Add(a + 1);
                Indices.Add(a + 1);
                Indices.Add(b);
                Indices.Add(b + 1);
            }
        }
    }

    /// <summary>
    /// Simulates one weapon's swing effect and writes it into two buffers.
    /// Each layer has one job:
    /// lasers show the powered blade (thin, crisp, first to appear),
    /// the swoosh shows the path and reach (one crescent with a hard outer edge),
    /// wind shows displaced air (soft, wide, nearly colourless, last to leave).
    /// Glow buffer: uv = (along, across, mode, seed), extra = (secondary rgb, distance).
    /// Warp buffer: uv = (along, across, strength, seed), extra = (push direction xyz, distance).
    /// </summary>
    public class SwingVfxGeometry
    {
        public const float ModeTrail = 0f;
        public const float ModeLaser = 1f;
        public const float ModeGlow = 2f;
        public const float ModeWind = 3f;
        public const float ModeDash = 4f;

        /// <summary>Wind outlives the swoosh by this factor.</summary>
        public const float WindLinger = 1.7f;
        const float LaserLinger = 1.25f;

        const int MaxStrokes = 5;
        const int MaxSamples = 96;
        const int MaxStreaks = 24;

        static readonly Color Air = new Color(0.5f, 0.62f, 0.75f);

        struct Sample
        {
            public Vector3 Base;
            public Vector3 Tip;
            public float Born;
            public float Distance;
        }

        class Stroke
        {
            public readonly List<Sample> Samples = new List<Sample>(MaxSamples);
            public SwingVfxStyle Style;
            public float Seed;
            public float NextStreak;
            public int Streaks;
            public bool Open;
            public bool Thrust;
            public bool Decided;
            public float Haste;
            public float FaceSign;
        }

        struct Streak
        {
            public Vector3 Position;
            public Vector3 Direction;
            public float Speed;
            public float Age;
            public float Life;
            public float Length;
            public Color Color;
        }

        public readonly SwingVfxBuffer Glow = new SwingVfxBuffer();
        public readonly SwingVfxBuffer Warp = new SwingVfxBuffer();

        /// <summary>1 trims strands and streaks for the Floor look. 2 is full detail.</summary>
        public int Detail = 2;

        /// <summary>Longest stretch of blade that glows, measured back from the tip. 0 lights all of it.</summary>
        public float GlowLength;

        readonly List<Stroke> _strokes = new List<Stroke>(MaxStrokes);
        readonly Stack<Stroke> _pool = new Stack<Stroke>(MaxStrokes);
        readonly Streak[] _streaks = new Streak[MaxStreaks];
        // Per-sample frame data, rebuilt for each stroke in Build.
        readonly Vector3[] _flowAt = new Vector3[MaxSamples];
        readonly Vector3[] _spanAt = new Vector3[MaxSamples];
        readonly Vector3[] _normalAt = new Vector3[MaxSamples];
        int _streakCount;
        Stroke _open;
        SwingVfxStyle _style = SwingVfxStyle.Light;
        Vector3 _base;
        Vector3 _tip;
        bool _lit;
        float _charge;
        float _fill = 1f;
        float _surge;
        float _time;
        uint _random = 0x9E3779B9u;

        public bool Emitting => _open != null;
        public int StrokeCount => _strokes.Count;
        public bool IsVisible => _lit || _charge > 0.001f || _strokes.Count > 0 || _streakCount > 0;

        /// <summary>Lights the blade without a trail. <paramref name="fill"/> runs the light from guard to tip.</summary>
        public void Charge(Vector3 basePoint, Vector3 tipPoint, SwingVfxStyle style, float fill = 1f)
        {
            _base = basePoint;
            _tip = tipPoint;
            _style = style;
            _fill = Mathf.Clamp01(fill);
            _lit = true;
        }

        public void Begin(Vector3 basePoint, Vector3 tipPoint, SwingVfxStyle style)
        {
            End();
            Charge(basePoint, tipPoint, style);
            // Earlier cuts in a combo clear out faster so the newest one reads.
            for (int i = 0; i < _strokes.Count; i++)
                _strokes[i].Haste = 0.5f;
            if (_strokes.Count >= MaxStrokes)
                Release(0);
            _open = _pool.Count > 0 ? _pool.Pop() : new Stroke();
            _open.Samples.Clear();
            _open.Style = style;
            _open.Seed = Next();
            _open.NextStreak = 0.5f + 0.3f * Next();
            _open.Streaks = 0;
            _open.Open = true;
            _open.Thrust = false;
            _open.Decided = false;
            _open.Haste = 0f;
            _open.FaceSign = 0f;
            _open.Samples.Add(new Sample { Base = basePoint, Tip = tipPoint, Born = _time });
            _strokes.Add(_open);
            _surge = 1f;
            _charge = Mathf.Max(_charge, 0.6f);
        }

        /// <summary>Adds a blade pose. <paramref name="age"/> backdates poses filled in between frames.</summary>
        public void Push(Vector3 basePoint, Vector3 tipPoint, float age = 0f)
        {
            _base = basePoint;
            _tip = tipPoint;
            if (_open == null)
                return;
            var samples = _open.Samples;
            Sample last = samples[samples.Count - 1];
            Vector3 move = tipPoint - last.Tip;
            float step = move.magnitude;
            if (step < 0.004f)
                return;
            Vector3 flow = move / step;
            if (!_open.Decided)
            {
                // Judge over the opening stretch, so one noisy frame cannot decide it.
                Vector3 travel = tipPoint - samples[0].Tip;
                _open.Thrust = Mathf.Abs(Vector3.Dot((tipPoint - basePoint).normalized, travel.normalized)) > 0.9f;
                _open.Decided = travel.sqrMagnitude > 0.04f;
            }
            if (samples.Count >= MaxSamples)
                samples.RemoveAt(0);
            var next = new Sample { Base = basePoint, Tip = tipPoint, Born = Mathf.Max(last.Born, _time - age), Distance = last.Distance + step };
            samples.Add(next);

            if (!_open.Thrust && next.Distance >= _open.NextStreak)
            {
                _open.NextStreak = next.Distance + 0.9f + 0.5f * Next();
                int budget = Mathf.RoundToInt((Detail > 1 ? 3f : 2f) * Weight(_open.Style));
                if (_open.Streaks < budget)
                {
                    _open.Streaks++;
                    EmitStreak(next, flow, _open.Style);
                }
            }
        }

        /// <summary>Adds a tracked pose, curving through the gap since the last one.</summary>
        public void PushSmooth(Vector3 basePoint, Vector3 tipPoint, float dt)
        {
            if (_open == null)
            {
                Push(basePoint, tipPoint);
                return;
            }
            var samples = _open.Samples;
            Sample last = samples[samples.Count - 1];
            Vector3 from = last.Tip - last.Base;
            Vector3 to = tipPoint - basePoint;
            float gap = (tipPoint - last.Tip).magnitude;
            if (gap > 4f)
            {
                // A teleport or draw snap. Start a fresh stroke.
                Begin(basePoint, tipPoint, _open.Style);
                return;
            }
            int steps = Mathf.Clamp(Mathf.CeilToInt(gap / (_open.Thrust ? 0.2f : 0.08f)), 1, 16);
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector3 b = Vector3.Lerp(last.Base, basePoint, t);
                Push(b, b + Vector3.Slerp(from, to, t), dt * (1f - t));
            }
        }

        public void End()
        {
            if (_open != null)
                _open.Open = false;
            _open = null;
            _lit = false;
        }

        public void Clear()
        {
            End();
            for (int i = _strokes.Count - 1; i >= 0; i--)
                Release(i);
            _streakCount = 0;
            _charge = 0f;
            _surge = 0f;
            Glow.Clear();
            Warp.Clear();
        }

        /// <summary>Moves everything, so a procedural arc stays with its owner.</summary>
        public void Translate(Vector3 delta)
        {
            _base += delta;
            _tip += delta;
            for (int s = 0; s < _strokes.Count; s++)
            {
                var samples = _strokes[s].Samples;
                for (int i = 0; i < samples.Count; i++)
                {
                    Sample p = samples[i];
                    p.Base += delta;
                    p.Tip += delta;
                    samples[i] = p;
                }
            }
            for (int i = 0; i < _streakCount; i++)
                _streaks[i].Position += delta;
        }

        public void Tick(float dt)
        {
            if (dt <= 0f)
                return;
            _time += dt;
            _charge = Mathf.MoveTowards(_charge, _lit ? 1f : 0f, dt * (_lit ? 20f : 7f));
            if (_open == null)
                _surge = Mathf.MoveTowards(_surge, 0f, dt * 8f);

            for (int s = _strokes.Count - 1; s >= 0; s--)
            {
                Stroke stroke = _strokes[s];
                var samples = stroke.Samples;
                float life = Life(stroke.Style) * WindLinger;
                if (stroke.Haste > 0f)
                {
                    for (int i = 0; i < samples.Count; i++)
                    {
                        Sample p = samples[i];
                        p.Born -= dt * stroke.Haste;
                        samples[i] = p;
                    }
                }
                int dead = 0;
                while (dead < samples.Count - 1 && _time - samples[dead + 1].Born > life)
                    dead++;
                if (dead > 0)
                    samples.RemoveRange(0, dead);
                if (!stroke.Open && _time - samples[samples.Count - 1].Born >= life)
                    Release(s);
            }

            for (int i = _streakCount - 1; i >= 0; i--)
            {
                _streaks[i].Age += dt;
                if (_streaks[i].Age >= _streaks[i].Life)
                {
                    _streaks[i] = _streaks[--_streakCount];
                    continue;
                }
                _streaks[i].Position += _streaks[i].Direction * (_streaks[i].Speed * dt);
            }
        }

        public void Build(Vector3 eye, bool warp)
        {
            Glow.Clear();
            Warp.Clear();
            for (int s = 0; s < _strokes.Count; s++)
            {
                Stroke stroke = _strokes[s];
                if (stroke.Samples.Count < 2)
                    continue;
                if (stroke.Thrust)
                {
                    BuildThrust(stroke, eye, warp);
                    continue;
                }
                Frame(stroke, eye);
                if (warp)
                    BuildWarp(stroke);
                BuildWind(stroke, eye);
                BuildTrail(stroke);
                BuildLaserLines(stroke, eye);
            }
            for (int i = 0; i < _streakCount; i++)
            {
                Streak b = _streaks[i];
                float t = b.Age / b.Life;
                float length = b.Length * (1f - 0.5f * t);
                Beam(b.Position - b.Direction * length, b.Position, 0.022f, b.Color, 0.9f * (1f - t * t), ModeLaser, eye, i * 0.37f, BeamShape.Spindle);
            }
            if (_charge > 0.001f)
                BuildBlade(eye);
        }

        static float Life(SwingVfxStyle style) => Mathf.Max(0.05f, style.trailLife);
        static float Weight(SwingVfxStyle style) => Mathf.Clamp(style.strength, 0.3f, 3f);
        /// <summary>Wind grows faster than the other layers, so heavy swings feel heavier.</summary>
        static float Gust(SwingVfxStyle style) => Mathf.Clamp(1f + (Weight(style) - 1f) * 1.3f, 0.4f, 2.2f);

        void Release(int index)
        {
            Stroke stroke = _strokes[index];
            if (stroke == _open)
                _open = null;
            _strokes.RemoveAt(index);
            _pool.Push(stroke);
        }

        float Next()
        {
            // Private generator, so effects never disturb gameplay randomness.
            _random ^= _random << 13;
            _random ^= _random >> 17;
            _random ^= _random << 5;
            return (_random & 0xFFFFFF) / 16777216f;
        }

        void EmitStreak(Sample at, Vector3 flow, SwingVfxStyle style)
        {
            if (_streakCount >= MaxStreaks)
                return;
            // Straight lines that leave along the tangent, just outside the tip path.
            Vector3 span = at.Tip - at.Base;
            _streaks[_streakCount++] = new Streak
            {
                Position = at.Tip + span * (0.04f + 0.16f * Next()),
                Direction = flow,
                Speed = 6f + 4f * Next(),
                Life = 0.14f + 0.06f * Next(),
                Length = (0.5f + 0.4f * Next()) * Mathf.Sqrt(Weight(style)),
                Color = style.laser
            };
        }

        float Age(Stroke stroke, int i, float linger = 1f) => Mathf.Clamp01((_time - stroke.Samples[i].Born) / (Life(stroke.Style) * linger));

        bool Expired(Stroke stroke, int i, float linger) =>
            Age(stroke, i, linger) >= 1f && (i + 1 >= stroke.Samples.Count || Age(stroke, i + 1, linger) >= 1f);

        static Color Tint(Color c, float a) => new Color(c.r, c.g, c.b, a);
        static Vector4 Extra(Color c, float w) => new Vector4(c.r, c.g, c.b, w);
        static float Smooth(float t) => t * t * (3f - 2f * t);
        static float EaseOut(float t) => 1f - (1f - t) * (1f - t);
        static float Opened(Stroke stroke, int i, float over) => Mathf.Clamp01((stroke.Samples[i].Distance - stroke.Samples[0].Distance) / over);

        /// <summary>
        /// Works out the flow, width and normal at each sample. Seen edge-on, a flat
        /// ribbon vanishes, so the width turns partly toward the camera around the tip.
        /// </summary>
        void Frame(Stroke stroke, Vector3 eye)
        {
            var samples = stroke.Samples;
            int n = samples.Count;
            float vote = 0f;
            for (int i = 0; i < n; i++)
            {
                Sample p = samples[i];
                Vector3 span = p.Tip - p.Base;
                _flowAt[i] = (samples[Mathf.Min(i + 2, n - 1)].Tip - samples[Mathf.Max(i - 2, 0)].Tip).normalized;
                _normalAt[i] = Vector3.Cross(_flowAt[i], span).normalized;
                vote += Vector3.Dot(Vector3.Cross(_flowAt[i], eye - p.Tip).normalized, span.normalized);
            }
            // One side for the whole stroke, so the ribbon never twists or flips.
            if (stroke.FaceSign == 0f && n > 3)
                stroke.FaceSign = vote < 0f ? -1f : 1f;
            float sign = stroke.FaceSign != 0f ? stroke.FaceSign : vote < 0f ? -1f : 1f;

            for (int i = 0; i < n; i++)
            {
                Sample p = samples[i];
                Vector3 span = p.Tip - p.Base;
                float length = span.magnitude;
                Vector3 toEye = (eye - p.Tip).normalized;
                Vector3 face = Vector3.Cross(_flowAt[i], toEye).normalized * sign;
                float edgeOn = 1f - Mathf.Clamp01(Mathf.Abs(Vector3.Dot(_normalAt[i], toEye)) / 0.55f);
                Vector3 turned = span / Mathf.Max(length, 1e-4f) * (1f - 0.5f * edgeOn) + face * (0.55f * edgeOn);
                _spanAt[i] = turned.normalized * length;
            }
        }

        /// <summary>Point across the ribbon. 1 is the tip, 0 is the guard.</summary>
        Vector3 Across(Stroke stroke, int i, float t) => stroke.Samples[i].Tip + _spanAt[i] * (t - 1f);

        void BuildTrail(Stroke stroke)
        {
            var samples = stroke.Samples;
            float w = Weight(stroke.Style);
            const float outer = 1.03f;
            float inner = Mathf.Clamp(0.3f - 0.3f * (w - 1f), 0f, 0.6f);
            int prev = -1;
            for (int i = 0; i < samples.Count; i++)
            {
                if (Expired(stroke, i, 1f))
                    continue;
                float age = Age(stroke, i);
                // The tail closes toward the tip, which gives the crescent shape.
                float open = Opened(stroke, i, 1f);
                float close = Mathf.Max(age * age, (1f - open) * (1f - open));
                float lo = Mathf.Lerp(inner, outer - 0.05f, close);
                Vector4 extra = Extra(stroke.Style.secondary, samples[i].Distance);
                Color c = Tint(stroke.Style.primary, Smooth(open));
                int row = Glow.Add(Across(stroke, i, lo), c, new Vector4(age, 0f, ModeTrail, stroke.Seed), extra);
                Glow.Add(Across(stroke, i, Mathf.Lerp(lo, outer, 0.5f)), c, new Vector4(age, 0.5f, ModeTrail, stroke.Seed), extra);
                Glow.Add(Across(stroke, i, outer), c, new Vector4(age, 1f, ModeTrail, stroke.Seed), extra);
                if (prev >= 0)
                    Glow.Bridge(prev, 3);
                prev = row;
            }
        }

        void BuildLaserLines(Stroke stroke, Vector3 eye)
        {
            float w = Weight(stroke.Style);
            float k = Mathf.Sqrt(w);
            // One unbroken razor line on the tip path, then broken scan lines beside it.
            LaserLine(stroke, eye, 1.02f, 0.028f * k, stroke.Style.laser, 1f, ModeLaser, 0f);
            LaserLine(stroke, eye, 0.7f, 0.018f * k, stroke.Style.laser, 0.6f, ModeDash, 0.3f);
            if (w > 1.1f || Detail > 1)
                LaserLine(stroke, eye, 1.14f, 0.016f * k, stroke.Style.laser, 0.7f, ModeDash, 0.6f);
            if (w > 1.3f)
                LaserLine(stroke, eye, 0.45f, 0.016f * k, stroke.Style.primary, 0.6f, ModeDash, 0.8f);
        }

        void LaserLine(Stroke stroke, Vector3 eye, float at, float width, Color color, float alpha, float mode, float seed)
        {
            var samples = stroke.Samples;
            int prev = -1;
            for (int i = 0; i < samples.Count; i++)
            {
                if (Expired(stroke, i, LaserLinger))
                    continue;
                float age = Age(stroke, i, LaserLinger);
                Vector3 pos = Across(stroke, i, at);
                Vector3 side = Side(_flowAt[i], eye - pos) * (width * (1f - 0.5f * age));
                Color c = Tint(color, alpha * (1f - age * age) * Opened(stroke, i, 0.6f));
                Vector4 extra = Extra(stroke.Style.secondary, samples[i].Distance);
                int row = Glow.Add(pos - side, c, new Vector4(age, -1f, mode, stroke.Seed + seed), extra);
                Glow.Add(pos + side, c, new Vector4(age, 1f, mode, stroke.Seed + seed), extra);
                if (prev >= 0)
                    Glow.Bridge(prev, 2);
                prev = row;
            }
        }

        void BuildWind(Stroke stroke, Vector3 eye)
        {
            var samples = stroke.Samples;
            float g = Gust(stroke.Style);
            int count = (Detail > 1 ? 4 : 3) + (g > 1.5f ? 1 : 0);
            Color air = Color.Lerp(Air, stroke.Style.primary, 0.2f);
            for (int k = 0; k < count; k++)
            {
                float u = k / (float)(count - 1);
                float at = Mathf.Lerp(0.75f, 1.3f, u);
                float sign = k % 2 == 0 ? 1f : -1f;
                float seed = stroke.Seed * 7f + k * 1.37f;
                int prev = -1;
                for (int i = 0; i < samples.Count; i++)
                {
                    float age = Age(stroke, i, WindLinger);
                    float d = samples[i].Distance;
                    float drift = EaseOut(age);
                    // Air peels outward off the tip and rolls over on alternating sides.
                    float roll = d * 1.4f + seed * 3f - _time * 6f;
                    float curl = (0.02f + 0.06f * drift) * g;
                    Vector3 pos = Across(stroke, i, at + (0.18f + 0.2f * u) * g * drift)
                        + _spanAt[i].normalized * (Mathf.Cos(roll) * curl)
                        + _normalAt[i] * ((0.06f + 0.16f * drift) * g * sign + Mathf.Sin(roll) * curl)
                        + _flowAt[i] * (0.25f * g * drift);
                    Vector3 side = Side(_flowAt[i], eye - pos) * ((0.035f + 0.05f * drift) * Mathf.Sqrt(g));
                    float head = Mathf.Clamp01((samples[samples.Count - 1].Distance - d) / 0.6f);
                    float fade = Mathf.Clamp01(age * 6f) * (1f - age) * Opened(stroke, i, 0.8f) * head;
                    Color c = Tint(air, 0.8f * fade);
                    Vector4 extra = Extra(stroke.Style.secondary, d);
                    int row = Glow.Add(pos - side, c, new Vector4(age, -1f, ModeWind, seed), extra);
                    Glow.Add(pos + side, c, new Vector4(age, 1f, ModeWind, seed), extra);
                    if (prev >= 0)
                        Glow.Bridge(prev, 2);
                    prev = row;
                }
            }
        }

        void BuildWarp(Stroke stroke)
        {
            var samples = stroke.Samples;
            int n = samples.Count;
            float g = Gust(stroke.Style);
            const float inner = 0.2f;
            for (int i = 0; i < n; i++)
            {
                float age = Age(stroke, i, WindLinger);
                float drift = EaseOut(age);
                float strength = g * (1f - age) * (1f - 0.5f * age) * 1.2f * Opened(stroke, i, 0.7f);
                Vector3 push = (_flowAt[i] + _spanAt[i].normalized * 0.8f).normalized;
                var extra = new Vector4(push.x, push.y, push.z, samples[i].Distance);
                Vector3 carry = _flowAt[i] * (0.2f * g * drift);
                // The middle row sits on the tip path, where the pressure is highest.
                Vector3 a = Across(stroke, i, inner) + carry;
                Vector3 b = Across(stroke, i, 1.05f + 0.15f * drift) + carry;
                Vector3 c = Across(stroke, i, 1.35f + 0.2f * g + 0.35f * drift) + carry;
                int row = WarpRow(a, b, c, age, strength, stroke.Seed, extra);
                if (i > 0)
                    Warp.Bridge(row - 3, 3);
                if (i == n - 1)
                {
                    // Pressure front just ahead of the blade.
                    Vector3 lead = _flowAt[i] * (0.4f * g);
                    WarpRow(a + lead, b + lead, c + lead, age, 0f, stroke.Seed, extra);
                    Warp.Bridge(row, 3);
                }
            }
        }

        int WarpRow(Vector3 a, Vector3 b, Vector3 c, float age, float strength, float seed, Vector4 extra)
        {
            int row = Warp.Add(a, Color.white, new Vector4(age, 0f, strength, seed), extra);
            Warp.Add(b, Color.white, new Vector4(age, 0.5f, strength, seed), extra);
            Warp.Add(c, Color.white, new Vector4(age, 1f, strength, seed), extra);
            return row;
        }

        /// <summary>A thrust is a lance with rings around it, so it still reads from behind.</summary>
        void BuildThrust(Stroke stroke, Vector3 eye, bool warp)
        {
            var samples = stroke.Samples;
            int n = samples.Count;
            Sample head = samples[n - 1];
            Vector3 axis = (head.Tip - samples[0].Tip).normalized;
            if (axis.sqrMagnitude < 0.5f)
                return;
            float g = Gust(stroke.Style);
            float k = Mathf.Sqrt(Weight(stroke.Style));
            Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            Vector3 v = Vector3.Cross(axis, u);
            Color air = Color.Lerp(Air, stroke.Style.primary, 0.2f);
            float total = Mathf.Max(0.01f, head.Distance - samples[0].Distance);

            // Air parts around the point and flares outward behind it.
            int wisps = Detail > 1 ? 6 : 4;
            for (int c = 0; c < wisps; c++)
            {
                int prev = -1;
                float around = (c + 0.5f * stroke.Seed) * (Mathf.PI * 2f / wisps);
                for (int i = 0; i < n; i++)
                {
                    float age = Age(stroke, i, WindLinger);
                    float d = samples[i].Distance;
                    float behind = head.Distance - d;
                    float angle = around + d * 0.8f;
                    float flare = behind / (behind + 0.6f);
                    float radius = (0.06f + 0.3f * flare + 0.3f * EaseOut(age)) * g;
                    Vector3 pos = samples[i].Tip + (u * Mathf.Cos(angle) + v * Mathf.Sin(angle)) * radius;
                    Vector3 side = Side(axis, eye - pos) * ((0.03f + 0.05f * age) * k);
                    float fade = Mathf.Sin(Mathf.PI * Mathf.Clamp01(age + 0.05f)) * Opened(stroke, i, 0.4f) * Mathf.Clamp01(behind / 0.3f);
                    Color col = Tint(air, 0.7f * fade);
                    Vector4 extra = Extra(stroke.Style.secondary, d * 2.5f);
                    int row = Glow.Add(pos - side, col, new Vector4(age, -1f, ModeWind, stroke.Seed + c), extra);
                    Glow.Add(pos + side, col, new Vector4(age, 1f, ModeWind, stroke.Seed + c), extra);
                    if (prev >= 0)
                        Glow.Bridge(prev, 2);
                    prev = row;
                }
            }

            // Lance body, facing the camera. It reaches back along the blade so a short
            // thrust still has length, and tapers to a point at the tip.
            float lanceAge = Age(stroke, n - 1);
            if (lanceAge < 1f)
            {
                const int rows = 12;
                float reach = Mathf.Min(total, 2.5f) + Mathf.Min((head.Tip - head.Base).magnitude, 1f);
                Vector3 tail = head.Tip - axis * reach;
                Vector3 point = head.Tip + axis * 0.3f;
                for (int half = -1; half <= 1; half += 2)
                {
                    int prev = -1;
                    for (int i = 0; i <= rows; i++)
                    {
                        float along = i / (float)rows;
                        float rise = along / 0.7f;
                        float shape = along < 0.7f ? rise * (0.5f + 0.5f * rise) : (1f - along) / 0.3f;
                        float age = Mathf.Clamp01(lanceAge + 0.45f * (1f - along));
                        Vector3 pos = Vector3.Lerp(tail, point, along);
                        Vector3 side = Side(axis, eye - pos) * (half * 0.3f * k * shape * (1f - lanceAge * lanceAge));
                        Color col = Tint(stroke.Style.primary, Smooth(Mathf.Clamp01(along * 3f)));
                        Vector4 extra = Extra(stroke.Style.secondary, head.Distance - reach * (1f - along));
                        int row = Glow.Add(pos, col, new Vector4(age, 0.94f, ModeTrail, stroke.Seed), extra);
                        Glow.Add(pos + side, col, new Vector4(age, 0.15f, ModeTrail, stroke.Seed), extra);
                        if (prev >= 0)
                            Glow.Bridge(prev, 2);
                        prev = row;
                    }
                }
            }

            float headAge = Age(stroke, n - 1, LaserLinger);
            if (headAge < 1f)
                Beam(head.Tip - axis * (Mathf.Min(total, 3f) + 0.6f), head.Tip + axis * 0.35f, 0.035f * k, stroke.Style.laser, 1f - headAge * headAge, ModeLaser, eye, stroke.Seed, BeamShape.Spindle);

            // Rings left in the air at fixed spacing along the path.
            // Long paths such as a plunge space them out, so only a handful are alive.
            float spacing = head.Distance > 3f ? 2f : 0.5f;
            float mark = Mathf.Ceil(Mathf.Max(samples[0].Distance, head.Distance - spacing * 4f) / spacing + 0.01f) * spacing;
            for (int i = 1; i < n; i++)
            {
                if (samples[i].Distance < mark)
                    continue;
                mark = (Mathf.Floor(samples[i].Distance / spacing) + 1f) * spacing;
                float age = Age(stroke, i, WindLinger);
                float radius = (0.18f + 0.45f * EaseOut(age)) * k;
                float laserAge = Age(stroke, i, LaserLinger);
                if (laserAge < 1f)
                    Ring(samples[i].Tip, u, v, radius, 0.025f * k, Tint(stroke.Style.laser, 0.7f * (1f - laserAge)), stroke);
                if (warp)
                    WarpRing(samples[i].Tip, u, v, radius * 1.2f * Mathf.Sqrt(g), 0.5f * g * (1f - age * age), age, stroke.Seed);
            }
        }

        void Ring(Vector3 center, Vector3 u, Vector3 v, float radius, float width, Color color, Stroke stroke)
        {
            const int segments = 20;
            int prev = -1;
            for (int i = 0; i <= segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                Vector3 r = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                Vector4 extra = Extra(stroke.Style.secondary, a * 0.4f);
                int row = Glow.Add(center + r * (radius - width), color, new Vector4(0f, -1f, ModeDash, stroke.Seed), extra);
                Glow.Add(center + r * (radius + width), color, new Vector4(0f, 1f, ModeDash, stroke.Seed), extra);
                if (prev >= 0)
                    Glow.Bridge(prev, 2);
                prev = row;
            }
        }

        void WarpRing(Vector3 center, Vector3 u, Vector3 v, float radius, float strength, float age, float seed)
        {
            const int segments = 16;
            int prev = -1;
            for (int i = 0; i <= segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                Vector3 r = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                var extra = new Vector4(r.x, r.y, r.z, a * radius);
                int row = WarpRow(center + r * (radius * 0.4f), center + r * radius, center + r * (radius * 1.6f), age, strength, seed, extra);
                if (prev >= 0)
                    Warp.Bridge(prev, 3);
                prev = row;
            }
        }

        void BuildBlade(Vector3 eye)
        {
            Vector3 axis = _tip - _base;
            float length = axis.magnitude;
            if (length < 0.01f)
                return;
            Vector3 dir = axis / length;
            if (GlowLength > 0f && length > GlowLength)
            {
                length = GlowLength;
                axis = dir * length;
            }
            Vector3 root = _tip - axis;
            float k = Mathf.Sqrt(Weight(_style));
            float a = _charge;
            Vector3 lit = root + axis * Mathf.Max(0.08f, _fill);
            float hum = 0.94f + 0.06f * Mathf.Sin(_time * 55f);

            // Halo. The Floor look has no bloom, so the halo is geometry.
            Beam(root - dir * 0.1f, lit + dir * 0.15f, (0.16f + 0.08f * _surge) * k, _style.primary, 0.75f * a, ModeGlow, eye, 0.1f);
            // Hot core along the edge.
            Beam(root, lit, 0.045f * k, _style.laser, a * hum, ModeLaser, eye, 0.2f);

            // Two thin rails that converge on the tip.
            Vector3 side = Side(dir, eye - (root + _tip) * 0.5f);
            Vector3 rail = side * (0.06f * k);
            Beam(root + rail, lit + rail * 0.25f, 0.016f * k, _style.primary, 0.85f * a, ModeDash, eye, 0.4f);
            Beam(root - rail, lit - rail * 0.25f, 0.016f * k, _style.primary, 0.85f * a, ModeDash, eye, 0.7f);

            // A short extension while cutting, kept brief so it does not overstate reach.
            float reach = Mathf.Min(length, 1f) * 0.4f * k * _surge * a;
            if (reach > 0.02f)
                Beam(_tip - dir * 0.05f, _tip + dir * reach, 0.035f * k, _style.laser, a, ModeLaser, eye, 0.8f, BeamShape.Point);

            // Glint riding the front of the charge.
            Vector3 view = (eye - lit).normalized;
            Vector3 up = Vector3.Cross(view, side).normalized;
            if (up.sqrMagnitude < 0.5f)
                up = dir;
            float glint = (0.12f + 0.06f * _surge) * k;
            Beam(lit - up * glint, lit + up * glint, glint, _style.primary, 0.6f * a, ModeGlow, eye, 0.3f, BeamShape.Spindle);
        }

        static Vector3 Side(Vector3 tangent, Vector3 toEye)
        {
            Vector3 side = Vector3.Cross(tangent, toEye);
            if (side.sqrMagnitude < 1e-10f)
                side = Vector3.Cross(tangent, Vector3.up);
            if (side.sqrMagnitude < 1e-10f)
                side = Vector3.right;
            return side.normalized;
        }

        enum BeamShape { Bar, Point, Spindle }

        void Beam(Vector3 from, Vector3 to, float halfWidth, Color color, float alpha, float mode, Vector3 eye, float seed, BeamShape shape = BeamShape.Bar)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 1e-4f)
                return;
            Vector3 side = Side(axis, eye - (from + to) * 0.5f) * halfWidth;
            float cap = Mathf.Min(0.25f, halfWidth * 1.5f / length);
            int prev = -1;
            for (int i = 0; i <= 4; i++)
            {
                bool end = i == 0 || i == 4;
                float along = i / 4f;
                float taper, fade;
                switch (shape)
                {
                    case BeamShape.Spindle:
                        float off = Mathf.Abs(along * 2f - 1f);
                        taper = 1f - off * 0.95f;
                        fade = 1f - off * 0.8f;
                        break;
                    case BeamShape.Point:
                        taper = 1f - along * 0.95f;
                        fade = 1f - along;
                        break;
                    default:
                        along = i == 1 ? cap : i == 3 ? 1f - cap : along;
                        taper = fade = end ? 0.2f : 1f;
                        break;
                }
                Vector3 pos = from + axis * along;
                Color c = Tint(color, alpha * fade);
                Vector4 extra = Extra(_style.secondary, along * length);
                int row = Glow.Add(pos - side * taper, c, new Vector4(along, -1f, mode, seed), extra);
                Glow.Add(pos + side * taper, c, new Vector4(along, 1f, mode, seed), extra);
                if (prev >= 0)
                    Glow.Bridge(prev, 2);
                prev = row;
            }
        }
    }
}
