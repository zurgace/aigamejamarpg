using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class BossGate : MonoBehaviour
    {
        public string destinationScene;
        public string checkpointId = "CP2";
        public string checkpointScene;
        public Vector3 checkpointPosition = new Vector3(0f, -25.1f, 646f);

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            var run = RunState.Ensure();
            string scene = string.IsNullOrEmpty(checkpointScene) ? GameFlow.Sector1Scene : checkpointScene;
            string dest = string.IsNullOrEmpty(destinationScene) ? GameFlow.BossScene : destinationScene;
            run.SetCheckpoint(checkpointId, scene, checkpointPosition);
            GameFlow.Load(dest);
        }
    }
}
