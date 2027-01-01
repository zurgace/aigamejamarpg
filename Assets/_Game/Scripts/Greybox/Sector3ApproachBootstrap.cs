using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Short Sector 3 greybox: checkpoint, two traversal energy rings, printer, purple gate.
    /// </summary>
    public class Sector3ApproachBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Game.Combat.CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            BuildRoute();
            var run = RunState.Ensure();
            Vector3 spawn = run.InRun ? run.CheckpointPosition : new Vector3(0f, 0.9f, 2f);
            if (run.InRun)
                run.UseCheckpointForScene(GameFlow.Sector3Scene);
            if (run.InRun && run.CheckpointScene == GameFlow.Sector3Scene)
                spawn = run.CheckpointPosition;
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void BuildRoute()
        {
            Color deck = new Color(0.11f, 0.16f, 0.29f);
            GreyboxPlay.Box("S3_Start", new Vector3(0f, -0.25f, 8f), new Vector3(12f, 0.5f, 16f), deck);
            GreyboxPlay.Box("S3_Tier1", new Vector3(0f, -0.25f, 24f), new Vector3(12f, 0.5f, 12f), deck);
            GreyboxPlay.Box("S3_Bypass1", new Vector3(8f, -0.25f, 24f), new Vector3(4f, 0.5f, 12f), deck);
            GreyboxPlay.Box("S3_Mid", new Vector3(0f, -0.25f, 38f), new Vector3(12f, 0.5f, 16f), deck);
            GreyboxPlay.Box("S3_Tier3", new Vector3(0f, -0.25f, 52f), new Vector3(12f, 0.5f, 12f), deck);
            GreyboxPlay.Box("S3_Bypass3", new Vector3(8f, -0.25f, 52f), new Vector3(4f, 0.5f, 12f), deck);
            GreyboxPlay.Box("S3_GateDeck", new Vector3(0f, -0.25f, 66f), new Vector3(12f, 0.5f, 16f), deck);

            Checkpoint("S3_CP", new Vector3(0f, 0.9f, 2f), new Vector3(0f, 1f, 2f));
            Ring("S3_Ring_T1", new Vector3(0f, 0.05f, 24f));
            Ring("S3_Ring_T3", new Vector3(0f, 0.05f, 52f));
            PrinterStation.Create("sector3_preboss", new Vector3(-4f, 0f, 38f), new Vector3(-1f, 0.9f, 38f), 3);
            Gate();
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
            var marker = GreyboxPlay.Box(id, trigger + Vector3.up * 0.6f, new Vector3(1.2f, 1.2f, 1.2f), new Color(0.56f, 0.36f, 0.85f));
            marker.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject(id + "_Trigger");
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(8f, 4f, 3f);
            var cp = go.AddComponent<RunCheckpoint>();
            cp.checkpointId = id;
            cp.respawn = respawn;
            cp.sceneName = GameFlow.Sector3Scene;
        }

        static void Ring(string name, Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = new Vector3(8f, 0.04f, 8f);
            go.GetComponent<Collider>().isTrigger = true;
            go.GetComponent<Renderer>().material.color = new Color(0.14f, 0.14f, 0.16f);
            go.AddComponent<EnergyRing>();
        }

        static void Gate()
        {
            var gate = GreyboxPlay.Box("BossGate", new Vector3(0f, 3f, 72f), new Vector3(6f, 6f, 0.6f), new Color(0.56f, 0.36f, 0.85f));
            gate.GetComponent<Collider>().isTrigger = true;
            var go = new GameObject("BossGate_Trigger");
            go.transform.position = new Vector3(0f, 2f, 71f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 6f, 2f);
            var bossGate = go.AddComponent<BossGate>();
            bossGate.destinationScene = GameFlow.Sector3ArenaScene;
            bossGate.checkpointId = "S3_GATE";
            bossGate.checkpointScene = GameFlow.Sector3Scene;
            bossGate.checkpointPosition = new Vector3(0f, 0.9f, 68f);
        }
    }
}
