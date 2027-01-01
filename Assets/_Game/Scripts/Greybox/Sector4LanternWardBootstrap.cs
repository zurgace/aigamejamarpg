using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Lantern Ward greybox from the arrival deck through the pre-boss printer.
    /// </summary>
    public class Sector4LanternWardBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            GreyboxPlay.EnsureLight();
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, -47.1f, 4f);
            if (run.InRun)
            {
                if (!run.HasCheckpoint(GameFlow.Sector4Scene))
                    run.SetCheckpoint("S4_CP0", GameFlow.Sector4Scene, spawn);
                run.UseCheckpointForScene(GameFlow.Sector4Scene);
                spawn = run.CheckpointPosition;
            }
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-62f);
            PlaceSquads(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void BuildRoute()
        {
            Color deck = new Color(0.28f, 0.34f, 0.32f);
            Color lane = new Color(0.24f, 0.30f, 0.28f);
            Deck("S4_Arrival", 0f, 8f, 8f, -48f, deck);
            Deck("S4_EntryLane", 8f, 20f, 4f, -48f, lane);
            Deck("S4_S1", 20f, 40f, 20f, -48f, deck);
            Deck("S4_C1Lane", 40f, 52f, 4f, -48f, lane);
            Deck("S4_Landing", 60f, 68f, 4f, -50f, lane);
            Deck("S4_S2", 68f, 90f, 22f, -50f, deck);
            Deck("S4_C2Lane", 90f, 102f, 4f, -50f, lane);
            Deck("S4_S3", 102f, 124f, 22f, -50f, deck);
            Deck("S4_Breather", 124f, 136f, 4f, -50f, lane);
            Deck("S4_PreBossPrinter", 136f, 152f, 14f, -50f, deck);
            PrinterStation.Create("sector4_preboss", new Vector3(-4f, -50f, 144f), new Vector3(-1f, -49.1f, 144f), 3);

            PlaceCheckpoint("S4_CP0", new Vector3(0f, -47f, 4f), new Vector3(0f, -47.1f, 4f));
            PlaceCheckpoint("S4_C1", new Vector3(0f, -47f, 46f), new Vector3(0f, -47.1f, 46f));
            PlaceCheckpoint("S4_C2", new Vector3(0f, -49f, 96f), new Vector3(0f, -49.1f, 96f));
            PlaceCheckpoint("S4_CP1", new Vector3(0f, -49f, 144f), new Vector3(0f, -49.1f, 144f));
        }

        void Update()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            var run = RunState.Instance;
            if (player == null || run == null || !run.InRun || PauseMenu.IsPaused)
                return;
            if (player.transform.position.z >= 150f)
                GameFlow.Load(GameFlow.FinalScene);
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S4_S1", player, new Vector3(0f, -47f, 22f), SquadTrigger.BuildS4MvpS1("S4_S1", new Vector3(0f, -47.1f, 30f)), run.SquadCleared("S4_S1"), 0, 20f, 20f, 40f, -48f);
            PlaceSquad("S4_S2", player, new Vector3(0f, -49f, 70f), SquadTrigger.BuildS4MvpS2("S4_S2", new Vector3(0f, -49.1f, 79f)), run.SquadCleared("S4_S2"), 5, 22f, 68f, 90f, -50f);
            PlaceSquad("S4_S3", player, new Vector3(0f, -49f, 104f), SquadTrigger.BuildS4MvpS3("S4_S3", new Vector3(0f, -49.1f, 113f)), run.SquadCleared("S4_S3"), 6, 22f, 102f, 124f, -50f);
        }

        static void PlaceSquad(string id, Transform player, Vector3 trigger, Game.Enemies.SquadWave[] waves, bool cleared, int bonus, float width, float entryZ, float exitZ, float floorY)
        {
            if (cleared)
                return;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<Game.Enemies.SquadTrigger>();
            squad.Configure(id, 1, player, trigger, new Vector3(width, 6f, 3f), waves);
            squad.ClearBonusXp = bonus;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(0f, floorY + 4f, entryZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(0f, floorY + 4f, exitZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            squad.SetBarriers(entry, exit);
        }

        static void Deck(string name, float z0, float z1, float width, float floorY, Color color)
        {
            float length = z1 - z0;
            GreyboxPlay.Box(name, new Vector3(0f, floorY - 0.25f, z0 + length * 0.5f), new Vector3(width, 0.5f, length), color);
        }

        static void PlaceCheckpoint(string id, Vector3 trigger, Vector3 respawn)
        {
            var go = new GameObject("Checkpoint_" + id);
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 3f, 2f);
            var checkpoint = go.AddComponent<RunCheckpoint>();
            checkpoint.checkpointId = id;
            checkpoint.respawn = respawn;
            checkpoint.sceneName = GameFlow.Sector4Scene;
        }
    }
}
