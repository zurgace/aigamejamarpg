using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    public class Sector2Flow : MonoBehaviour
    {
        bool _sawBoss;
        bool _started;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            if (run.PendingGearTearSector == "sector2" && !_started)
            {
                _started = true;
                GearTearSequence.Ensure().RecoverAndAdvance();
                return;
            }

            var boss = FindAnyObjectByType<IrisBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && !_started)
            {
                _started = true;
                var girl = boss != null ? boss.Girl : null;
                GearTearSequence.Ensure().Begin(
                    "sector2",
                    girl != null ? girl.id : "G6",
                    girl,
                    boss != null ? boss.transform : null,
                    100,
                    "sector2_boss",
                    null);
            }
        }
    }
}
