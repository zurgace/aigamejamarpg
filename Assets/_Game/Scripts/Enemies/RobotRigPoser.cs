using Game.Data;
using UnityEngine;
using static Game.Enemies.RigSkeleton;

namespace Game.Enemies
{
    public struct RigInput
    {
        public RobotState State;
        public string MoveId;
        public string HitId;
        /// <summary>Progress through the current telegraph, attack or recovery phase, 0 to 1.</summary>
        public float Phase;
        /// <summary>Velocity in root space, metres per second.</summary>
        public Vector3 Velocity;
        public bool Airborne;
        public bool Staggered;
        /// <summary>The Knight's shield is knocked aside.</summary>
        public bool GuardOpen;
    }

    /// <summary>
    /// Procedural skeletal poses for squad robots and fodder. Gameplay timers drive the poses;
    /// nothing here moves the gameplay root or decides hit timing.
    /// </summary>
    public class RobotRigPoser
    {
        struct Limb
        {
            public int A, B, C;
            public Vector3 Pole;
            public bool Has(int bone) => A == bone || B == bone || C == bone;
            public bool Valid => A >= 0 && B >= 0 && C >= 0;
        }

        readonly RigSkeleton _s;
        readonly RobotKind _kind;
        readonly Quaternion[] _shown;
        Vector3 _shownOffset;
        bool _primed;

        int _body, _spine, _chest, _neck, _head, _abdomen = -1;
        readonly int[] _tail = { -1, -1, -1 };
        readonly int[] _fangs = { -1, -1 };
        Limb[] _legs = new Limb[0];
        readonly Limb[] _arms = { new Limb { A = -1, B = -1, C = -1 }, new Limb { A = -1, B = -1, C = -1 } };
        readonly Vector3[] _feet = new Vector3[2];
        float _size;

        float _dt, _time, _gait, _move, _wind, _strike, _down, _dead, _flinch, _air, _open;
        Vector3 _dir = Vector3.forward;
        string _moveId = "", _hitId = "";

        public bool Bound { get; }
        public int RightHand => _arms[1].C;
        /// <summary>Direction a held blade points, in root space.</summary>
        public Vector3 BladeDirection { get; private set; } = Vector3.forward;
        /// <summary>Orientation of a held rifle or ring, in root space. Its origin sits in the right hand.</summary>
        public Quaternion WeaponRotation { get; private set; } = Quaternion.identity;

        // Bind-pose direction of the sword modelled into the Knight mesh.
        static readonly Vector3 KnightSwordRest = new Vector3(-0.55f, -0.9f, 0.62f).normalized;

        public RobotRigPoser(RigSkeleton skeleton, RobotKind kind, float seed = 0f)
        {
            _s = skeleton;
            _kind = kind;
            _shown = new Quaternion[skeleton.Count];
            _time = seed;
            _gait = seed;
            Bound = Bind();
            _s.Body = _body;
            if (TwoHanded)
                BindFists();
        }

        /// <summary>True for bones this poser rotates. Other bones follow their parents.</summary>
        public bool Drives(int bone)
        {
            if (bone < 0)
                return false;
            if (bone == _body || bone == _spine || bone == _chest || bone == _neck || bone == _head || bone == _abdomen)
                return true;
            if (System.Array.IndexOf(_tail, bone) >= 0 || System.Array.IndexOf(_fangs, bone) >= 0)
                return true;
            foreach (var limb in _legs)
            {
                if (limb.Has(bone))
                    return true;
            }
            return _arms[0].Has(bone) || _arms[1].Has(bone) || System.Array.IndexOf(_fingers, bone) >= 0
                || (TwoHanded && (bone == _fists[0].Clavicle || bone == _fists[1].Clavicle));
        }

        Limb MakeLimb(int a, int b, int c, Vector3 fallback)
        {
            var limb = new Limb { A = a, B = b, C = c };
            if (limb.Valid)
                limb.Pole = _s.RestBend(a, b, c, fallback);
            return limb;
        }

        Limb Chain(string prefix, Vector3 fallback, string end = "Foot")
        {
            return MakeLimb(_s.Find(prefix + "_Upper"), _s.Find(prefix + "_Lower"), _s.Find(prefix + "_" + end), fallback);
        }

        bool Bind()
        {
            switch (_kind)
            {
                case RobotKind.Dog:
                case RobotKind.Bear:
                case RobotKind.Boar:
                    _body = _s.Find("Hips");
                    _spine = _s.Find("Spine");
                    _chest = _s.Find("Chest");
                    _neck = _s.Find("Neck");
                    _head = _s.Find("Head");
                    for (int i = 0; i < 3; i++)
                        _tail[i] = _s.Find("Tail_" + (i + 1));
                    _legs = new[]
                    {
                        Chain("FrontLeg_L", Vector3.back), Chain("FrontLeg_R", Vector3.back),
                        Chain("RearLeg_L", Vector3.forward), Chain("RearLeg_R", Vector3.forward)
                    };
                    break;
                case RobotKind.Spider:
                    _body = _s.Find("Body");
                    _spine = _chest = _neck = -1;
                    _head = _s.Find("Head");
                    _abdomen = _s.Find("Abdomen");
                    _fangs[0] = _s.Find("Fang_L");
                    _fangs[1] = _s.Find("Fang_R");
                    _legs = new Limb[8];
                    for (int i = 0; i < 8; i++)
                        _legs[i] = Chain("Leg" + (i / 2 + 1) + (i % 2 == 0 ? "_L" : "_R"), Vector3.up);
                    break;
                case RobotKind.Hawk:
                    _body = _s.Find("Body");
                    _spine = -1;
                    _chest = _s.Find("Chest");
                    _neck = _s.Find("Neck");
                    _head = _s.Find("Head");
                    _tail[0] = _s.Find("Tail_1");
                    _tail[1] = _s.Find("Tail_2");
                    _arms[0] = Chain("Wing_L", Vector3.up, "Tip");
                    _arms[1] = Chain("Wing_R", Vector3.up, "Tip");
                    _legs = new[] { Chain("Leg_L", Vector3.back), Chain("Leg_R", Vector3.back) };
                    if (!_arms[0].Valid || !_arms[1].Valid)
                        return false;
                    break;
                default:
                    _body = _s.Find("Hips");
                    _spine = _s.Find("Spine");
                    _chest = _s.Find("Chest");
                    _neck = _s.Find("Neck");
                    _head = _s.Find("Head");
                    _legs = new Limb[2];
                    for (int i = 0; i < 2; i++)
                    {
                        string side = i == 0 ? "Left" : "Right";
                        _legs[i] = MakeLimb(_s.Find(side + "UpperLeg"), _s.Find(side + "LowerLeg"), _s.Find(side + "Foot"), Vector3.forward * 3f);
                        _arms[i] = MakeLimb(_s.Find(side + "UpperArm"), _s.Find(side + "LowerArm"), _s.Find(side + "Hand"), Vector3.back);
                        if (!_arms[i].Valid)
                            return false;
                    }
                    break;
            }
            if (_body < 0 || _head < 0)
                return false;
            foreach (var leg in _legs)
            {
                if (!leg.Valid)
                    return false;
            }
            _size = _s.RestPos[_legs[0].A].y;
            return _size > 0.01f;
        }

