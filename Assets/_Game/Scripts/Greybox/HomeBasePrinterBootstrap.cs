using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Home-base K1 printer room. The lift opens after the starter cache.
    /// </summary>
    public class HomeBasePrinterBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            BuildRoom();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 0.9f, 4f);
            if (run.InRun && !run.HasReturnAnchor)
            {
                run.UseCheckpointForScene(GameFlow.HomeBaseScene);
                if (run.CheckpointScene == GameFlow.HomeBaseScene)
                    spawn = run.CheckpointPosition;
            }
            else if (run.HasReturnAnchor)
                spawn = new Vector3(0f, 0.9f, 4f);
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-6f);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            var run = RunState.Ensure();
            bool printed = run.CacheCollected("home_starter");
            var lift = GameObject.Find("HomeLift");
            if (lift != null)
                lift.GetComponent<Renderer>().material.color = printed ? new Color(0.24f, 0.78f, 0.85f) : new Color(0.25f, 0.25f, 0.28f);

            var player = FindAnyObjectByType<ThirdPersonPlayerController>();
            _showCacheHint = !run.CacheCollected("home_starter");

            if (run.HasReturnAnchor)
                return;
            if (printed && player != null && player.transform.position.z >= 17f)
            {
                run.SetCheckpoint("CP0", GameFlow.Sector1Scene, new Vector3(0f, 0.9f, 2f));
                GameFlow.Load(GameFlow.Sector1Scene);
            }
        }

        bool _showCacheHint;

        void OnGUI()
        {
            if (!_showCacheHint)
                return;
            GUI.Label(new Rect(Screen.width * 0.5f - 220f, Screen.height * 0.72f, 440f, 28f), "Collect the gold cache to open the lift.");
        }

        void BuildRoom()
        {
            Color wall = new Color(0.78f, 0.80f, 0.82f);
            GreyboxPlay.Box("K1_Floor", new Vector3(0f, -0.25f, 8f), new Vector3(14f, 0.5f, 16f), new Color(0.49f, 0.50f, 0.53f));
            GreyboxPlay.Box("K1_Wall_L_A", new Vector3(-7.25f, 4f, 5f), new Vector3(0.5f, 8f, 10f), wall);
            GreyboxPlay.Box("K1_Wall_L_B", new Vector3(-7.25f, 4f, 15f), new Vector3(0.5f, 8f, 2f), wall);
            GreyboxPlay.Box("K1_Wall_R_A", new Vector3(7.25f, 4f, 5f), new Vector3(0.5f, 8f, 10f), wall);
            GreyboxPlay.Box("K1_Wall_R_B", new Vector3(7.25f, 4f, 15f), new Vector3(0.5f, 8f, 2f), wall);
            GreyboxPlay.Box("K1_Wall_BackL", new Vector3(-4.5f, 4f, 0f), new Vector3(5f, 8f, 0.5f), wall);
            GreyboxPlay.Box("K1_Wall_BackR", new Vector3(4.5f, 4f, 0f), new Vector3(5f, 8f, 0.5f), wall);
            GreyboxPlay.Box("K1_Ceiling", new Vector3(0f, 8f, 8f), new Vector3(14f, 0.4f, 16f), wall);

            var printer = PrinterStation.Create("home_k1", new Vector3(-4f, 0f, 8f), new Vector3(-1f, 0.9f, 8f), 1);
            printer.useFixedUiCamera = true;
            printer.uiCameraPosition = new Vector3(3f, 2f, 11f);
            printer.uiCameraLookAt = new Vector3(-2.2f, 1.4f, 8f);

            var cache = GreyboxPlay.Box("HomeCache", new Vector3(-4f, 0.5f, 3f), Vector3.one, new Color(0.95f, 0.79f, 0.30f));
            cache.GetComponent<Collider>().isTrigger = true;
            var pickup = cache.AddComponent<ScrapPickup>();
            pickup.cacheId = "home_starter";
            pickup.amount = 30;
            pickup.collectRadius = 1f;

            GreyboxPlay.Box("HomeLift", new Vector3(0f, 0.05f, 19f), new Vector3(6f, 0.1f, 6f), new Color(0.25f, 0.25f, 0.28f));
            HomeBaseGrowth.Build(RunState.Ensure());
            var cp = new GameObject("K1_Trigger");
            cp.transform.position = new Vector3(0f, 1f, 2f);
            var box = cp.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(14f, 4f, 2f);
            var checkpoint = cp.AddComponent<RunCheckpoint>();
            checkpoint.checkpointId = "K1";
            checkpoint.respawn = new Vector3(0f, 0.9f, 4f);
            checkpoint.sceneName = GameFlow.HomeBaseScene;
        }
    }
}
