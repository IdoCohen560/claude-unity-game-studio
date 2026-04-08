using System;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Enemy", menuName = "RodentDefense/Enemy Definition")]
    public class EnemyDef : ScriptableObject
    {
        [Header("Identity")]
        public string EnemyTypeId;
        public string DisplayName;
        public Sprite Sprite;
        public Color RenderColor = Color.red;
        public float SizeMultiplier = 1f;

        [Header("Base Stats")]
        public float HpMultiplier = 1f;
        public float SpeedMultiplier = 1f;
        public float BaseArmor;
        public float BaseMagicResist; // 0-1
        public float BaseShield;
        public bool IsBoss;
        public bool IsFlying;

        [Header("Resistances")]
        public DamageType[] WeakTo;
        public DamageType[] ResistTo;

        [Header("Behavior")]
        public EnemyAbility Ability = EnemyAbility.None;

        [Header("Pop Children (spawned on death)")]
        public PopChild[] PopChildren;

        /// <summary>Gold reward for killing this enemy type.</summary>
        public int GetGoldReward()
        {
            if (IsBoss) return Mathf.RoundToInt(HpMultiplier * 2f);
            return 1;
        }
    }
}
