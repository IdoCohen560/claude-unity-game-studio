using System.Collections.Generic;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Tower merge logic: 3 towers of same kind + tier → 1 of tier+1.
    /// </summary>
    public static class MergeSystem
    {
        /// <summary>
        /// Attempt to merge 3 bench items of the same kind and tier.
        /// Returns true if merge was successful.
        /// </summary>
        public static bool TryMerge(List<BenchItem> bench, string towerKind, int tier, ref int nextId)
        {
            if (tier >= Constants.MAX_TIER)
                return false;

            // Find 3 matching items
            var matches = new List<int>();
            for (int i = 0; i < bench.Count; i++)
            {
                if (bench[i].TowerKind == towerKind && bench[i].Tier == tier)
                {
                    matches.Add(i);
                    if (matches.Count >= 3) break;
                }
            }

            if (matches.Count < 3)
                return false;

            // Remove from highest index first to avoid shifting
            matches.Sort((a, b) => b.CompareTo(a));
            foreach (int idx in matches)
                bench.RemoveAt(idx);

            // Add merged result
            bench.Add(new BenchItem
            {
                Id = $"t{nextId++}",
                TowerKind = towerKind,
                Tier = tier + 1
            });

            return true;
        }

        /// <summary>
        /// Check if a merge is available for any kind/tier combo.
        /// </summary>
        public static bool CanMergeAny(List<BenchItem> bench)
        {
            var counts = new Dictionary<string, int>();
            foreach (var item in bench)
            {
                if (item.Tier >= Constants.MAX_TIER) continue;
                string key = $"{item.TowerKind}:{item.Tier}";
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
                if (count + 1 >= 3) return true;
            }
            return false;
        }

        /// <summary>
        /// Get tier scaling multipliers.
        /// </summary>
        public static float DamageMultiplier(int tier)
        {
            return Mathf.Pow(Constants.TIER_DAMAGE_BASE, tier - 1);
        }

        public static float RangeMultiplier(int tier)
        {
            return 1f + (tier - 1) * Constants.TIER_RANGE_PER_LEVEL;
        }

        public static float FireRateMultiplier(int tier)
        {
            return 1f + (tier - 1) * Constants.TIER_FIRE_RATE_PER_LEVEL;
        }

        private static float Mathf_Pow(float b, int exp)
        {
            float result = 1f;
            for (int i = 0; i < exp; i++) result *= b;
            return result;
        }
    }
}
