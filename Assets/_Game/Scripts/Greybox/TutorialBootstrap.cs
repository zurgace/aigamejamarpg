using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Flow;
using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// T0 tutorial lane: jump, air dash, one training Striker, wall-run, exit.
    /// </summary>
    public class TutorialBootstrap : MonoBehaviour
    {
        SquadDirector _director;
        SquadRobot _striker;
        string _prompt = "Run and move the camera.";
        float _objectiveUntil;
        bool _parried;
        bool _dodged;

        void Awake()
        {
            CombatClock.Ensure();
            Game.Audio.PrototypeAudio.Ensure();
            GreyboxPlay.EnsureLight();
            BuildLane();
            var run = RunState.Ensure();
            Vector3 spawn = new Vector3(0f, 0.9f, 2f);
            if (run.InRun)
            {
                run.UseCheckpointForScene(GameFlow.TutorialScene);
                if (run.CheckpointScene == GameFlow.TutorialScene)
                    spawn = run.CheckpointPosition;
                run.SetCheckpoint("T0", GameFlow.TutorialScene, spawn);
            }
            if (run.InRun && !string.IsNullOrEmpty(run.ChosenName))
            {
                _prompt = "Find your bride, " + run.ChosenName + ".";
                _objectiveUntil = Time.unscaledTime + 3f;
            }
            var player = GreyboxPlay.EnsurePlayer(spawn);
            player.GetComponent<ThirdPersonPlayerController>()?.SetFallRespawnY(-8f);
            SpawnTrainer(player.transform);
            GreyboxPlay.EnsureHud(player);
            GreyboxPlay.EnsureCamera(player);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            if (_director != null)
            {
                for (int i = 0; i < CombatClock.StepsThisFrame; i++)
                    _director.TickCombat();
            }

            if (_striker != null)
            {
                if (!_parried && _striker.SawParry)
                    _parried = true;
                var player = FindAnyObjectByType<ThirdPersonPlayerController>();
                if (_parried && !_dodged && _striker.CurrentTelegraph == TelegraphKind.RedUnparryable && player != null && player.IsInvulnerable)
                    _dodged = true;

                if (!_parried)
                {
                    _striker.ForcedMoveId = "slash_string";
                    _striker.LessonInvulnerable = true;
                    _prompt = "White: parry";
                }
                else if (!_dodged)
                {
                    _striker.ForcedMoveId = "low_sweep";
                    _striker.LessonInvulnerable = true;
                    _prompt = "Red: dodge";
                }
                else
                {
                    _striker.ForcedMoveId = null;
                    _striker.LessonInvulnerable = false;
                    _prompt = "Break posture, then deathblow.";
                }
            }

            var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
            bool lessonsDone = _parried && _dodged && (_striker == null || !_striker.IsAlive);
            if (motor != null && motor.transform.position.z >= 78f && lessonsDone)
            {
                RunState.Ensure().SetCheckpoint("K1", GameFlow.HomeBaseScene, new Vector3(0f, 0.9f, 4f));
                GameFlow.Load(GameFlow.HomeBaseScene);
            }
            else if (motor != null && motor.transform.position.z >= 78f)
                _prompt = "Finish the white parry, red dodge, and training Striker.";
        }

        void OnGUI()
        {
            if (_objectiveUntil > 0f && Time.unscaledTime > _objectiveUntil && _prompt.StartsWith("Find your bride"))
                _prompt = "Run and move the camera.";
            GUI.Label(new Rect(Screen.width * 0.5f - 180f, 24f, 360f, 28f), _prompt);
        }

        void BuildLane()
        {
            Color deck = new Color(0.47f, 0.49f, 0.52f);
            GreyboxPlay.Box("T0_Start", new Vector3(0f, -0.25f, 6f), new Vector3(8f, 0.5f, 12f), deck);
            GreyboxPlay.Box("T0_Runup", new Vector3(0f, -0.25f, 20f), new Vector3(8f, 0.5f, 8f), deck);
            GreyboxPlay.Box("T0_Combat", new Vector3(0f, -0.25f, 40f), new Vector3(16f, 0.5f, 16f), deck);
            GreyboxPlay.Box("T0_WallRunup", new Vector3(0f, -0.25f, 54f), new Vector3(8f, 0.5f, 12f), deck);
            GreyboxPlay.Box("T0_Wall", new Vector3(4.25f, 3f, 66f), new Vector3(0.5f, 6f, 12f), new Color(0.13f, 0.78f, 0.85f));
            GreyboxPlay.Box("T0_Step", new Vector3(0f, -0.25f, 66f), new Vector3(4f, 0.5f, 4f), deck);
            GreyboxPlay.Box("T0_Land", new Vector3(0f, -0.25f, 76f), new Vector3(8f, 0.5f, 8f), deck);
            Checkpoint("T0", new Vector3(0f, 0.9f, 2f), new Vector3(0f, 1f, 2f));
            Checkpoint("T0_Combat", new Vector3(0f, 0.9f, 34f), new Vector3(0f, 1f, 34f));
        }

        void SpawnTrainer(Transform player)
        {
            var go = new GameObject("T0_Director");
            _director = go.AddComponent<SquadDirector>();
            var wave = new SquadWave
            {
                trigger = WaveTrigger.OnArenaTrigger,
                maxAttackers = 1,
                slots = new[]
                {
                    new SquadSlot
                    {
                        slotId = "T0_Striker",
                        kind = RobotKind.Striker,
                        worldPosition = new Vector3(0f, 0.9f, 42f)
                    }
                }
            };
            _director.Begin("T0", 2, player, new[] { wave });
            _director.SuppressScrap = true;
            foreach (var robot in FindObjectsByType<SquadRobot>())
            {
                if (robot.SlotId == "T0_Striker")
                    _striker = robot;
            }
        }

        static void Checkpoint(string id, Vector3 respawn, Vector3 trigger)
        {
            var go = new GameObject(id + "_Trigger");
            go.transform.position = trigger;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(8f, 4f, 3f);
            var cp = go.AddComponent<RunCheckpoint>();
            cp.checkpointId = id;
            cp.respawn = respawn;
            cp.sceneName = GameFlow.TutorialScene;
        }
    }
}
