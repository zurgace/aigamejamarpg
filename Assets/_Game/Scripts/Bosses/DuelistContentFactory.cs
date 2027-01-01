using Game.Data;
using UnityEngine;

namespace Game.Bosses
{
    /// <summary>
    /// Builds the shared Duelist moveset and Lian's presentation overrides.
    /// Gameplay timings stay on the archetype; Lian only changes palette and banter.
    /// AI weights are the proposed values from the Boss #1 spec.
    /// </summary>
    public static class DuelistContentFactory
    {
        public static SectorData CreateSector1()
        {
            var sector = ScriptableObject.CreateInstance<SectorData>();
            sector.name = "Sector1";
            sector.id = "sector1";
            sector.style = FightingStyle.Duelist;
            sector.healthSegments = 2;
            sector.hpPerSegment = 300f;
            sector.posturePerPhase = new[] { 100f, 100f };
            sector.scrap = 80;
            sector.blueprint = "TwinThrusters";
            sector.lockOnReleaseDistance = 25f;
            return sector;
        }

        public static GirlData CreateLian()
        {
            var girl = ScriptableObject.CreateInstance<GirlData>();
            girl.name = "Lian";
            girl.id = "G1";
            girl.order = 1;
            girl.displayName = "Lian";
            girl.style = FightingStyle.Duelist;
            girl.palettePrimary = new Color(0.72f, 0.12f, 0.16f);
            girl.paletteAccent = new Color(0.72f, 0.52f, 0.22f);
            girl.bossIntro = "You came all this way for {chosen}. Show me your discipline.";
            girl.phaseChange = "Keep your guard up. I won't ask twice.";
            girl.defeat = "Go on. But ask her how she knew you'd win.";
            girl.overridesGameplayTimings = false;
            return girl;
        }

        public static BossArchetypeData CreateDuelistArchetype()
        {
            var data = ScriptableObject.CreateInstance<BossArchetypeData>();
            data.name = "DuelistArchetype";
            data.style = FightingStyle.Duelist;
            data.aiWeightsAreProposed = true;
            data.moves = new[]
            {
                BladeCombo(),
                DashCharge(),
                LowSweep(),
                ThrustFlurry(),
                LeapCut()
            };
            data.aiWeights = new[]
            {
                Weight("blade_combo", 0f, 3.5f, 50f, 30f, 1.5f, 1.0f),
                Weight("dash_charge", 4.0f, 10.0f, 30f, 25f, 5.0f, 5.0f),
                Weight("low_sweep", 0f, 3.0f, 20f, 15f, 4.0f, 4.0f),
                Weight("thrust_flurry", 0f, 4.0f, 0f, 25f, 4.0f, 4.0f),
                Weight("leap_cut", 3.5f, 9.0f, 0f, 20f, 6.0f, 6.0f)
            };
            return data;
        }

        static BossAiWeight Weight(string id, float min, float max, float w1, float w2, float c1, float c2)
        {
            return new BossAiWeight
            {
                moveId = id,
                minRange = min,
                maxRange = max,
                phase1Weight = w1,
                phase2Weight = w2,
                phase1Cooldown = c1,
                phase2Cooldown = c2,
                proposed = true
            };
        }

        static BossMoveData BladeCombo()
        {
            return new BossMoveData
            {
                id = "blade_combo",
                displayName = "Blade combo",
                minPhase = 1,
                proposedTimings = true,
                hits = new[]
                {
                    WhiteHit("blade_1", 36, 36, 6, 0, 12f, 20f, 20f, 30f, 3.2f, 110f, 1.0f),
                    WhiteHit("blade_2", 24, 21, 6, 0, 12f, 20f, 20f, 30f, 3.2f, 120f, 0.8f),
                    WhiteHit("blade_3", 48, 45, 8, 48, 12f, 20f, 20f, 30f, 3.4f, 120f, 1.2f)
                }
            };
        }

        static BossMoveData DashCharge()
        {
            return new BossMoveData
            {
                id = "dash_charge",
                displayName = "Dash charge",
                minPhase = 1,
                hits = new[]
                {
                    RedHit("charge", 48, 18, 54, 25f, 35f, BossHitShape.Charge, 10f, 1.8f, 0f, 1.0f)
                }
            };
        }

        static BossMoveData LowSweep()
        {
            return new BossMoveData
            {
                id = "low_sweep",
                displayName = "Low spinning sweep",
                minPhase = 1,
                hits = new[]
                {
                    RedHit("sweep", 42, 12, 45, 18f, 25f, BossHitShape.Circle, 4.0f, 4.0f, 0f, 0.6f)
                }
            };
        }

        static BossMoveData ThrustFlurry()
        {
            return new BossMoveData
            {
                id = "thrust_flurry",
                displayName = "Thrust flurry",
                minPhase = 2,
                hits = new[]
                {
                    WhiteHit("thrust_1", 42, 42, 4, 0, 8f, 12f, 12f, 18f, 3.6f, 20f, 0.5f),
                    WhiteHit("thrust_2", 20, 20, 4, 0, 8f, 12f, 12f, 18f, 3.6f, 20f, 0.5f),
                    WhiteHit("thrust_3", 20, 20, 4, 0, 8f, 12f, 12f, 18f, 3.6f, 20f, 0.5f),
                    WhiteHit("thrust_4", 20, 20, 4, 0, 8f, 12f, 12f, 18f, 3.6f, 20f, 0.5f),
                    WhiteHit("thrust_5", 48, 48, 6, 60, 8f, 12f, 24f, 36f, 4.0f, 20f, 1.5f)
                }
            };
        }

        static BossMoveData LeapCut()
        {
            return new BossMoveData
            {
                id = "leap_cut",
                displayName = "Leaping overhead cut",
                minPhase = 2,
                hits = new[]
                {
                    RedHit("leap", 54, 8, 66, 22f, 30f, BossHitShape.Circle, 3.0f, 3.0f, 0f, 2.2f)
                }
            };
        }

        static BossHitData WhiteHit(string id, int startup, int startupP2, int active, int recovery,
            float damage, float playerPosture, float bossNormal, float bossPerfect,
            float range, float arc, float step)
        {
            return new BossHitData
            {
                id = id,
                startupFrames = startup,
                startupFramesPhase2 = startupP2,
                activeFrames = active,
                recoveryFrames = recovery,
                parryable = true,
                damage = damage,
                playerPosture = playerPosture,
                bossPostureOnNormalParry = bossNormal,
                bossPostureOnPerfectParry = bossPerfect,
                shape = BossHitShape.Arc,
                range = range,
                arcDegrees = arc,
                forwardStep = step,
                heightMax = 2f
            };
        }

        static BossHitData RedHit(string id, int startup, int active, int recovery,
            float damage, float playerPosture, BossHitShape shape, float range, float width,
            float heightMin, float heightMax)
        {
            return new BossHitData
            {
                id = id,
                startupFrames = startup,
                startupFramesPhase2 = startup,
                activeFrames = active,
                recoveryFrames = recovery,
                parryable = false,
                damage = damage,
                playerPosture = playerPosture,
                bossPostureOnNormalParry = 0f,
                bossPostureOnPerfectParry = 0f,
                shape = shape,
                range = range,
                width = width,
                heightMin = heightMin,
                heightMax = heightMax
            };
        }
    }
}
