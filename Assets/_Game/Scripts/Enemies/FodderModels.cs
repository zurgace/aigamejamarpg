using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Loads placeholder fodder rigs from a Resources catalog so player builds do not need the Editor.
    /// </summary>
    public static class FodderModels
    {
        static FodderModelCatalog _catalog;

        public static readonly RobotKind[] Kinds =
        {
            RobotKind.Dog, RobotKind.Bear, RobotKind.Spider, RobotKind.Knight, RobotKind.Boar, RobotKind.Hawk
        };

        public static GameObject Load(RobotKind kind)
        {
            if (_catalog == null)
                _catalog = Resources.Load<FodderModelCatalog>("FodderModels");
            return _catalog != null ? _catalog.Find(kind) : null;
        }

        public static Material LoadMaterial(RobotKind kind)
        {
            if (_catalog == null)
                _catalog = Resources.Load<FodderModelCatalog>("FodderModels");
            return _catalog != null ? _catalog.FindMaterial(kind) : null;
        }
    }
}
