using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Mana and stamina numbers. One asset owns every resource value.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Resource Tuning", fileName = "ResourceTuning")]
    public class ResourceTuning : ScriptableObject
    {
        public float manaBase = 100f;
        public float manaPerLevel = 5f;
        public float staminaMax = 100f;

        public float reversedTideCost = 15f;
        public float reversedTideCooldown = 2f;
        public float reversedTideCooldownLevel7 = 2f;
        public float signatureLightCost = 15f;
        public float signatureMediumCost = 25f;
        public float signatureHeavyCost = 35f;
        public float cancelRefundFraction = 0.5f;

        public float perfectParryMana = 6f;
        public float deathblowMana = 15f;

        public float doubleJumpCost = 12f;
        public float airDashCost = 15f;
        public float wallRunAttachCost = 6f;
        public float wallRunPerSecond = 8f;
        public float wallJumpCost = 8f;
        public float cliffDiveCost = 6f;
        public float selfCatchCost = 6f;
        public float dodgeCost = 0f;
        public float singleJumpCost = 0f;

        public float staminaRegenDelay = 0.25f;
        public float staminaRegenPerSecond = 50f;
        public float landingPadRefillDelay = 0.25f;
        public float staminaFadeDelay = 2f;
        public float staminaFadeAlpha = 0.4f;

        public Color manaColor = new Color(0.310f, 0.486f, 1f);
        public Color staminaColor = new Color(1f, 0.624f, 0.110f);

        public float MaxMana(int level)
        {
            return manaBase + manaPerLevel * Mathf.Max(0, level - 1);
        }

        public float SignatureCost(string abilityId)
        {
            switch (abilityId)
            {
                case "CatchlineDraw":
                    return signatureLightCost;
                case "FoundryPiston":
                case "FieldPrism":
                case "LanternExchange":
                    return signatureHeavyCost;
                case "CommandSweep":
                case "WheelstepRhythm":
                case "PocketAstrolabe":
                case "FoldstepDraw":
                case "SecondStep":
                    return signatureMediumCost;
                default:
                    return signatureMediumCost;
            }
        }

        public static ResourceTuning Load()
        {
            var asset = Resources.Load<ResourceTuning>("ResourceTuning");
            return asset != null ? asset : CreateInstance<ResourceTuning>();
        }
    }
}
