using Game.Bosses;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// After the Titan's final deathblow, award scrap and advance to the Cradle Chamber.
    /// </summary>
    public class Sector3Flow : MonoBehaviour
    {
        bool _sawBoss;
        float _advanceAt = -1f;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            var boss = FindAnyObjectByType<ConductorBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && _advanceAt < 0f)
            {
                run.CreditScrap("sector3_boss", 120);
                _advanceAt = Time.unscaledTime + 2.5f;
            }

            if (_advanceAt > 0f && Time.unscaledTime >= _advanceAt)
                GameFlow.Load(GameFlow.FinalScene);
        }
    }
}