        public void Step(in RigInput input, float dt)
        {
            if (!Bound)
                return;
            _dt = dt;
            _time += dt;

            Vector3 flat = input.Velocity;
            if (_kind != RobotKind.Spider)
                flat.y = 0f;
            float speed = flat.magnitude;
            bool neutral = input.State == RobotState.Chase || input.State == RobotState.WaitingForToken || input.State == RobotState.Cloaked;
            bool gallop = input.State == RobotState.Attack && (input.MoveId == "bear_charge" || input.MoveId == "boar_pass" || input.MoveId == "dog_low_rush");
            float moveTarget = neutral ? Mathf.Clamp01(speed / 1.2f) : gallop ? 1f : 0f;
            _move = Ease(_move, moveTarget, 10f, dt);
            if (speed > 0.2f && neutral)
                _dir = Vector3.Lerp(_dir, flat / speed, 1f - Mathf.Exp(-10f * dt));
            else if (gallop)
                _dir = Vector3.forward;

            float stride = StrideLength();
            float cadence = Mathf.Min(speed / stride, _kind == RobotKind.Spider ? 4f : 3.2f);
            if (gallop)
                cadence = 3.5f;
            _gait = Mathf.Repeat(_gait + cadence * dt * Mathf.PI * 2f, Mathf.PI * 2f);

            if (!string.IsNullOrEmpty(input.MoveId) && (input.State == RobotState.Telegraph || input.State == RobotState.Attack))
            {
                _moveId = input.MoveId;
                _hitId = input.HitId ?? "";
            }

            float wind = 0f, strike = 0f, rate = 14f;
            switch (input.State)
            {
                case RobotState.Telegraph:
                    wind = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(input.Phase * 1.6f + 0.15f));
                    rate = 16f;
                    if (TwoHanded && input.Phase > 0.9f)
                    {
                        // Release just before contact so the blade is crossing the target when the hit lands.
                        strike = Mathf.Clamp01((input.Phase - 0.9f) / 0.1f) * 0.6f;
                        wind = 1f - strike;
                        rate = 45f;
                    }
                    break;
                case RobotState.Attack:
                    strike = 1f;
                    rate = TwoHanded ? 55f : 40f;
                    break;
                case RobotState.Recovery:
                    if (!string.IsNullOrEmpty(input.MoveId) && !input.Staggered)
                        strike = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((input.Phase - 0.25f) / 0.6f));
                    rate = 18f;
                    break;
            }
            // Single-frame active phases (shots) can fall between rendered frames.
            if (input.State == RobotState.Recovery && _wind > 0.5f && _strike < 0.5f && input.Phase < 0.2f && !input.Staggered)
            {
                _strike = 1f;
                _wind = 0f;
            }
            _wind = Ease(_wind, wind, rate, dt);
            _strike = Ease(_strike, strike, rate, dt);
            _down = Ease(_down, input.State == RobotState.Broken ? 1f : 0f, 8f, dt);
            _dead = Ease(_dead, input.State == RobotState.Shutdown ? 1f : 0f, 9f, dt);
            _flinch = Ease(_flinch, input.State == RobotState.Flinch || (input.Staggered && input.State != RobotState.Broken) ? 1f : 0f, 18f, dt);
            _air = Ease(_air, input.Airborne ? 1f : 0f, _primed ? 8f : 1000f, dt);
            _open = Ease(_open, input.GuardOpen ? 1f : 0f, 14f, dt);

            _s.Reset();
            switch (_kind)
            {
                case RobotKind.Dog:
                case RobotKind.Bear:
                case RobotKind.Boar:
                    PoseQuadruped();
                    break;
                case RobotKind.Spider:
                    PoseSpider();
                    break;
                case RobotKind.Hawk:
                    PoseHawk();
                    break;
                default:
                    PoseBiped();
                    break;
            }

