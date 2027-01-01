namespace Game.Flow
{
    /// <summary>
    /// Fixed slot chains. The boss is the first girl in the chain who is not the picked waifu.
    /// </summary>
    public static class BossSlotResolver
    {
        public static readonly string[] Slot1 = { "G1", "G5", "G8" };
        public static readonly string[] Slot2 = { "G6", "G2", "G4" };
        public static readonly string[] Slot3 = { "G3", "G7" };

        public static bool RheaAvailable = true;
        public static bool NoaAvailable;

        public static string Resolve(string sectorId, string pickedId)
        {
            string[] chain = sectorId == "sector1" ? Slot1
                : sectorId == "sector2" ? Slot2
                : sectorId == "sector3" ? Slot3
                : null;
            if (chain == null)
                return null;
            foreach (var id in chain)
            {
                if (id == pickedId)
                    continue;
                if (sectorId == "sector2" && id == "G2" && !RheaAvailable)
                    continue;
                if (sectorId == "sector2" && id == "G4" && !NoaAvailable)
                    continue;
                return id;
            }
            foreach (var id in chain)
            {
                if (id != pickedId)
                    return id;
            }
            return null;
        }
    }
}
