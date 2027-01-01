using Game.Player;
using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// Six protagonist hair swatches from GDD v0.5.9 §2.1. Stored in settings and run state.
    /// </summary>
    public static class HairPalette
    {
        public const string PrefsKey = "hero.hair";

        public static readonly string[] Names =
        {
            "Black", "Brown", "Blonde", "Silver-white", "Red", "Blue"
        };

        public static readonly Color[] Colors =
        {
            Hex(0x313035),
            Hex(0x583D2C),
            Hex(0xD1AE80),
            Hex(0xCDCCCF),
            Hex(0x93342F),
            Hex(0x40547B)
        };

        public static int Load()
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(PrefsKey, 0), 0, Colors.Length - 1);
        }

        public static void Save(int index)
        {
            index = Mathf.Clamp(index, 0, Colors.Length - 1);
            PlayerPrefs.SetInt(PrefsKey, index);
            PlayerPrefs.Save();
            RunState.Ensure().SetHairIndex(index);
            HeroLook.ApplyAll();
        }

        public static Color Current => Colors[Load()];

        static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
        }
    }
}
