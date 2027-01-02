using Game.Data;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Fodder Models", fileName = "FodderModels")]
    public class FodderModelCatalog : ScriptableObject
    {
        public GameObject dog;
        public GameObject bear;
        public GameObject spider;
        public GameObject knight;
        public GameObject boar;
        public GameObject hawk;
        public Material dogMaterial;
        public Material bearMaterial;
        public Material spiderMaterial;
        public Material knightMaterial;
        public Material boarMaterial;
        public Material hawkMaterial;

        public GameObject Find(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => dog,
                RobotKind.Bear => bear,
                RobotKind.Spider => spider,
                RobotKind.Knight => knight,
                RobotKind.Boar => boar,
                RobotKind.Hawk => hawk,
                _ => null
            };
        }

        public Material FindMaterial(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => dogMaterial,
                RobotKind.Bear => bearMaterial,
                RobotKind.Spider => spiderMaterial,
                RobotKind.Knight => knightMaterial,
                RobotKind.Boar => boarMaterial,
                RobotKind.Hawk => hawkMaterial,
                _ => null
            };
        }
    }
}
