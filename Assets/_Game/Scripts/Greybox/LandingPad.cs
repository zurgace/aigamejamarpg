using Game.Player;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Safe landing deck. Standing here refills stamina after the tuning delay.
    /// </summary>
    public class LandingPad : MonoBehaviour
    {
        float _stood;

        void OnTriggerStay(Collider other)
        {
            var motor = other.GetComponentInParent<ThirdPersonPlayerController>();
            var resources = other.GetComponentInParent<PlayerResources>();
            if (motor == null || resources == null || !motor.IsGrounded)
            {
                _stood = 0f;
                return;
            }
            _stood += Time.deltaTime;
            if (_stood >= resources.Tuning().landingPadRefillDelay)
                resources.RefillStamina();
        }

        public static void Place(string name, Vector3 center, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            go.AddComponent<LandingPad>();
        }
    }
}
