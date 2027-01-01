using Game.Bosses;
using Game.Data;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// 48 m Titan arena. Energy rings stay on the approach, never in this fight.
    /// </summary>
    public class Sector3ArenaBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            BuildArenaKit();
            var cr8 = GameObject.Find("s3_cr8_titan_core_housing");
            if (cr8 == null)
                cr8 = GreyboxPlay.Box("CR8_TitanCoreHousing", new Vector3(0f, 2f, 26f), new Vector3(4f, 4f, 4f), new Color(0.95f, 0.90f, 0.85f));

            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 0.9f, -18f);
            if (run.InRun && !Game.Flow.HomeBaseTravel.IsReturning)
            {
                run.SetCheckpoint("S3_ARENA", GameFlow.Sector3ArenaScene, spawn);
            }
            else if (Game.Flow.HomeBaseTravel.IsReturning)
                spawn = run.ReturnPosition;
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            EnsureConductor(player.transform, cr8.transform);
            if (run.ConductorDefeated || run.SectorDefeated("sector3"))
                FindAnyObjectByType<ConductorBossController>()?.RestoreDefeat();
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            if (FindAnyObjectByType<Game.Player.TitanCameraFraming>() == null)
                new GameObject("TitanCameraFraming").AddComponent<Game.Player.TitanCameraFraming>();
            if (FindAnyObjectByType<Sector3Flow>() == null)
                new GameObject("Sector3Flow").AddComponent<Sector3Flow>();
        }

        void Update()
        {
            var run = RunState.Instance;
            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (run == null || !run.InRun || player == null || PauseMenu.IsPaused || GearTearSequence.IsPlaying)
                return;
            var boss = FindAnyObjectByType<ConductorBossController>();
            if (boss != null && boss.IsAlive)
                return;
            if (player.transform.position.x < 36f)
                return;
            string next = Sector4Route.AfterSector3();
            run.SetCheckpoint(next == GameFlow.Sector4Scene ? "S4_CP0" : "Final_Start", next, next == GameFlow.Sector4Scene ? new Vector3(0f, -47.1f, 4f) : new Vector3(0f, 0.9f, -76f));
            GameFlow.Load(next);
        }

        void BuildArenaKit()
        {
            var kit = Resources.Load<Sector3KitCatalog>("Boss/Sector3Kit");
            PlaceArena(kit, "s3_arena_floor_half_48m", Vector3.zero, 0f);
            PlaceArena(kit, "s3_arena_floor_half_48m", Vector3.zero, 180f);
            for (int k = 0; k < 12; k++)
            {
                float angle = 30f * k + 15f;
                if (angle == 165f || angle == 195f || angle == 75f || angle == 105f)
                    continue;
                PlaceArena(kit, "s3_cr7_perimeter_30deg", Vector3.zero, angle - 90f);
            }
            PlaceArena(kit, "s3_cr8_titan_core_housing", new Vector3(0f, 0f, 24f), 0f);
            PlaceArena(kit, "s3_c23_boss_gate_6x6", new Vector3(0f, 0f, -24f), 180f);
            PlaceArena(kit, "s3_cr10_exit_arch_6x6", new Vector3(24f, 0f, 0f), 90f);
            PlaceExitBridge(kit);
            PlaceArena(kit, "s3_printer_4x4", new Vector3(32f, 0f, 4f), 90f);
            PrinterStation.Create("sector3_postboss", new Vector3(32f, 0f, 4f), new Vector3(32f, 0.9f, 2f), 3);
            SealOpening(180f);
            SealOpening(90f);
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 15f;
                if (NearDoor(angle, 180f) || NearDoor(angle, 90f))
                    continue;
                float rad = angle * Mathf.Deg2Rad;
                var wall = GreyboxPlay.Box("ArenaSeal_" + i, new Vector3(Mathf.Sin(rad) * 24f, 4f, Mathf.Cos(rad) * 24f), new Vector3(6.4f, 8f, 0.4f), Color.black);
                wall.transform.rotation = Quaternion.Euler(0f, angle, 0f);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }

        static bool NearDoor(float angle, float door)
        {
            float delta = Mathf.Abs(Mathf.DeltaAngle(angle, door));
            return delta < 8f;
        }

        static void SealOpening(float door)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float angle = door + side * 16f;
                float rad = angle * Mathf.Deg2Rad;
                var wall = GreyboxPlay.Box("ArenaDoorSeal", new Vector3(Mathf.Sin(rad) * 24f, 4f, Mathf.Cos(rad) * 24f), new Vector3(8f, 8f, 0.4f), Color.black);
                wall.transform.rotation = Quaternion.Euler(0f, angle, 0f);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }

        void PlaceExitBridge(Sector3KitCatalog kit)
        {
            // Bridge pivot is the entry centre and the 8 m span runs along Unity +Z.
            // Yaw 90 turns that span onto +X, from the arena rim at x 24.
            PlaceArena(kit, "s3_exit_bridge_4x8", new Vector3(24f, 0f, 0f), 90f);
            PlaceArena(kit, "s3_exit_bridge_4x8", new Vector3(32f, 0f, 0f), 90f);
            // Solid deck from the floor edge past the x 36 exit trigger, same height as the arena.
            WalkDeck("S3_ExitBridgeDeck", new Vector3(32f, -0.25f, 0f), new Vector3(16f, 0.5f, 4f));
            // Printer sits beside the bridge; give it its own solid pad tied back to the deck.
            WalkDeck("S3_PostBossPrinterPad", new Vector3(32f, -0.25f, 3f), new Vector3(6f, 0.5f, 6f));
            OpenPrinterRail();
        }

        static void OpenPrinterRail()
        {
            // North rail sits on world +Z after the yaw-90 placement. Leave a gap
            // beside the printer pad so the player can walk on without jumping.
            foreach (var filter in FindObjectsByType<MeshFilter>())
            {
                if (filter == null || filter.name.IndexOf("s3_exit_bridge_4x8", System.StringComparison.Ordinal) < 0)
                    continue;
                if (filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var meshCollider = filter.GetComponent<MeshCollider>();
                if (meshCollider != null)
                    meshCollider.enabled = false;
            }
            RailBox("S3_ExitRail_South", new Vector3(32f, 0.5f, -1.875f), new Vector3(16f, 1f, 0.25f));
            RailBox("S3_ExitRail_NorthWest", new Vector3(26.5f, 0.5f, 1.875f), new Vector3(5f, 1f, 0.25f));
            RailBox("S3_ExitRail_NorthEast", new Vector3(37.5f, 0.5f, 1.875f), new Vector3(5f, 1f, 0.25f));
            CutVisibleNorthRail();
            // Pad is x 29..35, z 0..6. Leave the bridge side open and rail the outer edges.
            VisibleRail("S3_PadRail_West", new Vector3(29f, 0.5f, 4f), new Vector3(0.12f, 1f, 4f));
            VisibleRail("S3_PadRail_East", new Vector3(35f, 0.5f, 4f), new Vector3(0.12f, 1f, 4f));
            VisibleRail("S3_PadRail_North", new Vector3(32f, 0.5f, 6f), new Vector3(6f, 1f, 0.12f));
        }

        static void CutVisibleNorthRail()
        {
            foreach (var filter in FindObjectsByType<MeshFilter>())
            {
                if (filter == null || filter.sharedMesh == null)
                    continue;
                if (filter.name.IndexOf("s3_exit_bridge_4x8", System.StringComparison.Ordinal) < 0)
                    continue;
                if (filter.name.IndexOf("LOD", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                Mesh mesh = filter.mesh;
                Vector3[] vertices = mesh.vertices;
                int[] triangles = mesh.triangles;
                var kept = new System.Collections.Generic.List<int>(triangles.Length);
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Vector3 a = filter.transform.TransformPoint(vertices[triangles[i]]);
                    Vector3 b = filter.transform.TransformPoint(vertices[triangles[i + 1]]);
                    Vector3 c = filter.transform.TransformPoint(vertices[triangles[i + 2]]);
                    Vector3 center = (a + b + c) / 3f;
                    bool northRail = center.z > 1.2f && center.y > 0.05f;
                    bool besidePad = center.x >= 29f && center.x <= 35f;
                    if (northRail && besidePad)
                        continue;
                    kept.Add(triangles[i]);
                    kept.Add(triangles[i + 1]);
                    kept.Add(triangles[i + 2]);
                }
                mesh.triangles = kept.ToArray();
                filter.mesh = mesh;
            }
        }

        static void VisibleRail(string name, Vector3 center, Vector3 size)
        {
            GreyboxPlay.Box(name, center, size, new Color(0.18f, 0.22f, 0.28f));
        }

        static void RailBox(string name, Vector3 center, Vector3 size)
        {
            var rail = GreyboxPlay.Box(name, center, size, Color.black);
            var renderer = rail.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
        }

        static void WalkDeck(string name, Vector3 center, Vector3 size)
        {
            var deck = GreyboxPlay.Box(name, center, size, new Color(0.35f, 0.38f, 0.42f));
            var renderer = deck.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
        }

        static void PlaceArena(Sector3KitCatalog kit, string piece, Vector3 position, float yaw)
        {
            GameObject prefab = kit != null ? kit.Find(piece) : null;
            if (prefab == null)
            {
                GreyboxPlay.Box(piece, position, new Vector3(8f, 0.5f, 8f), new Color(0.35f, 0.38f, 0.42f));
                return;
            }
            var go = Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
            go.name = piece;
            foreach (var filter in go.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
                var meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
        }

        void EnsureConductor(Transform player, Transform cr8)
        {
            GirlData girl = ResolveGirl();
            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = girl.displayName + "_Conductor";
            boss.transform.position = new Vector3(0f, 1f, 0f);
            boss.layer = 7;
            var controller = boss.AddComponent<ConductorBossController>();
            controller.Configure(
                LoadArchetype(girl),
                LoadSector(),
                girl,
                LoadTitan(),
                player,
                cr8);
        }

        static GirlData ResolveGirl()
        {
            var run = RunState.Instance;
            if (run != null && run.Lineup != null)
            {
                for (int i = 0; i < run.Lineup.sectorIds.Count; i++)
                {
                    if (run.Lineup.sectorIds[i] == "sector3")
                    {
                        var drawn = run.FindGirl(run.Lineup.bossIds[i]);
                        if (drawn != null)
                            return drawn;
                    }
                }
            }
            var astra = Resources.Load<GirlData>("Girls/Astra");
            return astra != null ? astra : ConductorContentFactory.CreateAstra();
        }

        static BossArchetypeData LoadArchetype(GirlData girl)
        {
            if (girl != null && girl.id == "G7")
            {
                var vela = Resources.Load<BossArchetypeData>("Boss/VelaArchetype");
                return vela != null ? vela : ConductorContentFactory.CreateVelaArchetype();
            }
            var asset = Resources.Load<BossArchetypeData>("Boss/ConductorArchetype");
            return asset != null ? asset : ConductorContentFactory.CreateConductorArchetype();
        }

        static SectorData LoadSector()
        {
            var asset = Resources.Load<SectorData>("Boss/Sector3");
            return asset != null ? asset : ConductorContentFactory.CreateSector3();
        }

        static TitanModuleData LoadTitan()
        {
            var asset = Resources.Load<TitanModuleData>("Boss/TitanModule");
            return asset != null ? asset : ConductorContentFactory.CreateTitanModule();
        }
    }
}
