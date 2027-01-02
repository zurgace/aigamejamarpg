using Game.Data;
using Game.Player;
using Game.UI;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Shared greybox player, HUD, camera and primitive helpers.
    /// </summary>
    public static class GreyboxPlay
    {
        public static GameObject EnsurePlayer(Vector3 spawn)
        {
            var existing = Object.FindAnyObjectByType<ThirdPersonPlayerController>();
            if (existing != null)
            {
                existing.transform.position = spawn;
                existing.SetCheckpoint(spawn);
                Game.Player.HeroLook.Attach(existing.gameObject);
                return existing.gameObject;
            }

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = spawn;
            Object.Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = Vector3.zero;
            player.AddComponent<Game.Input.GameInputReader>();
            var vitals = player.AddComponent<PlayerVitals>();
            var combat = GameAssets.Combat();
            var movement = GameAssets.Movement();
            vitals.Configure(combat);
            player.AddComponent<KatanaCombatController>().Configure(combat);
            player.AddComponent<PlayerResources>();
            var motor = player.AddComponent<ThirdPersonPlayerController>();
            Game.Flow.UpgradeApplier.Apply(player, combat, movement);
            motor.SetCheckpoint(spawn);
            Game.Player.HeroLook.Attach(player);
            return player;
        }

        public static void EnsureHud(GameObject player)
        {
            var hud = Object.FindAnyObjectByType<CombatHud>();
            if (hud == null)
            {
                var hudGo = new GameObject("CombatHud");
                hud = hudGo.AddComponent<CombatHud>();
            }
            hud.Configure(player.GetComponent<PlayerVitals>(), player.GetComponent<KatanaCombatController>(), player.GetComponent<ThirdPersonPlayerController>());
        }

        public static void EnsureCamera(GameObject player)
        {
            var rig = Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            if (rig == null)
            {
                var rigGo = new GameObject("CameraRig");
                rig = rigGo.AddComponent<ThirdPersonCameraRig>();
            }
            rig.Configure(player.transform, player.GetComponent<Game.Input.GameInputReader>());
            var movement = GameAssets.Movement();
            var run = Game.Flow.RunState.Instance;
            if (run != null && run.InRun)
                movement.airDashCharges = 1;
            player.GetComponent<ThirdPersonPlayerController>()?.Configure(movement, rig.Pivot);
        }

        public static void EnsureLight()
        {
            if (Object.FindAnyObjectByType<Light>() == null)
            {
                var go = new GameObject("Directional Light");
                var light = go.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.3f;
                go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
            Game.Flow.GraphicsLook.Apply();
        }

        public static GameObject Box(string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            Tint(go, color);
            return go;
        }

        public static void Tint(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
                return;
            var source = GameAssets.Floor();
            Material tinted;
            if (source != null)
                tinted = new Material(source);
            else
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    return;
                tinted = new Material(shader);
            }
            tinted.color = color;
            renderer.sharedMaterial = tinted;
        }

        public static GameObject CylinderFloor(string name, float diameter, Color color)
        {
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = name;
            platform.transform.position = new Vector3(0f, -0.5f, 0f);
            platform.transform.localScale = new Vector3(diameter, 0.5f, diameter);
            var capsule = platform.GetComponent<CapsuleCollider>();
            if (capsule != null)
                Object.Destroy(capsule);
            var meshCollider = platform.GetComponent<MeshCollider>();
            if (meshCollider == null)
                meshCollider = platform.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = platform.GetComponent<MeshFilter>().sharedMesh;
            meshCollider.convex = false;
            Tint(platform, color);
            return platform;
        }

        public static void RingWalls(string prefix, float radius, float height)
        {
            const int segments = 24;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                var wall = Box(prefix + i, new Vector3(Mathf.Sin(angle) * radius, height * 0.5f, Mathf.Cos(angle) * radius), new Vector3(6.6f, height, 0.4f), new Color(0.19f, 0.20f, 0.23f));
                wall.transform.rotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                var renderer = wall.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
            }
        }
    }
}
