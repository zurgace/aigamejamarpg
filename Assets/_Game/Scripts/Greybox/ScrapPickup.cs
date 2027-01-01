using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class ScrapPickup : MonoBehaviour
    {
        public string cacheId;
        public int amount;

        void Start()
        {
            if (RunState.Ensure().CacheCollected(cacheId))
                gameObject.SetActive(false);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            if (RunState.Ensure().CollectCache(cacheId, amount))
                gameObject.SetActive(false);
        }
    }
}
