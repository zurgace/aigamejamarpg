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
            var kaede = FindAnyObjectByType<KaedeBossController>();
            bool alive = (boss != null && boss.IsAlive) || (kaede != null && kaede.IsAlive);
            if (alive)
                _sawBoss = true;

            if (!_started && run.Sector1BossDefeated)
            {
                _started = true;
                string bossId = boss != null && boss.Girl != null ? boss.Girl.id : kaede != null && kaede.Girl != null ? kaede.Girl.id : "G1";
                if (run.GearStripped(bossId))
                {
                    GameFlow.Load(GameFlow.Sector2Scene);
                    return;
                }
                var girl = kaede != null ? kaede.Girl : boss != null ? boss.Girl : null;
                Transform body = kaede != null ? kaede.transform : boss != null ? boss.transform : null;
                GearTearSequence.Ensure().Begin(
                    "sector1",
                    girl != null ? girl.id : "G1",
                    girl,
                    body,
                    80,
                    "sector1_boss",
                    GameFlow.Sector2Scene);
                return;
            }

            if (_sawBoss && !alive && !_started)
            {
                _started = true;
                var girl = kaede != null ? kaede.Girl : boss != null ? boss.Girl : null;
                Transform body = kaede != null ? kaede.transform : boss != null ? boss.transform : null;
                GearTearSequence.Ensure().Begin(
                    "sector1",
                    girl != null ? girl.id : "G1",
                    girl,
                    body,
                    80,
                    "sector1_boss",
                    GameFlow.Sector2Scene);
            }
        }
    }
}
