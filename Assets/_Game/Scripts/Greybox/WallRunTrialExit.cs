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
        }

        void OnGUI()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player == null || !PlayerResources.WallRunTrial)
                return;
            if (player.transform.position.z > 92f && player.transform.position.z < 104f)
                GUI.Label(new Rect(Screen.width * 0.5f - 220f, Screen.height * 0.7f, 440f, 28f), "Trial rig: wall-run and wall-jump in this course only.");
        }
    }
}
