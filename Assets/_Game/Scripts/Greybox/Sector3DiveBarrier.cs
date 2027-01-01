using Game.Flow;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Invisible dive-takeoff seal. It stays up until Hall B is cleared,
    /// and it opens on load when the save is already past Hall B.
    /// </summary>
    public class Sector3DiveBarrier : MonoBehaviour
    {
        public static bool ShouldOpen(RunState run)
        {
            if (run == null)
                return false;
            if (PastHallB(run.CheckpointId))
                return true;
            return run.SquadCleared("S3_S2") && run.SquadCleared("S3_S3");
        }

        public static bool PastHallB(string checkpointId)
        {
            return checkpointId == "S3-JQ"
                || checkpointId == "C1"
                || checkpointId == "C2"
                || checkpointId == "C3"
                || checkpointId == "S3_CP1"
                || checkpointId == "S3_GATE"
                || checkpointId == "S3_ARENA";
        }

        void Update()
        {
            if (!ShouldOpen(RunState.Instance))
                return;
            foreach (var col in GetComponentsInChildren<Collider>())
                col.enabled = false;
            enabled = false;
        }
    }
}
