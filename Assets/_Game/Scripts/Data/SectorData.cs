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
        public float mvpHpPerSegment;

        public float HpPerSegment => mvpHpPerSegment > 0f && !Game.Flow.BuildProfile.Target ? mvpHpPerSegment : hpPerSegment;
        public float[] posturePerPhase = { 100f, 100f };
        public int scrap = 80;
        public string blueprint = "TwinThrusters";
        public float lockOnReleaseDistance = 25f;
        public float arenaDiameter = 24f;
        public string deathblowAnchor = "center";
        public float[] titanCameraDistance = { 4.5f, 6f, 8f };
        public float[] titanCameraTargetHeight = { 1.4f, 5f, 10f };
        public float[] titanCameraAimHeight = { 1.4f, 3f, 4.5f };
    }
}
