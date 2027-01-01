using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// A required jump-quest gap. The listed move still executes when stamina is empty.
    /// </summary>
    public class RequiredTraversal : MonoBehaviour
    {
        public string move = "double_jump";

        void OnTriggerStay(Collider other)
        {
            var resources = other.GetComponentInParent<PlayerResources>();
            if (resources != null)
                resources.MarkRequiredMove();
        }

        public static RequiredTraversal Place(string name, Vector3 center, Vector3 size, string move)
        {
            var go = new GameObject(name);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            var required = go.AddComponent<RequiredTraversal>();
            required.move = move;
            return required;
        }
    }
}
