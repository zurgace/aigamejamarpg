using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Robot Models", fileName = "RobotModels")]
    public class RobotModelCatalog : ScriptableObject
    {
        public GameObject striker;
        public GameObject lancer;
        public GameObject gunner;
        public Material strikerMaterial;
        public Material lancerMaterial;
        public Material gunnerMaterial;
        public Material propMaterial;
        public Material glowMaterial;
        public Material cloakMaterial;

        public GameObject Find(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Striker => striker,
                RobotKind.Lancer => lancer,
                RobotKind.Gunner => gunner,
                _ => null
            };
        }

        public Material FindMaterial(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Striker => strikerMaterial,
                RobotKind.Lancer => lancerMaterial,
                RobotKind.Gunner => gunnerMaterial,
                _ => null
            };
        }
    }
}
