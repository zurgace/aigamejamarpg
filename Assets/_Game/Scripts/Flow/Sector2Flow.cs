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

            var boss = Game.Combat.Sector2BossLookup.Find();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (!_started && run.Sector2BossDefeated)
            {
                _started = true;
                run.UnlockAcrobatics();
                if (boss == null || boss.Girl == null || !run.GearStripped(boss.Girl.id))
                {
                    var girl = boss != null ? boss.Girl : null;
                    var body = boss as MonoBehaviour;
                    GearTearSequence.Ensure().Begin(
                        "sector2",
                        girl != null ? girl.id : "G6",
                        girl,
                        body != null ? body.transform : null,
                        100,
                        "sector2_boss",
                        null);
                }
                return;
            }

            if (_sawBoss && (boss == null || !boss.IsAlive) && !_started)
            {
                _started = true;
                var girl = boss != null ? boss.Girl : null;
                var body = boss as MonoBehaviour;
                GearTearSequence.Ensure().Begin(
                    "sector2",
                    girl != null ? girl.id : "G6",
                    girl,
                    body != null ? body.transform : null,
                    100,
                    "sector2_boss",
                    null);
            }
        }
    }
}
