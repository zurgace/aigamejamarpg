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
    }
}
