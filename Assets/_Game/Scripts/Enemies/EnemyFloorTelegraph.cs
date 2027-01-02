using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Outlines the danger area of an enemy attack on the floor during its warning.
    /// Circles and travelling lanes are always drawn; the Lancer also shows its long thrust.
    /// </summary>
    public class EnemyFloorTelegraph : MonoBehaviour
    {
        const int CircleSegments = 40;
        const float Lift = 0.06f;

        SquadRobot _robot;
        FodderBehaviour _fodder;
        LineRenderer _line;
        readonly Vector3[] _circle = new Vector3[CircleSegments];
        readonly Vector3[] _lane = new Vector3[4];

        public static void Attach(SquadRobot robot, FodderBehaviour fodder)
        {
            var telegraph = robot.gameObject.AddComponent<EnemyFloorTelegraph>();
            telegraph._robot = robot;
            telegraph._fodder = fodder;
            telegraph._line = EnemyProps.Line("FloorTelegraph", robot.transform);
        }

        /// <summary>Whether this attack gets a floor outline, and how long its lane is.</summary>
        public static bool Covers(string moveId, EnemyHitData hit, out float length)
        {
            length = hit != null ? hit.range : 0f;
            if (hit == null || moveId == "rifle_beam")
                return false;
            if (hit.shape == EnemyHitShape.Circle)
                return true;
            if (hit.shape != EnemyHitShape.Line)
                return false;
            float travel = moveId == "lunging_stab" ? 6f : SquadRobot.FodderTravelDistance(moveId);
            if (travel > 0f)
            {
                length = travel;
                return true;
            }
            return moveId == "long_thrust" || moveId == "bear_slam";
        }

        void LateUpdate()
        {
            if (_robot == null || _line == null)
                return;
            var hit = _robot.ActiveHit;
            bool show = _robot.State == RobotState.Telegraph && _robot.CurrentTelegraph != TelegraphKind.None;
            float length = 0f;
            show = show && Covers(_robot.CurrentMoveId, hit, out length);
            _line.enabled = show;
            if (!show)
                return;

            Vector3 origin = transform.position;
            origin.y = (_fodder != null ? _fodder.FloorY : origin.y - 0.9f) + Lift;
            bool locked = _robot.FramesLeft <= _robot.LockFrames;

            if (hit.shape == EnemyHitShape.Circle)
            {
                if (_fodder != null && _fodder.TryGetImpactPoint(out Vector3 impact))
                {
                    origin = impact + Vector3.up * Lift;
                    locked = true;
                }
                for (int i = 0; i < CircleSegments; i++)
                {
                    float a = i * Mathf.PI * 2f / CircleSegments;
                    _circle[i] = origin + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * hit.range;
                }
                _line.positionCount = CircleSegments;
                _line.SetPositions(_circle);
            }
            else
            {
                Vector3 forward = transform.forward;
                forward.y = 0f;
                forward.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, forward) * (hit.width * 0.5f);
                if (_fodder != null)
                    length = _fodder.LaneLength(length);
                Vector3 end = origin + forward * length;
                _lane[0] = origin - side;
                _lane[1] = end - side;
                _lane[2] = end + side;
                _lane[3] = origin + side;
                _line.positionCount = 4;
                _line.SetPositions(_lane);
            }

            Color color = EnemyProps.TelegraphColor(_robot.CurrentTelegraph);
            _line.startColor = color;
            _line.endColor = color;
            _line.startWidth = locked ? 0.14f : 0.06f;
            _line.endWidth = _line.startWidth;
        }
    }
}
