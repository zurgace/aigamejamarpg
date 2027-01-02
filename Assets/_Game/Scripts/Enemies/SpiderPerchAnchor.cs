using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Authored hallway perch for a Spider. Floor landing is a safe point on the same deck.
    /// </summary>
    public class SpiderPerchAnchor : MonoBehaviour
    {
        /// <summary>Distance from an anchor to the wall behind it.</summary>
        public const float WallGap = 0.2f;

        public Vector3 floorLanding;
        public float floorY;

        /// <summary>Horizontal direction out of the wall, toward the floor landing.</summary>
        public Vector3 WallNormal()
        {
            Vector3 to = floorLanding - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.01f)
                return Vector3.zero;
            return Mathf.Abs(to.x) >= Mathf.Abs(to.z) ? new Vector3(Mathf.Sign(to.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(to.z));
        }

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
