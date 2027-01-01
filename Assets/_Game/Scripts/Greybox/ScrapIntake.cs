using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public enum ScrapIntakeKind
    {
        Enemy = 0,
        Cache = 1,
        BossGear = 2
    }

    /// <summary>
    /// Presentation-only salvage pull. Scrap is already credited when this starts.
    /// </summary>
    public static class ScrapIntake
    {
        public const float Radius = 8f;
        public const float PullSeconds = 0.40f;

        public static void Play(string sourceId, int amount, ScrapIntakeKind kind, Vector3 source)
        {
            if (amount <= 0 || string.IsNullOrEmpty(sourceId))
                return;
            CombatEvents.RaiseScrapIntake(sourceId, amount, kind.ToString());
            var player = Object.FindAnyObjectByType<HeroLook>();
            Transform palm = player != null ? player.LeftPalm : null;
            Vector3 fallback = player != null ? player.transform.position + Vector3.left * 0.4f : source;
            int bits = Mathf.Clamp(amount / 4, 2, 6);
            for (int i = 0; i < bits; i++)
            {
                var bit = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bit.name = "ScrapBit";
                bit.transform.position = source + Random.insideUnitSphere * 0.25f;
                bit.transform.localScale = Vector3.one * 0.12f;
                Object.Destroy(bit.GetComponent<Collider>());
                GreyboxPlay.Tint(bit, i % 2 == 0
                    ? new Color(0.55f, 0.78f, 0.80f)
                    : new Color(0.62f, 0.64f, 0.66f));
                var flyer = bit.AddComponent<ScrapBitFlyer>();
                flyer.Begin(palm, fallback, PullSeconds);
            }
        }
    }

    public class ScrapBitFlyer : MonoBehaviour
    {
        Vector3 _start;
        Transform _palm;
        Vector3 _fallback;
        float _life;
        float _age;

        public void Begin(Transform palm, Vector3 fallback, float seconds)
        {
            _start = transform.position;
            _palm = palm;
            _fallback = fallback;
            _life = Mathf.Max(0.05f, seconds);
        }

        void Update()
        {
            _age += Time.deltaTime;
            float u = Mathf.Clamp01(_age / _life);
            Vector3 end = _palm != null ? _palm.position : _fallback;
            transform.position = Vector3.Lerp(_start, end, u * u);
            if (u >= 1f)
                Destroy(gameObject);
        }
    }
}
