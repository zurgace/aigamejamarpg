using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    public class BossGate : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null)
                return;
            var run = RunState.Ensure();
            run.SetCheckpoint("CP2", GameFlow.Sector1Scene, new Vector3(0f, -25.1f, 646f));
            GameFlow.Load(GameFlow.BossScene);
        }
    }
}
