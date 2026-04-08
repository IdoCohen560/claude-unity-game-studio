using System;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Resolves damage after armor, magic resist, weakness, and status effects.
    /// Direct port of statusEffects.ts resolveResistance.
    /// </summary>
    public static class DamageResolver
    {
        public static float ResolveResistance(float baseDamage, DamageType dmgType, EnemyState enemy, Data.EnemyDef def)
        {
            float damage = baseDamage;

            // Physical: flat armor reduction
            if (dmgType == DamageType.Physical)
            {
                float armorShred = GetArmorShred(enemy);
                float effectiveArmor = Mathf.Max(0, enemy.Armor - armorShred);
                damage = Mathf.Max(1f, damage - effectiveArmor);
            }

            // Energy/Temporal: percentage magic resist
            if (dmgType == DamageType.Energy || dmgType == DamageType.Temporal)
            {
                damage *= (1f - enemy.MagicResist);
            }

            // True damage bypasses all resistances
            if (dmgType == DamageType.True)
            {
                return Mathf.Max(1f, Mathf.Round(baseDamage));
            }

            // Weakness: 1.5x damage
            if (def.WeakTo != null)
            {
                foreach (var weak in def.WeakTo)
                {
                    if (weak == dmgType)
                    {
                        damage *= Constants.WEAKNESS_MULTIPLIER;
                        break;
                    }
                }
            }

            // Resistance: 0.5x damage
            if (def.ResistTo != null)
            {
                foreach (var resist in def.ResistTo)
                {
                    if (resist == dmgType)
                    {
                        damage *= Constants.RESISTANCE_MULTIPLIER;
                        break;
                    }
                }
            }

            // Vulnerability status effect
            foreach (var fx in enemy.StatusEffects)
            {
                if (fx.Type == StatusType.Vulnerability)
                {
                    damage *= (1f + fx.Magnitude);
                    break;
                }
            }

            // Frozen bonus: +25% damage
            foreach (var fx in enemy.StatusEffects)
            {
                if (fx.Type == StatusType.Freeze)
                {
                    damage *= Constants.FROZEN_DAMAGE_BONUS;
                    break;
                }
            }

            return Mathf.Max(1f, Mathf.Round(damage));
        }

        public static float GetArmorShred(EnemyState enemy)
        {
            float total = 0f;
            foreach (var fx in enemy.StatusEffects)
            {
                if (fx.Type == StatusType.ArmorShred)
                    total += fx.Magnitude;
            }
            return total;
        }

        /// <summary>
        /// Apply damage to enemy, handling shield absorption first.
        /// </summary>
        public static void DealDamage(EnemyState enemy, float damage, ProjectileState projectile)
        {
            // Shield absorbs damage first
            if (enemy.Shield > 0)
            {
                if (enemy.Shield >= damage)
                {
                    enemy.Shield -= damage;
                    return;
                }
                damage -= enemy.Shield;
                enemy.Shield = 0;
            }

            enemy.Hp -= damage;

            // Apply on-hit effects from projectile
            if (projectile?.OnHitEffects != null)
            {
                foreach (var fx in projectile.OnHitEffects)
                {
                    StatusEffectSystem.ApplyStatusEffect(enemy, fx);
                }
            }
        }
    }
}
