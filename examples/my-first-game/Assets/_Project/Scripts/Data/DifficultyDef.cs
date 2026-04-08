using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Difficulty", menuName = "RodentDefense/Difficulty Definition")]
    public class DifficultyDef : ScriptableObject
    {
        [Header("Identity")]
        public DifficultyMode Mode;
        public string DisplayName;
        [TextArea] public string Description;
        public string IconName;
        public Color ThemeColor = Color.green;

        [Header("Multipliers")]
        public float EnemyHpMul = 1f;
        public float EnemySpeedMul = 1f;
        public float GoldMul = 1f;
        public float XpMul = 1f;

        [Header("Special")]
        public bool BossExtraAbilities;
    }
}
