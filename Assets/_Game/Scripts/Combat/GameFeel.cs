using Game.Player;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Pooled impact sparks and optional camera shake.
    /// </summary>
    public static class GameFeel
    {
        public static bool ShakeEnabled
        {
            get => PlayerPrefs.GetInt("settings.shake", 1) == 1;
            set
            {
                PlayerPrefs.SetInt("settings.shake", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        static readonly GameObject[] Sparks = new GameObject[24];
        static int _next;

        public static void Impact(Vector3 point, bool wide)
        {
            int count = wide ? 12 : 8;
            for (int i = 0; i < count; i++)
                SpawnSpark(point, wide);
            if (!ShakeEnabled)
                return;
            var rig = Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            rig?.Shake(wide ? 0.08f : 0f, wide ? 0.12f : 0f);
        }

        static void SpawnSpark(Vector3 point, bool wide)
        {
            GameObject spark = Sparks[_next];
            if (spark == null)
            {
                spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spark.name = "ImpactSpark";
                Object.Destroy(spark.GetComponent<Collider>());
                spark.GetComponent<Renderer>().material.color = new Color(1f, 0.86f, 0.45f);
                Sparks[_next] = spark;
            }
            _next = (_next + 1) % Sparks.Length;
            spark.SetActive(true);
            spark.transform.position = point;
            spark.transform.localScale = Vector3.one * 0.06f;
            var flyer = spark.GetComponent<SparkFlyer>();
            if (flyer == null)
                flyer = spark.AddComponent<SparkFlyer>();
            flyer.Begin(point, wide ? 1.6f : 1.1f);
        }
    }

    public class SparkFlyer : MonoBehaviour
    {
        Vector3 _velocity;
        float _life;

        public void Begin(Vector3 origin, float speed)
        {
            transform.position = origin;
            _velocity = Random.onUnitSphere * speed;
            _velocity.y = Mathf.Abs(_velocity.y);
            _life = 0.25f;
        }

        void Update()
        {
            _life -= Time.unscaledDeltaTime;
            transform.position += _velocity * Time.unscaledDeltaTime;
            if (_life <= 0f)
                gameObject.SetActive(false);
        }
    }
}