            float k = _primed ? 1f - Mathf.Exp(-(input.State == RobotState.Attack ? 45f : 24f) * dt) : 1f;
            if (TwoHanded && _primed && (input.State == RobotState.Attack || (input.State == RobotState.Telegraph && input.Phase > 0.9f)))
                k = 1f - Mathf.Exp(-70f * dt);
            for (int i = 0; i < _s.Count; i++)
            {
                _shown[i] = _primed ? Quaternion.Slerp(_shown[i], _s.Local[i], k) : _s.Local[i];
                _s.Local[i] = _shown[i];
            }
            _shownOffset = Vector3.Lerp(_shownOffset, _s.BodyOffset, k);
            _s.BodyOffset = _shownOffset;
            _s.Invalidate();
            if (TwoHanded)
                HoldSword(k);
            _primed = true;
            _s.Solve();
        }

        float StrideLength()
        {
            switch (_kind)
            {
                case RobotKind.Spider: return 0.7f;
                case RobotKind.Dog: return 1.6f;
                case RobotKind.Boar: return 1.3f;
                case RobotKind.Bear: return 1.5f;
                default: return 1.5f;
            }
        }

        static float Ease(float from, float to, float rate, float dt)
        {
            return Mathf.Lerp(from, to, 1f - Mathf.Exp(-rate * dt));
        }

        float Mix(float wind, float strike) => wind * _wind + strike * _strike;

        Vector3 StepOffset(float phase, float reach, float lift)
        {
            float a = _gait + phase;
            float swing = Mathf.Sin(a);
            float up = Mathf.Max(0f, Mathf.Cos(a));
            return (_dir * (swing * reach) + Vector3.up * (up * lift)) * _move;
        }

        void Plant(in Limb leg, Vector3 offset, float weight = 1f)
        {
            Vector3 target = _s.RestPos[leg.C] + offset;
            if (weight < 1f)
                target = Vector3.Lerp(_s.At(leg.C), target, weight);
            _s.Reach(leg.A, leg.B, leg.C, target, leg.Pole);
            _s.SetDelta(leg.C, Quaternion.identity);
        }

        // ---------------------------------------------------------------- quadrupeds

        void PoseQuadruped()
        {
            float h = _size;
            bool dog = _kind == RobotKind.Dog, bear = _kind == RobotKind.Bear;
            float breathe = Mathf.Sin(_time * (dog ? 4f : 2.2f));
            float bob = Mathf.Sin(_gait * 2f) * 0.03f * h * _move;

            float drop = 0.06f * h + 0.04f * h * _move;
            float push = 0f, pitch = 0f, yaw = 0f, head = breathe * 2f, headYaw = 0f;
            float free = 0f; // front legs leave the floor
            float frontSwing = 0f, rearSwing = 0f, pawR = 0f, pawAcross = 0f;

            switch (_moveId)
            {
                case "dog_snap":
                    drop += Mix(0.18f, 0.08f) * h; push = Mix(-0.15f, 0.3f) * h;
                    pitch = Mix(6f, 4f); head = Mix(14f, -6f);
                    headYaw = Mix(0f, _hitId == "dog_snap_2" ? -14f : 14f);
                    break;
                case "dog_pounce":
                    drop += Mix(0.25f, -0.45f) * h; push = Mix(-0.15f, 0.2f) * h;
                    pitch = Mix(-10f, -6f); head = Mix(-8f, 4f);
                    free = _strike; frontSwing = 45f; rearSwing = -35f;
                    break;
                case "dog_low_rush":
                    drop += Mix(0.28f, 0.18f) * h; push = Mix(-0.1f, 0.1f) * h;
                    pitch = Mix(5f, 6f); head = Mix(18f, 22f);
                    break;
                case "bear_paw":
                    drop += Mix(0.02f, 0.1f) * h; push = Mix(-0.06f, 0.14f) * h;
                    pitch = Mix(-12f, 4f); yaw = Mix(12f, -14f); head = Mix(-6f, 8f);
                    pawR = Mathf.Max(_wind, _strike); pawAcross = _strike;
                    break;
                case "bear_slam":
                    drop += Mix(-0.02f, 0.16f) * h; push = Mix(-0.05f, 0.12f) * h;
                    pitch = Mix(-40f, 6f); head = Mix(22f, 10f);
                    free = _wind; frontSwing = 20f;
                    break;
                case "bear_charge":
                    drop += Mix(0.1f, 0.06f) * h; push = Mix(-0.1f, 0.05f) * h;
                    pitch = Mix(6f, 5f); head = Mix(22f, 18f);
                    break;
                case "boar_pass":
                    drop += Mix(0.06f, 0.02f) * h; push = Mix(-0.12f, 0.08f) * h;
                    pitch = Mix(2f, 2f); head = Mix(10f, 8f);
                    break;
                case "boar_toss":
                    drop += Mix(0.06f, 0.02f) * h; push = Mix(-0.1f, 0.2f) * h;
                    pitch = Mix(2f, -10f); head = Mix(10f, -24f);
                    break;
                case "boar_stamp":
                    drop += Mix(-0.1f, 0.1f) * h; pitch = Mix(-12f, 2f); head = Mix(-10f, 6f);
                    free = _wind; frontSwing = 25f;
                    break;
            }

            float slump = Mathf.Max(_down, _dead);
            float give = _kind == RobotKind.Boar ? 0.5f : 1f;
            drop += (0.3f * _down + 0.42f * _dead) * h * give;
            pitch += (8f * _down + 4f * _dead) * give - 8f * _flinch;
            head += (18f * _down + 20f * _dead) * give - 18f * _flinch;
            push -= 0.12f * h * _flinch;
            float roll = (bear ? 10f : 18f) * _dead;

            _s.BodyOffset = new Vector3(0f, -drop + bob + breathe * 0.008f * h, push);
            _s.Turn(_body, Yaw(yaw) * Pitch(pitch) * Roll(roll));
            _s.Turn(_spine, Pitch(breathe * 1f));
            _s.Turn(_chest, Yaw(Mathf.Sin(_gait) * 3f * _move));
            _s.Turn(_neck, Yaw(headYaw * 0.5f) * Pitch(head * 0.6f));
            _s.Turn(_head, Yaw(headYaw * 0.5f) * Pitch(head * 0.4f));
            for (int i = 0; i < 3; i++)
                _s.Turn(_tail[i], Yaw(Mathf.Sin(_time * 6f - i * 0.8f) * 10f * (1f - slump)) * Pitch(6f * slump));

            float reach = (dog ? 0.38f : bear ? 0.24f : 0.26f) * h;
            float lift = (dog ? 0.2f : 0.14f) * h;
            for (int i = 0; i < 4; i++)
            {
                var leg = _legs[i];
                bool front = i < 2;
                float phase = i == 0 || i == 3 ? 0f : Mathf.PI;
                Vector3 offset = StepOffset(phase, reach, lift);
                offset.z += (front ? 0.12f : -0.08f) * h * slump;
                float loose = front ? free : (rearSwing != 0f ? free : 0f);
                if (i == 1 && pawR > 0.01f)
                {
                    // Right forepaw: raised out to the side, then swept across.
                    Vector3 raised = new Vector3(0.55f, 0.1f, 0.8f);
                    Vector3 swept = new Vector3(-0.35f, -0.6f, 0.75f);
                    Vector3 aim = Vector3.Lerp(raised, swept, pawAcross);
                    Plant(leg, offset);
                    _s.Aim(leg.A, leg.B, aim, pawR);
                    _s.Aim(leg.B, leg.C, aim + new Vector3(-0.3f, -0.3f, 0.2f), pawR);
                    continue;
                }
                if (loose > 0.01f)
                {
                    float swing = front ? frontSwing : rearSwing;
                    Plant(leg, offset, 1f - loose);
                    _s.Turn(leg.A, Pitch(-swing * loose));
                    _s.Turn(leg.B, Pitch((front ? -15f : 15f) * loose));
                    continue;
                }
                Plant(leg, offset);
            }
        }

        // ---------------------------------------------------------------- spider

        void PoseSpider()
        {
            float h = _size;
            float breathe = Mathf.Sin(_time * 3f);
            float drop = 0.08f * h, push = 0f, pitch = 0f, head = 0f, fang = breathe * 5f, belly = breathe * 3f;
            float raise = 0f, stab = 0f, spread = 0f, tuck = 0f;
            switch (_moveId)
            {
                case "spider_bolt":
                    drop += Mix(0.1f, 0.05f) * h; push = Mix(-0.15f, -0.2f) * h;
                    pitch = Mix(-14f, -8f); head = Mix(-8f, 6f); fang += Mix(25f, 10f); belly += Mix(-12f, 6f);
                    break;
                case "spider_stab":
                    drop += Mix(0f, 0.15f) * h; push = Mix(-0.2f, 0.4f) * h;
                    pitch = Mix(-16f, 8f); raise = _wind; stab = _strike; fang += Mix(20f, 0f);
                    break;
                case "spider_drop":
                    drop += Mix(0.2f, 0.35f) * h; spread = _strike; tuck = _wind; pitch = Mix(10f, 4f);
                    break;
            }
            float slump = Mathf.Max(_down, _dead);
            drop += (0.3f * _down + 0.42f * _dead) * h - 0.1f * h * _flinch;
            pitch += 8f * slump - 12f * _flinch;
            push -= 0.2f * h * _flinch;
            spread = Mathf.Max(spread, slump);
            _s.BodyOffset = new Vector3(0f, -drop + breathe * 0.02f * h, push);
            _s.Turn(_body, Pitch(pitch));
            _s.Turn(_head, Pitch(head));
            _s.Turn(_abdomen, Pitch(-belly));
            _s.Turn(_fangs[0], Yaw(-fang));
            _s.Turn(_fangs[1], Yaw(fang));

            for (int i = 0; i < 8; i++)
            {
                var leg = _legs[i];
                int pair = i / 2, side = i % 2;
                float phase = (pair + side) % 2 == 0 ? 0f : Mathf.PI;
                Vector3 offset = StepOffset(phase, 0.35f * h, 0.3f * h);
                Vector3 outward = _s.RestPos[leg.C] - _s.RestPos[_body];
                outward.y = 0f;
                outward.Normalize();
                offset += outward * ((0.12f * spread - 0.25f * tuck) * h);
                if (pair == 0)
                {
                    offset += new Vector3(0f, 0.9f, 0.1f) * (h * raise) + new Vector3(side == 0 ? 0.2f : -0.2f, 0.35f, 0.8f) * (h * stab);
                }
                Vector3 target = _s.RestPos[leg.C] + offset;
                _s.Reach(leg.A, leg.B, leg.C, target, leg.Pole);
            }
        }

        // ---------------------------------------------------------------- hawk

        void PoseHawk()
        {
            float h = _size;
            float beat = _time * 11f;
            float flap = Mathf.Sin(beat);
            float ground = 1f - _air;

            // lift raises both wings; sweep folds them back.
            float lift = _air * (flap * 32f - 8f) + ground * -22f;
            float sweep = ground * 40f;
            float pitch = _air * (12f + 12f * _move) + ground * -6f;
            float yaw = 0f, head = -pitch * 0.6f, drop = 0f, talons = 0f;
            float rightLift = 0f, rightSweep = 0f;

            switch (_moveId)
            {
                case "hawk_talon":
                    lift = Mathf.Lerp(lift, 10f, _wind); sweep += Mix(25f, 55f);
                    lift = Mathf.Lerp(lift, -10f, _strike);
                    pitch += Mix(-15f, 30f); talons = Mathf.Max(_wind, _strike); head += Mix(10f, -15f);
                    break;
                case "hawk_stoop":
                    lift = Mathf.Lerp(lift, 25f, _wind); lift = Mathf.Lerp(lift, 15f, _strike);
                    sweep -= 40f * _strike * ground;
                    pitch += Mix(-12f, 20f); drop += Mix(0f, 0.25f) * h; talons = _strike;
                    break;
                case "hawk_wing":
                    yaw = Mix(25f, -30f); rightLift = Mix(35f, 20f); rightSweep = Mix(-10f, -70f);
                    pitch += Mix(-5f, 12f);
                    break;
            }
            float slump = Mathf.Max(_down, _dead);
            lift = Mathf.Lerp(lift, -25f, slump) + 15f * _flinch;
            sweep = Mathf.Lerp(sweep, 20f, slump);
            pitch += 18f * _down + 30f * _dead - 12f * _flinch;
            drop += (0.1f * _down + 0.2f * _dead) * h;
            head += 20f * slump;

            _s.BodyOffset = new Vector3(0f, -drop - flap * 0.12f * h * _air * (1f - _strike), 0f);
            _s.Turn(_body, Yaw(yaw) * Pitch(pitch));
            _s.Turn(_neck, Pitch(head * 0.5f));
            _s.Turn(_head, Pitch(head * 0.5f));
            _s.Turn(_tail[0], Pitch(25f * ground + pitch * ground + 6f * flap * _air));
            _s.Turn(_tail[1], Pitch(10f * ground));

            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                var wing = _arms[i];
                float up = lift + (i == 1 ? rightLift : 0f);
                float back = sweep + (i == 1 ? rightSweep : 0f);
                float lag = Mathf.Sin(beat - 0.9f) * 18f * _air * (1f - Mathf.Max(_wind, _strike));
                _s.Turn(wing.A, Yaw(side * back) * Roll(side * up));
                _s.Turn(wing.B, Yaw(side * back * 0.3f) * Roll(side * (lag - 10f * ground)));
                _s.Turn(wing.C, Yaw(side * back * 0.2f) * Roll(side * lag));

                var leg = _legs[i];
                _s.Turn(leg.A, Pitch(-pitch * ground + 25f * _air * (1f - talons) - 55f * talons));
                _s.Turn(leg.B, Pitch(15f * _air * (1f - talons)));
            }
        }

        // ---------------------------------------------------------------- bipeds

        static Vector3 Mirror(Vector3 v, int side) => side == 0 ? new Vector3(-v.x, v.y, v.z) : v;

        void Arm(int side, Vector3 upper, Vector3 lower, float weight = 1f)
        {
            var arm = _arms[side];
            Quaternion frame = _s.DeltaOf(_chest >= 0 ? _chest : _body);
            _s.Aim(arm.A, arm.B, frame * Mirror(upper, side), weight);
            _s.Aim(arm.B, arm.C, frame * Mirror(lower, side), weight);
        }

        void ArmBlend(int side, Vector3 u0, Vector3 l0, Vector3 u1, Vector3 l1, Vector3 u2, Vector3 l2)
        {
            float total = _wind + _strike;
            Vector3 u = u0, l = l0;
            if (total > 0.001f)
            {
                float t = _strike / total;
                float w = Mathf.Clamp01(total);
                u = Vector3.Slerp(u0.normalized, Vector3.Slerp(u1.normalized, u2.normalized, t), w);
                l = Vector3.Slerp(l0.normalized, Vector3.Slerp(l1.normalized, l2.normalized, t), w);
            }
            Arm(side, u, l);
        }

        void PoseBiped()
        {
            float h = _size;
            bool knight = _kind == RobotKind.Knight, gunner = _kind == RobotKind.Gunner;
            float breathe = Mathf.Sin(_time * 2.4f);
            float swing = Mathf.Sin(_gait) * _move;

            // Between attacks a biped stands and walks upright. The lowered stance is kept for
            // attacks, recoil, an open guard and collapse.
            float ready = Mathf.Max(Mathf.Clamp01((_wind + _strike) * 1.5f), Mathf.Max(_down, _dead));
            ready = Mathf.Max(ready, Mathf.Max(_open, _flinch * 0.6f));
            float upright = 1f - ready;

            float drop = (knight ? 0.06f : 0.07f) * h + 0.03f * h * _move;
            float lean = Mathf.Lerp(6f, 1.5f, upright) + Mathf.Lerp(8f, 5f, upright) * _move * Mathf.Max(0f, _dir.z) + breathe;
            float twist = swing * 8f, push = 0f, lunge = 0.08f * h;

            // Guard pose, written for the right arm.
            Vector3 ru = new Vector3(0.3f, -0.9f, 0.25f), rl = new Vector3(-0.1f, -0.1f, 1f);
            Vector3 lu = new Vector3(0.3f, -0.9f, 0.2f), ll = new Vector3(-0.2f, 0.2f, 1f);
            bool lancer = _kind == RobotKind.Lancer;
            if (gunner)
            {
                twist += Mathf.Lerp(20f, 12f, upright);
            }
            else if (knight)
            {
                ru = Vector3.Lerp(new Vector3(0.35f, -0.9f, 0.1f), new Vector3(0.7f, -0.7f, 0f), _open);
                rl = Vector3.Lerp(new Vector3(0.1f, -0.6f, 0.8f), new Vector3(0.5f, -0.8f, 0.4f), _open);
                lu = Vector3.Lerp(new Vector3(0.35f, -0.8f, 0.5f), new Vector3(1f, -0.25f, -0.25f), _open);
                ll = Vector3.Lerp(new Vector3(-0.6f, 0.1f, 0.8f), new Vector3(0.9f, -0.4f, 0.2f), _open);
                lean -= 14f * _open; twist -= 15f * _open; drop += 0.05f * h * _open;
            }
            else if (lancer)
            {
                ru = new Vector3(0.6f, -0.8f, 0.1f); rl = new Vector3(0.35f, -0.35f, 0.9f);
                lu = new Vector3(0.25f, -0.85f, 0.4f); ll = new Vector3(-0.3f, 0.3f, 1f);
            }

            Vector3 b0 = lancer ? new Vector3(0.75f, -0.3f, 0.65f) : Vector3.Lerp(new Vector3(0.1f, 0.35f, 1f), new Vector3(0.7f, -0.3f, 0.7f), _open);
            if (upright > 0.001f && (knight || lancer))
            {
                // Relaxed arms between attacks: the free arm hangs and the weapon is carried low.
                Vector3 iu, il, ib;
                float armSwing = swing * 0.25f * Mathf.Abs(_dir.z);
                Vector3 fu = new Vector3(0.26f, -1f, armSwing), fl = new Vector3(0.12f, -1f, 0.2f + armSwing);
                if (knight)
                {
                    iu = new Vector3(0.35f, -0.95f, 0.05f); il = new Vector3(0.2f, -0.8f, 0.55f); ib = new Vector3(0.25f, -0.55f, 0.8f);
                    fu = lu; fl = ll; // The shield stays raised while it blocks.
                }
                else
                {
                    iu = new Vector3(0.45f, -0.9f, 0.05f); il = new Vector3(0.35f, -0.65f, 0.65f); ib = new Vector3(0.75f, -0.4f, 0.55f);
                }
                ru = Vector3.Lerp(ru.normalized, iu.normalized, upright);
                rl = Vector3.Lerp(rl.normalized, il.normalized, upright);
                lu = Vector3.Lerp(lu.normalized, fu.normalized, upright);
                ll = Vector3.Lerp(ll.normalized, fl.normalized, upright);
                b0 = Vector3.Lerp(b0.normalized, ib.normalized, upright);
            }
            Vector3 b1 = b0, b2 = b0;
            Vector3 ru1 = ru, rl1 = rl, ru2 = ru, rl2 = rl, lu1 = lu, ll1 = ll, lu2 = lu, ll2 = ll;
            switch (TwoHanded ? "" : _moveId)
            {
                case "knight_cuts":
                {
                    bool back = _hitId == "knight_cut_2";
                    Vector3 outU = new Vector3(0.8f, 0.3f, 0.2f), outL = new Vector3(0.6f, 0.5f, 0.6f);
                    Vector3 inU = new Vector3(-0.1f, -0.2f, 1f), inL = new Vector3(-0.5f, -0.2f, 0.85f);
                    ru1 = back ? inU : outU; rl1 = back ? inL : outL;
                    ru2 = back ? outU : inU; rl2 = back ? outL : inL;
                    Vector3 bOut = new Vector3(0.6f, 0.75f, -0.2f), bIn = new Vector3(-0.8f, -0.15f, 0.6f);
                    b1 = back ? bIn : bOut; b2 = back ? new Vector3(0.8f, 0.1f, 0.6f) : bIn;
                    float sign = back ? -1f : 1f;
                    twist += Mix(30f, -30f) * sign; lean += Mix(-4f, 12f);
                    drop += Mix(0.04f, 0.08f) * h; lunge += Mix(0.05f, 0.2f) * h;
                    break;
                }
                case "spear_sweep":
                    ru1 = new Vector3(0.8f, -0.5f, -0.4f); rl1 = new Vector3(0.8f, -0.4f, -0.3f);
                    ru2 = new Vector3(-0.3f, -0.6f, 0.8f); rl2 = new Vector3(-0.9f, -0.3f, 0.4f);
                    b1 = new Vector3(0.9f, -0.15f, -0.4f); b2 = new Vector3(-0.8f, -0.15f, 0.6f);
                    twist += Mix(45f, -50f); lean += Mix(22f, 25f); drop += Mix(0.25f, 0.25f) * h;
                    break;
                case "long_thrust":
                case "lunging_stab":
                case "knight_thrust":
                    ru1 = new Vector3(0.4f, -0.5f, -0.8f); rl1 = new Vector3(-0.1f, 0.1f, 1f);
                    ru2 = new Vector3(-0.1f, 0f, 1f); rl2 = new Vector3(-0.1f, 0f, 1f);
                    if (knight)
                    {
                        rl1 = new Vector3(0f, -0.5f, 0.85f);
                        ru2 = new Vector3(0f, -0.3f, 1f); rl2 = new Vector3(0f, -0.55f, 0.85f);
                    }
                    b1 = Vector3.forward; b2 = Vector3.forward;
                    if (lancer)
                    {
                        ru1 = new Vector3(0.7f, -0.5f, -0.5f); rl1 = new Vector3(0.2f, 0.1f, 1f);
                        b1 = new Vector3(0.7f, 0.1f, 0.7f);
                    }
                    twist += Mix(35f, -25f); lean += Mix(4f, 20f);
                    drop += Mix(0.12f, 0.14f) * h; lunge += Mix(0.1f, 0.3f) * h; push = Mix(-0.08f, 0.12f) * h;
                    break;
                case "knight_bash":
                    lu1 = new Vector3(0.5f, -0.7f, 0.2f); ll1 = new Vector3(-0.7f, 0.1f, 0.7f);
                    lu2 = new Vector3(0f, -0.1f, 1f); ll2 = new Vector3(-0.6f, 0.1f, 0.8f);
                    twist += Mix(-30f, 25f); lean += Mix(0f, 16f);
                    drop += Mix(0.1f, 0.1f) * h; lunge += Mix(0.05f, 0.25f) * h;
                    break;
                case "aimed_shot":
                case "twin_shot":
                case "rifle_beam":
                    twist += Mix(15f, 15f); lean += Mix(4f, -6f); drop += Mix(0.05f, 0.05f) * h;
                    break;
                case "carbine_shove":
                    twist -= Mix(20f, 20f);
                    lean += Mix(-6f, 18f); lunge += Mix(0.05f, 0.22f) * h;
                    break;
            }

            if (TwoHanded)
            {
                PoseSword(h, out float sDrop, out float sLean, out float sTwist, out float sPush, out float sLunge);
                drop += sDrop; lean += sLean; twist += sTwist; push += sPush; lunge += sLunge;
            }

            float slump = Mathf.Max(_down, _dead);
            drop += (0.34f * _down + 0.5f * _dead) * h;
            lean += 28f * _down + 45f * _dead - 16f * _flinch;
            push -= 0.08f * h * _flinch;
            twist *= 1f - slump;

            float bob = Mathf.Cos(_gait * 2f) * 0.02f * h * _move;
            // Casual idle: weight rests a little toward the right leg and shifts slowly.
            float still = upright * (1f - _move);
            float sway = (0.012f + 0.006f * Mathf.Sin(_time * 0.9f)) * h * still;
            float tilt = (knight ? 0.5f : 1.5f) * still;
            _s.BodyOffset = new Vector3(sway, -drop + bob, push);
            if (TwoHanded)
            {
                // The hips turn into the swing with the shoulders.
                float hips = twist * 0.2f * Mathf.Clamp01(_wind + _strike);
                _s.Turn(_body, Yaw(hips) * Pitch(lean * 0.3f));
                _s.Turn(_spine, Yaw((twist - hips) * 0.5f) * Pitch(lean * 0.35f) * Roll(tilt));
                _s.Turn(_chest, Yaw((twist - hips) * 0.5f) * Pitch(lean * 0.35f));
            }
            else
            {
                _s.Turn(_body, Pitch(lean * 0.3f));
                _s.Turn(_spine, Yaw(twist * 0.5f) * Pitch(lean * 0.35f) * Roll(tilt));
                _s.Turn(_chest, Yaw(twist * 0.5f) * Pitch(lean * 0.35f));
            }
            _s.Turn(_neck, Yaw(-twist * 0.4f));
            _s.Turn(_head, Yaw(-twist * 0.4f) * Pitch(-lean * 0.5f * (1f - slump) + 20f * slump) * Roll(-tilt));

            float sideways = Mathf.Abs(_dir.x) * _move;
            for (int i = 0; i < 2; i++)
            {
                float phase = i == 0 ? 0f : Mathf.PI;
                Vector3 offset = StepOffset(phase, 0.32f * h, 0.16f * h);
                offset.z += (i == 0 ? lunge : -lunge) * (1f - _move) * (1f - slump);
                // Kneel: left foot forward, right knee toward the floor.
                offset.z += (i == 0 ? 0.25f : -0.4f) * h * _down + (i == 0 ? 0.1f : -0.3f) * h * _dead;
                if (upright > 0.001f)
                {
                    // Shorter side steps from a slightly wider base keep the feet from crossing.
                    Vector3 step = StepOffset(phase, 0.24f * h, 0.1f * h);
                    step.x = step.x * 0.5f + (i == 0 ? -0.08f : 0.08f) * h * sideways;
                    offset = Vector3.Lerp(offset, step + IdleFoot(i, knight ? 0.5f : 0.65f), upright);
                }
                _feet[i] = offset;
            }
            if (upright > 0.001f)
            {
                float stand = StandHeight(Mathf.Lerp(0.9985f, 0.995f, _move));
                _s.BodyOffset.y = Mathf.Lerp(_s.BodyOffset.y, stand, upright);
                _s.Invalidate();
            }

            for (int i = 0; i < 2; i++)
                Plant(_legs[i], _feet[i]);
            if (TwoHanded)
                return;

            if (gunner)
            {
                HoldRifle(slump, upright);
            }
            else
            {
                ArmBlend(1, ru, rl, ru1, rl1, ru2, rl2);
                ArmBlend(0, lu, ll, lu1, ll1, lu2, ll2);
            }
            if (slump > 0.01f && !gunner)
            {
                for (int i = 0; i < 2; i++)
                {
                    _s.Aim(_arms[i].A, _arms[i].B, Mirror(new Vector3(0.3f, -1f, 0.1f), i), slump);
                    _s.Aim(_arms[i].B, _arms[i].C, Mirror(new Vector3(0.1f, -1f, 0.4f), i), slump);
                }
            }

            float total = _wind + _strike;
            Vector3 blade = b0.normalized;
            if (total > 0.001f)
                blade = Vector3.Slerp(blade, Vector3.Slerp(b1.normalized, b2.normalized, _strike / total), Mathf.Clamp01(total));
            blade = Yaw(twist * 0.5f) * blade;
            blade = Vector3.Slerp(blade, (lancer ? new Vector3(1f, -0.1f, 0.3f) : new Vector3(0.3f, -0.1f, 1f)).normalized, slump);
            BladeDirection = _primed ? Vector3.Slerp(BladeDirection, blade, 1f - Mathf.Exp(-30f * _dt)) : blade;
            if (knight)
                _s.SetDelta(_arms[1].C, Quaternion.FromToRotation(KnightSwordRest, blade));
            if (lancer)
            {
                // The ring hangs upright at rest and lies flat for the sweep.
                float flat = _moveId == "spear_sweep" ? Mathf.Clamp01(total) : 0f;
                Vector3 up = Vector3.Slerp(new Vector3(-0.6f, 0.6f, 0.6f).normalized, Vector3.up, Mathf.Max(flat, slump));
                SetWeapon(Quaternion.LookRotation(BladeDirection, up));
            }
        }

        /// <summary>Brings a foot in under the hip from the wider bind pose, with the left foot slightly ahead.</summary>
        Vector3 IdleFoot(int i, float narrow)
        {
            float outward = i == 0 ? -1f : 1f;
            float spread = Mathf.Max(0f, (_s.RestPos[_legs[i].C].x - _s.RestPos[_legs[i].A].x) * outward);
            float ahead = (i == 0 ? 0.05f : -0.01f) * _size * (1f - _move);
            return new Vector3(-outward * spread * narrow, 0f, ahead);
        }

        /// <summary>Body height offset at which the more extended leg reaches this share of its length.</summary>
        float StandHeight(float extension)
        {
            float height = float.MaxValue;
            for (int i = 0; i < 2; i++)
            {
                var leg = _legs[i];
                float length = ((_s.RestPos[leg.B] - _s.RestPos[leg.A]).magnitude + (_s.RestPos[leg.C] - _s.RestPos[leg.B]).magnitude) * extension;
                Vector3 d = _s.At(leg.A) - (_s.RestPos[leg.C] + _feet[i]);
                float flat = d.x * d.x + d.z * d.z;
                height = Mathf.Min(height, _s.BodyOffset.y + Mathf.Sqrt(Mathf.Max(0f, length * length - flat)) - d.y);
            }
            return height;
        }

        void SetWeapon(Quaternion target)
        {
            WeaponRotation = _primed ? Quaternion.Slerp(WeaponRotation, target, 1f - Mathf.Exp(-30f * _dt)) : target;
        }

        Vector3 WeaponMix(Vector3 rest, Vector3 wind, Vector3 strike)
        {
            float total = _wind + _strike;
            if (total <= 0.001f)
                return rest;
            return Vector3.Lerp(rest, Vector3.Lerp(wind, strike, _strike / total), Mathf.Clamp01(total));
        }

        /// <summary>Places the rifle in front of the chest and reaches both hands onto it.</summary>
        void HoldRifle(float slump, float upright)
        {
            // Grip offsets from the point between the shoulders, in arm lengths.
            var right = _arms[1];
            var left = _arms[0];
            float reach = (_s.RestPos[right.B] - _s.RestPos[right.A]).magnitude + (_s.RestPos[right.C] - _s.RestPos[right.B]).magnitude;
            Vector3 shoulders = (_s.At(right.A) + _s.At(left.A)) * 0.5f;

            Vector3 grip = Vector3.Lerp(new Vector3(0.18f, -0.55f, 0.36f), new Vector3(0.14f, -0.62f, 0.34f), upright);
            Vector3 aim = Vector3.Lerp(new Vector3(-0.75f, -0.3f, 1f), new Vector3(-1f, -0.42f, 0.75f), upright);
            switch (_moveId)
            {
                case "aimed_shot":
                case "twin_shot":
                case "rifle_beam":
                {
                    float kick = _moveId == "rifle_beam" ? 0.2f : 1f;
                    grip = WeaponMix(grip, new Vector3(0.12f, -0.3f, 0.42f), new Vector3(0.12f, -0.3f + 0.04f * kick, 0.42f - 0.1f * kick));
                    aim = WeaponMix(aim, Vector3.forward, new Vector3(0f, 0.18f * kick, 1f));
                    break;
                }
                case "carbine_shove":
                    grip = WeaponMix(grip, new Vector3(0.25f, -0.4f, 0.35f), new Vector3(0.25f, -0.25f, 0.8f));
                    aim = WeaponMix(aim, new Vector3(-1f, 0.15f, 0.1f), new Vector3(-1f, 0.05f, 0.15f));
                    break;
            }
            grip = Vector3.Lerp(grip, new Vector3(0.2f, -0.65f, 0.35f), slump);
            aim = Vector3.Slerp(aim.normalized, new Vector3(-0.7f, -0.15f, 1f).normalized, slump);

            SetWeapon(Quaternion.LookRotation(aim.normalized, Vector3.up));
            BladeDirection = WeaponRotation * Vector3.forward;
            Vector3 hand = shoulders + grip * reach;
            _s.Reach(right.A, right.B, right.C, hand, new Vector3(0.6f, -1f, -0.2f));
            Vector3 fore = _s.At(right.C) + BladeDirection * RobotWeaponLayout.RifleForegrip;
            _s.Reach(left.A, left.B, left.C, fore, new Vector3(-0.6f, -1f, -0.2f));
        }

        // ---------------------------------------------------------------- two-handed sword

        /// <summary>Where the Striker holds its sword. Angles in degrees interpolate along the swing arc.</summary>
        struct SwordPose
        {
            /// <summary>Point between the hands, from between the shoulders, in arm lengths.</summary>
            public Vector3 Grip;
            public float Yaw, Pitch;
            /// <summary>0 keeps the elbows low, 1 lifts them out to the sides.</summary>
            public float Elbows;

            public SwordPose(float x, float y, float z, float yaw, float pitch, float elbows = 0f)
            {
                Grip = new Vector3(x, y, z);
                Yaw = yaw;
                Pitch = pitch;
                Elbows = elbows;
            }

            public static SwordPose Lerp(in SwordPose a, in SwordPose b, float t)
            {
                return new SwordPose
                {
                    Grip = Vector3.Lerp(a.Grip, b.Grip, t),
                    Yaw = Mathf.Lerp(a.Yaw, b.Yaw, t),
                    Pitch = Mathf.Lerp(a.Pitch, b.Pitch, t),
                    Elbows = Mathf.Lerp(a.Elbows, b.Elbows, t)
                };
            }
        }

        struct Fist
        {
            public Quaternion InverseRest;
            /// <summary>From the wrist to the centre of the closed fist, in bind-pose axes.</summary>
            public Vector3 Offset;
            public float Reach;
            public int Clavicle;
        }

        static readonly string[] FingerNames = { "Index", "Middle", "Ring", "Pinky" };
        static readonly string[] FingerJoints = { "Proximal", "Intermediate", "Distal" };
        static readonly float[] FingerCurl = { 65f, 80f, 45f };

        readonly Fist[] _fists = new Fist[2];
        int[] _fingers = new int[0];
        Quaternion[] _fingerCurl = new Quaternion[0];
        SwordPose _swordTarget, _sword;

        /// <summary>True when both hands stay on the sword in every pose.</summary>
        public bool TwoHanded => _kind == RobotKind.Striker && Bound;
        /// <summary>Centre of the right fist on the sword grip, in root space.</summary>
        public Vector3 GripPoint { get; private set; }

        /// <summary>Centre of one fist in the current pose, in root space. Side 0 is left.</summary>
        public Vector3 FistPoint(int side)
        {
            int hand = _arms[side].C;
            return _s.At(hand) + _s.DeltaOf(hand) * _fists[side].Offset;
        }

        void BindFists()
        {
            var fingers = new System.Collections.Generic.List<int>();
            var curl = new System.Collections.Generic.List<Quaternion>();
            for (int i = 0; i < 2; i++)
            {
                string side = i == 0 ? "Left" : "Right";
                var arm = _arms[i];
                float reach = (_s.RestPos[arm.B] - _s.RestPos[arm.A]).magnitude + (_s.RestPos[arm.C] - _s.RestPos[arm.B]).magnitude;
                Vector3 wrist = _s.RestPos[arm.C];
                int middle = _s.Find(side + "MiddleProximal"), index = _s.Find(side + "IndexProximal"), pinky = _s.Find(side + "PinkyProximal");
                Vector3 along = (wrist - _s.RestPos[arm.B]).normalized * (0.26f * reach);
                Vector3 thumb = Vector3.forward;
                if (middle >= 0 && index >= 0 && pinky >= 0)
                {
                    along = _s.RestPos[middle] - wrist;
                    thumb = _s.RestPos[index] - _s.RestPos[pinky];
                }
                Quaternion rest = Quaternion.LookRotation(along, thumb);
                Vector3 f = rest * Vector3.forward, t = rest * Vector3.up;
                Vector3 palm = Vector3.Cross(f, t) * (i == 0 ? -1f : 1f);
                _fists[i] = new Fist
                {
                    InverseRest = Quaternion.Inverse(rest),
                    Offset = f * (along.magnitude * 0.8f) + palm * (along.magnitude * 0.28f),
                    Reach = reach,
                    Clavicle = _s.Find(side + "Shoulder")
                };
                Vector3 axis = Vector3.Cross(f, palm);
                foreach (var finger in FingerNames)
                {
                    for (int j = 0; j < FingerJoints.Length; j++)
                    {
                        int bone = _s.Find(side + finger + FingerJoints[j]);
                        if (bone < 0)
                            break;
                        fingers.Add(bone);
                        curl.Add(Quaternion.AngleAxis(FingerCurl[j], axis));
                    }
                }
            }
            _fingers = fingers.ToArray();
            _fingerCurl = curl.ToArray();
        }

        /// <summary>Picks the Striker's sword pose and the body motion that drives it.</summary>
        void PoseSword(float h, out float drop, out float lean, out float twist, out float push, out float lunge)
        {
            float swing = Mathf.Sin(_gait) * _move;
            var rest = new SwordPose(0.12f + swing * 0.03f, -0.6f, 0.62f, 22f, -26f);
            SwordPose wind = rest, hit = rest;
            drop = lean = twist = push = lunge = 0f;
            switch (_moveId)
            {
                case "slash_string":
                    if (_hitId == "slash_2")
                    {
                        // Rising backhand out of the first cut's follow-through.
                        wind = new SwordPose(-0.22f, -0.55f, 0.62f, -65f, -12f, 0.4f);
                        hit = new SwordPose(0.22f, -0.15f, 0.7f, 45f, 30f, 0.5f);
                        twist = Mix(-50f, 45f); lean = Mix(10f, 10f);
                    }
                    else
                    {
                        // Falling cut from over the right shoulder.
                        wind = new SwordPose(0.22f, 0.1f, 0.6f, 70f, 50f, 0.6f);
                        hit = new SwordPose(-0.2f, -0.5f, 0.72f, -45f, -22f, 0.3f);
                        twist = Mix(50f, -45f); lean = Mix(-8f, 20f);
                    }
                    drop = Mix(0.06f, 0.12f) * h; lunge = Mix(0.06f, 0.26f) * h; push = Mix(-0.06f, 0.12f) * h;
                    break;
                case "delayed_cut":
                    wind = new SwordPose(0f, 0.8f, 0.58f, 0f, 125f, 1f);
                    hit = new SwordPose(0f, -0.55f, 0.85f, 0f, -32f);
                    lean = Mix(-14f, 28f);
                    drop = Mix(0.05f, 0.18f) * h; lunge = Mix(0.08f, 0.32f) * h; push = Mix(-0.08f, 0.14f) * h;
                    break;
                case "low_sweep":
                    wind = new SwordPose(0.24f, -0.55f, 0.65f, 95f, -20f, 0.5f);
                    hit = new SwordPose(-0.22f, -0.55f, 0.75f, -90f, -20f, 0.5f);
                    twist = Mix(65f, -70f); lean = Mix(24f, 28f);
                    drop = Mix(0.24f, 0.26f) * h; lunge = Mix(0.08f, 0.16f) * h; push = Mix(-0.04f, 0.08f) * h;
                    break;
            }

            float total = _wind + _strike;
            SwordPose pose = rest;
            if (total > 0.001f)
                pose = SwordPose.Lerp(rest, SwordPose.Lerp(wind, hit, _strike / total), Mathf.Clamp01(total));
            pose = SwordPose.Lerp(pose, new SwordPose(0.15f, -0.3f, 0.62f, 30f, 55f, 0.4f), _flinch);
            float slump = Mathf.Max(_down, _dead);
            pose = SwordPose.Lerp(pose, new SwordPose(0.2f, -0.55f, 0.75f, 45f, -15f), slump);
            _swordTarget = pose;
        }

        /// <summary>Closes both hands on the sword. Runs after smoothing so the grip never opens.</summary>
        void HoldSword(float k)
        {
            _sword = _primed ? SwordPose.Lerp(_sword, _swordTarget, k) : _swordTarget;
            for (int i = 0; i < _fingers.Length; i++)
                _s.Local[_fingers[i]] = _fingerCurl[i];
            _s.Invalidate();

            Quaternion chest = _s.DeltaOf(_chest >= 0 ? _chest : _body);
            // Lift the shoulders to carry the sword overhead.
            float lift = Mathf.Clamp01(_sword.Grip.y / 0.7f) * 25f;
            for (int i = 0; i < 2; i++)
            {
                int clavicle = _fists[i].Clavicle;
                if (clavicle < 0)
                    continue;
                _s.Local[clavicle] = Roll(i == 0 ? -lift : lift);
            }
            _s.Invalidate();
            Vector3 left = _s.At(_arms[0].A), right = _s.At(_arms[1].A);
            Vector3 shoulders = (left + right) * 0.5f;
            float reach = Mathf.Min(_fists[0].Reach, _fists[1].Reach);

            // The hands follow the chest. The blade keeps the chest's turn but only part of its pitch.
            Vector3 ahead = chest * Vector3.forward;
            ahead.y = 0f;
            Quaternion level = ahead.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(ahead, Vector3.up) : Quaternion.identity;
            Quaternion frame = Quaternion.Slerp(level, chest, 0.3f);
            Vector3 blade = (frame * Yaw(_sword.Yaw) * Pitch(-_sword.Pitch)) * Vector3.forward;

            Vector3 centre = shoulders + chest * (_sword.Grip * reach);
            float half = RobotWeaponLayout.SwordGripSpacing * 0.5f;

            // Keep the hands in front of the torso and the face while blending between poses.
            Vector3 local = Quaternion.Inverse(chest) * (centre - shoulders);
            float clear = Mathf.Lerp(0.45f, 0.55f, (local.y / reach + 0.3f) / 0.6f) * reach;
            if (local.z < clear)
                centre += chest * new Vector3(0f, 0f, clear - local.z);

            // Keep the tip out of the floor.
            float length = half + RobotWeaponLayout.SwordBladeStart + RobotWeaponLayout.SwordLength;
            float lowest = Mathf.Clamp((0.06f - centre.y) / length, -1f, 0.5f);
            if (blade.y < lowest)
            {
                Vector3 flat = new Vector3(blade.x, 0f, blade.z);
                flat = flat.sqrMagnitude > 1e-6f ? flat.normalized : level * Vector3.forward;
                blade = flat * Mathf.Sqrt(1f - lowest * lowest) + Vector3.up * lowest;
            }

            Quaternion handL = FistRotation(0, left, centre, blade, chest);
            Quaternion handR = FistRotation(1, right, centre, blade, chest);
            Vector3 wristL = -blade * half - handL * _fists[0].Offset;
            Vector3 wristR = blade * half - handR * _fists[1].Offset;
            for (int i = 0; i < 12; i++)
            {
                centre = WithinReach(centre, left - wristL, _fists[0].Reach * 0.98f);
                centre = WithinReach(centre, right - wristR, _fists[1].Reach * 0.98f);
            }

            Vector3 pole = Vector3.Lerp(new Vector3(0.8f, -1f, -0.1f), new Vector3(1f, -0.3f, 0.4f), _sword.Elbows);
            _s.Reach(_arms[0].A, _arms[0].B, _arms[0].C, centre + wristL, chest * Mirror(pole, 0));
            _s.Reach(_arms[1].A, _arms[1].B, _arms[1].C, centre + wristR, chest * pole);
            _s.SetDelta(_arms[0].C, handL);
            _s.SetDelta(_arms[1].C, handR);

            GripPoint = centre + blade * half;
            BladeDirection = blade;
            // The flat of the blade faces across the swing, with its edge leading.
            Vector3 edge = (frame * Yaw(_sword.Yaw) * Pitch(-_sword.Pitch)) * Vector3.up;
            WeaponRotation = Quaternion.LookRotation(blade, Vector3.Cross(blade, edge));
        }

        Quaternion FistRotation(int side, Vector3 shoulder, Vector3 centre, Vector3 blade, Quaternion chest)
        {
            Vector3 toward = (centre - shoulder).normalized;
            // Blend in a steady direction so the wrist cannot flip when the blade lines up with the arm.
            Vector3 steady = chest * new Vector3(side == 0 ? 0.6f : -0.6f, -0.5f, 0.6f);
            Vector3 fingers = toward + steady * 0.35f;
            fingers -= blade * Vector3.Dot(fingers, blade);
            if (fingers.sqrMagnitude < 1e-4f)
                fingers = Vector3.Cross(blade, chest * Vector3.right);
            return Quaternion.LookRotation(fingers, blade) * _fists[side].InverseRest;
        }

        static Vector3 WithinReach(Vector3 point, Vector3 anchor, float reach)
        {
            Vector3 d = point - anchor;
            float m = d.magnitude;
            return m > reach ? anchor + d * (reach / m) : point;
        }
    }
}
