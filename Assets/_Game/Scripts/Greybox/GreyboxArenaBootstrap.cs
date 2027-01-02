using Game.Data;
using Game.Enemies;
using Game.Input;
using Game.Player;
using Game.UI;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Builds the greybox arena at play start if the scene is missing pieces,
    /// and wires ScriptableObject tuning onto the prototype actors.
    /// </summary>
    public class GreyboxArenaBootstrap : MonoBehaviour
    {
        [SerializeField] MovementTuning movementTuning;
        [SerializeField] CombatTuning combatTuning;
        [SerializeField] Material floorMaterial = null;
        [SerializeField] Material wallMaterial = null;
        [SerializeField] Material playerMaterial = null;
        [SerializeField] Material dummyMaterial = null;
        [SerializeField] Material platformMaterial = null;
        [SerializeField] bool movementTestMode = false;

        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            EnsureTuning();
            EnsureLighting();
            EnsureArenaGeometry();
            var player = EnsurePlayer();
            var started = Game.Flow.RunState.Instance;
            if (started != null && started.InRun)
            {
                started.UseCheckpointForScene(Game.Flow.GameFlow.BossScene);
                if (started.CheckpointId != "Arena")
                    started.SetCheckpoint("Arena", Game.Flow.GameFlow.BossScene, new Vector3(0f, 0.9f, -6f));
                player.transform.position = started.CheckpointPosition;
                player.GetComponent<Game.Player.ThirdPersonPlayerController>()?.SetCheckpoint(started.CheckpointPosition);
            }
            if (movementTestMode)
                PlaceTestDummy(player.transform);
            else
                DisableTestDummy();
            EnsureDuelist(player.transform);
            var run = Game.Flow.RunState.Instance;
            if (run == null || !run.InRun)
                EnsureSquads(player.transform);
            EnsureHud(player);
            EnsureCamera(player);
        }

        void EnsureTuning()
        {
            if (movementTuning == null)
                movementTuning = ScriptableObject.CreateInstance<MovementTuning>();
            if (combatTuning == null)
                combatTuning = ScriptableObject.CreateInstance<CombatTuning>();
        }

        void EnsureLighting()
        {
            if (FindAnyObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.4f;
                light.shadows = LightShadows.Soft;
                lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
            Game.Flow.GraphicsLook.Apply();
        }

        void EnsureArenaGeometry()
        {
            var floor = GameObject.Find("ArenaFloor");
            if (floor != null)
                floor.SetActive(false);

            if (GameObject.Find("BossPlatform") == null)
            {
                var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                platform.name = "BossPlatform";
                platform.transform.position = new Vector3(0f, -0.5f, 0f);
                platform.transform.localScale = new Vector3(24f, 0.5f, 24f);
                // The cylinder primitive ships with a CapsuleCollider. At 24 m scale
                // that capsule becomes a sphere the player spawns inside.
                var capsule = platform.GetComponent<CapsuleCollider>();
                if (capsule != null)
                    Destroy(capsule);
                var meshCollider = platform.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = platform.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = platform.GetComponent<MeshFilter>().sharedMesh;
                meshCollider.convex = false;
                ApplyMaterial(platform, floorMaterial);
            }

            if (movementTestMode)
            {
                SetNamedActive("WallRunWall", true);
                SetNamedActive("Platform_A", true);
                SetNamedActive("Platform_C", true);
                PlacePlatformB();
            }
            else
            {
                SetNamedActive("WallRunWall", false);
                SetNamedActive("Platform_A", false);
                SetNamedActive("Platform_B", false);
                SetNamedActive("Platform_C", false);
            }
            EnsureArenaWalls();
        }

        void EnsureArenaWalls()
        {
            if (GameObject.Find("BossArenaWall_N") != null)
                return;

            const float radius = 12f;
            const int segments = 16;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = i == 0 ? "BossArenaWall_N" : "BossArenaWall_" + i;
                wall.transform.position = new Vector3(Mathf.Sin(angle) * radius, 2f, Mathf.Cos(angle) * radius);
                wall.transform.rotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                wall.transform.localScale = new Vector3(5.2f, 4f, 0.4f);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }

        static void DisableNamed(string name)
        {
            SetNamedActive(name, false);
        }

        static void SetNamedActive(string name, bool active)
        {
            foreach (var candidate in FindObjectsByType<Transform>(FindObjectsInactive.Include))
            {
                if (candidate.name == name)
                {
                    candidate.gameObject.SetActive(active);
                    return;
                }
            }
        }

        static void DisableTestDummy()
        {
            foreach (var dummy in FindObjectsByType<TestDummyEnemy>(FindObjectsInactive.Include))
                dummy.gameObject.SetActive(false);
        }

        void PlaceTestDummy(Transform player)
        {
            // Lian spawns at z = 2. Keep the dummy off that point and off the player checkpoint.
            var spot = new Vector3(-7f, 1f, -8f);
            TestDummyEnemy dummy = null;
            foreach (var found in FindObjectsByType<TestDummyEnemy>(FindObjectsInactive.Include))
            {
                dummy = found;
                break;
            }

            if (dummy == null)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.name = "TestDummy";
                go.layer = 7;
                ApplyMaterial(go, dummyMaterial);
                dummy = go.AddComponent<TestDummyEnemy>();
            }

            dummy.gameObject.SetActive(true);
            dummy.transform.position = spot;
            dummy.Configure(combatTuning, player, dummy.GetComponentInChildren<Renderer>());
        }

        static void PlacePlatformB()
        {
            GameObject platform = null;
            foreach (var candidate in FindObjectsByType<Transform>(FindObjectsInactive.Include))
            {
                if (candidate.name == "Platform_B")
                {
                    platform = candidate.gameObject;
                    break;
                }
            }
            if (platform == null)
                return;
            platform.SetActive(true);
            // Pull the platform fully inside the 12 m arena radius.
            platform.transform.position = new Vector3(-4f, 2.75f, 5f);
        }

        GameObject EnsurePlayer()
        {
            var existing = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (existing != null)
            {
                WirePlayer(existing.gameObject);
                Game.Player.HeroLook.Attach(existing.gameObject);
                return existing.gameObject;
            }

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0.9f, -6f);
            Destroy(player.GetComponent<CapsuleCollider>());
            ApplyMaterial(player, playerMaterial);

            var controller = player.AddComponent<CharacterController>();
            controller.height = movementTuning != null ? movementTuning.capsuleHeight : 1.8f;
            controller.radius = movementTuning != null ? movementTuning.capsuleRadius : 0.35f;
            controller.stepOffset = movementTuning != null ? movementTuning.stepOffset : 0.35f;
            controller.center = Vector3.zero;

            player.AddComponent<GameInputReader>();
            player.AddComponent<PlayerVitals>();
            player.AddComponent<ThirdPersonPlayerController>();
            player.AddComponent<KatanaCombatController>();
            WirePlayer(player);
            Game.Player.HeroLook.Attach(player);
            return player;
        }

        void WirePlayer(GameObject player)
        {
            var combat = combatTuning != null ? Instantiate(combatTuning) : ScriptableObject.CreateInstance<CombatTuning>();
            var movement = movementTuning != null ? Instantiate(movementTuning) : ScriptableObject.CreateInstance<MovementTuning>();
            Game.Flow.UpgradeApplier.Apply(player, combat, movement);
        }

        void EnsureDummy(Transform player)
        {
            var existing = FindAnyObjectByType<TestDummyEnemy>();
            if (existing != null)
            {
                existing.Configure(combatTuning, player, existing.GetComponentInChildren<Renderer>());
                return;
            }

            var dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "TestDummy";
            dummy.transform.position = new Vector3(0f, 1f, 2f);
            ApplyMaterial(dummy, dummyMaterial);
            var enemy = dummy.AddComponent<TestDummyEnemy>();
            enemy.Configure(combatTuning, player, dummy.GetComponent<Renderer>());
        }

        void EnsureDuelist(Transform player)
        {
            var run = Game.Flow.RunState.Instance;
            string slot1 = ResolveSlot1(run);
            var existing = FindAnyObjectByType<Game.Bosses.DuelistBossController>();
            if (existing != null && slot1 != "G5")
            {
                existing.Configure(
                    LoadBossArchetype(),
                    LoadSector1(),
                    LoadSlot1Girl(slot1),
                    combatTuning,
                    player,
                    existing.GetComponentInChildren<Renderer>());
                return;
            }

            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.transform.position = new Vector3(0f, 0.9f, 0f);
            boss.layer = 7;
            ApplyMaterial(boss, dummyMaterial);
            if (slot1 == "G5")
            {
                var kaede = Resources.Load<GirlData>("Girls/Kaede");
                boss.name = "Kaede_Duelist";
                if (kaede != null)
                    ApplyMaterial(boss, dummyMaterial);
                var kaedeController = boss.AddComponent<Game.Bosses.KaedeBossController>();
                kaedeController.Configure(kaede, player);
                if (run != null && run.Sector1BossDefeated)
                    kaedeController.RestoreDefeat();
                if (boss.GetComponent<Renderer>() != null && kaede != null)
                    boss.GetComponent<Renderer>().material.color = kaede.palettePrimary;
                return;
            }

            var girl = LoadSlot1Girl(slot1);
            boss.name = (girl != null ? girl.displayName : "Lian") + "_Duelist";
            if (girl != null)
                boss.GetComponent<Renderer>().material.color = girl.palettePrimary;
            var controller = boss.AddComponent<Game.Bosses.DuelistBossController>();
            controller.Configure(
                LoadBossArchetype(),
                LoadSector1(),
                girl,
                combatTuning,
                player,
                boss.GetComponent<Renderer>());
            if (girl == null || girl.id == "G1")
                Game.Bosses.LianVisual.TryAttach(boss);
            if (run != null && run.Sector1BossDefeated)
                controller.RestoreDefeat();
        }

        static string ResolveSlot1(Game.Flow.RunState run)
        {
            string slot1 = Game.Flow.BossSlotResolver.Resolve("sector1", run != null ? run.ChosenId : null);
            if (run != null && run.Lineup != null)
            {
                for (int i = 0; i < run.Lineup.sectorIds.Count; i++)
                {
                    if (run.Lineup.sectorIds[i] == "sector1")
                        slot1 = run.Lineup.bossIds[i];
                }
            }
            return slot1;
        }

        static GirlData LoadSlot1Girl(string slot1)
        {
            if (slot1 == "G8")
            {
                var mireille = Resources.Load<GirlData>("Girls/Mireille");
                if (mireille != null)
                    return mireille;
            }
            return LoadLian();
        }

        void EnsureSquads(Transform player)
        {
            if (FindAnyObjectByType<SquadTrigger>() != null)
                return;

            // Keep the 24 m boss platform clear. Squad pads sit south of the boss gate.
            PlaceSquadPad("SquadPad_S1", new Vector3(-22f, -0.5f, -32f));
            PlaceSquadPad("SquadPad_S2", new Vector3(0f, -0.5f, -32f));
            PlaceSquadPad("SquadPad_S3", new Vector3(22f, -0.5f, -32f));
            PlaceSquad("SquadTrigger_S1", 1, player, new Vector3(-22f, 1f, -40f), SquadTrigger.BuildS1(new Vector3(-22f, 0f, -42f)));
            PlaceSquad("SquadTrigger_S2", 2, player, new Vector3(0f, 1f, -40f), SquadTrigger.BuildS2(new Vector3(0f, 0f, -42f)));
            PlaceSquad("SquadTrigger_S3", 3, player, new Vector3(22f, 1f, -40f), SquadTrigger.BuildS3(new Vector3(22f, 0f, -42f)));
        }

        void PlaceSquadPad(string name, Vector3 position)
        {
            if (GameObject.Find(name) != null)
                return;
            var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = name;
            pad.transform.position = position;
            pad.transform.localScale = new Vector3(20f, 1f, 22f);
            ApplyMaterial(pad, floorMaterial);
        }

        static void PlaceSquad(string name, int fight, Transform player, Vector3 triggerCenter, SquadWave[] waves)
        {
            var go = new GameObject(name);
            var trigger = go.AddComponent<SquadTrigger>();
            trigger.Configure(name.Replace("SquadTrigger_", ""), fight, player, triggerCenter, new Vector3(10f, 3f, 2f), waves);
        }

        static BossArchetypeData LoadBossArchetype()
        {
            var asset = Resources.Load<BossArchetypeData>("Boss/DuelistArchetype");
            return asset != null ? asset : Game.Bosses.DuelistContentFactory.CreateDuelistArchetype();
        }

        static SectorData LoadSector1()
        {
            var asset = Resources.Load<SectorData>("Boss/Sector1");
            return asset != null ? asset : Game.Bosses.DuelistContentFactory.CreateSector1();
        }

        static GirlData LoadLian()
        {
            var asset = Resources.Load<GirlData>("Boss/Lian");
            return asset != null ? asset : Game.Bosses.DuelistContentFactory.CreateLian();
        }

        void EnsureHud(GameObject player)
        {
            var hud = FindAnyObjectByType<CombatHud>();
            if (hud == null)
            {
                var hudGo = new GameObject("CombatHud");
                hud = hudGo.AddComponent<CombatHud>();
            }
            hud.Configure(
                player.GetComponent<PlayerVitals>(),
                player.GetComponent<KatanaCombatController>(),
                player.GetComponent<ThirdPersonPlayerController>());
        }

        void EnsureCamera(GameObject player)
        {
            var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (rig == null)
            {
                var rigGo = new GameObject("CameraRig");
                rig = rigGo.AddComponent<ThirdPersonCameraRig>();
            }
            rig.Configure(player.transform, player.GetComponent<GameInputReader>());
            var movement = movementTuning != null ? Instantiate(movementTuning) : ScriptableObject.CreateInstance<MovementTuning>();
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.InRun)
                movement.airDashCharges = 1;
            player.GetComponent<ThirdPersonPlayerController>()
                ?.Configure(movement, rig.Pivot);
        }

        static GameObject CreateBox(string name, Vector3 position, Vector3 scale, Material material, bool wallRunSurface)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = scale;
            ApplyMaterial(box, material);
            if (wallRunSurface)
                box.layer = 0;
            return box;
        }

        static void ApplyMaterial(GameObject go, Material material)
        {
            if (material == null)
                return;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;
        }
    }
}
