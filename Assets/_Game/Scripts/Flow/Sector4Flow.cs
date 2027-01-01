using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// After Miyako's final deathblow, play the gear-tear and stay in the Lantern Ward.
    /// </summary>
    public class Sector4Flow : MonoBehaviour
    {
        bool _sawBoss;
        bool _started;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            if (run.PendingGearTearSector == "sector4" && !_started)
            {
                _started = true;
                GearTearSequence.Ensure().RecoverAndAdvance();
                return;
            }

            var boss = FindAnyObjectByType<MiyakoBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && !_started)
            {
                _started = true;
                var girl = boss != null ? boss.Girl : null;
                GearTearSequence.Ensure().Begin(
                    "sector4",
                    girl != null ? girl.id : "G9",
                    girl,
                    boss != null ? boss.transform : null,
                    120,
                    "sector4_boss",
                    "");
            }
        }
    }
}
