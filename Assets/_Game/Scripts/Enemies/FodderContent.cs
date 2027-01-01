using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Runtime definitions for R-7 Dog, R-8 Bear, R-9 Spider and R-10 Knight.
    /// Timings follow docs/design/fodder-roster-spec.md. All tuning is PROPOSED.
    /// </summary>
    public static class FodderContent
    {
        public static bool IsFodder(RobotKind kind)
        {
            return kind == RobotKind.Dog || kind == RobotKind.Bear || kind == RobotKind.Spider || kind == RobotKind.Knight
                || kind == RobotKind.Boar || kind == RobotKind.Hawk;
        }

        public static string ResourcePath(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => "Enemies/EnemyData_R7_Dog",
                RobotKind.Bear => "Enemies/EnemyData_R8_Bear",
                RobotKind.Spider => "Enemies/EnemyData_R9_Spider",
                RobotKind.Knight => "Enemies/EnemyData_R10_Knight",
                RobotKind.Boar => "Enemies/EnemyData_R11_Boar",
                RobotKind.Hawk => "Enemies/EnemyData_R12_Hawk",
                _ => null
            };
        }

        public static EnemyData Create(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => CreateDog(),
                RobotKind.Bear => CreateBear(),
                RobotKind.Spider => CreateSpider(),
                RobotKind.Knight => CreateKnight(),
                RobotKind.Boar => CreateBoar(),
                RobotKind.Hawk => CreateHawk(),
                _ => null
            };
        }

        public static EnemyData CreateDog()
        {
            var data = Base("EnemyData_R7_Dog", "r7_dog", "R-7 Dog", RobotKind.Dog, 30f, 30f, 8);
            data.approachSpeed = 6f;
            data.circleSpeed = 4f;
            data.turnSpeed = 540f;
            data.preferredMinDistance = 1.4f;
            data.preferredMaxDistance = 2f;
            data.moves = new[]
            {
                Move("dog_snap", "Snap bite", 0f, 1.8f, 150, false,
                    Hit("dog_snap_1", 36, 6, 0, true, 7f, 10f, EnemyHitShape.Arc, 2.1f, 90f, 0.5f, 0f, 1.6f),
                    Hit("dog_snap_2", 30, 6, 48, true, 8f, 12f, EnemyHitShape.Arc, 2.1f, 90f, 0.4f, 0f, 1.6f)),
                Move("dog_pounce", "Pounce", 2.5f, 5f, 180, false,
                    Hit("dog_pounce", 42, 12, 54, true, 10f, 16f, EnemyHitShape.Line, 5f, 0f, 0f, 0f, 1.6f, 1f)),
                Move("dog_low_rush", "Low rush", 2f, 6f, 300, true,
                    Hit("dog_low_rush", 60, 18, 60, false, 11f, 16f, EnemyHitShape.Line, 6f, 0f, 0f, 0f, 0.6f, 1f))
            };
            data.moves[2].lockBeforeActiveFrames = 18;
            return data;
        }

        public static EnemyData CreateBear()
        {
            var data = Base("EnemyData_R8_Bear", "r8_bear", "R-8 Bear", RobotKind.Bear, 60f, 60f, 8);
            data.approachSpeed = 2f;
            data.circleSpeed = 1.2f;
            data.turnSpeed = 120f;
            data.preferredMinDistance = 2f;
            data.preferredMaxDistance = 2.8f;
            data.moves = new[]
            {
                Move("bear_paw", "Paw swipe", 0f, 3f, 150, false,
                    Hit("bear_paw", 54, 8, 60, true, 14f, 18f, EnemyHitShape.Arc, 3.2f, 120f, 0f, 0f, 2f)),
                Move("bear_slam", "Rearing slam", 0f, 3.2f, 240, false,
                    Hit("bear_slam", 66, 8, 78, true, 16f, 24f, EnemyHitShape.Line, 3.6f, 0f, 0f, 0f, 2f, 2f)),
                Move("bear_charge", "Shoulder charge", 3.5f, 8f, 300, true,
                    Hit("bear_charge", 72, 30, 84, false, 16f, 24f, EnemyHitShape.Line, 8f, 0f, 0f, 0f, 1.8f, 1.8f))
            };
            data.moves[2].lockBeforeActiveFrames = 24;
            return data;
        }

        public static EnemyData CreateSpider()
        {
            var data = Base("EnemyData_R9_Spider", "r9_spider", "R-9 Spider", RobotKind.Spider, 35f, 35f, 10);
            data.approachSpeed = 4f;
            data.circleSpeed = 2.4f;
            data.turnSpeed = 360f;
            data.preferredMinDistance = 1.4f;
            data.preferredMaxDistance = 2f;
            var bolt = Hit("spider_bolt", 54, 1, 48, true, 8f, 12f, EnemyHitShape.Projectile, 12f, 0f, 0f);
            bolt.projectileSpeed = 10f;
            bolt.projectileLifetime = 1.6f;
            data.moves = new[]
            {
                Move("spider_bolt", "Filament bolt", 3f, 12f, 150, false, bolt),
                Move("spider_drop", "Drop", 0f, 10f, 300, true,
                    Hit("spider_drop", 72, 8, 72, false, 12f, 18f, EnemyHitShape.Circle, 1.6f, 360f, 0f, 0f, 2.5f)),
                Move("spider_stab", "Foreleg stab", 0f, 2.2f, 120, false,
                    Hit("spider_stab", 42, 6, 42, true, 8f, 12f, EnemyHitShape.Line, 2.6f, 0f, 0f, 0f, 1.4f, 0.9f))
            };
            data.moves[0].lockBeforeActiveFrames = 12;
            data.moves[1].lockBeforeActiveFrames = 18;
            return data;
        }

        public static EnemyData CreateKnight()
        {
            var data = Base("EnemyData_R10_Knight", "r10_knight", "R-10 Knight", RobotKind.Knight, 50f, 50f, 8);
            data.approachSpeed = 3f;
            data.circleSpeed = 1.8f;
            data.turnSpeed = 240f;
            data.preferredMinDistance = 1.8f;
            data.preferredMaxDistance = 2.4f;
            data.moves = new[]
            {
                Move("knight_cuts", "Two cuts", 0f, 2.4f, 150, false,
                    Hit("knight_cut_1", 42, 6, 0, true, 9f, 12f, EnemyHitShape.Arc, 2.6f, 100f, 0.4f, 0f, 2f),
                    Hit("knight_cut_2", 54, 8, 54, true, 12f, 18f, EnemyHitShape.Arc, 2.8f, 90f, 0.5f, 0f, 2f)),
                Move("knight_bash", "Shield bash", 0f, 2f, 180, false,
                    Hit("knight_bash", 48, 6, 48, true, 8f, 16f, EnemyHitShape.Arc, 2.2f, 80f, 0.5f, 0f, 2f)),
                Move("knight_thrust", "Line thrust", 3f, 5f, 300, true,
                    Hit("knight_thrust", 60, 12, 66, false, 14f, 20f, EnemyHitShape.Line, 5.5f, 0f, 0f, 0f, 2f, 1.1f))
            };
            data.moves[2].lockBeforeActiveFrames = 18;
            return data;
        }

        public static EnemyData CreateBoar()
        {
            var data = Base("EnemyData_R11_Boar", "r11_boar", "R-11 Boar", RobotKind.Boar, 45f, 45f, 8);
            data.approachSpeed = 3.5f;
            data.circleSpeed = 2f;
            data.turnSpeed = 200f;
            data.preferredMinDistance = 3f;
            data.preferredMaxDistance = 5f;
            data.moves = new[]
            {
                Move("boar_pass", "Charge pass", 3f, 7f, 240, false,
                    Hit("boar_pass_1", 60, 24, 0, true, 12f, 18f, EnemyHitShape.Line, 8f, 0f, 8f, 0f, 1.2f, 1.2f),
                    Hit("boar_pass_2", 42, 18, 84, true, 10f, 16f, EnemyHitShape.Line, 6f, 0f, 6f, 0f, 1.2f, 1.2f)),
                Move("boar_toss", "Bumper toss", 0f, 2.2f, 120, false,
                    Hit("boar_toss", 42, 6, 54, true, 9f, 14f, EnemyHitShape.Arc, 2.5f, 70f, 0f, 0f, 1.4f)),
                Move("boar_stamp", "Vent stamp", 0f, 2.5f, 300, true,
                    Hit("boar_stamp", 60, 8, 72, false, 13f, 20f, EnemyHitShape.Circle, 2.2f, 360f, 0f, 0f, 2f))
            };
            data.moves[0].lockBeforeActiveFrames = 24;
            data.moves[2].lockBeforeActiveFrames = 18;
            return data;
        }

        public static EnemyData CreateHawk()
        {
            var data = Base("EnemyData_R12_Hawk", "r12_hawk", "R-12 Hawk", RobotKind.Hawk, 30f, 30f, 8);
            data.approachSpeed = 4.5f;
            data.circleSpeed = 4.5f;
            data.turnSpeed = 360f;
            data.preferredMinDistance = 4f;
            data.preferredMaxDistance = 6f;
            data.moves = new[]
            {
                Move("hawk_talon", "Talon dive", 3f, 7f, 180, false,
                    Hit("hawk_talon", 60, 12, 90, true, 10f, 16f, EnemyHitShape.Line, 7f, 0f, 7f, 0f, 2f, 1.1f)),
                Move("hawk_wing", "Wing swipe", 0f, 2f, 120, false,
                    Hit("hawk_wing", 36, 6, 48, true, 7f, 12f, EnemyHitShape.Arc, 2.2f, 100f, 0f, 0f, 1.6f)),
                Move("hawk_stoop", "Crashing stoop", 0f, 8f, 300, true,
                    Hit("hawk_stoop", 72, 8, 96, false, 14f, 22f, EnemyHitShape.Circle, 1.5f, 360f, 0f, 0f, 2.5f))
            };
            data.moves[0].lockBeforeActiveFrames = 18;
            data.moves[2].lockBeforeActiveFrames = 18;
            return data;
        }

        static EnemyData Base(string asset, string id, string name, RobotKind kind, float hp, float posture, int scrap)
        {
            var data = ScriptableObject.CreateInstance<EnemyData>();
            data.name = asset;
            data.id = id;
            data.displayName = name;
            data.kind = kind;
            data.maxHp = hp;
            data.maxPosture = posture;
            data.scrap = scrap;
            data.refillChance = 0.25f;
            data.brokenDuration = 3f;
            data.postureRegenPerSecond = 8f;
            data.postureRegenDelay = 2f;
            data.flinchFrames = 12;
            data.flinchImmunityFrames = 60;
            data.aggroRange = 25f;
            data.circleMinDistance = 4f;
            data.circleMaxDistance = 5f;
            data.separation = 2f;
            return data;
        }

        static EnemyMoveData Move(string id, string name, float min, float max, int cooldown, bool red, params EnemyHitData[] hits)
        {
            return new EnemyMoveData
            {
                id = id,
                displayName = name,
                minRange = min,
                maxRange = max,
                weight = 1f,
                cooldownFrames = cooldown,
                enabledFromFight = 1,
                lockBeforeActiveFrames = red ? 18 : 12,
                red = red,
                hits = hits
            };
        }

        static EnemyHitData Hit(string id, int startup, int active, int recovery, bool parryable, float damage, float posture,
            EnemyHitShape shape, float range, float arc, float step, float heightMin = 0f, float heightMax = 2f, float width = 1f)
        {
            return new EnemyHitData
            {
                id = id,
                startupFrames = startup,
                activeFrames = active,
                recoveryFrames = recovery,
                parryable = parryable,
                damage = damage,
                postureDamage = posture,
                shape = shape,
                range = range,
                arcDegrees = arc,
                forwardStep = step,
                heightMin = heightMin,
                heightMax = heightMax,
                width = width
            };
        }
    }
}
