using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Forward and inverse kinematics over a copy of a rig, in the space of the gameplay root
    /// (+X right, +Y up, +Z forward). Rotations are stored as offsets from the bind pose,
    /// so the result does not depend on how each FBX orients its bones.
    /// </summary>
    public class RigSkeleton
    {
        public readonly int Count;
        public readonly int[] Parent;
        public readonly Vector3[] RestPos;
        public readonly Vector3[] Pos;
        /// <summary>Accumulated rotation away from the bind pose.</summary>
        public readonly Quaternion[] Delta;
        /// <summary>Rotation of each bone relative to its parent, in bind-pose axes.</summary>
        public readonly Quaternion[] Local;
        public int Body = -1;
        public Vector3 BodyOffset;

        readonly Dictionary<string, int> _index = new Dictionary<string, int>();
        bool _dirty = true;

        public RigSkeleton(string[] names, int[] parents, Vector3[] restPos)
        {
            Count = names.Length;
            Parent = parents;
            RestPos = restPos;
            Pos = new Vector3[Count];
            Delta = new Quaternion[Count];
            Local = new Quaternion[Count];
            for (int i = 0; i < Count; i++)
            {
                string key = Normalize(names[i]);
                if (!_index.ContainsKey(key))
                    _index[key] = i;
            }
            Reset();
        }

        static string Normalize(string name)
        {
            return name.Replace("_", "").ToLowerInvariant();
        }

        public int Find(string name)
        {
            return _index.TryGetValue(Normalize(name), out int i) ? i : -1;
        }

        public void Reset()
        {
            for (int i = 0; i < Count; i++)
                Local[i] = Quaternion.identity;
            BodyOffset = Vector3.zero;
            _dirty = true;
        }

        public void Solve()
        {
            if (!_dirty)
                return;
            _dirty = false;
            for (int i = 0; i < Count; i++)
            {
                int p = Parent[i];
                if (p < 0)
                {
                    Pos[i] = RestPos[i];
                    Delta[i] = Local[i];
                }
                else
                {
                    Pos[i] = Pos[p] + Delta[p] * (RestPos[i] - RestPos[p]);
                    Delta[i] = Delta[p] * Local[i];
                }
                if (i == Body)
                    Pos[i] += BodyOffset;
            }
        }

        public void Invalidate()
        {
            _dirty = true;
        }

        public Vector3 At(int i)
        {
            Solve();
            return Pos[i];
        }

        public Quaternion DeltaOf(int i)
        {
            Solve();
            return Delta[i];
        }

        /// <summary>Adds a rotation expressed in the bone's bind-pose axes.</summary>
        public void Turn(int i, Quaternion q)
        {
            if (i < 0)
                return;
            Local[i] = q * Local[i];
            _dirty = true;
        }

        /// <summary>Adds a rotation expressed in root space.</summary>
        public void TurnInRoot(int i, Quaternion q)
        {
            if (i < 0)
                return;
            Solve();
            SetDelta(i, q * Delta[i]);
        }

        public void SetDelta(int i, Quaternion delta)
        {
            if (i < 0)
                return;
            Solve();
            int p = Parent[i];
            Local[i] = p < 0 ? delta : Quaternion.Inverse(Delta[p]) * delta;
            _dirty = true;
        }

        /// <summary>Points the segment from bone a to bone b along a root-space direction.</summary>
        public void Aim(int a, int b, Vector3 direction, float weight = 1f)
        {
            if (a < 0 || b < 0 || weight <= 0f || direction.sqrMagnitude < 1e-8f)
                return;
            Solve();
            Quaternion q = Quaternion.FromToRotation(Pos[b] - Pos[a], direction);
            if (weight < 1f)
                q = Quaternion.Slerp(Quaternion.identity, q, weight);
            SetDelta(a, q * Delta[a]);
        }

        /// <summary>Two-bone IK that brings bone c to target, bending toward pole.</summary>
        public void Reach(int a, int b, int c, Vector3 target, Vector3 pole)
        {
            if (a < 0 || b < 0 || c < 0)
                return;
            Solve();
            Vector3 pa = Pos[a];
            float l1 = (RestPos[b] - RestPos[a]).magnitude;
            float l2 = (RestPos[c] - RestPos[b]).magnitude;
            Vector3 to = target - pa;
            float d = Mathf.Clamp(to.magnitude, Mathf.Abs(l1 - l2) + 0.001f, (l1 + l2) * 0.999f);
            if (to.sqrMagnitude < 1e-10f)
                return;
            Vector3 dir = to.normalized;
            Vector3 bend = pole - dir * Vector3.Dot(pole, dir);
            if (bend.sqrMagnitude < 1e-8f)
                bend = Vector3.Cross(dir, Vector3.right);
            bend.Normalize();
            float along = (l1 * l1 - l2 * l2 + d * d) / (2f * d);
            float height = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - along * along));
            Vector3 knee = pa + dir * along + bend * height;
            Aim(a, b, knee - pa);
            Solve();
            Aim(b, c, pa + dir * d - Pos[b]);
        }

        /// <summary>Direction the middle joint bends in the bind pose, blended with a fallback.</summary>
        public Vector3 RestBend(int a, int b, int c, Vector3 fallback)
        {
            Vector3 axis = (RestPos[c] - RestPos[a]).normalized;
            Vector3 off = RestPos[b] - RestPos[a];
            off -= axis * Vector3.Dot(off, axis);
            float len = (RestPos[c] - RestPos[a]).magnitude;
            return (off / Mathf.Max(len, 1e-4f) * 6f + fallback).normalized;
        }

        public static Quaternion Pitch(float deg) => Quaternion.AngleAxis(deg, Vector3.right);
        public static Quaternion Yaw(float deg) => Quaternion.AngleAxis(deg, Vector3.up);
        public static Quaternion Roll(float deg) => Quaternion.AngleAxis(deg, Vector3.forward);
    }
}
