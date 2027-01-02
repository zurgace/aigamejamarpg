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
        public static bool BoarEnabled = true;
        public static bool HawkEnabled = true;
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
                RobotKind.Boar => BoarEnabled,
                RobotKind.Hawk => HawkEnabled,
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
            if (squadId == "FINAL_P1" || squadId == "FINAL_P2")
                return 0;
            if (BuildProfile.Target && squadId == "S2_S1" && DogEnabled && !DisabledSlots.Contains("S2_S1_Lancer_B"))
                return current == 10 ? 12 : current;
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
                RobotKind.Boar => "Boar: parry its white first pass to stop the return.",
                RobotKind.Hawk => "Hawk: parry or dodge its dive, then strike while it is on the floor.",
                _ => null
            };
        }

        public static bool LowRushAllowed()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            return scene == GameFlow.Sector3Scene
                || scene == GameFlow.Sector3ArenaScene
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

            RobotKind patrol = FinalPatrol(slot.slotId, slot.originalKind);
            if (patrol != slot.originalKind)
            {
                if (FodderContent.IsFodder(patrol) && (!Enabled(patrol) || DisabledSlots.Contains(slot.slotId)))
                    patrol = slot.originalKind;
                slot.kind = patrol;
                return;
            }

            RobotKind v075 = BuildProfile.Target
                ? TargetV075(slot.slotId, slot.originalKind)
                : MvpV075(slot.slotId, slot.originalKind);
            if (FodderContent.IsFodder(v075) && (!Enabled(v075) || DisabledSlots.Contains(slot.slotId)))
                v075 = slot.originalKind;

            RobotKind next = BuildProfile.Target
                ? TargetV076(slot.slotId, v075)
                : MvpV076(slot.slotId, v075);
            if ((next == RobotKind.Boar || next == RobotKind.Hawk) && (!Enabled(next) || DisabledSlots.Contains(slot.slotId)))
                next = v075;

            slot.kind = next;
        }

        static RobotKind FinalPatrol(string slotId, RobotKind original)
        {
            return slotId switch
            {
                "FINAL_P1_Striker_A" => RobotKind.Dog,
                "FINAL_P1_Gunner_B" => RobotKind.Spider,
                "FINAL_P1_Striker_E" => RobotKind.Knight,
                "FINAL_P1_Striker_F" => RobotKind.Dog,
                "FINAL_P2_Striker_A" => RobotKind.Bear,
                "FINAL_P2_Striker_B" => RobotKind.Dog,
                "FINAL_P2_Striker_E" => RobotKind.Boar,
                "FINAL_P2_Striker_F" => RobotKind.Hawk,
                "FINAL_P2_Striker_G" => RobotKind.Dog,
                _ => original
            };
        }

        static RobotKind MvpV075(string slotId, RobotKind original)
        {
            return slotId switch
            {
                "S2_S1_Striker_C" => RobotKind.Dog,
                "S2_S2_Striker_A" => RobotKind.Bear,
                "S3_S1_Gunner_A" => RobotKind.Spider,
                "S3_S2_Striker_B" => RobotKind.Knight,
                "S3_S3_Striker_B" => RobotKind.Dog,
                "S3_S3_Striker_E" => RobotKind.Knight,
                "FINAL_S1_Striker_C" => RobotKind.Bear,
                "FINAL_S2_Gunner_A" => RobotKind.Spider,
                "FINAL_S2_Striker_C" => RobotKind.Dog,
                _ => original
            };
        }

        static RobotKind TargetV075(string slotId, RobotKind original)
        {
            // Target wave lists are not built separately yet. These IDs are the real slots in the current builders.
            return slotId switch
            {
                "S2_S1_Lancer_B" => RobotKind.Dog,
                "S2_S1_Striker_C" => original == RobotKind.Lancer ? RobotKind.Dog : original,
                "S2_S3_Gunner_A" => RobotKind.Bear,
                "S3_S2_Striker_C" => RobotKind.Dog,
                "S3_S3_Striker_B" => RobotKind.Dog,
                "S3_S3_Striker_E" => RobotKind.Knight,
                "FINAL_S1_Lancer_A" => RobotKind.Spider,
                "FINAL_S1_Striker_C" => RobotKind.Dog,
                "FINAL_S1_Gunner_A" => RobotKind.Spider,
                "FINAL_S2_Striker_B" => RobotKind.Knight,
                _ => original
            };
        }

        static RobotKind MvpV076(string slotId, RobotKind current)
        {
            return slotId switch
            {
                "S3_S3_Striker_A" => RobotKind.Boar,
                "S3_S3_Striker_D" => RobotKind.Hawk,
                "FINAL_S1_Striker_D" => RobotKind.Boar,
                "FINAL_S2_Striker_A" => RobotKind.Hawk,
                _ => current
            };
        }

        static RobotKind TargetV076(string slotId, RobotKind current)
        {
            // Coordinator: both introductions are S3-S3 waves 1 and 2.
            // Brief Target S4 and final IDs exist on the current builders.
            return slotId switch
            {
                "S3_S3_Striker_A" => RobotKind.Boar,
                "S3_S3_Striker_D" => RobotKind.Hawk,
                "FINAL_S1_Striker_B" => RobotKind.Hawk,
                "FINAL_S2_Striker_A" => RobotKind.Boar,
                _ => current
            };
        }

        static bool JumpQuestBlocked(string squadId)
        {
            if (string.IsNullOrEmpty(squadId))
                return true;
            return squadId.IndexOf("JQ", System.StringComparison.OrdinalIgnoreCase) >= 0
                || squadId.IndexOf("Jump", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
