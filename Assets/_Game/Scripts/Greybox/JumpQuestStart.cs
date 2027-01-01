using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Jump-quest start. Entering sets stamina to full.
    /// </summary>
    public class JumpQuestStart : MonoBehaviour
    {
        public bool grantWallRunTrial;

        void OnTriggerEnter(Collider other)
        {
            var resources = other.GetComponentInParent<PlayerResources>();
            if (resources == null)
                return;
            resources.RefillStamina();
            PlayerResources.InJumpQuest = true;
            if (grantWallRunTrial)
                PlayerResources.WallRunTrial = true;
        }

        public static void Place(string name, Vector3 center, bool trial)
        {
            var go = new GameObject(name);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(10f, 4f, 4f);
            var start = go.AddComponent<JumpQuestStart>();
            start.grantWallRunTrial = trial;
        }
    }
}
