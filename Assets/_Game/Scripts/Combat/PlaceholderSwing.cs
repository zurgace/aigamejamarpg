using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Whole-body stand-in for a katana swing while no swing clip plays.
    /// It follows the combat timer, so hit lag visibly holds the body mid-swing.
    /// Angles are Euler degrees for the visual root.
    /// </summary>
    public static class PlaceholderSwing
    {
        const float Lead = 0.07f;
        const float FollowThrough = 0.04f;

        public static Vector3 Pose(Vector3 from, Vector3 windUp, Vector3 finish, float time, float startup, float active, float recovery)
        {
            float lead = Mathf.Min(Lead, startup * 0.65f);
            float sweepStart = startup - lead;
            float sweepEnd = startup + active + Mathf.Min(FollowThrough, recovery * 0.5f);
            float end = startup + active + recovery;

            if (time < sweepStart)
                return Vector3.Lerp(from, windUp, Ease(time / sweepStart));
            if (time < sweepEnd)
            {
                float t = (time - sweepStart) / Mathf.Max(0.001f, sweepEnd - sweepStart);
                // With no wind-up time the swing opens at the contact pose.
                if (lead <= 0f)
                    t = Mathf.Lerp(0.4f, 1f, t);
                return Vector3.Lerp(windUp, finish, Ease(t));
            }
            return Vector3.Lerp(finish, Vector3.zero, Ease((time - sweepEnd) / Mathf.Max(0.001f, end - sweepEnd)));
        }

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
