using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Colours and weight of one swing effect.</summary>
    [System.Serializable]
    public struct SwingVfxStyle
    {
        public Color primary;
        public Color secondary;
        public Color laser;
        [Tooltip("Scales trail width, laser reach and wind strength. 1 is a light attack.")]
        public float strength;
        [Tooltip("Seconds a point on the trail stays visible.")]
        public float trailLife;

        // Cyan and pale gold follow the hero trail colours in the level-up spec.
        // Telegraph white and red are never used.
        public static SwingVfxStyle Light => Make(new Color(0.05f, 0.82f, 1f), new Color(0.12f, 0.36f, 1f), new Color(0.2f, 0.95f, 1f), 1f, 0.24f);
        public static SwingVfxStyle Heavy => Make(new Color(0.05f, 0.82f, 1f), new Color(0.16f, 0.32f, 1f), new Color(1f, 0.78f, 0.32f), 1.35f, 0.32f);
        public static SwingVfxStyle Charged => Make(new Color(0.95f, 0.62f, 0.16f), new Color(0.1f, 0.62f, 1f), new Color(0.2f, 0.95f, 1f), 1.6f, 0.38f);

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
        /// <summary>Tilt of the swing plane around forward. 0 is flat, 90 is vertical.</summary>
        public float roll;
        public float fromDegrees;
        public float toDegrees;
        public float innerRadius;
        public float outerRadius;
        /// <summary>Forward travel. When above 0 the blade thrusts straight ahead.</summary>
        public float thrust;

        public static SwingArc Sweep(float roll, float from, float to, float inner, float outer)
        {
            return new SwingArc { center = new Vector3(0f, 0.2f, 0.1f), roll = roll, fromDegrees = from, toDegrees = to, innerRadius = inner, outerRadius = outer };
        }

        public static SwingArc Thrust(float travel, float reach)
        {
            return new SwingArc { center = new Vector3(0.22f, 0.15f, 0.2f), innerRadius = 0.1f, outerRadius = reach, thrust = travel };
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
            float a = Mathf.Lerp(fromDegrees, toDegrees, t) * Mathf.Deg2Rad;
            var side = new Vector3(Mathf.Cos(r), Mathf.Sin(r), 0f);
            Vector3 dir = Vector3.forward * Mathf.Cos(a) + side * Mathf.Sin(a);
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
    /// Simulates swing trails, laser beams and wind, and writes them into two buffers.
    /// Glow buffer: uv = (along, across, mode, seed), extra = (secondary rgb, distance).
    /// Warp buffer: uv = (along, across, strength, seed), extra = (flow direction xyz, distance).
    /// </summary>
    public class SwingVfxGeometry
    {
        public const float ModeTrail = 0f;
        public const float ModeLaser = 1f;
        public const float ModeGlow = 2f;
        public const float ModeWind = 3f;

        const int MaxStrokes = 6;
        const int MaxSamples = 96;
        const int MaxBolts = 48;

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
            public float NextBolt;
            public bool Thrust;
            public bool Open;
        }

        struct Bolt
        {
            public Vector3 Position;
            public Vector3 Velocity;
            public float Age;
            public float Life;
            public float Length;
            public Color Color;
        }

        public readonly SwingVfxBuffer Glow = new SwingVfxBuffer();
        public readonly SwingVfxBuffer Warp = new SwingVfxBuffer();

        /// <summary>Wind strands and laser bolts per stroke. Lower on the Floor look.</summary>
        public int Detail = 2;

        readonly List<Stroke> _strokes = new List<Stroke>(MaxStrokes);
        readonly Stack<Stroke> _pool = new Stack<Stroke>(MaxStrokes);
        readonly Bolt[] _bolts = new Bolt[MaxBolts];
        int _boltCount;
        Stroke _open;
        SwingVfxStyle _style = SwingVfxStyle.Light;
        Vector3 _base;
        Vector3 _tip;
        Vector3 _flow = Vector3.forward;
        bool _lit;
        float _charge;
        float _time;
        uint _random = 0x9E3779B9u;

        public bool Emitting => _open != null;
        public int StrokeCount => _strokes.Count;
        public bool IsVisible => _lit || _charge > 0.001f || _strokes.Count > 0 || _boltCount > 0;

        /// <summary>Lights the blade without leaving a trail, for wind-ups and charges.</summary>
        public void Charge(Vector3 basePoint, Vector3 tipPoint, SwingVfxStyle style)
        {
            _base = basePoint;
            _tip = tipPoint;
            _style = style;
            _lit = true;
        }

        public void Begin(Vector3 basePoint, Vector3 tipPoint, SwingVfxStyle style)
        {
            End();
            Charge(basePoint, tipPoint, style);
            if (_strokes.Count >= MaxStrokes)
                Release(0);
            _open = _pool.Count > 0 ? _pool.Pop() : new Stroke();
            _open.Samples.Clear();
            _open.Style = style;
            _open.Seed = Next();
            _open.NextBolt = 0.25f;
            _open.Thrust = false;
            _open.Open = true;
            _open.Samples.Add(new Sample { Base = basePoint, Tip = tipPoint, Born = _time });
            _strokes.Add(_open);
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
            _flow = move / step;
            if (last.Distance <= 0f)
            {
                // A thrust moves along the blade, so its trail needs a sideways width.
                Vector3 axis = (tipPoint - basePoint).normalized;
                _open.Thrust = Mathf.Abs(Vector3.Dot(axis, _flow)) > 0.9f;
            }
            if (_open.Thrust)
            {
                Vector3 axis = (tipPoint - basePoint).normalized;
                Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
                side = (side + Vector3.Cross(axis, side) * 0.5f).normalized * (0.3f * Weight(_open.Style));
                if (last.Distance <= 0f)
                {
                    last.Base = last.Tip - side;
                    samples[samples.Count - 1] = last;
                }
                basePoint = tipPoint - side;
            }
            if (samples.Count >= MaxSamples)
                samples.RemoveAt(0);
            var next = new Sample { Base = basePoint, Tip = tipPoint, Born = Mathf.Max(last.Born, _time - age), Distance = last.Distance + step };
            samples.Add(next);

            if (next.Distance >= _open.NextBolt)
            {
                _open.NextBolt = next.Distance + (Detail > 1 ? 0.45f : 0.7f);
                EmitBolt(next, _open.Style);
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
            int steps = Mathf.Clamp(Mathf.CeilToInt(gap / 0.08f), 1, 16);
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector3 b = Vector3.Lerp(last.Base, basePoint, t);
                Vector3 d = Vector3.Slerp(from, to, t);
                Push(b, b + d, dt * (1f - t));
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
            _boltCount = 0;
            _charge = 0f;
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
            for (int i = 0; i < _boltCount; i++)
                _bolts[i].Position += delta;
        }

        public void Tick(float dt)
        {
            if (dt <= 0f)
                return;
            _time += dt;
            _charge = Mathf.MoveTowards(_charge, _lit ? 1f : 0f, dt * (_lit ? 16f : 6f));

            for (int s = _strokes.Count - 1; s >= 0; s--)
            {
                Stroke stroke = _strokes[s];
                var samples = stroke.Samples;
                float life = Life(stroke.Style);
                int dead = 0;
                while (dead < samples.Count - 1 && _time - samples[dead + 1].Born > life)
                    dead++;
                if (dead > 0)
                    samples.RemoveRange(0, dead);
                if (!stroke.Open && _time - samples[samples.Count - 1].Born >= life)
                    Release(s);
            }

            for (int i = _boltCount - 1; i >= 0; i--)
            {
                _bolts[i].Age += dt;
                if (_bolts[i].Age >= _bolts[i].Life)
                {
                    _bolts[i] = _bolts[--_boltCount];
                    continue;
                }
                _bolts[i].Position += _bolts[i].Velocity * dt;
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
                if (warp)
                    BuildWarp(stroke);
                BuildTrail(stroke);
                BuildFilaments(stroke, eye);
                BuildWind(stroke, eye);
            }
            for (int i = 0; i < _boltCount; i++)
            {
                Bolt b = _bolts[i];
                float fade = 1f - b.Age / b.Life;
                Vector3 dir = b.Velocity.normalized;
                Beam(b.Position - dir * b.Length, b.Position, 0.035f, b.Color, fade, ModeLaser, eye, i * 0.37f);
            }
            if (_charge > 0.001f)
                BuildBlade(eye);
        }

        static float Life(SwingVfxStyle style) => Mathf.Max(0.05f, style.trailLife);
        static float Weight(SwingVfxStyle style) => Mathf.Clamp(style.strength, 0.3f, 3f);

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

        void EmitBolt(Sample at, SwingVfxStyle style)
        {
            if (_boltCount >= MaxBolts)
                return;
            Vector3 outward = (at.Tip - at.Base).normalized;
            Vector3 normal = Vector3.Cross(_flow, outward).normalized;
            Vector3 dir = (_flow + outward * (0.05f + 0.2f * Next()) + normal * ((Next() - 0.5f) * 0.2f)).normalized;
            float w = Weight(style);
            _bolts[_boltCount++] = new Bolt
            {
                Position = Along(at, 0.85f + 0.4f * Next()),
                Velocity = dir * ((5f + 5f * Next()) * Mathf.Sqrt(w)),
                Life = 0.12f + 0.1f * Next(),
                Length = (0.35f + 0.4f * Next()) * w,
                Color = style.laser
            };
        }

        float Age(Stroke stroke, int i) => Mathf.Clamp01((_time - stroke.Samples[i].Born) / Life(stroke.Style));

        static Color Tint(Color c, float a) => new Color(c.r, c.g, c.b, a);
        static Vector4 Extra(Color c, float w) => new Vector4(c.r, c.g, c.b, w);

        static Vector3 Along(Sample p, float t) => p.Base + (p.Tip - p.Base) * t;

        void BuildTrail(Stroke stroke)
        {
            var samples = stroke.Samples;
            float w = Weight(stroke.Style);
            float outer = 1f + 0.06f * w;
            float inner = Mathf.Clamp(0.2f - 0.25f * (w - 1f), -0.1f, 0.6f);
            for (int i = 0; i < samples.Count; i++)
            {
                float age = Age(stroke, i);
                Sample p = samples[i];
                // The tail narrows toward the tip, which gives the crescent shape.
                float open = Mathf.Clamp01((p.Distance - samples[0].Distance) / 0.8f);
                float lo = Mathf.Lerp(inner, outer - 0.08f, Mathf.Max(age * age * age, (1f - open) * (1f - open)));
                Vector4 extra = Extra(stroke.Style.secondary, p.Distance);
                Color c = Tint(stroke.Style.primary, open);
                int row = Glow.Add(Along(p, lo), c, new Vector4(age, 0f, ModeTrail, stroke.Seed), extra);
                Glow.Add(Along(p, Mathf.Lerp(lo, outer, 0.5f)), c, new Vector4(age, 0.5f, ModeTrail, stroke.Seed), extra);
                Glow.Add(Along(p, outer), c, new Vector4(age, 1f, ModeTrail, stroke.Seed), extra);
                if (i > 0)
                    Glow.Bridge(row - 3, 3);
            }
        }

        void BuildFilaments(Stroke stroke, Vector3 eye)
        {
            float w = Weight(stroke.Style);
            int count = Detail > 1 ? 4 : 3;
            for (int f = 0; f < count; f++)
            {
                float at = f == 0 ? 1.04f : f == 1 ? 0.72f : f == 2 ? 1.22f + 0.08f * w : 0.48f;
                float width = (f == 0 ? 0.03f : 0.018f) * Mathf.Sqrt(w);
                Color c = f == 1 || f == 3 ? stroke.Style.secondary : stroke.Style.laser;
                Strand(stroke, eye, at, 0f, 0f, 0f, width, c, f == 0 ? 1f : 0.75f, ModeLaser, stroke.Seed + f * 0.21f);
            }
        }

        void BuildWind(Stroke stroke, Vector3 eye)
        {
            float w = Weight(stroke.Style);
            int count = Detail > 1 ? 6 : 4;
            Color air = Color.Lerp(stroke.Style.primary, new Color(0.55f, 0.7f, 0.85f), 0.55f);
            for (int k = 0; k < count; k++)
            {
                float u = k / (float)(count - 1);
                float at = Mathf.Lerp(0.5f, 1.5f, u);
                float lift = (k % 2 == 0 ? 1f : -1f) * (0.1f + 0.14f * u) * w;
                Strand(stroke, eye, at, lift, 0.25f * w, 0.08f * w, 0.035f * Mathf.Sqrt(w), air, 0.6f, ModeWind, stroke.Seed + k * 0.618f);
            }
        }

        void Strand(Stroke stroke, Vector3 eye, float at, float lift, float drift, float wave, float width, Color color, float alpha, float mode, float seed)
        {
            var samples = stroke.Samples;
            int n = samples.Count;
            Vector3 prev = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                Sample p = samples[i];
                float age = Age(stroke, i);
                Vector3 dir = p.Tip - p.Base;
                Vector3 flow = samples[Mathf.Min(i + 1, n - 1)].Tip - samples[Mathf.Max(i - 1, 0)].Tip;
                Vector3 normal = Vector3.Cross(flow, dir).normalized;
                float phase = p.Distance * 3.5f + seed * 20f - _time * 18f;
                Vector3 pos = Along(p, at + drift * age + wave * 0.6f * Mathf.Sin(phase) * (0.3f + age));
                pos += normal * (lift * (0.4f + age) + wave * Mathf.Cos(phase * 0.8f) * (0.3f + age));
                Vector3 tangent = flow.sqrMagnitude > 1e-8f ? flow : pos - prev;
                prev = pos;
                Vector3 side = Side(tangent, eye - pos) * (width * (1f - 0.6f * age));
                float fade = alpha * (mode == ModeWind ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(age * 0.9f + 0.1f)) : 1f - age) * Mathf.Clamp01(i / 2f);
                Color c = Tint(color, fade);
                Vector4 extra = Extra(stroke.Style.secondary, p.Distance);
                int row = Glow.Add(pos - side, c, new Vector4(age, -1f, mode, seed), extra);
                Glow.Add(pos + side, c, new Vector4(age, 1f, mode, seed), extra);
                if (i > 0)
                    Glow.Bridge(row - 2, 2);
            }
        }

        void BuildWarp(Stroke stroke)
        {
            var samples = stroke.Samples;
            int n = samples.Count;
            float w = Weight(stroke.Style);
            for (int i = 0; i < n; i++)
            {
                Sample p = samples[i];
                float age = Age(stroke, i);
                Vector3 flow = (samples[Mathf.Min(i + 1, n - 1)].Tip - samples[Mathf.Max(i - 1, 0)].Tip).normalized;
                float strength = w * (1f - age * age) * Mathf.Clamp01((p.Distance - samples[0].Distance) / 0.6f);
                var extra = new Vector4(flow.x, flow.y, flow.z, p.Distance);
                float outer = 1.6f + 0.15f * w + 0.3f * age;
                int row = Warp.Add(Along(p, 0.1f), Color.white, new Vector4(age, 0f, strength, stroke.Seed), extra);
                Warp.Add(Along(p, Mathf.Lerp(0.1f, outer, 0.5f)), Color.white, new Vector4(age, 0.5f, strength, stroke.Seed), extra);
                Warp.Add(Along(p, outer), Color.white, new Vector4(age, 1f, strength, stroke.Seed), extra);
                if (i > 0)
                    Warp.Bridge(row - 3, 3);
                if (i == n - 1 && stroke.Open)
                {
                    // Pressure front just ahead of the blade.
                    Vector3 lead = flow * (0.35f * w);
                    Warp.Add(Along(p, 0.1f) + lead, Color.white, new Vector4(age, 0f, 0f, stroke.Seed), extra);
                    Warp.Add(Along(p, Mathf.Lerp(0.1f, outer, 0.5f)) + lead, Color.white, new Vector4(age, 0.5f, 0f, stroke.Seed), extra);
                    Warp.Add(Along(p, outer) + lead, Color.white, new Vector4(age, 1f, 0f, stroke.Seed), extra);
                    Warp.Bridge(row, 3);
                }
            }
        }

        void BuildBlade(Vector3 eye)
        {
            Vector3 axis = _tip - _base;
            float length = axis.magnitude;
            if (length < 0.01f)
                return;
            Vector3 dir = axis / length;
            float w = Weight(_style);
            float k = Mathf.Sqrt(w);
            float a = _charge;
            float pulse = 0.88f + 0.12f * Mathf.Sin(_time * 70f);

            // Halo around the blade. The Floor look has no bloom, so the halo is geometry.
            Beam(_base - dir * 0.08f, _tip + dir * 0.15f, 0.2f * k, _style.primary, 0.8f * a, ModeGlow, eye, 0.1f);
            Beam(_base, _tip, 0.07f * k, _style.laser, a * pulse, ModeLaser, eye, 0.2f);

            // Twin rails beside the blade.
            Vector3 side = Side(dir, eye - (_base + _tip) * 0.5f);
            Vector3 rail = side * (0.055f * k);
            Beam(_base + rail + dir * (length * 0.1f), _tip + rail * 0.5f + dir * (0.2f * w), 0.022f * k, _style.secondary, a, ModeLaser, eye, 0.4f);
            Beam(_base - rail + dir * (length * 0.1f), _tip - rail * 0.5f + dir * (0.2f * w), 0.022f * k, _style.secondary, a, ModeLaser, eye, 0.6f);

            // Beam thrown past the tip while the blade is moving.
            float reach = Mathf.Min(length, 1f) * (_open != null ? 0.7f : 0.2f) * k * a;
            Beam(_tip - dir * 0.05f, _tip + dir * reach, 0.04f * k, _style.laser, a * pulse, ModeLaser, eye, 0.8f, true);

            // Flare at the tip.
            Vector3 view = (eye - _tip).normalized;
            Vector3 up = Vector3.Cross(view, side).normalized;
            if (up.sqrMagnitude < 0.5f)
                up = dir;
            float flare = 0.16f * k;
            Beam(_tip - up * flare, _tip + up * flare, flare, _style.primary, 0.7f * a, ModeGlow, eye, 0.3f);

            // Wind coiling around the blade.
            Vector3 u = Vector3.Cross(dir, Mathf.Abs(dir.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            Vector3 v = Vector3.Cross(dir, u);
            Color air = Color.Lerp(_style.primary, new Color(0.55f, 0.7f, 0.85f), 0.55f);
            const int segments = 20;
            int coils = Detail > 1 ? 3 : 2;
            for (int c = 0; c < coils; c++)
            {
                Vector3 prev = Vector3.zero;
                for (int i = 0; i <= segments; i++)
                {
                    float t = i / (float)segments;
                    float angle = t * 9f - _time * 30f + c * (Mathf.PI * 2f / coils);
                    float radius = (0.05f + 0.11f * Mathf.Sin(t * Mathf.PI)) * k;
                    Vector3 pos = _base + dir * (length * (t * 1.15f - 0.05f)) + (u * Mathf.Cos(angle) + v * Mathf.Sin(angle)) * radius;
                    Vector3 tangent = i == 0 ? dir : pos - prev;
                    prev = pos;
                    Vector3 s = Side(tangent, eye - pos) * (0.025f * k);
                    Color col = Tint(air, 0.55f * a * Mathf.Sin(t * Mathf.PI));
                    Vector4 extra = Extra(_style.secondary, t * 2f);
                    int row = Glow.Add(pos - s, col, new Vector4(t, -1f, ModeWind, c * 0.3f), extra);
                    Glow.Add(pos + s, col, new Vector4(t, 1f, ModeWind, c * 0.3f), extra);
                    if (i > 0)
                        Glow.Bridge(row - 2, 2);
                }
            }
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

        void Beam(Vector3 from, Vector3 to, float halfWidth, Color color, float alpha, float mode, Vector3 eye, float seed, bool pointed = false)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 1e-4f)
                return;
            Vector3 side = Side(axis, eye - (from + to) * 0.5f) * halfWidth;
            int row = 0;
            for (int i = 0; i <= 4; i++)
            {
                float t = i / 4f;
                float taper = i == 0 || i == 4 ? 0.15f : 1f;
                // Short caps keep long beams even.
                float cap = Mathf.Min(0.25f, halfWidth * 1.5f / length);
                float along = i == 1 ? cap : i == 3 ? 1f - cap : t;
                float fade = i == 0 || i == 4 ? 0.2f : 1f;
                if (pointed)
                {
                    along = t;
                    taper = 1f - t * 0.9f;
                    fade = 1f - t;
                }
                Vector3 pos = from + axis * along;
                Color c = Tint(color, alpha * fade);
                Vector4 extra = Extra(_style.secondary, along * length);
                int r = Glow.Add(pos - side * taper, c, new Vector4(along, -1f, mode, seed), extra);
                Glow.Add(pos + side * taper, c, new Vector4(along, 1f, mode, seed), extra);
                if (i == 0)
                    row = r;
                else
                    Glow.Bridge(row + (i - 1) * 2, 2);
            }
        }
    }
}
