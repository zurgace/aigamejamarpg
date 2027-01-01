using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Runtime references to the project's tuning and greybox materials.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Game Assets", fileName = "GameAssets")]
    public class GameAssets : ScriptableObject
    {
        public CombatTuning combatTuning;
        public MovementTuning movementTuning;
        public Material floorMaterial;
        public Material wallMaterial;
        public Material playerMaterial;

        static GameAssets _cached;

        public static GameAssets Load()
        {
            if (_cached == null)
                _cached = Resources.Load<GameAssets>("GameAssets");
            return _cached;
        }

        public static CombatTuning Combat()
        {
            var assets = Load();
            if (assets != null && assets.combatTuning != null)
                return Instantiate(assets.combatTuning);
            return CreateInstance<CombatTuning>();
        }

        public static MovementTuning Movement()
        {
            var assets = Load();
            if (assets != null && assets.movementTuning != null)
                return Instantiate(assets.movementTuning);
            return CreateInstance<MovementTuning>();
        }

        public static Material Floor()
        {
            var assets = Load();
            return assets != null ? assets.floorMaterial : null;
        }
    }
}
