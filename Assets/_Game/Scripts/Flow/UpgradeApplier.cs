using Game.Data;
using Game.Player;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Applies run upgrades onto runtime copies of the tuning assets.
    /// </summary>
    public static class UpgradeApplier
    {
        public static void Apply(GameObject player, CombatTuning combat, MovementTuning movement)
        {
            var run = RunState.Instance;
            if (player == null || run == null || !run.InRun)
                return;

            if (movement != null)
                movement.airDashCharges = 1;

            var vitals = player.GetComponent<PlayerVitals>();
            if (vitals != null)
            {
                if (vitals.Hp <= 0f || vitals.MaxHp <= 0f)
                    vitals.Configure(combat);
                else
                    vitals.ApplyTuning(combat);
            }
            player.GetComponent<KatanaCombatController>()?.Configure(combat);
        }
    }
}
