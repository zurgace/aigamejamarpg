using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Loads a committed kit FBX and enables its authored collision mesh.
    /// </summary>
    public static class StructureKit
    {
        public static GameObject Place(string assetPath, Vector3 position, float yaw = 0f, bool collide = true)
        {
            GameObject prefab = Load(assetPath);
            GameObject go;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
                go.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
                PrepareColliders(go, collide);
            }
            else
            {
                go = GreyboxPlay.Box(System.IO.Path.GetFileNameWithoutExtension(assetPath), position + Vector3.down * 0.25f, new Vector3(6f, 0.5f, 6f), new Color(0.4f, 0.42f, 0.46f));
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            return go;
        }

        static GameObject Load(string assetPath)
        {
            var assetDatabase = System.Type.GetType("UnityEditor.AssetDatabase, UnityEditor");
            if (assetDatabase == null)
                return null;
            var method = assetDatabase.GetMethod("LoadAssetAtPath", new[] { typeof(string), typeof(System.Type) });
            return method?.Invoke(null, new object[] { assetPath, typeof(GameObject) }) as GameObject;
        }

        public static void PrepareColliders(GameObject root, bool collide)
        {
            bool foundCol = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                bool col = filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!col)
                    continue;
                foundCol = true;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
                if (!collide)
                    continue;
                var meshCollider = filter.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
            if (!foundCol && collide && root.GetComponentInChildren<Collider>() == null)
            {
                foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
                {
                    var meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                    meshCollider.sharedMesh = filter.sharedMesh;
                }
            }
        }
    }
}
