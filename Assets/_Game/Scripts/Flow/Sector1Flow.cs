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
        float _advanceLeft = -1f;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            var boss = FindAnyObjectByType<DuelistBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && _advanceLeft < 0f)
            {
                run.UnlockSector1Blueprint();
                run.CreditScrap("sector1_boss", 80);
                _advanceLeft = 1.5f;
            }

            if (_advanceLeft < 0f)
                return;
            _advanceLeft -= Time.unscaledDeltaTime;
            if (_advanceLeft <= 0f)
                GameFlow.Load(GameFlow.Sector3Scene);
        }
    }
}
