using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Sector 2 Kit", fileName = "Sector2Kit")]
    public class Sector2KitCatalog : ScriptableObject
    {
        public GameObject[] pieces;

        public GameObject Find(string pieceName)
        {
            if (pieces == null)
                return null;
            foreach (var piece in pieces)
            {
                if (piece != null && piece.name == pieceName)
                    return piece;
            }
            return null;
        }
    }
}
