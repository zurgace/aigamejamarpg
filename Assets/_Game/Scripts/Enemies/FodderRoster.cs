using System.Collections.Generic;
using Game.Data;
using Game.Flow;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Hallway squad substitutions. Slot IDs stay the same so kills and scrap stay stable.
    /// Jump-quest Spider stays disabled.
    /// </summary>
    public static class FodderRoster
    {
        public static bool DogEnabled = true;
        public static bool BearEnabled = true;
        public static bool SpiderEnabled = true;
        public static bool KnightEnabled = true;
        public static bool JumpQuestSpiderEnabled = false;

        static readonly HashSet<string> Seen = new HashSet<string>();
        static readonly HashSet<string> DisabledSlots = new HashSet<string>();

        public static void ResetRun()
        {
            Seen.Clear();
        }

        public static void DisableSlot(string slotId)
        {
            if (!string.IsNullOrEmpty(slotId))
                DisabledSlots.Add(slotId);
        }

        public static bool Enabled(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => DogEnabled,
                RobotKind.Bear => BearEnabled,
                RobotKind.Spider => SpiderEnabled,
                RobotKind.Knight => KnightEnabled,
                _ => true
            };
        }

        public static void Apply(string squadId, SquadWave[] waves)
        {
            if (waves == null || JumpQuestBlocked(squadId))
                return;

            foreach (var wave in waves)
            {
                if (wave?.slots == null)
                    continue;
                foreach (var slot in wave.slots)
                    ApplySlot(slot);
            }
        }

        public static int ClearBonus(string squadId, int current)
        {
            if (BuildProfile.Target && squadId == "S2_S1" && DogEnabled && !DisabledSlots.Contains(TargetDogSlot()))
                return 12;
            if (BuildProfile.Target && squadId == "S2_S1" && (!DogEnabled || DisabledSlots.Contains(TargetDogSlot())))
                return 10;
            return current;
        }

        public static bool ConsumeIntro(RobotKind kind)
        {
            string key = kind.ToString();
            if (Seen.Contains(key))
                return false;
            Seen.Add(key);
            return true;
        }

        public static string Hint(RobotKind kind)
        {
            return kind switch
            {
                RobotKind.Dog => "Dog: face it and parry its white bites and pounce.",
                RobotKind.Bear => "Armoured front: circle behind it, use Heavy, or parry.",
                RobotKind.Spider => "Spider on the wall: parry its white bolt. It drops to the floor afterwards.",
                RobotKind.Knight => "Shield: parry to open its guard, use Heavy, or strike from the side.",
                _ => null
            };
        }

        public static bool LowRushAllowed()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            return scene == GameFlow.Sector3Scene
                || scene == GameFlow.Sector3ArenaScene
                || scene == GameFlow.Sector4Scene
                || scene == GameFlow.FinalScene;
        }

        static void ApplySlot(SquadSlot slot)
        {
            if (slot == null || string.IsNullOrEmpty(slot.slotId))
                return;
            if (!slot.originalRecorded)
            {
                slot.originalKind = slot.kind;
                slot.originalRecorded = true;
            }

            RobotKind next = Replacement(slot.slotId, slot.originalKind);
            if (!FodderContent.IsFodder(next))
                return;
            if (!Enabled(next) || DisabledSlots.Contains(slot.slotId))
            {
                slot.kind = slot.originalKind;
                return;
            }

            slot.kind = next;
        }

        static RobotKind Replacement(string slotId, RobotKind original)
        {
            // Placed MVP slots. Target IDs apply only when that slot exists with the expected original kind.
            if (original == RobotKind.Striker)
            {
                return slotId switch
                {
                    "S2_S1_Striker_C" => RobotKind.Dog,
                    "S2_S2_Striker_A" => RobotKind.Bear,
                    "S3_S2_Striker_B" => RobotKind.Knight,
                    "S3_S3_Striker_B" => RobotKind.Dog,
                    "S3_S3_Striker_E" => RobotKind.Knight,
                    "S4_S1_Striker_B" => RobotKind.Dog,
                    "S4_S2_Striker_C" => RobotKind.Knight,
                    "S4_S3_Striker_B" => RobotKind.Bear,
                    "FINAL_S1_Striker_C" => RobotKind.Bear,
                    "FINAL_S2_Striker_C" => RobotKind.Dog,
                    _ => original
                };
            }

            if (original == RobotKind.Gunner)
            {
                return slotId switch
                {
                    "S3_S1_Gunner_A" => RobotKind.Spider,
                    "S4_S1_Gunner_B" => RobotKind.Spider,
                    "S4_S3_Gunner_B" => RobotKind.Spider,
                    "FINAL_S2_Gunner_A" => RobotKind.Spider,
                    "S2_S3_Gunner_A" => RobotKind.Bear,
                    _ => original
                };
            }

            if (original == RobotKind.Lancer)
            {
                return slotId switch
                {
                    "S2_S1_Lancer_B" => RobotKind.Dog,
                    "S4_S1_Lancer_A" => RobotKind.Spider,
                    "S4_S2_Lancer_A" => RobotKind.Bear,
                    "FINAL_S1_Lancer_A" => RobotKind.Spider,
                    _ => original
                };
            }

            return original;
        }

        static string TargetDogSlot() => "S2_S1_Lancer_B";

        static bool JumpQuestBlocked(string squadId)
        {
            if (string.IsNullOrEmpty(squadId))
                return true;
            return squadId.IndexOf("JQ", System.StringComparison.OrdinalIgnoreCase) >= 0
                || squadId.IndexOf("Jump", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
