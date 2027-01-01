using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Ends the Sector 2 wall-run trial. The trial is never saved.
    /// </summary>
    public class WallRunTrialExit : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            PlayerResources.WallRunTrial = false;
            PlayerResources.InJumpQuest = false;
            var spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "S2_ShardBurnout";
            spark.transform.position = transform.position + Vector3.up;
            spark.transform.localScale = Vector3.one * 0.4f;
            Destroy(spark, 0.4f);
        }

        void OnGUI()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player == null || !PlayerResources.WallRunTrial)
                return;
            if (player.transform.position.z > 92f && player.transform.position.z < 104f)
                GUI.Label(new Rect(Screen.width * 0.5f - 240f, Screen.height * 0.7f, 480f, 28f), "Salvaged gear shard: wall run and wall jump until the exit.");
        }
    }
}
