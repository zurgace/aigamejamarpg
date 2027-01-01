using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Combat Tuning", fileName = "CombatTuning")]
    public class CombatTuning : ScriptableObject
    {
        [Header("Player vitals")]
        public float playerMaxHp = 100f;
        public float playerPostureMax = 100f;
        public float playerPostureRecoverPerSecond = 15f;
        public float playerPostureRecoverDelay = 1.5f;
        public float playerStaggerTime = 1.2f;
        public float staggerDamageTakenMultiplier = 1.25f;

        [Header("Parry")]
        public float parryPerfectWindow = 0.10f;
        public float parryNormalWindowEnd = 0.20f;
        public float parrySpamWindow = 0.30f;
        public float parrySpamShrink = 0.30f;
        public float parryMinWindow = 0.08f;
        public float parryWindowRecoverTime = 0.60f;
        public float parryArcDegrees = 140f;
        public float perfectParryPostureMult = 1.5f;
        public float normalParryPlayerPostureFrac = 0.25f;
        public float guardPlayerPostureFrac = 0.60f;
        public float perfectParryFocusRestore = 10f;
        public float normalParryFocusGain = 2f;
        public float hitFocusGain = 4f;
        public float guardFocusDrainPerSecond = 5f;

        [Header("Light combo")]
        public float light1Startup = 0.10f;
        public float light1Active = 0.08f;
        public float light1Recovery = 0.22f;
        public float light1Damage = 10f;
        public float light1Posture = 8f;
        public float light2Startup = 0.08f;
        public float light2Active = 0.08f;
        public float light2Recovery = 0.22f;
        public float light2Damage = 10f;
        public float light2Posture = 8f;
        public float light3Startup = 0.10f;
        public float light3Active = 0.10f;
        public float light3Recovery = 0.35f;
        public float light3Damage = 14f;
        public float light3Posture = 12f;
        public float comboBuffer = 0.20f;
        public float light4Startup = 0.10f;
        public float light4Active = 0.10f;
        public float light4Recovery = 0.35f;
        public float light4Damage = 16f;
        public float light4Posture = 14f;

        [Header("Heavy")]
        public float heavyStartup = 0.35f;
        public float heavyActive = 0.12f;
        public float heavyRecovery = 0.45f;
        public float heavyDamage = 25f;
        public float heavyPosture = 30f;
        public float heavyHoldThreshold = 0.25f;
        public float chargedHeavyHold = 0.60f;
        public float chargedHeavyStartup = 0.00f;
        public float chargedHeavyActive = 0.12f;
        public float chargedHeavyRecovery = 0.45f;
        public float chargedHeavyDamage = 35f;
        public float chargedHeavyPosture = 40f;

        [Header("Hit volumes")]
        public float lightRange = 2.2f;
        public float heavyRange = 2.5f;
        public float attackRadius = 0.7f;

        [Header("Deathblow")]
        public float deathblowRange = 2.2f;
        public float deathblowDuration = 0.9f;
        public float deathblowImpactTime = 0.40f;
        public float deathblowApproachTime = 0.12f;
        public float deathblowStandDistance = 1.0f;
        public float hitstopDeathblow = 0.12f;

        [Header("Dummy enemy")]
        public float dummyMaxHp = 40f;
        public float dummyPostureMax = 40f;
        public float dummyPostureRecoverPerSecond = 8f;
        public float dummyPostureRecoverDelay = 2f;
        public float dummyBrokenTime = 3.0f;
        public float dummySwingInterval = 2.4f;
        public float dummyTelegraphTime = 0.55f;
        public float dummyAttackActive = 0.12f;
        public float dummyAttackRange = 2.3f;
        public float dummyParryableDamage = 12f;
        public float dummyParryablePosture = 20f;
        public float dummyUnparryableDamage = 18f;
        public float dummyUnparryablePosture = 25f;
        public float dummyRecoilTime = 0.4f;
    }
}
