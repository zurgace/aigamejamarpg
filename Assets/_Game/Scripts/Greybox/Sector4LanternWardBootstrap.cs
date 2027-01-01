using Game.Data;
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
        Sector4KitCatalog _kit;
        GameObject _exitBarrier;
        GameObject _exitWall;
        GameObject _sector3Link;
        bool _dropping;
        readonly GameObject[] _lanternPosts = new GameObject[4];
        readonly Renderer[] _lanternRenderers = new Renderer[4];
        int _lanternDimmed = -1;
        MaterialPropertyBlock _lanternBlock;
        readonly GameObject[] _lockBarriers = new GameObject[6];
        string _comm = "";
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            GreyboxPlay.EnsureLight();
            _kit = Resources.Load<Sector4KitCatalog>("Boss/Sector4Kit");
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, -47.1f, 4f);
            if (run.InRun && !Game.Flow.HomeBaseTravel.IsReturning)
            {
                if (!run.HasCheckpoint(GameFlow.Sector4Scene))
                    run.SetCheckpoint("S4_CP0", GameFlow.Sector4Scene, spawn);
                run.UseCheckpointForScene(GameFlow.Sector4Scene);
                spawn = run.CheckpointPosition;
            }
            else if (Game.Flow.HomeBaseTravel.IsReturning)
                spawn = run.ReturnPosition;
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
            _sector3Link = Place("s4_sector3_link", new Vector3(0f, -48f, -8f), 0f);
            var run = RunState.Instance;
            bool skipLink = run == null || !run.Sector4Enabled || run.ChosenId == "G9";
            if (_sector3Link != null)
                _sector3Link.SetActive(!skipLink);

            Place("s4_arrival_deck", new Vector3(0f, -48f, 0f), 0f);
            Place("s4_lane_4x12", new Vector3(0f, -48f, 8f), 0f);
            Place("s4_squad_deck_s1", new Vector3(0f, -48f, 20f), 0f);
            PlaceLock(0, 20f, -48f);
            PlaceLock(1, 40f, -48f);
            PlaceSquadSideWalls("S4_S1", 20f, 40f, 20f, -48f, 1);
            Place("s4_lane_4x12", new Vector3(0f, -48f, 40f), 0f);
            Place("s4_gap_takeoff_4x4", new Vector3(0f, -48f, 48f), 0f);
            Place("s4_gap_landing_4x8", new Vector3(0f, -50f, 60f), 0f);
            var cache = Place("s4_cache_o1", new Vector3(13f, -47f, 46f), 0f);
            var cacheCollider = cache.GetComponent<Collider>();
            if (cacheCollider == null)
                cacheCollider = cache.AddComponent<BoxCollider>();
            cacheCollider.isTrigger = true;
            var cachePickup = cache.GetComponent<ScrapPickup>();
            if (cachePickup == null)
                cachePickup = cache.AddComponent<ScrapPickup>();
            cachePickup.cacheId = "s4_o1";
            cachePickup.amount = 30;
            cachePickup.collectRadius = 1.2f;
            Place("s4_squad_deck_s2_s3", new Vector3(0f, -50f, 68f), 0f);
            PlaceLock(2, 68f, -50f);
            PlaceLock(3, 90f, -50f);
            PlaceSquadSideWalls("S4_S2", 68f, 90f, 22f, -50f, 3);
            Place("s4_lane_4x12", new Vector3(0f, -50f, 90f), 0f);
            Place("s4_squad_deck_s2_s3", new Vector3(0f, -50f, 102f), 0f);
            PlaceLock(4, 102f, -50f);
            PlaceLock(5, 124f, -50f);
            PlaceSquadSideWalls("S4_S3", 102f, 124f, 22f, -50f, 5);
            Place("s4_lane_4x12", new Vector3(0f, -50f, 124f), 0f);
            Place("s4_printer_k1", new Vector3(0f, -50f, 136f), 0f);
            Place("s4_vestibule_k2", new Vector3(0f, -50f, 152f), 0f);
            Place("s4_boss_gate_6x6", new Vector3(0f, -50f, 162f), 0f);
            Place("s4_arena_connector_6x2", new Vector3(0f, -50f, 162f), 0f);
            Place("s4_arena_floor_half_36m", new Vector3(0f, -50f, 182f), 0f);
            Place("s4_arena_floor_half_36m", new Vector3(0f, -50f, 182f), 180f);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f;
                if (angle == 0f || angle == 180f)
                    continue;
                float rad = angle * Mathf.Deg2Rad;
                Place("s4_arena_perimeter_30deg", new Vector3(Mathf.Sin(rad) * 18f, -50f, 182f + Mathf.Cos(rad) * 18f), angle);
            }
            Place("s4_arena_connector_6x2", new Vector3(0f, -50f, 200f), 0f);
            _exitWall = Place("s4_exit_gate_6x6", new Vector3(0f, -50f, 200f), 0f);
            Place("s4_printer_k1", new Vector3(0f, -50f, 202f), 0f);
            Place("s4_drop_shaft_lip_8x2", new Vector3(0f, -50f, 218f), 0f);
            PrinterStation.Create("sector4_postboss", new Vector3(-4f, -50f, 210f), new Vector3(-1f, -49.1f, 210f), 4);
            PlaceCheckpoint("S4_CP3", new Vector3(0f, -49f, 210f), new Vector3(0f, -49.1f, 210f));
            BuildDropShaft();
            _exitBarrier = GreyboxPlay.Box("S4_ExitBarrier", new Vector3(0f, -46f, 200f), new Vector3(6f, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            PrinterStation.Create("sector4_preboss", new Vector3(-4f, -50f, 144f), new Vector3(-1f, -49.1f, 144f), 3);
            PlaceCheckpoint("S4_CP2", new Vector3(0f, -49f, 158f), new Vector3(0f, -49.1f, 158f));
            SpawnMiyako();
            PlaceLanternPosts();
            PlaceWardLantern(new Vector3(14f, -50f, 182f));
            PlaceWardLantern(new Vector3(-14f, -50f, 182f));

            PlaceCheckpoint("S4_CP0", new Vector3(0f, -47f, 4f), new Vector3(0f, -47.1f, 4f));
            PlaceCheckpoint("S4_C1", new Vector3(0f, -47f, 46f), new Vector3(0f, -47.1f, 46f));
            PlaceCheckpoint("S4_C2", new Vector3(0f, -49f, 96f), new Vector3(0f, -49.1f, 96f));
            PlaceCheckpoint("S4_CP1", new Vector3(0f, -49f, 144f), new Vector3(0f, -49.1f, 144f));
        }

        void PlaceLock(int index, float z, float y)
        {
            Place("s4_lock_gate_frame_4x6", new Vector3(0f, y, z), 0f);
            var barrier = Place("s4_lock_barrier_4x5", new Vector3(0f, y, z), 0f);
            float width = z < 50f ? 20f : 22f;
            var span = GreyboxPlay.Box("S4_LockSpan_" + index, new Vector3(0f, y + 3f, z), new Vector3(width, 6f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            span.transform.SetParent(barrier.transform, true);
            var renderer = span.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
            _lockBarriers[index] = barrier;
        }

        void PlaceSquadSideWalls(string id, float entryZ, float exitZ, float width, float floorY, int exitLock)
        {
            float length = exitZ - entryZ + 0.8f;
            float z = (entryZ + exitZ) * 0.5f;
            float half = width * 0.5f + 0.2f;
            var parent = FindLock(exitLock);
            for (int side = -1; side <= 1; side += 2)
            {
                var wall = GreyboxPlay.Box(id + "_SideWall", new Vector3(side * half, floorY + 3f, z), new Vector3(0.4f, 6f, length), new Color(0.28f, 0.34f, 0.32f));
                if (parent != null)
                    wall.transform.SetParent(parent.transform, true);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }

        GameObject Place(string piece, Vector3 position, float yaw)
        {
            GameObject prefab = _kit != null ? _kit.Find(piece) : null;
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
                go.name = piece;
                PrepareColliders(go);
            }
            else
            {
                go = GreyboxPlay.Box(piece, position + Vector3.down * 0.25f, new Vector3(4f, 0.5f, 8f), new Color(0.28f, 0.34f, 0.32f));
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            return go;
        }

        static void PrepareColliders(GameObject root)
        {
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
                var meshCollider = filter.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
        }

        void PlaceWardLantern(Vector3 position)
        {
            var lantern = Place("s4_ward_lantern", position, 0f);
            foreach (var filter in lantern.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var collider = filter.GetComponent<Collider>();
                if (collider != null)
                    collider.isTrigger = true;
            }
            var cleanse = lantern.AddComponent<WardLanternCleanse>();
            var reach = lantern.GetComponent<SphereCollider>();
            if (reach == null)
                reach = lantern.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 2f;
            cleanse.Bind(reach);
        }

        void Update()
        {
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            var run = RunState.Instance;
            if (player == null || run == null || !run.InRun || PauseMenu.IsPaused)
                return;
            if (player.transform.position.z >= 8f && player.transform.position.z < 20f)
                _comm = ChosenLine(run, "She's only helping them. That's what she says.");
            else if (player.transform.position.z >= 200f && run.SeenGearTear("G9"))
                _comm = "That's the last one before us. You'll find us at the bottom.";
            else if (player.transform.position.z < 8f)
                _comm = ChosenLine(run, "Don't let her touch you. Please.");
            if (player.transform.position.z >= 158f)
                run.SetCheckpoint("S4_CP2", GameFlow.Sector4Scene, new Vector3(0f, -49.1f, 158f));
            var boss = FindAnyObjectByType<Game.Bosses.MiyakoBossController>();
            DimLanterns(boss);
            bool defeated = run.MiyakoDefeated || (boss != null && !boss.IsAlive);
            bool open = defeated && run.SeenGearTear("G9") && !GearTearSequence.IsPlaying;
            if (_exitBarrier != null)
                _exitBarrier.SetActive(!open);
            if (_exitWall != null)
                _exitWall.SetActive(!open);
            if (open && player.transform.position.z >= 210f)
                run.SetCheckpoint("S4_CP3", GameFlow.Sector4Scene, new Vector3(0f, -49.1f, 210f));
            if (open && !_dropping && player.transform.position.z >= 218.5f)
            {
                _dropping = true;
                player.BeginDropShaft();
                var controller = player.GetComponent<CharacterController>();
                if (controller != null)
                    controller.enabled = false;
                player.transform.position = new Vector3(0f, -49.1f, 222f);
                if (controller != null)
                    controller.enabled = true;
            }
            if (_dropping && player.transform.position.z < 218f)
                _dropping = false;
        }

        void PlaceLanternPosts()
        {
            float[] angles = { 45f, 135f, 225f, 315f };
            for (int i = 0; i < angles.Length; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                var post = Place("s4_lantern_post", new Vector3(Mathf.Sin(rad) * 20.6f, -50f, 182f + Mathf.Cos(rad) * 20.6f), angles[i]);
                post.name = "S4_LanternPost_" + (i + 1);
                foreach (var collider in post.GetComponentsInChildren<Collider>())
                    collider.enabled = false;
                _lanternPosts[i] = post;
                _lanternRenderers[i] = post.GetComponentInChildren<Renderer>();
            }
        }

        void DimLanterns(Game.Bosses.MiyakoBossController boss)
        {
            int dimmed = 0;
            if (boss != null)
                dimmed = boss.IsAlive ? Mathf.Clamp(boss.Segment - 1, 0, 3) : 3;
            if (dimmed == _lanternDimmed)
                return;
            _lanternDimmed = dimmed;
            if (_lanternBlock == null)
                _lanternBlock = new MaterialPropertyBlock();
            for (int i = 0; i < _lanternRenderers.Length; i++)
            {
                var renderer = _lanternRenderers[i];
                if (renderer == null)
                    continue;
                Color color = i < dimmed ? new Color(0.18f, 0.22f, 0.20f) : new Color(0.45f, 0.62f, 0.52f);
                renderer.GetPropertyBlock(_lanternBlock);
                _lanternBlock.SetColor("_BaseColor", color);
                _lanternBlock.SetColor("_Color", color);
                renderer.SetPropertyBlock(_lanternBlock);
            }
        }

        static string ChosenLine(RunState run, string line)
        {
            string name = run != null && !string.IsNullOrEmpty(run.ChosenName) ? run.ChosenName : "Chosen";
            return name + ": " + line;
        }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(_comm))
                return;
            GUI.Label(new Rect(40, Screen.height - 80, Screen.width - 80, 28), _comm);
        }

        void BuildDropShaft()
        {
            var tube = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tube.name = "S4_DropShaft";
            tube.transform.position = new Vector3(0f, -66f, 222f);
            tube.transform.localScale = new Vector3(8f, 16f, 8f);
            GreyboxPlay.Tint(tube, new Color(0.22f, 0.26f, 0.24f));
            var tubeCollider = tube.GetComponent<Collider>();
            if (tubeCollider != null)
                tubeCollider.enabled = false;
            Place("s4_drop_shaft_8x8", new Vector3(0f, -50f, 222f), 0f);
            Place("s4_drop_shaft_8x8", new Vector3(0f, -62f, 222f), 0f);
            var landing = GreyboxPlay.Box("S4_ShaftLanding", new Vector3(0f, -80.25f, 222f), new Vector3(8f, 0.5f, 8f), new Color(0.24f, 0.28f, 0.26f));
            landing.name = "S4_ShaftLanding";
            var bottom = new GameObject("S4_ShaftBottom");
            bottom.transform.position = new Vector3(0f, -78.6f, 222f);
            var trigger = bottom.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(7f, 3f, 7f);
            bottom.AddComponent<Sector4ShaftBottom>();
        }

        void SpawnMiyako()
        {
            var girl = Resources.Load<GirlData>("Girls/Miyako");
            var sector = Resources.Load<SectorData>("Boss/Sector4");
            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = "Miyako_Slot4";
            boss.transform.position = new Vector3(0f, -49.1f, 182f);
            GreyboxPlay.Tint(boss, girl != null ? girl.palettePrimary : new Color(0.72f, 0.86f, 0.78f));
            var staff = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            staff.name = "SignatureGear";
            staff.transform.SetParent(boss.transform, false);
            staff.transform.localPosition = new Vector3(0.45f, 0.1f, 0.2f);
            staff.transform.localScale = new Vector3(0.12f, 0.9f, 0.12f);
            GreyboxPlay.Tint(staff, new Color(0.55f, 0.62f, 0.58f));
            var staffCollider = staff.GetComponent<Collider>();
            if (staffCollider != null)
                staffCollider.enabled = false;
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            var controller = boss.AddComponent<Game.Bosses.MiyakoBossController>();
            controller.Configure(sector, girl, player != null ? player.transform : null, new Vector3(0f, -49.1f, 182f));
            var run = RunState.Instance;
            if (run != null && run.MiyakoDefeated)
                controller.RestoreDefeat();
            Game.Bosses.MiyakoVisual.TryAttach(boss);
        }

        void PlaceSquads(Transform player)
        {
            var run = RunState.Ensure();
            PlaceSquad("S4_S1", player, new Vector3(0f, -47f, 22f), SquadTrigger.BuildS4MvpS1("S4_S1", new Vector3(0f, -47.1f, 30f)), run.SquadCleared("S4_S1"), 0, 20f, 20f, 40f, -48f);
            PlaceSquad("S4_S2", player, new Vector3(0f, -49f, 70f), SquadTrigger.BuildS4MvpS2("S4_S2", new Vector3(0f, -49.1f, 79f)), run.SquadCleared("S4_S2"), 5, 22f, 68f, 90f, -50f);
            PlaceSquad("S4_S3", player, new Vector3(0f, -49f, 104f), SquadTrigger.BuildS4MvpS3("S4_S3", new Vector3(0f, -49.1f, 113f)), run.SquadCleared("S4_S3"), 6, 22f, 102f, 124f, -50f);
        }

        GameObject FindLock(int index)
        {
            return index >= 0 && index < _lockBarriers.Length ? _lockBarriers[index] : null;
        }

        void PlaceSquad(string id, Transform player, Vector3 trigger, Game.Enemies.SquadWave[] waves, bool cleared, int bonus, float width, float entryZ, float exitZ, float floorY)
        {
            int entryIndex = id == "S4_S1" ? 0 : id == "S4_S2" ? 2 : 4;
            if (cleared)
            {
                var clearedEntry = FindLock(entryIndex);
                var clearedExit = FindLock(entryIndex + 1);
                if (clearedEntry != null)
                    clearedEntry.SetActive(false);
                if (clearedExit != null)
                    clearedExit.SetActive(false);
                return;
            }
            var go = new GameObject("SquadTrigger_" + id);
            var squad = go.AddComponent<Game.Enemies.SquadTrigger>();
            squad.Configure(id, 1, player, trigger, new Vector3(width, 6f, 3f), waves);
            squad.ClearBonusXp = bonus;
            var entry = FindLock(entryIndex) ?? GreyboxPlay.Box(id + "_EntryBarrier", new Vector3(0f, floorY + 4f, entryZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            var exit = FindLock(entryIndex + 1) ?? GreyboxPlay.Box(id + "_ExitBarrier", new Vector3(0f, floorY + 4f, exitZ), new Vector3(width, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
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

    public class WardLanternCleanse : MonoBehaviour
    {
        float _readyAt;
        static PlayerVitals _vitals;
        Renderer[] _cores;
        MaterialPropertyBlock _block;
        bool _lit;

        public void Bind(SphereCollider reach)
        {
            if (reach == null)
                return;
            reach.isTrigger = true;
            reach.radius = Mathf.Max(2f, reach.radius);
        }

        void Awake()
        {
            _cores = GetComponentsInChildren<Renderer>();
            _block = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (_vitals == null)
                _vitals = FindAnyObjectByType<PlayerVitals>();
            bool lit = _vitals != null && _vitals.CurseStacks > 0 && Time.time >= _readyAt;
            TryCleanse(_vitals);
            if (_cores == null || lit == _lit)
                return;
            _lit = lit;
            foreach (var renderer in _cores)
            {
                if (renderer == null || renderer.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;
                renderer.GetPropertyBlock(_block);
                _block.SetColor("_EmissionColor", lit ? new Color(0.714f, 1f, 0.231f) * 2f : Color.black);
                renderer.SetPropertyBlock(_block);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            TryCleanse(other.GetComponentInParent<PlayerVitals>());
        }

        void TryCleanse(PlayerVitals vitals)
        {
            if (vitals == null || vitals.CurseStacks <= 0 || Time.time < _readyAt)
                return;
            var motor = vitals.GetComponent<ThirdPersonPlayerController>();
            if (motor == null || !motor.IsDashing)
                return;
            Vector3 delta = vitals.transform.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude > 2f)
                return;
            vitals.StripCurseStack();
            _readyAt = Time.time + 8f;
        }
    }

    public class Sector4ShaftBottom : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<ThirdPersonPlayerController>() == null)
                return;
            GameFlow.Load(GameFlow.FinalScene);
        }
    }
}
