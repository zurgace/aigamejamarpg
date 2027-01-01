using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// After Lian's final deathblow, play the gear-tear beat, then advance to Sector 3.
    /// Direct arena opens without a run stay in the fight.
    /// </summary>
    public class Sector1Flow : MonoBehaviour
    {
        bool _sawBoss;
        bool _started;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            if (run.PendingGearTearSector == "sector1" && !_started)
            {
                _started = true;
                GearTearSequence.Ensure().RecoverAndAdvance();
                return;
            }

            var boss = FindAnyObjectByType<DuelistBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && !_started)
            {
                _started = true;
                var girl = boss != null ? boss.Girl : null;
                GearTearSequence.Ensure().Begin(
                    "sector1",
                    girl != null ? girl.id : "G1",
                    girl,
                    boss != null ? boss.transform : null,
                    80,
                    "sector1_boss",
                    GameFlow.Sector2Scene);
            }
        }
    }
}
