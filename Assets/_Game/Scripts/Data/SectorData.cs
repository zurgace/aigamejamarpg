using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Sector Data", fileName = "Sector1")]
    public class SectorData : ScriptableObject
    {
        public string id = "sector1";
        public FightingStyle style = FightingStyle.Duelist;
        public int healthSegments = 2;
        public float hpPerSegment = 300f;
        public float[] posturePerPhase = { 100f, 100f };
        public int scrap = 80;
        public string blueprint = "TwinThrusters";
        public float lockOnReleaseDistance = 25f;
    }
}
