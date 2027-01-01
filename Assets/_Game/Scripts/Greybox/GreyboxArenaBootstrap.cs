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

        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            EnsureTuning();
            EnsureLighting();
            EnsureArenaGeometry();
            var player = EnsurePlayer();
            EnsureDummy(player.transform);
            EnsureDuelist(player.transform);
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
            if (FindAnyObjectByType<Light>() != null)
                return;
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        void EnsureArenaGeometry()
        {
            if (GameObject.Find("ArenaFloor") == null)
                CreateBox("ArenaFloor", new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f), floorMaterial, true);

            if (GameObject.Find("WallRunWall") == null)
                CreateBox("WallRunWall", new Vector3(8f, 3f, 0f), new Vector3(0.6f, 6f, 12f), wallMaterial, true);

            if (GameObject.Find("Platform_A") == null)
                CreateBox("Platform_A", new Vector3(-6f, 1.25f, 6f), new Vector3(4f, 0.5f, 4f), platformMaterial, true);
            if (GameObject.Find("Platform_B") == null)
                CreateBox("Platform_B", new Vector3(-6f, 2.75f, 11f), new Vector3(3.5f, 0.5f, 3.5f), platformMaterial, true);
            if (GameObject.Find("Platform_C") == null)
                CreateBox("Platform_C", new Vector3(0f, 1.5f, -8f), new Vector3(5f, 0.5f, 3f), platformMaterial, true);
        }

        GameObject EnsurePlayer()
        {
            var existing = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (existing != null)
            {
                WirePlayer(existing.gameObject);
                return existing.gameObject;
            }

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, -4f);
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
            return player;
        }

        void WirePlayer(GameObject player)
        {
            player.GetComponent<PlayerVitals>()?.Configure(combatTuning);
            player.GetComponent<KatanaCombatController>()?.Configure(combatTuning);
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
            var existing = FindAnyObjectByType<Game.Bosses.DuelistBossController>();
            if (existing != null)
            {
                existing.Configure(
                    LoadBossArchetype(),
                    LoadSector1(),
                    LoadLian(),
                    combatTuning,
                    player,
                    existing.GetComponentInChildren<Renderer>());
                return;
            }

            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = "Lian_Duelist";
            boss.transform.position = new Vector3(0f, 0.9f, 6f);
            boss.layer = 7;
            ApplyMaterial(boss, dummyMaterial);
            var controller = boss.AddComponent<Game.Bosses.DuelistBossController>();
            controller.Configure(
                LoadBossArchetype(),
                LoadSector1(),
                LoadLian(),
                combatTuning,
                player,
                boss.GetComponent<Renderer>());
        }

        void EnsureSquads(Transform player)
        {
            if (FindAnyObjectByType<SquadTrigger>() != null)
                return;

            PlaceSquad("SquadTrigger_S1", 1, player, new Vector3(-12f, 1f, -14f), SquadTrigger.BuildS1(new Vector3(-12f, 0f, -16f)));
            PlaceSquad("SquadTrigger_S2", 2, player, new Vector3(0f, 1f, -14f), SquadTrigger.BuildS2(new Vector3(0f, 0f, -16f)));
            PlaceSquad("SquadTrigger_S3", 3, player, new Vector3(12f, 1f, -14f), SquadTrigger.BuildS3(new Vector3(12f, 0f, -16f)));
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
            player.GetComponent<ThirdPersonPlayerController>()
                ?.Configure(movementTuning, rig.Pivot);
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
