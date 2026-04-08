using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;
using RodentDefense.Data;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Main combat tick loop. Handles enemy movement, projectile updates,
    /// tower firing, damage resolution, and death/split processing.
    /// Direct port of combat.ts tickFighting.
    /// </summary>
    public static class CombatSystem
    {
        public struct FightingTickResult
        {
            public float GoldEarned;
            public int Kills;
            public List<SplitSpawn> SplitSpawns;
            public List<SummonSpawn> SummonSpawns;
        }

        public struct SplitSpawn
        {
            public float Dist;
            public float Hp;
            public float Speed;
            public string EnemyType;
            public int Count;
            public int PathIndex;
        }

        /// <summary>
        /// Execute one combat tick. This is the heart of the game.
        /// </summary>
        public static FightingTickResult TickFighting(
            SerializedGameState state,
            GameDatabase db,
            AggregatedModifiers mods,
            Vector2[][] mapPaths,
            float dt,
            float gameTime)
        {
            var result = new FightingTickResult
            {
                SplitSpawns = new List<SplitSpawn>(),
                SummonSpawns = new List<SummonSpawn>()
            };

            // 1. Tick status effects (burn, poison DoT)
            StatusEffectSystem.TickStatusEffects(state.Enemies, dt);

            // 2. Tick enemy abilities (regen, heal_aura, phase_shift, etc.)
            var summonSpawns = StatusEffectSystem.TickEnemyAbilities(state.Enemies, dt);
            result.SummonSpawns.AddRange(summonSpawns);

            // 3. Build position cache for all enemies
            var posCache = new Dictionary<string, Vector2>();
            foreach (var enemy in state.Enemies)
            {
                int pathIdx = Mathf.Clamp(enemy.PathIndex, 0, mapPaths.Length - 1);
                var pos = PathUtility.PointOnPath(mapPaths[pathIdx], enemy.Dist);
                posCache[enemy.Id] = new Vector2(pos.X, pos.Y);
            }

            // 4. Move enemies along path
            float pathLength = mapPaths.Length > 0 ? PathUtility.PathTotalLength(mapPaths[0]) : 1000f;
            for (int i = state.Enemies.Count - 1; i >= 0; i--)
            {
                var enemy = state.Enemies[i];
                float slowFactor = StatusEffectSystem.GetSlowFactor(enemy);
                float speed = enemy.BaseSpeed * slowFactor * mods.EnemySpeedMul;
                if (enemy.IsFlying) speed *= Constants.FLYING_SPEED_BONUS;

                enemy.Dist += speed * dt;

                // Update position cache
                int pIdx = Mathf.Clamp(enemy.PathIndex, 0, mapPaths.Length - 1);
                float pLen = PathUtility.PathTotalLength(mapPaths[pIdx]);

                // 5. Leak detection
                if (enemy.Dist >= pLen)
                {
                    float leakDmg = Constants.LEAK_BASE_DAMAGE * (1f - mods.LeakDamageReduction);
                    state.BaseHp -= Mathf.RoundToInt(leakDmg);
                    state.TotalLeaks++;
                    GameEvents.FireEnemyLeaked(enemy.Id);
                    GameEvents.FirePlaySfx("leak");
                    state.Enemies.RemoveAt(i);
                    continue;
                }

                // Update position cache after movement
                var newPos = PathUtility.PointOnPath(mapPaths[pIdx], enemy.Dist);
                posCache[enemy.Id] = new Vector2(newPos.X, newPos.Y);
            }

            // 6. Update projectiles
            for (int i = state.Projectiles.Count - 1; i >= 0; i--)
            {
                var proj = state.Projectiles[i];
                bool remove = UpdateProjectile(proj, state, db, mods, posCache, dt, ref result);
                if (remove)
                {
                    state.Projectiles.RemoveAt(i);
                }
            }

            // 7. Handle dead enemies (splits, pop children)
            for (int i = state.Enemies.Count - 1; i >= 0; i--)
            {
                var enemy = state.Enemies[i];
                if (enemy.Hp <= 0)
                {
                    // Kill reward
                    float goldReward = 1f + mods.GoldPerKillBonus;
                    bool goldRush = AbilitySystem.IsGoldRushActive(state.ActiveEffects, gameTime);
                    if (goldRush) goldReward *= 2f;
                    goldReward *= mods.TowerDamageMul > 0 ? 1f : 1f; // gold mul applied elsewhere
                    result.GoldEarned += goldReward;
                    result.Kills++;
                    state.TotalKills++;

                    // Entropy reward
                    state.EntropyShards += mods.EntropyPerKill;

                    if (posCache.TryGetValue(enemy.Id, out var deathPos))
                        GameEvents.FireEnemyKilled(enemy.Id, deathPos);
                    GameEvents.FirePlaySfx("kill");

                    // Pop children (split on death)
                    var enemyDef = db.GetEnemy(enemy.EnemyType);
                    if (enemyDef?.PopChildren != null)
                    {
                        foreach (var child in enemyDef.PopChildren)
                        {
                            result.SplitSpawns.Add(new SplitSpawn
                            {
                                Dist = enemy.Dist,
                                Hp = enemy.MaxHp * 0.3f, // children get fraction of parent HP
                                Speed = enemy.BaseSpeed * 1.2f,
                                EnemyType = child.EnemyTypeId,
                                Count = child.Count,
                                PathIndex = enemy.PathIndex
                            });
                        }
                    }

                    state.Enemies.RemoveAt(i);
                }
            }

            // 8. Tower firing
            for (int s = 0; s < state.Slots.Count; s++)
            {
                var tower = state.Slots[s];
                if (tower == null) continue;

                tower.Cooldown -= dt;
                if (tower.Cooldown > 0) continue;

                var towerDef = db.GetTower(tower.TowerKind);
                if (towerDef == null) continue;

                float range = GetTowerRange(tower, towerDef, mods);
                var target = TargetingSystem.PickTarget(
                    tower.X, tower.Y, range,
                    state.Enemies, tower.TargetMode, posCache);

                if (target == null) continue;

                // Fire!
                float damage = GetTowerDamage(tower, towerDef, mods);
                float fireRate = GetTowerFireRate(tower, towerDef, mods);

                // Crit check
                if (mods.CritChance > 0 && Random.value < mods.CritChance)
                {
                    damage *= mods.CritDamageMul;
                }

                // Build on-hit effects
                var onHitEffects = new List<StatusEffect>();
                if (towerDef.OnHitEffects != null)
                {
                    foreach (var fx in towerDef.OnHitEffects)
                    {
                        if (Random.value < fx.Chance)
                        {
                            onHitEffects.Add(new StatusEffect
                            {
                                Type = fx.Type,
                                Duration = fx.Duration,
                                Magnitude = fx.Magnitude,
                                TickInterval = fx.TickInterval
                            });
                        }
                    }
                }

                // Create projectile
                var projectile = new ProjectileState
                {
                    Id = $"p{state.NextId++}",
                    X = tower.X,
                    Y = tower.Y,
                    TargetId = target.Id,
                    TowerKind = tower.TowerKind,
                    Damage = damage,
                    DamageType = towerDef.DamageType,
                    SplashRadius = towerDef.SplashRadius,
                    Speed = towerDef.ProjectileSpeed,
                    Behavior = towerDef.ProjectileBehavior,
                    PierceCount = towerDef.PierceCount,
                    ChainCount = towerDef.ChainCount,
                    OnHitEffects = onHitEffects
                };

                state.Projectiles.Add(projectile);
                tower.Cooldown = 1f / fireRate;

                if (posCache.TryGetValue(target.Id, out var targetPos))
                    GameEvents.FireProjectileFired(projectile.Id, new Vector2(tower.X, tower.Y), targetPos, tower.TowerKind);
            }

            return result;
        }

        /// <summary>
        /// Update a single projectile. Returns true if it should be removed.
        /// </summary>
        private static bool UpdateProjectile(
            ProjectileState proj, SerializedGameState state, GameDatabase db,
            AggregatedModifiers mods, Dictionary<string, Vector2> posCache,
            float dt, ref FightingTickResult result)
        {
            // Beam: instant hit
            if (proj.Behavior == ProjectileBehavior.Beam)
            {
                return ApplyProjectileHit(proj, state, db, mods, posCache, ref result);
            }

            // Find target position
            EnemyState target = FindEnemyById(state.Enemies, proj.TargetId);
            if (target == null)
            {
                return true; // target dead, remove projectile
            }

            if (!posCache.TryGetValue(target.Id, out var targetPos))
                return true;

            // Move toward target
            float dx = targetPos.x - proj.X;
            float dy = targetPos.y - proj.Y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);

            if (dist < proj.Speed * dt || dist < 5f)
            {
                // Hit!
                return ApplyProjectileHit(proj, state, db, mods, posCache, ref result);
            }

            float moveRatio = proj.Speed * dt / dist;
            proj.X += dx * moveRatio;
            proj.Y += dy * moveRatio;
            return false;
        }

        /// <summary>Apply damage from projectile hitting its target.</summary>
        private static bool ApplyProjectileHit(
            ProjectileState proj, SerializedGameState state, GameDatabase db,
            AggregatedModifiers mods, Dictionary<string, Vector2> posCache,
            ref FightingTickResult result)
        {
            EnemyState target = FindEnemyById(state.Enemies, proj.TargetId);
            if (target == null) return true;

            var enemyDef = db.GetEnemy(target.EnemyType);
            float resolvedDmg = DamageResolver.ResolveResistance(proj.Damage, proj.DamageType, target, enemyDef);
            DamageResolver.DealDamage(target, resolvedDmg, proj);

            if (posCache.TryGetValue(target.Id, out var hitPos))
            {
                GameEvents.FireProjectileHit(proj.Id, hitPos);
                GameEvents.FireEnemyDamaged(target.Id, hitPos, resolvedDmg, proj.DamageType);
            }

            // Splash damage
            if (proj.SplashRadius > 0)
            {
                float splashSq = proj.SplashRadius * proj.SplashRadius;
                foreach (var enemy in state.Enemies)
                {
                    if (enemy.Id == target.Id) continue;
                    if (!posCache.TryGetValue(enemy.Id, out var enemyPos)) continue;

                    float edx = enemyPos.x - proj.X;
                    float edy = enemyPos.y - proj.Y;
                    if (edx * edx + edy * edy <= splashSq)
                    {
                        var eDef = db.GetEnemy(enemy.EnemyType);
                        float splashDmg = DamageResolver.ResolveResistance(proj.Damage * 0.5f, proj.DamageType, enemy, eDef);
                        DamageResolver.DealDamage(enemy, splashDmg, null);
                    }
                }
            }

            // Piercing: continue to next enemy
            if (proj.Behavior == ProjectileBehavior.Piercing && proj.PierceCount > 0)
            {
                proj.PierceCount--;
                // Find next target along path
                var next = TargetingSystem.PickTarget(proj.X, proj.Y, 100f, state.Enemies, TargetMode.Nearest, posCache);
                if (next != null && next.Id != target.Id)
                {
                    proj.TargetId = next.Id;
                    return false; // keep going
                }
            }

            // Chain: bounce to nearby enemy
            if (proj.Behavior == ProjectileBehavior.Chain && proj.ChainCount > 0)
            {
                proj.ChainCount--;
                proj.ChainHitIds.Add(target.Id);
                var exclude = new HashSet<string>(proj.ChainHitIds);
                var chainTarget = TargetingSystem.FindChainTarget(proj.X, proj.Y, 120f, state.Enemies, exclude, posCache);
                if (chainTarget != null)
                {
                    proj.TargetId = chainTarget.Id;
                    return false; // keep bouncing
                }
            }

            return true; // remove projectile
        }

        // --- Helper methods ---

        public static float GetTowerRange(PlacedTower tower, TowerDef def, AggregatedModifiers mods)
        {
            float range = def.Range * MergeSystem.RangeMultiplier(tower.Tier);
            range *= GetUpgradeMultiplier(tower, def, "range");
            range *= mods.TowerRangeMul;
            return range;
        }

        public static float GetTowerDamage(PlacedTower tower, TowerDef def, AggregatedModifiers mods)
        {
            float damage = def.BaseDamage * MergeSystem.DamageMultiplier(tower.Tier);
            damage *= GetUpgradeMultiplier(tower, def, "damage");
            damage *= mods.TowerDamageMul;
            return damage;
        }

        public static float GetTowerFireRate(PlacedTower tower, TowerDef def, AggregatedModifiers mods)
        {
            float rate = def.FireRate * MergeSystem.FireRateMultiplier(tower.Tier);
            rate *= GetUpgradeMultiplier(tower, def, "firerate");
            rate *= mods.TowerFireRateMul;
            return rate;
        }

        private static float GetUpgradeMultiplier(PlacedTower tower, TowerDef def, string stat)
        {
            float mul = 1f;
            if (def.UpgradePaths == null) return mul;

            for (int p = 0; p < 3 && p < def.UpgradePaths.Paths.Length; p++)
            {
                int level = tower.UpgradeLevels[p];
                var path = def.UpgradePaths.Paths[p];
                for (int l = 0; l < level && l < path.Levels.Length; l++)
                {
                    mul *= stat switch
                    {
                        "damage" => path.Levels[l].DamageMultiplier > 0 ? path.Levels[l].DamageMultiplier : 1f,
                        "firerate" => path.Levels[l].FireRateMultiplier > 0 ? path.Levels[l].FireRateMultiplier : 1f,
                        "range" => path.Levels[l].RangeMultiplier > 0 ? path.Levels[l].RangeMultiplier : 1f,
                        _ => 1f
                    };
                }
            }
            return mul;
        }

        private static EnemyState FindEnemyById(List<EnemyState> enemies, string id)
        {
            foreach (var e in enemies)
                if (e.Id == id) return e;
            return null;
        }
    }
}
