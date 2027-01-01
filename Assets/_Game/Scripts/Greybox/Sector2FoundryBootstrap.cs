using Game.Bosses;
using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// MVP Foundry route, 230 m, using the Sector 2 kit in the preview order.
    /// </summary>
    public class Sector2FoundryBootstrap : MonoBehaviour
    {
        Sector2KitCatalog _kit;
        bool _kitMissing;

        void Awake()
        {
            CombatClockEnsure();
            GreyboxPlay.EnsureLight();
            _kit = Resources.Load<Sector2KitCatalog>("Boss/Sector2Kit");
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 0.9f, 4f);
            if (run.InRun && !Game.Flow.HomeBaseTravel.IsReturning)
            {
                if (!run.HasCheckpoint(GameFlow.Sector2Scene))
                    run.SetCheckpoint("S2_CP0", GameFlow.Sector2Scene, spawn);
                run.UseCheckpointForScene(GameFlow.Sector2Scene);
                spawn = run.CheckpointPosition;
            }
            else if (Game.Flow.HomeBaseTravel.IsReturning)
                spawn = run.ReturnPosition;
            var player = GreyboxPlay.EnsurePlayer(spawn);
            if (run.InRun && spawn.z >= 94f && spawn.z <= 200f && !run.AcrobaticsUnlocked)
                Game.Player.PlayerResources.WallRunTrial = true;
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-6f);
            PlaceSquads(player.transform);
            SpawnBoss(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            if (FindAnyObjectByType<Sector2Flow>() == null)
                new GameObject("Sector2Flow").AddComponent<Sector2Flow>();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            var run = RunState.Instance;
            if (player == null || run == null)
                return;
            float z = player.transform.position.z;
            if (z >= 316f)
                player.SetFallRespawnY(-16f);
            else if (z < 232f || z > 264f)
                player.SetFallRespawnY(-6f);
            else
                player.SetFallRespawnY(-20f);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.f7Key.wasPressedThisFrame && run.ChosenId != "G4")
            {
                DebugForceNoa = true;
                GameFlow.Load(GameFlow.Sector2Scene);
                return;
            }
