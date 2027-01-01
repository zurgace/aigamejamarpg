using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Clears jump-quest traversal flags when the player leaves the quest.
    /// </summary>
    public class JumpQuestExit : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            PlayerResources.ClearTraversalFlags();
        }

        public static void Place(string name, Vector3 center)
        {
            var go = new GameObject(name);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(10f, 4f, 4f);
            go.AddComponent<JumpQuestExit>();
        }
    }
}
