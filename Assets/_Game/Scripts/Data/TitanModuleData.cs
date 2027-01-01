using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Shared Titan growth module. Enabled only for the Sector 3 Conductor.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Titan Module", fileName = "TitanModule")]
    public class TitanModuleData : ScriptableObject
    {
        public float scaleP2 = 4f;
        public float scaleP3 = 7.5f;
        public float growthSeconds = 2.4f;
        public int transitionBars = 4;
        public float titanGauntletDownTime = 0.50f;
        public float titanCoreExposedHeight = 1.5f;
        public float titanCoreExposedTime = 2.5f;
        public float titanShrinkTime = 1.2f;
        public float spectacleSlowMoScale = 0.20f;
        public float spectaclePromptWindow = 0.60f;
        public float spectacleAssistWindow = 0.90f;
        public float spectacleSuccessPosture = 40f;
        public float spectacleFailDamage = 35f;
        public float spectacleFailPosture = 50f;
        public float transitionSeconds = 32f / 5f;
        public float introSeconds = 32f / 5f;
        public float retryIntroSeconds = 16f / 5f;
        public float nameplateAt = 16f / 5f;
    }
}
