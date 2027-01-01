using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Flow
{
    [Serializable]
    public class RunLineup
    {
        public int rosterVersion;
        public string seed;
        public string pickedId;
        public List<string> sectorIds = new List<string>();
        public List<string> bossIds = new List<string>();
        public List<string> operatorIds = new List<string>();
    }

    /// <summary>
    /// MVP seeded draw from GDD §7.2. Sector 2 is not rolled.
    /// </summary>
    public static class LineupRoller
    {
        public static RunLineup Roll(BossRoster roster, string pickedId, uint seed)
        {
            if (roster == null || roster.girls == null)
                throw new ArgumentException("Boss roster is missing.");

            var girls = roster.girls.Where(g => g != null).OrderBy(g => g.order).ToList();
            if (!girls.Any(g => g.id == pickedId))
                throw new ArgumentException("Unknown picked girl: " + pickedId);

            var rng = new SeededRng(seed);
            var result = new RunLineup
            {
                rosterVersion = roster.rosterVersion,
                seed = seed.ToString("X8"),
                pickedId = pickedId
            };

            var sectors = roster.activeSectors ?? Array.Empty<SectorData>();
            foreach (var sector in sectors)
            {
                if (sector == null)
                    continue;
                var pool = girls.Where(g => g.style == sector.style && g.id != pickedId).ToList();
                if (pool.Count == 0)
                    throw new InvalidOperationException("No candidates for " + sector.id);

                string chosen = pool[rng.NextIndex(pool.Count)].id;
                string resolved = BossSlotResolver.Resolve(sector.id, pickedId);
                if (!string.IsNullOrEmpty(resolved))
                    chosen = resolved;
                if (result.bossIds.Contains(chosen))
                    throw new InvalidOperationException("Duplicate boss: " + chosen);

                result.sectorIds.Add(sector.id);
                result.bossIds.Add(chosen);
            }

            result.operatorIds = girls
                .Where(g => g.id != pickedId && g.id != "G9" && !result.bossIds.Contains(g.id))
                .Select(g => g.id)
                .ToList();
            OrderOperators(result);
            return result;
        }

        public static readonly string[] RosterOrder = { "G1", "G5", "G8", "G6", "G2", "G4", "G3", "G7" };

        public static void OrderOperators(RunLineup lineup)
        {
            if (lineup == null || lineup.operatorIds == null)
                return;
            lineup.operatorIds.Sort((a, b) => RosterIndex(a).CompareTo(RosterIndex(b)));
        }

        static int RosterIndex(string id)
        {
            int index = System.Array.IndexOf(RosterOrder, id);
            return index < 0 ? RosterOrder.Length : index;
        }

        static string FixedSlot(string sectorId, string pickedId, string fallback)
        {
            string[] order = sectorId == "sector1" ? new[] { "G1", "G5", "G8" }
                : sectorId == "sector2" ? new[] { "G6", "G2", "G4" }
                : sectorId == "sector3" ? new[] { "G3", "G7" }
                : null;
            if (order == null)
                return fallback;
            foreach (var id in order)
            {
                if (id != pickedId)
                    return id;
            }
            return fallback;
        }

        public static uint NewSeed()
        {
            var bytes = Guid.NewGuid().ToByteArray();
            return BitConverter.ToUInt32(bytes, 0);
        }

        sealed class SeededRng
        {
            uint _state;

            public SeededRng(uint seed)
            {
                _state = seed;
            }

            uint Next()
            {
                unchecked
                {
                    _state += 0x9E3779B9u;
                    uint z = _state;
                    z = (z ^ (z >> 16)) * 0x85EBCA6Bu;
                    z = (z ^ (z >> 13)) * 0xC2B2AE35u;
                    return z ^ (z >> 16);
                }
            }

            public int NextIndex(int count)
            {
                ulong range = 1UL << 32;
                ulong limit = range - range % (ulong)count;
                uint x;
                do { x = Next(); } while ((ulong)x >= limit);
                return (int)(x % (uint)count);
            }
        }
    }
}
