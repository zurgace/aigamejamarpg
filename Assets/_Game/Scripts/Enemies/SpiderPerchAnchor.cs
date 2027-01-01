using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Authored hallway perch for a Spider. Floor landing is a safe point on the same deck.
    /// </summary>
    public class SpiderPerchAnchor : MonoBehaviour
    {
        public Vector3 floorLanding;
        public float floorY;

        public static SpiderPerchAnchor Create(string name, Vector3 perch, Vector3 landing, float floorY)
        {
            var go = new GameObject(name);
            go.transform.position = perch;
            var anchor = go.AddComponent<SpiderPerchAnchor>();
            anchor.floorLanding = landing;
            anchor.floorY = floorY;
            return anchor;
        }
    }
}
