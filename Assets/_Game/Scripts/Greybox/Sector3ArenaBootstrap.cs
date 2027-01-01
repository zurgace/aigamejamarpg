using Game.Bosses;
using Game.Data;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// 48 m Titan arena. Energy rings stay on the approach, never in this fight.
    /// </summary>
    public class Sector3ArenaBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            GreyboxPlay.CylinderFloor("TitanArena", 48f, new Color(0.23f, 0.24f, 0.28f));
            GreyboxPlay.RingWalls("TitanWall_", 24f, 8f);
            var cr8 = GreyboxPlay.Box("CR8_TitanCoreHousing", new Vector3(0f, 2f, 26f), new Vector3(4f, 4f, 4f), new Color(0.95f, 0.90f, 0.85f));

            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 0.9f, -18f);
            if (run.InRun)
            {
                run.SetCheckpoint("S3_ARENA", GameFlow.Sector3ArenaScene, spawn);
            }
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            EnsureConductor(player.transform, cr8.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            if (FindAnyObjectByType<Game.Player.TitanCameraFraming>() == null)
                new GameObject("TitanCameraFraming").AddComponent<Game.Player.TitanCameraFraming>();
            if (FindAnyObjectByType<Sector3Flow>() == null)
                new GameObject("Sector3Flow").AddComponent<Sector3Flow>();
        }

        void EnsureConductor(Transform player, Transform cr8)
        {
            GirlData girl = ResolveGirl();
            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = girl.displayName + "_Conductor";
            boss.transform.position = new Vector3(0f, 1f, 0f);
            boss.layer = 7;
            var controller = boss.AddComponent<ConductorBossController>();
            controller.Configure(
                LoadArchetype(girl),
                LoadSector(),
                girl,
                LoadTitan(),
                player,
                cr8);
        }

        static GirlData ResolveGirl()
        {
            var run = RunState.Instance;
            if (run != null && run.Lineup != null)
            {
                for (int i = 0; i < run.Lineup.sectorIds.Count; i++)
                {
                    if (run.Lineup.sectorIds[i] == "sector3")
                    {
                        var drawn = run.FindGirl(run.Lineup.bossIds[i]);
                        if (drawn != null)
                            return drawn;
                    }
                }
            }
            var astra = Resources.Load<GirlData>("Girls/Astra");
            return astra != null ? astra : ConductorContentFactory.CreateAstra();
        }

        static BossArchetypeData LoadArchetype(GirlData girl)
        {
            if (girl != null && girl.id == "G7")
            {
                var vela = Resources.Load<BossArchetypeData>("Boss/VelaArchetype");
                return vela != null ? vela : ConductorContentFactory.CreateVelaArchetype();
            }
            var asset = Resources.Load<BossArchetypeData>("Boss/ConductorArchetype");
            return asset != null ? asset : ConductorContentFactory.CreateConductorArchetype();
        }

        static SectorData LoadSector()
        {
            var asset = Resources.Load<SectorData>("Boss/Sector3");
            return asset != null ? asset : ConductorContentFactory.CreateSector3();
        }

        static TitanModuleData LoadTitan()
        {
            var asset = Resources.Load<TitanModuleData>("Boss/TitanModule");
            return asset != null ? asset : ConductorContentFactory.CreateTitanModule();
        }
    }
}
