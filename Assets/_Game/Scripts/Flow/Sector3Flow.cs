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
        float _advanceLeft = -1f;

        void Update()
        {
            var run = RunState.Instance;
            if (run == null || !run.InRun || PauseMenu.IsPaused)
                return;

            var boss = FindAnyObjectByType<ConductorBossController>();
            if (boss != null && boss.IsAlive)
                _sawBoss = true;

            if (_sawBoss && (boss == null || !boss.IsAlive) && _advanceLeft < 0f)
            {
                if (run.CreditScrap("sector3_boss", 120))
                {
                    var bossNow = FindAnyObjectByType<ConductorBossController>();
                    Vector3 source = bossNow != null ? bossNow.transform.position : Vector3.zero;
                    Game.Greybox.ScrapIntake.Play("sector3_boss", 120, Game.Greybox.ScrapIntakeKind.Enemy, source);
                    Game.Greybox.ScrapIntake.Play("sector3_gear", 1, Game.Greybox.ScrapIntakeKind.BossGear, source);
                }
                _advanceLeft = 2.5f;
            }

            if (_advanceLeft < 0f)
                return;
            _advanceLeft -= Time.unscaledDeltaTime;
            if (_advanceLeft <= 0f)
                GameFlow.Load(GameFlow.FinalScene);
        }
    }
}
