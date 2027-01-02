using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using Game.UI;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Builds the Sector 1 Skybridge greybox from the layout spec.
    /// Origin is the sector entrance. +Z runs to the boss gate at Z = 648.
    /// </summary>
    public class Sector1SkybridgeBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            EnsureLight();
            BuildRoute();
            var player = EnsurePlayer();
            PlaceSquads(player.transform);
            EnsureHud(player);
            EnsureCamera(player);
        }

        void BuildRoute()
        {
            // New order: arrival, hallway A, rest, hallway B, jump quest, printer.
            Deck("Arrival", 0f, 16f, 12f, 0f);
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_arrival_deck_12x12.fbx", new Vector3(0f, 0f, 6f));
            // Off-lane kit pieces. They stay outside the 4 m lane so the route stays clear.
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_b4_barrier_low_4x1.fbx", new Vector3(-8.5f, -10f, 48f), 90f, false);
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_railing_4m.fbx", new Vector3(8.5f, -10f, 56f), 0f, false);
            Ramp("ToCity", 16f, 28f, 12f, 0f, -10f);
            Deck("C1", 28f, 74f, 24f, -10f);
            Deck("S1", 74f, 92f, 18f, -10f);
            Deck("C3", 92f, 110f, 24f, -10f);
            Deck("C4", 134f, 152f, 24f, -10f);
            Deck("S2", 152f, 173.5f, 20f, -10f);
            Lane("Lane1_C2", -6f, 40f, 72f, 6f, -10f);
            Lane("Lane1_Gap", -6f, 96f, 148f, 6f, -10f);
            Cover("S1_Cover_L", -6f, 80f, -10f);
            Cover("S1_Cover_R", 6f, 80f, -10f);
            Pad("S1_Pad", 0f, 90f, -9f, 4f, 2f);
            Cover("S2_Cover_L", -6f, 158f, -10f);
            Cover("S2_Cover_R", 6f, 158f, -10f);
            Cover("S2_Cover_L2", -6f, 166f, -10f);
            Pad("S2_Gunner", 0f, 168f, -9f, 6f, 4f);
            RestCheckpoint.Create("s1_rest", "S1-RC", new Vector3(0f, -10f, 184f), GameFlow.Sector1Scene);
            Deck("RestDeck", 176.5f, 190f, 12f, -10f);
            Deck("C5", 190f, 218f, 24f, -10f);
            Deck("S3", 218f, 240f, 22f, -10f);
            Lane("Lane2_C5", 0f, 192f, 216f, 8f, -10f);
            Lane("Lane3_C5", 6f, 216f, 192f, 10f, -10f);
            Cover("S3_Cover_L", -6f, 224f, -10f);
            Cover("S3_Cover_R", 6f, 224f, -10f);
            Cover("S3_Cover_C", 0f, 226f, -10f);
            Pad("S3_Pad_L", -6f, 236f, -9f, 4f, 4f);
            Pad("S3_Pad_R", 6f, 236f, -9f, 4f, 4f);
            Ramp("D1", 240f, 252f, 8f, -10f, -24f);
            Deck("DropDeck", 252f, 258f, 8f, -24f);
            Ramp("LiftToQuest", 248f, 284f, 8f, -24f, 0f);
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_tunnel_lift_24m.fbx", new Vector3(6f, -24f, 258f), 0f, false);

            const float q = 284f;
            Deck("A1", q + 0f, q + 48f, 12f, 0f);
            Deck("A2", q + 52f, q + 64f, 8f, 0f);
            Deck("A3", q + 72f, q + 88f, 8f, 0f);
            Moving("FB1", 0f, q + 96f, 8f, 8f, 0f, Vector3.right, 4f, 6f, 0f, false, 1.5f, 1.5f);
            Deck("M1", q + 108f, q + 120f, 12f, -2f);
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_landing_deck_stamina_6x8.fbx", new Vector3(0f, -2f, q + 114f));
            Moving("FB2", 0f, q + 132f, 8f, 8f, -2f, Vector3.forward, 2f, 7f, 0f, true, 1.5f, 2f);
            Deck("M2", q + 148f, q + 162f, 8f, -2f);
            Moving("FB3", 0f, q + 170f, 8f, 8f, -4f, Vector3.forward, 4f, 8f, 2f, true, 1.75f, 2.25f);
            Deck("M3", q + 186f, q + 196f, 8f, -4f);
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_stepping_pad_4x4.fbx", new Vector3(0f, -4f, q + 202f));
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_stepping_pad_4x4.fbx", new Vector3(0f, -4f, q + 224f));
            StructureKit.Place("Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_stepping_pad_4x4.fbx", new Vector3(0f, -4f, q + 246f));
            LandingPad.Place("S1_Land_G09", new Vector3(0f, -3f, q + 202f), new Vector3(4f, 3f, 4f));
            LandingPad.Place("S1_Land_G10", new Vector3(0f, -3f, q + 224f), new Vector3(4f, 3f, 4f));
            LandingPad.Place("S1_Land_G11", new Vector3(0f, -3f, q + 246f), new Vector3(4f, 3f, 4f));
            Wall("Wall_G09", 4.25f, q + 194f, q + 210f, -4f, false);
            Wall("Wall_G10", -4.25f, q + 216f, q + 232f, -4f, false);
            Wall("Wall_G11", 4.25f, q + 238f, q + 254f, -4f, false);
            Deck("W1", q + 208f, q + 218f, 8f, -4f);
            Deck("W2", q + 230f, q + 240f, 8f, -4f);
            Deck("W3", q + 252f, q + 264f, 8f, -4f);
            Ramp("R1", q + 264f, q + 274f, 12f, -4f, -10f);
            JumpQuestExit.Place("S1-JQ-Exit", new Vector3(0f, -9f, q + 280f));
            JumpQuestStart.Place("S1-JQ", new Vector3(0f, 1f, q + 2f), false);
            RequiredTraversal.Place("S1_Required_Dash", new Vector3(0f, 1f, q + 96f), new Vector3(8f, 4f, 8f), "air_dash");
            LandingPad.Place("S1_Land_M1", new Vector3(0f, -1.5f, q + 114f), new Vector3(8f, 3f, 8f));

            const float t = 588f;
            Deck("T1", t + 0f, t + 12f, 12f, -24f);
            Deck("T2", t + 16f, t + 22f, 6f, -24f);
            Deck("T3", t + 26f, t + 34f, 2f, -24f);
            Deck("T4", t + 38f, t + 48f, 6f, -24f);
            Deck("T5", t + 56f, t + 62f, 6f, -24f);
            Deck("T6", t + 66f, t + 74f, 2f, -26f);
            Deck("T7", t + 78f, t + 86f, 8f, -26f);
            Deck("T8", t + 90f, t + 96f, 6f, -26f);
            Deck("T9", t + 104f, t + 116f, 8f, -26f);
            Deck("K1", t + 116f, t + 132f, 14f, -26f);
            Deck("K2", t + 132f, t + 142f, 6f, -26f);
            Ramp("QuestToTunnel", q + 274f, t, 12f, -10f, -24f);

            Deck("O1a", q + 152f, q + 158f, 6f, -2f, -11f);
            Deck("O1b", q + 152f, q + 158f, 6f, -2f, -25f);
            Deck("O2a", t + 80f, t + 84f, 4f, -26f, 10f);
            Deck("O2b", t + 80f, t + 84f, 4f, -26f, 22f);
            Cache("O1", new Vector3(-25f, -1.4f, q + 155f), 30);
            Cache("O2", new Vector3(22f, -25.4f, t + 82f), 35);

            Checkpoint("CP0", new Vector3(0f, 0.9f, 2f), new Vector3(0f, 1f, 2f));
            Checkpoint("CP_S1_PRE", new Vector3(0f, -9.1f, 32f), new Vector3(0f, -9f, 34f));
            Checkpoint("S1-RC", new Vector3(0f, -9.1f, 184f), new Vector3(0f, -9f, 184f));
            Checkpoint("S1-JQ", new Vector3(0f, 0.9f, q + 2f), new Vector3(0f, 1f, q + 2f));
            Checkpoint("CP_S1_POST", new Vector3(0f, -25.1f, t + 80f), new Vector3(0f, -25f, t + 82f));
            Checkpoint("CP1", new Vector3(0f, -25.1f, t + 120f), new Vector3(0f, -25f, t + 118f));
            RecolorRoom();
            Game.Flow.PrinterStation.Create("sector1_k1", new Vector3(-4f, -26f, t + 124f), new Vector3(-1f, -25.1f, t + 124f), 1);
            var glow = GameObject.Find("PrinterGlow");
            if (glow != null)
                glow.SetActive(false);
            HeroPropVisual.Place("hp_printer_core", new Vector3(-4f, -26f, t + 124f), -90f, true);
            Gate();
            HeroPropVisual.Place("hp_boss_gate_seal", new Vector3(0f, -20f, 729.5f), 0f, false);
            BackWall();
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S1", 1, player, new Vector3(0f, -9f, 76f), new Vector3(18f, 4f, 2f), SquadTrigger.BuildS1(new Vector3(0f, -10f, 74f)), run.SquadCleared("S1"), 18f, 74f, 92f, -10f);
            PlaceSquad("S2", 2, player, new Vector3(0f, -9f, 154f), new Vector3(20f, 4f, 2f), SquadTrigger.BuildS2(new Vector3(0f, -10f, 152f)), run.SquadCleared("S2"), 20f, 152f, 172f, -10f);
            PlaceSquad("S3", 3, player, new Vector3(0f, -9f, 220f), new Vector3(22f, 4f, 2f), SquadTrigger.BuildS3(new Vector3(0f, -10f, 218f)), run.SquadCleared("S3"), 22f, 218f, 240f, -10f, 2);
        }

        static void PlaceSquad(string id, int fight, Transform player, Vector3 trigger, Vector3 size, SquadWave[] waves, bool cleared, float width, float entryZ, float exitZ, float floorY, int bonus = 10)
        {
            if (cleared)
                return;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<SquadTrigger>();
            squad.Configure(id, fight, player, trigger, size, waves);
            squad.ClearBonusXp = bonus;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(0f, floorY + 2f, entryZ), new Vector3(width, 4f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(0f, floorY + 2f, exitZ), new Vector3(width, 4f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            squad.SetBarriers(entry, exit);
        }

        GameObject EnsurePlayer()
        {
            var run = RunState.Ensure();
            Vector3 spawn = run.InRun ? run.CheckpointPosition : new Vector3(0f, 0.9f, 2f);
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = spawn;
            Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = Vector3.zero;
            player.AddComponent<Game.Input.GameInputReader>();
            var vitals = player.AddComponent<PlayerVitals>();
            var combat = GameAssets.Combat();
            var movement = GameAssets.Movement();
            vitals.Configure(combat);
            var motor = player.AddComponent<ThirdPersonPlayerController>();
            player.AddComponent<Game.Player.KatanaCombatController>().Configure(combat);
            player.AddComponent<Game.Player.PlayerResources>();
            Game.Flow.UpgradeApplier.Apply(player, combat, movement);
            motor.SetCheckpoint(spawn);
            motor.SetFallRespawnY(FallY(spawn.z));
            Game.Player.HeroLook.Attach(player);
            return player;
        }

        void Update()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player != null)
                player.SetFallRespawnY(FallY(player.transform.position.z));
        }

        static float FallY(float z)
        {
            if (z < 284f)
                return -32f;
            if (z < 588f)
                return -16f;
            return -34f;
        }

        void EnsureHud(GameObject player)
        {
            var hudGo = new GameObject("CombatHud");
            var hud = hudGo.AddComponent<CombatHud>();
            hud.Configure(player.GetComponent<PlayerVitals>(), player.GetComponent<KatanaCombatController>(), player.GetComponent<ThirdPersonPlayerController>());
        }

        void EnsureCamera(GameObject player)
        {
            var rigGo = new GameObject("CameraRig");
            var rig = rigGo.AddComponent<ThirdPersonCameraRig>();
            var motor = player.GetComponent<ThirdPersonPlayerController>();
            rig.Configure(player.transform, player.GetComponent<Game.Input.GameInputReader>());
            var movement = player.GetComponent<ThirdPersonPlayerController>();
            var tuned = GameAssets.Movement();
            var run = RunState.Ensure();
            if (run.InRun)
                tuned.airDashCharges = 1;
            movement.Configure(tuned, rig.Pivot);
        }

        static void RecolorRoom()
        {
            Tint("K1", new Color(0.49f, 0.50f, 0.53f));
            Tint("K2", new Color(0.49f, 0.50f, 0.53f));
        }

        static void Tint(string name, Color color)
        {
            var go = GameObject.Find(name);
            if (go == null)
                return;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;
        }

        static void EnsureLight()
        {
            if (FindAnyObjectByType<Light>() == null)
            {
                var go = new GameObject("Directional Light");
                var light = go.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.3f;
                go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
            Game.Flow.GraphicsLook.Apply();
        }

        static void Deck(string name, float z0, float z1, float width, float topY, float x = 0f)
        {
            Box(name, new Vector3(x, topY - 0.25f, (z0 + z1) * 0.5f), new Vector3(width, 0.5f, z1 - z0), new Color(0.47f, 0.49f, 0.52f));
        }

        static void Moving(string name, float x, float z, float width, float length, float topY, Vector3 axis, float amplitude, float period, float phase, bool shuttle, float hold, float travel)
        {
            var go = Box(name, new Vector3(x, topY - 0.25f, z), new Vector3(width, 0.5f, length), new Color(0.16f, 0.47f, 0.82f));
            var mover = go.AddComponent<MovingDeck>();
            mover.axis = axis;
            mover.amplitude = amplitude;
            mover.period = period;
            mover.phase = phase;
            mover.shuttle = shuttle;
            mover.hold = hold;
            mover.travel = travel;
        }

        static void Wall(string name, float x, float z0, float z1, float midY, bool runnable = true)
        {
            var go = Box(name, new Vector3(x, midY, (z0 + z1) * 0.5f), new Vector3(0.5f, 6f, z1 - z0), new Color(0.13f, 0.78f, 0.85f));
            if (!runnable)
                return;
            go.layer = 8;
            go.tag = "WallRunnable";
        }

        static void Ramp(string name, float z0, float z1, float width, float y0, float y1)
        {
            float length = z1 - z0;
            float drop = y0 - y1;
            var go = Box(name, new Vector3(0f, (y0 + y1) * 0.5f - 0.25f, (z0 + z1) * 0.5f), new Vector3(width, 0.5f, Mathf.Sqrt(length * length + drop * drop)), new Color(0.47f, 0.49f, 0.52f));
            go.transform.rotation = Quaternion.Euler(Mathf.Atan2(drop, length) * Mathf.Rad2Deg, 0f, 0f);
        }

        static void Lane(string name, float x, float startZ, float endZ, float speed, float floorY)
        {
            var go = new GameObject(name);
            var lane = go.AddComponent<TrafficLane>();
            lane.laneX = x;
            lane.startZ = startZ;
            lane.endZ = endZ;
            lane.speed = speed;
            lane.floorY = floorY;
        }

        static void Cover(string name, float x, float z, float floorY)
        {
            Box(name, new Vector3(x, floorY + 1f, z), new Vector3(4f, 2f, 1f), new Color(0.55f, 0.42f, 0.29f));
        }

        static void Pad(string name, float x, float z, float topY, float width, float length)
        {
            Box(name, new Vector3(x, topY - 0.5f, z), new Vector3(width, 1f, length), new Color(0.55f, 0.42f, 0.29f));
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
            var marker = Marker(id, trigger + Vector3.up * 0.6f, new Vector3(1.2f, 1.2f, 1.2f), new Color(0.56f, 0.36f, 0.85f));
            marker.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject(id + "_Trigger");
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(8f, 4f, 3f);
            var cp = go.AddComponent<RunCheckpoint>();
            cp.checkpointId = id;
            cp.respawn = respawn;
        }

        static void Cache(string id, Vector3 position, int amount)
        {
            var go = Marker(id, position, new Vector3(1f, 1f, 1f), new Color(0.95f, 0.79f, 0.30f));
            var box = go.GetComponent<BoxCollider>();
            box.isTrigger = true;
            var pickup = go.AddComponent<ScrapPickup>();
            pickup.cacheId = id;
            pickup.amount = amount;
        }

        static void Gate()
        {
            var gate = Marker("BossGate", new Vector3(0f, -23f, 730f), new Vector3(6f, 6f, 0.6f), new Color(0.56f, 0.36f, 0.85f));
            gate.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject("BossGate_Trigger");
            go.transform.position = new Vector3(0f, -24f, 729f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 6f, 2f);
            go.AddComponent<BossGate>();
        }

        static void BackWall()
        {
            Box("BackWall", new Vector3(0f, 2f, -0.5f), new Vector3(12f, 4f, 1f), new Color(0.19f, 0.20f, 0.23f));
        }

        static GameObject Marker(string name, Vector3 position, Vector3 scale, Color color)
        {
            return Box(name, position, scale, color);
        }

        static GameObject Box(string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                var floor = GameAssets.Floor();
                if (floor != null)
                    renderer.sharedMaterial = floor;
                renderer.material.color = color;
            }
            return go;
        }
    }
}
