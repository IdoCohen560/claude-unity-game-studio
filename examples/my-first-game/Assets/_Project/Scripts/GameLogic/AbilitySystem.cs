using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Hero ability activation and effect management.
    /// Direct port of abilities.ts.
    /// </summary>
    public static class AbilitySystem
    {
        public static List<AbilityState> CreateAbilityStates()
        {
            return new List<AbilityState>
            {
                new() { AbilityId = "orbital_strike", CooldownRemaining = 0, UsesThisRun = 0 },
                new() { AbilityId = "cryo_blast", CooldownRemaining = 0, UsesThisRun = 0 },
                new() { AbilityId = "gold_rush", CooldownRemaining = 0, UsesThisRun = 0 },
                new() { AbilityId = "emergency_repair", CooldownRemaining = 0, UsesThisRun = 0 },
            };
        }

        /// <summary>
        /// Attempt to activate an ability. Returns true if successful.
        /// </summary>
        public static bool TryActivate(
            string abilityId, float targetX, float targetY,
            SerializedGameState state, Data.GameDatabase db,
            float gameTime)
        {
            if (state.Phase != GamePhase.Fighting)
                return false;

            var abilityDef = db.GetAbility(abilityId);
            if (abilityDef == null) return false;

            // Find ability state
            AbilityState abilityState = null;
            foreach (var a in state.AbilityStates)
            {
                if (a.AbilityId == abilityId)
                {
                    abilityState = a;
                    break;
                }
            }
            if (abilityState == null) return false;

            // Check cooldown
            if (abilityState.CooldownRemaining > 0) return false;

            // Check max uses
            if (abilityDef.MaxUsesPerRun > 0 && abilityState.UsesThisRun >= abilityDef.MaxUsesPerRun)
                return false;

            // Execute ability
            switch (abilityId)
            {
                case "orbital_strike":
                    ExecuteOrbitalStrike(state, targetX, targetY, abilityDef);
                    break;
                case "cryo_blast":
                    ExecuteCryoBlast(state);
                    break;
                case "gold_rush":
                    state.ActiveEffects.Add(new ActiveAbilityEffect
                    {
                        Type = "gold_rush",
                        ActivatedAt = gameTime,
                        Duration = 10f
                    });
                    break;
                case "emergency_repair":
                    int healAmount = state.Difficulty switch
                    {
                        DifficultyMode.Hard => 20,
                        DifficultyMode.Nightmare => 25,
                        _ => 15
                    };
                    state.BaseHp = Mathf.Min(Constants.BASE_HP_START, state.BaseHp + healAmount);
                    break;
            }

            abilityState.CooldownRemaining = abilityDef.Cooldown;
            abilityState.UsesThisRun++;
            GameEvents.FireAbilityActivated(abilityId);
            GameEvents.FirePlaySfx("ability");

            return true;
        }

        private static void ExecuteOrbitalStrike(
            SerializedGameState state, float x, float y, Data.AbilityDef def)
        {
            float damage = def.BaseDamage + state.WaveIndex * def.DamagePerWave;
            float radiusSq = def.TargetRadius * def.TargetRadius;

            // Build position cache for enemies
            foreach (var enemy in state.Enemies)
            {
                // Approximate position from path distance
                // In full implementation, use MapDef paths
                float dx = enemy.Dist - x; // simplified
                float dy = 0; // needs proper position lookup

                // For now, apply to all enemies (proper implementation uses posCache)
                enemy.Shield = Mathf.Max(0, enemy.Shield - damage);
                float remainingDmg = Mathf.Max(0, damage - enemy.Shield);
                enemy.Hp -= remainingDmg;
            }

            GameEvents.FireAbilityTargeted("orbital_strike", new Vector2(x, y));
        }

        private static void ExecuteCryoBlast(SerializedGameState state)
        {
            foreach (var enemy in state.Enemies)
            {
                StatusEffectSystem.ApplyStatusEffect(enemy, new StatusEffect
                {
                    Type = StatusType.Freeze,
                    Duration = 3f,
                    Magnitude = 1f,
                    TickInterval = 0
                });
            }
        }

        /// <summary>Tick ability cooldowns.</summary>
        public static void TickCooldowns(List<AbilityState> abilities, float dt)
        {
            foreach (var a in abilities)
            {
                if (a.CooldownRemaining > 0)
                    a.CooldownRemaining = Mathf.Max(0, a.CooldownRemaining - dt);
            }
        }

        /// <summary>Check if gold rush is currently active.</summary>
        public static bool IsGoldRushActive(List<ActiveAbilityEffect> effects, float gameTime)
        {
            foreach (var fx in effects)
            {
                if (fx.Type == "gold_rush" && gameTime < fx.ActivatedAt + fx.Duration)
                    return true;
            }
            return false;
        }
    }
}
