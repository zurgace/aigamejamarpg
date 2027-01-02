using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Replaces the Striker, Lancer and Gunner capsule mesh with the placeholder rig.
    /// The capsule collider stays on the gameplay root.
    /// </summary>
    public static class RobotSquadVisual
    {
        static RobotModelCatalog _catalog;

        public static bool Attach(GameObject root, RobotKind kind)
        {
            if (root == null)
                return false;
            if (_catalog == null)
                _catalog = Resources.Load<RobotModelCatalog>("RobotModels");
            if (_catalog == null)
                return false;
            GameObject prefab = _catalog.Find(kind);
            if (prefab == null)
                return false;

            var visual = Object.Instantiate(prefab, root.transform);
            visual.name = kind + "Model";
            visual.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            visual.transform.localRotation = Quaternion.identity;
            visual.layer = root.layer;
            foreach (var col in visual.GetComponentsInChildren<Collider>())
                col.enabled = false;
            Material material = _catalog.FindMaterial(kind);
            foreach (var renderer in visual.GetComponentsInChildren<Renderer>())
            {
                renderer.gameObject.layer = root.layer;
                if (material != null)
                    renderer.sharedMaterial = material;
            }
            var robot = root.GetComponent<SquadRobot>();
            var driver = RobotRigDriver.Attach(visual, root.transform, robot, kind);
            RobotLoadout.Attach(robot, visual, driver, kind);
            var capsuleRenderer = root.GetComponent<Renderer>();
            if (capsuleRenderer != null)
                capsuleRenderer.enabled = false;
            return true;
        }
    }
}
