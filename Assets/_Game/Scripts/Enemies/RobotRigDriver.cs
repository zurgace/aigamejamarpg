using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Poses the bones of a spawned robot model from its SquadRobot state.
    /// No driver is attached when the bones are not recognised.
    /// </summary>
    public class RobotRigDriver : MonoBehaviour
    {
        SquadRobot _robot;
        FodderBehaviour _fodder;
        Transform _frame;
        Transform[] _bones;
        Quaternion[] _rest;
        bool[] _driven;
        Vector3 _origin;
        RigSkeleton _skeleton;
        RobotRigPoser _poser;
        Transform _blade;
        Transform _weapon;
        Vector3 _lastPosition;
        Vector3 _velocity;
        float _deadTime;
        float _fall, _fallSpeed;

        public RobotRigPoser Poser => _poser;

        public static RobotRigDriver Attach(GameObject model, Transform frame, SquadRobot robot, RobotKind kind, FodderBehaviour fodder = null)
        {
            if (model == null || frame == null || robot == null)
                return null;
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
            if (skin == null)
                return null;

            var list = new List<Transform>();
            var parents = new List<int>();
            for (int i = 0; i < model.transform.childCount; i++)
                Collect(model.transform.GetChild(i), -1, list, parents);
            int n = list.Count;
            var names = new string[n];
            var pos = new Vector3[n];
            var rest = new Quaternion[n];
            Vector3 origin = frame.InverseTransformPoint(model.transform.position);
            Quaternion toFrame = Quaternion.Inverse(frame.rotation);
            for (int i = 0; i < n; i++)
            {
                names[i] = list[i].name;
                pos[i] = frame.InverseTransformPoint(list[i].position) - origin;
                rest[i] = toFrame * list[i].rotation;
            }

            var skeleton = new RigSkeleton(names, parents.ToArray(), pos);
            var poser = new RobotRigPoser(skeleton, kind, Random.value * 6f);
            if (!poser.Bound)
                return null;

            foreach (var animator in model.GetComponentsInChildren<Animator>(true))
            {
                animator.applyRootMotion = false;
                animator.enabled = false;
            }
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                Bounds b = r.localBounds;
                b.Expand(b.size.magnitude * 0.5f);
                r.localBounds = b;
            }

            var driver = model.AddComponent<RobotRigDriver>();
            driver._robot = robot;
            driver._fodder = fodder;
            driver._frame = frame;
            driver._bones = list.ToArray();
            driver._rest = rest;
            driver._driven = new bool[n];
            for (int i = 0; i < n; i++)
                driver._driven[i] = poser.Drives(i);
            driver._origin = origin;
            driver._skeleton = skeleton;
            driver._poser = poser;
            driver._lastPosition = robot.transform.position;
            if (kind == RobotKind.Striker)
                driver._blade = robot.transform.Find("ShardlineEdge");
            driver.Apply(0f);
            return driver;
        }

        public void HoldWeapon(Transform weapon)
        {
            _weapon = weapon;
            PlaceWeapon();
        }

        void PlaceWeapon()
        {
            if (_weapon != null && _poser.RightHand >= 0)
            {
                Vector3 at = _poser.TwoHanded ? GripPosition() : _bones[_poser.RightHand].position;
                _weapon.SetPositionAndRotation(at, _frame.rotation * _poser.WeaponRotation);
            }
        }

        Vector3 GripPosition() => _frame.TransformPoint(_origin + _poser.GripPoint) + Vector3.down * _fall;

        static void Collect(Transform t, int parent, List<Transform> list, List<int> parents)
        {
            if (t.GetComponent<Renderer>() != null)
                return;
            int index = list.Count;
            list.Add(t);
            parents.Add(parent);
            for (int i = 0; i < t.childCount; i++)
                Collect(t.GetChild(i), index, list, parents);
        }

        void LateUpdate()
        {
            if (_robot == null || _poser == null)
            {
                enabled = false;
                return;
            }
            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;
            if (_robot.State == RobotState.Shutdown)
            {
                _deadTime += dt;
                // A Hawk or Spider shut down above the floor leaves its root there; drop only the model.
                float drop = _fodder != null ? Mathf.Max(0f, _robot.transform.position.y - _fodder.FloorY) : 0f;
                if (_fall < drop)
                {
                    _fallSpeed += 14f * dt;
                    _fall = Mathf.Min(drop, _fall + _fallSpeed * dt);
                }
                if (_deadTime > 1.5f && _fall >= drop)
                {
                    enabled = false;
                    return;
                }
            }
            Vector3 now = _robot.transform.position;
            Vector3 step = now - _lastPosition;
            _lastPosition = now;
            // Ignore teleports such as a Hawk landing.
            Vector3 v = step.sqrMagnitude > 4f ? Vector3.zero : step / dt;
            _velocity = Vector3.Lerp(_velocity, v, 1f - Mathf.Exp(-12f * dt));
            Apply(dt);
        }

        void Apply(float dt)
        {
            var input = new RigInput
            {
                State = _robot.State,
                MoveId = _robot.CurrentMoveId,
                HitId = _robot.CurrentHitId,
                Phase = _robot.PhaseProgress,
                Velocity = _frame.InverseTransformDirection(_velocity),
                Airborne = _fodder != null && _fodder.Airborne,
                Staggered = _robot.Recoiling || (_fodder != null && _fodder.Staggered),
                GuardOpen = _fodder != null && _fodder.GuardOpen
            };
            _poser.Step(input, dt);

            Quaternion frameRot = _frame.rotation;
            int body = _skeleton.Body;
            _bones[body].position = _frame.TransformPoint(_origin + _skeleton.Pos[body]) + Vector3.down * _fall;
            for (int i = 0; i < _bones.Length; i++)
            {
                if (_driven[i])
                    _bones[i].rotation = frameRot * _skeleton.Delta[i] * _rest[i];
            }

            if (_blade != null && _poser.TwoHanded)
            {
                Vector3 dir = frameRot * _poser.BladeDirection;
                float ahead = RobotWeaponLayout.SwordBladeStart + _blade.lossyScale.z * 0.5f;
                _blade.SetPositionAndRotation(GripPosition() + dir * ahead, frameRot * _poser.WeaponRotation);
            }
            PlaceWeapon();
        }
    }
}
