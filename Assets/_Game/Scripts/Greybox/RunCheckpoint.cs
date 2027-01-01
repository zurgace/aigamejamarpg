using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class RunCheckpoint : MonoBehaviour
    {
        public string checkpointId = "CP0";
        public Vector3 respawn;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            var run = RunState.Ensure();
            run.SetCheckpoint(checkpointId, GameFlow.Sector1Scene, respawn);
            other.GetComponentInParent<ThirdPersonPlayerController>()?.SetCheckpoint(respawn);
        }
    }
}