#endif

            if (run.InRun && run.AcrobaticsUnlocked && player.transform.position.z >= 328f && player.transform.position.y < -6f)
            {
                run.SetCheckpoint("S3_Start", GameFlow.Sector3Scene, new Vector3(0f, 12.9f, 0f));
                GameFlow.Load(GameFlow.Sector3Scene);
            }
        }

        void OnGUI()
        {
            var run = RunState.Instance;
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (player == null)
                return;
            float z = player.transform.position.z;
            string hint = null;
            if (z > 30f && z < 46f)
                hint = "Double jump, then air dash across the gap.";
            else if (run != null && run.AcrobaticsUnlocked && z > 278f && z < 290f)
                hint = "Wall jump, then dash to the far wall.";
            else if (run != null && run.AcrobaticsUnlocked && z > 308f && z < 318f)
                hint = "Jump to self-catch.";
            if (hint != null)
                GUI.Label(new Rect(Screen.width * 0.5f - 260f, 48f, 520f, 28f), hint);
            if (run != null && z > 8f && z < 28f)
            {
                string chosen = string.IsNullOrEmpty(run.ChosenName) ? "Her" : run.ChosenName;
                GUI.Label(new Rect(Screen.width * 0.5f - 280f, 84f, 560f, 28f), chosen + ": \"I'm keeping track of how long you've been gone.\"");
            }
            if (_kitMissing)
                GUI.Label(new Rect(16f, Screen.height - 28f, 520f, 22f), "Sector 2 kit prefabs need an Editor reimport.");
        }

        static void CombatClockEnsure()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
        }

        void BuildRoute()
        {
            Place("s2_deck_arrival_8x8", new Vector3(0f, 0f, 4f));
            Lanes(8f, 16f);
            Place("s2_squad_deck_18x18", new Vector3(0f, 0f, 25f));
            Barriers(25f);
            GreyboxPlay.Box("S2_RestApproach", new Vector3(0f, -0.25f, 40.4f), new Vector3(8f, 0.5f, 12.8f), new Color(0.42f, 0.40f, 0.38f));
            RestCheckpoint.Create("s2_rest", "S2-RC", new Vector3(0f, 0f, 48f), GameFlow.Sector2Scene);
            GreyboxPlay.Box("S2_RestExit", new Vector3(0f, -0.25f, 57.6f), new Vector3(8f, 0.5f, 16.8f), new Color(0.42f, 0.40f, 0.38f));
            Place("s2_squad_deck_20x20", new Vector3(0f, 0f, 76f));
            Barriers(76f);
            Lanes(86f, 94f);
            GreyboxPlay.Box("S2_QuestApproach", new Vector3(0f, -0.25f, 98f), new Vector3(8f, 0.5f, 8f), new Color(0.42f, 0.40f, 0.38f));
            BuildJumpQuest();
            Place("s2_k1_printer_room_14x16", new Vector3(0f, 0f, 206f));
            PlacePrinter("s2_c20_printer_4x4", new Vector3(-4f, 0f, 214f));
            Place("s2_c21_checkpoint_pad_2x2", new Vector3(0f, 0f, 210f));
            Place("s2_c24_k2_corridor_6x10", new Vector3(0f, 0f, 222f));
            Place("s2_c21_checkpoint_pad_2x2", new Vector3(0f, 0f, 230f));
            Place("s2_c23_boss_gate_6x6", new Vector3(0f, 0f, 232f));
            HeroPropVisual.Place("hp_boss_gate_seal", new Vector3(0f, 3f, 231.5f), 0f, false);
            Place("s2_arena_connector_6x2", new Vector3(0f, 0f, 234f), 180f);
            BuildArena(248f);
            Place("s2_arena_connector_6x2", new Vector3(0f, 0f, 264f));
            Place("s2_k1_printer_room_14x16", new Vector3(0f, 0f, 264f));
            PlacePrinter("s2_c20_printer_4x4", new Vector3(-4f, 0f, 272f));
            Place("s2_c21_checkpoint_pad_2x2", new Vector3(0f, 0f, 268f));
            Place("s2_deck_arrival_8x8", new Vector3(0f, 0f, 284f));
            Place("s2_g2_wall_left_12x10", new Vector3(-2f, 0f, 286f), 0f, true, true);
            Place("s2_g2_wall_right_14x10", new Vector3(2f, 0f, 294f), 0f, true, true);
            Place("s2_g2_divider_2m", new Vector3(1f, 0f, 290f));
            Place("s2_g2_divider_2m", new Vector3(-1f, 0f, 298f));
            var g2Landing = Place("s2_g2_landing_6x8", new Vector3(0f, 0f, 312f));
            if (_kit != null && _kit.Find("s2_g2_landing_6x8") != null)
                g2Landing.transform.localScale = new Vector3(g2Landing.transform.localScale.x * (7.5f / 6f), g2Landing.transform.localScale.y, g2Landing.transform.localScale.z);
            Place("s2_g3_dive_edge_6x2", new Vector3(0f, 0f, 315f));
            Place("s2_g3_hard_floor_6x8", new Vector3(0f, -8f, 320f));
            Place("s2_exit_deck_6x6", new Vector3(0f, -8f, 327f));
            Place("s2_exit_portal_frame_4x4", new Vector3(0f, -8f, 330f));
            Place("s2_preview_ledge_4x4", new Vector3(26f, 8f, 38f));
            Place("s2_arena_wall_panel_8x6", new Vector3(28.25f, 6f, 46f));
            Place("s2_preview_ledge_4x4", new Vector3(26f, 8f, 54f));
            Place("s2_cache_platform_4x4", new Vector3(-8f, 0f, 90f));
            Place("s2_step_block_4x4x1", new Vector3(-12f, 2f, 90f));
            Place("s2_cache_platform_4x4", new Vector3(-12f, 5f, 90f));
            Place("s2_bg_stack_cluster", new Vector3(-50f, -20f, 60f), 20f, false);
            Place("s2_bg_foundry_stack_24m", new Vector3(40f, -16f, 20f), 0f, false);
            Place("s2_fd7_furnace_wall_8x12", new Vector3(12f, 0f, 100f), -90f, false);
            HeroPropVisual.Place("hp_s2_foundry_crucible_gantry", new Vector3(10.5f, 0f, 100f), -90f, false);
            HeroPropVisual.Place("hp_s2_foundry_stack_chunk", new Vector3(11f, 0f, 22f), 180f, false);

            PrinterStation.Create("sector2_preboss", new Vector3(-4f, 0f, 214f), new Vector3(-1f, 0.9f, 214f), 2);
            PrinterStation.Create("sector2_postboss", new Vector3(-4f, 0f, 272f), new Vector3(-1f, 0.9f, 272f), 2);
            Checkpoint("S2_CP0", new Vector3(0f, 0.9f, 4f), new Vector3(0f, 1f, 2f));
            Checkpoint("S2-RC", new Vector3(0f, 0.9f, 48f), new Vector3(0f, 1f, 48f));
            Checkpoint("S2-JQ", new Vector3(0f, 0.9f, 96f), new Vector3(0f, 1f, 96f));
            Checkpoint("S2_G1", new Vector3(0f, 0.9f, 108f), new Vector3(0f, 1f, 108f));
            Checkpoint("S2_CP1", new Vector3(0f, 0.9f, 210f), new Vector3(0f, 1f, 208f));
            Checkpoint("S2_CP2", new Vector3(0f, 0.9f, 230f), new Vector3(0f, 1f, 230f));
            Checkpoint("S2_CP3", new Vector3(0f, 0.9f, 268f), new Vector3(0f, 1f, 266f));
            Checkpoint("S2_A1", new Vector3(0f, 0.9f, 282f), new Vector3(0f, 1f, 282f));
            Checkpoint("S2_A2", new Vector3(0f, 0.9f, 310f), new Vector3(0f, 1f, 310f));
            Checkpoint("S2_CP4", new Vector3(0f, -7.1f, 325f), new Vector3(0f, -7f, 325f));

            var cache = GreyboxPlay.Box("S2_O1", new Vector3(-12f, 5.5f, 130f), Vector3.one, new Color(0.95f, 0.79f, 0.30f));
            cache.GetComponent<Collider>().isTrigger = true;
            var pickup = cache.AddComponent<ScrapPickup>();
            pickup.cacheId = "s2_o1";
            pickup.amount = 30;
            pickup.collectRadius = 1.2f;

            MarkDive(new Vector3(0f, 0.2f, 316f));
            MarkHardFloor(new Vector3(0f, -8f, 320f));
        }

        void BuildJumpQuest()
        {
            JumpQuestStart.Place("S2-JQ", new Vector3(0f, 1f, 96f), true);
            StructureKit.Place("Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_trial_pylon_2x4.fbx", new Vector3(0f, 0f, 96f));
            var shard = GreyboxPlay.Box("S2_GearShard", new Vector3(0f, 1f, 96f), Vector3.one, new Color(0.95f, 0.79f, 0.30f));
            shard.GetComponent<Collider>().isTrigger = true;
            shard.AddComponent<GearShardPickup>();
            Place("s2_g1_takeoff_4x12", new Vector3(0f, 0f, 108f));
            Place("s2_g1_landing_4x8", new Vector3(0f, 0f, 130f));
            RequiredTraversal.Place("S2_Required_G1", new Vector3(0f, 1f, 120f), new Vector3(6f, 4f, 12f), "double_jump");
            LandingPad.Place("S2_Land_G1", new Vector3(0f, 1f, 130f), new Vector3(6f, 3f, 6f));
            GreyboxPlay.Box("S2_W1_Deck", new Vector3(0f, -0.25f, 140f), new Vector3(6f, 0.5f, 8f), new Color(0.4f, 0.42f, 0.46f));
            var w1 = StructureKit.Place("Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_w1_wall_14x10.fbx", new Vector3(-3.6f, 0f, 153f));
            w1.name = "S2_W1_Wall";
            w1.layer = 8;
            w1.tag = "WallRunnable";
            RequiredTraversal.Place("S2_Required_W1", new Vector3(0f, 1f, 153f), new Vector3(8f, 4f, 18f), "wall_run");
            LandingPad.Place("S2_Land_W1", new Vector3(0f, 1f, 166f), new Vector3(6f, 3f, 8f));
            StructureKit.Place("Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_w1_landing_deck_6x8.fbx", new Vector3(0f, 0f, 166f));
            var w2a = GreyboxPlay.Box("S2_W2_WallA", new Vector3(-3.2f, 3f, 174f), new Vector3(0.5f, 6f, 10f), new Color(0.13f, 0.78f, 0.85f));
            w2a.layer = 8;
            w2a.tag = "WallRunnable";
            var w2b = GreyboxPlay.Box("S2_W2_WallB", new Vector3(3.2f, 3f, 184f), new Vector3(0.5f, 6f, 10f), new Color(0.13f, 0.78f, 0.85f));
            w2b.layer = 8;
            w2b.tag = "WallRunnable";
            RequiredTraversal.Place("S2_Required_W2", new Vector3(0f, 1f, 178f), new Vector3(8f, 4f, 18f), "wall_jump");
            GreyboxPlay.Box("S2_W2_Land", new Vector3(0f, -0.25f, 194f), new Vector3(6f, 0.5f, 8f), new Color(0.4f, 0.42f, 0.46f));
            LandingPad.Place("S2_Land_W2", new Vector3(0f, 1f, 194f), new Vector3(6f, 3f, 6f));
            StructureKit.Place("Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_trial_exit_gate_6x6.fbx", new Vector3(0f, 0f, 200f));
            var gate = new GameObject("S2_TrialExit");
            gate.transform.position = new Vector3(0f, 1f, 200f);
            var box = gate.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(8f, 4f, 2f);
            gate.AddComponent<WallRunTrialExit>();
        }

        void BuildArena(float centerZ)
        {
            Place("s2_arena_floor_half_28m", new Vector3(0f, 0f, centerZ));
            Place("s2_arena_floor_half_28m", new Vector3(0f, 0f, centerZ), 180f);
            float[] angles = { 30f, 150f, 210f, 330f };
            foreach (float angle in angles)
            {
                float rad = angle * Mathf.Deg2Rad;
                float nx = Mathf.Sin(rad);
                float nz = Mathf.Cos(rad);
                Place("s2_arena_wall_panel_8x6", new Vector3(14.25f * nx, 0f, centerZ + 14.25f * nz), angle, true, true);
                Place("s2_arena_wall_apron", new Vector3(14f * nx, 0f, centerZ + 14f * nz), angle);
            }
            Place("s2_arena_platform_4x4x1", new Vector3(9.01f, 0f, centerZ + 6.31f), 55f);
            Place("s2_arena_platform_4x4x1", new Vector3(-9.01f, 0f, centerZ - 6.31f), 235f);
            Place("s2_ramp_platform_2x4", new Vector3(9.01f, 0f, centerZ + 6.31f + 3f), 180f);
            Place("s2_ramp_platform_2x4", new Vector3(-9.01f, 0f, centerZ - 6.31f - 3f));
            Place("s2_fd2_vent_socket_4x4", new Vector3(10f, 0f, centerZ));
            Place("s2_fd2_vent_socket_4x4", new Vector3(-10f, 0f, centerZ));
            SpawnVent(new Vector3(10f, 0.05f, centerZ));
            SpawnVent(new Vector3(-10f, 0.05f, centerZ));
        }

        static void SpawnVent(Vector3 position)
        {
            var vent = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vent.name = "FoundryVent";
            vent.transform.position = position;
            vent.transform.localScale = new Vector3(4f, 0.05f, 4f);
            Object.Destroy(vent.GetComponent<Collider>());
            vent.AddComponent<FoundryVent>();
        }

        void Lanes(float z0, float z1)
        {
            float z = z0;
            while (z < z1 - 0.01f)
            {
                if (z1 - z >= 8f)
                {
                    Place("s2_a1_corridor_railed_4x8", new Vector3(0f, 0f, z + 4f));
                    z += 8f;
                }
                else
                {
                    Place("s2_a6_corridor_short_4x4", new Vector3(0f, 0f, z + 2f));
                    z += 4f;
                }
            }
        }

        void Barriers(float zc)
        {
            Place("s2_b5_barrier_tall_4x2", new Vector3(-6f, 0f, zc - 4f));
            Place("s2_b5_barrier_tall_4x2", new Vector3(6f, 0f, zc - 4f));
        }

        void PlacePrinter(string piece, Vector3 position)
        {
            var printer = Place(piece, position, -90f);
            HeroPropVisual.HidePrinterColumn(printer);
            HeroPropVisual.Place("hp_printer_core", position, -90f, true);
        }

        GameObject Place(string piece, Vector3 position, float yaw = 0f, bool collide = true, bool wallRun = false)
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
                _kitMissing = true;
                go = GreyboxPlay.Box(piece, position + Vector3.down * 0.25f, FallbackSize(piece), new Color(0.45f, 0.42f, 0.40f));
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                if (!collide)
                    go.GetComponent<Collider>().enabled = false;
            }
            if (wallRun)
            {
                go.layer = 8;
                go.tag = "WallRunnable";
            }
            return go;
        }

        static void PrepareColliders(GameObject root, bool collide)
        {
            bool foundCol = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                bool col = filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!col)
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
            {
                var box = root.AddComponent<BoxCollider>();
                box.size = new Vector3(4f, 0.5f, 4f);
            }
        }

        static Vector3 FallbackSize(string piece)
        {
            if (piece.Contains("squad_deck_18")) return new Vector3(18f, 0.5f, 18f);
            if (piece.Contains("squad_deck_20")) return new Vector3(20f, 0.5f, 20f);
            if (piece.Contains("k1_printer")) return new Vector3(14f, 0.5f, 16f);
            if (piece.Contains("g1_takeoff")) return new Vector3(4f, 0.5f, 12f);
            if (piece.Contains("g2_landing")) return new Vector3(7.5f, 0.5f, 8f);
            if (piece.Contains("arena_floor")) return new Vector3(28f, 0.5f, 14f);
            if (piece.Contains("wall")) return new Vector3(0.5f, 6f, 8f);
            return new Vector3(4f, 0.5f, 8f);
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S2_S1", player, new Vector3(0f, 4f, 18f), SquadTrigger.BuildS2MvpS1("S2_S1", new Vector3(0f, 0f, 25f)), run.SquadCleared("S2_S1"), 7, 18f, 16f, 34f);
            PlaceSquad("S2_S2", player, new Vector3(0f, 4f, 68f), SquadTrigger.BuildS2MvpS2("S2_S2", new Vector3(0f, 0f, 76f)), run.SquadCleared("S2_S2"), 8, 20f, 66f, 86f);
        }

        static void PlaceSquad(string id, Transform player, Vector3 trigger, SquadWave[] waves, bool cleared, int bonus, float width, float entryZ, float exitZ)
        {
            if (cleared)
                return;
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<SquadTrigger>();
            squad.Configure(id, 1, player, trigger, new Vector3(width, 12f, 3f), waves);
            squad.ClearBonusXp = bonus;
            var entry = GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(0f, 4f, entryZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(0f, 4f, exitZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            squad.SetBarriers(entry, exit);
        }

        void SpawnBoss(Transform player)
        {
            var run = RunState.Ensure();
            if (run.AcrobaticsUnlocked && !run.Sector2BossDefeated)
                return;
            var girl = ResolveGirl(run);
            if (DebugForceNoa && run.ChosenId != "G4")
            {
                run.OverrideSector2Boss("G4");
                girl = Resources.Load<GirlData>("Girls/Noa");
            }
            var sector = Resources.Load<SectorData>("Boss/Sector2");
            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = girl != null ? girl.displayName + "_Slot2" : "Iris_Slot2";
            boss.transform.position = new Vector3(0f, 0.9f, 250f);
            bool rheaLook = girl != null && girl.id == "G2";
            GreyboxPlay.Tint(boss, rheaLook ? new Color(0.188f, 0.204f, 0.231f) : girl != null ? girl.palettePrimary : new Color(0.44f, 0.72f, 0.91f));
            if (rheaLook)
            {
                var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                core.name = "FurnaceCore";
                core.transform.SetParent(boss.transform, false);
                core.transform.localPosition = new Vector3(0f, 0.25f, 0.45f);
                core.transform.localScale = Vector3.one * 0.35f;
                GreyboxPlay.Tint(core, new Color(1f, 0.624f, 0.110f));
                var coreCollider = core.GetComponent<Collider>();
                if (coreCollider != null)
                    coreCollider.enabled = false;
            }
            var torso = new GameObject("Torso");
            torso.transform.SetParent(boss.transform, false);
            torso.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            var rheaKit = Resources.Load<BossArchetypeData>("Boss/RheaArchetype");
            if (UseRheaController && girl != null && girl.id == "G2" && rheaKit != null)
            {
                var rhea = boss.AddComponent<RheaBossController>();
                rhea.Configure(rheaKit, sector, girl, player, new Vector3(0f, 0f, 248f));
                if (run.Sector2BossDefeated)
                    rhea.RestoreDefeat();
                return;
            }
            var controller = boss.AddComponent<IrisBossController>();
            controller.Configure(sector, girl, player, new Vector3(0f, 0f, 248f));
            if (girl == null || girl.id == "G6")
                IrisVisual.TryAttach(boss);
            if (run.Sector2BossDefeated)
                controller.RestoreDefeat();
        }

        public static bool UseRheaController = true;
        public static bool DebugForceNoa;

        static string Slot2Id(RunState run)
        {
            var girl = ResolveGirl(run);
            return girl != null ? girl.id : "G6";
        }

        static GirlData ResolveGirl(RunState run)
        {
            if (run != null && run.Lineup != null)
            {
                for (int i = 0; i < run.Lineup.sectorIds.Count; i++)
                {
                    if (run.Lineup.sectorIds[i] == "sector2")
                    {
                        var saved = run.FindGirl(run.Lineup.bossIds[i]);
                        if (saved != null && saved.id != run.ChosenId)
                            return saved;
                    }
                }
            }
            string id = BossSlotResolver.Resolve("sector2", run != null ? run.ChosenId : null) ?? "G6";
            return Resources.Load<GirlData>(id == "G2" ? "Girls/Rhea" : id == "G4" ? "Girls/Noa" : "Girls/Iris");
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
            var go = new GameObject(id);
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 3f, 2f);
            var checkpoint = go.AddComponent<RunCheckpoint>();
            checkpoint.checkpointId = id;
            checkpoint.respawn = respawn;
            checkpoint.sceneName = GameFlow.Sector2Scene;
        }

        static void MarkDive(Vector3 position)
        {
            var go = new GameObject("DiveEdge");
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 2f, 2f);
            go.AddComponent<DiveEdge>();
        }

        static void MarkHardFloor(Vector3 position)
        {
            var go = new GameObject("HardLanding");
            go.transform.position = position;
            go.AddComponent<HardLandingMarker>();
        }
    }

    public class DiveEdge : MonoBehaviour { }
    public class HardLandingMarker : MonoBehaviour { }
}
