using System;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Modifier", menuName = "RodentDefense/Modifier Definition")]
    public class ModifierDef : ScriptableObject
    {
        [Header("Identity")]
        public string ModifierId;
        public string DisplayName;
        [TextArea] public string Description;
        public ModifierCategory Category;
        public Sprite Icon;
        public Color CategoryColor = Color.white;

        [Header("Tower Multipliers")]
        public float TowerDamageMul;     // additive bonus (e.g., 0.12 = +12%)
        public float TowerFireRateMul;
        public float TowerRangeMul;
        public float TowerSpeedMul;
        public float CritChance;
        public float CritDamageMul;

        [Header("Enemy Multipliers")]
        public float EnemyHpMul;         // additive bonus
        public float EnemySpeedMul;

        [Header("Economy")]
        public float GoldPerKillBonus;
        public float GoldInterest;       // % interest per wave
        public float EntropyPerKill;
        public float ShopDiscount;

        [Header("Defense")]
        public float LeakDamageReduction; // 0-1

        [Header("Utility")]
        public int ExtraSlots;
        public int ExtraBench;
        public float SummonRareBonus;
    }
}
