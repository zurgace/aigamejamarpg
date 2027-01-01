using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Marks a straight corridor so the exploration camera can auto-frame along it.
    /// </summary>
    public class CameraCorridor : MonoBehaviour
    {
        public Vector3 direction = Vector3.forward;

        static readonly List<CameraCorridor> Active = new List<CameraCorridor>();

        void OnEnable()
        {
            if (!Active.Contains(this))
                Active.Add(this);
        }

        void OnDisable()
        {
            Active.Remove(this);
        }

        public bool Contains(Vector3 world)
        {
            var box = GetComponent<BoxCollider>();
            if (box == null)
                return false;
            Vector3 local = transform.InverseTransformPoint(world) - box.center;
            Vector3 half = box.size * 0.5f;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
        }

        public static bool TryDirection(Vector3 world, out Vector3 dir)
        {
            dir = Vector3.forward;
            for (int i = 0; i < Active.Count; i++)
            {
                var corridor = Active[i];
                if (corridor == null || !corridor.Contains(world))
                    continue;
                dir = corridor.direction.sqrMagnitude > 0.01f ? corridor.direction.normalized : Vector3.forward;
                return true;
            }
            return false;
        }

        public static void Place(string name, Vector3 center, Vector3 size, Vector3 direction)
        {
            if (GameObject.Find(name) != null)
                return;
            var go = new GameObject(name);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            var corridor = go.AddComponent<CameraCorridor>();
            corridor.direction = direction;
        }

        public static void EnsureForScene(string sceneName)
        {
            if (sceneName == "Sector1_Skybridge")
                Place("CameraCorridor_S1", new Vector3(0f, -8f, 324f), new Vector3(20f, 40f, 680f), Vector3.forward);
            else if (sceneName == "Sector2_Foundry")
                Place("CameraCorridor_S2", new Vector3(0f, -2f, 115f), new Vector3(16f, 24f, 250f), Vector3.forward);
            else if (sceneName == "Sector4_LanternWard")
                Place("CameraCorridor_S4", new Vector3(0f, -48f, 90f), new Vector3(16f, 24f, 200f), Vector3.forward);
        }
    }
}
