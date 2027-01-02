using Game.Flow;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Greybox
{
    /// <summary>
    /// Safe rest room. Sets the route checkpoint, refills resources, and links to the home base.
    /// </summary>
    public class RestCheckpoint : MonoBehaviour
    {
        public string restId = "s1_rest";
        public string checkpointId = "S1-RC";
        public Vector3 respawn;
        public string sceneName;
        bool _open;
        Transform _player;
        PrinterStation _station;

        public static RestCheckpoint Create(string restId, string checkpointId, Vector3 center, string sceneName)
        {
            var root = new GameObject(restId + "_RestCheckpoint");
            root.transform.position = center;
            StructureKit.Place("Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_room_12x12.fbx", center);
            var room = new GameObject(restId + "_Room");
            room.transform.position = center + Vector3.up * 2f;
            var roomCollider = room.AddComponent<BoxCollider>();
            roomCollider.isTrigger = true;
            roomCollider.size = new Vector3(8f, 4f, 8f);

            var pad = StructureKit.Place("Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_pad_2x2.fbx", center + new Vector3(0f, 0f, 0.5f));
            pad.name = restId + "_Pad";
            StructureKit.Place("Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_baselink_console_2x2.fbx", center + new Vector3(2.6f, 0f, 2.2f), -25f);
            var rest = pad.AddComponent<RestCheckpoint>();
            rest.restId = restId;
            rest.checkpointId = checkpointId;
            rest.respawn = center + Vector3.up * 0.9f;
            rest.sceneName = sceneName;

            var trigger = room.AddComponent<RestRoomTrigger>();
            trigger.rest = rest;
            MiyakoHealer.Place(center + new Vector3(-2.2f, 0f, 1.4f), checkpointId);
            return rest;
        }

        public void Rest()
        {
            var run = RunState.Ensure();
            string scene = string.IsNullOrEmpty(sceneName) ? UnityEngine.SceneManagement.SceneManager.GetActiveScene().name : sceneName;
            run.SetCheckpoint(checkpointId, scene, respawn);
            var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
            motor?.SetCheckpoint(respawn);
            var vitals = motor != null ? motor.GetComponent<PlayerVitals>() : null;
            if (vitals != null)
            {
                vitals.Heal(vitals.MaxHp);
                vitals.ResetPosture();
            }
            motor?.GetComponent<PlayerResources>()?.RefillAll();
            var healer = FindMiyako();
            if (healer != null)
                healer.SpeakRest();
            else
                Game.UI.CombatHud.ShowPrompt("Rested");
        }

        void Update()
        {
            if (_player == null)
            {
                var motor = FindAnyObjectByType<ThirdPersonPlayerController>();
                if (motor != null)
                    _player = motor.transform;
            }
            bool near = _player != null && Vector3.Distance(_player.position, transform.position) <= 2.2f;
            if (!near)
                MiyakoHealer.StopNearby(transform.position);
            if (!_open && near && InteractPressed())
                _open = true;
            else if (_open && (!near || ClosePressed()))
                _open = false;
        }

        void OnGUI()
        {
            if (!_open)
                return;
            GUI.Box(new Rect(40, 40, 320, 140), "Rest");
            GUI.Label(new Rect(60, 70, 280, 22), "HP, mana and stamina restored.");
            if (GUI.Button(new Rect(60, 110, 140, 32), "Home base"))
            {
                if (_station == null)
                    _station = PrinterStation.Create(restId, transform.position + Vector3.left * 3f, respawn, 1);
                HomeBaseTravel.Ensure().GoToBase(_station);
                _open = false;
            }
            if (GUI.Button(new Rect(210, 110, 100, 32), "Close"))
                _open = false;
        }

        MiyakoHealer FindMiyako()
        {
            foreach (var healer in FindObjectsByType<MiyakoHealer>())
            {
                if (healer != null && Vector3.Distance(healer.transform.position, transform.position) < 6f)
                    return healer;
            }
            return null;
        }

        static bool InteractPressed()
        {
            bool key = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame;
            return key || pad;
        }

        static bool ClosePressed()
        {
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        }
    }

    public class RestRoomTrigger : MonoBehaviour
    {
        public RestCheckpoint rest;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVitals>() == null || rest == null)
                return;
            rest.Rest();
        }
    }
}
