using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Crown Spire approach from the Sector 3 kit. S3-A and S3-C use resolved
    /// straight gates rather than the preview joints.
    /// </summary>
    public class Sector3ApproachBootstrap : MonoBehaviour
    {
        Sector3KitCatalog _kit;

        static readonly float[] RouteKeys =
        {
            0, 8, 12, 18, 30, 34, 42, 46, 54, 62, 68, 86, 94,
            100, 106, 110, 116, 132, 140, 144, 152, 160, 166, 186, 194,
            200, 204, 208, 214, 226, 230, 238, 242, 250, 258, 264, 286, 294
        };

        static readonly Vector3[] RoutePos =
        {
            new Vector3(23.96f, 0f, 1.41f), new Vector3(22.16f, 0f, 9.21f), new Vector3(20.33f, -8f, 12.76f),
            new Vector3(16.53f, -8f, 17.40f), new Vector3(6.04f, -8f, 23.23f), new Vector3(2.09f, -8f, 23.91f),
            new Vector3(-5.88f, -10f, 23.27f), new Vector3(-9.66f, -12f, 21.97f), new Vector3(-16.35f, -12f, 17.57f),
            new Vector3(-21.21f, -14f, 11.22f), new Vector3(-23.33f, -14f, 5.61f), new Vector3(-20.67f, -14f, -12.19f),
            new Vector3(-15.52f, -16f, -18.31f), new Vector3(-10.49f, -16f, -21.59f), new Vector3(-4.81f, -16f, -23.51f),
            new Vector3(-0.84f, -24f, -23.99f), new Vector3(5.14f, -24f, -23.44f), new Vector3(18.73f, -24f, -15.00f),
            new Vector3(22.62f, -26f, -8.01f), new Vector3(23.64f, -28f, -4.15f), new Vector3(23.69f, -28f, 3.85f),
            new Vector3(21.11f, -30f, 11.43f), new Vector3(17.61f, -30f, 16.30f), new Vector3(-0.85f, -30f, 23.98f),
            new Vector3(-8.69f, -32f, 22.37f), new Vector3(-13.97f, -32f, 19.52f), new Vector3(-17.01f, -32f, 16.93f),
            new Vector3(-19.59f, -40f, 13.87f), new Vector3(-22.42f, -40f, 8.57f), new Vector3(-23.76f, -40f, -3.35f),
            new Vector3(-22.88f, -40f, -7.25f), new Vector3(-19.22f, -42f, -14.37f), new Vector3(-16.57f, -44f, -17.36f),
            new Vector3(-9.94f, -44f, -21.84f), new Vector3(-2.21f, -46f, -23.90f), new Vector3(3.78f, -46f, -23.70f),
            new Vector3(21.50f, -46f, -10.66f), new Vector3(23.81f, -48f, -3.00f)
        };

        static readonly float[] RouteHeading =
        {
            347.0f, 332.7f, 320.7f, 299.0f, 279.8f, 265.4f, 251.0f, 236.7f, 217.5f, 200.7f, 171.5f, 139.9f, 123.1f,
            108.7f, 96.8f, 84.8f, 58.2f, 29.1f, 14.7f, 0.4f, 341.2f, 324.4f, 292.6f, 258.4f, 241.6f,
            229.6f, 220.1f, 208.1f, 186.5f, 167.2f, 152.8f, 138.4f, 124.1f, 104.9f, 88.1f, 53.6f, 16.8f, 0.0f
        };

        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            _kit = Resources.Load<Sector3KitCatalog>("Boss/Sector3Kit");
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 12.9f, 0f);
            if (run.InRun)
            {
                if (!run.HasCheckpoint(GameFlow.Sector3Scene))
                    run.SetCheckpoint("S3_Start", GameFlow.Sector3Scene, spawn);
                run.UseCheckpointForScene(GameFlow.Sector3Scene);
                spawn = run.CheckpointPosition;
            }
            var player = GreyboxPlay.EnsurePlayer(spawn);
            string checkpointId = run.InRun ? run.CheckpointId : "S3_Start";
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(FallPlane(checkpointId));
            PlaceSquads(player.transform);
            BuildHalls();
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
            Vector3 gap = At(110f, 3f);
            if (Vector3.Distance(player.transform.position, gap) < 8f)
                GUI.Label(new Rect(Screen.width * 0.5f - 160f, 116f, 320f, 28f), "Double jump, then dash.");
        }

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
                default: return -28f;
            }
        }

        void BuildRoute()
        {
            PlaceCentre("s3_transfer_lift_6x6", new Vector3(0f, 12f, 0f), 0f, true, true);
            PlaceCentre("s3_crown_anchor_deck_12x12", Vector3.zero, 0f);
            Vector3 route0 = At(0f);
            float connectorYaw = Mathf.Atan2(route0.x, route0.z) * Mathf.Rad2Deg;
            Vector3 mid = route0 * 0.5f;
            mid.y = 0f;
            var skip = GreyboxPlay.Box("S3_SpiralSkipSeal", mid + Vector3.up * 2f, new Vector3(6f, 4f, 1f), new Color(0.2f, 0.2f, 0.22f));
            skip.transform.rotation = Quaternion.Euler(0f, connectorYaw, 0f);
            PlaceEntry("s3_anchor_gate_6x6", mid, connectorYaw);
            NoLedge(GameObject.Find("s3_anchor_gate_6x6"));

            PlaceEntry("s3_s3a_dive_takeoff_4x6", At(0f), Heading(0f));
            Vector3 diveEdge = At(0f) + Forward(Heading(0f)) * 6f;
            Dive("S3_A_DiveEdge", diveEdge + Vector3.up * 0.2f);
            Vector3 hardEntry = diveEdge;
            hardEntry.y = -8f;
            PlaceEntry("s3_s3a_hard_floor_6x8", hardEntry, Heading(0f));
            Hard("S3_A_HardLanding", hardEntry + Forward(Heading(0f)) * 4f);
            Vector3 landEntry = hardEntry + Forward(Heading(0f)) * 8f;
            PlaceEntry("s3_lane_4x4", landEntry, Heading(0f));
            Join(landEntry + Forward(Heading(0f)) * 4f, At(18f), -8f);

            PlaceRing(18f, "S3_R1");
            Put("s3_lane_4x4", 30f);
            Put("s3_ramp_descend_4x8", 34f);
            Put("s3_jump_landing_4x8", 46f);
            Put("s3_jump_landing_4x6", 62f);
            Put("s3_squad_deck_18x18", 68f);
            Put("s3_ramp_descend_4x8", 86f);
            Put("s3_lane_4x6", 94f);
            CheckpointPad(94f);
            Checkpoint("C1", At(94f, 3f) + Vector3.up * 0.9f, At(94f, 3f) + Vector3.up);

            Put("s3_lane_4x6", 100f);
            Lift("L2", 106f, -24f);
            Put("s3_s3b_takeoff_4x6", 110f);
            Put("s3_s3b_landing_4x4", 116f, 12f);
            Put("s3_ramp_descend_4x8", 132f);
            Put("s3_jump_landing_4x8", 144f);
            Put("s3_jump_landing_4x6", 160f);
            Put("s3_squad_deck_20x20", 166f);
            Put("s3_ramp_descend_4x8", 186f);
            Put("s3_lane_4x6", 194f);
            CheckpointPad(194f);
            Checkpoint("C2", At(194f, 3f) + Vector3.up * 0.9f, At(194f, 3f) + Vector3.up);
            PlaceCache("s3_e", 30, At(194f, 3f, -27f, 7f), Heading(194f));

            Put("s3_lane_4x4", 200f);
            Lift("L3", 204f, -40f);
            Put("s3_lane_4x6", 208f);
            PlaceRing(214f, "S3_R2");
            float outward = Outward(214f);
            PlaceCache("s3_o4", 35, At(214f, 12f, null, outward * 12f), Heading(214f));
            Put("s3_lane_4x4", 226f);
            Put("s3_s3c_takeoff_ramp_4x8", 230f);
            BuildS3C();
            Put("s3_squad_deck_22x22", 264f);
            BuildS3D();
            Put("s3_ramp_descend_4x8", 286f);
            Put("s3_lane_4x6", 294f);
            CheckpointPad(294f);
            Checkpoint("C3", At(294f, 3f) + Vector3.up * 0.9f, At(294f, 3f) + Vector3.up);
            if (BuildProfile.Target)
                BuildS3F();

            const float x = 23.81f;
            const float y = -48f;
            PlaceEntry("s3_squad_deck_20x20", new Vector3(x, y, 3f), 0f);
            PlaceEntry("s3_lane_4x4", new Vector3(x, y, 23f), 0f);
            PlaceEntry("s3_k1_printer_room_14x16", new Vector3(x, y, 27f), 0f);
            PlaceCentre("s3_printer_4x4", new Vector3(x - 4f, y, 35f), 0f);
            PrinterStation.Create("sector3_preboss", new Vector3(x - 4f, y, 35f), new Vector3(x - 1f, y + 0.9f, 35f), 3);
            Checkpoint("S3_CP1", new Vector3(x, y + 0.9f, 31f), new Vector3(x, y + 1f, 29f));
            PlaceEntry("s3_k2_corridor_6x10", new Vector3(x, y, 43f), 0f);
            Checkpoint("S3_GATE", new Vector3(x, y + 0.9f, 51f), new Vector3(x, y + 1f, 51f));
            PlaceEntry("s3_c23_boss_gate_6x6", new Vector3(x, y, 53f), 0f);
            NoLedge(GameObject.Find("s3_c23_boss_gate_6x6"));
            Gate();
            Checkpoint("S3_Start", new Vector3(0f, 12.9f, 0f), At(0f, 2f) + Vector3.up);
            CheckpointPad(0f, 2f);

            PlaceCentre("s3_cr1_spire_segment_t1", Vector3.zero, 0f, false);
            PlaceCentre("s3_cr1_spire_segment_t2", new Vector3(0f, -16f, 0f), 0f, false);
            PlaceCentre("s3_cr1_spire_segment_t3", new Vector3(0f, -32f, 0f), 0f, false);
            PlaceCentre("s3_bg_underside_slab", new Vector3(0f, 14f, 0f), 0f, false);
            PlaceCentre("s3_bg_support_fins", new Vector3(0f, 14f, 0f), 0f, false);
        }

        void BuildS3C()
        {
            float heading = 138.4f;
            Vector3 gapStart = At(238f);
            var left = PlaceEntry("s3_s3c_wall_left_10m", gapStart + Forward(heading) - Right(heading) * 2f, heading, true, true);
            left.transform.localScale = new Vector3(-1f, 1f, 1f);
            NoLedge(left);
            var right = PlaceEntry("s3_s3c_wall_right_15m", gapStart + Forward(heading) * 7f + Right(heading) * 2f, heading, true, true);
            NoLedge(right);
            var divider = PlaceEntry("s3_s3c_divider_left_2m", gapStart + Forward(heading) * 11f, heading);
            NoLedge(divider);
            Vector3 landing = gapStart + Forward(heading) * 22f;
            landing.y = -46f;
            PlaceEntry("s3_s3c_landing_4x4", landing, heading);
            Join(landing + Forward(heading) * 4f, At(264f), -46f);
        }

        void BuildS3D()
        {
            Vector3 side = At(264f, 4f, -46f, 15f);
            PlaceCentre("s3_lane_4x4", side, Heading(264f));
            var ramp = GreyboxPlay.Box("S3_D_Access", side + Right(Heading(264f)) * 4f + Vector3.up * 4f, new Vector3(4f, 0.4f, 8.5f), new Color(0.35f, 0.55f, 0.42f));
            ramp.transform.rotation = Quaternion.Euler(-45f, Heading(264f) + 90f, 0f);
            Vector3 dive = At(264f, 4f, -38f, 15f);
            PlaceCentre("s3_s3d_dive_platform_4x4", dive, Heading(264f));
            Dive("S3_D_DiveEdge", dive + Forward(Heading(264f)) * 2f + Vector3.up * 0.2f);
            Vector3 cache = dive + Forward(Heading(264f)) * 4f;
            cache.y = -46f;
            PlaceCache("s3_d", 30, cache, Heading(264f));
            Hard("S3_D_HardLanding", cache);
        }

        void BuildS3F()
        {
            NoLedge(PlaceEntry("s3_s3f_wall_16m", At(294f, 5.6f, null, 2f), Heading(294f) + 90f, true, true));
            NoLedge(PlaceEntry("s3_s3f_wall_16m", At(294f, 0.4f, null, 18f), Heading(294f) - 90f, true, true));
            PlaceCache("s3_f", 30, At(294f, 3f, null, 20f), Heading(294f));
        }

        void PlaceRing(float route, string id)
        {
            Put("s3_ring_deck_12x12", route);
            float outward = Outward(route);
            Put("s3_ring_bypass_4x12", route, 0f, null, outward * 8f);
            Diagonal(At(route), At(route, 0f, null, outward * 8f));
            Diagonal(At(route, 12f, null, outward * 8f), At(route, 12f));
            Ring(id, At(route, 6f) + Vector3.up * 0.05f);
        }

        void Join(Vector3 from, Vector3 to, float y)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float dist = delta.magnitude;
            if (dist < 0.4f)
                return;
            float yaw = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
            Vector3 dir = delta / dist;
            float placed = 0f;
            while (placed < dist - 0.2f)
            {
                string piece = dist - placed >= 6f ? "s3_lane_4x6" : "s3_lane_4x4";
                float length = piece == "s3_lane_4x6" ? 6f : 4f;
                Vector3 entry = from + dir * placed;
                entry.y = y;
                PlaceEntry(piece, entry, yaw);
                placed += Mathf.Min(length, dist - placed + 0.2f);
            }
        }

        void Diagonal(Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from;
            PlaceEntry("s3_bypass_wedge_4x3", from, Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg);
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S3_S1", 1, player, new Vector3(40f, 0f, 20f), SquadTrigger.BuildS3MvpS1("S3_S1", new Vector3(40f, 0f, 20f)), run.SquadCleared("S3_S1"), 18f, 0f, 3);
            // This deck has no side walls, so the Spider perches on the closed exit barrier.
            Game.Enemies.SpiderPerchAnchor.Create("S3_S1_Spider_L", new Vector3(37f, 2.8f, 28.6f), new Vector3(37f, 0f, 25.8f), 0f);
            Game.Enemies.SpiderPerchAnchor.Create("S3_S1_Spider_R", new Vector3(43f, 2.8f, 28.6f), new Vector3(43f, 0f, 25.8f), 0f);
            PlaceSquad("S3_S2", 2, player, new Vector3(40f, 0f, 120f), SquadTrigger.BuildS3MvpS2("S3_S2", new Vector3(40f, 0f, 120f)), run.SquadCleared("S3_S2"), 20f, 0f, 2);
            PlaceSquad("S3_S3", 2, player, new Vector3(40f, 0f, 150f), SquadTrigger.BuildS3MvpS3("S3_S3", new Vector3(40f, 0f, 150f)), run.SquadCleared("S3_S3"), 22f, 0f, 3);
        }

        void BuildHalls()
        {
            GreyboxPlay.Box("S3_HallLink", new Vector3(20f, -0.25f, -8f), new Vector3(40f, 0.5f, 4f), new Color(0.35f, 0.38f, 0.42f));
            GreyboxPlay.Box("S3_HallLinkTurn", new Vector3(40f, -0.25f, -4f), new Vector3(6f, 0.5f, 8f), new Color(0.35f, 0.38f, 0.42f));
            SealHallLink();
            PlaceDiveBarrier();
            GreyboxPlay.Box("S3_HallA", new Vector3(40f, -0.25f, 40f), new Vector3(18f, 0.5f, 80f), new Color(0.35f, 0.38f, 0.42f));
            StructureKit.Place("Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_hall_widen_4to18.fbx", new Vector3(40f, 0f, 8f));
            StructureKit.Place("Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_hall_turn90_6x6.fbx", new Vector3(40f, 0f, 80f), 90f);
            GreyboxPlay.Box("S3_RestDeck", new Vector3(40f, -0.25f, 85f), new Vector3(18f, 0.5f, 10f), new Color(0.35f, 0.38f, 0.42f));
            RestCheckpoint.Create("s3_rest", "S3-RC", new Vector3(40f, 0f, 86f), GameFlow.Sector3Scene);
            StructureKit.Place("Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_hall_turn90_6x6.fbx", new Vector3(40f, 0f, 90f), -90f);
            GreyboxPlay.Box("S3_HallB", new Vector3(40f, -0.25f, 135f), new Vector3(20f, 0.5f, 90f), new Color(0.35f, 0.38f, 0.42f));
            Vector3 hallEnd = new Vector3(40f, 0f, 180f);
            Vector3 spiral = At(0f);
            Vector3 delta = spiral - hallEnd;
            var link = GreyboxPlay.Box("S3_HallToSpiral", (hallEnd + spiral) * 0.5f + Vector3.down * 0.25f, new Vector3(8f, 0.5f, delta.magnitude), new Color(0.35f, 0.38f, 0.42f));
            link.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            StructureKit.Place("Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_jq_entry_arch_6x6.fbx", hallEnd);
            JumpQuestStart.Place("S3-JQ", hallEnd + Vector3.up, false);
            JumpQuestExit.Place("S3-JQ-Exit", At(294f) + Vector3.up);
            Checkpoint("S3-RC", new Vector3(40f, 0.9f, 86f), new Vector3(40f, 1f, 86f));
            Checkpoint("S3-JQ", hallEnd + Vector3.up * 0.9f, hallEnd + Vector3.up);
            RequiredTraversal.Place("S3_Required_Dive", spiral + Vector3.up, new Vector3(6f, 4f, 6f), "cliff_dive");
            LandingPad.Place("S3_Land_C1", At(94f) + Vector3.up, new Vector3(6f, 3f, 6f));
            StructureKit.Place("Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_landing_deck_stamina_6x8.fbx", At(94f));
        }

        void SealHallLink()
        {
            // Spiral-facing edge of HallLink. The kit wall is 10 m tall, above a double jump.
            // Cover the jump span toward the dive, and leave HallLinkTurn open into Hall A.
            PlaceEntry("s3_s3f_wall_16m", new Vector3(8f, 0f, -5.7f), 90f, true, false);
            PlaceEntry("s3_s3f_wall_16m", new Vector3(24f, 0f, -5.7f), 90f, true, false);
        }

        void PlaceDiveBarrier()
        {
            Vector3 takeoff = At(0f);
            var barrier = GreyboxPlay.Box("S3_DiveBarrier", takeoff + Vector3.up * 4f, new Vector3(8f, 8f, 1.2f), new Color(0.2f, 0.2f, 0.22f));
            barrier.transform.rotation = Quaternion.Euler(0f, Heading(0f), 0f);
            var renderer = barrier.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
            barrier.AddComponent<Sector3DiveBarrier>();
            if (Sector3DiveBarrier.ShouldOpen(RunState.Instance))
            {
                var collider = barrier.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
            }
        }

        void Barricades(Vector3 centre, float heading, float width)
        {
            PlaceCentre("s3_b5_barricade_4x2", centre + Right(heading) * 6f - Forward(heading) * 4f, heading);
            PlaceCentre("s3_b5_barricade_4x2", centre - Right(heading) * 6f - Forward(heading) * 4f, heading);
            PlaceEntry("s3_combat_pad_6x4x1", centre + Forward(heading) * 2f, heading);
            for (int i = 1; i < 4; i += 2)
            {
                float yaw = heading + i * 90f;
                var wall = GreyboxPlay.Box("SquadSeal", centre + Forward(yaw) * (width * 0.5f) + Vector3.up * 3f, new Vector3(width, 6f, 0.3f), new Color(0.3f, 0.32f, 0.34f));
                wall.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }

        static void PlaceSquad(string id, int fight, Transform player, Vector3 centre, SquadWave[] waves, bool cleared, float width, float heading, int bonus)
        {
            if (cleared)
                return;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<SquadTrigger>();
            squad.Configure(id, fight, player, centre + Vector3.up, new Vector3(width, 4f, 2f), waves);
            go.transform.rotation = Quaternion.Euler(0f, heading, 0f);
            squad.ClearBonusXp = bonus;
            Quaternion rot = Quaternion.Euler(0f, heading, 0f);
            Vector3 forward = rot * Vector3.forward;
            float half = width * 0.5f;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", centre + Vector3.up * 3f - forward * half, new Vector3(width, 6f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", centre + Vector3.up * 3f + forward * half, new Vector3(width, 6f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            entry.transform.rotation = rot;
            exit.transform.rotation = rot;
            squad.SetBarriers(entry, exit);
        }

        void Put(string piece, float route, float along = 0f, float? y = null, float lat = 0f)
        {
            PlaceEntry(piece, At(route, along, y, lat), Heading(route));
        }

        void CheckpointPad(float route, float along = 3f)
        {
            PlaceCentre("s3_checkpoint_pad_2x2", At(route, along), Heading(route));
        }

        GameObject PlaceEntry(string piece, Vector3 entry, float yaw, bool collide = true, bool wallRun = false)
        {
            return Place(piece, entry, yaw, collide, wallRun);
        }

        void PlaceCache(string cacheId, int amount, Vector3 centre, float yaw)
        {
            var platform = PlaceCentre("s3_cache_platform_4x4", centre, yaw);
            var cache = GreyboxPlay.Box(cacheId, centre + Vector3.up * 0.6f, Vector3.one, new Color(0.95f, 0.79f, 0.30f));
            cache.GetComponent<Collider>().isTrigger = true;
            var pickup = cache.AddComponent<ScrapPickup>();
            pickup.cacheId = cacheId;
            pickup.amount = amount;
            pickup.collectRadius = 1.2f;
            if (platform != null)
                cache.transform.SetParent(platform.transform, true);
        }

        GameObject PlaceCentre(string piece, Vector3 centre, float yaw, bool collide = true, bool lift = false)
        {
            var go = Place(piece, centre, yaw, collide, false);
            if (lift)
                ArmLift(go, true, 0f);
            return go;
        }

        GameObject Place(string piece, Vector3 position, float yaw, bool collide, bool wallRun)
        {
            GameObject prefab = _kit != null ? _kit.Find(piece) : null;
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
                go.name = piece;
                PrepareColliders(go, collide);
            }
            else
            {
                go = GreyboxPlay.Box(piece, position + Vector3.down * 0.25f, Fallback(piece), new Color(0.45f, 0.48f, 0.52f));
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                if (!collide)
                    go.GetComponent<Collider>().enabled = false;
            }
            if (wallRun)
                StructureKit.MarkWallRunnable(go);
            return go;
        }

        static Vector3 Fallback(string piece)
        {
            if (piece.Contains("squad_deck_18")) return new Vector3(18f, 0.5f, 18f);
            if (piece.Contains("squad_deck_20")) return new Vector3(20f, 0.5f, 20f);
            if (piece.Contains("squad_deck_22")) return new Vector3(22f, 0.5f, 22f);
            if (piece.Contains("ring_deck") || piece.Contains("crown_anchor")) return new Vector3(12f, 0.5f, 12f);
            if (piece.Contains("connector")) return new Vector3(4f, 0.5f, 12f);
            if (piece.Contains("k1_printer")) return new Vector3(14f, 0.5f, 16f);
            if (piece.Contains("wall")) return new Vector3(0.5f, 8f, 10f);
            return new Vector3(4f, 0.5f, 6f);
        }

        static void PrepareColliders(GameObject root, bool collide)
        {
            bool foundCol = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                foundCol = true;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
                if (!collide)
                    continue;
                var meshCollider = filter.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
            if (!foundCol && collide && root.GetComponentInChildren<Collider>() == null)
                root.AddComponent<BoxCollider>();
        }

        void Lift(string name, float route, float bottomY)
        {
            var go = PlaceEntry("s3_cr2_lift_4x4", At(route), Heading(route));
            go.name = name;
            ArmLift(go, false, bottomY);
        }

        static void ArmLift(GameObject go, bool transfer, float bottomY)
        {
            var mover = go.AddComponent<MovingDeck>();
            mover.axis = Vector3.down;
            mover.shuttle = true;
            if (transfer)
            {
                mover.amplitude = 6f;
                mover.hold = 2f;
                mover.travel = 3f;
                mover.period = (mover.hold + mover.travel) * 2f;
            }
            else
            {
                mover.amplitude = Mathf.Abs(bottomY - go.transform.position.y) * 0.5f;
                mover.hold = 1.5f;
                mover.travel = 2f;
                mover.period = (mover.hold + mover.travel) * 2f;
            }
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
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

        static void Ring(string id, Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = id;
            go.transform.position = position;
            go.transform.localScale = new Vector3(8f, 0.04f, 8f);
            go.GetComponent<Collider>().isTrigger = true;
            go.GetComponent<Renderer>().material.color = new Color(0.14f, 0.14f, 0.16f);
            go.AddComponent<EnergyRing>().ringId = id;
        }

        static void Gate()
        {
            var go = new GameObject("BossGate_Trigger");
            go.transform.position = new Vector3(23.81f, -46f, 52f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 6f, 2f);
            var bossGate = go.AddComponent<BossGate>();
            bossGate.destinationScene = GameFlow.Sector3ArenaScene;
            bossGate.checkpointId = "S3_GATE";
            bossGate.checkpointScene = GameFlow.Sector3Scene;
            bossGate.checkpointPosition = new Vector3(23.81f, -47.1f, 51f);
        }

        static void Dive(string name, Vector3 position)
        {
            var dive = new GameObject(name);
            dive.transform.position = position;
            var box = dive.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 2f, 2f);
            dive.AddComponent<DiveEdge>();
        }

        static void Hard(string name, Vector3 position)
        {
            var hard = new GameObject(name);
            hard.transform.position = position;
            hard.AddComponent<HardLandingMarker>();
        }

        static void NoLedge(GameObject go)
        {
            if (go != null)
                go.tag = "NoLedgeGrab";
        }

        static Vector3 Centre(float route, float length) => At(route, length * 0.5f);

        static float Outward(float route)
        {
            Vector3 p = At(route);
            float h = Heading(route) * Mathf.Deg2Rad;
            return (p.x * Mathf.Cos(h) - p.z * Mathf.Sin(h)) > 0f ? 1f : -1f;
        }

        static Vector3 At(float route, float along = 0f, float? y = null, float lat = 0f)
        {
            int i = Index(route);
            float h = RouteHeading[i] * Mathf.Deg2Rad;
            Vector3 forward = new Vector3(Mathf.Sin(h), 0f, Mathf.Cos(h));
            Vector3 right = new Vector3(Mathf.Cos(h), 0f, -Mathf.Sin(h));
            Vector3 result = RoutePos[i] + forward * along + right * lat;
            if (y.HasValue)
                result.y = y.Value;
            return result;
        }

        static float Heading(float route) => RouteHeading[Index(route)];

        static int Index(float route)
        {
            for (int i = 0; i < RouteKeys.Length; i++)
            {
                if (Mathf.Abs(RouteKeys[i] - route) < 0.01f)
                    return i;
            }
            return 0;
        }

        static Vector3 Forward(float heading) => Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
        static Vector3 Right(float heading) => Quaternion.Euler(0f, heading, 0f) * Vector3.right;
    }
}
