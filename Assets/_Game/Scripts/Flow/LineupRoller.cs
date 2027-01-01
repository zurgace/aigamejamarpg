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
                // Only Lian is built for Sector 1. Keep the draw call, then fight Lian.
                if (sector.id == "sector1")
                    chosen = "G1";
                if (result.bossIds.Contains(chosen))
                    throw new InvalidOperationException("Duplicate boss: " + chosen);

                result.sectorIds.Add(sector.id);
                result.bossIds.Add(chosen);
            }

            result.operatorIds = girls
                .Where(g => g.id != pickedId && !result.bossIds.Contains(g.id))
                .Select(g => g.id)
                .ToList();
            return result;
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
