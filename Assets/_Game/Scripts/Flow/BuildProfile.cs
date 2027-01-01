using Game.Data;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// MVP is the default. Target is on when the TARGET_BUILD define is set
    /// or Resources/BuildProfile has Target enabled.
    /// </summary>
    public static class BuildProfile
    {
        static bool? _target;

        public static bool Target
        {
            get
            {
                if (_target.HasValue)
                    return _target.Value;
#if TARGET_BUILD
                _target = true;
#else
                var settings = Resources.Load<BuildProfileSettings>("BuildProfile");
                _target = settings != null && settings.target;
#endif
                return _target.Value;
            }
        }

        public static void SetTargetForTests(bool target)
        {
            _target = target;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _target = null;
        }
    }
}
