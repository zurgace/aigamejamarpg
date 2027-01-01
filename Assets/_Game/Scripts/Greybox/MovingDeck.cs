using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Deterministic floating-building shuttle. Offset is measured from the reference pose.
    /// </summary>
    public class MovingDeck : MonoBehaviour
    {
        public Vector3 axis = Vector3.right;
        public float amplitude = 4f;
        public float period = 6f;
        public float phase;
        public bool shuttle;
        public float hold = 1.5f;
        public float travel = 1.5f;

        Vector3 _origin;
        Vector3 _last;

        void Awake()
        {
            _origin = transform.position;
            _last = _origin;
        }

        void Update()
        {
            float t = Mathf.Repeat(Time.time + phase, period);
            float offset = shuttle ? Shuttle(t) : Lateral(t);
            Vector3 next = _origin + axis.normalized * offset;
            Vector3 delta = next - _last;
            transform.position = next;
            _last = next;
            Carry(delta);
        }

        float Lateral(float t)
        {
            // Hold, excursion +amp and back, hold, excursion -amp and back.
            float quarter = period * 0.25f;
            int part = Mathf.Min(3, (int)(t / quarter));
            float u = (t - part * quarter) / quarter;
            if (part == 0 || part == 2)
                return 0f;
            float sign = part == 1 ? 1f : -1f;
            return sign * amplitude * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * u);
        }

        float Shuttle(float t)
        {
            if (t < hold)
                return 0f;
            t -= hold;
            if (t < travel)
                return amplitude * 2f * Smooth(t / travel);
            t -= travel;
            if (t < hold)
                return amplitude * 2f;
            t -= hold;
            if (t < travel)
                return amplitude * 2f * (1f - Smooth(t / travel));
            return 0f;
        }

        static float Smooth(float u)
        {
            u = Mathf.Clamp01(u);
            return u * u * (3f - 2f * u);
        }

        void Carry(Vector3 delta)
        {
            if (delta.sqrMagnitude < 0.000001f)
                return;
            var player = FindAnyObjectByType<Game.Player.ThirdPersonPlayerController>();
            if (player == null)
                return;
            Vector3 p = player.transform.position;
            var col = GetComponentInChildren<Collider>();
            if (col != null)
            {
                Bounds bounds = col.bounds;
                if (p.x < bounds.min.x - 0.4f || p.x > bounds.max.x + 0.4f)
                    return;
                if (p.z < bounds.min.z - 0.4f || p.z > bounds.max.z + 0.4f)
                    return;
                if (p.y < bounds.max.y - 0.2f || p.y > bounds.max.y + 2.2f)
                    return;
            }
            else
            {
                Vector3 local = p - transform.position;
                if (Mathf.Abs(local.x) > transform.localScale.x * 0.5f + 0.4f)
                    return;
                if (Mathf.Abs(local.z) > transform.localScale.z * 0.5f + 0.4f)
                    return;
                if (p.y < transform.position.y || p.y > transform.position.y + 2.2f)
                    return;
            }
            player.GetComponent<CharacterController>().Move(delta);
        }
    }
}
