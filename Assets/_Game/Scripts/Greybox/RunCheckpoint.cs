using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class RunCheckpoint : MonoBehaviour
    {
        public string checkpointId = "CP0";
        public Vector3 respawn;
        public string sceneName;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            var run = RunState.Ensure();
            if (run.HasReturnAnchor)
                return;
            string scene = string.IsNullOrEmpty(sceneName) ? GameFlow.Sector1Scene : sceneName;
            string previous = run.CheckpointId;
            run.SetCheckpoint(checkpointId, scene, respawn);
            if (run.CheckpointId == checkpointId || run.CheckpointId == previous)
                other.GetComponentInParent<ThirdPersonPlayerController>()?.SetCheckpoint(run.CheckpointPosition);
        }
    }
}
