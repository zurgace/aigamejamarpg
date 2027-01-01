using Game.Data;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Shared Conductor moveset, Sector 3 stats and Titan module defaults.
    /// GirlData may change palette and banter only.
    /// </summary>
    public static class ConductorContentFactory
    {
        public static SectorData CreateSector3()
        {
            var sector = ScriptableObject.CreateInstance<SectorData>();
            sector.name = "Sector3";
            sector.id = "sector3";
            sector.style = FightingStyle.Conductor;
            sector.healthSegments = 3;
            sector.hpPerSegment = 320f;
            sector.posturePerPhase = new[] { 100f, 140f, 160f };
            sector.scrap = 120;
            sector.blueprint = "TitanKnuckleServo";
            sector.lockOnReleaseDistance = 52f;
            sector.arenaDiameter = 48f;
            sector.deathblowAnchor = "TitanCoreAnchor";
            sector.titanCameraDistance = new[] { 4.5f, 6f, 8f };
            sector.titanCameraTargetHeight = new[] { 1.4f, 5f, 10f };
            sector.titanCameraAimHeight = new[] { 1.4f, 3f, 4.5f };
            return sector;
        }

        public static TitanModuleData CreateTitanModule()
        {
            var data = ScriptableObject.CreateInstance<TitanModuleData>();
            data.name = "TitanModule";
            return data;
        }

        public static GirlData CreateAstra()
        {
            var girl = ScriptableObject.CreateInstance<GirlData>();
            girl.name = "Astra";
            girl.id = "G3";
            girl.order = 3;
            girl.displayName = "Astra";
            girl.style = FightingStyle.Conductor;
            girl.palettePrimary = new Color(0.106f, 0.165f, 0.290f);
            girl.paletteAccent = new Color(0.788f, 0.643f, 0.361f);
            girl.kidnapping = "Take {chosen}. Nothing will get past me.";
            girl.bossIntro = "{chosen} was never going to leave this tower with you.";
            girl.phaseChange = "I recalculate. You are harder to predict.";
            girl.defeat = "She told us exactly when you'd arrive...";
            girl.overridesGameplayTimings = false;
            return girl;
        }

        public static BossArchetypeData CreateConductorArchetype()
        {
            var data = ScriptableObject.CreateInstance<BossArchetypeData>();
            data.name = "ConductorArchetype";
            data.style = FightingStyle.Conductor;
            data.walkSpeed = 3f;
            data.runSpeed = 6f;
            data.turnRate = 540f;
            data.phase1NeutralSeconds = 0.90f;
            data.phase2NeutralSeconds = 1.00f;
            data.perfectParryStaggerCount = 3;
            data.perfectParryStaggerSeconds = 1.5f;
            data.postureBreakSeconds = 2.5f;
            data.armorSeconds = 1f;
            data.phaseTransitionSeconds = 32f / 5f;
            data.postureMax = 100f;
            data.postureRegenPerSecond = 6f;
            data.postureRegenDelay = 3f;
            data.lowHpRegenMultiplier = 0.5f;
            data.lowHpThreshold = 0.30f;
            data.aiWeightsAreProposed = true;
            data.moves = new[]
            {
                Move("bolts", "Energy bolt volley", 1, true, 48, 1, 48, 12f, 18f, 18f, 27f, 16f),
                Move("lance", "Energy lance", 1, true, 54, 1, 54, 18f, 25f, 25f, 37.5f, 24f),
                Move("pull", "Pull wave", 1, false, 54, 18, 48, 15f, 20f, 0f, 0f, 6f),
                Move("sweep", "Giant palm sweep", 2, false, 66, 18, 60, 22f, 30f, 0f, 0f, 10f),
                Move("stomp", "Giant stomp", 2, false, 72, 12, 66, 24f, 32f, 0f, 0f, 4f),
                Move("punch", "Giant punch", 2, true, 72, 1, 72, 35f, 50f, 0f, 40f, 48f),
                Move("flick", "Finger flick shockwave", 3, false, 60, 90, 54, 18f, 25f, 0f, 0f, 48f),
                Move("double", "Double giant punch", 3, true, 72, 1, 84, 35f, 50f, 0f, 40f, 48f)
            };
            data.aiWeights = new[]
            {
                Weight("bolts", 5f, 24f, 50f, 0f, 0f, 2f),
                Weight("lance", 8f, 40f, 30f, 0f, 0f, 4f),
                Weight("pull", 0f, 6f, 20f, 0f, 0f, 5f),
                Weight("sweep", 0f, 16f, 0f, 35f, 25f, 4f),
                Weight("stomp", 0f, 20f, 0f, 30f, 20f, 5f),
                Weight("punch", 0f, 52f, 0f, 35f, 20f, 8f),
                Weight("flick", 0f, 52f, 0f, 0f, 20f, 6f),
                Weight("double", 0f, 52f, 0f, 0f, 15f, 12f)
            };
            return data;
        }

        public static BossArchetypeData CreateVelaArchetype()
        {
            var data = CreateConductorArchetype();
            data.name = "VelaArchetype";
            data.moves = new[]
            {
                Move("v1", "Prism beam", 1, true, 54, 9, 54, 18f, 25f, 25f, 37.5f, 40f),
                Move("v4", "Gravity well and slam", 1, false, 48, 60, 60, 20f, 28f, 0f, 0f, 4f),
                Move("sweep", "Giant palm sweep", 2, false, 66, 18, 60, 22f, 30f, 0f, 0f, 10f),
                Move("stomp", "Giant stomp", 2, false, 72, 12, 66, 24f, 32f, 0f, 0f, 4f),
                Move("punch", "Giant punch", 2, true, 72, 1, 72, 35f, 50f, 0f, 40f, 48f),
                Move("flick", "Finger flick shockwave", 3, false, 60, 90, 54, 18f, 25f, 0f, 0f, 48f),
                Move("double", "Double giant punch", 3, true, 72, 1, 84, 35f, 50f, 0f, 40f, 48f)
            };
            data.aiWeights = new[]
            {
                Weight("v1", 3f, 40f, 30f, 10f, 10f, 2f),
                Weight("v4", 0f, 24f, 25f, 15f, 15f, 6f),
                Weight("sweep", 0f, 16f, 0f, 35f, 25f, 4f),
                Weight("stomp", 0f, 20f, 0f, 30f, 20f, 5f),
                Weight("punch", 0f, 52f, 0f, 35f, 20f, 8f),
                Weight("flick", 0f, 52f, 0f, 0f, 20f, 6f),
                Weight("double", 0f, 52f, 0f, 0f, 15f, 12f)
            };
            return data;
        }

        static BossMoveData Move(string id, string name, int minPhase, bool parryable, int startup, int active, int recovery, float damage, float posture, float normal, float perfect, float range)
        {
            return new BossMoveData
            {
                id = id,
                displayName = name,
                minPhase = minPhase,
                proposedTimings = true,
                hits = new[]
                {
                    new BossHitData
                    {
                        id = id,
                        startupFrames = startup,
                        activeFrames = active,
                        recoveryFrames = recovery,
                        parryable = parryable,
                        damage = damage,
                        playerPosture = posture,
                        bossPostureOnNormalParry = normal,
                        bossPostureOnPerfectParry = perfect,
                        range = range,
                        shape = parryable ? BossHitShape.Line : BossHitShape.Circle
                    }
                }
            };
        }

        static BossAiWeight Weight(string id, float min, float max, float p1, float p2, float p3, float cooldown)
        {
            return new BossAiWeight
            {
                moveId = id,
                minRange = min,
                maxRange = max,
                phase1Weight = p1,
                phase2Weight = p2,
                phase3Weight = p3,
                phase1Cooldown = cooldown,
                phase2Cooldown = cooldown,
                proposed = true
            };
        }
    }
}
