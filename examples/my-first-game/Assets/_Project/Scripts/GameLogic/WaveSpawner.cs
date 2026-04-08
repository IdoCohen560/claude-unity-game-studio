using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;
using RodentDefense.Data;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Builds spawn queues from wave templates and handles infinite scaling.
    /// Direct port of wave building logic from GameController.ts.
    /// </summary>
    public static class WaveSpawner
    {
        /// <summary>
        /// Build the spawn queue for a given wave.
        /// </summary>
        public static WaveRuntime BuildWaveSpawnQueue(
            int waveIndex, WaveTemplate template, GameDatabase db,
            float enemyHpMul, float enemySpeedMul, bool bossExtraAbilities)
        {
            var runtime = new WaveRuntime
            {
                SpawnInterval = template.SpawnInterval,
                SpawnTimer = 0,
                QueueIndex = 0,
                QueueSpawned = 0,
                Spawned = 0,
                IsBossWave = template.IsBossWave,
                SpawnQueue = new List<WaveSpawnEntry>()
            };

            int total = 0;

            foreach (var entry in template.Entries)
            {
                var enemyDef = db.GetEnemy(entry.EnemyTypeId);
                if (enemyDef == null) continue;

                float baseHp = ScaleHp(waveIndex);
                float baseSpeed = ScaleSpeed(waveIndex);

                float hp = baseHp * enemyDef.HpMultiplier * enemyHpMul;
                float speed = baseSpeed * enemyDef.SpeedMultiplier * enemySpeedMul;
                float armor = ScaleArmor(waveIndex, enemyDef.BaseArmor);
                float magicResist = ScaleMagicResist(waveIndex, enemyDef.BaseMagicResist);
                float shield = enemyDef.BaseShield + waveIndex * 2f;

                // Nightmare boss extras
                if (bossExtraAbilities && enemyDef.IsBoss)
                {
                    shield *= 1.5f;
                }

                runtime.SpawnQueue.Add(new WaveSpawnEntry
                {
                    EnemyType = entry.EnemyTypeId,
                    Count = entry.Count,
                    Hp = hp,
                    Speed = speed,
                    Armor = armor,
                    MagicResist = magicResist,
                    Shield = shield,
                    IsBoss = enemyDef.IsBoss,
                    IsFlying = enemyDef.IsFlying,
                    SpawnDelay = entry.DelayBefore
                });

                total += entry.Count;
            }

            runtime.Total = total;
            return runtime;
        }

        /// <summary>Base HP scaling: 22 + w^2 * 1.1</summary>
        public static float ScaleHp(int waveIndex)
        {
            return 22f + waveIndex * waveIndex * 1.1f;
        }

        /// <summary>Base speed scaling: 38 + min(w*2, 60)</summary>
        public static float ScaleSpeed(int waveIndex)
        {
            return 38f + Mathf.Min(waveIndex * 2f, 60f);
        }

        /// <summary>Armor scaling: min(baseArmor + 25, baseArmor + floor(w * 0.2))</summary>
        public static float ScaleArmor(int waveIndex, float baseArmor)
        {
            return Mathf.Min(baseArmor + 25f, baseArmor + Mathf.Floor(waveIndex * 0.2f));
        }

        /// <summary>Magic resist scaling: min(0.75, baseMR + w * 0.002)</summary>
        public static float ScaleMagicResist(int waveIndex, float baseMR)
        {
            return Mathf.Min(0.75f, baseMR + waveIndex * 0.002f);
        }

        /// <summary>
        /// Generate an infinite scaling wave (for waves 101+).
        /// </summary>
        public static WaveRuntime BuildInfiniteWave(
            int waveIndex, GameDatabase db, RngService rng,
            float enemyHpMul, float enemySpeedMul)
        {
            float scale = 1f + (waveIndex - 100) * 0.06f;

            var runtime = new WaveRuntime
            {
                SpawnInterval = 0.15f,
                SpawnTimer = 0,
                QueueIndex = 0,
                QueueSpawned = 0,
                Spawned = 0,
                IsBossWave = waveIndex % 10 == 0,
                SpawnQueue = new List<WaveSpawnEntry>()
            };

            int enemyCount = 15 + waveIndex / 5;
            int total = 0;

            // Pick random enemy types
            var enemies = db.AllEnemies;
            for (int i = 0; i < 3; i++)
            {
                int idx = rng.Int(0, enemies.Length);
                var enemyDef = enemies[idx];
                int count = enemyCount / 3;

                float hp = ScaleHp(waveIndex) * enemyDef.HpMultiplier * enemyHpMul * scale;
                float speed = ScaleSpeed(waveIndex) * enemyDef.SpeedMultiplier * enemySpeedMul;

                runtime.SpawnQueue.Add(new WaveSpawnEntry
                {
                    EnemyType = enemyDef.EnemyTypeId,
                    Count = count,
                    Hp = hp,
                    Speed = speed,
                    Armor = ScaleArmor(waveIndex, enemyDef.BaseArmor),
                    MagicResist = ScaleMagicResist(waveIndex, enemyDef.BaseMagicResist),
                    Shield = enemyDef.BaseShield + waveIndex * 2f,
                    IsBoss = enemyDef.IsBoss,
                    IsFlying = enemyDef.IsFlying,
                    SpawnDelay = 0
                });
                total += count;
            }

            // Add boss on boss waves
            if (runtime.IsBossWave)
            {
                string[] bossIds = { "boss_moab", "boss_bfb", "boss_zomg", "boss_ddt", "boss_bad" };
                string bossId = bossIds[(waveIndex / 10) % bossIds.Length];
                var bossDef = db.GetEnemy(bossId);
                if (bossDef != null)
                {
                    runtime.SpawnQueue.Add(new WaveSpawnEntry
                    {
                        EnemyType = bossId,
                        Count = 1,
                        Hp = ScaleHp(waveIndex) * bossDef.HpMultiplier * enemyHpMul * scale,
                        Speed = ScaleSpeed(waveIndex) * bossDef.SpeedMultiplier * enemySpeedMul,
                        Armor = ScaleArmor(waveIndex, bossDef.BaseArmor),
                        MagicResist = ScaleMagicResist(waveIndex, bossDef.BaseMagicResist),
                        Shield = bossDef.BaseShield * scale,
                        IsBoss = true,
                        IsFlying = bossDef.IsFlying,
                        SpawnDelay = 2f
                    });
                    total += 1;
                }
            }

            runtime.Total = total;
            return runtime;
        }
    }
}
