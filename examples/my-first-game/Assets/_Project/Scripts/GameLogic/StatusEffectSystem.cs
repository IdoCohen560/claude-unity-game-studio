using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Manages status effect application, ticking, and enemy abilities.
    /// Direct port of statusEffects.ts.
    /// </summary>
    public static class StatusEffectSystem
    {
        public static void ApplyStatusEffect(EnemyState enemy, StatusEffect effect)
        {
            // Check for existing same type — extend duration & max magnitude
            for (int i = 0; i < enemy.StatusEffects.Count; i++)
            {
                if (enemy.StatusEffects[i].Type == effect.Type)
                {
                    var existing = enemy.StatusEffects[i];
                    existing.Duration = Mathf.Max(existing.Duration, effect.Duration);
                    existing.Magnitude = Mathf.Max(existing.Magnitude, effect.Magnitude);
                    return;
                }
            }

            // Add new effect
            enemy.StatusEffects.Add(new StatusEffect
            {
                Type = effect.Type,
                Duration = effect.Duration,
                Magnitude = effect.Magnitude,
                TickInterval = effect.TickInterval,
                TickTimer = effect.TickInterval
            });
        }

        /// <summary>
        /// Tick all status effects on all enemies. Handles burn/poison DoT, regen.
        /// </summary>
        public static void TickStatusEffects(List<EnemyState> enemies, float dt)
        {
            for (int e = 0; e < enemies.Count; e++)
            {
                var enemy = enemies[e];
                for (int i = enemy.StatusEffects.Count - 1; i >= 0; i--)
                {
                    var fx = enemy.StatusEffects[i];
                    fx.Duration -= dt;

                    if (fx.Duration <= 0)
                    {
                        enemy.StatusEffects.RemoveAt(i);
                        continue;
                    }

                    // Tick DoT effects (burn, poison)
                    if (fx.TickInterval > 0)
                    {
                        fx.TickTimer -= dt;
                        if (fx.TickTimer <= 0)
                        {
                            fx.TickTimer += fx.TickInterval;

                            if (fx.Type == StatusType.Burn || fx.Type == StatusType.Poison)
                            {
                                enemy.Hp -= fx.Magnitude;
                            }
                        }
                    }

                    // Shield break: drain shield
                    if (fx.Type == StatusType.ShieldBreak && enemy.ShieldMax > 0)
                    {
                        enemy.Shield = Mathf.Max(0, enemy.Shield - enemy.ShieldMax * 0.1f * dt);
                    }
                }

                // Regen (from status effect, reduced by poison)
                foreach (var fx in enemy.StatusEffects)
                {
                    if (fx.Type == StatusType.Regen)
                    {
                        float healAmount = fx.Magnitude * dt;
                        if (HasStatus(enemy, StatusType.Poison))
                            healAmount *= 0.5f;
                        enemy.Hp = Mathf.Min(enemy.MaxHp, enemy.Hp + healAmount);
                    }
                }
            }
        }

        /// <summary>
        /// Tick enemy innate abilities: regen, heal_aura, shield_regen, enrage, phase_shift, speed_burst, summon.
        /// Returns list of spawned minions (from summon ability).
        /// </summary>
        public static List<SummonSpawn> TickEnemyAbilities(List<EnemyState> enemies, float dt)
        {
            var spawns = new List<SummonSpawn>();

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                var ability = GetEnemyAbility(e);

                switch (ability)
                {
                    case EnemyAbility.Regen:
                        float regenRate = e.MaxHp * 0.02f * dt;
                        if (HasStatus(e, StatusType.Poison)) regenRate *= 0.5f;
                        e.Hp = Mathf.Min(e.MaxHp, e.Hp + regenRate);
                        break;

                    case EnemyAbility.HealAura:
                        // Heal nearby enemies within 80px
                        for (int j = 0; j < enemies.Count; j++)
                        {
                            if (i == j) continue;
                            // Approximate distance by path distance difference
                            if (Mathf.Abs(enemies[j].Dist - e.Dist) < 80f)
                            {
                                float healRate = enemies[j].MaxHp * 0.01f * dt;
                                if (HasStatus(enemies[j], StatusType.Poison)) healRate *= 0.5f;
                                enemies[j].Hp = Mathf.Min(enemies[j].MaxHp, enemies[j].Hp + healRate);
                            }
                        }
                        break;

                    case EnemyAbility.ShieldRegen:
                        if (e.ShieldMax > 0)
                            e.Shield = Mathf.Min(e.ShieldMax, e.Shield + e.ShieldMax * 0.03f * dt);
                        break;

                    case EnemyAbility.Enrage:
                        if (e.Hp < e.MaxHp * 0.3f && !HasStatus(e, StatusType.SpeedBurst))
                        {
                            ApplyStatusEffect(e, new StatusEffect
                            {
                                Type = StatusType.SpeedBurst,
                                Duration = 999f,
                                Magnitude = 0.8f,
                                TickInterval = 0
                            });
                        }
                        break;

                    case EnemyAbility.PhaseShift:
                        if (!HasStatus(e, StatusType.PhaseLock))
                        {
                            float phase = e.Dist % 120f;
                            if (phase < 45f && !HasStatus(e, StatusType.Phasing))
                            {
                                ApplyStatusEffect(e, new StatusEffect
                                {
                                    Type = StatusType.Phasing,
                                    Duration = 1.5f,
                                    Magnitude = 1f,
                                    TickInterval = 0
                                });
                            }
                        }
                        break;

                    case EnemyAbility.SpeedBurst:
                        float burstPhase = e.Dist % 180f;
                        if (burstPhase < 30f && !HasStatus(e, StatusType.SpeedBurst))
                        {
                            ApplyStatusEffect(e, new StatusEffect
                            {
                                Type = StatusType.SpeedBurst,
                                Duration = 2f,
                                Magnitude = 0.5f,
                                TickInterval = 0
                            });
                        }
                        break;

                    case EnemyAbility.Summon:
                        float summonPhase = e.Dist % 240f;
                        if (summonPhase < 30f * dt * 60f) // approximate per-tick check
                        {
                            for (int s = 0; s < 3; s++)
                            {
                                spawns.Add(new SummonSpawn
                                {
                                    Dist = e.Dist - 10f * (s + 1),
                                    Hp = e.MaxHp * 0.05f,
                                    Speed = e.BaseSpeed * 1.5f,
                                    PathIndex = e.PathIndex
                                });
                            }
                        }
                        break;
                }
            }

            return spawns;
        }

        public static bool HasStatus(EnemyState enemy, StatusType type)
        {
            foreach (var fx in enemy.StatusEffects)
                if (fx.Type == type) return true;
            return false;
        }

        /// <summary>
        /// Get effective speed multiplier from status effects.
        /// </summary>
        public static float GetSlowFactor(EnemyState enemy)
        {
            float mul = 1f;

            foreach (var fx in enemy.StatusEffects)
            {
                switch (fx.Type)
                {
                    case StatusType.Slow:
                        mul *= (1f - fx.Magnitude);
                        break;
                    case StatusType.SpeedBurst:
                        mul *= (1f + fx.Magnitude);
                        break;
                    case StatusType.Stun:
                    case StatusType.Freeze:
                        return 0f;
                }
            }

            return Mathf.Max(0f, mul);
        }

        private static EnemyAbility GetEnemyAbility(EnemyState enemy)
        {
            // This should be looked up from EnemyDef via GameDatabase
            // For now, stored as a field would require adding to EnemyState
            // The actual ability is determined by the EnemyDef at spawn time
            return EnemyAbility.None;
        }
    }

    public struct SummonSpawn
    {
        public float Dist;
        public float Hp;
        public float Speed;
        public int PathIndex;
    }
}
