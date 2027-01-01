using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class ScrapPickup : MonoBehaviour
    {
        public string cacheId;
        public int amount;
        public float collectRadius;

        void Start()
        {
            if (RunState.Ensure().CacheCollected(cacheId))
                gameObject.SetActive(false);
        }

        void Update()
        {
            if (collectRadius <= 0f)
                return;
            var player = FindAnyObjectByType<PlayerVitals>();
            if (player == null)
                return;
            Vector3 delta = player.transform.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude <= collectRadius)
                Collect();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            Collect();
        }

        void Collect()
        {
            if (RunState.Ensure().CollectCache(cacheId, amount))
            {
                ScrapIntake.Play(cacheId, amount, ScrapIntakeKind.Cache, transform.position);
                gameObject.SetActive(false);
            }
        }
    }
}
