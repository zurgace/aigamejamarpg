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
            var room = GreyboxPlay.Box(restId + "_Room", center + Vector3.up * 2f, new Vector3(12f, 4f, 12f), new Color(0.42f, 0.40f, 0.48f));
            var renderer = room.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = false;
            var roomCollider = room.GetComponent<Collider>();
            if (roomCollider != null)
                roomCollider.isTrigger = true;

            var pad = GreyboxPlay.Box(restId + "_Pad", center + Vector3.up * 0.05f, new Vector3(2.4f, 0.1f, 2.4f), new Color(0.557f, 0.357f, 0.847f));
            var rest = pad.AddComponent<RestCheckpoint>();
            rest.restId = restId;
            rest.checkpointId = checkpointId;
            rest.respawn = center + Vector3.up * 0.9f;
            rest.sceneName = sceneName;

            var trigger = room.AddComponent<RestRoomTrigger>();
            trigger.rest = rest;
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
