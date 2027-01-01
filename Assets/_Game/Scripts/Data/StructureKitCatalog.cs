using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Structure Kit", fileName = "StructureKit")]
    public class StructureKitCatalog : ScriptableObject
    {
        public GameObject[] pieces;

        public GameObject Find(string pieceName)
        {
            if (pieces == null || string.IsNullOrEmpty(pieceName))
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
