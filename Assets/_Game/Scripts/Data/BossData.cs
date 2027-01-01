using UnityEngine;

namespace Game.Data
{
    public enum FightingStyle
    {
        Duelist = 0,
        Brawler = 1,
        Conductor = 2
    }

    public enum BossHitShape
    {
        Arc = 0,
        Line = 1,
        Circle = 2,
        Charge = 3
    }

    [System.Serializable]
    public class BossHitData
    {
        public string id;
        public int startupFrames = 36;
        public int startupFramesPhase2 = -1;
        public int activeFrames = 6;
        public int recoveryFrames;
        public bool parryable = true;
        public float damage = 12f;
        public float playerPosture = 20f;
        public float bossPostureOnNormalParry = 20f;
        public float bossPostureOnPerfectParry = 30f;
        public BossHitShape shape = BossHitShape.Arc;
        public float range = 3.2f;
        public float arcDegrees = 110f;
        public float width = 1.2f;
        public float heightMin;
        public float heightMax = 2f;
        public float forwardStep = 1f;

        public float StartupSeconds(int phase)
        {
            int frames = phase >= 2 && startupFramesPhase2 > 0 ? startupFramesPhase2 : startupFrames;
            return frames / 60f;
        }

        public float ActiveSeconds => activeFrames / 60f;
        public float RecoverySeconds => recoveryFrames / 60f;
    }

    [System.Serializable]
    public class BossMoveData
    {
        public string id;
        public string displayName;
        public int minPhase = 1;
        public BossHitData[] hits;
        public bool proposedTimings = true;
    }

    [System.Serializable]
    public class BossAiWeight
    {
        public string moveId;
        public float minRange;
        public float maxRange;
        public float phase1Weight;
        public float phase2Weight;
        public float phase1Cooldown;
        public float phase2Cooldown;
        public bool proposed = true;
    }

    [CreateAssetMenu(menuName = "Game/Boss Archetype", fileName = "DuelistArchetype")]
    public class BossArchetypeData : ScriptableObject
    {
        public FightingStyle style = FightingStyle.Duelist;
        public BossMoveData[] moves;
        public BossAiWeight[] aiWeights;
        public float walkSpeed = 3.0f;
        public float runSpeed = 6.5f;
        public float turnRate = 540f;
        public float phase1NeutralSeconds = 0.80f;
        public float phase2NeutralSeconds = 0.50f;
        public int perfectParryStaggerCount = 3;
        public float perfectParryStaggerSeconds = 1.5f;
        public float postureBreakSeconds = 2.5f;
        public float armorSeconds = 1.0f;
        public float phaseTransitionSeconds = 2.0f;
        public float postureMax = 100f;
        public float postureRegenPerSecond = 6f;
        public float postureRegenDelay = 3f;
        public float lowHpRegenMultiplier = 0.5f;
        public float lowHpThreshold = 0.30f;
        public bool aiWeightsAreProposed = true;
    }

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
    }

    [CreateAssetMenu(menuName = "Game/Girl Data", fileName = "Lian")]
    public class GirlData : ScriptableObject
    {
        public string id = "G1";
        public int order = 1;
        public string displayName = "Lian";
        public FightingStyle style = FightingStyle.Duelist;
        public Color palettePrimary = new Color(0.72f, 0.12f, 0.16f);
        public Color paletteAccent = new Color(0.72f, 0.52f, 0.22f);
        public string bossIntro = "You came all this way for {chosen}. Show me your discipline.";
        public string phaseChange = "Keep your guard up. I won't ask twice.";
        public string defeat = "Go on. But ask her how she knew you'd win.";
        public bool overridesGameplayTimings = false;
    }
}
