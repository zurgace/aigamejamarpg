using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Playtest tier. The default asset leaves Target off, so Sector 2 uses MVP HP.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Build Profile", fileName = "BuildProfile")]
    public class BuildProfileSettings : ScriptableObject
    {
        public bool target;
    }
}
