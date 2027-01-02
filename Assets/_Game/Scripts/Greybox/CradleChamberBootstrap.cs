using Game.Bosses;
using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Cradle Chamber greybox with the final approach, vestibule, sealing door and plinths.
    /// Plinths and holograms use a neutral tint, not purple.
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

        Transform _player;
        GameObject _door;
        HeptarchBossController _engine;
        bool _sealed;

        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            GreyboxPlay.CylinderFloor("CradleFloor", 40f, new Color(0.23f, 0.24f, 0.28f));
            GreyboxPlay.RingWalls("CradleWall_", 20f, 8f);
            ShowWalls();
            BuildApproach();
            BuildVestibule();
            BuildPlinths();
            var dais = GreyboxPlay.Box("CradleDais", new Vector3(0f, 0.5f, 22f), new Vector3(10f, 1f, 8f), new Color(0.38f, 0.40f, 0.44f));
            dais.name = "CradleDais";
            var cradle = GreyboxPlay.Box("Cradle", new Vector3(0f, 2.5f, 22f), new Vector3(8f, 3f, 6f), new Color(0.45f, 0.48f, 0.52f));
            cradle.name = "Cradle";
            GreyboxPlay.Box("CradleDoor_L", new Vector3(-1.6f, 2.2f, 18.9f), new Vector3(2.8f, 2.4f, 0.2f), new Color(0.32f, 0.34f, 0.38f));
            GreyboxPlay.Box("CradleDoor_R", new Vector3(1.6f, 2.2f, 18.9f), new Vector3(2.8f, 2.4f, 0.2f), new Color(0.32f, 0.34f, 0.38f));

            var run = RunState.Ensure();
            Vector3 spawn = ResolveSpawn(run);
            if (Game.Flow.HomeBaseTravel.IsReturning)
                spawn = run.ReturnPosition;
            else if (run.InRun && run.CheckpointScene != GameFlow.FinalScene)
                run.SetCheckpoint("FINAL_START", GameFlow.FinalScene, new Vector3(0f, 0.9f, -120.5f));
            var player = GreyboxPlay.EnsurePlayer(spawn);
            _player = player.transform;
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            EnsureEngine(player.transform);
            PlaceApproachSquads(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            if (FindAnyObjectByType<EndingBeat>() == null)
                new GameObject("EndingBeat").AddComponent<EndingBeat>();
        }

        void OnEnable()
        {
            ThirdPersonPlayerController.Respawned += HandleRetry;
        }

        void OnDisable()
        {
            ThirdPersonPlayerController.Respawned -= HandleRetry;
        }

        void HandleRetry()
        {
            _sealed = false;
            if (_door != null)
                _door.SetActive(false);
        }

        void Update()
        {
            if (_sealed || _player == null || _engine == null)
                return;
            if (_player.position.z < -18.5f)
                return;
            _sealed = true;
            if (_door != null)
                _door.SetActive(true);
            _engine.BeginFight();
            var run = RunState.Ensure();
            if (run.InRun)
                run.SetCheckpoint("FINAL_GATE", GameFlow.FinalScene, new Vector3(0f, 0.9f, -22f));
        }

        static Vector3 ResolveSpawn(RunState run)
        {
            if (run != null && run.InRun && run.CheckpointScene == GameFlow.FinalScene)
                return run.CheckpointPosition;
            return new Vector3(0f, 0.9f, -120.5f);
        }

        public static void ShowWalls()
        {
            for (int i = 0; i < 24; i++)
            {
                var wall = GameObject.Find("CradleWall_" + i);
                if (wall == null)
                    continue;
                if (i == 12)
                {
                    wall.SetActive(false);
                    continue;
                }
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = true;
            }
        }

        void BuildApproach()
        {
            GreyboxPlay.Box("StartDeck", new Vector3(0f, -0.25f, -102f), new Vector3(22f, 0.5f, 44f), new Color(0.23f, 0.24f, 0.28f));
            GreyboxPlay.Box("StartDeckWall_L", new Vector3(-11.2f, 4f, -102f), new Vector3(0.4f, 8f, 44f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("StartDeckWall_R", new Vector3(11.2f, 4f, -102f), new Vector3(0.4f, 8f, 44f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("StartDeckWall_Back", new Vector3(0f, 4f, -124.2f), new Vector3(22f, 8f, 0.4f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("StartDeckShoulder_L", new Vector3(-9.6f, 4f, -80f), new Vector3(2.8f, 8f, 0.4f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("StartDeckShoulder_R", new Vector3(9.6f, 4f, -80f), new Vector3(2.8f, 8f, 0.4f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("ApproachFloor", new Vector3(0f, -0.25f, -52f), new Vector3(16f, 0.5f, 56f), new Color(0.23f, 0.24f, 0.28f));
            GreyboxPlay.Box("ApproachWall_L", new Vector3(-8.2f, 2f, -52f), new Vector3(0.4f, 4f, 56f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("ApproachWall_R", new Vector3(8.2f, 2f, -52f), new Vector3(0.4f, 4f, 56f), new Color(0.19f, 0.20f, 0.23f));
            PlaceCheckpoint("FINAL_START", new Vector3(0f, 1f, -120.5f), new Vector3(0f, 0.9f, -120.5f), 22f);
            PlaceCheckpoint("FINAL_P_MID", new Vector3(0f, 1f, -99.5f), new Vector3(0f, 0.9f, -99.5f), 22f);
            PlaceCheckpoint("FINAL_APPROACH", new Vector3(0f, 1f, -74f), new Vector3(0f, 0.9f, -76f));
            PlaceCheckpoint("FINAL_FA1", new Vector3(0f, 1f, -58f), new Vector3(0f, 0.9f, -60f));
            PlaceCheckpoint("FINAL_FA2", new Vector3(0f, 1f, -38f), new Vector3(0f, 0.9f, -40f));
            PrinterStation.Create("final_approach", new Vector3(-4f, 0f, -30f), new Vector3(-1f, 0.9f, -30f), 3);
            RestCheckpoint.Create("final_approach", "FINAL-RC", new Vector3(0f, 0f, -30f), GameFlow.FinalScene);
        }

        void BuildVestibule()
        {
            GreyboxPlay.Box("VestibuleFloor", new Vector3(0f, -0.25f, -22f), new Vector3(8f, 0.5f, 4f), new Color(0.26f, 0.27f, 0.31f));
            GreyboxPlay.Box("VestibuleWall_L", new Vector3(-4.2f, 2f, -22f), new Vector3(0.4f, 4f, 4f), new Color(0.19f, 0.20f, 0.23f));
            GreyboxPlay.Box("VestibuleWall_R", new Vector3(4.2f, 2f, -22f), new Vector3(0.4f, 4f, 4f), new Color(0.19f, 0.20f, 0.23f));
            _door = GreyboxPlay.Box("CradleSealDoor", new Vector3(0f, 3f, -20f), new Vector3(6f, 6f, 0.4f), new Color(0.30f, 0.32f, 0.36f));
            _door.SetActive(false);
            PlaceCheckpoint("FINAL_GATE", new Vector3(0f, 1f, -22f), new Vector3(0f, 0.9f, -22f));
        }

        void PlaceApproachSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("FINAL_P1", player, new Vector3(0f, 4f, -113.5f), SquadTrigger.BuildFinalPatrol1("FINAL_P1", new Vector3(0f, 0f, -111f)), run.SquadCleared("FINAL_P1"), 0, 22f, -117f, -101f);
            var patrol2 = PlaceSquad("FINAL_P2", player, new Vector3(0f, 4f, -93.5f), SquadTrigger.BuildFinalPatrol2("FINAL_P2", new Vector3(0f, 0f, -91f)), run.SquadCleared("FINAL_P2"), 0, 22f, -97f, -81f);
            patrol2?.RequireSquad("FINAL_P1");
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_P1_Spider_L", new Vector3(-10.8f, 2.8f, -106f), new Vector3(-8f, 0.9f, -106f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_P1_Spider_R", new Vector3(10.8f, 2.8f, -103f), new Vector3(8f, 0.9f, -103f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_S1_Spider_L", new Vector3(-7.8f, 2.8f, -60f), new Vector3(-5f, 0f, -60f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_S1_Spider_R", new Vector3(7.8f, 2.8f, -59f), new Vector3(5f, 0f, -59f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_S2_Spider_L", new Vector3(-7.8f, 2.8f, -42f), new Vector3(-5f, 0f, -42f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("FINAL_S2_Spider_R", new Vector3(7.8f, 2.8f, -41f), new Vector3(5f, 0f, -41f), 0f);
            PlaceSquad("FINAL_S1", player, new Vector3(0f, 4f, -66f), SquadTrigger.BuildFinalMvpS1("FINAL_S1", new Vector3(0f, 0f, -64f)), run.SquadCleared("FINAL_S1"), 2, 16f, -72f, -56f);
            PlaceSquad("FINAL_S2", player, new Vector3(0f, 4f, -46f), SquadTrigger.BuildFinalMvpS2("FINAL_S2", new Vector3(0f, 0f, -44f)), run.SquadCleared("FINAL_S2"), 7, 16f, -52f, -36f);
        }

        static SquadTrigger PlaceSquad(string id, Transform player, Vector3 trigger, SquadWave[] waves, bool cleared, int bonus, float width, float entryZ, float exitZ)
        {
            if (cleared)
                return null;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<SquadTrigger>();
            squad.Configure(id, 1, player, trigger, new Vector3(width, 12f, 3f), waves);
            squad.ClearBonusXp = bonus;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(0f, 4f, entryZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(0f, 4f, exitZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            squad.SetBarriers(entry, exit);
            return squad;
        }

        static void PlaceCheckpoint(string id, Vector3 trigger, Vector3 respawn, float width = 8f)
        {
            var go = new GameObject("Checkpoint_" + id);
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(width, 3f, 2f);
            var checkpoint = go.AddComponent<RunCheckpoint>();
            checkpoint.checkpointId = id;
            checkpoint.respawn = respawn;
            checkpoint.sceneName = GameFlow.FinalScene;
        }

        void BuildPlinths()
        {
            var run = RunState.Ensure();
            var operators = run.Lineup != null ? run.Lineup.operatorIds : null;
            if (run.Lineup != null)
                LineupRoller.OrderOperators(run.Lineup);
            for (int i = 0; i < Plinths.Length; i++)
            {
                var plinth = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                plinth.name = "Plinth_" + (i + 1);
                plinth.transform.position = Plinths[i] + Vector3.up * 0.5f;
                plinth.transform.localScale = new Vector3(4f, 0.5f, 4f);
                GreyboxPlay.Tint(plinth, new Color(0.55f, 0.58f, 0.62f));

                if (i >= 4)
                    continue;
                GirlData girl = null;
                if (operators != null && i < operators.Count)
                    girl = run.FindGirl(operators[i]);
                if (girl == null)
                    continue;

                var holo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                holo.name = "Hologram_" + (i + 1);
                holo.transform.position = Plinths[i] + Vector3.up * 2f;
                holo.transform.localScale = new Vector3(2f, 1f, 2f);
                Color tint = Color.Lerp(girl.palettePrimary, new Color(0.55f, 0.75f, 0.78f), 0.45f);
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
            _engine = engine.AddComponent<HeptarchBossController>();
            _engine.Configure(CreateFinalSector(), player);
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
