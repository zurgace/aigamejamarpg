using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Crown Spire descent greybox from the World Artist legend: three 16 m tiers,
    /// energy rings on tiers 1 and 3, K1/K2 printer checkpoint, then the Titan gate.
    /// </summary>
    public class Sector3ApproachBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 start = new Vector3(23.96f, 0.9f, 1.41f);
            Vector3 spawn = start;
            if (run.InRun)
            {
                if (!run.HasCheckpoint(GameFlow.Sector3Scene))
                    run.SetCheckpoint("S3_Start", GameFlow.Sector3Scene, start);
                run.UseCheckpointForScene(GameFlow.Sector3Scene);
                spawn = run.CheckpointPosition;
            }
            var player = GreyboxPlay.EnsurePlayer(spawn);
            string checkpointId = run.InRun ? run.CheckpointId : "S3_Start";
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(FallPlane(checkpointId));
            PlaceSquads(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player == null)
                return;
            var run = RunState.Instance;
            string checkpointId = run != null && run.InRun ? run.CheckpointId : "S3_Start";
            player.SetFallRespawnY(FallPlane(checkpointId));
        }

        void OnGUI()
        {
            var run = RunState.Instance;
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (run == null || player == null || player.transform.position.y > -4f)
                return;
            string chosen = string.IsNullOrEmpty(run.ChosenName) ? "Her" : run.ChosenName;
            GUI.Label(new Rect(Screen.width * 0.5f - 280f, 84f, 560f, 28f), chosen + ": \"Don't talk to them too much.\"");
        }

        // Kill plane sits 6-8 m below the lowest walkable floor before the next checkpoint.
        // Start to C1: lowest floor Y -16, plane -24.
        // C1 to C2: T2_DashLand and S2_Deck at Y -30, C2 at Y -32, plane -38.
        // C2 to C3: T3_DashLand and S3_Deck at Y -46, C3 at Y -48, plane -54.
        // C3 and the tip: lowest floor Y -48, plane -60.
        static float FallPlane(string checkpointId)
        {
            switch (checkpointId)
            {
                case "C1": return -38f;
                case "C2": return -54f;
                case "C3":
                case "S3_CP1":
                case "S3_GATE":
                    return -60f;
                default: return -24f;
            }
        }

        void BuildRoute()
        {
            Color lane = new Color(0.78f, 0.80f, 0.82f);
            Color ringDeck = new Color(0.11f, 0.16f, 0.29f);
            Color squad = new Color(0.49f, 0.50f, 0.53f);
            Color printer = new Color(0.11f, 0.16f, 0.29f);

            TransferLift();
            Deck("CrownAnchor", 0f, 0f, 0f, 12f, 12f, 0f, lane);
            Deck("AnchorConnector", 12f, 0f, 0f, 4f, 12f, 90f, lane);
            Deck("T1_Start", 23.96f, 0f, 1.41f, 4f, 8f, 347f, lane);
            Deck("S3_A_HardFloor", 20.33f, -8f, 12.76f, 6f, 8f, 320.7f, lane);
            var dive = new GameObject("S3_A_DiveEdge");
            dive.transform.position = new Vector3(22.16f, 0.2f, 9.21f);
            var diveBox = dive.AddComponent<BoxCollider>();
            diveBox.isTrigger = true;
            diveBox.size = new Vector3(6f, 2f, 2f);
            dive.AddComponent<DiveEdge>();
            var hard = new GameObject("S3_A_HardLanding");
            hard.transform.position = new Vector3(20.33f, -8f, 12.76f);
            hard.AddComponent<HardLandingMarker>();
            Deck("T1_Land", 20.33f, -8f, 12.76f, 4f, 6f, 320.7f, lane);
            Deck("R1_Deck", 16.53f, -8f, 17.4f, 12f, 12f, 299f, ringDeck);
            Deck("R1_Bypass", 16.53f + 8f, -8f, 17.4f, 4f, 12f, 299f, lane);
            Ring("S3_Ring_T1", new Vector3(16.53f, -7.95f, 17.4f));
            Deck("T1_Merge", 6.04f, -8f, 23.23f, 4f, 4f, 279.8f, lane);
            Ramp("T1_Ramp", 2.09f, -8f, 23.91f, -10f, 265.4f);
            Deck("T1_JumpLand", -9.66f, -12f, 21.97f, 4f, 8f, 236.7f, lane);
            Deck("T1_DashLand", -21.21f, -14f, 11.22f, 4f, 6f, 200.7f, lane);
            Deck("S1_Deck", -23.33f, -14f, 5.61f, 18f, 18f, 171.5f, squad);
            Ramp("T1_EndRamp", -20.67f, -14f, -12.19f, -16f, 139.9f);
            Deck("C1", -15.52f, -16f, -18.31f, 4f, 6f, 123.1f, lane);
            Checkpoint("C1", new Vector3(-15.52f, -15.1f, -18.31f), new Vector3(-15.52f, -15f, -18.31f));

            Deck("T2_LaneA", -10.49f, -16f, -21.59f, 4f, 6f, 108.7f, lane);
            Lift("L2", -4.81f, -16f, -23.51f, -24f);
            Deck("T2_Land", -0.84f, -24f, -23.99f, 4f, 6f, 84.8f, lane);
            Deck("T2_LaneB", 5.14f, -24f, -23.44f, 4f, 16f, 58.2f, lane);
            Ramp("T2_Ramp", 18.73f, -24f, -15f, -26f, 29.1f);
            Deck("T2_JumpLand", 23.64f, -28f, -4.15f, 4f, 8f, 0.4f, lane);
            Deck("T2_DashLand", 21.11f, -30f, 11.43f, 4f, 6f, 324.4f, lane);
            Deck("S2_Deck", 17.61f, -30f, 16.3f, 20f, 20f, 292.6f, squad);
            Ramp("T2_EndRamp", -0.85f, -30f, 23.98f, -32f, 258.4f);
            Deck("C2", -8.69f, -32f, 22.37f, 4f, 6f, 241.6f, lane);
            Checkpoint("C2", new Vector3(-8.69f, -31.1f, 22.37f), new Vector3(-8.69f, -31f, 22.37f));

            Deck("T3_Lane", -13.97f, -32f, 19.52f, 4f, 4f, 229.6f, lane);
            WallRunGate();
            Deck("T3_Land", -19.59f, -40f, 13.87f, 4f, 6f, 208.1f, lane);
            Deck("R2_Deck", -22.42f, -40f, 8.57f, 12f, 12f, 186.5f, ringDeck);
            Deck("R2_Bypass", -22.42f - 8f, -40f, 8.57f, 4f, 12f, 186.5f, lane);
            Ring("S3_Ring_T3", new Vector3(-22.42f, -39.95f, 8.57f));
            Deck("T3_Merge", -23.76f, -40f, -3.35f, 4f, 4f, 167.2f, lane);
            Ramp("T3_Ramp", -22.88f, -40f, -7.25f, -42f, 152.8f);
            Deck("T3_JumpLand", -16.57f, -44f, -17.36f, 4f, 8f, 124.1f, lane);
            Deck("T3_DashLand", -2.21f, -46f, -23.9f, 4f, 6f, 88.1f, lane);
            Deck("S3_Deck", 3.78f, -46f, -23.7f, 22f, 22f, 53.6f, squad);
            Ramp("T3_EndRamp", 21.5f, -46f, -10.66f, -48f, 16.8f);
            Deck("C3", 23.81f, -48f, -3f, 4f, 6f, 0f, lane);
            Checkpoint("C3", new Vector3(23.81f, -47.1f, -3f), new Vector3(23.81f, -47f, -3f));

            Deck("S4_Deck", 23.81f, -48f, 3f, 20f, 20f, 0f, squad);
            Deck("Tip_Link", 23.81f, -48f, 23f, 4f, 4f, 0f, lane);
            Deck("K1", 23.81f, -48f, 35f, 14f, 16f, 0f, printer);
            Deck("K2", 23.81f, -48f, 48f, 6f, 10f, 0f, printer);
            PrinterStation.Create("sector3_preboss", new Vector3(19.81f, -48f, 35f), new Vector3(22.81f, -47.1f, 35f), 3);
            Checkpoint("S3_CP1", new Vector3(23.81f, -47.1f, 31f), new Vector3(23.81f, -47f, 29f));
            Gate();
            Checkpoint("S3_Start", new Vector3(23.96f, 0.9f, 1.41f), new Vector3(23.96f, 1f, 1.41f));
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S3_S1", 1, player, new Vector3(-23.33f, -13f, 5.61f), new Vector3(18f, 4f, 2f), SquadTrigger.BuildS3MvpS1("S3_S1", new Vector3(-23.33f, -14f, 5.61f)), run.SquadCleared("S3_S1"), -23.33f, -14f, 5.61f, 18f, 171.5f, 3);
            PlaceSquad("S3_S2", 2, player, new Vector3(17.61f, -29f, 16.3f), new Vector3(20f, 4f, 2f), SquadTrigger.BuildS3MvpS2("S3_S2", new Vector3(17.61f, -30f, 16.3f)), run.SquadCleared("S3_S2"), 17.61f, -30f, 16.3f, 20f, 292.6f, 2);
            PlaceSquad("S3_S3", 2, player, new Vector3(3.78f, -45f, -23.7f), new Vector3(22f, 4f, 2f), SquadTrigger.BuildS3MvpS3("S3_S3", new Vector3(3.78f, -46f, -23.7f)), run.SquadCleared("S3_S3"), 3.78f, -46f, -23.7f, 22f, 53.6f, 3);
        }

        static void PlaceSquad(string id, int fight, Transform player, Vector3 trigger, Vector3 size, SquadWave[] waves, bool cleared, float x, float y, float z, float width, float heading, int bonus)
        {
            if (cleared)
                return;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<SquadTrigger>();
            squad.Configure(id, fight, player, trigger, size, waves);
            squad.ClearBonusXp = bonus;
            Quaternion rot = Quaternion.Euler(0f, heading, 0f);
            Vector3 forward = rot * Vector3.forward;
            float half = width * 0.5f;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(x, y + 2f, z) - forward * half, new Vector3(width, 4f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(x, y + 2f, z) + forward * half, new Vector3(width, 4f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            entry.transform.rotation = rot;
            exit.transform.rotation = rot;
            squad.SetBarriers(entry, exit);
        }

        static void Deck(string name, float x, float y, float z, float width, float length, float heading, Color color)
        {
            var go = GreyboxPlay.Box(name, new Vector3(x, y - 0.25f, z), new Vector3(width, 0.5f, length), color);
            go.transform.rotation = Quaternion.Euler(0f, heading, 0f);
        }

        static void Ramp(string name, float x, float y, float z, float endY, float heading)
        {
            var go = GreyboxPlay.Box(name, new Vector3(x, (y + endY) * 0.5f - 0.25f, z), new Vector3(4f, 0.5f, 8.2f), new Color(0.84f, 0.67f, 0.59f));
            float drop = y - endY;
            go.transform.rotation = Quaternion.Euler(Mathf.Atan2(drop, 8f) * Mathf.Rad2Deg, heading, 0f);
        }

        static void WallRunGate()
        {
            // Gap from T3_Lane (Y -32) to T3_Land (Y -40). Walls sit 4 m apart so a tangent wall jump reaches the far wall.
            var left = GreyboxPlay.Box("S3_C_WallLeft", new Vector3(-15.2f, -32f, 17.4f), new Vector3(0.5f, 10f, 8f), new Color(0.13f, 0.78f, 0.85f));
            left.layer = 8;
            left.tag = "WallRunnable";
            var right = GreyboxPlay.Box("S3_C_WallRight", new Vector3(-18.7f, -34f, 15.2f), new Vector3(0.5f, 10f, 8f), new Color(0.13f, 0.78f, 0.85f));
            right.layer = 8;
            right.tag = "WallRunnable";
            Deck("S3_C_Land", -19.59f, -40f, 13.87f, 4f, 6f, 208.1f, new Color(0.78f, 0.80f, 0.82f));
        }

        static void Lift(string name, float x, float y, float z, float bottomY)
        {
            var go = GreyboxPlay.Box(name, new Vector3(x, y - 0.25f, z), new Vector3(4f, 0.5f, 4f), new Color(0.16f, 0.47f, 0.82f));
            var mover = go.AddComponent<MovingDeck>();
            mover.axis = Vector3.down;
            mover.amplitude = Mathf.Abs(bottomY - y) * 0.5f;
            mover.period = 7f;
            mover.shuttle = true;
            mover.hold = 1.5f;
            mover.travel = 2f;
        }

        static void TransferLift()
        {
            var go = GreyboxPlay.Box("TransferLift", new Vector3(0f, 11.75f, -6f), new Vector3(6f, 0.5f, 6f), new Color(0.16f, 0.47f, 0.82f));
            var mover = go.AddComponent<MovingDeck>();
            mover.axis = Vector3.down;
            mover.amplitude = 6f;
            mover.period = 12f;
            mover.shuttle = true;
            mover.hold = 2f;
            mover.travel = 3f;
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
            var marker = GreyboxPlay.Box(id, trigger + Vector3.up * 0.6f, new Vector3(1.2f, 1.2f, 1.2f), new Color(0.56f, 0.36f, 0.85f));
            marker.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject(id + "_Trigger");
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 4f, 3f);
            var cp = go.AddComponent<RunCheckpoint>();
            cp.checkpointId = id;
            cp.respawn = respawn;
            cp.sceneName = GameFlow.Sector3Scene;
        }

        static void Ring(string name, Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = new Vector3(8f, 0.04f, 8f);
            go.GetComponent<Collider>().isTrigger = true;
            go.GetComponent<Renderer>().material.color = new Color(0.14f, 0.14f, 0.16f);
            var ring = go.AddComponent<EnergyRing>();
            ring.ringId = name;
        }

        static void Gate()
        {
            var gate = GreyboxPlay.Box("BossGate", new Vector3(23.81f, -45f, 53f), new Vector3(6f, 6f, 0.6f), new Color(0.56f, 0.36f, 0.85f));
            gate.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject("BossGate_Trigger");
            go.transform.position = new Vector3(23.81f, -46f, 52f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 6f, 2f);
            var bossGate = go.AddComponent<BossGate>();
            bossGate.destinationScene = GameFlow.Sector3ArenaScene;
            bossGate.checkpointId = "S3_GATE";
            bossGate.checkpointScene = GameFlow.Sector3Scene;
            bossGate.checkpointPosition = new Vector3(23.81f, -47.1f, 50f);
        }
    }
}
