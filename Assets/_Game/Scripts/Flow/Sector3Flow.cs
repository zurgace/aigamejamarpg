using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// After the Titan shrink, play the gear-tear beat, then advance to the Cradle Chamber.
    /// </summary>
    public class Sector3Flow : MonoBehaviour
    {
        bool _sawBoss;
        bool _started;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            if (run.PendingGearTearSector == "sector3" && !_started)
            {
                _started = true;
                GearTearSequence.Ensure().RecoverAndAdvance();
                return;
            }

            var boss = FindAnyObjectByType<ConductorBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && !_started)
            {
                _started = true;
                var girl = boss != null ? boss.Girl : null;
                GearTearSequence.Ensure().Begin(
                    "sector3",
                    girl != null ? girl.id : "G3",
                    girl,
                    boss != null ? boss.transform : null,
                    120,
                    "sector3_boss",
                    Sector4Route.AfterSector3());
            }
        }
    }
}
