using UnityEngine;

namespace Game.Data
{
    public enum RobotKind
    {
        Striker = 0,
        Lancer = 1,
        Gunner = 2,
        Dog = 3,
        Bear = 4,
        Spider = 5,
        Knight = 6,
        Boar = 7,
        Hawk = 8
    }

    public enum EnemyHitShape
    {
        Arc = 0,
        Line = 1,
        Circle = 2,
        Projectile = 3
    }

    [System.Serializable]
    public class EnemyHitData
    {
        public string id;
        public int startupFrames = 48;
        public int activeFrames = 6;
        public int recoveryFrames = 48;
        public bool parryable = true;
        public float damage = 8f;
        public float postureDamage = 12f;
        public EnemyHitShape shape = EnemyHitShape.Arc;
        public float range = 2.4f;
        public float arcDegrees = 100f;
        public float width = 1f;
        public float heightMin;
        public float heightMax = 2f;
        public float forwardStep;
        public float projectileSpeed = 12f;
        public float projectileLifetime = 2f;
    }

    [System.Serializable]
    public class EnemyMoveData
    {
        public string id;
        public string displayName;
        public float minRange;
        public float maxRange = 2.2f;
        public float weight = 1f;
        public int cooldownFrames = 120;
        public int enabledFromFight = 1;
        public int lockBeforeActiveFrames = 12;
        public bool red;
        public EnemyHitData[] hits;
    }

    [CreateAssetMenu(menuName = "Game/Enemy Data", fileName = "EnemyData_R1_Striker")]
    public class EnemyData : ScriptableObject
    {
        public string id = "r1_striker";
        public string displayName = "R-1 Striker";
        public RobotKind kind = RobotKind.Striker;
        public float maxHp = 40f;
        public float maxPosture = 40f;
        public float postureRegenPerSecond = 8f;
        public float postureRegenDelay = 2f;
        public float brokenDuration = 3f;
        public float approachSpeed = 3.5f;
        public float circleSpeed = 2f;
        public float turnSpeed = 420f;
        public float aggroRange = 25f;
        public float preferredMinDistance = 1.8f;
        public float preferredMaxDistance = 2.2f;
        public float circleMinDistance = 4f;
        public float circleMaxDistance = 5f;
        public float separation = 2f;
        public int flinchFrames = 12;
        public int flinchImmunityFrames = 60;
        public bool canCloak;
        public float cloakDuration = 3f;
        public int revealFrames = 24;
        public float cloakCooldown = 6f;
        public int scrap = 8;
        public float refillChance = 0.25f;
        public EnemyMoveData[] moves;
    }
}
