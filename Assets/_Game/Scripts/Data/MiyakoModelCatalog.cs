using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Runtime references for Miyako's healer model. Loaded from Resources so player builds never use AssetDatabase.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Miyako Models", fileName = "MiyakoModels")]
    public class MiyakoModelCatalog : ScriptableObject
    {
        public GameObject outfit;
        public GameObject staff;
    }
}
