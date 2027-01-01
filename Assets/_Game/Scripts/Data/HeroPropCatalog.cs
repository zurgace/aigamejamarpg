using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Hero Prop Catalog", fileName = "HeroProps")]
    public class HeroPropCatalog : ScriptableObject
    {
        public GameObject[] props;

        public GameObject Find(string propName)
        {
            if (props == null)
                return null;
            foreach (var prop in props)
            {
                if (prop != null && prop.name == propName)
                    return prop;
            }
            return null;
        }
    }
}
