using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// After Lian's final deathblow, advance a started run to the Sector 3 card.
    /// Direct arena opens without a run stay in the fight.
    /// </summary>
    public class Sector1Flow : MonoBehaviour
    {
        bool _sawBoss;
        float _advanceAt = -1f;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            var boss = FindAnyObjectByType<DuelistBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && _advanceAt < 0f)
            {
                run.UnlockSector1Blueprint();
                run.CreditScrap("sector1_boss", 80);
                _advanceAt = Time.unscaledTime + 1.5f;
            }

            if (_advanceAt > 0f && Time.unscaledTime >= _advanceAt)
                GameFlow.Load(GameFlow.Sector3Scene);
        }
    }
}
