using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Boss Roster", fileName = "BossRoster")]
    public class BossRoster : ScriptableObject
    {
        public int rosterVersion = 1;
        public GirlData[] girls;
        public SectorData[] activeSectors;
    }
}
