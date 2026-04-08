using System.Collections.Generic;
using RodentDefense.Core;
using RodentDefense.Data;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Aggregates active modifier effects into derived multipliers.
    /// Direct port of modifiers.ts aggregateModifiers.
    /// </summary>
    public static class ModifierAggregator
    {
        public static AggregatedModifiers Aggregate(List<string> activeModifierIds, GameDatabase db)
        {
            var agg = new AggregatedModifiers();

            foreach (var id in activeModifierIds)
            {
                var mod = db.GetModifier(id);
                if (mod == null) continue;

                // Multiplicative stacking for tower/enemy multipliers
                agg.TowerDamageMul += mod.TowerDamageMul;
                agg.TowerFireRateMul += mod.TowerFireRateMul;
                agg.TowerRangeMul += mod.TowerRangeMul;
                agg.TowerSpeedMul += mod.TowerSpeedMul;
                agg.EnemyHpMul += mod.EnemyHpMul;
                agg.EnemySpeedMul += mod.EnemySpeedMul;

                // Additive stacking
                agg.CritChance += mod.CritChance;
                agg.GoldPerKillBonus += mod.GoldPerKillBonus;
                agg.GoldInterest += mod.GoldInterest;
                agg.EntropyPerKill += mod.EntropyPerKill;
                agg.SummonRareBonus += mod.SummonRareBonus;
                agg.ShopDiscount += mod.ShopDiscount;
                agg.ExtraSlots += mod.ExtraSlots;
                agg.ExtraBench += mod.ExtraBench;

                // Resistance stacking: 1 - (1-r1)*(1-r2)
                if (mod.LeakDamageReduction > 0)
                {
                    agg.LeakDamageReduction = 1f - (1f - agg.LeakDamageReduction) * (1f - mod.LeakDamageReduction);
                }
            }

            return agg;
        }

        /// <summary>
        /// Attach derived multipliers to create full game state.
        /// </summary>
        public static GameStateWithDerived AttachDerived(
            SerializedGameState raw, GameDatabase db)
        {
            var agg = Aggregate(raw.ActiveModifierIds, db);
            var diff = db.GetDifficulty(raw.Difficulty);

            // Apply difficulty multipliers
            agg.EnemyHpMul *= diff?.EnemyHpMul ?? 1f;
            agg.EnemySpeedMul *= diff?.EnemySpeedMul ?? 1f;
            agg.SummonRareBonus += raw.NextSummonRareBonus;

            return new GameStateWithDerived
            {
                Raw = raw,
                Modifiers = agg,
                SlotCount = Constants.BASE_SLOT_COUNT + agg.ExtraSlots,
                BenchMax = Constants.BENCH_MAX_BASE + agg.ExtraBench,
                GoldMul = diff?.GoldMul ?? 1f,
                XpMul = diff?.XpMul ?? 1f
            };
        }
    }
}
