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
        static readonly GameObject[] Pool = new GameObject[16];
        static int _poolIndex;
        static Material _scrapMaterial;

        static Material ScrapMaterial()
        {
            if (_scrapMaterial != null)
                return _scrapMaterial;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default");
            _scrapMaterial = shader != null ? new Material(shader) : Game.Data.GameAssets.Floor();
            if (_scrapMaterial != null)
                _scrapMaterial.color = new Color(0f, 0.941f, 1f);
            return _scrapMaterial;
        }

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
                var bit = Pool[_poolIndex];
                if (bit == null)
                {
                    bit = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bit.name = "ScrapBit";
                    Pool[_poolIndex] = bit;
                }
                _poolIndex = (_poolIndex + 1) % Pool.Length;
                bit.SetActive(true);
                bit.transform.position = source + Random.insideUnitSphere * 0.25f;
                bit.transform.localScale = Vector3.one * 0.12f;
                Object.Destroy(bit.GetComponent<Collider>());
                var renderer = bit.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.sharedMaterial = ScrapMaterial();
                var flyer = bit.GetComponent<ScrapBitFlyer>();
                if (flyer == null)
                    flyer = bit.AddComponent<ScrapBitFlyer>();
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
        LineRenderer _thread;
        static Material _threadMaterial;

        static Material ThreadMaterial()
        {
            if (_threadMaterial != null)
                return _threadMaterial;
            var source = Game.Data.GameAssets.Floor();
            if (source != null)
                _threadMaterial = source;
            else
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default");
                if (shader != null)
                    _threadMaterial = new Material(shader);
            }
            return _threadMaterial;
        }

        public void Begin(Transform palm, Vector3 fallback, float seconds)
        {
            _start = transform.position;
            _palm = palm;
            _fallback = fallback;
            _life = Mathf.Max(0.05f, seconds);
            _age = 0f;
            if (_thread == null)
                _thread = GetComponent<LineRenderer>();
            if (_thread == null)
                _thread = gameObject.AddComponent<LineRenderer>();
            _thread.enabled = true;
            _thread.positionCount = 2;
            _thread.startWidth = 0.025f;
            _thread.endWidth = 0.01f;
            _thread.sharedMaterial = ThreadMaterial();
            _thread.startColor = new Color(0f, 0.941f, 1f, 0.9f);
            _thread.endColor = new Color(0.75f, 0.95f, 1f, 0.4f);
        }

        void Update()
        {
            _age += Time.deltaTime;
            float u = Mathf.Clamp01(_age / _life);
            Vector3 end = _palm != null ? _palm.position : _fallback;
            transform.position = Vector3.Lerp(_start, end, u * u);
            if (_thread != null)
            {
                _thread.SetPosition(0, end);
                _thread.SetPosition(1, transform.position);
            }
            if (u >= 1f)
                gameObject.SetActive(false);
        }
    }
}
