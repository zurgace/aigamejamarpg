using Game.Bosses;
using Game.Data;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Cradle Chamber greybox. Plinths and holograms use a neutral tint, not purple.
    /// </summary>
    public class CradleChamberBootstrap : MonoBehaviour
    {
        static readonly Vector3[] Plinths =
        {
            new Vector3(0f, 0f, -14f),
            new Vector3(13.31f, 0f, -4.33f),
            new Vector3(8.23f, 0f, 11.33f),
            new Vector3(-8.23f, 0f, 11.33f),
            new Vector3(-13.31f, 0f, -4.33f)
        };

        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            GreyboxPlay.CylinderFloor("CradleFloor", 40f, new Color(0.23f, 0.24f, 0.28f));
            GreyboxPlay.RingWalls("CradleWall_", 20f, 8f);
            BuildPlinths();
            var cradle = GreyboxPlay.Box("Cradle", new Vector3(0f, 1.5f, 22f), new Vector3(8f, 3f, 6f), new Color(0.45f, 0.48f, 0.52f));
            cradle.name = "Cradle";

            Vector3 spawn = new Vector3(0f, 0.9f, -17.5f);
            var run = RunState.Ensure();
            if (run.InRun)
                run.SetCheckpoint("FINAL_GATE", GameFlow.FinalScene, new Vector3(0f, 0.9f, -17.5f));
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            EnsureEngine(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            if (FindAnyObjectByType<EndingBeat>() == null)
                new GameObject("EndingBeat").AddComponent<EndingBeat>();
        }

        void BuildPlinths()
        {
            var run = RunState.Ensure();
            var operators = run.Lineup != null ? run.Lineup.operatorIds : null;
            for (int i = 0; i < Plinths.Length; i++)
            {
                var plinth = GreyboxPlay.Box("Plinth_" + (i + 1), Plinths[i] + Vector3.up * 0.5f, new Vector3(4f, 1f, 4f), new Color(0.55f, 0.58f, 0.62f));
                GirlData girl = null;
                if (operators != null && i < operators.Count)
                    girl = run.FindGirl(operators[i]);
                var holo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                holo.name = "Hologram_" + (i + 1);
                holo.transform.position = Plinths[i] + Vector3.up * 2f;
                holo.transform.localScale = new Vector3(2f, 1f, 2f);
                Color tint = girl != null ? Color.Lerp(girl.palettePrimary, new Color(0.55f, 0.75f, 0.78f), 0.45f) : new Color(0.55f, 0.75f, 0.78f);
                holo.GetComponent<Renderer>().material.color = tint;
                var collider = holo.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
            }
        }

        void EnsureEngine(Transform player)
        {
            var engine = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            engine.name = "HeptarchEngine";
            engine.transform.position = new Vector3(0f, 6f, 12f);
            engine.transform.localScale = new Vector3(4f, 6f, 4f);
            engine.layer = 7;
            var controller = engine.AddComponent<HeptarchBossController>();
            controller.Configure(CreateFinalSector(), player);
        }

        static SectorData CreateFinalSector()
        {
            var sector = ScriptableObject.CreateInstance<SectorData>();
            sector.id = "final";
            sector.style = FightingStyle.Heptarch;
            sector.healthSegments = 3;
            sector.hpPerSegment = 360f;
            sector.posturePerPhase = new[] { 150f, 150f, 150f };
            sector.scrap = 0;
            sector.blueprint = "";
            sector.lockOnReleaseDistance = 44f;
            sector.arenaDiameter = 40f;
            sector.deathblowAnchor = "HeptarchCoreAnchor";
            return sector;
        }
    }
}
