using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Fallback enemy definitions when the authored Resources assets are missing.
    /// Timings follow docs/design/sector1-encounters-spec.md.
    /// </summary>
    public static class EnemyContentFactory
    {
        public static EnemyData LoadOrCreate(RobotKind kind)
        {
            if (kind != RobotKind.Striker && kind != RobotKind.Lancer && kind != RobotKind.Gunner && !FodderContent.IsFodder(kind))
            {
                Debug.LogError("Unknown enemy kind " + kind + ". No Striker fallback.");
                return null;
            }

            string path = kind switch
            {
                RobotKind.Lancer => "Enemies/EnemyData_R2_Lancer",
                RobotKind.Gunner => "Enemies/EnemyData_R3_Gunner",
                RobotKind.Dog => "Enemies/EnemyData_R7_Dog",
                RobotKind.Bear => "Enemies/EnemyData_R8_Bear",
                RobotKind.Spider => "Enemies/EnemyData_R9_Spider",
                RobotKind.Knight => "Enemies/EnemyData_R10_Knight",
                RobotKind.Boar => "Enemies/EnemyData_R11_Boar",
                RobotKind.Hawk => "Enemies/EnemyData_R12_Hawk",
                _ => "Enemies/EnemyData_R1_Striker"
            };
            var loaded = Resources.Load<EnemyData>(path);
            if (loaded != null && loaded.kind == kind && loaded.moves != null && loaded.moves.Length > 0)
                return loaded;
            return Create(kind);
        }

        public static bool RifleEnabled()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            return scene == Game.Flow.GameFlow.Sector2Scene
                || scene == Game.Flow.GameFlow.Sector3Scene
                || scene == Game.Flow.GameFlow.Sector3ArenaScene
                || scene == Game.Flow.GameFlow.Sector4Scene
                || scene == Game.Flow.GameFlow.FinalScene;
        }

        public static EnemyData WithRifleBeam(EnemyData source)
        {
            if (source == null)
                source = CreateGunner();
            var data = Object.Instantiate(source);
            var moves = new System.Collections.Generic.List<EnemyMoveData>(data.moves ?? new EnemyMoveData[0]);
            moves.Add(Move("rifle_beam", "Charged beam", 4f, 24f, 0.8f, 300, 1, true,
                Hit("rifle_beam", 72, 12, 60, false, 14f, 20f, EnemyHitShape.Line, 24f, 0f, 0f, 0f, 3f, 1.2f)));
            data.moves = moves.ToArray();
            data.moves[data.moves.Length - 1].lockBeforeActiveFrames = 30;
            return data;
        }

        public static EnemyData Create(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Lancer => CreateLancer(),
                RobotKind.Gunner => CreateGunner(),
                RobotKind.Dog => FodderContent.CreateDog(),
                RobotKind.Bear => FodderContent.CreateBear(),
                RobotKind.Spider => FodderContent.CreateSpider(),
                RobotKind.Knight => FodderContent.CreateKnight(),
                RobotKind.Boar => FodderContent.CreateBoar(),
                RobotKind.Hawk => FodderContent.CreateHawk(),
                RobotKind.Striker => CreateStriker(),
                _ => null
            };
        }

        public static EnemyData CreateStriker()
        {
            var data = ScriptableObject.CreateInstance<EnemyData>();
            data.name = "EnemyData_R1_Striker";
            data.id = "r1_striker";
            data.displayName = "R-1 Striker";
            data.kind = RobotKind.Striker;
            data.maxHp = 40f;
            data.maxPosture = 40f;
            data.approachSpeed = 3.5f;
            data.circleSpeed = 2f;
            data.preferredMinDistance = 1.8f;
            data.preferredMaxDistance = 2.2f;
            data.circleMinDistance = 4f;
            data.circleMaxDistance = 5f;
            data.scrap = 8;
            data.moves = new[]
            {
                Move("slash_string", "Slash string", 0f, 2.2f, 1f, 120, 1, false,
                    Hit("slash_1", 48, 6, 0, true, 8f, 12f, EnemyHitShape.Arc, 2.4f, 100f, 0.6f),
                    Hit("slash_2", 30, 6, 48, true, 10f, 16f, EnemyHitShape.Arc, 2.4f, 100f, 0.4f)),
                Move("delayed_cut", "Delayed cut", 0f, 2.6f, 0.6f, 240, 2, false,
                    Hit("delayed_cut", 60, 8, 60, true, 12f, 20f, EnemyHitShape.Arc, 2.6f, 80f, 0f)),
                Move("low_sweep", "Low sweep", 0f, 2.5f, 0.5f, 300, 2, true,
                    Hit("low_sweep", 48, 10, 54, false, 12f, 20f, EnemyHitShape.Circle, 2.5f, 360f, 0f, 0f, 0.6f))
            };
            return data;
        }

        public static EnemyData CreateLancer()
        {
            var data = ScriptableObject.CreateInstance<EnemyData>();
            data.name = "EnemyData_R2_Lancer";
            data.id = "r2_lancer";
            data.displayName = "R-2 Lancer";
            data.kind = RobotKind.Lancer;
            data.maxHp = 50f;
            data.maxPosture = 50f;
            data.approachSpeed = 4.8f;
            data.circleSpeed = 2.8f;
            data.preferredMinDistance = 3f;
            data.preferredMaxDistance = 4f;
            data.circleMinDistance = 4.5f;
            data.circleMaxDistance = 6f;
            data.scrap = 10;
            data.moves = new[]
            {
                Move("long_thrust", "Long thrust", 0f, 4f, 1f, 120, 3, false,
                    Hit("long_thrust", 42, 6, 42, true, 10f, 16f, EnemyHitShape.Line, 4f, 0f, 0f, 0f, 2f, 1f)),
                Move("lunging_stab", "Lunging stab", 0f, 6f, 0.7f, 240, 3, true,
                    Hit("lunging_stab", 48, 12, 60, false, 16f, 24f, EnemyHitShape.Line, 6f, 0f, 6f, 0f, 2f, 1.4f)),
                Move("spear_sweep", "Spear sweep", 0f, 3.5f, 0.4f, 300, 3, true,
                    Hit("spear_sweep", 54, 10, 54, false, 14f, 20f, EnemyHitShape.Circle, 3.5f, 360f, 0f, 0f, 0.6f))
            };
            return data;
        }

        public static EnemyData CreateGunner()
        {
            var data = ScriptableObject.CreateInstance<EnemyData>();
            data.name = "EnemyData_R3_Gunner";
            data.id = "r3_gunner";
            data.displayName = "R-3 Gunner";
            data.kind = RobotKind.Gunner;
            data.maxHp = 30f;
            data.maxPosture = 30f;
            data.approachSpeed = 3.8f;
            data.circleSpeed = 2.5f;
            data.preferredMinDistance = 8f;
            data.preferredMaxDistance = 12f;
            data.circleMinDistance = 8f;
            data.circleMaxDistance = 12f;
            data.scrap = 10;
            data.moves = new[]
            {
                Move("aimed_shot", "Aimed shot", 3f, 20f, 1f, 90, 2, false,
                    Projectile("aimed_shot", 60, 1, 36, 8f, 12f)),
                Move("twin_shot", "Twin shot", 3f, 20f, 0.5f, 180, 3, false,
                    Projectile("twin_1", 48, 1, 0, 6f, 10f),
                    Projectile("twin_2", 35, 1, 48, 6f, 10f)),
                Move("carbine_shove", "Carbine shove", 0f, 2f, 0.8f, 150, 2, false,
                    Hit("carbine_shove", 36, 6, 42, true, 6f, 10f, EnemyHitShape.Arc, 2f, 90f, 0f))
            };
            return data;
        }

        static EnemyMoveData Move(string id, string name, float min, float max, float weight, int cooldown, int fight, bool red, params EnemyHitData[] hits)
        {
            return new EnemyMoveData
            {
                id = id,
                displayName = name,
                minRange = min,
                maxRange = max,
                weight = weight,
                cooldownFrames = cooldown,
                enabledFromFight = fight,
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

        static EnemyHitData Projectile(string id, int startup, int active, int recovery, float damage, float posture)
        {
            var hit = Hit(id, startup, active, recovery, true, damage, posture, EnemyHitShape.Projectile, 20f, 0f, 0f);
            hit.projectileSpeed = 12f;
            hit.projectileLifetime = 2f;
            return hit;
        }
    }
}
