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

            if (combat != null)
            {
                float damage = 1f + 0.10f * run.TemperedEdge;
                float posture = 1f + 0.10f * run.PostureBreaker;
                combat.light1Damage *= damage;
                combat.light2Damage *= damage;
                combat.light3Damage *= damage;
                combat.heavyDamage *= damage;
                combat.light1Posture *= posture;
                combat.light2Posture *= posture;
                combat.light3Posture *= posture;
                combat.heavyPosture *= posture;
                combat.playerMaxHp += 20f * run.ReinforcedPlating;
            }

            if (movement != null)
                movement.airDashCharges = 1 + run.TwinThrusters;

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
