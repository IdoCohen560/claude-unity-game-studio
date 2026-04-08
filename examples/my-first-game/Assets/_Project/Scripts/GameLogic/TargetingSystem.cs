using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Target selection for towers. 5 targeting modes.
    /// Direct port of combat.ts pickTarget.
    /// </summary>
    public static class TargetingSystem
    {
        /// <summary>
        /// Pick the best target for a tower based on its targeting mode.
        /// Returns null if no valid target in range.
        /// </summary>
        public static EnemyState PickTarget(
            float towerX, float towerY, float range,
            List<EnemyState> enemies, TargetMode mode,
            Dictionary<string, Vector2> posCache)
        {
            EnemyState best = null;
            float bestScore = float.MinValue;
            float rangeSq = range * range;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];

                // Skip phasing enemies
                if (StatusEffectSystem.HasStatus(enemy, StatusType.Phasing))
                    continue;

                if (!posCache.TryGetValue(enemy.Id, out var pos))
                    continue;

                float dx = pos.x - towerX;
                float dy = pos.y - towerY;
                float distSq = dx * dx + dy * dy;

                if (distSq > rangeSq)
                    continue;

                float score = mode switch
                {
                    TargetMode.Nearest => -distSq,
                    TargetMode.Furthest => enemy.Dist,
                    TargetMode.Weakest => -enemy.Hp,
                    TargetMode.Strongest => enemy.Hp,
                    TargetMode.Fastest => enemy.BaseSpeed,
                    _ => -distSq
                };

                if (score > bestScore)
                {
                    bestScore = score;
                    best = enemy;
                }
            }

            return best;
        }

        /// <summary>
        /// Find nearest unchained enemy for chain lightning.
        /// </summary>
        public static EnemyState FindChainTarget(
            float x, float y, float range,
            List<EnemyState> enemies, HashSet<string> exclude,
            Dictionary<string, Vector2> posCache)
        {
            EnemyState best = null;
            float bestDistSq = range * range;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (exclude.Contains(enemy.Id)) continue;
                if (StatusEffectSystem.HasStatus(enemy, StatusType.Phasing)) continue;

                if (!posCache.TryGetValue(enemy.Id, out var pos))
                    continue;

                float dx = pos.x - x;
                float dy = pos.y - y;
                float distSq = dx * dx + dy * dy;

                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = enemy;
                }
            }

            return best;
        }

        /// <summary>Cycle to next target mode.</summary>
        public static TargetMode CycleMode(TargetMode current)
        {
            return current switch
            {
                TargetMode.Nearest => TargetMode.Furthest,
                TargetMode.Furthest => TargetMode.Weakest,
                TargetMode.Weakest => TargetMode.Strongest,
                TargetMode.Strongest => TargetMode.Fastest,
                TargetMode.Fastest => TargetMode.Nearest,
                _ => TargetMode.Nearest
            };
        }
    }
}
