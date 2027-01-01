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
        GameObject _exitBarrier;
        GameObject _exitWall;
        bool _dropping;
        readonly GameObject[] _lanternPosts = new GameObject[4];
        string _comm = "";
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
            Deck("S4_Vestibule", 152f, 164f, 6f, -50f, lane);
            GreyboxPlay.CylinderFloor("S4_Arena", 36f, new Color(0.26f, 0.32f, 0.30f));
            var arena = GameObject.Find("S4_Arena");
            if (arena != null)
                arena.transform.position = new Vector3(0f, -50.25f, 182f);
            GreyboxPlay.RingWalls("S4_Wall_", 18f, 6f);
            foreach (var wall in GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (wall != null && wall.name.StartsWith("S4_Wall_"))
                    wall.position += new Vector3(0f, -50f, 182f);
            }
            var entrance = GameObject.Find("S4_Wall_12");
            if (entrance != null)
                entrance.SetActive(false);
            _exitWall = GameObject.Find("S4_Wall_0");
            if (_exitWall != null)
                _exitWall.SetActive(false);
            Deck("S4_ExitLane", 200f, 202f, 6f, -50f, lane);
            Deck("S4_PostBossPrinter", 202f, 218f, 14f, -50f, deck);
            Deck("S4_ShaftLip", 218f, 220f, 8f, -50f, lane);
            PrinterStation.Create("sector4_postboss", new Vector3(-4f, -50f, 210f), new Vector3(-1f, -49.1f, 210f), 4);
            PlaceCheckpoint("S4_CP3", new Vector3(0f, -49f, 210f), new Vector3(0f, -49.1f, 210f));
            BuildDropShaft();
            _exitBarrier = GreyboxPlay.Box("S4_ExitBarrier", new Vector3(0f, -46f, 200f), new Vector3(6f, 8f, 0.4f), new Color(0.49f, 0.50f, 0.53f));
            PrinterStation.Create("sector4_preboss", new Vector3(-4f, -50f, 144f), new Vector3(-1f, -49.1f, 144f), 3);
            PlaceCheckpoint("S4_CP2", new Vector3(0f, -49f, 158f), new Vector3(0f, -49.1f, 158f));
            SpawnMiyako();
            PlaceLanternPosts();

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
            if (!_dropping && player.transform.position.z < 218f)
                _dropping = false;
        }

        void PlaceLanternPosts()
        {
            Vector3[] spots =
            {
                new Vector3(16f, -48.5f, 170f),
                new Vector3(-16f, -48.5f, 170f),
                new Vector3(16f, -48.5f, 194f),
                new Vector3(-16f, -48.5f, 194f)
            };
            for (int i = 0; i < spots.Length; i++)
            {
                var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = "S4_LanternPost_" + (i + 1);
                post.transform.position = spots[i];
                post.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
                GreyboxPlay.Tint(post, new Color(0.45f, 0.62f, 0.52f));
                var collider = post.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
                _lanternPosts[i] = post;
            }
        }

        void DimLanterns(Game.Bosses.MiyakoBossController boss)
        {
            int dimmed = 0;
            if (boss != null)
                dimmed = boss.IsAlive ? Mathf.Clamp(boss.Segment - 1, 0, 3) : 3;
            for (int i = 0; i < _lanternPosts.Length; i++)
            {
                if (_lanternPosts[i] == null)
                    continue;
                var renderer = _lanternPosts[i].GetComponent<Renderer>();
                if (renderer != null)
                    renderer.material.color = i < dimmed ? new Color(0.18f, 0.22f, 0.20f) : new Color(0.45f, 0.62f, 0.52f);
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
            var landing = GreyboxPlay.Box("S4_ShaftLanding", new Vector3(0f, -82.25f, 222f), new Vector3(8f, 0.5f, 8f), new Color(0.24f, 0.28f, 0.26f));
            landing.name = "S4_ShaftLanding";
            var bottom = new GameObject("S4_ShaftBottom");
            bottom.transform.position = new Vector3(0f, -80.6f, 222f);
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
