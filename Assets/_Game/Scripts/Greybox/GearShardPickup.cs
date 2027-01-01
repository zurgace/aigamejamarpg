using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Sector 2 trial shard. Grants wall run and wall jump only inside the jump quest.
    /// </summary>
    public class GearShardPickup : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            PlayerResources.WallRunTrial = true;
            gameObject.SetActive(false);
        }

        void OnGUI()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player == null || !gameObject.activeInHierarchy)
                return;
            if (Vector3.Distance(player.transform.position, transform.position) < 3f)
                GUI.Label(new Rect(Screen.width * 0.5f - 240f, Screen.height * 0.7f, 480f, 28f), "Salvaged gear shard: wall run and wall jump until the exit.");
        }
    }
}
