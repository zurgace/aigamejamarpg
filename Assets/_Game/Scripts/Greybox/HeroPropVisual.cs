using Game.Data;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Instantiates a hero prop, builds its LODGroup, and uses the _COL mesh as a collider.
    /// </summary>
    public static class HeroPropVisual
    {
        public static GameObject Place(string propName, Vector3 position, float yaw, bool solidCollider)
        {
            var catalog = Resources.Load<HeroPropCatalog>("HeroProps");
            var prefab = catalog != null ? catalog.Find(propName) : null;
            if (prefab == null)
                return null;

            var go = Object.Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
            go.name = propName;
            Setup(go, solidCollider);
            return go;
        }

        public static void HidePrinterColumn(GameObject printer)
        {
            if (printer == null)
                return;
            foreach (var renderer in printer.GetComponentsInChildren<Renderer>())
            {
                string name = renderer.name.ToLowerInvariant();
                if (name.Contains("column") || name.Contains("core") || name.Contains("cyan") || name.Contains("glow"))
                    renderer.enabled = false;
            }
        }

        static void Setup(GameObject root, bool solidCollider)
        {
            Renderer lod0 = null;
            Renderer lod1 = null;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                string name = filter.name;
                var renderer = filter.GetComponent<Renderer>();
                if (name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (renderer != null)
                        renderer.enabled = false;
                    var collider = filter.GetComponent<MeshCollider>();
                    if (collider == null)
                        collider = filter.gameObject.AddComponent<MeshCollider>();
                    collider.sharedMesh = filter.sharedMesh;
                    collider.convex = false;
                    collider.isTrigger = !solidCollider;
                    continue;
                }
                if (name.IndexOf("LOD0", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    lod0 = renderer;
                else if (name.IndexOf("LOD1", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    lod1 = renderer;
            }

            if (lod0 == null)
                return;
            var group = root.GetComponent<LODGroup>();
            if (group == null)
                group = root.AddComponent<LODGroup>();
            if (lod1 != null)
            {
                group.SetLODs(new[]
                {
                    new LOD(0.35f, new[] { lod0 }),
                    new LOD(0.08f, new[] { lod1 })
                });
            }
            else
            {
                group.SetLODs(new[] { new LOD(0.08f, new[] { lod0 }) });
            }
            group.RecalculateBounds();
        }
    }
}
