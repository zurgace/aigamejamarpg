using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Girl Data", fileName = "Lian")]
    public class GirlData : ScriptableObject
    {
        public string id = "G1";
        public int order = 1;
        public string displayName = "Lian";
        public FightingStyle style = FightingStyle.Duelist;
        public Color palettePrimary = new Color(0.72f, 0.12f, 0.16f);
        public Color paletteAccent = new Color(0.72f, 0.52f, 0.22f);
        public string kidnapping = "Take {chosen} below. I'll make sure nobody follows.";
        public string bossIntro = "You came all this way for {chosen}. Show me your discipline.";
        public string phaseChange = "Keep your guard up. I won't ask twice.";
        public string defeat = "Go on. But ask her how she knew you'd win.";
        public string gearId = "";
        public string gearSocket = "SignatureGear";
        public string gearTearReaction = "";
        public Color plugSuitColor = new Color(0.18f, 0.20f, 0.24f);
        public bool overridesGameplayTimings = false;
    }
}
