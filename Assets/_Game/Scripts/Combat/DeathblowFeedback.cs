using Game.Player;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Prototype stand-in for the hero clip's OnDeathblowImpact event.
    /// Fires hit-stop, camera shake and the deathblow sting together.
    /// </summary>
    public static class DeathblowFeedback
    {
        public static event System.Action<int, bool> OnDeathblowImpact;

        public static void Fire(int segment, bool isFinal)
        {
            HitStop.Pulse(0.12f);
            var rig = Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            rig?.Shake(0.18f, 0.12f);
            OnDeathblowImpact?.Invoke(segment, isFinal);
        }
    }
}
